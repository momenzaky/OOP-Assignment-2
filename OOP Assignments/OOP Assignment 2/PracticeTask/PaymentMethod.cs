using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Assignment_2.PracticeTask
{
    internal class PaymentMethod
    {

        public decimal Balance { get;  protected set; }
        public PaymentMethod(decimal balance)
        {
            Balance = balance;
        }

        public virtual bool Charge(decimal amount)
        {
            if(amount <=0)
            {
                throw new ArgumentException("Amount cannot be negative");
            }
            if(Balance < amount)
                return false;
            Balance -= amount;
            return true;
        }
    }
}
