using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MoneyManager_2.Models;

namespace MoneyManager_2.Services
{
    public interface IAccountService
    {
        Task<List<Account>> GetAccountsAsync();
    }
}
