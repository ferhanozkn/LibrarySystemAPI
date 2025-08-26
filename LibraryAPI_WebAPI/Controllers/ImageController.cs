using AutoMapper;
using AutoMapper.QueryableExtensions;
using LibraryAPI.Application.Dtos.ImageDtos;
using LibraryAPI.Application.Repositories.ImageRepos;
using LibraryAPI.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryAPI_WebAPI.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class ImageController : Controller
    {
        private readonly IWriteImageRepo writeImageRepo;
        private readonly IReadImageRepo readImageRepo;
        private readonly IMapper mapper;

        public ImageController(IWriteImageRepo writeImageRepo, IReadImageRepo readImageRepo, IMapper mapper)
        {
            this.writeImageRepo = writeImageRepo;
            this.readImageRepo = readImageRepo;
            this.mapper = mapper;
        }

        [HttpGet("GetAllImages")]
        public async Task<List<Image>> GetAll()
        {
            return await readImageRepo.Table.Include(a => a.Book).ToListAsync();
        }

        [HttpGet("GetImageById")]
        public async Task<ActionResult<Image>> GetImageById(Guid id)
        {
            var book = await readImageRepo.Table.Where(a => a.Id == id).FirstOrDefaultAsync();

            if (book == null)
                return NotFound(new { message = "Image not found" });
            return Ok(book);
        }

        [HttpPost("AddImage")]
        public async Task<ActionResult<ImageDto>> AddImage([FromBody] CreateImageDto model)
        {
            var entity = mapper.Map<Image>(model);
            await writeImageRepo.AddAsync(entity);

            var createdDto = await readImageRepo.Table.Where(a => a.Id == entity.Id)
                .ProjectTo<ImageDto>(mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();
            return CreatedAtAction(nameof(GetImageById), new { id = createdDto.Id }, createdDto);
        }

        [HttpPut("UpdateImage/{id:guid}")]
        public async Task<ActionResult<ImageDto>> UpdateImage(Guid id, [FromBody] UpdateImageDto model)
        {
            var existingImage = await readImageRepo.GetByIdAsync(id);
            if (existingImage == null)
                return NotFound(new { Message = "Image not found" });
            mapper.Map(model, existingImage);
            await writeImageRepo.UpdateAsync(existingImage);
            var updatedDto = mapper.Map<ImageDto>(existingImage);
            return Ok(new { message = "Image updated successfully", data = updatedDto });
        }

        [HttpDelete("DeleteImage")]
        public async Task<IActionResult> DeleteImage(Guid id)
        {
            var deleteImage = await readImageRepo.GetByIdAsync(id);

            if (deleteImage != null)
            {
                var removed = writeImageRepo.RemoveById(id);
                if (!removed)
                    return StatusCode(500, new { message = "Failed to delete Image" });
                else
                    return Ok(new { message = "Image deleted successfully" });
            }
            return BadRequest();
        }
    }
}
