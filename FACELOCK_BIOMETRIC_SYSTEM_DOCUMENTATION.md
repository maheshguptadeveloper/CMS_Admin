# Anand Nagar Smart City Portal — FaceLock Biometric Authentication System
## Comprehensive Architecture, API Specification, Database & Package Documentation

---

## 1. Executive Summary
The **FaceLock Biometric System** provides real-world, enterprise-grade facial biometric authentication for the Anand Nagar Smart City Portal CMS. 
Instead of relying on insecure client-only simulations or proprietary paid third-party biometric cloud services, this system is **100% Free, Open-Source, Self-Hosted**, and operates through a zero-latency client-side AI pipeline coupled with high-security server-side cryptographic verification against Microsoft SQL Server.

```mermaid
sequenceDiagram
    autonumber
    actor User as User / Administrator
    participant Web as Angular 21 (Client / WebGL)
    participant API as .NET 9 Web API (AuthService)
    participant DB as SQL Server (tblUserBiometric)

    Note over User,Web: 1. Live Camera Detection & Ocular Tracking
    User->>Web: Opens FaceLock & Positions Face
    Web->>Web: SSD MobileNet detects face & 68 landmarks
    Web->>Web: ResNet-34 extracts 128D vector [v1, v2, ... v128]

    alt Face Login Workflow
        Web->>API: POST /api/auth/face-login { userName, liveFaceVector }
        API->>DB: EXEC use_Auth_GetFaceBiometricByUserName @UserName
        DB-->>API: Returns enrolled 128D vector from tblUserBiometric
        API->>API: Computes Euclidean Distance: D = sqrt(sum(v_e - v_l)^2)
        alt Distance D <= 0.48 (Match Verified)
            API->>DB: EXEC use_Auth_UpdateBiometricLastAuthenticated
            API->>API: Generates signed JWT Token + Module Permissions
            API-->>Web: HTTP 200 OK + JWT Tokens + User Modules
            Web-->>User: Visual Pass (Green) + Chime + Direct Dashboard Entry
        else Distance D > 0.48 (Different Face / Mismatch)
            API-->>Web: HTTP 401 Unauthorized (Face Does Not Match)
            Web-->>User: Visual Reject (Red) + "Access Denied" Alert
        end
    else Face Enrollment Workflow
        Web->>API: POST /api/auth/enroll-face { userName, biometricData, snapshot }
        API->>DB: EXEC use_Auth_EnrollFaceBiometric (In-Place UPDATE if exists)
        DB-->>API: Returns BiometricId
        API-->>Web: HTTP 200 OK ("Profile Enrolled Successfully")
    end
```

---

## 2. Packages, Libraries & Frameworks Used

