using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankSystem
{
    internal class DepositTransaction
    {
        private Account _account;
        private decimal _amount;
        private bool _executed = false;
        private bool _success = false;
        private bool _reversed = false;

        public bool Executed { get { return _executed; } }
        public bool Success { get { return _success; } set { _success = value; } }
        public bool Reversed { get { return _reversed; } }

        public DepositTransaction(Account account, decimal amount)
        {
            _account = account;
            _amount = amount;
        }

        public void Print()
        {
            Console.WriteLine($"Deposit transaction details \nExecuted: {_executed}. \nSuccessful: {_success}.");
            if (_success)
            {
                Console.WriteLine($"Withdrawal amount: {_amount:C}. ");
            }
        }

        public void Execute()
        {
            if (_executed)
            {
                throw new InvalidOperationException("Deposit already executed.");
            }

            if (_amount < 0 )
            {
                throw new InvalidOperationException("Deposit amount must be greater that $0.00");
            }

            if (!_executed && _amount > 0)
            {
                _account.Deposit(_amount);
                _executed = true;
                _success = true;
            }

        }

        public void RollBack()
        {
            if (_reversed)
            {
                throw new InvalidOperationException("This Deposit has already been reversed. ");
            }

            if (!_success)
            {
                throw new InvalidOperationException("This Deposit has not yet been finalised");
            }

            if (!_reversed && _success)
            {
                _account.Withdraw(_amount);
                _reversed = true;
            }
        }
    }
}
