using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Resturant_2.People.Controls
{
    public class clsPersonSelectedEventArgs:EventArgs
    {
        
            public int PersonID { get; }
            public clsPersonSelectedEventArgs(int PersonID)
            {
                this.PersonID = PersonID;
            
        }
    }
}
