using Resturant_2.Dashboard;
using Svg;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Resturant_2
{
    public partial class ctrlSidbarItem : UserControl
    {
        public string keyText { get { return lblKey.Text; } set { lblKey.Text = value; } }
        public string TitleText { get { return lblTitle.Text; }set{ lblTitle.Text = value; } }
        public Image IconImage { get { return ppctrlIcon.Image; }set { ppctrlIcon.Image = value; } }
        public clsAppData.enAppSection AppSection { get;set; }

        public event EventHandler<clsSidbarItemSelectedEventArgs> OnItemSelected;
        protected virtual void RaiseOnItemSelected(clsSidbarItemSelectedEventArgs e)
        {
            OnItemSelected?.Invoke(this, e);
        }
        public void RaiseOnItemSelected(string keyText, string titleText)
        {
            RaiseOnItemSelected(new clsSidbarItemSelectedEventArgs(TitleText, titleText));
        }

        private void ChildControl_Click(object sender, EventArgs e)
        {
            this.OnClick(e);
            if (OnItemSelected!=null)
            {
                RaiseOnItemSelected(keyText, TitleText);
            }

        }
        public ctrlSidbarItem()
        {
            InitializeComponent();
            lblKey.Click += ChildControl_Click;
            lblTitle.Click += ChildControl_Click;
            ppctrlIcon.Click += ChildControl_Click;
        }
    }
}
