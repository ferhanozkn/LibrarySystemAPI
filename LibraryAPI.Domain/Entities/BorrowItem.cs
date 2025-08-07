using LibraryAPI.Domain.Entities.Common;

namespace LibraryAPI.Domain.Entities;

public class BorrowItem : BaseEntity
{
    public Guid BookId { get; set; } // Foreign key to the Book entity
    public Book Book { get; set; } // Navigation property to the Book entity
    public Guid BorrowRecordId { get; set; } // Foreign key to the BorrowRecord entity
    public BorrowRecord BorrowRecord { get; set; } // Navigation property to the BorrowRecord entity
}