using LibraryAPI.Domain.Entities.Common;

namespace LibraryAPI.Domain.Entities;

public class Author : BaseEntity
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Citizenship { get; set; } = string.Empty;

    public ICollection<Book> Books { get; set; }
}