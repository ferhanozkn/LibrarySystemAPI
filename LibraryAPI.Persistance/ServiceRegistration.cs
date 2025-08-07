using LibraryAPI.Application.Abstractions;
using LibraryAPI.Persistance.Concretes;
using LibraryAPI.Persistance.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace LibraryAPI.Persistance
{
    public static class ServiceRegistration
    {
        public static void AddPersistanceServices(this IServiceCollection services)
        {

            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(Configuration.ConnectionString)); // Replace with your actual connection string
            services.AddScoped<IAdminService, AdminService>();
            /*services.AddSingleton<IBookService, BookService>();
            services.AddSingleton<IUserService, UserService>();
            services.AddSingleton<IBorrowRecordService, BorrowRecordService>();
            services.AddSingleton<IAdminOperationService, AdminOperationService>();*/
        }
    }
}
