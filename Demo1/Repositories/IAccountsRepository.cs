using Demo1.Models.Model;

namespace Demo1.Repositories
{
    public interface IAccountsRepository
    {
        Task<List<Accounts>> GetAllAsyc();
        Task<Accounts> GetByIdAsync(Guid id);
        Task<Accounts> CreateAsync(Accounts account);
        Task<Accounts> UpdateAsync(Accounts account);
        Task<Accounts> DeleteAsync(Guid id);
    }
}
