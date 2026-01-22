using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using MoneyManager_2.Models;

namespace MoneyManager_2.Services
{
    internal class AccountService : IAccountService
    {
        private const string KEY = "ACCOUNTS";

        public Task<List<Account>> GetAccountsAsync()
        {
            var json = Preferences.Get(KEY, "[]");
            return Task.FromResult(
                JsonSerializer.Deserialize<List<Account>>(json) ?? new()
            );
        }

        public Task SeedTestAccountsAsync()
        {
            var list = new List<Account>
            {
                new() { Id = 1, Name = "Cash" },
                new() { Id = 2, Name = "HDFC" },
                new() { Id = 3, Name = "SBI" },
                new() { Id = 4, Name = "ICICI" }
            };

            Preferences.Set(KEY, JsonSerializer.Serialize(list));
            return Task.CompletedTask;
        }
    }
}

