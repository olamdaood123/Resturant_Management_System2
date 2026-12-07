using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{
    public abstract class clsOrderCalculateBase
    {
        public abstract decimal CalculateOrderTotal(decimal orderAmount, decimal taxRate=0m,decimal deliveryFee=0m,decimal serviceFee=0m,decimal discount=0m);
        //داله ل حساب اجمالي الطلب تاخذ
       //قيمه الطلب و نسبه الضريبه و رسوم التوصيل و رسوم الخدمه و الخصم
       

    }
}
