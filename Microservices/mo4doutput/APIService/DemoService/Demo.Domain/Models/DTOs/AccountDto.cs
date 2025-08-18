using Demo.Domain.Entities;
using Demo.Domian.Models.Dtos;
namespace Demo.Domain.Models
{
public class AccountMapper
{
    // Method to map from Entity to DTO
    public static AccountDto ToDto(Account entity)
    {
        if (entity == null) return null;

        return new AccountDto
        {

            Id = entity.Id,
            Name = entity.Name,
            Balance = entity.Balance,
        };
    }

    // Method to map from DTO to Entity
    public static Account ToEntity(AccountDto dto)
    {
        if (dto == null) return null;

        return new Account
        {

            Id = dto.Id,
            Name = dto.Name,
            Balance = dto.Balance,
        };
    }
}
}