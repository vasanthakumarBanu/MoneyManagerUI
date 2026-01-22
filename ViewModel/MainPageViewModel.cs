using MoneyManager_2.Models;
using MoneyManager_2.Services;
using MoneyManager_2.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace MoneyManager_2.ViewModel
{
    public class MainPageViewModel : BindableObject
    {
        private readonly TransactionApiService _apiService;

        private ObservableCollection<TransactionGroup> _groupedTransactions = new();
        public ObservableCollection<TransactionGroup> GroupedTransactions
        {
            get => _groupedTransactions;
            set
            {
                _groupedTransactions = value;
                OnPropertyChanged();
            }
        }
        public ICommand AddTransactionCommand { get; }

        public MainPageViewModel(TransactionApiService transactionService)
        {
            _apiService = transactionService;

            AddTransactionCommand = new Command(async () =>
            {
                await Shell.Current.GoToAsync(nameof(AddTransactionPage));
            });
        }

        public async Task LoadAsync()
       {
            GroupedTransactions.Clear();

            var transactions = await _apiService.GetAllAsync();

            var groups = transactions
                .OrderByDescending(t => t.Date)
                .GroupBy(t => t.Date.Date)
                .Select(g =>
                {
                    var group = new TransactionGroup(g.Key);

                    foreach (var transaction in g)
                        group.Add(transaction);

                    return group;
                });

            foreach (var group in groups)
                GroupedTransactions.Add(group);
        }
    }
}
