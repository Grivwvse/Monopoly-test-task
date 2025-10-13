using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Testing_Task_Monopoly.Models
{
    // Абстрактный класс для транзакций Immutable (неизменяемый)
    public abstract class Transaction
    {
        public int Id { get; init; }
        public DateTime Date { get; init; }
        public double Amount { get; init; }
        // Тип транзакции (доход или расход). Абстрактное автосвойство, чтобы его нужно было реализовать в классах наследников
        public abstract TransactionType Type { get;}
        public string Description { get; init; }

        protected Transaction() 
        { 
        }
        protected Transaction(int id, DateTime date, double amount,  string description) 
        {
            // Проверка корректности входных данных
            if (id <= 0 || date == DateTime.MinValue || amount == 0.0 || string.IsNullOrWhiteSpace(description) || double.IsInfinity(amount))
            {
                throw new ArgumentException("Некорректные данные для создания транзакции!");
            }

            this.Id = id;
            this.Date = date;
            this.Amount = amount;
            this.Description = description;
        }
    }
}
