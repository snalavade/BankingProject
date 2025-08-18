
using Demo.Application.Interfaces;
using Demo.Domain.Entities;
using Demo.Infrastructure.DBContext;
using Microsoft.EntityFrameworkCore; // Added missing using directive
using System.Collections.Generic; // Added missing using directive
using System.Threading.Tasks; // Added missing using directive
using System; // Added missing using directive

namespace Demo.Infrastructure.Repositories
{
    public class AccountsRepository : IAccountsRepository
    {
        private readonly ApplicationDbContext _dbContext;

        public AccountsRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        // Removed unnecessary instantiation of YourDbContext and replaced with _dbContext
        public async Task<List<Account>> GetAccountsAsync()
        {
            var accounts = await _dbContext.Accounts.ToListAsync();
            return accounts;
        }

        // Removed unnecessary instantiation of YourDbContext and replaced with _dbContext
        public async Task<Account> CreateAccountAsync(Account account)
        {
            _dbContext.Accounts.Add(account);
            await _dbContext.SaveChangesAsync();
            return account;
        }

        public async Task<Account> GetAccountByIdAsync(int accountId)
        {
            return await _dbContext.Accounts
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Id == accountId);
        }

        public async Task<Account> UpdateAccountAsync(int accountId, Account account)
        {
            if (accountId != account.Id)
            {
                throw new ArgumentException("Account ID mismatch.");
            }

            var existingAccount = await _dbContext.Accounts.FindAsync(accountId);
            
            if (existingAccount == null)
            {
                throw new KeyNotFoundException("Account not found.");
            }

            existingAccount.Name = account.Name;
            existingAccount.Balance = account.Balance;

            // No need to call Update since existingAccount is already being tracked
            await _dbContext.SaveChangesAsync();

            return existingAccount;
        }

        public async Task DeleteAccountAsync(int accountId)
        {
            var account = await _dbContext.Accounts.FindAsync(accountId);
            if (account == null)
            {
                throw new KeyNotFoundException($"Account with ID {accountId} not found.");
            }

            _dbContext.Accounts.Remove(account);
            await _dbContext.SaveChangesAsync();
        }
    }
}
