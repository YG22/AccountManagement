using System;
using System.Collections.Generic;
using System.Text;

namespace AccountManagement1
{
    public class Customer
    {
        private int id; // ת"ז של הלקוח
        private string name; // שם הלקוח
        private string phoneNumber; // מספר פלאפון של הלקוח

        public Customer(int id, string name, string phoneNumber)
        {
            this.id = id;
            this.name = name;
            this.phoneNumber = phoneNumber;
        }

        public int GetId()
        {
            return this.id;
        }

        public void SetId(int id)
        {
            this.id = id;
        }

        public string GetName()
        {
            return this.name;
        }

        public void SetName(string name)
        {
            this.name = name;
        }

        public string GetPhoneNumber()
        {
            return this.phoneNumber;
        }

        public void SetPhoneNumber(string phoneNumber)
        {
            this.phoneNumber = phoneNumber;
        }

        // פעולה המדפיסה את פרטי הלקוח
        public void PrintDetails()
        {
            Console.WriteLine("Customer id: " + this.id);
            Console.WriteLine("Customer name: " + this.name);
            Console.WriteLine("Customer phone number: " + this.phoneNumber);
        }
    }
}
