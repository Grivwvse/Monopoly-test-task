using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Testing_Task_Monopoly.DataBase;
using Testing_Task_Monopoly.Models;

namespace Testing_Task_Monopoly.Services
{
    public static class DataBaseService
    {
        public static void SaveDataToDB(List<Wallet> wallets)
        {
            using (ApplicationContext db = new ApplicationContext())
            {

                foreach (Wallet wallet in wallets)
                {
                    var existingWallet = db.Wallets.Find(wallet.Id);
                    if (existingWallet == null)
                    {
                        var walletToAdd = new Wallet(wallet.Id, wallet.Name, wallet.Currency, wallet.StartBalance);
                        db.Wallets.Add(walletToAdd);
                    }
                }

                db.SaveChanges();

                var allTransactions = db.Transactions.ToList();

                foreach (Wallet wallet in wallets)
                {

                    foreach (Transaction transaction in wallet.GetTransactions())
                    {
                        if (!allTransactions.Contains(transaction))
                        {
                            db.Entry(transaction)
                                .Property("WalletId")
                                .CurrentValue = wallet.Id;
                            db.Transactions.Add(transaction);
                        }
                    }
                }

                db.SaveChanges();
            }

        }

        public static List<Wallet> LoadDataFromDB()
        {
            List<Wallet> wallets = new List<Wallet>();
            using (ApplicationContext db = new ApplicationContext())
            {
                var walletsFromDb = db.Wallets.Include("Transactions").ToList();
                var transactionsFromDb = db.Transactions.ToList();
                foreach (var wallet in walletsFromDb)
                {
                    wallets.Add(wallet);
                }   
            }
            return wallets;
        }
    }
}
