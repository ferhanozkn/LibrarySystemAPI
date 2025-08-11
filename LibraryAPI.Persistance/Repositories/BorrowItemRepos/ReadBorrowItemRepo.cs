using LibraryAPI.Application.Repositories.BorrowItemRepos;
using LibraryAPI.Domain.Entities;
using LibraryAPI.Persistence.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryAPI.Persistence.Repositories.BorrowItemRepos
{
    public class ReadBorrowItemRepo : ReadRepository<BorrowItem>, IReadBorrowItemRepo
    {
        public ReadBorrowItemRepo(AppDbContext context) : base(context)
        {
        }
    }
}
