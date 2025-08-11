using LibraryAPI.Application.Repositories.BorrowRecordRepos;
using LibraryAPI.Domain.Entities;
using LibraryAPI.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryAPI.Persistence.Repositories.BorrowRecordRepos
{
    public class WriteBorrowRecordRepo : WriteRepository<BorrowRecord>, IWriteBorrowRecordRepo
    {
        public WriteBorrowRecordRepo(AppDbContext context) : base(context)
        {
        }
    }
}
