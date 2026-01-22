using MoneyManager_2.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoneyManager_2.Services
{
    public interface ITransactionService
    {
        Task AddTransactionAsync(Transaction transaction);
        ObservableCollection<TransactionGroup> GetGroupedTransactions();

    }
}
