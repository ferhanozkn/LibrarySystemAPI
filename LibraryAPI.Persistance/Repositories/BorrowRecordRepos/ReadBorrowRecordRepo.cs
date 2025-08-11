using LibraryAPI.Application.Repositories.BorrowRecordRepos;
using LibraryAPI.Domain.Entities;
using LibraryAPI.Persistence.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryAPI.Persistence.Repositories.BorrowRecordRepos
{
    public class ReadBorrowRecordRepo : ReadRepository<BorrowRecord>, IReadBorrowRecordRepo
    {
        public ReadBorrowRecordRepo(AppDbContext context) : base(context)
        {
        }
    }
}
