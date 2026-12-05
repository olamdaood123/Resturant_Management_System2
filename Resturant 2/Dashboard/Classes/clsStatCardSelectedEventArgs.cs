using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Resturant_2.Dashboard.Classes
{
    public class clsStatCardSelectedEventArgs:EventArgs
    {
        public string ValueText { get; }
        public string SubTitleText { get; }
        public string TitleText { get; }
        public Image IconImage { get; }
        public clsAppData.enDashboardSection AppSection { get; }
        public clsStatCardSelectedEventArgs(string valueText, string subTitleText, string titleText, Image iconImage, clsAppData.enDashboardSection appSection)
        {
            ValueText = valueText;
            SubTitleText = subTitleText;
            TitleText = titleText;
            IconImage = iconImage;
            AppSection = appSection;
        }
    }
}
