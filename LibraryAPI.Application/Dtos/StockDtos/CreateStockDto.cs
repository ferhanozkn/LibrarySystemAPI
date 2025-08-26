namespace LibraryAPI.Application.Dtos.StockDtos;

public class CreateStockDto
{
    public Guid WarehouseId { get; set; }
    public string ISBN { get; set; }
    public int StockQuantity { get; set; }
    public string StockStatus { get; set; }
}