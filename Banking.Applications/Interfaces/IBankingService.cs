using Banking.Applications.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Banking.Applications.Interfaces
{
    public interface IBankingService
    {
        List<BankingDto> GetAll();
        BankingDto? GetById(int id);
        BankingDto Create(CreateBankingDto dto);
        bool Update(int id, UpdateBankingDto dto);
        bool Delete(int id);
    }
}
