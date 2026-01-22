using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MoneyManager_2.Enums;

namespace MoneyManager_2.Models
{
    public class Transaction
    {
        public Guid Id { get; set; }                // For SQLite
        public DateTime Date { get; set; } = DateTime.Now;

        public string Category { get; set; } = string.Empty;       // Food, Fuel, Health
        public string Description { get; set; } = string.Empty;    // Optional note
        public string Note { get; set; } = string.Empty;
        public string Account { get; set; } = string.Empty;        // Cash, HDFC, SBI
        public decimal Amount { get; set; }
        public string FromAccount { get; set; } = string.Empty;
        public string ToAccount { get; set; } = string.Empty;
        public bool IsExpense { get; set; }

        public TransactionType TransactionType { get; set; } = TransactionType.Income;
    }
}
