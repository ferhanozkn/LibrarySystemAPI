using LibraryAPI.Application.Repositories.StudentRepos;
using LibraryAPI.Domain.Entities;
using LibraryAPI.Persistence.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryAPI.Persistence.Repositories.StudentRepos
{
    public class ReadStudentRepo : ReadRepository<Student>, IReadStudentRepo
    {
        public ReadStudentRepo(AppDbContext context) : base(context)
        {
        }
    }
}
