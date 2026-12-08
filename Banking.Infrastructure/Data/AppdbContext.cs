using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Banking.Infrastructure.Data
{
    using Banking = global::Banking.Domain.Enities.Banking;
    public class AppdbContext : DbContext
    {
        public AppdbContext(DbContextOptions<AppdbContext> options) : base(options)
        {

        }

        public DbSet<Banking> BankingAccounts { get; set; }
    }
}
