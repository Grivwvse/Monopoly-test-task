using Testing_Task_Monopoly.Models;

namespace Test_Testing_Task_Monopoly
{
    /// <summary>
    /// Класс для тестирования функционала кошелька (Wallet.cs)
    /// </summary>
    public class WalletTests
    {
        
        #region Тесты конструктора

        /// <summary>
        /// Проверка валидапции данных конструктора - позитивное тестирование 
        /// </summary>
        [Fact]
        public void Constructor_ValidParameters_ShouldCreateWalletSuccessfully()
        {
            // Arrange 
            int id = 1;
            string name = "Мой кошелек";
            string currency = "RUB";
            double startBalance = 1000;

            // Act 
            var wallet = new Wallet(id, name, currency, startBalance);

            // Assert 
            Assert.Equal(id, wallet.Id);
            Assert.Equal(name, wallet.Name);
            Assert.Equal(currency, wallet.Currency);
            Assert.Equal(startBalance, wallet.StartBalance);
            Assert.NotNull(wallet.GetTransactions());
            Assert.Empty(wallet.GetTransactions());
        }

        /// <summary>
        /// Проверка валидапции данных конструктора - негативное тестирование 
        /// </summary>
        [Fact]
        public void Constructor_EmptyName_ShouldThrowArgumentException()
        {
            // Arrange
            int id = 1;
            string emptyName = "";
            string currency = "RUB";
            double startBalance = 1000.0;

            // Act & Assert
            var exception = Assert.Throws<ArgumentException>(() =>
                new Wallet(id, emptyName, currency, startBalance));

            Assert.Equal("Некорректные данные для создания кошелька!", exception.Message);
        }
        #endregion

        #region Тесты баланса

        /// <summary>
        /// Проверка корректности изменения баланса при добавлении Income транзакции
        /// </summary>
        [Fact]
        public void GetCurrentBalance_WithIncomeTransaction_ShouldIncreaseBalance()
        {
            // Arrange
            var wallet = new Wallet(1, "Тест", "RUB", 1000.0);
            var incomeTransaction = new IncomeTransaction(1, DateTime.Now, 500.0, "Зарплата");

            // Act
            wallet.AddTransaction(incomeTransaction);
            double currentBalance = wallet.GetCurrentBalance();

            // Assert
            Assert.Equal(1500.0, currentBalance);
        }

        /// <summary>
        /// Проверка корректности изменения баланса при добавлении Expense транзакции
        /// </summary>
        [Fact]
        public void GetCurrentBalance_WithExpenseTransaction_ShouldDecreaseBalance()
        {
            // Arrange
            var wallet = new Wallet(1, "Тест", "RUB", 1000.0);
            var expenseTransaction = new ExpenseTransaction(1, DateTime.Now, 300.0, "Продукты");

            // Act
            wallet.AddTransaction(expenseTransaction);
            double currentBalance = wallet.GetCurrentBalance();

            // Assert
            Assert.Equal(700.0, currentBalance); 
        }

        #endregion

        
        #region Тесты добавления транзакций

        /// <summary>
        /// Проверка, что транзакции добавляются в коллекцию Transactions кошелька
        /// </summary>
        [Fact]
        public void AddTransaction_ValidIncomeTransaction_ShouldAddSuccessfully()
        {
            // Arrange
            var wallet = new Wallet(1, "Тест", "RUB", 1000.0);
            var incomeTransaction = new IncomeTransaction(1, DateTime.Now, 500.0, "Зарплата");

            // Act
            wallet.AddTransaction(incomeTransaction);

            // Assert
            Assert.Contains(incomeTransaction, wallet.GetTransactions());
        }

