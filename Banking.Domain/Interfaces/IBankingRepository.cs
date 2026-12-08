using System;
using System.Collections.Generic;
using System.Text;



namespace Banking.Domain.Interfaces
{
    using Banking = global::Banking.Domain.Enities.Banking;
    public interface IBankingRepository
    {
        List<Banking> GetAll();
        Banking? GetById(int id);
        bool AccountNumberExists(string accountNumber);
        void Add(Banking account);
        void Update(Banking account);
        void Delete(Banking account);
    }
}
