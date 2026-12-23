using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
namespace GMCLab_DL
{
    public class DataAccess
    {
        private string conStr;
        private SqlConnection sqlCn;
        private SqlCommand SqlCmd;
        public DataAccess()
        {
            conStr = ConfigurationManager.ConnectionStrings["ConnString"].ToString();
        }
        public DataAccess(string str)
        {
            conStr = str;
        }
        public void SetDataConnection(string Location)
        {
            conStr = ConfigurationManager.ConnectionStrings["ConnString"].ToString();
        }
        public string  GetDataConnection(string Location)
        {
           string  Str = ConfigurationManager.ConnectionStrings["ConnString"].ToString();
            return Str;
        }
        private SqlConnection getConnection()
        {

            sqlCn = new SqlConnection(conStr);
            return sqlCn;
        }
        public int ExecuteNonQuery(SqlCommand Cmd)
        {
            SqlCmd = Cmd;
            SqlCmd.Connection = getConnection();
            try
            {
                SqlCmd.Connection.Open();
                int num = Convert.ToInt32(SqlCmd.ExecuteNonQuery());
                return num;
            }
            catch
            {
                throw;
            }
            finally
            {
                sqlCn.Dispose();
            }
        }
        public int ExecuteNonQuery(SqlCommand Cmd, Transactions_DL objTrans)
        {
            SqlCmd = Cmd;
            SqlCmd.Connection = objTrans.Cnn;
            SqlCmd.Transaction = objTrans.Tran;
            try
            {
                int num = Convert.ToInt32(SqlCmd.ExecuteNonQuery());
                return num;
            }
            catch
            {
                throw;
            }
            finally
            {
            }
        }
        public DataTable ExecuteDataTable(SqlCommand Cmd,Transactions_DL objTrans)
        {
            SqlCmd = Cmd;
            SqlCmd.Connection = objTrans.Cnn;
            SqlCmd.Transaction = objTrans.Tran;
            SqlDataAdapter sqlAdap = new SqlDataAdapter(SqlCmd);
            DataTable dt = new DataTable();
            try
            {
                sqlAdap.Fill(dt);
                return dt;
            }
            catch
            {
            }
            finally
            {
                if(sqlCn != null)
                sqlCn.Dispose();
            }
            return null;
        }
        public SqlDataReader ExecuteReader(SqlCommand Cmd)
        {
            SqlCmd = Cmd;
            SqlCmd.Connection = getConnection();
            try
            {
                SqlCmd.Connection.Open();
                return SqlCmd.ExecuteReader(CommandBehavior.CloseConnection);
            }
            catch
            {
                sqlCn.Dispose();
                throw;
            }
            finally
            {
            }
        }

        public object ExecuteScalar(SqlCommand Cmd)
        {
            SqlCmd = Cmd;
            SqlCmd.Connection = getConnection();
            try
            {
                SqlCmd.Connection.Open();
                return SqlCmd.ExecuteScalar();
            }
            catch
            {
                throw;
            }
            finally
            {
                sqlCn.Dispose();
            }
        }
        public DataSet ExecuteDataset(SqlCommand Cmd)
        {
            SqlCmd = Cmd;
            SqlCmd.Connection = getConnection();
            SqlDataAdapter sqlAdap = new SqlDataAdapter(SqlCmd);
            DataSet ds = new DataSet();
            try
            {
                SqlCmd.Connection.Open();
                sqlAdap.Fill(ds);
                return ds;

            }
            catch
            {
                throw;
            }
            finally
            {
                sqlCn.Dispose();
            }
        }
        public DataTable ExecuteDataTable(SqlCommand Cmd)
        {
            SqlCmd = Cmd;
            SqlCmd.Connection = getConnection();
            SqlDataAdapter sqlAdap = new SqlDataAdapter(SqlCmd);
            DataTable dt = new DataTable();
            try
            {
                SqlCmd.Connection.Open();
                sqlAdap.Fill(dt);
               

            }
            catch(Exception  ex)
            {
                throw ex;
            }
            finally
            {
                sqlCn.Dispose();
            }
            return dt;
        }
      
    }
}
