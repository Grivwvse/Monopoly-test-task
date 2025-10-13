using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Testing_Task_Monopoly.Models;

namespace Testing_Task_Monopoly.Services
{
    public static class Report
    {
        public static List<TransactionGroup> GetMonthlyReportIncomesExpense(List<Transaction> transactions, int month, int year)
        {
            // Выбираем транзации которые попадают в указанный месяц и год
            List<Transaction> dataFilteredTransactions = transactions
                .Where(t => t.Date.Month == month && t.Date.Year == year)
                .ToList();

            // Группируем транзакции по типу и сортируем по дате
            List<Transaction> Incomes = dataFilteredTransactions.Where(t => t.Type == TransactionType.INCOME)
                          .OrderBy(t => t.Date)
                          .ToList();
            List<Transaction> Expenses = dataFilteredTransactions.Where(t => t.Type == TransactionType.EXPENSE)
                          .OrderBy(t => t.Date)
                          .ToList();

            // Определяем общую сумму доходов и расходов и создаем группу из наших транзакций
            var transactionGroup = new List<TransactionGroup>
                {
                    new TransactionGroup("Пополнение", Incomes.Sum(t => t.Amount), Incomes.ToList()),
                    new TransactionGroup("Траты", Math.Abs(Expenses.Sum(t => t.Amount)), Expenses.ToList())
                };

            // Сортируем группы по убыванию суммы
            transactionGroup = transactionGroup.OrderByDescending(g => g.TotalAmount).ToList();

            return transactionGroup;
        }

        /// <summary>
        /// Получение трех самых больших расходов за указанный месяц и год для всех кошельков
        /// </summary>
        /// <param name="month"></param>
        /// <param name="year"></param>
        /// <returns></returns>
        public static Dictionary<(int Id, string Name, string Currency), List<Transaction>> GetTopThreeExpensesForAllWallets(List<Wallet> wallets, int month, int year)
        {
            // Формируем словарь, где ключ - кортеж (Id, Name, Currency) кошелька, а значение - список из трех самых больших расходов
            var result = new Dictionary<(int Id, string Name, string Currency), List<Transaction>>();

            // Проходим по каждому кошельку и выбираем три самые большие расходы за указанный месяц и год
            foreach (var wallet in wallets)
            {
                var topExpenses = wallet.GetTransactions()
                    .Where(t => t.Type == TransactionType.EXPENSE && t.Date.Month == month && t.Date.Year == year)
                    .OrderByDescending(t => Math.Abs(t.Amount))
                    .Take(3)
                    .ToList();
                // Добавляем в результат
                result.Add((wallet.Id, wallet.Name, wallet.Currency), topExpenses);
            }
            return result;
        }

       
    }

}
