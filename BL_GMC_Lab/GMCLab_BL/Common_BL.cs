using System;
using System.Text;
using System.Data;
using System.Reflection;
using System.ComponentModel;
using GMCLab_DL;
namespace GMCLab_BL
{
    public class Common_BL : Properties
    {
        public string UType
        {
            get;
            set;
        }
        Common_DL objData;
        public Common_BL()
        {
            objData = new Common_DL();
        }
        public int CheckLogin()
        {
            objData.UserId = UserId;
            objData.Password = Password;
            return objData.CheckLogin();
        }
        public bool CheckUserRights()
        {
            objData.UserId = UserId;
            objData.FileName = FileName;
            return objData.CheckUserRights();
        }
        public DataTable GetUserFiles()
        {
            objData.Flag = Flag;
            objData.UserId = UserId;
            objData.UType = UType;
            return objData.GetUserFiles();
        }
        public DataSet GetUserRights()
        {
            objData.Flag = Flag;
            objData.UserId = UserId;
            objData.UType = UType;
            return objData.GetUserRights();
        }
        public DataTable ReportHeading()
        {
            objData.UType = UType;
            return objData.ReportHeading();
        }
        public DataTable PreviousLinks()
        {
            objData.UType = UType;
            objData.Location = Location;
            return objData.PreviousLinks();
        }
        public DataTable GetCommonAll()
        {
            objData.TableName = TableName;
            objData.Fields = Fields;
            objData.Condition= Condition;
            return objData.GetCommonAll();
        }
        public bool DeleteCommon()
        {
            objData.TableName = TableName;
            objData.Condition = Condition;
            return objData.DeleteCommon();
        }
        public Int32 Cryp_ChangePasswordWithMailID_EmpCode()
        {
            objData.UserId = UserId;
            objData.Password = Password;
            objData.NewPassword = NewPassword;
            objData.EmailID = EmailID;
            objData.EmpiID = EmpiID;
            return objData.Cryp_ChangePasswordWithMailID_EmpCode();
        }
        public DataTable GetAdminUser()
        {
            objData.UserId = UserId;
            objData.Flag = Flag;
            return objData.GetAdminUser();
        }
        public void SetProperties(object objSrc, object objDest)
        {
            PropertyInfo[] destProperties = objDest.GetType().GetProperties();
            foreach (PropertyInfo destProp in destProperties)
            {
                if (destProp.Name != "Transaction")
                {
                    PropertyInfo sourProp = objSrc.GetType().GetProperty(destProp.Name);
                    destProp.SetValue(objDest, sourProp.GetValue(objSrc, null), null);
                }
            }
        }

        public DataTable CheckLandingPage()
        {
            objData.UserId = UserId;
            objData.Password = Password;
            return objData.CheckLandingPage();
        }

    }
}
