using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoneyManager_2.Enums
{
    public enum PanelEnum
    {
        None,
        Keypad,
        Category,
        Account
    }

    public enum TransactionType
    {
        None,
        Income,
        Expense,
        Transfer
    }
}
