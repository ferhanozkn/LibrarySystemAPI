using LibraryAPI.Application.Repositories.PublisherRepos;
using LibraryAPI.Domain.Entities;
using LibraryAPI.Persistence.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryAPI.Persistence.Repositories.PublisherRepos
{
    public class ReadPublisherRepo : ReadRepository<Publisher>, IReadPublisherRepo
    {
        public ReadPublisherRepo(AppDbContext context) : base(context)
        {
        }
    }
}
