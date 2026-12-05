using DataAcess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{
    public class clsPerson
    {
        public enum enMode { AddNew = 0, Update = 1 }
        public enMode Mode = enMode.AddNew;
        public int PersonID { get; set; }
        public string FirstName { get; set; }
        public string MidName { get; set; }
        public string LastName { get; set; }
        public string FullName { get { return FirstName + "" + MidName + "" + LastName; } }
        public DateTime? DateOfBirth { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string NationalNo { get; set; }
        public short? Gendore { get; set; }
        private string _ImagePath;
        public string ImagePath { get { return _ImagePath; } set { _ImagePath = value; } }

        public clsPerson()
        {
            this.PersonID = -1; this.FirstName = ""; this.MidName = ""; this.LastName = ""; this.Gendore = null;
            this.DateOfBirth = null; this.Phone = ""; this.Email = ""; this.Address = "";
            this.NationalNo = ""; this.ImagePath = ""; Mode = enMode.AddNew;
        }
        private clsPerson(int personID, string firstName, string midName, string lastName, DateTime? DateOfBirth, string phone, string email
            , string address, string nationalNo, short? gendor, string imagePath)
        {
            this.PersonID = personID; this.FirstName = firstName; this.MidName = midName; this.LastName = lastName;
            this.DateOfBirth = DateOfBirth; this.Phone = phone; this.Email = email; this.Address = address; this.NationalNo = nationalNo;
            this.ImagePath = imagePath; this.Gendore = gendor; Mode = enMode.Update;
        }

        public static clsPerson Find(int PersonID)
        {
            string FirstName = "", MidName = "", LastName = "", Phone = "", Email = "", Address = "", NationalNo = "", ImagePath = "";
            short? Gendor = null;
            DateTime? DateOfBirth = null;
            bool IsFound = clsPersonData.GetPersonInfoByID(PersonID, ref FirstName, ref MidName, ref LastName, ref DateOfBirth, ref Phone, ref Email
                , ref Address, ref NationalNo, ref Gendor, ref ImagePath);
            if (IsFound)
              
                return new clsPerson(PersonID, FirstName, MidName, LastName,
                           DateOfBirth,Phone, Email, Address, NationalNo,Gendor, ImagePath);
            else
                return null;

        }
        public static clsPerson Find(string NationalNo)
        {
            string FirstName = "", MidName = "", LastName = "", Phone = "", Email = "", Address = "", ImagePath = "";
            short? Gendor = null;
            int PersonID = -1;
            DateTime? DateOfBirth = null;
            bool IsFound = clsPersonData.GetPersonInfoNationalNo(ref PersonID, ref FirstName, ref MidName, ref LastName, ref DateOfBirth, ref Phone, ref Email
                , ref Address,  NationalNo, ref Gendor, ref ImagePath);
            if (IsFound)

                return new clsPerson(PersonID, FirstName, MidName, LastName,
                           DateOfBirth, Phone, Email, Address, NationalNo, Gendor, ImagePath);
            else
                return null;

        }
        private bool _AddNewPerson()
        {
            this.PersonID = clsPersonData.AddNewPerson(this.FirstName, this.MidName, this.LastName, this.DateOfBirth, this.Phone, this.Email, 
            this.Address, this.NationalNo, this.Gendore, this.ImagePath);
            return this.PersonID != -1;
        }
        private bool _UpdatePerson()
        {
            return clsPersonData.UpdatePerson(this.PersonID,this.FirstName,this.MidName,this.LastName,this.DateOfBirth,this.Phone,this.Email,this.Address
                ,this.NationalNo,this.Gendore,this.ImagePath);
        }
        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewPerson())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                case enMode.Update:
                    return _UpdatePerson();
                     
                default:
                    return false;
            }
        }
        public static bool IsExist(string NationalNo) { return clsPersonData.IsPersonExtst(NationalNo); }
    }
}
