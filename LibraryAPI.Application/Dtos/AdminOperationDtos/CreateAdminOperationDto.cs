namespace LibraryAPI.Application.Dtos.AdminOperationDtos;

public class CreateAdminOperationDto
{
    public Guid AdminId { get; set; } // ID of the admin who performed the operation
    public string ActionType { get; set; } = string.Empty; // e.g., "Create", "Update", "Delete"
    public DateTime ActionDateTime { get; set; } // Date and time when the action was performed
    public string TargetTable { get; set; } = string.Empty; // e.g., "Books", "Users", "BorrowRecords"
    public string Description { get; set; } = string.Empty; // Description of the action performed
}