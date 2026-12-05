using BusinessLayer;
using Resturant_2.GlopalClasses;
using Resturant_2.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Resturant_2.People
{
    
    public partial class frmAddOrUpdetePerson : Form
    {
        public delegate void DataBackEventHandler(object Sender, int PersonID);// تعريف نوع الحدث
        public event DataBackEventHandler DataBack;// تعريف الحدث

        private int _PersonID = -1;
        clsPerson _Person;
        private enMode _Mode;
        public enum enMode
        {
            AddNew=0,
            Update=1
        }
        public enum enGenndor
        {
            Male=0,female=1
        }
        
        public frmAddOrUpdetePerson()
        {
            InitializeComponent();
            _Mode = enMode.AddNew;
        }
        public frmAddOrUpdetePerson(int PersonID)
        {
            _PersonID = PersonID;
            _Mode = enMode.Update;
            InitializeComponent();
        }
        private void _ResetDefualtValues()
        {
            
            if (_Mode == enMode.AddNew)// تعيين عنوان النموذج إلى "إضافة شخص جديد" وإنشاء كائن جديد من clsPerson
            {
                lblTitle.Text = "ADD NEW PERSON";
                _Person = new clsPerson();// إنشاء كائن جديد من clsPerson
            }
            else { lblTitle.Text = "Update Person"; }
            if (rbMale.Checked)
            {
                pbPersonImage.Image = Resources.Male_512;
            }
            else
            {
                pbPersonImage.Image = Resources.Female_512;
            }
            llRemove.Visible = (pbPersonImage.ImageLocation != null);
            dtpDateOfBirth.MaxDate = DateTime.Now.AddYears(-18);
            dtpDateOfBirth.Value = dtpDateOfBirth.MaxDate;
            dtpDateOfBirth.MinDate = DateTime.Now.AddYears(-100);


         
            txtFirstName.Text = "";
            txtMidName.Text = "";
          
            txtLastName.Text = "";
            txtNationalNo.Text = "";
            rbMale.Checked = true;
            txtPhone.Text = "";
            txtEmail.Text = "";
            txtAddress.Text = "";

        }
        private void _LoadData()
        {

            _Person = clsPerson.Find(_PersonID);

            if (_Person == null)
            {
                MessageBox.Show("No Person with ID = " + _PersonID, "Person Not Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                this.Close();
                return;
            }


            lblPersonID.Text = _PersonID.ToString();
            txtFirstName.Text = _Person.FirstName;
            txtMidName.Text = _Person.MidName;
            
            txtLastName.Text = _Person.LastName;
            txtNationalNo.Text = _Person.NationalNo;
            dtpDateOfBirth.Value =(DateTime)_Person.DateOfBirth;

            if (_Person.Gendore == 0)
                rbMale.Checked = true;
            else
                rbFemaile.Checked = true;

            txtAddress.Text = _Person.Address;
            txtPhone.Text = _Person.Phone;
            txtEmail.Text = _Person.Email;
            

            if (_Person.ImagePath != "")
            {
                pbPersonImage.ImageLocation = _Person.ImagePath;

            }


            llRemove.Visible = (_Person.ImagePath != "");

        }

        private void btnCancle_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private bool _HandlePersonImage()
        {
            if (_Person.ImagePath!=pbPersonImage.ImageLocation)//اذا كانت الصوره في البكتشر بوكس غير الصوره في الاوبجكت
            {
                if (_Person.ImagePath!="")//اذا كان هناك صوره في الاوبجكت
                {
                    try
                    {
                        File.Delete(_Person.ImagePath);//احذف الصوره القديمه
                    }
                    catch { }
                }
            }
            if (pbPersonImage.ImageLocation!=null)//اذا كان هنك صوره في البكتشر بوكس
            {
                string SourceImageFile = pbPersonImage.ImageLocation.ToString();//مسار الصوره على الجهاز
                if (clsUtil.CopyImageToProjectImagesFolder(ref SourceImageFile))//انسخ الصوره بعد تغيير اسمها الى الفولدر في ملف المشروع
                {
                    pbPersonImage.ImageLocation = SourceImageFile;//حدث عنوان الصوره
                    return true;
                }
                else
                {
                    MessageBox.Show("Error Copying Image File", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);//
                    return false;
                }
            }
            return true;
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())// التحقق من صحة جميع عناصر التحكم في النموذج قبل حفظ البيانات
            {

                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon(s) to see the erro", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }
            if (!_HandlePersonImage())
            {
                return;
            }
                _Person.FirstName= txtFirstName.Text.Trim();
                _Person.MidName= txtMidName.Text.Trim();
                _Person.LastName= txtLastName.Text.Trim();
                _Person.NationalNo= txtNationalNo.Text.Trim();
                _Person.Email= txtEmail.Text.Trim();
                _Person.Phone= txtPhone.Text.Trim();
                _Person.Address= txtAddress.Text.Trim();
                _Person.DateOfBirth = dtpDateOfBirth.Value;
                if (rbMale.Checked)
                {
                    _Person.Gendore = (short)enGenndor.Male;
                }
                else
                {
                    _Person.Gendore=(short)enGenndor.female;
                }
                if (pbPersonImage.ImageLocation!=null)
                {
                    _Person.ImagePath = pbPersonImage.ImageLocation;
                }
                else
                {
                    _Person.ImagePath = "";
                }
                if (_Person.Save())
                {
                    lblPersonID.Text = _Person.PersonID.ToString();

                    _Mode = enMode.Update;
                    lblTitle.Text = "Update Person";

                    MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);



                    DataBack?.Invoke(this, _Person.PersonID);// استدعاء الحدث وتمرير معرف الشخص المحدد بعد حفظ البيانات بنجاح
                }
                else
                    MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        


        private void frmAddOrUpdetePerson_Load(object sender, EventArgs e)
        {
            _ResetDefualtValues();

            if (_Mode == enMode.Update)
                _LoadData();// استدعاء الدالة لتحميل بيانات الشخص المحدد إذا كان وضع النموذج 
        }

        private void rbMale_CheckedChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(pbPersonImage.ImageLocation))// التحقق مما إذا كان مسار الصورة فارغًا
            {
                pbPersonImage.Image = Resources.Male_512;
            }
        }

        private void rbFemaile_CheckedChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(pbPersonImage.ImageLocation))// التحقق مما إذا كان مسار الصورة فارغًا
            {
                pbPersonImage.Image = Resources.Female_512;
            }
        }

        private void llRemove_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            pbPersonImage.ImageLocation = null;// إزالة مسار الصورة من عنصر PictureBox
            if (rbMale.Checked)
            {
                pbPersonImage.Image = Resources.Male_512;
            }
            else
            {
                pbPersonImage.Image = Resources.Female_512;
            }
            llRemove.Visible = false;// إخفاء رابط إزالة الصورة
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            openFileDialog1.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";// تعيين فلتر لملفات الصور في مربع الحوار
            openFileDialog1.FilterIndex = 1;// تعيين الفلتر الافتراضي إلى الفلتر الأول
            openFileDialog1.RestoreDirectory = true;// استعادة الدليل الحالي بعد إغلاق مربع الحوار
            if (openFileDialog1.ShowDialog() == DialogResult.OK)// التحقق مما إذا تم اختيار ملف صورة بنجاح
            {
                string selectedFillPath = openFileDialog1.FileName;// الحصول على مسار الملف المحدد
                pbPersonImage.ImageLocation = selectedFillPath;// تعيين مسار الصورة في عنصر PictureBox
                llRemove.Visible = true;// إظهار رابط إزالة الصورة
            }
        }
        private void ValidateEmptyTextBox(object Sender, CancelEventArgs e)
        {
            TextBox Temp = ((TextBox)Sender);// تحويل المرسل إلى عنصر TextBox
            if (string.IsNullOrEmpty(Temp.Text.Trim()))// التحقق مما إذا كان النص في مربع النص فارغًا بعد إزالة الفراغات الزائدة
            {
                e.Cancel = true;// إلغاء حدث التحقق من الصحة إذا كان النص فارغًا
                errorProvider1.SetError(Temp, "This Field Is Required!");// تعيين رسالة الخطأ لمربع النص إذا كان فارغًا

            }
            else
            {
                errorProvider1.SetError(Temp, null);
            }
        }

        private void txtEmail_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtEmail.Text.Trim()))
            {
                return;
            }
            if (!clsValedate.ValidateEmail(txtEmail.Text))// التحقق من صحة تنسيق البريد الإلكتروني باستخدام دالة التحقق من الصحة
            {
                e.Cancel = true;
                errorProvider1.SetError(txtEmail, "Inviled Email Address format");
            }
            else
            {
                errorProvider1.SetError(txtEmail, null);
            }
        }

        private void txtNationalNo_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtNationalNo.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtNationalNo, "This Field Is Required!");
                return;
            }
            else
            {
                errorProvider1.SetError(txtNationalNo, null);
            }
            if (txtNationalNo.Text.Trim() != _Person.NationalNo && clsPerson.IsExist(txtNationalNo.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtNationalNo, "National No Is Used For Anuther Person!");
            }
            else
            {
                errorProvider1.SetError(txtNationalNo, null);
            }
        }

    }
    }

