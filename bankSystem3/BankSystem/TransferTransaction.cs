using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace BankSystem
{
    internal class TransferTransaction : Transaction
    {
        private Account _fromAccount;
        private Account _toAccount; 
        private DepositTransaction _deposit;
        private WithdrawTransaction _withdraw;
        private bool _executed = false;
        
        private bool _reversed = false;

       


        public TransferTransaction(Account fromAccount, Account toAccount, decimal amount) : base(amount)
        {
            _fromAccount = fromAccount;
            _toAccount = toAccount;
            _amount = amount;
        }

        

        public override void Execute()
        {
            
            if (_amount < 0 )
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

        public override void RollBack()
        {
            base.RollBack();

            if (_toAccount.Balance < _amount)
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

        public override void Print()
        {
            Console.WriteLine($"Transferral transaction details \nExecuted: {_executed}. \nSuccessful: {Success}.");
            if (Success)
            {
                Console.WriteLine($"Transferred {_amount:C} from {_fromAccount.Name}'s account to {_toAccount.Name}'s account. ");
            }
        }


    
    }
}
