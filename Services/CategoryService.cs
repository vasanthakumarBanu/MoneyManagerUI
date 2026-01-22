using MoneyManager_2.Enums;
using MoneyManager_2.Models;
using System.Text.Json;

namespace MoneyManager_2.Services
{
    internal class CategoryService : ICategoryService
    {
        private const string KEY = "CATEGORIES";

        public Task<List<Category>> GetCategoriesAsync(TransactionType transactionType)
        {
            var json = Preferences.Get(KEY, "[]");
            var list = JsonSerializer.Deserialize<List<Category>>(json) ?? new();
            return Task.FromResult(list.Where(c => c.TransactionType == transactionType).ToList());
        }
    }
}
