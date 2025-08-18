
using Demo.Domain.Entities;

namespace Demo.Application.Interfaces
{
    public interface ITransactionsRepository
    {
        

          
Task<IEnumerable<Transaction>> GetTransactionsAsync();
Task<Transaction> CreateTransactionAsync(Transaction transaction);
Task<Transaction> GetTransactionByIdAsync(int transactionId);


       
    }
}
