using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Testing_Task_Monopoly.Models;
using Testing_Task_Monopoly.Services;
using Xunit;

namespace Test_Testing_Task_Monopoly;

    public class WalletManagerTests
    {

    #region Тестирование создания кошельков (Учет ID)
        /// <summary>
        /// Тестирвование уникальности ID при создании нескольких кошельков
        /// </summary>
        [Fact]
        public void CreateWallet_MultipleWallets_ShouldHaveUniqueIds()
        {
            // Arrange
            var walletManager = new WalletManager();

            // Act
            int id1 = walletManager.CreateWallet("Кошелек 1", "RUB", 1000);
            int id2 = walletManager.CreateWallet("Кошелек 2", "USD", 2000);
            int id3 = walletManager.CreateWallet("Кошелек 3", "EUR", 3000);

            // Assert
            Assert.Equal(1, id1);
            Assert.Equal(2, id2);
            Assert.Equal(3, id3);

            var allWallets = walletManager.GetAllWallets();
            Assert.Equal(3, allWallets.Count);
        }
    #endregion

    #region Тесты добавления транзакций

        /// <summary>
        /// Тестирование уникальности ID транзакций при добавлении в разные кошельки
        /// </summary>
        [Fact]
        public void AddTransaction_MultipleWallets_ShouldHaveUniqueTransactionIds()
        {
            // Arrange
            var walletManager = new WalletManager();
            int wallet1Id = walletManager.CreateWallet("Кошелек 1", "RUB", 1000);
            int wallet2Id = walletManager.CreateWallet("Кошелек 2", "USD", 2000);

            // Act
            walletManager.AddTransaction(wallet1Id, DateTime.Now, 500, "Доход 1", TransactionType.INCOME);
            walletManager.AddTransaction(wallet2Id, DateTime.Now, 300, "Доход 2", TransactionType.INCOME);
            walletManager.AddTransaction(wallet1Id, DateTime.Now, 100, "Расход 1", TransactionType.EXPENSE);

            // Assert
            var wallet1Transactions = walletManager.GetWalletTransactions(wallet1Id);
            var wallet2Transactions = walletManager.GetWalletTransactions(wallet2Id);

            // Проверяем уникальносмть ID
            Assert.Equal(1, wallet1Transactions[0].Id); 
            Assert.Equal(2, wallet2Transactions[0].Id);  
            Assert.Equal(3, wallet1Transactions[1].Id); 
        }
    #endregion


    #region Тестирование Получения трех самых больших расходов для всех кошельков

        /// <summary>
        /// Проверка получения трех самых больших расходов для всех кошельков
        /// </summary>
        [Fact]
        public void GetTopThreeExpensesForAllWallets_WithExpenses_ReturnsTopThree()
        {
            // Arrange
            var walletManager = new WalletManager();
            int walletId = walletManager.CreateWallet("Тестовый кошелек", "RUB", 5000.0);
            DateTime date = new DateTime(2024, 10, 15);

            walletManager.AddTransaction(walletId, date, 1000.0, "Топ 1 расход", TransactionType.EXPENSE);
            walletManager.AddTransaction(walletId, date, 500.0, "Топ 2 расход", TransactionType.EXPENSE);
            walletManager.AddTransaction(walletId, date, 100.0, "Топ 4 расход", TransactionType.EXPENSE);
            walletManager.AddTransaction(walletId, date, 200.0, "Топ 3 расход", TransactionType.EXPENSE);

            // Act
            var result = walletManager.GetTopThreeExpensesForAllWallets(10, 2024);

            // Assert
            var walletExpenses = result.First().Value;
            Assert.Equal(3, walletExpenses.Count);
            Assert.Equal("Топ 1 расход", walletExpenses[0].Description);
            Assert.Equal("Топ 2 расход", walletExpenses[1].Description);
            Assert.Equal("Топ 3 расход", walletExpenses[2].Description);
        }
    #endregion

    #region Тестирование Получения трех самых больших расходов для всех кошельков

        /// <summary>
        /// Проверка корректности генерации отчета
        /// </summary>
        [Fact]
        public void CreateReport_WithMixedTransactions_ReturnsCorrectGroupsSortedByAmount()
        {
            // Arrange
            var walletManager = new WalletManager();
            int walletId = walletManager.CreateWallet("Кошелек 1", "RUB", 1000);

            // Добавляем доходы
            walletManager.AddTransaction(walletId, new DateTime(2023, 10, 5), 2000, "Зарплата", TransactionType.INCOME);
            walletManager.AddTransaction(walletId, new DateTime(2023, 10, 15), 600, "Премия", TransactionType.INCOME);
            walletManager.AddTransaction(walletId, new DateTime(2023, 11, 6), 1200, "Другое", TransactionType.INCOME);


            // Добавляем расходы
            walletManager.AddTransaction(walletId, new DateTime(2023, 10, 5), 1000, "Продукты", TransactionType.EXPENSE);
            walletManager.AddTransaction(walletId, new DateTime(2023, 11, 10), 500, "Коммуналка", TransactionType.EXPENSE);
            walletManager.AddTransaction(walletId, new DateTime(2023, 10, 7), 500, "Ремонт", TransactionType.EXPENSE);
            walletManager.AddTransaction(walletId, new DateTime(2023, 10, 3), 150, "Другое", TransactionType.EXPENSE);

            // Act
            var result = walletManager.CreateWalletReport(walletId, 10, 2023);

            // Assert
            Assert.Equal(2, result.Count);

            // Проверяем что группы отсортированы по убыванию суммы
            Assert.Equal("Пополнение", result[0].Type); // Самая большая сумма у поступления
            Assert.Equal(2600.0, result[0].TotalAmount); // Проверяем общую сумму
            // Проверяем сортировку транзакций внутри группы постукплений по дате от самых старых до новых
            Assert.Equal(new DateTime(2023, 10, 5), result[0].Transactions[0].Date); 
            Assert.Equal(new DateTime(2023, 10, 15), result[0].Transactions[1].Date);
            // Проверяем количество транзакций в группе (должно быть 2 в выбранный нами месяц)
            Assert.Equal(2, result[0].Transactions.Count);

            //Аналогично для трат
            Assert.Equal("Траты", result[1].Type); // Самая большая сумма у поступления
            Assert.Equal(1650.0, result[1].TotalAmount); // Проверяем общую сумму за указанный месяц
            Assert.Equal(new DateTime(2023, 10, 3), result[1].Transactions[0].Date);
            Assert.Equal(new DateTime(2023, 10, 5), result[1].Transactions[1].Date);
            Assert.Equal(new DateTime(2023, 10, 7), result[1].Transactions[2].Date);
            Assert.Equal(3, result[1].Transactions.Count);

        }
    #endregion

    #region Тестирование проверки существования кошелька
        /// <summary>
        /// Проверяем что при попытке получить баланс несуществующего кошелька выбрасывается исключение
        /// </summary>
        [Fact]
        public void GetWalletCurrentBalance_NonExistWallet_ShouldThrowArgumentException()
        {
            // Arrange
            var walletManager = new WalletManager();

            // Act & Assert
            var exception = Assert.Throws<ArgumentException>(() =>
                walletManager.GetWalletCurrentBalance(999));

            Assert.Equal("Кошелек с ID 999 не найден!", exception.Message);
        }

    #endregion



    #region Тесты методов-оберток
        /// <summary>
        /// Проверка корректности получения валюты кошелька
        /// </summary>
        [Fact]
        public void GetWalletCurrency_ShouldReturnCorrectCurrency()
        {
            // Arrange
            var walletManager = new WalletManager();
            int walletId = walletManager.CreateWallet("Тест", "EUR", 1000);

            // Act
            string currency = walletManager.GetWalletCurrency(walletId);

            // Assert
            Assert.Equal("EUR", currency);
        }

        /// <summary>
        /// Проверка корректности подсчета месячного дохода
        /// </summary>
        [Fact]
        public void GetWalletMonthlyIncome_ShouldReturnCorrectSum()
        {
            // Arrange
            var walletManager = new WalletManager();
            int walletId = walletManager.CreateWallet("Тест", "RUB", 1000);

            walletManager.AddTransaction(walletId, new DateTime(2023, 10, 5), 1000, "Зарплата", TransactionType.INCOME);
            walletManager.AddTransaction(walletId, new DateTime(2023, 10, 15), 500, "Премия", TransactionType.INCOME);
            walletManager.AddTransaction(walletId, new DateTime(2023, 11, 5), 800, "Другое", TransactionType.INCOME);

            // Act
            double monthlyIncome = walletManager.GetWalletMonthlyIncome(walletId, 10, 2023);

            // Assert
            Assert.Equal(1500.0, monthlyIncome); // Только октябрь 2023
        }

        /// <summary>
        /// Проверка корректности подсчета месячного расхода
        /// </summary>
        [Fact]
        public void GetWalletMonthlyExpense_ShouldReturnCorrectSum()
        {
            // Arrange
            var walletManager = new WalletManager();
            int walletId = walletManager.CreateWallet("Тест", "RUB", 10000);

            walletManager.AddTransaction(walletId, new DateTime(2023, 10, 5), 1000, "Зарплата", TransactionType.EXPENSE);
            walletManager.AddTransaction(walletId, new DateTime(2023, 10, 15), 500, "Премия", TransactionType.EXPENSE);
            walletManager.AddTransaction(walletId, new DateTime(2023, 11, 5), 800, "Другое", TransactionType.EXPENSE);

            // Act
            double monthlyIncome = walletManager.GetWalletMonthlyExpense(walletId, 10, 2023);

            // Assert
            Assert.Equal(-1500.0, monthlyIncome); // Только октябрь 2023
        }
    #endregion
}
