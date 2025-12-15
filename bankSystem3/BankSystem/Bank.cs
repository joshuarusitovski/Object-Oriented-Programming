using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace BankSystem
{
    internal class Bank
    {
        private List<Account> _accounts;
        public List<Transaction> _transactions;

    



        public Bank()
        {
            _accounts = new List<Account>();
            _transactions = new List<Transaction>();
        }

        public void AddAccount(Account account)
        {
            _accounts.Add(account);
        }

        public Account GetAccount(string name)
        {
            foreach (Account account in _accounts)
            {
                if (account.Name == name)
                {
                    return account;
                }
            }
            return null;
        }


        public void ExecuteTransaction(Transaction transaction)
        {
            if (_transactions.Contains(transaction)) 
            {
                Console.WriteLine("This transaction has already been executed. ");
            }
            try
            {
                _transactions.Add(transaction);
                transaction.Execute();
            }
            catch (InvalidOperationException exception)
            {
                Console.WriteLine("An error occurred in executing the transaction");
                Console.WriteLine("The error was: " + exception.Message);
            }
        }

        public void RollbackTransaction(Transaction transaction)
        {
            if (_transactions.Contains(transaction))
            {
                
                try
                {
                    transaction.RollBack();
                }
                catch (InvalidOperationException exception)
                {
                        Console.WriteLine("This transaction does not exist in the transaction history. \n Exception:  " + exception); 
                }
                

            }
        }

        string TransactionStatus(Transaction transaction)
        {
            if (!transaction.Executed)
            {
                return ("Pending");
            }
            else if (transaction.Reversed)
            {
                return ("Reversed");
            }
            else if (!transaction.Success)
            {
                return ("Not Complete");
            }
            else
            {
                return ("Complete");
            }
        }


       

        public void PrintTransactionHistory()
        {
            string transactionType = " ";
            string transactionStatus = " ";
            Console.WriteLine(new String('-', 85));
            Console.WriteLine("| {0,2} |{1,-25} | {2,-15}|{3,15} | {4,15} |", "#",
            "DateTime", "Amount", "Status");
            Console.WriteLine(new String('=', 85));

            for (int i = 0; i < _transactions.Count; i++)
            {
                _transactions[i].Print(); 
                
            }
            Console.WriteLine(new String('=', 85));
        }

    }
}
