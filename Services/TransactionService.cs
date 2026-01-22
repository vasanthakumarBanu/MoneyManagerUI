using MoneyManager_2.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoneyManager_2.Services
{
    public class TransactionService : ITransactionService
    {
        private readonly TransactionApiService _apiService;

        private readonly ObservableCollection<TransactionGroup> _groups = new();

        public ObservableCollection<TransactionGroup> GetGroupedTransactions() => _groups;

        public TransactionService(TransactionApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task LoadAsync()
        {
            _groups.Clear();

            var transactions = await _apiService.GetAllAsync();

            var grouped = transactions
                .GroupBy(t => t.Date.Date)
                .OrderByDescending(g => g.Key);

            foreach (var g in grouped)
            {
                var group = new TransactionGroup(g.Key);

                foreach (var transaction in g)
                {
                    group.Add(transaction);
                }

                foreach (var t in g)
                    group.Add(t);

                _groups.Add(group);
            }
        }

        public async Task AddTransactionAsync(Transaction transaction)
        {
            await _apiService.AddAsync(transaction); // 1️⃣ save
            await LoadAsync();
        }

    }
}
