using System;
using System.Collections.Generic;
using System.Text;

namespace AccountManagement1
{
    public class BankAccount
    {
        protected int accountNumber; // מספר חשבון
        protected double balance; // יתרת חשבון
        protected Customer customerOwner; // Customer בעל החשבון מסוג 

        public BankAccount(int accountNumber, double balance, Customer customerOwner)
        {
            this.accountNumber = accountNumber;
            this.balance = balance;
            this.customerOwner = customerOwner;
        }

        public int GetAccountNumber()
        {
            return this.accountNumber;
        }

        public void SetAccountNumber(int accountNumber)
        {
            this.accountNumber = accountNumber;
        }

        public double GetBalance()
        {
            return this.balance;
        }

        public void SetBalance(double balance)
        {
            this.balance = balance;
        }

        public Customer GetCustomerOwner()
        {
            return this.customerOwner;
        }

        public void SetCustomerOwner(Customer customerOwner)
        {
            this.customerOwner = customerOwner;
        }

        // פעולת הפקדה
        public void Deposit(double amount)
        {
            this.balance += amount;
        }

        // פעולת הפקדה עם תאריך
        public void Deposit(double amount, string date)
        {
            this.balance += amount;
            Console.WriteLine("Deposit date: " + date);
        }

        // פעולת משיכה
        public virtual void Withdraw(double amount)
        {
            if ((this.balance - amount) < 0)
            {
                Console.WriteLine("The requested amount cannot be withdrawn.");
            }
            else
            {
                this.balance = this.balance - amount;
            }
        }

        // פעולת הדפסת יתרה
        public virtual void PrintBalance()
        {
            Console.WriteLine("Your balance is: " + this.balance);
        }

    }
}
