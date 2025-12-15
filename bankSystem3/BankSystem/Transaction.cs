using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankSystem
{
    abstract class Transaction
    {
        protected decimal _amount;
        protected bool _success;
        private bool _executed;
        private bool _reversed;
        private DateTime _dateStamp;

        public bool Success { get { return _success; } }
        public bool Executed { get { return _executed; } }
        public bool Reversed { get { return _reversed; } }
        public DateTime DateStamp { get { return _dateStamp; } }

        public object Amount { get; internal set; }

        public Transaction(decimal amount) 
        {
            _amount = amount;
        }



        public virtual void Execute()
        {
            
            if (_executed && _success)
            {
                throw new InvalidOperationException("Transaction has already been processed. ");
            }
            _dateStamp = DateTime.Now;
            _executed = true;
            Console.WriteLine(_dateStamp.ToString());
        }

        public virtual void RollBack()
        {
            if (_reversed)
            {
                throw new InvalidOperationException("This Deposit has already been reversed. ");
            }

            if (!_success)
            {
                throw new InvalidOperationException("This transaction has not yet been finalised");
            }

            _dateStamp = DateTime.Now;
            _reversed = true;
            Console.WriteLine(_dateStamp.ToString());

        }

        public abstract void Print();

       
        
        
        

    }

}
