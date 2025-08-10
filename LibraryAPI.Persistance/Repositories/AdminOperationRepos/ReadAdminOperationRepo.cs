using LibraryAPI.Application.Repositories.AdminOperationRepos;
using LibraryAPI.Domain.Entities;
using LibraryAPI.Persistence.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryAPI.Persistence.Repositories.AdminOperationRepos
{
    public class ReadAdminOperationRepo : ReadRepository<AdminOperation>, IReadAdminOperationRepo
    {
        public ReadAdminOperationRepo(AppDbContext context) : base(context)
        {
        }
    }
}