| Layer | Package / Tool | Version | Purpose | License |
| :--- | :--- | :--- | :--- | :--- |
| **Frontend AI** | `@vladmandic/face-api` | `^1.7.15` | Browser-side neural network models for face detection, 68-point landmark alignment, and 128D vector extraction | MIT (Free/Open Source) |
| **Frontend Engine**| WebGL / WASM | Native | Hardware acceleration via GPU for real-time 60fps face detection | Web Standard |
| **Media Stream** | `navigator.mediaDevices.getUserMedia` | Native | Accesses local webcam video feed with HD resolution support | W3C Standard |
| **Audio FX** | Web Audio API (`AudioContext`) | Native | Synthesizes sci-fi scan sweeps, pulses, chirp frequencies, and success chimes without external audio files | W3C Standard |
| **Voice Synthesis**| Web Speech API (`SpeechSynthesis`) | Native | Real-time interactive voice guidance ("Scanning face", "Biometric verified") | W3C Standard |
| **Icons** | `bootstrap-icons` | `^1.13.1` | UI icons for FaceLock status, shields, check marks, and buttons | MIT |
| **Backend Framework**| .NET 9 Web API (C#) | `9.0` | High-throughput REST API backend handling biometric evaluation, token issuance, and RBAC | MIT |
| **JWT Auth** | `Microsoft.AspNetCore.Authentication.JwtBearer` | `9.0.x` | Cryptographic JWT token generation and verification | MIT |
| **Database Driver** | `Microsoft.Data.SqlClient` | `5.2.x` | Enterprise ADO.NET SQL Server connection and stored procedure execution | MIT |
| **Database Engine** | Microsoft SQL Server | 2017/2019 | Relational database storage for users and biometric embeddings (`Mahesh_CMS`) | Enterprise |

---

## 3. Database Architecture (Microsoft SQL Server: `Mahesh_CMS`)

### A. Primary Biometric Table: `tblUserBiometric`
- **Database Server:** `172.22.8.250`
- **Database Name:** `Mahesh_CMS`
- **Table Name:** `[dbo].[tblUserBiometric]`

#### Column Definitions:
| Column Name | Data Type | Nullable | Description |
| :--- | :--- | :---: | :--- |
| **`BiometricId`** | `BIGINT IDENTITY(1,1)` | NO | Primary Key. Unique biometric profile record ID |
| **`UserId`** | `BIGINT` | NO | Foreign Key referencing `tblUser.UserId` (with `ON DELETE CASCADE`) |
| **`BiometricType`** | `NVARCHAR(50)` | NO | Biometric standard identifier (`FACELOCK_128D`) |
| **`BiometricData`** | `NVARCHAR(MAX)` | NO | **128-dimensional floating point embedding vector stored as JSON array** |
| **`SnapshotData`** | `NVARCHAR(MAX)` | YES | Base64 JPEG preview thumbnail captured during enrollment |
| **`DeviceIdentifier`**| `NVARCHAR(250)` | YES | Browser and operating system info of enrolling device |
| **`IsActive`** | `BIT` | NO | Profile status flag (`1` = Active, `0` = Inactive) |
| **`DateEnrolled`** | `DATETIME` | NO | Enrollment/last update timestamp (`DEFAULT GETDATE()`) |
| **`LastAuthenticatedAt`**| `DATETIME` | YES | Timestamp updated automatically each time face login succeeds |
| **`EnrolledBy`** | `NVARCHAR(150)` | YES | Username or Administrator ID that authorized the enrollment |

---

### B. Database Stored Procedures

#### 1. `use_Auth_EnrollFaceBiometric`
- **Purpose:** Enrolls or updates a user's face biometric data.
- **In-Place Update Logic:** Checks if a row already exists for `@UserId`. If it exists, it performs an **`UPDATE`** on the existing row in-place (updating vector, snapshot, and `DateEnrolled = GETDATE()`), maintaining the exact same `BiometricId` and preventing duplicate rows. If no record exists, it inserts a new row.
- **Parameters:** `@UserId BIGINT`, `@BiometricType NVARCHAR(50)`, `@BiometricData NVARCHAR(MAX)`, `@SnapshotData NVARCHAR(MAX) = NULL`, `@DeviceIdentifier NVARCHAR(250) = NULL`, `@EnrolledBy NVARCHAR(150) = NULL`.

#### 2. `use_Auth_GetFaceBiometricByUserName`
- **Purpose:** Fetches the active 128D biometric vector for a user by Username or Email.
- **Parameters:** `@UserName NVARCHAR(150)`.

#### 3. `use_Auth_GetAllActiveFaceBiometrics`
- **Purpose:** Retrieves all active enrolled biometric profiles across all CMS users.

#### 4. `use_Auth_DeleteFaceBiometric`
- **Purpose:** Deactivates/removes the biometric profile for a user (`DELETE FROM tblUserBiometric WHERE UserId = @UserId`).
- **Parameters:** `@UserId BIGINT`.

#### 5. `use_Auth_UpdateBiometricLastAuthenticated`
- **Purpose:** Sets `LastAuthenticatedAt = GETDATE()` whenever a user successfully logs in via face scan.
- **Parameters:** `@BiometricId BIGINT`.

#### 6. `use_User_GetAll`
- **Purpose:** Returns the complete user list for the Users Management module.
- **Biometric Integration:** Performs a `LEFT JOIN [dbo].[tblUserBiometric]` where `IsActive = 1`. Returns:
  - `IsFaceEnrolled`: `BIT` (`1` if enrolled, else `0`)
  - `FaceEnrolledAt`: `DATETIME` (Enrollment timestamp)
- **Status Filtering:** Supports `@Status = 'FaceEnrolled'` and `@Status = 'FaceNotEnrolled'`.

---

## 4. Complete REST API Specifications

### API 1: Face Login Authentication
Authenticates a live facial scan against the registered profile in the database.
- **Endpoint:** `POST /api/auth/face-login`
- **HTTP Method:** `POST`
- **Content-Type:** `application/json`
- **Authorization:** Public (Anonymous)

#### Request Payload:
```json
{
  "userName": "admin",
  "liveFaceVector": [
    -0.082145, 0.124589, 0.045612, -0.061245, 0.083056,
    ... 128 floating point values ...
  ],
  "site": "anand-nagar"
}
```

#### Success Response (`HTTP 200 OK`):
```json
{
  "success": true,
  "message": "Biometric face verification successful. Access granted.",
  "data": {
    "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
    "refreshToken": "7a8b9c0d1e2f3a4b...",
    "user": {
      "userId": 1,
      "userName": "admin",
      "email": "admin@anandnagar.city",
      "role": "Administrator",
      "roleCode": "SUPER_ADMIN"
    },
    "modules": [
      {
        "moduleCode": "USERS",
        "moduleName": "User Management",
        "route": "/admin/users",
        "canView": true,
        "canAdd": true,
        "canEdit": true,
        "canDelete": true
      }
    ]
  },
  "statusCode": 200
}
```

#### Mismatch / Failure Response (`HTTP 401 Unauthorized`):
```json
{
  "success": false,
  "message": "Biometric authentication rejected by database: Face does not match the enrolled profile for this account.",
  "statusCode": 401
}
```

---

### API 2: Face Enrollment
Registers or updates a user's 128D FaceNet embedding into `tblUserBiometric`.
- **Endpoint:** `POST /api/auth/enroll-face`
- **HTTP Method:** `POST`
- **Content-Type:** `application/json`

#### Request Payload:
```json
{
  "userName": "admin",
  "biometricData": [
    -0.082145, 0.124589, 0.045612,
    ... 128 floating point values ...
  ],
  "snapshot": "data:image/jpeg;base64,/9j/4AAQSkZJRg...",
  "deviceInfo": "Chrome 128 on Windows 11"
}
```

#### Response (`HTTP 200 OK`):
```json
{
  "success": true,
  "message": "Face biometric profile enrolled successfully.",
  "data": "6",
  "statusCode": 200
}
```

---

### API 3: Biometric Status Check
Checks whether a given user has an active face profile enrolled in the database.
- **Endpoint:** `GET /api/auth/biometric-status?userName={userName}`
- **HTTP Method:** `GET`

#### Response (`HTTP 200 OK`):
```json
{
  "success": true,
  "data": {
    "isEnrolled": true,
    "biometricType": "FACELOCK_128D",
    "dateEnrolled": "2026-11-27T17:06:30Z",
    "snapshot": "data:image/jpeg;base64,...",
    "userName": "admin"
  },
  "statusCode": 200
}
```

---

### API 4: Revoke / Remove Face Enrollment
Deactivates and removes the biometric profile for a user.
- **Endpoint:** `DELETE /api/auth/enroll-face?userName={userName}`
- **HTTP Method:** `DELETE`

#### Response (`HTTP 200 OK`):
```json
{
  "success": true,
  "message": "FaceLock profile has been removed.",
  "statusCode": 200
}
```

---

### API 5: Users List with Biometric Status
Returns all CMS users including their biometric enrollment flag and timestamp.
- **Endpoint:** `GET /api/users?status=FaceEnrolled`
- **HTTP Method:** `GET`
- **Authorization:** `Bearer {JWT_TOKEN}` (Requires `USERS` module permission)

#### Response (`HTTP 200 OK`):
```json
{
  "success": true,
  "data": [
    {
      "userId": 1,
      "userName": "admin",
      "email": "admin@anandnagar.city",
      "roleName": "Administrator",
      "isFaceEnrolled": true,
      "faceEnrolledAt": "2026-11-27T17:06:30.937Z",
      "isActive": true
    },
    {
      "userId": 5,
      "userName": "Maheshgupta",
      "email": "mahesh.g@revalsys.com",
      "roleName": "Content Manager",
      "isFaceEnrolled": false,
      "faceEnrolledAt": null,
      "isActive": true
    }
  ],
  "statusCode": 200
}
```

---

## 5. Mathematical Face Matching & Vector Distance Metric

### FaceNet ResNet-34 Feature Representation
When the browser camera frames are processed by the deep neural network:
1. **Face Detection:** SSD MobileNet v1 identifies the face bounding box.
2. **Landmark Alignment:** 68 facial points align the eyes, nose bridge, and mouth horizontally.
3. **Deep Metric Embedding:** A 34-layer residual neural network transforms the normalized face image into a compact **128-dimensional hypersphere vector**:
   $$\vec{V} = [v_1, v_2, v_3, \dots, v_{128}], \quad \text{where } \|\vec{V}\|_2 = 1$$

### Euclidean Distance Metric Formula
The backend `.NET 9` service calculates the L2 Euclidean distance between the enrolled database vector $\vec{V}_{\text{enrolled}}$ and the live camera vector $\vec{V}_{\text{live}}$:

$$D = \sqrt{\sum_{i=1}^{128} \left( v_{\text{enrolled}, i} - v_{\text{live}, i} \right)^2}$$

### Threshold Classification Matrix
| Distance ($D$) | Match Quality | Authentication Outcome | Action |
| :---: | :---: | :---: | :--- |
| **$0.00 - 0.35$** | Identical / High Confidence | **APPROVED** | Genuine user confirmed. Issue JWT session. |
| **$0.36 - 0.48$** | Valid Facial Match | **APPROVED** | Verified with slight lighting/angle variance. |
| **$> 0.48$** | **Mismatch / Unauthorized** | **REJECTED (HTTP 401)** | Access denied. Face does not match database record. |
| **$0.65 - 1.25$** | Completely Different Person | **STRICTLY REJECTED** | Unauthorized access blocked. |

---

## 6. Frontend UI/UX Architecture

1. **Clean White Enterprise Design:**
   - Both the Password Login and FaceLock Biometric tabs share a consistent, modern white card layout (`#ffffff`).
   - Fixed segmented mode tabs at the top allow immediate one-click switching between **`[ 🔑 Password Login ]`** and **`[ 👁️ Biometric FaceLock ]`**.
   - An additional bottom link **`[ 🔑 Switch to Password Login ]`** ensures users are never trapped in the camera view.
2. **HD Camera Video Clarity:**
   - CRT scanline grid overlays have been removed.
   - Live video feed runs through an HD clarity filter:
     ```css
     filter: brightness(1.08) contrast(1.06) saturate(1.05);
     ```
   - Delivers bright, sharp, natural live video.
3. **Users Management Module Integration:**
   - **Metrics Bar:** Shows a quick stat pill: **FaceLock Registered: `X / Total`**. Clicking the pill filters the table instantly.
   - **Filter Dropdown:** Added options for `✓ FaceLock Registered` and `✕ FaceLock Not Enrolled`.
   - **Table Column:** Dedicated **FaceLock** column showing green check mark badges (`✓ Registered`) or grey badges (`✕ Not Enrolled`).
   - **Admin Management:** Administrators with `EDIT` permissions can revoke/reset a user's biometric registration directly from the Actions column.

---

## 7. Security Best Practices Implemented
- **No Raw Images Used for Authentication:** Only the 128-dimensional mathematical vector is used for matching. Even if database vectors were intercepted, original face photos cannot be reconstructed from 128 float values.
- **SQL Injection Immune:** All database queries run exclusively through strongly-typed parameterized ADO.NET stored procedures.
- **In-Place Updates:** Eliminates orphaned and duplicate biometric rows per user.
- **Client-Side Processing:** Facial feature extraction occurs locally inside the browser WebGL sandbox. No raw video frames are ever transmitted across the network.
