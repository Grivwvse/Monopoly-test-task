using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Testing_Task_Monopoly.Models;

namespace Test_Testing_Task_Monopoly
{
    public class TransactionTest
    {
        #region Тесты конструктора IncomeTransaction
        [Fact]
        public void IncomeTransaction_ValidAmount_ShouldCreateSuccessfully()
        {
            // Arrange
            int id = 1;
            DateTime date = DateTime.Now;
            double amount = 500;
            string description = "Доход";
            // Act
            var incomeTransaction = new IncomeTransaction(id, date, amount, description);
            // Assert
            Assert.Equal(id, incomeTransaction.Id);
            Assert.Equal(date, incomeTransaction.Date);
            Assert.Equal(amount, incomeTransaction.Amount);
            Assert.Equal(description, incomeTransaction.Description);
            Assert.Equal(TransactionType.INCOME, incomeTransaction.Type);
        }

        [Fact]
        public void IncomeTransaction_NegativeAmount_ShouldThrowArgumentException()
        {
            // Arrange
            int id = 1;
            DateTime date = DateTime.Now;
            double amount = -500; // Отрицательная сумма
            string description = "Доход";
            // Act & Assert
            var exception = Assert.Throws<ArgumentException>(() => new IncomeTransaction(id, date, amount, description));
            Assert.Equal("Сумма пополнения не может быть отрицательной!", exception.Message);
        }
        #endregion

        #region Тесты конструктора ExpenseTransaction

        [Fact]
        public void ExpenseTransaction_ValidAmount_ShouldCreateSuccessfully()
        {
            // Arrange
            int id = 1;
            DateTime date = DateTime.Now;
            double amount = -300;
            string description = "Расход";
            // Act
            var expenseTransaction = new ExpenseTransaction(id, date, amount, description);
            // Assert
            Assert.Equal(id, expenseTransaction.Id);
            Assert.Equal(date, expenseTransaction.Date);
            Assert.Equal(amount, expenseTransaction.Amount);
            Assert.Equal(description, expenseTransaction.Description);
            Assert.Equal(TransactionType.EXPENSE, expenseTransaction.Type);
        }

        [Fact]
        public void ExpenseTransaction_NegativeAmount_ShouldThrowArgumentException()
        {
            // Arrange
            int id = 1;
            DateTime date = DateTime.Now;
            double amount = 300; 
            string description = "Расход";
            // Act & Assert
            var expenseTransaction = new ExpenseTransaction(id, date, amount, description);
            // Assert
            Assert.Equal(id, expenseTransaction.Id);
            Assert.Equal(date, expenseTransaction.Date);
            Assert.Equal(-amount, expenseTransaction.Amount);
            Assert.Equal(description, expenseTransaction.Description);
            Assert.Equal(TransactionType.EXPENSE, expenseTransaction.Type);
        }
    }
        #endregion
}
