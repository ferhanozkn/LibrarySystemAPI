using LibraryAPI.Application.Repositories.AdminRepos;
using LibraryAPI.Domain.Entities;
using LibraryAPI.Persistence.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryAPI.Persistence.Repositories.AdminRepos
{
    public class ReadAdminRepo : ReadRepository<Admin>, IReadAdminRepo
    {
        public ReadAdminRepo(AppDbContext context) : base(context)
        {
        }
    }
}
