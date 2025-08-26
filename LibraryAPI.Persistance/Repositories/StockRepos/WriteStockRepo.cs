using LibraryAPI.Application.Repositories.StockRepos;
using LibraryAPI.Domain.Entities;
using LibraryAPI.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace LibraryAPI.Persistence.Repositories.StockRepos;

public class WriteStockRepo : WriteRepository<Stock>, IWriteStockRepo
{
    public WriteStockRepo(AppDbContext context) : base(context)
    {
    }
}