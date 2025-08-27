using LibraryAPI.Application.Repositories.ImageRepos;
using LibraryAPI.Domain.Entities;
using LibraryAPI.Persistence.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryAPI.Persistence.Repositories.ImageRepos
{
    public class ReadImageRepo : ReadRepository<Image>, IReadImageRepo
    {
        public ReadImageRepo(AppDbContext context) : base(context)
        {
        }
    }
}
