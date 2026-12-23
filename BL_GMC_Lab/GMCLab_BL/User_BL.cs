using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using GMCLab_DL;
namespace GMCLab_BL
{
    public class User_BL : Properties
    {
        User_DL objData;
        public User_BL()
        {
            objData  = new User_DL();
        }
        public User_BL(string ConStr)
        {
            objData = new User_DL(ConStr);
        }
        private void SetProperties()
        {
            Common_BL objCommon = new Common_BL();
            objCommon.SetProperties(this, objData);
            objData.Transaction = Transaction;
        }
        public DataTable LN_GetUserRights()
        {
            objData.UserId = UserId;
            objData.Screen = Screen;
            return objData.LN_GetUserRights();
        }
        public bool LN_SaveUserRight()
        {
            SetProperties();
            return objData.LN_SaveUserRight();
        }
        public DataTable LN_GetUsers()
        {
            SetProperties();
            return objData.LN_GetUsers();
        }
        public DataSet LN_UserFiles()
        {
            objData.UserId = UserId;
            return objData.LN_UserFiles();
        }
        public string LN_GetUserName()
        {
            objData.UserId = UserId;
            return objData.LN_GetUserName();
        }
    }
}
