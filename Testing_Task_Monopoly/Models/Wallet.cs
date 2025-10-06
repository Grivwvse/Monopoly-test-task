using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Testing_Task_Monopoly.Models
{
    public class Wallet
    {
        // Определяем поля и прописываем автосвойства
        public int Id { get; set; }
        public string Name { get; set; }
        public string Currency { get; set; }
        public double StartBalance { get; set; }
        public List<Transaction> Transactions { get; set; }


        public Wallet(int id, string name, string currency, double startBalance)
        {
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(currency) || startBalance < 0)
            {
                throw new ArgumentException("Некорректные данные для создания кошелька!");
            }

            Id = id;
            Name = name;
            Currency = currency;
            StartBalance = startBalance;
            Transactions = new List<Transaction>();
        }

        public void AddTransaction(Transaction transaction)
        {
            // Если баланс меньше чем сумма расхода, то транзакция провести нельзя
            if (transaction.Type == TransactionType.EXPENSE && GetCurrentBalance() + transaction.Amount < 0.0)
            {
                throw new InvalidOperationException("Недостаточно средств для проведения расходной транзакции!");
            }

            //Проверка, что кошелек не вышел за пределы допустимых значений
            if ( double.MaxValue - GetCurrentBalance() <transaction.Amount)
            {
                throw new SystemException("Произошла системная ошибка, ваш балас стал больше/меньше, чем предусматривает данная программа :(");
            }

            // Проверка на уникальность Id транзакции
            if (IsTransactionIdAlreadyExist(transaction.Id))
            {
                throw new ArgumentException("Транзакция с таким Id уже существует!", nameof(transaction.Id));
            }

            Transactions.Add(transaction);
        }

        public double GetCurrentBalance()
        {
            // Поскольку Amount у нас положительный для доходов и отрицательный для расходов, то просто суммируем
            double currentBalance = StartBalance + Transactions.Sum(t => t.Amount);
            return currentBalance;
        }

        /// <summary>
        /// Получение доходов за указанный месяц и год
        /// </summary>
        /// <param name="month">Месяц в формате int. Example - 9</param>
        /// <param name="year">Год в формате int. Example - 2025</param>
        /// <returns></returns>
        public double GetMonthlyIncome(int month, int year)
        {
            // Используем Linq
            double monthlyIncome = Transactions
                .Where(t => t.Type == TransactionType.INCOME && t.Date.Month == month && t.Date.Year == year)
                .Sum(t => t.Amount);
            return monthlyIncome;
        }

        /// <summary>
        ///  Получение расходов за указанный месяц и год
        /// </summary>
        /// <param name="month"></param>
        /// <param name="year"></param>
        /// <returns></returns>
        public double GetMonthlyExpense(int month, int year)
        {
            // Используем Linq
            double monthlyIncome = Transactions
                .Where(t => t.Type == TransactionType.EXPENSE && t.Date.Month == month && t.Date.Year == year)
                .Sum(t => t.Amount);
            return monthlyIncome;
        }

        private bool IsTransactionIdAlreadyExist(int id)
        {
            return Transactions.Any(t => t.Id == id);
        }

    }

}
