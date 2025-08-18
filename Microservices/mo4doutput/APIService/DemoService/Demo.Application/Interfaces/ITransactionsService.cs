
using Demo.Domain.Entities;

namespace Demo.Application.Interfaces
{
    public interface ITransactionsService
    {
      
Task<List<Transaction>> GetTransactionsAsync();
Task<Transaction> CreateTransactionAsync(Transaction transaction);
Task<Transaction> GetTransactionByIdAsync(string transactionId);

    }
}
