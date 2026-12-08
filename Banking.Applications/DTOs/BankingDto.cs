using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Banking.Applications.DTOs
{
    public class BankingDto
    {
        public int Id { get; set; }
        public string AccountNumber { get; set; } = "";
        public string HolderName { get; set; } = "";
        public string AccountType { get; set; } = "";
        public decimal Balance { get; set; }
    }

    public class CreateBankingDto
    {
        [Required] public string AccountNumber { get; set; } = "";
        [Required] public string HolderName { get; set; } = "";
        [Required] public string AccountType { get; set; } = "";
        [Range(0, 100000000)] public decimal Balance { get; set; }
    }

    public class UpdateBankingDto
    {
        [Required] public string HolderName { get; set; } = "";
        [Required] public string AccountType { get; set; } = "";
        [Range(0, 100000000)] public decimal Balance { get; set; }
    }
}

