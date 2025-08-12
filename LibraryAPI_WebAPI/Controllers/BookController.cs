using AutoMapper;
using AutoMapper.QueryableExtensions;
using LibraryAPI.Application.Dtos.BookDtos;
using LibraryAPI.Application.Repositories.BookRepos;
using LibraryAPI.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryAPI_WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookController : Controller
    {
        private readonly IWriteBookRepo writeBookRepo;
        private readonly IReadBookRepo readBookRepo;
        private readonly IMapper mapper;

        public BookController(IWriteBookRepo writeBookRepo, IReadBookRepo readBookRepo, IMapper mapper)
        {
            this.writeBookRepo = writeBookRepo;
            this.readBookRepo = readBookRepo;
            this.mapper = mapper;
        }

        [HttpGet("GetAllBooks")]
        public async Task<List<Book>> GetAll()
        {
            return await readBookRepo.Table.Include(a => a.BorrowItems).ToListAsync();
        }

        [HttpGet("GetBookById")]
        public async Task<ActionResult<Book>> GetBookById(Guid id)
        {
            var book = await readBookRepo.Table
                .Include(a => a.BorrowItems)
                .Where(a => a.Id == id)
                .FirstOrDefaultAsync();

            if (book == null)
                return NotFound(new { message = "Book not found"});
            return Ok(book);
        }

        [HttpPost("AddBook")]
        public async Task<ActionResult<BookDto>> AddBook([FromBody] CreateBookDto model)
        {
            var entity = mapper.Map<Book>(model);
            await writeBookRepo.AddAsync(entity);

            var createdDto = await readBookRepo.Table.Where(a => a.Id == entity.Id)
                .ProjectTo<BookDto>(mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();
            return CreatedAtAction(nameof(GetBookById), new {id = createdDto.Id}, createdDto);
        }

        [HttpPut("UpdateBook")]
        public async Task<ActionResult<BookDto>> UpdateBook(Guid id,  [FromBody] UpdateBookDto model)
        {
            var existingBook = await readBookRepo.GetByIdAsync(id);
            if (existingBook == null)
                return NotFound(new { Message = "Book not found" });
            mapper.Map(model, existingBook);
            var updatedDto = mapper.Map<BookDto>(model);
            return Ok(updatedDto + "Book updated successfully");
        }

        [HttpDelete("DeleteBook")]
        public async Task<IActionResult> DeleteBook(Guid id)
        {
            var deleteBook = await readBookRepo.GetByIdAsync(id);

            if(deleteBook != null)
            {
                var removed = writeBookRepo.RemoveById(id);
                if (!removed)
                    return StatusCode(500, new { message = "Failed to delete book" });
                else
                    return Ok(new { message = "Book deleted successfully" });
            }
            return BadRequest();
        }
    }
}
