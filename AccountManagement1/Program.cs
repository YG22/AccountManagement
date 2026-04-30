using System;

namespace AccountManagement1
{
    class Program
    {
        static void Main(string[] args)
        {
            // יצירת לקוח
            Customer c = new Customer(1, "Yossi Gerafi", "0547338380");

            // יצירת חשבון
            CheckingAccount account = new CheckingAccount(1001 , 5000 , c);

            account.Deposit(1000);
            account.Deposit(500, "22/04/2026");
            account.Withdraw(2000);

            account.PrintBalance();

            // יצירת סניף
            BankBranch branch = new BankBranch();
            branch.SetBranchNumber(90);
            branch.SetAddress("Hadera");

            // הוספת חשבון למערך החשבונות
            branch.AddAccount(account);

            Console.WriteLine("Branch number: " + branch.GetBranchNumber());
            Console.WriteLine("Branch address: " + branch.GetAddress());

            Console.WriteLine("Customer details ==>");
            c.PrintDetails();

            Console.WriteLine("Accounts in branch:");
            branch.PrintAccounts();
        }
    }
}
