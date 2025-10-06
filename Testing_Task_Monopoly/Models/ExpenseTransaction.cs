using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Testing_Task_Monopoly.Models
{
    public class ExpenseTransaction : Transaction
    {
        // Вызов конструктора базового класса и передача параметров ему
        public ExpenseTransaction(int id, DateTime date, double amount, string description) : base(id, date, amount, description) {}
        public override TransactionType Type => TransactionType.EXPENSE;

        // Переопределение свойства Amount 
        public override double Amount
        {
            get { return base.Amount; } // Использование базового свойства
            set // Переопределение базового свойства set
            {
                if (value >= 0)
                {
                    // Если число положительное, делаем его отрицательным
                    value = -value;
                }
                base.Amount = value;
            }
        }
    }
}
