using AutoMapper;
using AutoMapper.QueryableExtensions;
using LibraryAPI.Application.Dtos.WarehouseDtos;
using LibraryAPI.Application.Repositories.WarehouseRepos;
using LibraryAPI.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryAPI_WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WarehouseController : Controller
    {
        private readonly IWriteWarehouseRepo writeWarehouseRepo;
        private readonly IReadWarehouseRepo readWarehouseRepo;
        private readonly IMapper mapper;

        public WarehouseController(IWriteWarehouseRepo writeWarehouseRepo, IReadWarehouseRepo readWarehouseRepo, IMapper mapper)
        {
            this.writeWarehouseRepo = writeWarehouseRepo;
            this.readWarehouseRepo = readWarehouseRepo;
            this.mapper = mapper;
        }

        [HttpGet("GetAllWarehouses")]
        public async Task<List<WarehouseDto>> GetAll()
        {
            return await readWarehouseRepo.Table.Include(a => a.Stocks)
                .ProjectTo<WarehouseDto>(mapper.ConfigurationProvider)
                .ToListAsync();
        }

        [HttpGet("GetWarehouseById")]
        public async Task<ActionResult<Warehouse>> GetWarehouseById(Guid id)
        {
            var Warehouse = await readWarehouseRepo.Table
                .Include(a => a.Stocks)
                .Where(a => a.Id == id)
                .FirstOrDefaultAsync();

            if (Warehouse == null)
                return NotFound(new { message = "Warehouse not found"});
            return Ok(Warehouse);
        }

        [HttpPost("AddWarehouse")]
        public async Task<ActionResult<WarehouseDto>> AddWarehouse([FromBody] CreateWarehouseDto model)
        {
            var entity = mapper.Map<Warehouse>(model);
            await writeWarehouseRepo.AddAsync(entity);

            var createdDto = await readWarehouseRepo.Table.Where(a => a.Id == entity.Id)
                .ProjectTo<WarehouseDto>(mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();
            return CreatedAtAction(nameof(GetWarehouseById), new {id = createdDto.Id}, createdDto);
        }

        [HttpPut("UpdateWarehouse/{id:guid}")]
        public async Task<ActionResult<WarehouseDto>> UpdateWarehouse(Guid id,  [FromBody] UpdateWarehouseDto model)
        {
            var existingWarehouse = await readWarehouseRepo.GetByIdAsync(id);
            if (existingWarehouse == null)
                return NotFound(new { Message = "Warehouse not found" });
            mapper.Map(model, existingWarehouse);
            await writeWarehouseRepo.UpdateAsync(existingWarehouse);
            var updatedDto = mapper.Map<WarehouseDto>(existingWarehouse);
            return Ok(new { message = "Warehouse updated successfully", data = updatedDto });
        }

        [HttpDelete("DeleteWarehouse")]
        public async Task<IActionResult> DeleteWarehouse(Guid id)
        {
            var deleteWarehouse = await readWarehouseRepo.GetByIdAsync(id);

            if(deleteWarehouse != null)
            {
                var removed = writeWarehouseRepo.RemoveById(id);
                if (!removed)
                    return StatusCode(500, new { message = "Failed to delete Warehouse" });
                else
                    return Ok(new { message = "Warehouse deleted successfully" });
            }
            return BadRequest();
        }
    }
}
