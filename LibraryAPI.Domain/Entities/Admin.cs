using LibraryAPI.Domain.Entities.Common;

namespace LibraryAPI.Domain.Entities;

public class Admin : BaseEntity
{
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpiryTime { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    
    public ICollection<AdminOperation> AdminOperations { get; set; } = new List<AdminOperation>();
}