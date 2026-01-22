using MoneyManager_2.Services;

namespace MoneyManager_2
{
    public partial class App : Application
    {
        [Obsolete]
        public App(ICategoryService categoryService,TransactionApiService transactionService,IAccountService accountService)
        {
            InitializeComponent();       
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}