using AutoMapper;
using AutoMapper.QueryableExtensions;
using LibraryAPI.Application.Dtos.AuthorDtos;
using LibraryAPI.Application.Repositories;
using LibraryAPI.Application.Repositories.AuthorRepos;
using LibraryAPI.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryAPI_WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorController : Controller
    {
        private readonly IWriteAuthorRepo _writeAuthorRepository;
        private readonly IReadAuthorRepo _readAuthorRepository;
        private readonly IMapper _mapper;

        public AuthorController(IWriteAuthorRepo writeAuthorRepository, IReadAuthorRepo readAuthorRepository, IMapper mapper)
        {
            _writeAuthorRepository = writeAuthorRepository;
            _readAuthorRepository = readAuthorRepository;
            _mapper = mapper;
        }

        [HttpGet("GetAllAuthors")]
        public async Task<List<Author>> GetAll()
        {
            return await _readAuthorRepository.Table.Include(a => a.Books).ToListAsync();
        }

        [HttpGet("GetAuthorById")]

        public async Task<ActionResult<Author>> GetAuthorById(Guid id)
        {
            var author = await _readAuthorRepository.Table
                .Include(a => a.Books)
                .Where(a => a.Id == id)
                .FirstOrDefaultAsync();
            if (author == null)
            {
                return NotFound(new { message = "Author not found" });
            }
            return Ok(author);
        }

        [HttpPost("AddAuthor")]
        public async Task<ActionResult<AuthorDto>> AddAuthor([FromBody] CreateAuthorDto author)
        {
            var entity = _mapper.Map<Author>(author);
            await _writeAuthorRepository.AddAsync(entity);

            var createdDto = await _readAuthorRepository.Table
                .Where(a => a.Id == entity.Id)
                .ProjectTo<AuthorDto>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();

            return CreatedAtAction(nameof(GetAuthorById), new { id = createdDto.Id }, createdDto);
        }
    }
}
