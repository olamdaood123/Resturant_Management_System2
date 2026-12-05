using Resturant_2.Dashboard.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Resturant_2.Dashboard.Controls
{
    public partial class ctrlStatCard : UserControl
    {
        public string ValueText { get { return lblValue.Text; } set { lblValue.Text = value; } }
        public string SubTitleText { get { return lblSubtitle.Text; } set { lblSubtitle.Text = value; } } 
        public string TitleText { get { return lblTitle.Text; } set { lblTitle.Text = value; } }
        public Image IconImage { get { return ppIcon.Image; } set { ppIcon.Image = value; } }
        public clsAppData.enDashboardSection AppSection { get; set; }

        public event EventHandler<clsStatCardSelectedEventArgs> OnItemSelected;
        protected virtual void RaiseOnItemSelected(clsStatCardSelectedEventArgs e)
        {
            OnItemSelected?.Invoke(this, e);
        }
        public void RaiseOnItemSelected(string ValueText, string SubTitleText,string TitleText,Image IconImage,clsAppData.enDashboardSection AppSection)
        {
            RaiseOnItemSelected(new clsStatCardSelectedEventArgs(ValueText, SubTitleText, TitleText, IconImage, AppSection));
        }

        private void ChildControl_Click(object sender, EventArgs e)
        {
            
            if (OnItemSelected != null)
            {
                RaiseOnItemSelected(ValueText, SubTitleText, TitleText, IconImage, AppSection);
            }
        }
        public ctrlStatCard()
        {
            InitializeComponent();
            lblSubtitle.Click += ChildControl_Click;
            lblTitle.Click += ChildControl_Click;
            lblValue.Click += ChildControl_Click;
            ppIcon.Click += ChildControl_Click;
            this.Click += ChildControl_Click;
        }

       
    }
}
