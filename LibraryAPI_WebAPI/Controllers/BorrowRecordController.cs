using AutoMapper;
using AutoMapper.QueryableExtensions;
using LibraryAPI.Application.Dtos.BorrowRecordDtos;
using LibraryAPI.Application.Repositories.BorrowRecordRepos;
using LibraryAPI.Domain.Entities;
using LibraryAPI.Persistence.Repositories.BookRepos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryAPI_WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BorrowRecordController : Controller
    {
        private readonly IWriteBorrowRecordRepo writeBorrowRecordRepo;
        private readonly IReadBorrowRecordRepo readBorrowRecordRepo;
        private readonly IMapper mapper;

        public BorrowRecordController(IWriteBorrowRecordRepo writeBorrowRecordRepo, IReadBorrowRecordRepo readBorrowRecordRepo, IMapper mapper)
        {
            this.writeBorrowRecordRepo = writeBorrowRecordRepo;
            this.readBorrowRecordRepo = readBorrowRecordRepo;
            this.mapper = mapper;
        }

        [HttpGet("GetAllBorrowRecords")]
        public async Task<List<BorrowRecord>> GetAll()
        {
            return await readBorrowRecordRepo.Table.Include(a => a.BorrowItems).ToListAsync();
        }

        [HttpGet("GetBorrowRecordById")]
        public async Task<ActionResult<BorrowRecord>> GetBorrowRecordById(Guid id)
        {
            var book = await readBorrowRecordRepo.Table.Where(a => a.Id == id).FirstOrDefaultAsync();

            if (book == null)
                return NotFound(new { message = "Borrow Record not found" });
            return Ok(book);
        }

        [HttpPost("AddBorrowRecord")]
        public async Task<ActionResult<BorrowRecordDto>> AddBook([FromBody] CreateBorrowRecordDto model)
        {
            var entity = mapper.Map<BorrowRecord>(model);
            await writeBorrowRecordRepo.AddAsync(entity);

            var createdDto = await readBorrowRecordRepo.Table.Where(a => a.Id == entity.Id)
                .ProjectTo<BorrowRecordDto>(mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();
            return CreatedAtAction(nameof(GetBorrowRecordById), new { id = createdDto.Id }, createdDto);
        }

        [HttpPut("UpdateBorrowRecord/{id:guid}")]
        public async Task<ActionResult<BorrowRecordDto>> UpdateBorrowRecord(Guid id, [FromBody] UpdateBorrowRecordDto model)
        {
            var existingBorrowRecord = await readBorrowRecordRepo.GetByIdAsync(id);
            if (existingBorrowRecord == null)
                return NotFound(new { Message = "Borrow Record not found" });
            mapper.Map(model, existingBorrowRecord);
            await writeBorrowRecordRepo.UpdateAsync(existingBorrowRecord);
            var updatedDto = mapper.Map<BorrowRecordDto>(existingBorrowRecord);
            return Ok(new { message = "Borrow Record updated successfully", data = updatedDto });
        }

        [HttpDelete("DeleteBorrowRecord")]
        public async Task<IActionResult> DeleteBorrowRecord(Guid id)
        {
            var deleteBorrowRecord = await readBorrowRecordRepo.GetByIdAsync(id);

            if (deleteBorrowRecord != null)
            {
                var removed = writeBorrowRecordRepo.RemoveById(id);
                if (!removed)
                    return StatusCode(500, new { message = "Failed to delete borrow record" });
                else
                    return Ok(new { message = "Borrow Record deleted successfully" });
            }
            return BadRequest();
        }
    }
}
