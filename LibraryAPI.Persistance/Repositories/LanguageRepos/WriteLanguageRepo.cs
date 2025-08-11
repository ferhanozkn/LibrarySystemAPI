using LibraryAPI.Application.Repositories.LanguageRepos;
using LibraryAPI.Domain.Entities;
using LibraryAPI.Persistence.Contexts;

namespace LibraryAPI.Persistence.Repositories.LanguageRepos
{
    public class WriteLanguageRepo : WriteRepository<Language>, IWriteLanguageRepo
    {
        public WriteLanguageRepo(AppDbContext context) : base(context)
        {
        }
    }
}
