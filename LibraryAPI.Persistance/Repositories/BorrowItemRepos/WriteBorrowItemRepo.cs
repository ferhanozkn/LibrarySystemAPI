using LibraryAPI.Application.Repositories.BorrowItemRepos;
using LibraryAPI.Domain.Entities;
using LibraryAPI.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryAPI.Persistence.Repositories.BorrowItemRepos
{
    public class WriteBorrowItemRepo : WriteRepository<BorrowItem>, IWriteBorrowItemRepo
    {
        public WriteBorrowItemRepo(AppDbContext context) : base(context)
        {
        }
    }
}
