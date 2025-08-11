using LibraryAPI.Application.Repositories.PublisherRepos;
using LibraryAPI.Domain.Entities;
using LibraryAPI.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryAPI.Persistence.Repositories.PublisherRepos
{
    public class WritePublisherRepo : WriteRepository<Publisher>, IWritePublisherRepo
    {
        public WritePublisherRepo(AppDbContext context) : base(context)
        {
        }
    }
}
