using Demo1.Models.Model;
using Microsoft.EntityFrameworkCore;

namespace Demo1.Data
{
    public class AccountsDbContext : DbContext
    {
        public AccountsDbContext(DbContextOptions<AccountsDbContext> dbContextOptions) : base(dbContextOptions)
            {
            }

        public DbSet<Accounts> Accounts { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Accounts>().HasData(
                new Accounts
                {
                    Id = Guid.NewGuid(),
                    Name = "Alice Johnson",
                    balance = 5000,
                    branch = "Nairobi"
                },
                new Accounts
                {
                    Id = Guid.NewGuid(),
                    Name = "Bob Smith",
                    balance = 12000,
                    branch = "Mombasa"
                },
                new Accounts
                {
                    Id = Guid.NewGuid(),
                    Name = "Carol Davis",
                    balance = 7500,
                    branch = "Kisumu"
                },
                new Accounts
                {
                    Id = Guid.NewGuid(),
                    Name = "David Kim",
                    balance = 3000,
                    branch = "Nakuru"
                }
            );
        }
    }
}