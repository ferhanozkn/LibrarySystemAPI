using LibraryAPI.Application.Repositories.LanguageRepos;
using LibraryAPI.Domain.Entities;
using LibraryAPI.Persistence.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryAPI.Persistence.Repositories.LanguageRepos
{
    public class ReadLanguageRepo : ReadRepository<Language>, IReadLanguageRepo
    {
        public ReadLanguageRepo(AppDbContext context) : base(context)
        {
        }
    }
}
