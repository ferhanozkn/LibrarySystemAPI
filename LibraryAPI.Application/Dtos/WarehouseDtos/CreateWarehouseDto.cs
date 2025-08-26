namespace LibraryAPI.Application.Dtos.WarehouseDtos;

public class CreateWarehouseDto
{
    public Guid WarehouseId { get; set; }
    public string Name { get; set; }
    public string Address { get; set; }
    public string City { get; set; }
    public string Country { get; set; }
    public string CityCode { get; set; }
    public int Capacity { get; set; }
}