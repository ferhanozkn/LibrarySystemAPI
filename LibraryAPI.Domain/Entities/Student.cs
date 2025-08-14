using LibraryAPI.Domain.Entities.Common;

namespace LibraryAPI.Domain.Entities;

public class Student : BaseEntity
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
    public string Password { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public string PhoneNumber { get; set; } = string.Empty;

    public string StudentNumber { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public int YearOfStudy { get; set; } 
    public DateTime RegistrationDate { get; set; }
    public ICollection<BorrowRecord> BorrowRecords { get; set; }
}