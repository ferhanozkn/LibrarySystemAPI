using LibraryAPI.Domain.Entities.Common;

namespace LibraryAPI.Domain.Entities;

public class Admin : BaseEntity
{
    public string? CurrentToken { get; set; }
    public DateTime? CurrentTokenExpiresAt { get; set; }
    public DateTime? CurrentTokenCreatedAt { get; set; }
    public DateTime? CurrentTokenRevokedAt { get; set; }
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpiresAt { get; set; }
    public DateTime? RefreshTokenCreatedAt { get; set; }
    public DateTime? RefreshTokenRevokedAt { get; set; }
    public string? RefreshTokenReplacedBy { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    
    public ICollection<AdminOperation> AdminOperations { get; set; } = new List<AdminOperation>();
}