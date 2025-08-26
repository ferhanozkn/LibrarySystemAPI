using LibraryAPI.Application.Repositories.WarehouseRepos;
using LibraryAPI.Domain.Entities;
using LibraryAPI.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace LibraryAPI.Persistence.Repositories.WarehouseRepos;

public class WriteWarehouseRepo : WriteRepository<Warehouse>, IWriteWarehouseRepo
{
    public WriteWarehouseRepo(AppDbContext context) : base(context)
    {
    }
}