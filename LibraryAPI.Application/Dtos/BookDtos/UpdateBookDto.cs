namespace LibraryAPI.Application.Dtos.BookDtos;

public class UpdateBookDto
{
    public Guid CategoryId { get; set; }
    public Guid PublisherId { get; set; }
    public Guid AuthorId { get; set; }
    public Guid LanguageId { get; set; }
    public Guid ImageId { get; set; }
    public Guid StockId { get; set; }
    public string Title { get; set; }
    public string ISBN { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int PublishedYear { get; set; }
    public DateTime PublishedDate { get; set; }
}