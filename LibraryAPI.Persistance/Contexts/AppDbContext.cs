using LibraryAPI.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LibraryAPI.Persistance.Contexts
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Configure your entities here
            // e.g., modelBuilder.Entity<Book>().ToTable("Books");
        }
        
        public DbSet<Admin> Admins { get; set; }
        public DbSet<AdminOperation> AdminOperations { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<Language> Languages { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<BorrowRecord> BorrowRecords { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Publisher> Publishers { get; set; }
        public DbSet<BorrowItem> BorrowItems { get; set; }

    }
}
