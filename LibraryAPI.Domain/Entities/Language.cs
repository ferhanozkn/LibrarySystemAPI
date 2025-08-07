using LibraryAPI.Domain.Entities.Common;

namespace LibraryAPI.Domain.Entities;

public class Language : BaseEntity
{
    public string LangName { get; set; } = string.Empty;
    public string LangCode { get; set; } = string.Empty; // e.g., "EN" for English, "FR" for French

    public ICollection<Book> Books { get; set; } = new List<Book>();
}