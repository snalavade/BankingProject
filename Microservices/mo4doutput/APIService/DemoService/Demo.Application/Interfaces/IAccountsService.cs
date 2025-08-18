
using Demo.Domain.Entities;

namespace Demo.Application.Interfaces
{
    public interface IAccountsService
    {
      
Task<List<Account>> GetAccountsAsync();
Task<bool> CreateAccountAsync(Account account);
Task<Account> GetAccountByIdAsync(int accountId);
Task<Account> UpdateAccountAsync(int accountId, Account account);
Task DeleteAccountAsync(int accountId);

    }
}
