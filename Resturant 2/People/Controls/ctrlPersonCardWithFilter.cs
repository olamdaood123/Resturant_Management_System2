using BusinessLayer;
using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace Resturant_2.People.Controls
{
  
    public partial class ctrlPersonCardWithFilter : UserControl
    {
        public event EventHandler<clsPersonSelectedEventArgs> OnPersonSelected;
        protected virtual void RaiseOnPersonSelected(int PersonID)
        {
            OnPersonSelected?.Invoke(this, new clsPersonSelectedEventArgs(PersonID));
        }

        private bool _ShowAddNewPerson = true;
        public bool ShowAddNewPerson
        {
            get { return _ShowAddNewPerson; }
            set
            {
                _ShowAddNewPerson = value;
                btnAddNew.Visible = _ShowAddNewPerson;
            }
        }
        private bool _FilterEnabled = true;
        public bool FilterEnabled
        {
            get { return _FilterEnabled; }
            set
            {
                _FilterEnabled = value;
                gbFilterBy.Enabled = _FilterEnabled;
            }
        }
        private int _personID = -1;
        public int PersonID
        {
            get { return ctrlPersonCard1.PersonID; }

        }
        public clsPerson SelectedPersonInfo
        {
            get { return ctrlPersonCard1.SelectPersonInfo; }
        }
        public void LoadPersonInfo(int PersonID)
        {
            cmbFilterBy.SelectedIndex = 0;
            txtFilterBy.Text = PersonID.ToString();
            FindNow();
        }
        public void FindNow()
        {
            switch (cmbFilterBy.Text)
            {
                case "Person ID":
                    ctrlPersonCard1.LoadPersonInfo(int.Parse(txtFilterBy.Text));
                    break;
                case "National No":
                    ctrlPersonCard1.LoadPersonInfo(txtFilterBy.Text);
                    break;
                default:
                    break;

            }
            if ( FilterEnabled)
            {
                RaiseOnPersonSelected(ctrlPersonCard1.PersonID);
            }
        }

        public ctrlPersonCardWithFilter()
        {
            InitializeComponent();
        }

        private void ctrlPersonCardWithFilter_Load(object sender, EventArgs e)
        {
            cmbFilterBy.SelectedIndex = 0;
            txtFilterBy.Focus();
            btnFind.Enabled = !(string.IsNullOrEmpty(txtFilterBy.Text));
        }

        private void cmbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilterBy.Text = "";
            txtFilterBy.Focus();
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon(s) to see the erro", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);


                return;
            }
            FindNow();
        }
        private void DataBackEvent(object Sender, int PersonID)
        {
            cmbFilterBy.SelectedIndex = 0;//تعيين الفلتر الافتراضي على معرف الشخص
            txtFilterBy.Text = PersonID.ToString();//تعيين قيمة مربع النص على معرف الشخص الجديد
            ctrlPersonCard1.LoadPersonInfo(PersonID);//تحميل معلومات الشخص الجديد بناءً على معرفه

        }
        public void FilterFacus()
        {
            txtFilterBy.Focus();
        }

        private void txtFilterBy_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)13)
            {

                btnFind.PerformClick();
            }


            if (cmbFilterBy.Text == "Person ID")
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);

        }

        private void txtFilterBy_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtFilterBy.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtFilterBy, "This field is required!");
            }
            else
            {

                errorProvider1.SetError(txtFilterBy, null);
            }
        }

        private void btnAddNew_Click(object sender, EventArgs e)
        {
            errorProvider1.SetError(txtFilterBy, null);//مسح أي رسائل خطأ موجودة في errorProvider1
            frmAddOrUpdetePerson frm = new frmAddOrUpdetePerson();//إنشاء نموذج لإضافة شخص جديد
            frm.DataBack += DataBackEvent;//الاشتراك في حدث DataBack من النموذج الفرعي

            frm.ShowDialog();
        }

        private void txtFilterBy_TextChanged(object sender, EventArgs e)
        {
            btnFind.Enabled = !(string.IsNullOrEmpty(txtFilterBy.Text));
        }
    }
}
