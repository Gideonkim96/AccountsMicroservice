using Demo1.Models.Model;
using Microsoft.EntityFrameworkCore;

namespace Demo1.Data
{
    public class AccountsPostgresDbContext : DbContext
    {
        public AccountsPostgresDbContext(DbContextOptions<AccountsPostgresDbContext> dbContextOptions) : base(dbContextOptions)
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
                    Name = "Emma Watson",
                    balance = 8000,
                    branch = "Nairobi"
                },
                new Accounts
                {
                    Id = Guid.NewGuid(),
                    Name = "Liam Brown",
                    balance = 15000,
                    branch = "Mombasa"
                },
                new Accounts
                {
                    Id = Guid.NewGuid(),
                    Name = "Olivia Green",
                    balance = 6700,
                    branch = "Kisumu"
                },
                new Accounts
                {
                    Id = Guid.NewGuid(),
                    Name = "Noah White",
                    balance = 4200,
                    branch = "Nakuru"
                }
            );
        }
    }
}