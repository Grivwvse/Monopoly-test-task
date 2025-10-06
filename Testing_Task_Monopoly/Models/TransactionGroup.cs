using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Testing_Task_Monopoly.Models
{
    /// <summary>
    /// Структура для генерации месячного отчета по транзакциям
    /// </summary>
    public struct TransactionGroup
    {
        public string Type { get; set; }
        public double TotalAmount { get; set; }
        public List<Transaction> Transactions { get; set; }
        public TransactionGroup(string type, double totalAmount, List<Transaction> transactions)
        {
            Type = type;
            TotalAmount = totalAmount;
            Transactions = transactions;
        }
    }
}
