using AutoMapper;
using AutoMapper.QueryableExtensions;
using LibraryAPI.Application.Dtos.PublisherDtos;
using LibraryAPI.Application.Repositories.PublisherRepos;
using LibraryAPI.Domain.Entities;
using LibraryAPI.Persistence.Repositories.BookRepos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryAPI_WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PublisherController : Controller
    {
        private readonly IWritePublisherRepo writePublisherRepo;
        private readonly IReadPublisherRepo readPublisherRepo;
        private readonly IMapper mapper;

        public PublisherController(IWritePublisherRepo writePublisherRepo, IReadPublisherRepo readPublisherRepo, IMapper mapper)
        {
            this.writePublisherRepo = writePublisherRepo;
            this.readPublisherRepo = readPublisherRepo;
            this.mapper = mapper;
        }

        [HttpGet("GetAllPublishers")]
        public async Task<List<Publisher>> GetAll()
        {
            return await readPublisherRepo.Table.Include(a => a.Books).ToListAsync();
        }

        [HttpGet("GetPublisherById")]
        public async Task<ActionResult<Publisher>> GetPublisherById(Guid id)
        {
            var book = await readPublisherRepo.Table.Where(a => a.Id == id).FirstOrDefaultAsync();

            if (book == null)
                return NotFound(new { message = "Publisher not found" });
            return Ok(book);
        }

        [HttpPost("AddPublisher")]
        public async Task<ActionResult<PublisherDto>> AddPublisher([FromBody] CreatePublisherDto model)
        {
            var entity = mapper.Map<Publisher>(model);
            await writePublisherRepo.AddAsync(entity);

            var createdDto = await readPublisherRepo.Table.Where(a => a.Id == entity.Id)
                .ProjectTo<PublisherDto>(mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();
            return CreatedAtAction(nameof(GetPublisherById), new { id = createdDto.Id }, createdDto);
        }

        [HttpPut("UpdatePublisher/{id:guid}")]
        public async Task<ActionResult<PublisherDto>> UpdatePublisher(Guid id, [FromBody] UpdatePublisherDto model)
        {
            var existingPublisher = await readPublisherRepo.GetByIdAsync(id);
            if (existingPublisher == null)
                return NotFound(new { Message = "Publisher not found" });
            mapper.Map(model, existingPublisher);
            await writePublisherRepo.UpdateAsync(existingPublisher);
            var updatedDto = mapper.Map<PublisherDto>(existingPublisher);
            return Ok(new { message = "Publisher updated successfully", data = updatedDto });
        }

        [HttpDelete("DeletePublisher")]
        public async Task<IActionResult> DeletePublisher(Guid id)
        {
            var deletePublisher = await readPublisherRepo.GetByIdAsync(id);

            if (deletePublisher != null)
            {
                var removed = writePublisherRepo.RemoveById(id);
                if (!removed)
                    return StatusCode(500, new { message = "Failed to delete Publisher" });
                else
                    return Ok(new { message = "Publisher deleted successfully" });
            }
            return BadRequest();
        }
    }
}
