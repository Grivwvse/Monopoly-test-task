using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Testing_Task_Monopoly.Models;

namespace Testing_Task_Monopoly.DataBase
{
    public class ApplicationContext : DbContext
    {

        public DbSet<Wallet> Wallets { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<IncomeTransaction> IncomeTransactions { get; set; }
        public DbSet<ExpenseTransaction> ExpenseTransactions { get; set; }




        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=TestingTaskMonopoly;Username=postgres;Password=Passwd");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // указываем имя backing-field в Wallet и создаём shadow FK WalletId
            modelBuilder.Entity<Wallet>()
                .HasMany<Transaction>("Transactions")  // имя приватного поля в Wallet
                .WithOne()                              // в Transaction нет навигации
                .HasForeignKey("WalletId")              
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Wallet>()
                .Navigation("Transactions")
                .UsePropertyAccessMode(PropertyAccessMode.Field);
        }

    }
}
