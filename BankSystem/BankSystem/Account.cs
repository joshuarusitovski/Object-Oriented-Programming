using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankSystem
{
    internal class Account
    {
        private decimal _balance;
        private string _name;

        public String Name { get { return _name; } }
        public decimal Balance { get { return _balance; } } 


        public Account(String name, decimal balance)
        {
            _name = name;
            _balance = balance;
            
        }

        public bool Deposit(decimal amount)
        {
            bool depositCheck = false;

            if ( amount > 0 )
            {
                this._balance += amount;
                
                depositCheck = true;
                return depositCheck;
            }
            else 
            {
                return depositCheck;
            }
        }



        public bool Withdraw(decimal amount) 
        {
            bool withdrawCheck = false;

            if ( amount < this._balance )
            {
                this._balance -= amount;
                
                withdrawCheck = true;
                return withdrawCheck;
            }
            else
            {
                return withdrawCheck;
            }
            
        }

        public void Print()
        {
            Console.WriteLine("~~~ ACCOUNT DETAILS ~~~");
            Console.WriteLine("Account holder: " + _name);
            Console.WriteLine("Account balance: " + _balance.ToString("C"));
                       
        }

    }
}
