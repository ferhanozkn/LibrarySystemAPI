using LibraryAPI.Domain.Entities.Common;
namespace LibraryAPI.Domain.Entities
{
    public class Image : BaseEntity
    {
        public string ImageUrl { get; set; }
        public string Extension { get; set; }
        public Book Book { get; set; }
        public Guid BookId { get; set; }
    }
}
