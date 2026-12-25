using System;
using System.Collections.Generic;

namespace be_webapi.Models.BankDB;

public partial class Account
{
    public int AccountId { get; set; }

    public decimal Balance { get; set; }
}
