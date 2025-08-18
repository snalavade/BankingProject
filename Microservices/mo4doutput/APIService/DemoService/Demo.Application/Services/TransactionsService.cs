
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Demo.Domain.Entities;
using Demo.Application.Interfaces;

using Demo.Infrastructure.Repositories;

namespace Demo.Application.Services
{
    public class TransactionsService : ITransactionsService
    {
        private readonly ITransactionsRepository _transactionsRepository;
        private readonly IAccountRepository _accountRepository; // Added missing dependency

        public TransactionsService(ITransactionsRepository transactionsRepository, IAccountRepository accountRepository)
        {
            _transactionsRepository = transactionsRepository;
            _accountRepository = accountRepository; // Initialize missing dependency
        }

        public async Task<List<Transaction>> GetTransactionsAsync()
        {
            try
            {
                var transactions = await _transactionsRepository.GetAllTransactionsAsync(); // Fixed variable name
                if (transactions == null || !transactions.Any())
                {
                    throw new Exception("No transactions found.");
                }
                return transactions.Select(t => new Transaction
                {
                    Id = t.Id,
                    AccountId = t.AccountId,
                    Amount = t.Amount,
                    Type = t.Type
                }).ToList();
            }
            catch (Exception ex)
            {
                // Log the exception
                throw new Exception("An error occurred while retrieving transactions.", ex);
            }
        }

        public async Task<Transaction> CreateTransactionAsync(Transaction transaction)
        {
            if (transaction == null)
            {
                throw new ArgumentNullException(nameof(transaction), "Transaction cannot be null");
            }

            if (transaction.AccountId <= 0)
            {
                throw new ArgumentException("AccountId must be greater than zero", nameof(transaction.AccountId));
            }

            if (transaction.Amount <= 0)
            {
                throw new ArgumentException("Amount must be greater than zero", nameof(transaction.Amount));
            }

            if (string.IsNullOrWhiteSpace(transaction.Type))
            {
                throw new ArgumentException("Type cannot be null or empty", nameof(transaction.Type));
            }

            var existingAccount = await _accountRepository.GetAccountByIdAsync(transaction.AccountId);
            if (existingAccount == null)
            {
                throw new InvalidOperationException("Account not found");
            }

            transaction.Id = await _transactionsRepository.CreateTransactionAsync(transaction); // Fixed variable name

            return transaction;
        }

        public async Task<Transaction> GetTransactionByIdAsync(string transactionId)
        {
            if (string.IsNullOrWhiteSpace(transactionId))
            {
                throw new ArgumentException("Transaction ID cannot be null or empty.", nameof(transactionId));
            }

            var transaction = await _transactionsRepository.GetByIdAsync(transactionId); // Fixed variable name
            
            if (transaction == null)
            {
                throw new KeyNotFoundException($"Transaction with ID {transactionId} not found.");
            }

            return transaction;
        }
    }
}
