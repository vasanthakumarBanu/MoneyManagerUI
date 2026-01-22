using CommunityToolkit.Maui.Views;
using System.Windows.Input;
namespace MoneyManager_2.Views;

public partial class MessagePopUp : Popup
{
    public string Message { get; }
    public ICommand CloseCommand { get; }
    public MessagePopUp(string message)
	{
        InitializeComponent();
        Message = message;
        CloseCommand = new Command(() => Close());
        BindingContext = this;
    }
}