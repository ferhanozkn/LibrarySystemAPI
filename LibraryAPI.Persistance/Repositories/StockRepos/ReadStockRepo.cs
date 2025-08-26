using LibraryAPI.Application.Repositories.StockRepos;
using LibraryAPI.Domain.Entities;
using LibraryAPI.Persistence.Contexts;

namespace LibraryAPI.Persistence.Repositories.StockRepos;

public class ReadStockRepo : ReadRepository<Stock>, IReadStockRepo
{
    public ReadStockRepo(AppDbContext context) : base(context)
    {
    }
}