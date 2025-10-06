using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Testing_Task_Monopoly.Models;

namespace Testing_Task_Monopoly.Data
{
    //static для изпользования класса без его обьявления
    internal static class DataGenerator
    {
        // Обьявляем массивы для описаний транзакций
        private static string[] INCOMEDESCRIPTIONS = {"Зарплата", "Подарок", "Продажа", "Подработка", "Процент по вкладу"};
        private static string[] EXPENSEDESCRIPTIONS = { "Продукты", "Аренда", "Коммуналка", "Развлечения", "Транспорт" };

        private static Random random = new Random();

        /// <summary>
        /// Условно случайное заполнение кошелька данными (транзакциями)
        /// </summary>
        /// <param name="name"></param>
        /// <param name="currency"></param>
        /// <param name="startBalance"></param>
        /// <returns></returns>
        public static Wallet GenerateWallet(Wallet wallet, ref int transactionIdCounter)
        {
            // transactionIdCounter - для поддержания уникальности id транзакций между разными кошельками при исп. walletManager

            int transactionCount = random.Next(50, 90); // Случайное количество транзакций от 50 до 90

            for (int i = 0; i < transactionCount; i++)
            {
                DateTime date = DateTime.Now.AddDays(-random.Next(0, 90)); // Случайная дата в пределах последних 90 дней
                double amount = Math.Round(random.NextDouble() * 20000 - 10000, 2); // Случайная сумма от -10000 до +10000

                Transaction transaction;
                
                if (amount >= 0)
                {
                    transaction = new IncomeTransaction(transactionIdCounter++, date, amount, INCOMEDESCRIPTIONS[random.Next(0,4)]);
                }

                else if (wallet.GetCurrentBalance() + amount >= 0)
                {
                    transaction = new ExpenseTransaction(transactionIdCounter++, date, amount, EXPENSEDESCRIPTIONS[random.Next(0, 4)]);
                }
                else
                {
                    // Если сумма отрицательная и превышает текущий баланс, делаем транзакцию положительной
                    amount = -amount;
                    transaction = new IncomeTransaction(transactionIdCounter++, date, amount, INCOMEDESCRIPTIONS[random.Next(0, 4)]);
                }
                // Пример полиморфизма (Записываем наследников в родительский список:) )
                wallet.AddTransaction(transaction);
            }

            // Сортируем транзакции по дате
            wallet.Transactions = wallet.Transactions.OrderBy(t => t.Date).ToList();
            return wallet;
        }

    }
}
