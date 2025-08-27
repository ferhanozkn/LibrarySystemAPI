using LibraryAPI.Application.Repositories.ImageRepos;
using LibraryAPI.Domain.Entities;
using LibraryAPI.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryAPI.Persistence.Repositories.ImageRepos
{
    public class WriteImageRepo : WriteRepository<Image>, IWriteImageRepo
    {
        public WriteImageRepo(AppDbContext context) : base(context)
        {
        }
    }
}
