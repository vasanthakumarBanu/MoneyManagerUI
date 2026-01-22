using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MoneyManager_2.Enums;
using MoneyManager_2.Models;

namespace MoneyManager_2.Services
{
    public interface ICategoryService
    {
        Task<List<Category>> GetCategoriesAsync(TransactionType transactionType);
    }
}

