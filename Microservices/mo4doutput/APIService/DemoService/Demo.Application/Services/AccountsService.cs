
using System;
using System.Collections.Generic; // Added for List<T>
using System.Linq; // Added for LINQ methods
using System.Threading.Tasks;
using Demo.Domain.Entities;
using Demo.Application.Interfaces;
using Demo.Infrastructure.Repositories;

namespace Demo.Application.Services
{
    public class AccountsService : IAccountsService
    {
        private readonly IAccountsRepository _accountsRepository;

        public AccountsService(IAccountsRepository accountsRepository)
        {
            _accountsRepository = accountsRepository;
        }

        public async Task<List<Account>> GetAccountsAsync()
        {
            try
            {
                var accounts = await _accountsRepository.GetAllAccountsAsync(); // Fixed typo from _accountRepository to _accountsRepository
                if (accounts == null || !accounts.Any())
                {
                    throw new NotFoundException("No accounts found.");
                }

                return accounts.Select(a => new Account
                {
                    Id = a.Id,
                    Name = a.Name,
                    Balance = a.Balance
                }).ToList();
            }
            catch (Exception ex)
            {
                // Log the exception (not shown here for brevity)
                throw new ServiceException("An error occurred while retrieving accounts.", ex);
            }
        }

        public async Task<bool> CreateAccountAsync(Account account)
        {
            if (account == null)
            {
                throw new ArgumentNullException(nameof(account), "Account cannot be null.");
            }

            if (string.IsNullOrWhiteSpace(account.Name))
            {
                throw new ArgumentException("Account name is required.", nameof(account.Name));
            }

            if (account.Balance < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(account.Balance), "Account balance cannot be negative.");
            }

            var existingAccount = await _accountsRepository.GetAccountByIdAsync(account.Id); // Fixed typo from _accountRepository to _accountsRepository
            if (existingAccount != null)
            {
                throw new InvalidOperationException("Account with the same ID already exists.");
            }

            var result = await _accountsRepository.AddAccountAsync(account); // Fixed typo from _accountRepository to _accountsRepository
            return result;
        }

        public async Task<Account> GetAccountByIdAsync(int accountId)
        {
            if (accountId <= 0)
            {
                throw new ArgumentException("Invalid account ID", nameof(accountId));
            }

            var account = await _accountsRepository.GetAccountByIdAsync(accountId); // Fixed typo from _accountRepository to _accountsRepository
            
            if (account == null)
            {
                throw new KeyNotFoundException($"Account with ID {accountId} not found.");
            }

            return new Account
            {
                Id = account.Id,
                Name = account.Name,
                Balance = account.Balance
            };
        }

        public async Task<Account> UpdateAccountAsync(int accountId, Account account)
        {
            if (account == null)
            {
                throw new ArgumentNullException(nameof(account));
            }

            if (account.Id != accountId)
            {
                throw new ArgumentException("Account ID mismatch.");
            }

            var existingAccount = await _accountsRepository.GetAccountByIdAsync(accountId); // Fixed typo from _accountRepository to _accountsRepository
            if (existingAccount == null)
            {
                throw new KeyNotFoundException($"Account with ID {accountId} not found.");
            }

            existingAccount.Name = account.Name;
            existingAccount.Balance = account.Balance;

            await _accountsRepository.UpdateAccountAsync(existingAccount); // Fixed typo from _accountRepository to _accountsRepository

            return existingAccount;
        }

        public async Task DeleteAccountAsync(int accountId)
        {
            if (accountId <= 0)
            {
                throw new ArgumentException("Account ID must be greater than zero.", nameof(accountId));
            }

            var account = await _accountsRepository.GetAccountByIdAsync(accountId); // Fixed typo from _accountRepository to _accountsRepository
            if (account == null)
            {
                throw new KeyNotFoundException($"Account with ID {accountId} not found.");
            }

            await _accountsRepository.DeleteAsync(accountId); // Fixed typo from _accountRepository to _accountsRepository
        }
    }
}
