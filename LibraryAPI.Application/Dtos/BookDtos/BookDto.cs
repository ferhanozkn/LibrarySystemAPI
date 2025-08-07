namespace LibraryAPI.Application.Dtos.BookDtos;

public class BookDto
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public string ISBN { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int PublishedYear { get; set; }
    public DateTime PublishedDate { get; set; }
}