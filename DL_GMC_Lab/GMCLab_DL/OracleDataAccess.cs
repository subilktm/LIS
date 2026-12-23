using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using Oracle.DataAccess.Client;
namespace GMCLab_DL
{
    public class OracleDataAccess
    {
        #region Constructor

        public OracleDataAccess()
        {
            _OracleConnStr = ConfigurationManager.ConnectionStrings["OracleDB"].ToString();

            _IsTransactionstarted = false;
            _OracleTransaction = null;
            _OracleTxnConn = null;
        }
        public OracleDataAccess(String CABORACLEconnString)
        {
            _OracleConnStr = CABORACLEconnString;

            _IsTransactionstarted = false;
            _OracleTransaction = null;
            _OracleTxnConn = null;
        }
        #endregion
        #region Private Members

        private string _OracleConnStr;
        private OracleConnection _OraConn;
        private OracleCommand _OraCmd;
        private OracleParameter[] _OracleParam;
        private OracleTransaction _OracleTransaction;
        private OracleConnection _OracleTxnConn;

        private Boolean _IsTransactionstarted;
        #endregion
        #region Private Methods
        private void GetConnection()
        {

            _OraConn = new OracleConnection(_OracleConnStr);

        }
        private ParameterDirection GetDirection(int value)
        {
            ParameterDirection Direction = ParameterDirection.Input;
            switch (value)
            {
                case 1: Direction = ParameterDirection.Input;
                    break;
                case 2: Direction = ParameterDirection.Output;
                    break;
                case 3: Direction = ParameterDirection.InputOutput;
                    break;
            }
            return Direction;
        }
        private void BeginTransaction()
        {
            try
            {
                if (!_IsTransactionstarted)
                {
                    _OracleTxnConn = new OracleConnection(_OracleConnStr);
                    _OracleTxnConn.Open();
                    _OracleTransaction = _OracleTxnConn.BeginTransaction(   );
                    _IsTransactionstarted = true;
                }
            }
            catch (Exception ex)
            {
            }




        }


        #endregion
        #region Public Methods
        public void CommitOracleTransaction()
        {
            try
            {
                if (_OracleTransaction != null)
                    _OracleTransaction.Commit();
                else
                {
                    Exception ex= new Exception();
                    ex.Source = "user generated exception by thaha ";
                    throw ex;
                }
                _IsTransactionstarted = false;
            }
            catch (Exception ex)
            {
                throw ex;

            }
            finally
            {
                if (_OracleTxnConn.State == ConnectionState.Open)
                _OracleTxnConn.Close();
                _OracleTxnConn.Dispose();
                _OracleTransaction.Dispose();



            }
        }

        public void RollbackOracleTransaction()
        {
            try
            {
                if (_OracleTransaction != null)
                    _OracleTransaction.Rollback();
                _IsTransactionstarted = false;
            }
            catch (Exception ex)
            {
            }
            finally
            {
                if (_OracleTxnConn != null)
                {
                    if (_OracleTxnConn.State == ConnectionState.Open)
                    {
                        try
                        {
                            _OracleTxnConn.Close();
                        }
                        catch
                        {
                        }
                    }
                    _OracleTxnConn.Dispose();
                    if(_OracleTransaction != null)
                    _OracleTransaction.Dispose();
                }

            }
        }


        public void InitializeOracleParameters(int Count)
        {
            _OracleParam = new OracleParameter[Count];
        }
        public Object GetOracleParameterValue(int index)
        {
            return _OracleParam[index].Value;
        }
        public void AddOracleParameters(int index, string ParameterName, string ParameterValue, int ORAParameterDirection)
        {

            OracleParameter tmp = new OracleParameter();
            tmp.ParameterName = ParameterName;
            tmp.Value = ParameterValue;
            tmp.OracleDbType = OracleDbType.Varchar2;
            tmp.Direction = GetDirection(ORAParameterDirection);
            _OracleParam[index] = tmp;
        }
        public void AddOracleParameters(int index, string ParameterName, DBNull ParameterValue, int ORAParameterDirection)
        {

            OracleParameter tmp = new OracleParameter();
            tmp.ParameterName = ParameterName;
            tmp.Value = ParameterValue;

            tmp.Direction = GetDirection(ORAParameterDirection);
            _OracleParam[index] = tmp;
        }

