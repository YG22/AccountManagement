using System;
using System.Collections.Generic;
using System.Text;

namespace AccountManagement1
{
    public class BankBranch : IBankBranch
    {
        public int branchNumber; // מספר סניף
        public string address; // כתובת סניף
        public CheckingAccount[] accounts = new CheckingAccount[20];

        public int GetBranchNumber()
        {
            return this.branchNumber;
        }

        public void SetBranchNumber(int branchNumber)
        {
            this.branchNumber = branchNumber;
        }

        public string GetAddress()
        {
            return this.address;
        }

        public void SetAddress(string address)
        {
            this.address = address;
        }


        public CheckingAccount[] GetAccounts()
        {
            return this.accounts;
        }

        public void SetAccounts(CheckingAccount[] accounts)
        {
            this.accounts = accounts;
        }

        // פעולה המוסיפה חשבון למערך החשבונות
        public void AddAccount(CheckingAccount account)
        {
            for (int i = 0; i < this.accounts.Length; i++)
            {
                if (this.accounts[i] == null)
                {

                    this.accounts[i] = account;
                    return;

                }
            }
            Console.WriteLine("Cannot add another account. The array is full.");
        }

        // פעולה המדפיסה את החשבונות הפעילים בסניף
        public void PrintAccounts()
        {
            for (int i = 0; i < this.accounts.Length; i++)
            {
                if (this.accounts[i] != null)
                {
                    Console.WriteLine("Account number: " + this.accounts[i].GetAccountNumber());
                    Console.WriteLine("Balance: " + this.accounts[i].GetBalance());
                    this.accounts[i].GetCustomerOwner().PrintDetails();
                }
            }
            Console.WriteLine();
        }
    }
}
