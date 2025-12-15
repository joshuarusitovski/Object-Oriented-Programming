using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace BankSystem
{
    internal class TransferTransaction
    {
        private Account _fromAccount;
        private Account _toAccount;
        private decimal _amount;
        private DepositTransaction _deposit;
        private WithdrawTransaction _withdraw;
        private bool _executed = false;
        
        private bool _reversed = false;

        public bool Executed { get { return _executed; } }
        
        public bool Reversed { get { return _reversed; } }

        public bool Success
        {
            get
            {
                if (_deposit.Success == true && _withdraw.Success == true)
                { return true; }
                else
                {
                    return false;
                }
            }
        }


        public TransferTransaction(Account fromAccount, Account toAccount, decimal amount)
        {
            _fromAccount = fromAccount;
            _toAccount = toAccount;
            _amount = amount;
        }

        public void Print()
        {
            Console.WriteLine($"Transferral transaction details \nExecuted: {_executed}. \nSuccessful: {Success}.");
            if (Success)
            {
                Console.WriteLine($"Transferred {_amount:C} from {_fromAccount.Name}'s account to {_toAccount.Name}'s account. ");
            }
        }

        public void Execute()
        {
            if (_executed)
            {
                throw new InvalidOperationException("This Transfer has already been executed.");
            }
            else if (_amount < 0 )
            {
                throw new InvalidOperationException("Amount transferred must be greater than $0.00");
            }
            else if ( _amount > _fromAccount.Balance)
            {
                throw new InvalidOperationException("Insufficient funds to complete transfer. ");

            }
            else
            {
                _withdraw = new WithdrawTransaction(_fromAccount, _amount);
                _withdraw.Execute();

                _deposit = new DepositTransaction(_toAccount, _amount);
                _deposit.Execute();

                _executed = true;
                _deposit.Success = true;
                _withdraw.Success = true;
            }
            
        }

        public void RollBack()
        {
            if (_reversed)
            {
                throw new InvalidOperationException("This transfer has already been reversed.");
            }
            else if (!Success)
            {
                throw new InvalidOperationException("This transfer has not yet been finalised");
            }
            else if (_toAccount.Balance < _amount)
            {
                throw new InvalidOperationException("The reversed receiving account has insufficient funds to complete the reversal. ");
            }
            else
            {
                _fromAccount.Deposit(_amount);
                _toAccount.Withdraw(_amount);

                _reversed = true;
            }


        }
    }
}
