using Banking.Domain.Enities;
using Banking.Domain.Interfaces;
using Banking.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Banking.Infrastructure.Repositories
{
    using Banking = global::Banking.Domain.Enities.Banking;
    public class BankingRepository: IBankingRepository
    {
        private readonly AppdbContext dbcontext;

        public BankingRepository(AppdbContext dbcontext)
        {
            this.dbcontext = dbcontext;
        }
        public bool AccountNumberExists(string accountNumber)
        {
           return dbcontext.BankingAccounts.Any(a => a.AccountNumber == accountNumber);
        }

        public void Add(Banking account)
        {
            dbcontext.BankingAccounts.Add(account);
            dbcontext.SaveChanges();
        }

        public void Delete(Banking account)
        {
            dbcontext.BankingAccounts.Remove(account);
            dbcontext.SaveChanges();

        }

        public List<Banking> GetAll()
        {
          return dbcontext.BankingAccounts.ToList();
        }

        public Banking? GetById(int id)
        {
           return  dbcontext.BankingAccounts.Find(id);

        }

        public void Update(Banking account)
        {
            dbcontext.BankingAccounts.Update(account);
            dbcontext.SaveChanges();
        }
    }
}
