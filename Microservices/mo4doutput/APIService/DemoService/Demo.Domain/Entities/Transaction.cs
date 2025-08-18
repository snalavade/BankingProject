
﻿using System.ComponentModel.DataAnnotations;

namespace Demo.Domain.Entities
{
public class Transaction
{
  
    public decimal Id { get; set; }
    public decimal AccountId { get; set; }
    public double Amount { get; set; }
    public string Type { get; set; }
}
}
