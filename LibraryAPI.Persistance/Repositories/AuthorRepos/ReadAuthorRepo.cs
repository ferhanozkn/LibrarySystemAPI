using LibraryAPI.Application.Repositories.AuthorRepos;
using LibraryAPI.Domain.Entities;
using LibraryAPI.Persistence.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryAPI.Persistence.Repositories.AuthorRepos
{
    public class ReadAuthorRepo : ReadRepository<Author>, IReadAuthorRepo
    {
        public ReadAuthorRepo(AppDbContext context) : base(context)
        {
        }
    }
}
