
using Demo.Application.Interfaces;
using Demo.Domain.Entities;
using Demo.Infrastructure.DBContext;
using Microsoft.EntityFrameworkCore; // Added missing dependency for EF Core
using System.Collections.Generic; // Added missing dependency for IEnumerable
using System.Threading.Tasks; // Added missing dependency for Task
using System; // Added missing dependency for ArgumentNullException and NotFoundException

namespace Demo.Infrastructure.Repositories
{
    public class TransactionsRepository : ITransactionsRepository
    {
        private readonly ApplicationDbContext _dbContext;

        public TransactionsRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Transaction>> GetTransactionsAsync()
        {
            return await _dbContext.Transactions
                .Select(t => new Transaction
                {
                    Id = t.Id,
                    AccountId = t.AccountId,
                    Amount = t.Amount,
                    Type = t.Type
                })
                .ToListAsync();
        }

        public async Task<Transaction> CreateTransactionAsync(Transaction transaction)
        {
            if (transaction == null) throw new ArgumentNullException(nameof(transaction));

            var newTransaction = new TransactionEntity
            {
                AccountId = transaction.AccountId,
                Amount = transaction.Amount,
                Type = transaction.Type
            };

            await _dbContext.Transactions.AddAsync(newTransaction);
            await _dbContext.SaveChangesAsync();

            return new Transaction
            {
                Id = newTransaction.Id,
                AccountId = newTransaction.AccountId,
                Amount = newTransaction.Amount,
                Type = newTransaction.Type
            };
        }

        public async Task<Transaction> GetTransactionByIdAsync(int transactionId)
        {
            var transaction = await _dbContext.Transactions
                .Include(t => t.Account)
                .FirstOrDefaultAsync(t => t.Id == transactionId);

            if (transaction == null)
            {
                throw new NotFoundException($"Transaction with ID {transactionId} not found.");
            }

            return transaction;
        }
    }
}
