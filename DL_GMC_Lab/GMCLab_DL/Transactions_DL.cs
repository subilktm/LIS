using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
namespace GMCLab_DL
{
    public class Transactions_DL
    {
        public SqlConnection Cnn
        {
            get;
            set;
        }
        public SqlTransaction Tran
        {
            get;
            set;
        }
        public string ConStr
        {
            get;
            set;
        }
        public void BeginTransaction()
        {
            Cnn = new SqlConnection(ConStr);
            Cnn.Open();
            Tran = Cnn.BeginTransaction();
        }
        public void EndTransaction()
        {
            Tran.Commit();
            Tran.Dispose();
            Cnn.Close();
        }
        public void RollBackTransaction()
        {
            if (Tran != null)
            {
                Tran.Rollback();
                Tran.Dispose();
                Cnn.Close();
            }
        }
    }
}
