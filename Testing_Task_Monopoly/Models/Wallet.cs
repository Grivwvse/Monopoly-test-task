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
        private List<Transaction> Transactions { get; set; }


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

        /// <summary>
        /// Получение всех транзакций кошелька (инкапсуляция)
        /// </summary>
        /// <returns></returns>
        public List<Transaction> GetTransactions()
        {
            return Transactions;
        }

        /// <summary>
        /// Установка списка транзакций 
        /// </summary>
        /// <param name="transactions"></param>
        public void SetTransactions(List<Transaction> transactions)
        {
            this.Transactions = transactions;
        }

        /// <summary>
        /// Сортировка транзакций по дате
        /// </summary>
        public void SortTransactionsByDate()
        {
            Transactions = Transactions.OrderBy(t => t.Date).ToList();
        }

        public void AddTransaction(Transaction transaction)
        {
            // Если баланс меньше чем сумма расхода, то транзакция провести нельзя
            if (transaction.Type == TransactionType.EXPENSE && GetCurrentBalance() - transaction.Amount < 0.0)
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
            // Текущий баланс кошелька вычисляется как начальный баланс + сумма всех доходов - сумма всех расходов.
            double currentBalance = StartBalance + Transactions.Where(t => t.Type == TransactionType.INCOME).Sum(t => t.Amount) - Transactions.Where(t => t.Type == TransactionType.EXPENSE).Sum(t => t.Amount);
            return currentBalance;
        }

        /// <summary>
        /// Получение доходов за указанный месяц и год
        /// </summary>
        /// <param name="month"></param>
        /// <param name="year"></param>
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
