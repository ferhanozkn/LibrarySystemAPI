using LibraryAPI.Application.Repositories.AdminOperationRepos;
using LibraryAPI.Application.Repositories.AdminRepos;
using LibraryAPI.Application.Repositories.AuthorRepos;
using LibraryAPI.Application.Repositories.BookRepos;
using LibraryAPI.Application.Repositories.BorrowItemRepos;
using LibraryAPI.Application.Repositories.BorrowRecordRepos;
using LibraryAPI.Application.Repositories.CategoryRepos;
using LibraryAPI.Application.Repositories.ImageRepos;
using LibraryAPI.Application.Repositories.LanguageRepos;
using LibraryAPI.Application.Repositories.PublisherRepos;
using LibraryAPI.Application.Repositories.StudentRepos;
using LibraryAPI.Persistance;
using LibraryAPI.Persistence.Contexts;
using LibraryAPI.Persistence.Repositories.AdminOperationRepos;
using LibraryAPI.Persistence.Repositories.AdminRepos;
using LibraryAPI.Persistence.Repositories.AuthorRepos;
using LibraryAPI.Persistence.Repositories.BookRepos;
using LibraryAPI.Persistence.Repositories.BorrowItemRepos;
using LibraryAPI.Persistence.Repositories.BorrowRecordRepos;
using LibraryAPI.Persistence.Repositories.CategoryRepos;
using LibraryAPI.Persistence.Repositories.ImageRepos;
using LibraryAPI.Persistence.Repositories.LanguageRepos;
using LibraryAPI.Persistence.Repositories.PublisherRepos;
using LibraryAPI.Persistence.Repositories.StudentRepos;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace LibraryAPI.Persistence
{
    public static class ServiceRegistration
    {
        public static void AddPersistenceServices(this IServiceCollection services)
        {

            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(Configuration.ConnectionString)); // Replace with your actual connection string

            services.AddScoped<IReadAdminOperationRepo, ReadAdminOperationRepo>();
            services.AddScoped<IWriteAdminOperationRepo, WriteAdminOperationRepo>();
            
            services.AddScoped<IReadAdminRepo, ReadAdminRepo>();
            services.AddScoped<IWriteAdminRepo, WriteAdminRepo>();
            
            services.AddScoped<IReadAuthorRepo, ReadAuthorRepo>();
            services.AddScoped<IWriteAuthorRepo, WriteAuthorRepo>();
            
            services.AddScoped<IReadBookRepo, ReadBookRepo>();
            services.AddScoped<IWriteBookRepo, WriteBookRepo>();
            
            services.AddScoped<IReadBorrowItemRepo, ReadBorrowItemRepo>();
            services.AddScoped<IWriteBorrowItemRepo, WriteBorrowItemRepo>();
            
            services.AddScoped<IReadBorrowRecordRepo, ReadBorrowRecordRepo>();
            services.AddScoped<IWriteBorrowRecordRepo, WriteBorrowRecordRepo>();
            
            services.AddScoped<IReadCategoryRepo, ReadCategoryRepo>();
            services.AddScoped<IWriteCategoryRepo, WriteCategoryRepo>();

            services.AddScoped<IReadLanguageRepo, ReadLanguageRepo>();
            services.AddScoped<IWriteLanguageRepo, WriteLanguageRepo>();

            services.AddScoped<IReadPublisherRepo, ReadPublisherRepo>();
            services.AddScoped<IWritePublisherRepo, WritePublisherRepo>();

            services.AddScoped<IReadStudentRepo, ReadStudentRepo>();
            services.AddScoped<IWriteStudentRepo, WriteStudentRepo>();

            services.AddScoped<IReadImageRepo, ReadImageRepo>();
            services.AddScoped<IWriteImageRepo, WriteImageRepo>();
        }
    }
}
