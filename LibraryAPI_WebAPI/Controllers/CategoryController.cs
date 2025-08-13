using AutoMapper;
using AutoMapper.QueryableExtensions;
using LibraryAPI.Application.Dtos.CategoryDtos;
using LibraryAPI.Application.Repositories.CategoryRepos;
using LibraryAPI.Domain.Entities;
using LibraryAPI.Persistence.Repositories.BookRepos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryAPI_WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : Controller
    {
        private readonly IWriteCategoryRepo writeCategoryRepo;
        private readonly IReadCategoryRepo readCategoryRepo;
        private readonly IMapper mapper;

        public CategoryController(IWriteCategoryRepo writeCategoryRepo, IReadCategoryRepo readCategoryRepo, IMapper mapper)
        {
            this.writeCategoryRepo = writeCategoryRepo;
            this.readCategoryRepo = readCategoryRepo;
            this.mapper = mapper;
        }

        [HttpGet("GetAllCategories")]
        public async Task<List<Category>> GetAll()
        {
            return await readCategoryRepo.Table.Include(a => a.Books).ToListAsync();
        }

        [HttpGet("GetCategoryById")]
        public async Task<ActionResult<Category>> GetCategoryById(Guid id)
        {
            var Category = await readCategoryRepo.Table.Where(a => a.Id == id).FirstOrDefaultAsync();

            if (Category == null)
                return NotFound(new { message = "Category not found" });
            return Ok(Category);
        }

        [HttpPost("AddCategory")]
        public async Task<ActionResult<CategoryDto>> AddCategory([FromBody] CreateCategoryDto model)
        {
            var entity = mapper.Map<Category>(model);
            await writeCategoryRepo.AddAsync(entity);

            var createdDto = await readCategoryRepo.Table.Where(a => a.Id == entity.Id)
                .ProjectTo<CategoryDto>(mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();
            return CreatedAtAction(nameof(GetCategoryById), new { id = createdDto.Id }, createdDto);
        }

        [HttpPut("UpdateCategory/{id:guid}")]
        public async Task<ActionResult<CategoryDto>> UpdateCategory(Guid id, [FromBody] UpdateCategoryDto model)
        {
            var existingCategory = await readCategoryRepo.GetByIdAsync(id);
            if (existingCategory == null)
                return NotFound(new { Message = "Category not found" });
            mapper.Map(model, existingCategory);
            await writeCategoryRepo.UpdateAsync(existingCategory);
            var updatedDto = mapper.Map<CategoryDto>(existingCategory);
            return Ok(new { message = "Category updated successfully", data = updatedDto });
        }

        [HttpDelete("DeleteCategory")]
        public async Task<IActionResult> DeleteCategory(Guid id)
        {
            var deleteCategory = await readCategoryRepo.GetByIdAsync(id);

            if (deleteCategory != null)
            {
                var removed = writeCategoryRepo.RemoveById(id);
                if (!removed)
                    return StatusCode(500, new { message = "Failed to delete category" });
                else
                    return Ok(new { message = "Category deleted successfully" });
            }
            return BadRequest();
        }
    }
}
