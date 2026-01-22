using CommunityToolkit.Maui.Views;
using MoneyManager_2.ViewModel;

namespace MoneyManager_2.Views;

public partial class AddTransactionPage : ContentPage
{
    public AddTransactionPage(TransactionViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
