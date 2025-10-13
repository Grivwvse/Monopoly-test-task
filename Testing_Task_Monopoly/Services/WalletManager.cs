using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Testing_Task_Monopoly.Data;
using Testing_Task_Monopoly.Models;

namespace Testing_Task_Monopoly.Services
{
    /// <summary>
    /// Класс обертка, для инкапсулирования логики работы с кошельками
    /// </summary>
    public class WalletManager
    {
        private List<Wallet> wallets;
        // Для определения уникальных Id транзакций
        private int transactionIdCounter = 1;

        public WalletManager()
        {
            wallets = new List<Wallet>();
        }

        /// <summary>
        /// Метод для создания кошелька
        /// </summary>
        /// <param name="name"></param>
        /// <param name="currency"></param>
        /// <param name="startBalance"></param>
        /// <returns></returns>
        public int CreateWallet(string name, string currency, double startBalance)
        {
            var wallet = new Wallet(wallets.Count() + 1, name, currency, startBalance);
            wallets.Add(wallet);
            return wallet.Id;
        }

        /// <summary>
        /// Метод для добавления транзакции в кошелек с учетом уникального id транзакции
        /// </summary>
        /// <param name="walletId"></param>
        /// <param name="date"></param>
        /// <param name="amount"></param>
        /// <param name="description"></param>
        /// <param name="transactionType"></param>
        /// <exception cref="ArgumentException"></exception>
        public void AddTransaction(int walletId, DateTime date, double amount, string description, TransactionType transactionType)
        {
            var wallet = FindWallet(walletId);

            if (transactionType == TransactionType.INCOME)
            {
                wallet.AddTransaction(new IncomeTransaction(transactionIdCounter++, date, amount, description));
            }
            else if (transactionType == TransactionType.EXPENSE)
            {
                wallet.AddTransaction(new ExpenseTransaction(transactionIdCounter++, date, amount, description));
            }
            else
            {
                throw new ArgumentException("Некорректный тип транзакции!", nameof(transactionType));
            }
        }

        /// <summary>
        /// Заполнение кошелька случайными транзакциями
        /// </summary>
        /// <param name="walletId"></param>
        public void FillWalletByRandom(int walletId)
        {
            var wallet = FindWallet(walletId);
            // передача по ссылке для сохранения уникальности Id транзакций
            DataGenerator.GenerateWallet(wallet, ref transactionIdCounter);
        }

        /// <summary>
        /// Получение всех транзакций кошелька
        /// </summary>
        /// <param name="walletId"></param>
        /// <returns></returns>
        public List<Transaction> GetWalletTransactions(int walletId)
        {
            return FindWallet(walletId).GetTransactions();
        }

        /// <summary>
        /// Получение текущего баланса кошелька
        /// </summary>
        /// <param name="walletId"></param>
        /// <returns></returns>
        public double GetWalletCurrentBalance(int walletId)
        {
            return FindWallet(walletId).GetCurrentBalance();
        }

        /// <summary>
        /// Получение валюты кошелька
        /// </summary>
        /// <param name="walletId"></param>
        /// <returns></returns>
        public string GetWalletCurrency(int walletId)
        {
            var wallet = FindWallet(walletId);
            return wallet.Currency;
        }

        /// <summary>
        /// Получение расходов за указанный месяц и год
        /// </summary>
        /// <param name="walletId"></param>
        /// <param name="month"></param>
        /// <param name="year"></param>
        /// <returns></returns>
        public double GetWalletMonthlyExpense(int walletId, int month, int year)
        {
            return FindWallet(walletId).GetMonthlyExpense(month, year);
        }

        /// <summary>
        /// Получение доходов за указанный месяц и год
        /// </summary>
        /// <param name="walletId"></param>
        /// <param name="month"></param>
        /// <param name="year"></param>
        /// <returns></returns>
        public double GetWalletMonthlyIncome(int walletId, int month, int year)
        {
            return FindWallet(walletId).GetMonthlyIncome(month, year);
        }

        /// <summary>
        /// Создание отчета по кошельку за указанный месяц и год
        /// </summary>
        /// <param name="walletId"></param>
        /// <param name="month"></param>
        /// <param name="year"></param>
        public List<TransactionGroup> CreateWalletReport(int walletId, int month, int year)
        {
            var wallet = FindWallet(walletId);
            var report = Report.GetMonthlyReportIncomesExpense(wallet.GetTransactions(), month, year);
            return report;

        }

        /// <summary>
        /// Получение всех кошельков (Id, Name, Currency)
        /// </summary>
        /// <returns></returns>
        public List<(int Id, string Name, string Currency)> GetAllWallets()
        {
            return wallets.Select(w => (w.Id, w.Name, w.Currency)).ToList();
        }

        /// <summary>
        /// Получение трех самых больших расходов за указанный месяц и год для всех кошельков
        /// </summary>
        /// <param name="month"></param>
        /// <param name="year"></param>
        /// <returns></returns>
        public Dictionary<(int Id, string Name, string Currency), List<Transaction>> GetTopThreeExpensesForAllWallets(int month, int year)
        {
            return Report.GetTopThreeExpensesForAllWallets(wallets, month, year);
        }

        public void ExportData(string filePath)
        {
            
            DataExchange.ExportData(filePath, wallets).Wait();
        }
        public void ImportData(string filePath)
        {
            wallets = DataExchange.ImportData(filePath).Result;
            transactionIdCounter = wallets.SelectMany(w => w.GetTransactions()).Max(t => t.Id) + 1;

        }

        public void SaveDataToDB()
        {
            DataBaseService.SaveDataToDB(wallets);
        }

        public void LoadDataFromDB()
        {
            wallets = DataBaseService.LoadDataFromDB();
            transactionIdCounter = wallets.SelectMany(w => w.GetTransactions()).Max(t => t.Id) + 1;
        }

        /// <summary>
        /// Выборка кошелька по Id с проверкой на существование
        /// </summary>
        /// <param name="walletId"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        private Wallet FindWallet(int walletId)
        {
            var wallet = wallets.FirstOrDefault(t => t.Id == walletId);
            if (wallet == null)
            {
                throw new ArgumentException($"Кошелек с ID {walletId} не найден!");
            }
            return wallet;
        }

    }
}
