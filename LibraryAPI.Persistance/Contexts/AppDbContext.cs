using LibraryAPI.Domain.Entities;
using LibraryAPI.Domain.Entities.Common;
using Microsoft.EntityFrameworkCore;

namespace LibraryAPI.Persistence.Contexts
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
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
        public DbSet<Image> Images { get; set; }
        public DbSet<Stock> Stocks { get; set; }
        public DbSet<Warehouse> Warehouses { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Configure your entities here
            // e.g., modelBuilder.Entity<Book>().ToTable("Books");
            modelBuilder.Entity<Admin>(e =>
            {
                e.HasMany(a => a.AdminOperations)       // Admin -> AdminOperations (1-n)
                    .WithOne(ao => ao.Admin)            // AdminOperation -> Admin (n-1)
                    .HasForeignKey(ao => ao.AdminId)    // Foreign Key kolonu
                    .OnDelete(DeleteBehavior.Cascade);  // Admin silinince tüm operasyonlar silinsin
            });

            modelBuilder.Entity<AdminOperation>(e =>
            {
                e.ToTable("AdminOperations");

                e.HasKey(ao => ao.Id);

                e.Property(ao => ao.ActionType)
                    .IsRequired()
                    .HasMaxLength(50);

                e.Property(ao => ao.TargetTable)
                    .IsRequired()
                    .HasMaxLength(100);

                e.Property(ao => ao.Description)
                    .HasMaxLength(500);
            });

        }
        


        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var dates = ChangeTracker.Entries<BaseEntity>();

            foreach (var date in dates)
            {
                if (date.State == EntityState.Added)
                {
                    date.Entity.UpdatedAt = default; // Set to default value for DateTime (01/01/0001 00:00:00)
                    date.Entity.CreatedAt = DateTime.UtcNow;
                }
                if (date.State == EntityState.Modified)
                {
                    date.Property(x => x.CreatedAt).IsModified = false;
                    date.Entity.UpdatedAt = DateTime.UtcNow;
                }
            }
            return base.SaveChangesAsync(cancellationToken);
        }
    }
}
