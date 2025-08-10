using LibraryAPI.Application.Repositories.AdminRepos;
using LibraryAPI.Domain.Entities;
using LibraryAPI.Persistence.Contexts;
using LibraryAPI.Persistence.Repositories;

namespace LibraryAPI.Persistence.Repositories.AdminRepos
{
    internal class WriteAdminRepo : WriteRepository<Admin>, IWriteAdminRepo
    {
        public WriteAdminRepo(AppDbContext context) : base(context)
        {
        }
    }
}
