using Microsoft.Maui.Controls;
using MoneyManager_2.Enums;
using MoneyManager_2.Models;
using MoneyManager_2.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace MoneyManager_2.ViewModel
{
    public class TransactionViewModel : BindableObject
    {
        // 🔹 DATA MODEL
        public Transaction Transaction { get; } = new();

        // ================= PROPERTIES =================

        private readonly TransactionApiService _transactionService;

        public DateTime Date
        {
            get => Transaction.Date;
            set
            {
                Transaction.Date = value;
                OnPropertyChanged();
            }
        }

        public decimal Amount
        {
            get => Transaction.Amount;
            set
            {
                Transaction.Amount = value;
                OnPropertyChanged();
                UpdateSaveState();
            }
        }

        public string Note
        {
            get => Transaction.Note;
            set
            {
                Transaction.Note = value;
                OnPropertyChanged();
            }
        }

        public string Description
        {
            get => Transaction.Description;
            set
            {
                Transaction.Description = value;
                OnPropertyChanged();
            }
        }

        public string SelectedCategory
        {
            get => Transaction.Category;
            set
            {
                Transaction.Category = value;
                OnPropertyChanged();
                IsCategoryPanelVisible = false;
            }
        }

        public string SelectedAccount
        {
            get => Transaction.Account;
            set
            {
                Transaction.Account = value;
                OnPropertyChanged();
                IsAccountPanelVisible = false;
            }
        }

        public string FromAccount
        {
            get => Transaction.FromAccount;
            set
            {
                Transaction.FromAccount = value;
                OnPropertyChanged();
            }
        }

        public string ToAccount
        {
            get => Transaction.ToAccount;
            set
            {
                Transaction.ToAccount = value;
                OnPropertyChanged();
            }
        }


        private TransactionType _transactionType = TransactionType.Income;

        public TransactionType TransactionType
        {
            get => _transactionType;
            set
            {
                if(Transaction.TransactionType != value)
                {
                    this.Amount = 0;
                    this.Note = string.Empty;
                    this.Description = string.Empty;
                    this.Date = DateTime.Now;
                }
                _transactionType = value;
                Transaction.TransactionType = value;

                OnPropertyChanged();
                OnPropertyChanged(nameof(IsIncome));
                OnPropertyChanged(nameof(IsExpense));
                OnPropertyChanged(nameof(IsTransfer));
                OnPropertyChanged(nameof(IsCategoryVisible));
                OnPropertyChanged(nameof(IsAccountVisible));
                OnPropertyChanged(nameof(IsTransferVisible));

                CloseAllPanels();
            }
        }

        public bool IsIncome => TransactionType == TransactionType.Income;
        public bool IsExpense => TransactionType == TransactionType.Expense;
        public bool IsTransfer => TransactionType == TransactionType.Transfer;
        public bool IsCategoryVisible => !IsTransfer;
        public bool IsAccountVisible => !IsTransfer;
        public bool IsTransferVisible => IsTransfer;

        // ================= CATEGORY =================

        public ObservableCollection<string> Categories { get; } =
            new() { "Food", "Travel", "Shopping", "Bills" };


        // ================= ACCOUNT =================

        public ObservableCollection<string> Accounts { get; } =
            new() { "Cash", "Bank", "UPI" };

        // ================= PANELS =================

        private bool isCategoryPanelVisible;
        public bool IsCategoryPanelVisible
        {
            get => isCategoryPanelVisible;
            set
            {
                if (isCategoryPanelVisible != value)
                {
                    isCategoryPanelVisible = value;
                    OnPropertyChanged(nameof(IsCategoryPanelVisible));
                }
            }
        }

        private bool isAccountPanelVisible;
        public bool IsAccountPanelVisible
        {
            get => isAccountPanelVisible;
            set
            {
                if (isAccountPanelVisible != value)
                {
                    isAccountPanelVisible = value;
                    OnPropertyChanged(nameof(IsAccountPanelVisible));
                }
            }
        }

        private bool isFromAccountPanelVisible;
        public bool IsFromAccountPanelVisible
        {
            get => isFromAccountPanelVisible;
            set
            {
                if (isFromAccountPanelVisible != value)
                {
                    isFromAccountPanelVisible = value;
                    OnPropertyChanged(nameof(IsFromAccountPanelVisible));
                }
            }
        }

        private bool isToAccountPanelVisible;
        public bool IsToAccountPanelVisible
        {
            get => isToAccountPanelVisible;
            set
            {
                if (isToAccountPanelVisible != value)
                {
                    isToAccountPanelVisible = value;
                    OnPropertyChanged(nameof(IsToAccountPanelVisible));
                }
            }
        }

        private string _title;
        public string Title
        {
            get => _title;
            set
            {
                _title = value;
                OnPropertyChanged();
                UpdateSaveState();
            }
        }

        private bool _canSave;
        public bool CanSave
        { 
            get => _canSave;
            set
            {
                _canSave = value;
                OnPropertyChanged();
            }
        }

        // ================= COMMANDS =================

        public ICommand SelectIncomeCommand { get; }
        public ICommand SelectExpenseCommand { get; }
        public ICommand SelectTransferCommand { get; }
        public ICommand ShowCategoryCommand { get; }
        public ICommand ShowAccountCommand { get; }
        public ICommand ShowFromAccountPanelCommand { get; }
        public ICommand ShowToAccountPanelCommand { get; }
        public ICommand SaveCommand { get; }

        // ================= CONSTRUCTOR =================

        public TransactionViewModel(TransactionApiService transactionService)
        {
            this._transactionService = transactionService;          

            // default selections
            SelectedCategory = Categories.FirstOrDefault();
            SelectedAccount = Accounts?.FirstOrDefault();
            FromAccount = Accounts?.FirstOrDefault();
            ToAccount = Accounts[1] ?? "0";

            SelectIncomeCommand = new Command(() => TransactionType = TransactionType.Income);
            SelectExpenseCommand = new Command(() => TransactionType = TransactionType.Expense);
            SelectTransferCommand = new Command(() => TransactionType = TransactionType.Transfer);
            SaveCommand = new Command(async () => await Save(), () => CanSave);

            ShowCategoryCommand = new Command(() =>
            {
                CloseAllPanels();
                IsCategoryPanelVisible = true;
            });

            ShowAccountCommand = new Command(() =>
            {
                CloseAllPanels();
                IsAccountPanelVisible = true;
            });

            ShowFromAccountPanelCommand = new Command(() =>
            {
                CloseAllPanels();
                IsFromAccountPanelVisible = true;
            });

            ShowToAccountPanelCommand = new Command(() =>
            {
                CloseAllPanels();
                IsToAccountPanelVisible = true;
            });
        }

        void UpdateSaveState()
        {
            CanSave = Amount > 0;

            ((Command)SaveCommand).ChangeCanExecute();
        }

        async Task Save()
        {
            await _transactionService.AddAsync(Transaction);
            await Shell.Current.GoToAsync("..");
        }

        void CloseAllPanels()
        {

            IsCategoryPanelVisible = false;
            IsAccountPanelVisible = false;
            IsFromAccountPanelVisible = false;
            IsToAccountPanelVisible = false;
        }
    }
}
