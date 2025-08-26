using LibraryAPI.Domain.Entities.Common;

namespace LibraryAPI.Domain.Entities;

public class Book : BaseEntity
{
    public string Title { get; set; }
    public string ISBN { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int PublishedYear { get; set; }
    public DateTime PublishedDate { get; set; }
    public Category Category { get; set; }
    public Guid CategoryId { get; set; }
    public Publisher Publisher { get; set; }
    public Guid PublisherId { get; set; }
    public Author Author { get; set; }
    public Guid AuthorId { get; set; }
    public Language Language{ get; set; }
    public Guid LanguageId { get; set; }
    
    public ICollection<Stock> Stocks { get; set; }
    public ICollection<BorrowItem> BorrowItems { get; set; }
    public ICollection<Image> Images { get; set; }
}