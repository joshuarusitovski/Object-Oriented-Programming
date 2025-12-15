using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestAccount
{
    internal class Account
    {
        private decimal _balance;
        private string _name;

        public String Name { get { return _name; } }


        public Account(String name, decimal balance)
        {
            _balance = balance;
            _name = name;
        }

        public void Deposit(decimal amount)
        {
            this._balance += amount;
            Console.WriteLine("You have successfully deposited " + amount.ToString("C") + " to your account.");
        }
        public void Withdraw(decimal amount) 
        {
            this._balance -= amount;
            Console.WriteLine("You have successfully withdrawn " + amount.ToString("C") + " from your account.");
        }

        public void Print()
        {
            Console.WriteLine("~~~ ACCOUNT DETAILS ~~~");
            Console.WriteLine("Account holder: " + _name);
            Console.WriteLine("Account balance: " + _balance.ToString("C"));
                       
        }

    }
}
