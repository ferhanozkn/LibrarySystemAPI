using AutoMapper;
using AutoMapper.QueryableExtensions;
using LibraryAPI.Application.Dtos.AdminDtos;
using LibraryAPI.Application.Repositories.AdminRepos;
using LibraryAPI.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryAPI_WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AdminController : Controller
    {
        private readonly IReadAdminRepo _readAdminRepo;
        private readonly IWriteAdminRepo _writeAdminRepo;
        private readonly IMapper _mapper;

        public AdminController(IWriteAdminRepo writeAdminRepo, IReadAdminRepo readAdminRepo, IMapper mapper)
        {
            _writeAdminRepo = writeAdminRepo;
            _readAdminRepo = readAdminRepo;
            _mapper = mapper;
        }


        [HttpGet("GetAllAdmins")]
        public async Task<IList<Admin>> GetAllAdmins()
        {
            return await _readAdminRepo.Table.Include(x => x.AdminOperations)
                .ToListAsync();
        }

        [HttpGet("GetAdminById")]
        public async Task<ActionResult<Admin>> GetAdminById(Guid id)
        {
            var admin = await _readAdminRepo.Table.Include(x => x.AdminOperations)
                .FirstOrDefaultAsync(x => x.Id == id);
            if(admin == null)
            {
                return NotFound(new { message = "Admin not found" });
            }
            return Ok(admin);
        }

        [HttpPost("AddAdmin")]
        public async Task<ActionResult<AdminDto>> AddAdmin([FromBody] CreateAdminDto model)
        {
            var entity = _mapper.Map<Admin>(model);

            await _writeAdminRepo.AddAsync(entity);

            var createdDto = await _readAdminRepo.Table
                .Where(x => x.Id == entity.Id)
                .ProjectTo<AdminDto>(_mapper.ConfigurationProvider)
                .FirstAsync();

            return CreatedAtAction(nameof(GetAdminById), new { id = createdDto.Id }, createdDto);
        }

        [HttpPut("UpdateAdminById/{id:guid}")]
        public async Task<IActionResult> UpdateAdmin(Guid id, [FromBody] UpdateAdminDto model)
        {
            var admin = await _readAdminRepo.GetByIdAsync(id);
            if (admin == null)
            {
                return NotFound();
            }
            _mapper.Map(model, admin);
            await _writeAdminRepo.UpdateAsync(admin);
            return Ok(new { message = "Admin updated successfully" });
        }

        [HttpDelete("DeleteAdmin")]
        public async Task<IActionResult> DeleteAdmin(Guid id)
        {
            var deleteAdmin = await _readAdminRepo.GetByIdAsync(id);

            if (deleteAdmin != null)
            {
                var removed = _writeAdminRepo.RemoveById(id);
                if (!removed)
                {
                    return BadRequest(new { message = "Failed to delete admin" });
                }
                return Ok(new { message = "Admin deleted successfully" });
            }
            return Ok(new { message = "Admin not found" });
        }
    }
}
