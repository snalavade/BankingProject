using System.ComponentModel.DataAnnotations;

namespace Demo.Domian.Models.Dtos
{
public class AccountDto
{

    public decimal Id { get; set; }
    public string Name { get; set; }
    public double Balance { get; set; }
}
}