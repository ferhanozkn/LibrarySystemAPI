using LibraryAPI.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryAPI.Application.Repositories.AuthorRepos
{
    public interface IWriteAuthorRepo : IWriteRepository<Author>
    {
    }
}
