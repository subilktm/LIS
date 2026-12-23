using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Net;
using GMCLab_DL;
using System.Data.SqlClient;
using System.Data;
using System.Xml;

namespace GMCLab_BL
{
    public class TokenJackys: DataAccess
    {
        public TokenJackys()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    //public string UrlPath = "http://172.24.14.40/BranchQMS/servlet/my.com.gms.qms.appserver.webct.CCommandProcessor?guiVersion=2&json=2&command=counterOpen&counterNo=2&staffId=1002&ticketNo=5002&serviceNo=5";
    public string UrlPath = "http://172.24.14.40/BranchQMS/servlet/my.com.gms.qms.appserver.webct.CCommandProcessor?guiVersion=2&json=2&command=counterNext&counterNo=2&staffId=1002&ticketNo=5002&serviceNo=5";
    public Boolean SmsResponseStatus = true;
    public String SmsResponseRemarks = "";
    HttpWebRequest httpRequest = null;
    HttpWebResponse httpWebResponse = null;
    MemoryStream stream = null;
    StreamWriter writer = null;
    Stream responseStream = null;
    Stream requestStream = null;
    StringBuilder strReponse;
    public string sResponse = "";
    SqlCommand Com = null;
    public DataSet LoginToCounter(String TokenserviceUrl)
    {
        DataSet Ds_Response = null;
        try
        {
            sResponse = "";
            GetReponse(TokenserviceUrl);//getting response
            if (sResponse != "") Ds_Response = Get_NodesFromXML(sResponse.ToString());
        }
        catch (Exception ex)
        {
            SmsResponseRemarks = ex.Message;
            SmsResponseStatus = false;
            SaveTokenLog("TokenCls.cs", "LoginToCounter", ex.Message);
        }
        return Ds_Response;
    }
    public DataSet CloseCounter(String TokenserviceUrl)
    {
        DataSet Ds_Response = null;
        try
        {
            sResponse = "";
            GetReponse(TokenserviceUrl);//getting response
            if (sResponse != "") Ds_Response = Get_NodesFromXML(sResponse.ToString());
        }
        catch (Exception ex)
        {
            SmsResponseRemarks = ex.Message;
            SmsResponseStatus = false;
            SaveTokenLog("TokenCls.cs", "CloseCounter", ex.Message);
        }
        return Ds_Response;
    }
    public DataSet CallNextTicket(String TokenserviceUrl)
    {
        DataSet Ds_Response = null;
        try
        {
            sResponse = "";
            GetReponse(TokenserviceUrl);//getting response
            if (sResponse != "") Ds_Response = Get_NodesFromXML(sResponse.ToString());
        }
        catch (Exception ex)
        {
            SmsResponseRemarks = ex.Message;
            SmsResponseStatus = false;
            SaveTokenLog("TokenCls.cs", "CallNextTicket", ex.Message);
        }
        return Ds_Response;
    }
    public DataSet RecallTicket(String TokenserviceUrl)
    {
        DataSet Ds_Response = null;
        try
        {
            sResponse = "";
            GetReponse(TokenserviceUrl);//getting response
            if (sResponse != "") Ds_Response = Get_NodesFromXML(sResponse.ToString());
        }
        catch (Exception ex)
        {
            SmsResponseRemarks = ex.Message;
            SmsResponseStatus = false;
            SaveTokenLog("TokenCls.cs", "RecallTicket", ex.Message);
        }
        return Ds_Response;
    }
    public DataSet CallTicket(String TokenserviceUrl)
    {
        DataSet Ds_Response = null;
        try
        {
            sResponse = "";
            GetReponse(TokenserviceUrl);//getting response
            if (sResponse != "") Ds_Response = Get_NodesFromXML(sResponse.ToString());
        }
        catch (Exception ex)
        {
            SmsResponseRemarks = ex.Message;
            SmsResponseStatus = false;
            SaveTokenLog("TokenCls.cs", "CallTicket", ex.Message);
        }
        return Ds_Response;
    }
    public DataSet Transferservice(String TokenserviceUrl)
    {
        DataSet Ds_Response = null;
        try
        {
            sResponse = "";
            GetReponse(TokenserviceUrl);//getting response
            if (sResponse != "") Ds_Response = Get_NodesFromXML(sResponse.ToString());
        }
        catch (Exception ex)
        {
            SmsResponseRemarks = ex.Message;
            SmsResponseStatus = false;
            SaveTokenLog("TokenCls.cs", "Transferservice", ex.Message);
        }
        return Ds_Response;
    }
    public DataSet IssueTicket(String TokenserviceUrl)
    {
        DataSet Ds_Response = null;
        try
        {
            sResponse = "";
            GetReponse(TokenserviceUrl);//getting response
            if (sResponse != "") Ds_Response = Get_NodesFromXML(sResponse.ToString());
        }
        catch (Exception ex)
        {
            SmsResponseRemarks = ex.Message;
            SmsResponseStatus = false;
            SaveTokenLog("TokenCls.cs", "IssueTicket", ex.Message);
        }
        return Ds_Response;
    }
    DataSet Get_NodesFromXML(string XML)
    {
        DataSet Ds_Xml = new DataSet();
        try
        {
            XmlDocument Obj = new XmlDocument();
            Obj.LoadXml(XML);
            XmlReader ObjXmlReader = new XmlNodeReader(Obj);
            Ds_Xml.ReadXml(ObjXmlReader);
        }
        catch (Exception ex)
        {
            SaveTokenLog("TokenCls.cs", "Get_NodesFromXML", ex.Message);
        }
        return Ds_Xml;
    }
    // Get TPNumber or Counter Number
    public String GetTPNumber(String IP,String CounterType) 
    {
        string TPNumber = "";
        try
        {
            Com = new SqlCommand();
            Com.CommandText = "Token_Get_TPNumber";
            Com.CommandType = CommandType.StoredProcedure;
            Com.Parameters.AddWithValue("@IP", IP);
            Com.Parameters.AddWithValue("@CounterType", CounterType);
            TPNumber=Convert.ToString(ExecuteScalar(Com));
            if (TPNumber == "") SaveTokenLog("TokenCls.cs", "GetTPNumber", "Unable To Found Token Number!");
        }
        catch (Exception ex)
        {
            TPNumber = "";
            SaveTokenLog("TokenCls.cs", "GetTPNumber", ex.Message);
        }
        return TPNumber;
    }
    // Get TPNumber
    public DataTable GetTokenServiceNo(int DoctorID, int Flag)
    {
        DataTable GetTokenServiceNo = null;
        try
        {
            Com = new SqlCommand();
            Com.CommandText = "Token_GetServiceNumber";
            Com.CommandType = CommandType.StoredProcedure;
            Com.Parameters.AddWithValue("@DoctorID", DoctorID);
            Com.Parameters.AddWithValue("@Flag", Flag);
            GetTokenServiceNo = ExecuteDataTable(Com);
        }
        catch (Exception ex)
        {
            GetTokenServiceNo = null;
            SaveTokenLog("TokenCls.cs", "GetTokenServiceNo", ex.Message);
        }
        return GetTokenServiceNo;
    }
    public int UpdateTokenNumber(long VisitID, String KIOSKTokenNo)
    {
        int Update = 0;
        try
        {
            Com = new SqlCommand();
            Com.CommandText = "Token_UpdateTokenNumber";
            Com.CommandType = CommandType.StoredProcedure;
            Com.Parameters.AddWithValue("@VisitID", VisitID);
            Com.Parameters.AddWithValue("@QMSTokenNo", KIOSKTokenNo);
            Update=ExecuteNonQuery( Com);
        }
        catch (Exception ex)
        {
            SaveTokenLog("TokenCls.cs", "UpdateTokenNumber", ex.Message);
        }
        return Update;
    }
    public int GetDoctorID(long VisitID)
    {
        int ID = 0;
        try
        {
            Com = new SqlCommand();
            Com.CommandText = "Token_GetDocID";
            Com.CommandType = CommandType.StoredProcedure;
            Com.Parameters.AddWithValue("@visitID", VisitID);
            ID=Convert.ToInt16(ExecuteScalar(Com).ToString());
        }
        catch (Exception ex)
        {
            SaveTokenLog("TokenCls.cs", "GetDoctorID", ex.Message);
        }
        return ID;
    }
    public DataTable  GetVisitDtls(long VisitID)
    {
        DataTable Dt = null;
        try
        {
            Com = new SqlCommand();
            Com.CommandText = "Token_VisitDtls";
            Com.CommandType = CommandType.StoredProcedure;
            Com.Parameters.AddWithValue("@visitID", VisitID);
            Dt=ExecuteDataTable(Com);
        }
        catch (Exception ex)
        {
            SaveTokenLog("TokenCls.cs", "GetDoctorID", ex.Message);
        }
        return Dt;
    }
    public DataTable GetBillingServiceNumber(String  IP,int flag)
    {
        DataTable Dt = null;
        try
        {
            Com = new SqlCommand();
            Com.CommandText = "Token_counter_Billingservice";
            Com.CommandType = CommandType.StoredProcedure;
            Com.Parameters.AddWithValue("@IP", IP);
            Com.Parameters.AddWithValue("@Flag", flag);
            Dt = ExecuteDataTable(Com);
            return Dt;
        }
        catch (Exception ex)
        {
            SaveTokenLog("TokenCls.cs", "GetBillingServiceNumber", ex.Message);
            return Dt;
        }
    }
   public String LoginUser = "";
   public DataTable Fetch_CardDetails(long VisitID)
   {
       DataTable Dt = new DataTable();
       try
       {
           Com = new SqlCommand();
           Com.CommandText = "Token_CardDetails";
           Com.CommandType = CommandType.StoredProcedure;
           Com.Parameters.AddWithValue("@visitID", VisitID);
           Dt = ExecuteDataTable(Com);
       }
       catch (Exception ex)
       {
       }
       return Dt;
   }
   public void Check_TokenNumberIsAvailable(long VisitID, ref string TokenNumber)
   {
       DataTable Dt = new DataTable();
       try
       {
           Com = new SqlCommand();
           Com.CommandText = "Token_CheckTokenExists";
           Com.CommandType = CommandType.StoredProcedure;
           Com.Parameters.AddWithValue("@VisitID", VisitID);
           Dt = ExecuteDataTable(Com);
           if (Dt != null)
           {
               if (Dt.Rows.Count > 0)
               {
                   TokenNumber = Convert.ToString(Dt.Rows[0]["QMSTokenNo"]);
               }
           }
       }
       catch (Exception ex)
       {
       }
   }
   public DataTable FetchTokenDetails(long HospNo)
   {
       DataTable Dt = new DataTable();
       try
       {
           Com = new SqlCommand();
           Com.CommandText = "Token_FetchTokenDetails";
           Com.CommandType = CommandType.StoredProcedure;
           Com.Parameters.AddWithValue("@HospNo", HospNo);
           Dt = ExecuteDataTable(Com);
       }
       catch (Exception ex)
       {
       }
       return Dt;
   }
   public DataTable FetchTokenDetailsToPrint(long HospNo)
   {
       DataTable Dt = new DataTable();
       try
       {
           Com = new SqlCommand();
           Com.CommandText = "Token_FetchTokenDetailsToPrint";
           Com.CommandType = CommandType.StoredProcedure;
           Com.Parameters.AddWithValue("@HospNo", HospNo);
           Dt = ExecuteDataTable(Com);
       }
       catch (Exception ex)
       {
       }
       return Dt;
   }
   public void SaveTokenLog(String Filename,String FunctionName,String Remarks)//Token_SaveLog
    {
        try
        {
            long TokenLog_ID=0;
            Com = new SqlCommand();
            Com.CommandText = "";
            Com.CommandType = CommandType.StoredProcedure;
            Com.Parameters.AddWithValue("@Filename", Filename);
            Com.Parameters.AddWithValue("@FunctionName",FunctionName );
            Com.Parameters.AddWithValue("@Remarks", Remarks);
            Com.Parameters.AddWithValue("@LoginUser", LoginUser);
            Com.Parameters.AddWithValue("@TokenLog_ID", TokenLog_ID).Direction = ParameterDirection.InputOutput;
            ExecuteNonQuery( Com);
            TokenLog_ID = long.Parse(Com.Parameters["@TokenLog_ID"].Value.ToString());
        }
        catch (Exception ex)
        {

        }
    }
    public void GetReponse(String TokenserviceUrl)
    {
        try
        {
            string url = TokenserviceUrl;
            httpRequest = (HttpWebRequest)WebRequest.Create(url);
            httpRequest.Method = "POST";
            httpRequest.ContentType = "application/x-www-form-urlencoded";
            httpRequest.KeepAlive = false;
            httpRequest.Timeout = System.Threading.Timeout.Infinite;
            httpRequest.ProtocolVersion = HttpVersion.Version10;
            httpRequest.AllowWriteStreamBuffering = false;
            httpRequest.ContentLength = "".Length;
            stream = new MemoryStream();
            writer = new StreamWriter(stream);
            writer.Write("");
            writer.Flush();
            stream.Position = 0;
            requestStream = httpRequest.GetRequestStream();
            stream.CopyTo(requestStream);
            httpWebResponse = (HttpWebResponse)httpRequest.GetResponse();
            responseStream = httpWebResponse.GetResponseStream();
            StringBuilder sb = new StringBuilder();
            if (httpWebResponse.StatusCode == HttpStatusCode.OK)
            {
                using (StreamReader reader =
           new StreamReader(responseStream, System.Text.Encoding.UTF8))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        sb.Append(line);
                    }
                }
                sResponse = sb.ToString();
             }
            else
            {
                SmsResponseRemarks = "Some Error Occured";
                SmsResponseStatus = false;
            }
        }
        catch (Exception ex)
        {
            SmsResponseRemarks = ex.Message;
            SmsResponseStatus = false;
            SaveTokenLog("TokenCls.cs", "GetReponse", ex.Message);
        }
        finally
        {
            if (stream != null) { stream.Close(); stream.Dispose(); stream = null; }
            if (writer != null) { writer.Close(); writer.Dispose(); writer = null; }
            if (requestStream != null) { requestStream.Close(); requestStream.Dispose(); requestStream = null; }
            if (responseStream != null) { responseStream.Close(); responseStream.Dispose(); responseStream = null; }
            if (httpWebResponse != null) { httpWebResponse.Close(); httpWebResponse = null; httpWebResponse = null; }

        }
    }
    }
}
