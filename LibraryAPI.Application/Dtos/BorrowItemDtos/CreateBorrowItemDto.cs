namespace LibraryAPI.Application.Dtos.BorrowItemDtos;

public class CreateBorrowItemDto
{
    public Guid BookId { get; set; } // Foreign key to the Book entity
    public Guid BorrowRecordId { get; set; } // Foreign key to the BorrowRecord entity
}