namespace CMS_Admin.Models
{
    public class LoginRequest
    {
        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class RefreshTokenRequest
    {
        public string RefreshToken { get; set; } = string.Empty;
    }

    public class AuthResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? AccessToken { get; set; }
        public string? RefreshToken { get; set; }
        public DateTime? TokenExpiresAt { get; set; }
        public UserProfileDto? User { get; set; }
        public List<ModuleItem>? Modules { get; set; }
    }

    public class UserProfileDto
    {
        public long UserId { get; set; }
        public string Id { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? MobileNumber { get; set; }
        public long RoleId { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public string RoleCode { get; set; } = string.Empty;
        public long CompanyId { get; set; }
        public int? SiteId { get; set; }
        public string? ProfileImage { get; set; }
    }

    public class ApiResponse<T>
    {
        public bool Success { get; set; } = true;
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }
        public int StatusCode { get; set; } = 200;
        public DateTime Timestamp { get; set; } = DateTime.Now;
    }

    public class EnrollFaceRequest
    {
        public string UserName { get; set; } = string.Empty;
        public string BiometricType { get; set; } = "FACELOCK_128D";
        public List<float> BiometricData { get; set; } = new List<float>();
        public string? Snapshot { get; set; }
        public string? DeviceIdentifier { get; set; }
    }

    public class FaceLoginRequest
    {
        public string? UserName { get; set; }
        public List<float> BiometricData { get; set; } = new List<float>();
        public string? DeviceIdentifier { get; set; }
        public bool LivenessVerified { get; set; } = false;
        public int BlinkCount { get; set; } = 0;
    }

    public class UserBiometricRecord
    {
        public long BiometricId { get; set; }
        public long UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string BiometricType { get; set; } = string.Empty;
        public string BiometricDataJson { get; set; } = string.Empty;
        public string? SnapshotData { get; set; }
        public string? DeviceIdentifier { get; set; }
        public bool IsActive { get; set; }
        public DateTime DateEnrolled { get; set; }
        public DateTime? LastAuthenticatedAt { get; set; }
    }

    public class BiometricStatusResponse
    {
        public bool IsEnrolled { get; set; }
        public string? BiometricType { get; set; }
        public DateTime? DateEnrolled { get; set; }
        public string? Snapshot { get; set; }
        public string? UserName { get; set; }
    }

    public class BiometricAuditLogDto
    {
        public long AuditId { get; set; }
        public long? UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string AttemptType { get; set; } = "FACELOCK_LOGIN";
        public bool IsSuccess { get; set; }
        public double? DistanceScore { get; set; }
        public double MatchThreshold { get; set; } = 0.48;
        public bool LivenessVerified { get; set; }
        public string? FailureReason { get; set; }
        public string? ClientIp { get; set; }
        public string? DeviceIdentifier { get; set; }
        public DateTime AttemptedAt { get; set; }
    }
}

