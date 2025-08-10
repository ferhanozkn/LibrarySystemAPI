using AutoMapper;
using AutoMapper.QueryableExtensions;
using LibraryAPI.Application.Abstractions;
using LibraryAPI.Application.Dtos.AdminOperationDtos;
using LibraryAPI.Application.Repositories.AdminOperationRepos;
using LibraryAPI.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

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
            var entity =mapper.Map<AdminOperation>(model);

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

        [HttpGet("{id}")]
        public Task<AdminOperation> GetAdminOperationById(Guid id)
        {
            return readAdminOperationRepo.GetByIdAsync(id);
        }

        [HttpPost]
        public async Task<ActionResult<AdminOperation>> CreateAdminOperation([FromBody] AdminOperation adminOperation)
        {
            var createdAdminOperation = await writeAdminOperationRepo.AddAsync(adminOperation);
            return CreatedAtAction(nameof(GetAdminOperationById), new { id = createdAdminOperation.Id }, createdAdminOperation);
        }
    }
}
