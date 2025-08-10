using LibraryAPI.Domain.Entities.Common;
using Microsoft.EntityFrameworkCore;

namespace LibraryAPI.Application.Repositories
{
    public interface IRepository<T> where T : BaseEntity
    {
        DbSet<T> Table { get; }
    }
}
