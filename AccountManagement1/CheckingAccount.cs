using System;
using System.Collections.Generic;
using System.Text;

namespace AccountManagement1
{
    public class CheckingAccount : BankAccount
    {
        public double overdraftLimit = 20000; // משתנה הגבלת מסגרת משיכה

        public CheckingAccount(int accountNumber, double balance, Customer customerOwner) : base(accountNumber, balance, customerOwner) { }

        // פעולת משיכה עד גבול מסגרת משיכת יתר
        public override void Withdraw(double amount)
        {
            if ((this.balance - amount) < -this.overdraftLimit)
            {
                Console.WriteLine("The requested amount cannot be withdrawn.");
            }
            else
            {
                this.balance = this.balance - amount;
            }
        }

        // פעולה המדפיסה את יתרת החשבון ואת מסגרת המשיכה
        public override void PrintBalance()
        {
            Console.WriteLine("Your balance is: " + this.balance);
            Console.WriteLine("You can withdraw money up to a negative balance of " + this.overdraftLimit + " NIS.");
        }
    }
}
