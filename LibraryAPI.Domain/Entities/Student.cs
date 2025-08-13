using LibraryAPI.Domain.Entities.Common;

namespace LibraryAPI.Domain.Entities;

public class Student : BaseEntity
{
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpiryTime { get; set; }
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