using LibraryAPI.Application.Repositories.BookRepos;
using LibraryAPI.Domain.Entities;
using LibraryAPI.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryAPI.Persistence.Repositories.BookRepos
{
    public class WriteBookRepo : WriteRepository<Book>, IWriteBookRepo
    {
        public WriteBookRepo(AppDbContext context) : base(context)
        {
        }
    }
}
