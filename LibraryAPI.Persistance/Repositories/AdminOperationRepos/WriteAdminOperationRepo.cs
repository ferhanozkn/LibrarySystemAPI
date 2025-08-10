using LibraryAPI.Application.Repositories.AdminOperationRepos;
using LibraryAPI.Domain.Entities;
using LibraryAPI.Persistence.Contexts;

namespace LibraryAPI.Persistence.Repositories.AdminOperationRepos
{
    public class WriteAdminOperationRepo : WriteRepository<AdminOperation>, IWriteAdminOperationRepo
    {
        public WriteAdminOperationRepo(AppDbContext context) : base(context)
        {
        }
    }
}
