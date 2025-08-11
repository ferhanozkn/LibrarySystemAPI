using LibraryAPI.Application.Repositories.CategoryRepos;
using LibraryAPI.Domain.Entities;
using LibraryAPI.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryAPI.Persistence.Repositories.CategoryRepos
{
    public class WriteCategoryRepo : WriteRepository<Category>, IWriteCategoryRepo
    {
        public WriteCategoryRepo(AppDbContext context) : base(context)
        {
        }
    }
}
