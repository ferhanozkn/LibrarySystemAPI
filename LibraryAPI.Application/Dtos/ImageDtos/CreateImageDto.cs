using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryAPI.Application.Dtos.ImageDtos
{
    public class CreateImageDto
    {
        public Guid BookId { get; set; }
        public string ImageUrl { get; set; }
        public string Extension { get; set; }
    }
}
