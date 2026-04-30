using System;
using System.Collections.Generic;
using System.Text;

namespace AccountManagement1
{
    public interface IBankBranch
    {
        void AddAccount(CheckingAccount account);
        void PrintAccounts();
    }
}
