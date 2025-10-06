
# **Тестовое задание "Разработка приложения для учета личных финансов"**

# Структура

Основные сущности:
* Перечисление TransactionType.cs - содержит перечисление типов транзакций  (Expense/Income)
* Transaction.cs - абстракнтый класс для транзакций (Использует TransactionType.cs)
* ExpenseTransactions.cs - класс для расходных транзакций (наследование от Transaction.cs)
* IncomeTransactions.cs - класс для пополняющих транзакций (наследование от Transaction.cs)
* Wallet.cs - класс кошелька (использует Transactions)
* TransactionGroup.cs - класс, описывающий структуру отчета

Основые сервисы:
* DataGenerator.cs - содержит методы генерации транзакций для конкретного кошелька (Wallet)
* Report.cs - содержит методы для генерации отчетов (использует TransactionGroup.cs)
* WalletManager.cs - класс для управления кошельками.

# Модульное тестирвоание
Были разработанны следующие тесты:
* WalletTests.cs - покрывающие функционал Wallet.cs
* WalletManager.cs - покрывающие функционал WalletManager.cs
Общее число тестов - 18
