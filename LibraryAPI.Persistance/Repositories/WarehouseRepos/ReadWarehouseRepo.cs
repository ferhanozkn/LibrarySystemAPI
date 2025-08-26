using LibraryAPI.Application.Repositories.WarehouseRepos;
using LibraryAPI.Domain.Entities;
using LibraryAPI.Persistence.Contexts;

namespace LibraryAPI.Persistence.Repositories.WarehouseRepos;

public class ReadWarehouseRepo : ReadRepository<Warehouse>, IReadWarehouseRepo
{
    public ReadWarehouseRepo(AppDbContext context) : base(context)
    {
    }
}