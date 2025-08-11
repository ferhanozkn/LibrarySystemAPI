using LibraryAPI.Application.Repositories.AdminOperationRepos;
using LibraryAPI.Application.Repositories.AdminRepos;
using LibraryAPI.Application.Repositories.AuthorRepos;
using LibraryAPI.Persistance;
using LibraryAPI.Persistence.Contexts;
using LibraryAPI.Persistence.Repositories.AdminOperationRepos;
using LibraryAPI.Persistence.Repositories.AdminRepos;
using LibraryAPI.Persistence.Repositories.AuthorRepos;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace LibraryAPI.Persistence
{
    public static class ServiceRegistration
    {
        public static void AddPersistanceServices(this IServiceCollection services)
        {

            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(Configuration.ConnectionString)); // Replace with your actual connection string
            services.AddScoped<IReadAdminOperationRepo, ReadAdminOperationRepo>();
            services.AddScoped<IWriteAdminOperationRepo, WriteAdminOperationRepo>();
            services.AddScoped<IReadAdminRepo, ReadAdminRepo>();
            services.AddScoped<IWriteAdminRepo, WriteAdminRepo>();
            services.AddScoped<IReadAuthorRepo, ReadAuthorRepo>();
            services.AddScoped<IWriteAuthorRepo, WriteAuthorRepo>();

        }
    }
}
