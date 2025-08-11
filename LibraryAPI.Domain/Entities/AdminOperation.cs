using LibraryAPI.Domain.Entities.Common;
using System.Text.Json.Serialization;

namespace LibraryAPI.Domain.Entities;

public class AdminOperation : BaseEntity
{
    public string ActionType { get; set; } = string.Empty; // e.g., "Create", "Update", "Delete"
    public DateTime ActionDateTime { get; set; } // Date and time when the action was performed
    public string TargetTable { get; set; } = string.Empty; // e.g., "Books", "Users", "BorrowRecords"
    public string Description { get; set; } = string.Empty; // Description of the action performed
    public Guid AdminId { get; set; } // Foreign key to the Admin who performed the operation
    [JsonIgnore]
    public Admin Admin { get; set; } // Navigation property to the Admin entity
}