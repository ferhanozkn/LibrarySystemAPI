namespace LibraryAPI.Application.Dtos.BorrowRecordDtos;

public class BorrowRecordDto
{
    public Guid Id { get; set; }
    public DateTime BorrowDate { get; set; }
    public DateTime ReturnedDate { get; set; }
    public string Status { get; set; } = string.Empty; // e.g., "Borrowed", "Returned", "Overdue"
    public Guid StudentId { get; set; }
}