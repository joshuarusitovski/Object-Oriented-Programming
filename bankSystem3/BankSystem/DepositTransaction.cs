using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankSystem
{
    internal class DepositTransaction : Transaction
    {
        private Account _account;
        
        

        public bool Executed { get { return _executed; } }
        public bool Success { get { return _success; } set { _success = value; } }
        public bool Reversed { get { return _reversed; } }

        public DepositTransaction(Account account, decimal amount) : base(amount)
        {
            _account = account;
            _amount = amount;
        }

        public override void Print()
        {
            Console.WriteLine($"Deposit transaction details \nExecuted: {_executed}. \nSuccessful: {_success}.");
            if (_success)
            {
                Console.WriteLine($"Withdrawal amount: {_amount:C}. ");
            }
        }

        public override void Execute()
        {
            base.Execute();

            _success = _account.Deposit(_amount);
             
            if (!_success) 
            {
                throw new 
            }
        }

        

        public override void RollBack()
        {
            base.RollBack();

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
