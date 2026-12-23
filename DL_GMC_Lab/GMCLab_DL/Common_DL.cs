using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.SqlClient;
namespace GMCLab_DL
{
    public class Common_DL : Properties
    {
        SqlCommand cmd;
        public Common_DL() : base() { }
        public Common_DL(string Cnstr) : base(Cnstr) { }
        public int CheckLogin()
        {
            cmd = new SqlCommand();
            cmd.CommandText = "Crypto_AdminUser_CheckLogin_New";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@UserId", UserId);
            cmd.Parameters.AddWithValue("@Password", Password);
            //byte[] EncryPt = SSTCryptographer.Encrypt(Password);
            return Convert.ToInt16(ExecuteScalar(cmd));
        }
        public bool CheckUserRights()
        {
            cmd = new SqlCommand();
            cmd.CommandText = "UserMenuRights_Check";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@UserId", UserId);
            cmd.Parameters.AddWithValue("@FileName", FileName);
            if (Convert.ToInt16(ExecuteScalar(cmd)) > 0)
            {
                return true;
            }
            return false;
        }
        public DataTable GetUserFiles()
        {
            cmd = new SqlCommand();
            cmd.CommandText = "Ins_Rep_UserrightsAllNew";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Flag", Flag);
            cmd.Parameters.AddWithValue("@UserName", UserId);
            cmd.Parameters.AddWithValue("@Utype", UType);
            return ExecuteDataTable(cmd);
        }

        public DataSet GetUserRights()
        {


            cmd = new SqlCommand();
            cmd.CommandText = "GetUserRights";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Flag", Flag);
            cmd.Parameters.AddWithValue("@UserName", UserId);
            cmd.Parameters.AddWithValue("@Utype", UType);
            return ExecuteDataset(cmd);


          
        }
        public DataTable ReportHeading()
        {
            SetDataConnection(Location);
            cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "MIS_ReportHeadingSelect";
            cmd.Parameters.AddWithValue("@PType", PatientType);
            return ExecuteDataTable(cmd);       
        }
        public DataTable PreviousLinks()
        {
            SetDataConnection(Location);
            cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "Ins_Rep_PreviousLinks";
            cmd.Parameters.AddWithValue("@reptype", UType);
            return ExecuteDataTable(cmd);
        }
        public DataTable GetCommonAll()
        {
            SetDataConnection(Location);
            cmd = new SqlCommand();
            cmd.CommandText = "sp_Common_Get";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@Fields", Fields == null ? "*" : Fields));
            cmd.Parameters.Add(new SqlParameter("@TableName", TableName));
            cmd.Parameters.Add(new SqlParameter("@Condition", Condition));
            return ExecuteDataTable(cmd);

        }

        public bool DeleteCommon()
        {
            cmd = new SqlCommand();
            cmd.CommandText = "sp_Common_Delete";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@TableName", TableName));
            cmd.Parameters.Add(new SqlParameter("@Condition", Condition));
            if (ExecuteNonQuery(cmd) > 0)
            {
                return true;
            }
            return false;
        }
        public Int32 Cryp_ChangePasswordWithMailID_EmpCode()
        {
            cmd = new SqlCommand();
            //Check the User having access related Processing
            //Created By muhammed thaha 07/09/2013
            cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "Crypto_ChangePassword_New";
            cmd.Parameters.Add("@userid", SqlDbType.VarChar, 100);
            cmd.Parameters["@userid"].Value = UserId;
            cmd.Parameters.Add("@nonencry_pass_new", SqlDbType.VarChar, 15);
            cmd.Parameters["@nonencry_pass_new"].Value = NewPassword;
            cmd.Parameters.Add("@old", SqlDbType.VarChar, 15);
            cmd.Parameters["@old"].Value = Password;
            cmd.Parameters.Add("@emailid", SqlDbType.VarChar, 100);
            cmd.Parameters["@emailid"].Value = EmailID;
            cmd.Parameters.Add("@empid", SqlDbType.VarChar, 100);
            cmd.Parameters["@empid"].Value = EmpiID;

            try
            {
                return (ExecuteNonQuery(cmd));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable GetAdminUser()
        {
            //Check the User having access related Processing
            //Created By muhammed thaha 07/09/2013
            cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "admin_searchuser";
            cmd.Parameters.Add("@Flag", SqlDbType.TinyInt).Value = Flag;
            cmd.Parameters.Add("@UserID", SqlDbType.VarChar, 15).Value = UserId;
            return ExecuteDataTable(cmd);

        }
        public DataTable CheckLandingPage()
        {
            cmd = new SqlCommand();
            cmd.CommandText = "Phlebotomy_Check_LandingPage";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@UserId", UserId);
            return ExecuteDataTable(cmd);
        }
    }
}
