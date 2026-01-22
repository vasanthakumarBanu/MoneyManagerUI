using MoneyManager_2.Enums;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoneyManager_2.Models
{
    public class TransactionGroup : ObservableCollection<Transaction>
    {
        public DateTime Date { get; }

        public string Day => Date.Day.ToString();
        public string WeekDay => Date.ToString("ddd");
        public string MonthYear => Date.ToString("MMM yyyy");

        public decimal TotalIncome =>
            this.Where(t => t.TransactionType == TransactionType.Income)
                .Sum(t => t.Amount);

        public decimal TotalExpense =>
            this.Where(t => t.TransactionType == TransactionType.Expense)
                .Sum(t => t.Amount);

        public TransactionGroup(DateTime date)
        {
            Date = date;

            CollectionChanged += (_, __) =>
            {
                OnPropertyChanged(new PropertyChangedEventArgs(nameof(TotalIncome)));
                OnPropertyChanged(new PropertyChangedEventArgs(nameof(TotalExpense)));
            };
        }
    }

}
