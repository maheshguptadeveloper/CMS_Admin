namespace CMS_Admin.Models
{
    public class RefreshToken
    {
        public long RefreshTokenId { get; set; }
        public long UserId { get; set; }
        public string Token { get; set; } = string.Empty;
        public DateTime TokenExpiryDate { get; set; }
        public bool IsRevoked { get; set; } = false;
        public DateTime? RevokedDate { get; set; }
        public string? ReplacedByToken { get; set; }
        public string IPAddress { get; set; } = "127.0.0.1";
        public long? CreatedByUserId { get; set; }
        public string CreatedBy { get; set; } = "ADMIN";
        public DateTime DateCreated { get; set; } = DateTime.Now;
        public bool IsDeleted { get; set; } = false;
        public string Id { get; set; } = Guid.NewGuid().ToString();
    }
}

