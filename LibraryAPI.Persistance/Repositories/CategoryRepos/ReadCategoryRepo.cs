using LibraryAPI.Application.Repositories.CategoryRepos;
using LibraryAPI.Domain.Entities;
using LibraryAPI.Persistence.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryAPI.Persistence.Repositories.CategoryRepos
{
    public class ReadCategoryRepo : ReadRepository<Category>, IReadCategoryRepo
    {
        public ReadCategoryRepo(AppDbContext context) : base(context)
        {
        }
    }
}
