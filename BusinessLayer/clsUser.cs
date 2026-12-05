using DataAcess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{
    public class clsUser
    {
        public int UserID {  get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
    
        public int PersonID {  get; set; }
        public bool IsActive { set; get; }
        public clsPerson PersonInfo;
        public enum enMode
        {
            AddNew=0,
            Update=1
        }
        enMode Mode=enMode.AddNew;
        public clsUser()
        {
            this.IsActive = true;
            this.PersonID = -1;
            this.UserName = "";
            this.UserID = -1;
            this.Password = "";
            Mode = enMode.AddNew;
        }
        private clsUser(int UserID, int PersonID, string Username, string Password,
          bool IsActive)

        {
            this.UserID = UserID;
            this.PersonID = PersonID;
            this.PersonInfo = clsPerson.Find(PersonID);
            this.UserName = Username;
            this.Password = Password;
            this.IsActive = IsActive;

            Mode = enMode.Update;
        }
        private bool _AddNewUser()
        {


            this.UserID = clsUserData.AddNewUser(this.UserName,this.Password,this.IsActive,this.PersonID);

            return (this.UserID != -1);
        }
        private bool _UpdateUser()
        {


            return clsUserData.UpdateUser(this.UserID,this.UserName,this.Password,this.IsActive,this.PersonID);
        }
        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewUser())
                    {

                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return _UpdateUser();

            }

            return false;
        }

        public static clsUser Find(int UserID)
        {
            string UserName = "",Password="";
            bool IsActive = false;
            int PersonID = -1;
            bool IsFound = clsUserData.GetUserInfoByID(UserID,ref UserName,ref Password,ref IsActive,ref PersonID);
            if (IsFound)

                return new clsUser(UserID, PersonID, UserName, Password, IsActive);
            else
                return null;

        }
        public static bool IsUserExist(int UserID) { return clsUserData.IsUserExtst(UserID); }
    }
}
