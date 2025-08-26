namespace LibraryAPI.Application.Dtos.StockDtos;

public class UpdateStockDto
{
    public Guid WarehouseId { get; set; }
    public Guid BookId { get; set; }
    public int StockQuantity { get; set; }
    public string StockStatus { get; set; }
}