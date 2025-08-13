using AutoMapper;
using AutoMapper.QueryableExtensions;
using LibraryAPI.Application.Dtos.AdminOperationDtos;
using LibraryAPI.Application.Repositories.AdminOperationRepos;
using LibraryAPI.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace LibraryAPI_WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminOperationController : Controller
    {
        private readonly IWriteAdminOperationRepo writeAdminOperationRepo;
        private readonly IReadAdminOperationRepo readAdminOperationRepo;
        private readonly IMapper mapper;
        public AdminOperationController(IWriteAdminOperationRepo writeAdminOperationRepo, IReadAdminOperationRepo readAdminOperationRepo, IMapper mapper)
        {
            this.writeAdminOperationRepo = writeAdminOperationRepo;
            this.readAdminOperationRepo = readAdminOperationRepo;
            this.mapper = mapper;
        }

        [HttpPost]
        public async Task<ActionResult<AdminOperationDto>> CreateAdminOperation([FromBody] CreateAdminOperationDto model)
        {
            // DTO -> Entity
            var entity = mapper.Map<AdminOperation>(model);

            // Kaydet
            await writeAdminOperationRepo.AddAsync(entity);

            // Tekrar oku ve DTO olarak döndür
            var createdDto = await readAdminOperationRepo.Table
                .Include(x => x.Admin)
                .Where(x => x.Id == entity.Id)
                .ProjectTo<AdminOperationDto>(mapper.ConfigurationProvider)
                .FirstAsync();

            return CreatedAtAction(nameof(GetAdminOperationById), new { id = createdDto.Id }, createdDto);
        }

        [HttpGet("GetAdminOperationById")]
        public async Task<ActionResult<AdminOperation>> GetAdminOperationById(Guid id)
        {
            var adminOperation = readAdminOperationRepo.Table
                .Include(x => x.Admin)
                .FirstOrDefaultAsync(x => x.Id == id);
            if (adminOperation == null)
            {
                return NotFound(new { message = "Admin operation not found" });
            }
            return Ok(adminOperation);
        }

        [HttpGet("GetAllAdminOperations")]
        public async Task<IList<AdminOperation>> GetAllAdminOperations()
        {
            return await readAdminOperationRepo.Table
                .Include(x => x.Admin)
                .ToListAsync();
        }

        [HttpPut("UpdateAdminOperation/{id:guid}")]
        public async Task<IActionResult> UpdateAdminOperation(Guid id, [FromBody] UpdateAdminOperationDto model)
        {
            var existingAdminOperation = await readAdminOperationRepo.GetByIdAsync(id);
            if (existingAdminOperation == null)
            {
                return NotFound(new { message = "Admin operation not found" });
            }
            mapper.Map(model, existingAdminOperation);
            await writeAdminOperationRepo.UpdateAsync(existingAdminOperation);
            return Ok(new { message = "Admin Operation updated successfully" });
        }

        [HttpDelete("DeleteAdminOperations")]
        public async Task<IActionResult> DeleteAdminOperation(Guid id)
        {
            var deleteAdminOperation = await readAdminOperationRepo.GetByIdAsync(id);

            if (deleteAdminOperation != null)
            {
                var removed = writeAdminOperationRepo.RemoveById(id);
                if (removed)
                {
                    return Ok(new { message = "Admin operation deleted successfully" });
                }
                else
                {
                    return StatusCode(500, new { message = "Failed to delete admin operation" });
                }
            }
            return NotFound(new { message = "Admin operation not found" });
        }
    }
}
