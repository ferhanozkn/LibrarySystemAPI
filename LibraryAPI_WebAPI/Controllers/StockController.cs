using AutoMapper;
using AutoMapper.QueryableExtensions;
using LibraryAPI.Application.Dtos.StockDtos;
using LibraryAPI.Application.Repositories.StockRepos;
using LibraryAPI.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryAPI_WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StockController : Controller
    {
        private readonly IWriteStockRepo writeStockRepo;
        private readonly IReadStockRepo readStockRepo;
        private readonly IMapper mapper;

        public StockController(IWriteStockRepo writeStockRepo, IReadStockRepo readStockRepo, IMapper mapper)
        {
            this.writeStockRepo = writeStockRepo;
            this.readStockRepo = readStockRepo;
            this.mapper = mapper;
        }

        [HttpGet("GetAllStocks")]
        public async Task<List<StockDto>> GetAll()
        {
            return await readStockRepo.Table.Include(a => a.Warehouse)
                .Include(a => a.Book)
                .ProjectTo<StockDto>(mapper.ConfigurationProvider)
                .ToListAsync();
        }

        [HttpGet("GetStockById")]
        public async Task<ActionResult<Stock>> GetStockById(Guid id)
        {
            var Stock = await readStockRepo.Table
                .Include(a => a.Book)
                .Where(a => a.Id == id)
                .FirstOrDefaultAsync();

            if (Stock == null)
                return NotFound(new { message = "Stock not found"});
            return Ok(Stock);
        }

        [HttpPost("AddStock")]
        public async Task<ActionResult<StockDto>> AddStock([FromBody] CreateStockDto model)
        {
            var entity = mapper.Map<Stock>(model);
            await writeStockRepo.AddAsync(entity);

            var createdDto = await readStockRepo.Table.Where(a => a.Id == entity.Id)
                .ProjectTo<StockDto>(mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();
            return CreatedAtAction(nameof(GetStockById), new {id = createdDto.Id}, createdDto);
        }

        [HttpPut("UpdateStock/{id:guid}")]
        public async Task<ActionResult<StockDto>> UpdateStock(Guid id,  [FromBody] UpdateStockDto model)
        {
            var existingStock = await readStockRepo.GetByIdAsync(id);
            if (existingStock == null)
                return NotFound(new { Message = "Stock not found" });
            mapper.Map(model, existingStock);
            await writeStockRepo.UpdateAsync(existingStock);
            var updatedDto = mapper.Map<StockDto>(existingStock);
            return Ok(new { message = "Stock updated successfully", data = updatedDto });
        }

        [HttpDelete("DeleteStock")]
        public async Task<IActionResult> DeleteStock(Guid id)
        {
            var deleteStock = await readStockRepo.GetByIdAsync(id);

            if(deleteStock != null)
            {
                var removed = writeStockRepo.RemoveById(id);
                if (!removed)
                    return StatusCode(500, new { message = "Failed to delete Stock" });
                else
                    return Ok(new { message = "Stock deleted successfully" });
            }
            return BadRequest();
        }
    }
}
