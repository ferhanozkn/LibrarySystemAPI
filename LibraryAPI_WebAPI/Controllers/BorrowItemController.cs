using AutoMapper;
using AutoMapper.QueryableExtensions;
using LibraryAPI.Application.Dtos.BorrowItemDtos;
using LibraryAPI.Application.Repositories.BorrowItemRepos;
using LibraryAPI.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryAPI_WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BorrowItemController : Controller
    {
        private readonly IWriteBorrowItemRepo writeBorrowItemRepo;
        private readonly IReadBorrowItemRepo readBorrowItemRepo;
        private readonly IMapper mapper;

        public BorrowItemController(IWriteBorrowItemRepo writeBorrowItemRepo, IReadBorrowItemRepo readBorrowItemRepo, IMapper mapper)
        {
            this.writeBorrowItemRepo = writeBorrowItemRepo;
            this.readBorrowItemRepo = readBorrowItemRepo;
            this.mapper = mapper;
        }

        [HttpGet("GetAllBorrowItems")]
        public async Task<List<BorrowItem>> GetAll()
        {
            return await readBorrowItemRepo.Table.ToListAsync();
        }

        [HttpGet("GetBorrowItemById")]
        public async Task<ActionResult<BorrowItem>> GetBorrowItemById(Guid id)
        {
            var book = await readBorrowItemRepo.Table.Where(a => a.Id == id).FirstOrDefaultAsync();

            if (book == null)
                return NotFound(new { message = "Borrow Item not found" });
            return Ok(book);
        }

        [HttpPost("AddBorrowItem")]
        public async Task<ActionResult<BorrowItemDto>> AddBook([FromBody] CreateBorrowItemDto model)
        {
            var entity = mapper.Map<BorrowItem>(model);
            await writeBorrowItemRepo.AddAsync(entity);

            var createdDto = await readBorrowItemRepo.Table.Where(a => a.Id == entity.Id)
                .ProjectTo<BorrowItem>(mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();
            return CreatedAtAction(nameof(GetBorrowItemById), new { id = createdDto.Id }, createdDto);
        }

        [HttpPut("UpdateBorrowItem")]
        public async Task<ActionResult<BorrowItemDto>> UpdateBorrowItem(Guid id, [FromBody] UpdateBorrowItemDto model)
        {
            var existingBook = await readBorrowItemRepo.GetByIdAsync(id);
            if (existingBook == null)
                return NotFound(new { Message = "Borrow Item not found" });
            mapper.Map(model, existingBook);
            var updatedDto = mapper.Map<BorrowItemDto>(model);
            return Ok(updatedDto + "Borrow Item updated successfully");
        }

        [HttpDelete("DeleteBorrowItem")]
        public async Task<IActionResult> DeleteBorrowItem(Guid id)
        {
            var deleteBorrowItem = await readBorrowItemRepo.GetByIdAsync(id);

            if (deleteBorrowItem != null)
            {
                var removed = writeBorrowItemRepo.RemoveById(id);
                if (!removed)
                    return StatusCode(500, new { message = "Failed to delete borrow item" });
                else
                    return Ok(new { message = "Borrow Item deleted successfully" });
            }
            return BadRequest();
        }
    }
}
