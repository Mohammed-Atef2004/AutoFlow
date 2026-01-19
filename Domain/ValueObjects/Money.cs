using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.ValueObjects
{
    public class Money
    {
        public decimal Amount { get; init; }

        public Money(decimal amount)
        {
            Amount = amount;
        }
        public override string ToString()
        {
            return $"{Amount:N2} EGP";
        }
    }
}
