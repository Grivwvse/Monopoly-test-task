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
        public ExpenseTransaction(int id, DateTime date, double amount, string description) : base(id, date, Math.Abs(amount), description) 
        {
        }

        private ExpenseTransaction() : base() { }

        public override TransactionType Type => TransactionType.EXPENSE;
    }
}
