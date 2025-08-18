using Microsoft.EntityFrameworkCore;
using Demo.Domain.Entities;

namespace Demo.Infrastructure.DBContext
{
    public class ApplicationDbContext : DbContext
    {

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
            if (options == null)
            {
                throw new ArgumentNullException(nameof(options), "DbContextOptions cannot be null.");
            }
        }

        // DbSet properties for entities
                public DbSet<Account> Accounts { get; set; }
                public DbSet<Transaction> Transactions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
          if (modelBuilder == null)
            {
                throw new InvalidOperationException("ModelBuilder is null. Ensure the DbContext is properly configured.");
            }

            base.OnModelCreating(modelBuilder);

            // Fluent API configurations
            modelBuilder.Entity<Account>(entity =>
            {
                entity.HasKey(e => e.Id);

                // Property configurations
                entity.Property(e => e.Id)
                      .IsRequired()
                      ;
                entity.Property(e => e.Name)
                      .IsRequired()
                      ;
                entity.Property(e => e.Balance)
                      .IsRequired()
                      ;
            });
            modelBuilder.Entity<Transaction>(entity =>
            {
                entity.HasKey(e => e.Id);

                // Property configurations
                entity.Property(e => e.Id)
                      .IsRequired()
                      ;
                entity.Property(e => e.AccountId)
                      .IsRequired()
                      ;
                entity.Property(e => e.Amount)
                      .IsRequired()
                      ;
                entity.Property(e => e.Type)
                      .IsRequired()
                      ;
            });
        }
    }
}
