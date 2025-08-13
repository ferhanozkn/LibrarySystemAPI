using AutoMapper;
using AutoMapper.QueryableExtensions;
using LibraryAPI.Application.Dtos.LanguageDtos;
using LibraryAPI.Application.Repositories.LanguageRepos;
using LibraryAPI.Domain.Entities;
using LibraryAPI.Persistence.Repositories.BookRepos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryAPI_WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LanguageController : Controller
    {
        private readonly IWriteLanguageRepo writeLanguageRepo;
        private readonly IReadLanguageRepo readLanguageRepo;
        private readonly IMapper mapper;

        public LanguageController(IWriteLanguageRepo writeLanguageRepo, IReadLanguageRepo readLanguageRepo, IMapper mapper)
        {
            this.writeLanguageRepo = writeLanguageRepo;
            this.readLanguageRepo = readLanguageRepo;
            this.mapper = mapper;
        }

        [HttpGet("GetAllLanguages")]
        public async Task<List<Language>> GetAll()
        {
            return await readLanguageRepo.Table.Include(a => a.Books).ToListAsync();
        }

        [HttpGet("GetLanguageById")]
        public async Task<ActionResult<Language>> GetLanguageById(Guid id)
        {
            var Language = await readLanguageRepo.Table.Where(a => a.Id == id).FirstOrDefaultAsync();

            if (Language == null)
                return NotFound(new { message = "Language not found" });
            return Ok(Language);
        }

        [HttpPost("AddLanguage")]
        public async Task<ActionResult<LanguageDto>> AddLanguage([FromBody] CreateLanguageDto model)
        {
            var entity = mapper.Map<Language>(model);
            await writeLanguageRepo.AddAsync(entity);

            var createdDto = await readLanguageRepo.Table.Where(a => a.Id == entity.Id)
                .ProjectTo<LanguageDto>(mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();
            return CreatedAtAction(nameof(GetLanguageById), new { id = createdDto.Id }, createdDto);
        }

        [HttpPut("UpdateLanguage/{id:guid}")]
        public async Task<ActionResult<LanguageDto>> UpdateLanguage(Guid id, [FromBody] UpdateLanguageDto model)
        {
            var existingLanguage = await readLanguageRepo.GetByIdAsync(id);
            if (existingLanguage == null)
                return NotFound(new { Message = "Language not found" });
            mapper.Map(model, existingLanguage);
            await writeLanguageRepo.UpdateAsync(existingLanguage);
            var updatedDto = mapper.Map<LanguageDto>(existingLanguage);
            return Ok(new { message = "Language updated successfully", data = updatedDto });
        }

        [HttpDelete("DeleteLanguage")]
        public async Task<IActionResult> DeleteLanguage(Guid id)
        {
            var deleteLanguage = await readLanguageRepo.GetByIdAsync(id);

            if (deleteLanguage != null)
            {
                var removed = writeLanguageRepo.RemoveById(id);
                if (!removed)
                    return StatusCode(500, new { message = "Failed to delete Language" });
                else
                    return Ok(new { message = "Language deleted successfully" });
            }
            return BadRequest();
        }
    }
}
