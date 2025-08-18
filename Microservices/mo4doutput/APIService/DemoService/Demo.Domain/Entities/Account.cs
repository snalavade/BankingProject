
﻿using System.ComponentModel.DataAnnotations;

namespace Demo.Domain.Entities
{
public class Account
{
  
    public decimal Id { get; set; }
    public string Name { get; set; }
    public double Balance { get; set; }
}
}
