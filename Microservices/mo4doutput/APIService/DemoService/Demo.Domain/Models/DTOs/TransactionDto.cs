using Demo.Domain.Entities;
using Demo.Domian.Models.Dtos;
namespace Demo.Domain.Models
{
public class TransactionMapper
{
    // Method to map from Entity to DTO
    public static TransactionDto ToDto(Transaction entity)
    {
        if (entity == null) return null;

        return new TransactionDto
        {

            Id = entity.Id,
            AccountId = entity.AccountId,
            Amount = entity.Amount,
            Type = entity.Type,
        };
    }

    // Method to map from DTO to Entity
    public static Transaction ToEntity(TransactionDto dto)
    {
        if (dto == null) return null;

        return new Transaction
        {

            Id = dto.Id,
            AccountId = dto.AccountId,
            Amount = dto.Amount,
            Type = dto.Type,
        };
    }
}
}