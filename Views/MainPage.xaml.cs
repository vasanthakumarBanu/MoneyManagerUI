using MoneyManager_2.ViewModel;

namespace MoneyManager_2.Views
{
    public partial class MainPage : ContentPage
    {
        public MainPage(MainPageViewModel vm)
        {
            InitializeComponent();
            BindingContext = vm;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await ((MainPageViewModel)BindingContext).LoadAsync();
        }
    }
}

