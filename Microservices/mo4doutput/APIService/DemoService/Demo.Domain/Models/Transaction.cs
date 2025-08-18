using System.ComponentModel.DataAnnotations;

namespace Demo.Domian.Models.Dtos
{
public class TransactionDto
{

    public decimal Id { get; set; }
    public decimal AccountId { get; set; }
    public double Amount { get; set; }
    public string Type { get; set; }
}
}