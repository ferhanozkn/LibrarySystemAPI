using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryAPI.Application.Dtos.ImageDtos
{
    public class ImageDto
    {
        public Guid Id { get; set; }
        public string ImageUrl { get; set; }
        public string Extension { get; set; }
    }
}
