using LibraryAPI.Domain.Entities.Common;

namespace LibraryAPI.Domain.Entities;

public class Stock : BaseEntity
{
    public int StockQuantity { get; set; }
    public string StockStatus { get; set; }
    
    public Warehouse Warehouse { get; set; }
    public Guid WarehouseId{ get; set; }
    
    public Book Book { get; set; }
    public Guid BookId { get; set; }
}