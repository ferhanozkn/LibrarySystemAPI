using LibraryAPI.Application.Repositories.StudentRepos;
using LibraryAPI.Domain.Entities;
using LibraryAPI.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryAPI.Persistence.Repositories.StudentRepos
{
    public class WriteStudentRepo : WriteRepository<Student>, IWriteStudentRepo
    {
        public WriteStudentRepo(AppDbContext context) : base(context)
        {
        }
    }
}
