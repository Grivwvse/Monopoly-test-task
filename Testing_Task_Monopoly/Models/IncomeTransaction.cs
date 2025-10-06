using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Testing_Task_Monopoly.Models
{
    public class IncomeTransaction : Transaction
    {
        // Вызов конструктора базового класса и передача параметров ему
        public IncomeTransaction(int id, DateTime date, double amount, string description) : base(id, date, amount, description) { }

        public override TransactionType Type => TransactionType.INCOME;

        public override double Amount
        {
            get { return base.Amount; } // Использование базового свойства
            set // Переопределение базового свойства set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("Сумма пополнения не может быть отрицательной!", nameof(Amount));
                }
                base.Amount = value;
            }
        }


    }
}
