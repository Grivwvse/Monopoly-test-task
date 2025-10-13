using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Testing_Task_Monopoly.Models;

namespace Testing_Task_Monopoly.Services
{
    public static class DataExchange
    {
        /// <summary>
        /// Экспорт данных всех кошельков в JSON файл асинхронно
        /// </summary>
        /// <param name="filename"></param>
        /// <param name="wallets"></param>
        /// <returns></returns>
        public static async Task ExportData(string filePath, List<Wallet> wallets)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("Некорректный путь : ", nameof(filePath));

            filePath = filePath + "Backup-" + DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss") + ".json";

            // Создаем data transfer object (DTO) для сериализации, поскольку напрямую сериализовать наши модели не получится из-за инкапсуляции
            List<WalletDto> walletDtos = new List<WalletDto>();

            // Заполняем DTO из наших моделей
            foreach (var wallet in wallets)
            {
                List<TransactionDto> transactionDtos = new List<TransactionDto>();
                foreach (var transaction in wallet.GetTransactions().OrderBy(t => t.Id))
                {
                    transactionDtos.Add(new TransactionDto(transaction.Id, transaction.Date, transaction.Amount, transaction.Description, transaction.Type));
                }
                walletDtos.Add(new WalletDto(wallet.Id, wallet.Name, wallet.Currency, wallet.StartBalance, transactionDtos));
            }

            // Сериализуем DTO в JSON и записываем в файл
            string json = JsonSerializer.Serialize(walletDtos);
            await File.WriteAllTextAsync(filePath, json);

        }

        public static async Task<List<Wallet>> ImportData(string filePath)
        {
            // проверяем наличие файла
            if (!File.Exists(filePath))
            {
                throw new ArgumentException("Файл не найден!");
            }

            // Читаем JSON из файла и десериализуем в DTO
            List<WalletDto> walletDtos = JsonSerializer.Deserialize<List<WalletDto>>(await File.ReadAllTextAsync(filePath));
            List<Wallet> wallets = new List<Wallet>();
            // Заполняем наши модели из DTO
            foreach (var walletdto in walletDtos)
            {
                Wallet wallet = new Wallet(walletdto.Id, walletdto.Name, walletdto.Currency, walletdto.StartBalance);
                var sortedTransactions = walletdto.Transactions.OrderBy(t => t.Id);
                foreach (var transaction in sortedTransactions)
                {
                    if (transaction.Type == TransactionType.INCOME)
                    {
                        wallet.AddTransaction(new IncomeTransaction(transaction.Id, transaction.Date, transaction.Amount, transaction.Description));
                    }
                    else if (transaction.Type == TransactionType.EXPENSE)
                    {
                        wallet.AddTransaction(new ExpenseTransaction(transaction.Id, transaction.Date, transaction.Amount, transaction.Description));
                    }
                }
                wallet.SortTransactionsByDate();
                wallets.Add(wallet);
            }
            return wallets;
        }


        private class WalletDto
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Currency { get; set; }
            public double StartBalance { get; set; }
            public List<TransactionDto> Transactions { get; set; }

            public WalletDto()
            {
                Name = string.Empty;
                Currency = string.Empty;
                Transactions = new List<TransactionDto>();
            }
            public WalletDto(int id, string name, string currency, double startBalance, List<TransactionDto> transactions)
            {
                Id = id;
                Name = name;
                Currency = currency;
                StartBalance = startBalance;
                Transactions = transactions;
            }
        }

         private class TransactionDto
         {
             public int Id { get; set; }
             public DateTime Date { get; set; }
             public double Amount { get; set; }
             public string Description { get; set; }
             public TransactionType Type { get; set; }
             public TransactionDto()
             {
                 Description = string.Empty;
             }
             public TransactionDto(int id, DateTime date, double amount, string description, TransactionType type)
             {
                 Id = id;
                 Date = date;
                 Amount = amount;
                 Description = description;
                 Type = type;
             }
         }
        
    }




}
