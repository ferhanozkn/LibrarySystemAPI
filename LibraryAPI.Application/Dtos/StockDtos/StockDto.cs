namespace LibraryAPI.Application.Dtos.StockDtos;

public class StockDto
{
    public Guid Id { get; set; }
    public int StockQuantity { get; set; }
    public string StockStatus {get; set;}
}