
using System.Xml.Serialization;
using Testing_Task_Monopoly.Models;
using Testing_Task_Monopoly.Services;

public static class Program
{

    private static WalletManager walletManager = new WalletManager();
    public static void Main(string[] args)
    {
        Console.WriteLine("---Приложение для учета личных финансов---");

        bool exit = false;

        Console.WriteLine("\n--Меню--");
        Console.WriteLine("1. Создать кошелек");
        Console.WriteLine("2. Мои кошельки");
        Console.WriteLine("3. Добавить транзакцию");
        Console.WriteLine("4. Посмотреть транзакции кошелька");
        Console.WriteLine("5. Сгенерировать отчет за месяц");
        Console.WriteLine("6. Заполнить кошелек случайными данными");
        Console.WriteLine("7. Вывести топ 3 расходов из каждого кошелька");
        Console.WriteLine("8. Экспортировать данные");
        Console.WriteLine("9. Импортировать данные (текущие состояние будет утерянно!)");
        Console.WriteLine("10. Сохранить данные в БД");
        Console.WriteLine("11. Загрузить данные из БД (текущее состояние будет утерянно!)");
        Console.WriteLine("0. Выход");

        try
        {
            while (!exit)
            {
                switch (Console.ReadLine())
                {
                    case "1":
                        CreateWallet();
                        break;
                    case "2":
                        ShowMyWallets();
                        break;
                    case "3":
                        AddTransaction();
                        break;
                    case "4":
                        ShowWalletTransactions();
                        break;
                    case "5":
                        GenerateMonthlyReport();
                        break;
                    case "6":
                        FillWalletWithRandomData();
                        break;
                    case "7":
                        ShowTopThreeExpenses();
                        break;
                    case "8":
                        ExportData();
                        break;
                    case "9":
                        ImportData();
                        break;
                    case "10":
                        SaveChangesToDB();
                        break;
                    case "11":
                        LoadDataFromDB();
                        break;
                    case "0":
                        exit = true;
                        break;
                    default:
                        Console.WriteLine("Неверный выбор. Пожалуйста, выберите снова.");
                        break;
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Произошла ошибка: {ex.Message}");
        }
    }


    private static void SaveChangesToDB()
    {
        walletManager.SaveDataToDB();
    }

    public static void LoadDataFromDB()
    {
        walletManager.LoadDataFromDB();
    }

    private static void ExportData()
    {
        Console.WriteLine("\n--Вы вошли в меню Экспорта кошельков--");

        Console.Write("Введите путь для созранения файла: ");
        string filePath = Console.ReadLine();
        try
        {
            walletManager.ExportData(filePath);
            Console.WriteLine("Экспорт успешно завершен!");
        }
        catch (Exception)
        {

            throw;
        }
    }

    private static void ImportData()
    {
        Console.WriteLine("\n--Вы вошли в меню импорта кошельков--");
        Console.WriteLine("\n--ВАЖОНО!: Все текущие закписи будут перезаписаны!--");

        Console.Write("Введите путь к файлу для импорта: ");
        string filePath = Console.ReadLine();
        try
        {
            walletManager.ImportData(filePath);
            Console.WriteLine("Импорт успешно завершен!");
        }
        catch (Exception)
        {

            throw;
        }
    }

    private static void CreateWallet()
    {
        Console.WriteLine("\n--Вы вошли в меню создания кошелька--");

        Console.Write("Введите название кошелька: ");
        string name = Console.ReadLine();

        Console.Write("Введите валюту (RUB, USD, EUR и т.д.): ");
        string currency = Console.ReadLine();

        Console.Write("Введите начальный баланс: ");
        var startBalance = Convert.ToDouble(Console.ReadLine());

        try
        {
            int walletId = walletManager.CreateWallet(name, currency, startBalance);
            Console.WriteLine($"Кошелек '{name}' успешно создан с ID: {walletId}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при создании кошелька: {ex.Message}");
        }
    }

    private static void ShowMyWallets()
    {
        Console.WriteLine("\n-- Мои кошельки --");

        try
        {
            var wallets = walletManager.GetAllWallets();

            Console.WriteLine($"{"ID"} {"Название"} {"Валюта"} {"Баланс"}");

            foreach (var wallet in wallets)
            {
                double balance = walletManager.GetWalletCurrentBalance(wallet.Id);
                string currency = walletManager.GetWalletCurrency(wallet.Id);
                Console.WriteLine($"{wallet.Id} {wallet.Name} {currency} {balance:F2}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при получении кошельков: {ex.Message}");
        }
    }

    private static void AddTransaction()
    {
        Console.WriteLine("\n-- Меню добавления транзакции --");

        ShowMyWallets();

        Console.Write("\nВведите ID кошелька: ");
        var walletId = Convert.ToInt32(Console.ReadLine());


        Console.WriteLine("Выберите тип транзакции:");
        Console.WriteLine("1. Доход");
        Console.WriteLine("2. Расход");

        string typeChoice = Console.ReadLine();
        TransactionType transactionType;

        switch (typeChoice)
        {
            case "1":
                transactionType = TransactionType.INCOME;
                break;
            case "2":
                transactionType = TransactionType.EXPENSE;
                break;
            default:
                Console.WriteLine("Неверный тип транзакции!");
                return;
        }

        Console.Write("Введите сумму: ");
        var amount = Convert.ToDouble(Console.ReadLine());

        Console.Write("Введите описание: ");
        string description = Console.ReadLine();

        try
        {
            walletManager.AddTransaction(walletId, DateTime.Now, amount, description, transactionType);
            Console.WriteLine($" Транзакция на сумму {amount} успешно добавлена!");
            Console.WriteLine($"Новый баланс: {walletManager.GetWalletCurrentBalance(walletId):F2} {walletManager.GetWalletCurrency(walletId)}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при добавлении транзакции: {ex.Message}");
        }
    }

    private static void ShowWalletTransactions()
    {
        Console.WriteLine("\n-- Просмотр транзакций кошелька --");

        ShowMyWallets();

        Console.WriteLine("\nВведите id кошелька транзакции которого хотите посмотреть: ");
        var walletId = Convert.ToInt32(Console.ReadLine());

        try
        {
            foreach (var transaction in walletManager.GetWalletTransactions(walletId))
            {
                Console.WriteLine($" {transaction.Id, -2} | {GetDisplayName(transaction.Type)} | {transaction.Date.ToShortDateString()} | {transaction.Description} | {transaction.Amount} {walletManager.GetWalletCurrency(1)}");
            }

            Console.WriteLine($"Текущий баланс: {walletManager.GetWalletCurrentBalance(walletId)} {walletManager.GetWalletCurrency(walletId)}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при получении транзакций: {ex.Message}");
        }
    }

    private static void GenerateMonthlyReport()
    {
        Console.WriteLine("\n-- Меню генерации отчета --");
        ShowMyWallets();
        Console.Write("\nВведите ID кошелька: ");
        int walletId = Convert.ToInt32( Console.ReadLine());

        Console.Write("Введите месяц (1-12): ");
        int month = Convert.ToInt32(Console.ReadLine());

        Console.Write("Введите год: ");
        int year = Convert.ToInt32(Console.ReadLine());

        try
        {
            var report = walletManager.CreateWalletReport(walletId, month, year);
            Console.WriteLine($"----- Отчет за {month}.{year}г. -----");
            foreach (var group in report)
            {
                Console.WriteLine($"{group.Type} (Всего: {group.TotalAmount:F2}):");
                foreach (var transaction in group.Transactions)
                {
                    Console.WriteLine($"ID: {transaction.Id}, Дата: {transaction.Date:dd.MM.yyyy}, " +
                                     $"Сумма: {Math.Abs(transaction.Amount):F2}, Описание: {transaction.Description}");
                }
                Console.WriteLine();
            }

            Console.WriteLine("------------------");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при генерации отчета: {ex.Message}");
        }
    }

    private static void FillWalletWithRandomData()
    {
        Console.WriteLine("\n-- Меню заполнения колшелька --");
        ShowMyWallets();

        Console.Write("\nВведите ID кошелька: ");
        int walletId = Convert.ToInt32(Console.ReadLine());

        try
        {
            walletManager.FillWalletByRandom(walletId);
            Console.WriteLine("Кошелек успешно заполнен случайными данными!");
        }
        catch (Exception ex)
        {

            Console.WriteLine($"Ошибка при генерации данных: {ex.Message}");
        }
        
    }

    private static void ShowTopThreeExpenses()
    {
        Console.WriteLine("\n-- Топ 3 трат за месяц для каждого кошелька --");

        Console.Write("Введите месяц (1-12): ");
        int month = Convert.ToInt32(Console.ReadLine());

        Console.Write("Введите год: ");
        int year = Convert.ToInt32(Console.ReadLine());

        try
        {
            var topThreeExpenses = walletManager.GetTopThreeExpensesForAllWallets(month, year);

            foreach (var value in topThreeExpenses)
            {
                var walletInfo = value.Key;
                var expenses = value.Value;

                Console.WriteLine($"\nКошелек: {walletInfo.Name} (ID: {walletInfo.Id}, {walletInfo.Currency})");
                Console.WriteLine($" Топ-{expenses.Count} трат:");
                for (int i = 0; i < expenses.Count; i++)
                {
                    var expense = expenses[i];
                    Console.WriteLine($"   {i + 1}. {expense.Date:dd.MM.yyyy} | {Math.Abs(expense.Amount):F2} {walletInfo.Currency} | {expense.Description}");
                }

            }
        }
        catch (Exception ex)
        {

            Console.WriteLine($"Ошибка при генерации отчета: {ex.Message}");
        }
    }

    public static string GetDisplayName(this TransactionType type)
    {
        return type == TransactionType.INCOME ? "Доход" : "Расход";
    }

}