        public void AddOracleParameters(int index, string ParameterName, Int64 ParameterValue, int ORAParameterDirection)
        {

            OracleParameter tmp = new OracleParameter();
            tmp.ParameterName = ParameterName;
            tmp.Value = ParameterValue;
            tmp.OracleDbType = OracleDbType.Int64;
            tmp.Direction = GetDirection(ORAParameterDirection);
            _OracleParam[index] = tmp;
        }
        public void AddOracleParameters(int index, string ParameterName, Decimal ParameterValue, int ORAParameterDirection)
        {

            OracleParameter tmp = new OracleParameter();
            tmp.ParameterName = ParameterName;
            tmp.Value = ParameterValue;
            tmp.OracleDbType = OracleDbType.Decimal;
            tmp.Direction = GetDirection(ORAParameterDirection);
            _OracleParam[index] = tmp;
        }
        public void AddOracleParameters(int index, string ParameterName, Double ParameterValue, int ORAParameterDirection)
        {

            OracleParameter tmp = new OracleParameter();
            tmp.ParameterName = ParameterName;
            tmp.Value = ParameterValue;
            tmp.OracleDbType = OracleDbType.Double;
            tmp.Direction = GetDirection(ORAParameterDirection);
            _OracleParam[index] = tmp;
        }
        public void AddOracleParameters(int index, string ParameterName, DateTime ParameterValue, int ORAParameterDirection)
        {

            OracleParameter tmp = new OracleParameter();
            tmp.ParameterName = ParameterName;
            tmp.Value = ParameterValue.ToString("dd-MMM-yyyy");
            tmp.OracleDbType = OracleDbType.Date;
            tmp.Direction = GetDirection(ORAParameterDirection);
            _OracleParam[index] = tmp;
        }
        public void AddOracleParameters(int index, string ParameterName, DataTable ParameterValue, int ORAParameterDirection)
        {
            try
            {

                System.IO.StringWriter sw = new System.IO.StringWriter();
                ParameterValue.WriteXml(sw);
                OracleParameter tmp = new OracleParameter();
                tmp.ParameterName = ParameterName;
                tmp.OracleDbType = OracleDbType.XmlType;

                tmp.Value = sw;
                tmp.Direction = GetDirection(ORAParameterDirection);
                _OracleParam[index] = tmp;
            }
            catch (Exception ex)
            {
            }
        }

        public DataSet ExecuteOracleDataset(String ProcedureName)
        {

            GetConnection();
            _OraCmd.CommandType = CommandType.StoredProcedure;
            _OraCmd.CommandText = ProcedureName;
            if (_OracleParam != null)
            {
                foreach (OracleParameter tmp in _OracleParam)
                {
                    _OraCmd.Parameters.Add(tmp);
                }
            }
            OracleDataAdapter OracleAdap = new OracleDataAdapter(_OraCmd);
            DataSet ds = new DataSet();
            try
            {
                _OraCmd.Connection.Open();
                OracleAdap.Fill(ds);
                return ds;

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                _OraCmd.Connection.Close();
                _OraConn.Dispose();
            }
        }
        public void ExecuteOracleNonquery(String ProcedureName)
        {

            GetConnection();
            _OraCmd = new OracleCommand(ProcedureName, _OraConn);
            try
            {
                _OraCmd.CommandType = CommandType.StoredProcedure;
                _OraCmd.CommandText = ProcedureName;
                _OraCmd.Parameters.Clear();
                if (_OracleParam != null)
                {
                    foreach (OracleParameter tmp in _OracleParam)
                    {
                        _OraCmd.Parameters.Add(tmp);
                    }
                }
                if (_OraCmd.Connection.State == ConnectionState.Closed)
                    _OraCmd.Connection.Open();

                _OraCmd.ExecuteNonQuery();

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                _OraCmd.Connection.Close();
                _OraConn.Dispose();
                _OraCmd.Dispose();


            }
        }
        public void ExecuteOracleNonquery(String ProcedureName, Boolean Istransaction)
        {

            GetConnection();
            if (Istransaction)
            {
                BeginTransaction();
                _OraCmd = new OracleCommand(ProcedureName, _OracleTxnConn);
                _OraCmd.Transaction = _OracleTransaction;
            }
            else
            {
                _OraCmd = new OracleCommand(ProcedureName, _OraConn);
            }


            try
            {
                _OraCmd.CommandType = CommandType.StoredProcedure;
                _OraCmd.CommandText = ProcedureName;
                _OraCmd.Parameters.Clear();
                if (_OracleParam != null)
                {
                    foreach (OracleParameter tmp in _OracleParam)
                    {
                        _OraCmd.Parameters.Add(tmp);
                    }
                }

                if (_OraCmd.Connection.State == ConnectionState.Closed)
                    _OraCmd.Connection.Open();

                _OraCmd.ExecuteNonQuery();

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

                if (_OraConn.State == ConnectionState.Open)
                    _OraConn.Close();
                _OraConn.Dispose();
                _OraCmd.Dispose();



            }
        }
        public DataSet ExecuteOracleDatasetByQuery(String query)
        {

            GetConnection();
            _OraCmd = new OracleCommand(query, _OraConn);

            if (_OracleParam != null)
            {
                foreach (OracleParameter tmp in _OracleParam)
                {
                    _OraCmd.Parameters.Add(tmp);
                }
            }
            OracleDataAdapter OracleAdap = new OracleDataAdapter(_OraCmd);
            DataSet ds = new DataSet();
            try
            {
                _OraCmd.Connection.Open();
                OracleAdap.Fill(ds);
                return ds;

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                _OraConn.Dispose();
            }
        }
        #endregion
    }
}
