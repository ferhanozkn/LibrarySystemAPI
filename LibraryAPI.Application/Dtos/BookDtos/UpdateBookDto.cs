namespace LibraryAPI.Application.Dtos.BookDtos;

public class UpdateBookDto
{
    public string Title { get; set; }
    public string ISBN { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int PublishedYear { get; set; }
    public DateTime PublishedDate { get; set; }
}