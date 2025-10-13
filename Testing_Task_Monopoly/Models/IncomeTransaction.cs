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
        public IncomeTransaction(int id, DateTime date, double amount, string description) : base(id, date, AmountValidation(amount), description) 
        {
        }

        private IncomeTransaction() : base() { }

        public static double AmountValidation(double amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentException("Сумма пополнения не может быть отрицательной!");
            }
            return amount;
        }

        public override TransactionType Type => TransactionType.INCOME;

        /* Заметка программиста
         * Порядок вызова конструкторов:
         * 1. Сначала вызывается конструктор базового класса (Transaction) с помощью ключевого слова base.
         * 2. Затем выполняется тело конструктора производного класса (ExpenseTransaction).
         * ВАЖНО!
         * Поскольку класс Trasaction immutable (неизменяемый), все его свойства должны быть инициализированы в конструкторе.
         * А следоватиельно проверка суммы должна быть выполнена до передачи параметров в конструктор базового класса.
         * Для этого были созданны статисческие методы AmountValidation в классах IncomeTransaction и ExpenseTransaction.
         */
    }
}
