namespace LibraryAPI.Application.Dtos.BorrowItemDtos;

public class BorrowItemDto
{
    public Guid Id { get; set; }
    public Guid BookId { get; set; } // Foreign key to the Book entity
    public Guid BorrowRecordId { get; set; } // Foreign key to the BorrowRecord entity
}