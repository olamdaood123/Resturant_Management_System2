using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Resturant_2
{
    public class clsSidbarItemSelectedEventArgs:EventArgs
    {
       public string KeyText { get; }
       public string TitleText {  get; }
        public clsSidbarItemSelectedEventArgs(string keyText, string TitleText)
        {
            this.KeyText = keyText;
            this.TitleText = TitleText;
        }
       
    }
}
