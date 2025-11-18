using Demo1.Data;
using Demo1.Models.Model;
using Microsoft.EntityFrameworkCore;

namespace Demo1.Repositories
{
    public class SQLAccountRepository : IAccountsRepository
    {
        private readonly AccountsDbContext? _sqlServerContext;
        private readonly AccountsPostgresDbContext? _postgresContext;
        private readonly string _dbEngine;

        public SQLAccountRepository(
            IConfiguration configuration,
            AccountsDbContext sqlServerContext)
        {
            _sqlServerContext = sqlServerContext;
            _dbEngine = "mssql";
        }

        public SQLAccountRepository(
            IConfiguration configuration,
            AccountsPostgresDbContext postgresContext)
        {
            _postgresContext = postgresContext;
            _dbEngine = "postgres";
        }

        public Task<Accounts> CreateAsync(Accounts account)
        {
            if (_dbEngine == "mssql")
            {
                _sqlServerContext!.Accounts.Add(account);
                _sqlServerContext.SaveChanges();
                return Task.FromResult(account);
            }
            else if (_dbEngine == "postgres")
            {
                _postgresContext!.Accounts.Add(account);
                _postgresContext.SaveChanges();
                return Task.FromResult(account);
            }
            throw new Exception("Unsupported DB Engine");

        }

        public Task<Accounts> DeleteAsync(Guid id)
        {
            if (_dbEngine == "mssql")
            {
                var account = _sqlServerContext!.Accounts.Find(id);
                if (account != null)
                {
                    _sqlServerContext.Accounts.Remove(account);
                    _sqlServerContext.SaveChanges();
                }
                return Task.FromResult(account!);
            }
            else if (_dbEngine == "postgres")
            {
                var account = _postgresContext!.Accounts.Find(id);
                if (account != null)
                {
                    _postgresContext.Accounts.Remove(account);
                    _postgresContext.SaveChanges();
                }
                return Task.FromResult(account!);
            }
            throw new Exception("Unsupported DB Engine");
        }

        public async Task<List<Accounts>> GetAllAsyc()
        {
            if (_dbEngine == "mssql")
            {
                return await _sqlServerContext!.Accounts.ToListAsync();
            }
            else if (_dbEngine == "postgres")
            {
                return await _postgresContext!.Accounts.ToListAsync();
            }

            throw new Exception("Unsupported DB Engine");
        }

        public async Task<Accounts> GetByIdAsync(Guid id)
        {
            if (_dbEngine == "mssql")
            {
                return await _sqlServerContext!.Accounts.FindAsync(id);
            }
            else if (_dbEngine == "postgres")
            {
                return await _postgresContext!.Accounts.FindAsync(id);
            }

            throw new Exception("Unsupported DB Engine");

        }

        public Task<Accounts> UpdateAsync(Accounts account)
        {
            if (_dbEngine == "mssql")
            {
                _sqlServerContext!.Accounts.Update(account);
                _sqlServerContext.SaveChanges();
                return Task.FromResult(account);
            }
            else if (_dbEngine == "postgres")
            {
                _postgresContext!.Accounts.Update(account);
                _postgresContext.SaveChanges();
                return Task.FromResult(account);
            }
            throw new Exception("Unsupported DB Engine");
        }
    }
}
