using LibraryAPI.Application.Repositories.AuthorRepos;
using LibraryAPI.Domain.Entities;
using LibraryAPI.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryAPI.Persistence.Repositories.AuthorRepos
{
    public class WriteAuthorRepo : WriteRepository<Author>, IWriteAuthorRepo
    {
        public WriteAuthorRepo(AppDbContext context) : base(context)
        {
        }
    }
}
