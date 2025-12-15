using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace BankSystem
{
    class WithdrawTransaction : Transaction
    {
        private Account _account;
        private decimal _amount;
        private bool _executed = false;
        private bool _success = false;
        private bool _reversed = false;

        public bool Executed { get { return _executed; } }
        public bool Success { get { return _success; } set { _success = value; } }
        public bool Reversed { get { return _reversed; } }


        public WithdrawTransaction(Account account, decimal amount): base(amount)
        {
            _account = account;
            _amount = amount;
        }

        public override void Print()
        {
            Console.WriteLine($"Withdrawal transaction details \nExecuted: {_executed}. \nSuccessful: {_success}.");
            if ( _success )
            {
                Console.WriteLine($"Withdrawal amount: {_amount:C}. ");
            }
        }

        public override void Execute()
        {

            base.Execute(); 

            if (_executed)
            {
                throw new InvalidOperationException("Withdrawal already executed.");
            }

            if (_account.Balance < _amount)
            {
                throw new InvalidOperationException("Insufficient funds for withdrawal.");
            }

            if (!_executed &&  _account.Balance >= _amount ) 
            {
                _account.Withdraw(_amount);
                _executed = true;
                _success = true;
            }
            
        }

        public override void RollBack()
        {
            base.RollBack();

            

            if (!_reversed && _success) 
            {
                _account.Deposit(_amount);
                _reversed = true;
            }
        }





    }
}
