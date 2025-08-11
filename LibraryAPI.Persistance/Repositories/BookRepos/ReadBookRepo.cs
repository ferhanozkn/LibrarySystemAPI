using LibraryAPI.Application.Repositories.BookRepos;
using LibraryAPI.Domain.Entities;
using LibraryAPI.Persistence.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryAPI.Persistence.Repositories.BookRepos
{
    public class ReadBookRepo : ReadRepository<Book>, IReadBookRepo
    {
        public ReadBookRepo(AppDbContext context) : base(context)
        {
        }
    }
}
