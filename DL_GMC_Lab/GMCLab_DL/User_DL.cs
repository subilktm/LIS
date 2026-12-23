using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data;
namespace GMCLab_DL
{
    public class User_DL : Properties
    {
        SqlCommand cmd;
        public User_DL() : base() { }
        public User_DL(string Cnstr) : base(Cnstr) { }

        public DataSet LN_UserFiles()
        {
            cmd = new SqlCommand();
            cmd.CommandText = "LN_UserFiles";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Username", UserId);
            return ExecuteDataset(cmd);
        }
        public DataTable LN_GetUserRights()
        {
            cmd = new SqlCommand();
            cmd.CommandText = "LN_UserRights";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@UserId", UserId);
            cmd.Parameters.AddWithValue("@Screen", Screen);
            return ExecuteDataTable(cmd);
        }
        public bool LN_SaveUserRight()
        {
            cmd = new SqlCommand();
            cmd.CommandText = "LN_SaveUserRights";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Username", UserId);
            cmd.Parameters.AddWithValue("@FileId", FileId);
            cmd.Parameters.AddWithValue("@IsActive", IsActive);
            if (ExecuteNonQuery(cmd) > -1)
            {
                return true;
            }
            return false;
        }
        public DataTable LN_GetUsers()
        {
            cmd = new SqlCommand();
            cmd.CommandText = "LN_GetUsers";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Username", UserId);
            return ExecuteDataTable(cmd);
        }
        public string LN_GetUserName()
        {
            cmd = new SqlCommand();
            cmd.CommandText = "LN_GetUserDetails";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Username", UserId);
            return ExecuteScalar(cmd).ToString();
        }
    }
}