        [Fact]
        /// <summary>
        /// Проверка невозможности совершить трату, если баланс станет отрицательным
        /// </summary>
        public void AddTransaction_LackOfFunds_ShouldThrowInvalidOperationException()
        {
            // Arrange
            var wallet = new Wallet(1, "Тест", "RUB", 100.0);
            var expenseTransaction = new ExpenseTransaction(1, DateTime.Now, 200.0, "Дорогая покупка");

            // Act & Assert
            var exception = Assert.Throws<InvalidOperationException>(() =>
                wallet.AddTransaction(expenseTransaction));

            Assert.Equal("Недостаточно средств для проведения расходной транзакции!", exception.Message);
        }

        [Fact]
        /// <summary>
        /// Проверка невозможности добавить транзакцию с дублирующимся Id
        /// </summary>  
        public void AddTransaction_DuplicateTransactionId_ShouldThrowArgumentException()
        {
            // Arrange
            var wallet = new Wallet(1, "Тест", "RUB", 1000.0);
            var transaction1 = new IncomeTransaction(1, DateTime.Now, 500.0, "Первая транзакция");
            var transaction2 = new IncomeTransaction(1, DateTime.Now, 300.0, "Вторая транзакция"); 

            // Act
            wallet.AddTransaction(transaction1);

            // Assert
            var exception = Assert.Throws<ArgumentException>(() =>
                wallet.AddTransaction(transaction2));

            Assert.Equal("Транзакция с таким Id уже существует! (Parameter 'Id')", exception.Message);
        }

        [Fact]

        public void AddTransaction_BalanceOverflow_ShouldThrowSystemException()
        {
            // Arrange
            var wallet = new Wallet(1, "Тест", "RUB", double.MaxValue);
            var incomeTransaction = new IncomeTransaction(1, DateTime.Now, 1000.0, "Большой доход");
            // Act & Assert
            var exception = Assert.Throws<SystemException>(() =>
                wallet.AddTransaction(incomeTransaction));
            Assert.Equal("Произошла системная ошибка, ваш балас стал больше/меньше, чем предусматривает данная программа :(", exception.Message);
        }

        #endregion

        #region Тесты месячной статистики
        /// <summary>
        /// Проверка корректности подсчета месячного дохода
        /// </summary>
        [Fact]
        public void GetMonthlyIncome_WithIncomeTransactions_ShouldReturnCorrectSum()
        {
            // Arrange
            var wallet = new Wallet(1, "Тест", "RUB", 1000.0);
            var income1 = new IncomeTransaction(1, new DateTime(2023, 10, 5), 1000.0, "Зарплата");
            var income2 = new IncomeTransaction(2, new DateTime(2023, 10, 15), 500.0, "Премия");
            var income3 = new IncomeTransaction(3, new DateTime(2023, 11, 5), 800.0, "Другой месяц"); 

            wallet.AddTransaction(income1);
            wallet.AddTransaction(income2);
            wallet.AddTransaction(income3);

            // Act
            double monthlyIncome = wallet.GetMonthlyIncome(10, 2023);

            // Assert
            Assert.Equal(1500.0, monthlyIncome); 
        }
        /// <summary>
        /// Проверка корректности подсчета месячного расхода
        /// </summary>

        [Fact]
        public void GetMonthlyExpense_WithExpenseTransactions_ShouldReturnCorrectSum()
        {
            // Arrange
            var wallet = new Wallet(1, "Тест", "RUB", 5000.0);
            var expense1 = new ExpenseTransaction(1, new DateTime(2023, 10, 5), 1000.0, "Продукты");
            var expense2 = new ExpenseTransaction(2, new DateTime(2023, 10, 15), 500.0, "Транспорт");
            var expense3 = new ExpenseTransaction(3, new DateTime(2023, 11, 5), 800.0, "Другой месяц"); 

            wallet.AddTransaction(expense1);
            wallet.AddTransaction(expense2);
            wallet.AddTransaction(expense3);

            // Act
            double monthlyExpense = wallet.GetMonthlyExpense(10, 2023);

            // Assert
            Assert.Equal(-1500.0, monthlyExpense); 
        }

        #endregion
    }
}