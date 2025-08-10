using LibraryAPI.Application.Repositories.AdminRepos;
using LibraryAPI.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace LibraryAPI_WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : Controller
    {
        private readonly IReadAdminRepo _readAdminRepo;
        private readonly IWriteAdminRepo _writeAdminRepo;

        public AdminController(IWriteAdminRepo writeAdminRepo, IReadAdminRepo readAdminRepo)
        {
            _writeAdminRepo = writeAdminRepo;
            _readAdminRepo = readAdminRepo;
        }

        [HttpGet("GetAllAdmins")]
        public IQueryable<Admin> GetAllAdmins()
        {
            return _readAdminRepo.GetAll();
        }

        [HttpGet("GetAdminById/{id}")]
        public Task<Admin> GetAdminById(Guid id)
        {
            return _readAdminRepo.GetByIdAsync(id);
        }

        [HttpPost("AddAdmin")]
        public async Task<Admin> AddAdmin([FromBody] Admin admin)
        {
            return await _writeAdminRepo.AddAsync(admin);
        }


    }
}
