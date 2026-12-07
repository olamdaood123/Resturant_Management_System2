using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{
    public class clsDeleveryOrderCalculate: clsOrderCalculateBase
    {
        public override decimal CalculateOrderTotal(decimal orderAmount, decimal taxRate , decimal deliveryFee , decimal serviceFee , decimal discount )
        {
            decimal taxAmount = orderAmount * taxRate;
            return (orderAmount + taxAmount + deliveryFee) - discount;
        }
    }
}
