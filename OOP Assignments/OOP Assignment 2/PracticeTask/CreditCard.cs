using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Assignment_2.PracticeTask
{
    internal class CreditCard : PaymentMethod
    {
        public decimal CreditLimit { get; }
        public CreditCard(decimal balance , decimal creditLimit) : base(balance)
        {
            CreditLimit = creditLimit;
        }

        public override bool Charge(decimal amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentException("Amount cannot be negative");
            }
            if (Balance - amount < -CreditLimit)
                return false;
            Balance -= amount;
            return true;
        }

    }
}
