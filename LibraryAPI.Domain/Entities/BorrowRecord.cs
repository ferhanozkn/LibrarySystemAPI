using LibraryAPI.Domain.Entities.Common;

namespace LibraryAPI.Domain.Entities;

public class BorrowRecord : BaseEntity
{
    public DateTime BorrowDate { get; set; }
    public DateTime ReturnedDate { get; set; }
    public string Status { get; set; } = string.Empty; // e.g., "Borrowed", "Returned", "Overdue"
    public Student Student { get; set; }
    public Guid StudentId { get; set; }
    public ICollection<BorrowItem> BorrowItems { get; set; }
}