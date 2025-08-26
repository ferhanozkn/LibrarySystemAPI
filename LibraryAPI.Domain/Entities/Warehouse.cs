using LibraryAPI.Domain.Entities.Common;

namespace LibraryAPI.Domain.Entities;

public class Warehouse : BaseEntity
{
    public string Name { get; set; }
    public string Address { get; set; }
    public string City { get; set; }
    public string Country { get; set; }
    public string CityCode { get; set; }
    public int Capacity { get; set; }
    public ICollection<Stock> Stocks { get; set; }
}