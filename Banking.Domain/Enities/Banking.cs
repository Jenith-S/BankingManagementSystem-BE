using System;
using System.Collections.Generic;
using System.Text;

namespace Banking.Domain.Enities
{
    public class Banking
    {
        public int Id { get; set; }
        public string AccountNumber { get; set; } = "";
        public string HolderName { get; set; } = "";
        public string AccountType { get; set; } = "";
        public decimal Balance { get; set; }
    }
}
