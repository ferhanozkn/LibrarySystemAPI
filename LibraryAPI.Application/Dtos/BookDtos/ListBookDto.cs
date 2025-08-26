using LibraryAPI.Application.Dtos.AuthorDtos;
using LibraryAPI.Application.Dtos.CategoryDtos;
using LibraryAPI.Application.Dtos.ImageDtos;
using LibraryAPI.Application.Dtos.LanguageDtos;
using LibraryAPI.Application.Dtos.PublisherDtos;

namespace LibraryAPI.Application.Dtos.BookDtos
{
    public class ListBookDto
    {
        public string Title { get; set; }
        public string ISBN { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int PublishedYear { get; set; }
        public DateTime PublishedDate { get; set; }
        public LanguageDto Language { get; set; }
        public CategoryDto Category { get; set; }
        public PublisherDto Publisher { get; set; }
        public AuthorDto Author { get; set; }
        public ImageDto Image { get; set; }

    }
}
