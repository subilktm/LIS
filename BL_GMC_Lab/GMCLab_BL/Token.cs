using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using GMCLab_DL;
using System.Data.SqlClient;
using System.Net;
using System.IO;
using System.Text;
using System.Runtime.Serialization.Json;
using System.Xml;
using System.Xml.Linq;
//using System.Web.Script.Serialization;
using Newtonsoft.Json;
using System.Configuration;
/// <summary>
/// Summary description for Token
/// </summary>
/// 
namespace GMCLab_BL
{
    public class EventDataType
    {
        public string DivisionCode { get; set; }
        public int ClientType { get; set; }
        public string ClientCode { get; set; }
        public string UserName { get; set; }
        public string ClientName { get; set; }
        public int GroupId { get; set; }
        public string CategoryCode { get; set; }
        public string TokenNo { get; set; }
        public short Priority { get; set; }
        public short MessageType { get; set; }
        public TokenPrintFields Message { get; set; }
        public short Status { get; set; }
        public int Value { get; set; }
        public string Style { get; set; }
        public long ItemId { get; set; }
    }
    public class EventDataTypeTransfer
    {
        public EventDataTypeTransfer()
        {
            Message = new TransferTarget();
        }
        public string DivisionCode { get; set; }
        public int ClientType { get; set; }
        public string ClientCode { get; set; }
        public string UserName { get; set; }
        public string ClientName { get; set; }
        public int GroupId { get; set; }
        public string CategoryCode { get; set; }
        public string TokenNo { get; set; }
        public short Priority { get; set; }
        public short MessageType { get; set; }
        public TransferTarget Message { get; set; }
        public short Status { get; set; }
        public int Value { get; set; }
        public string Style { get; set; }
        public long ItemId { get; set; }
    }
    public class TransferTarget
    {
        public int GroupId { get; set; }
        public string CategoryCode { get; set; }
    }
    public class TokenPrintFields
    {
        public string PatientName;
        public string Dob;
        public string HospitalID;
        public string VisitorID;
        public string DoctorName;
        public String Age;
    }
    public enum EnumMessageType
    {
        PushToken = 1,
        PopToken = 2,
        ReturnToken = 3,
        Transfer = 4,
        TransferAck = 5,
        Change = 6,
        Park = 7,
        UnPark = 8,
        Announce = 9,
        Done = 11,
        NoShow = 12,
        ReturnReq = 16,
        TransferReq = 17,
        ParkReq = 18,
        Authorize = 20,
        Reject = 21,
        Cancel = 22,
        ClearQueue = 99,
        ClientConnected = 86,
        ClientDisconnected = 88,
        Login = 200,
        Logout = 201,
        DeviceStatus = 300,
        ResetAll = 1090,
        Refresh = 9999
    }
    public enum ClientType
    {
        Kiosk = 1,
        Display = 2,
        Counter = 4,
        Manager = 8,
        Admin = 255,
    }
    public class Token : DataAccess
    {
        SqlCommand sqlcmd = null;
        //private QueueServiceClient Client;
        //public String QMS_CatCode = "";
        //public int QMS_GroupID = 0;
        //public string QMS_VitalsCatcode = "";
        //public string QMS_DivisionCode = "";
        //public int QMS_CounterNo = 0;
        //public String QMS_TokenNo = "";
        //public String QMS_VitalsCounterNo = "";
        //public string QMS_MessageType = "";
        //public String QMs_Message = "";

        

        HttpWebRequest httpRequest = null;
        HttpWebResponse httpWebResponse = null;
        MemoryStream stream = null;
        StreamWriter writer = null;
        Stream responseStream = null;
        Stream requestStream = null;
        StringBuilder strReponse;
        public string sResponse = "";
        public Boolean ResponseStatus = true;
        public String  ResponseRemarks = "";
        String TokenserviceUrl = "";
        public String AuthorizationCode = "";
        public String LoginUser = "";
        public DataSet Ds_Response = null;
        string Url = "";
        public string TokenNumber = "";
        string CounterName = "";
        string FloorName = "";
        string CounterNo = "";
        public string TokenMessage = "";
        public Token()
        {   //
            // TODO: Add constructor logic here
            //ConfigurationManager.ConnectionStrings["ConnString"].ToString();
            TokenserviceUrl = ConfigurationManager.AppSettings["TokenUrl"].ToString(); //System.Configuration.ConfigurationManager.AppSettings["TokenUrl"];
        }

        public void CallFromDoctorOrVitals(string TokenNo, string IPNumberOrMachineName)
        {
            try
            {
                //CALLNEXT?ROOMNO=302&TOKENNO=1010&FLOOR=GROUND FLOOR
                GetcounterDetails(IPNumberOrMachineName);
                if (CounterName != "" && FloorName != "" && TokenNo != "")
                {
                    Url = TokenserviceUrl + "/CALLNEXT?ROOMNO=" + CounterNo + "&TOKENNO=" + TokenNo + "&FLOOR=" + FloorName;
                    GetReponseAsJson(Url);
                    if (sResponse != "") convertJsonStringToDataSet();
                }
            }
            catch (Exception ex)
            {
                SaveTokenLog("Token.cls", "CallFromDoctorOrVitals", ex.Message);
            }
        }

        void GetcounterDetails(string IPNumberOrMachineName)
        {
            try
            {
                sqlcmd = new System.Data.SqlClient.SqlCommand();
                sqlcmd.CommandText = "QMS_Settings";
                sqlcmd.CommandType = CommandType.StoredProcedure;
                sqlcmd.Parameters.AddWithValue("@Flag", 1);
                sqlcmd.Parameters.Add("@IP", SqlDbType.VarChar, 100);
                sqlcmd.Parameters["@IP"].Value = IPNumberOrMachineName;
                DataTable Dt = ExecuteDataTable( sqlcmd);
                if (Dt.Rows.Count > 0)
                {
                    CounterName = Dt.Rows[0]["RoomName"].ToString();
                    FloorName = Dt.Rows[0]["FloorName"].ToString();
                    CounterNo = Dt.Rows[0]["QMS_RoomNumber"].ToString();
                    //SaveTokenLog("Token.cls", "GetcounterDetails", CounterName + " For " + IPNumberOrMachineName);
                }
                else
                {
                    SaveTokenLog("Token.cls", "GetcounterDetails", "No Counter Detail found for " + IPNumberOrMachineName);
                }
            }
            catch (Exception ex)
            {
                SaveTokenLog("Token.cls", "GetcounterDetails", ex.Message);
            }
        }
        private void convertJsonStringToDataSet()
        {
            XmlDocument xd = new XmlDocument();
            sResponse = "{ \"rootNode\": {" + sResponse.Trim().TrimStart('{').TrimEnd('}') + "} }";
            xd = (XmlDocument)Newtonsoft.Json.JsonConvert.DeserializeXmlNode(sResponse);
            Ds_Response = new DataSet();
            Ds_Response.ReadXml(new XmlNodeReader(xd));
        }
        public void GetReponseAsJson(String TokenserviceUrl)
        {
            try
            {
                string url = TokenserviceUrl;
                httpRequest = (HttpWebRequest)WebRequest.Create(url);
                httpRequest.Method = "POST";
                httpRequest.ContentType = "application/json";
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
                    ResponseRemarks = "Some Error Occured";
                    ResponseStatus = false;
                }
            }
            catch (Exception ex)
            {
                ResponseRemarks = ex.Message;
                ResponseStatus = false;
                //SaveTokenLog("TokenCls.cs", "GetReponse", ex.Message);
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

        public void SaveTokenLog(String Filename, String FunctionName, String Remarks)//Token_SaveLog
        {
            try
            {
                long TokenLog_ID = 0;
                sqlcmd = new SqlCommand();
                sqlcmd.CommandText = "QMS_SaveLog";
                sqlcmd.CommandType = CommandType.StoredProcedure;
                sqlcmd.Parameters.AddWithValue("@Filename", Filename);
                sqlcmd.Parameters.AddWithValue("@FunctionName", FunctionName);
                sqlcmd.Parameters.AddWithValue("@Remarks", Remarks);
                sqlcmd.Parameters.AddWithValue("@LoginUser", LoginUser);
                sqlcmd.Parameters.AddWithValue("@TokenLog_ID", TokenLog_ID).Direction = ParameterDirection.InputOutput;
                ExecuteNonQuery( sqlcmd);
                TokenLog_ID = long.Parse(sqlcmd.Parameters["@TokenLog_ID"].Value.ToString());
            }
            catch (Exception ex)
            {

            }
        }
        

        //BroadcastCallback ObjBroadCast = new BroadcastCallback();
        /*
        public DataTable Fetch_DoctorTokenDetails(int DoctorID)
        {
            DataTable Dt = new DataTable();
            try
            {
                sqlcmd = new SqlCommand();
                sqlcmd.Parameters.AddWithValue("@DoctorID", DoctorID);
                sqlcmd.CommandText = "QMS_DoctorTokenSettings";
                sqlcmd.CommandType = CommandType.StoredProcedure;
                return ExecuteDataTable(ref sqlcmd);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable Fetch_VitalRoomNoDetails(String IP,String RoomType)
        {
            DataTable Dt = new DataTable();
            try
            {
                sqlcmd = new SqlCommand();
                sqlcmd.Parameters.AddWithValue("@IP", IP);
                sqlcmd.Parameters.AddWithValue("@RoomType", RoomType);
                sqlcmd.CommandText = "QMS_FetchVitalsRoomDetails";
                sqlcmd.CommandType = CommandType.StoredProcedure;
                return ExecuteDataTable(ref sqlcmd);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable Fetch_ReceptionCounterDetails(String IP, String RoomType)
        {
            DataTable Dt = new DataTable();
            try
            {
                sqlcmd = new SqlCommand();
                sqlcmd.Parameters.AddWithValue("@IP", IP);
                sqlcmd.Parameters.AddWithValue("@RoomType", RoomType);
                sqlcmd.CommandText = "QMS_FetchVitalsRoomDetails";
                sqlcmd.CommandType = CommandType.StoredProcedure;
                return ExecuteDataTable(ref sqlcmd);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable FetchCounterDetails(String IP)
        {
            DataTable Dt = new DataTable();
            try
            {
                sqlcmd = new SqlCommand();
                sqlcmd.CommandText = "QMS_FetchCounterDetails";
                sqlcmd.CommandType = CommandType.StoredProcedure;
                sqlcmd.Parameters.AddWithValue("@IP", IP);
                Dt= ExecuteDataTable(ref sqlcmd);
            }
            catch (Exception ex)
            {
                SaveTokenLog("TokenCls.cs", "FetchCounterDetails", ex.Message);
            }
            return Dt;
        }
        public DataTable FetchDoctorRoomDetails(String IP,string RoomType)
        {
            DataTable Dt = new DataTable();
            try
            {
                sqlcmd = new SqlCommand();
                sqlcmd.CommandText = "QMS_FetchDoctorRoomDetails";
                sqlcmd.CommandType = CommandType.StoredProcedure;
                sqlcmd.Parameters.AddWithValue("@IP", IP);
                sqlcmd.Parameters.AddWithValue("@RoomType", RoomType);
                Dt = ExecuteDataTable(ref sqlcmd);
            }
            catch (Exception ex)
            {
                SaveTokenLog("TokenCls.cs", "FetchDoctorRoomDetails", ex.Message);
            }
            return Dt;
        }
        public String FetchTokenNumber(long VisitID)
        {
            string Qms_TokenNo = "";
            DataTable Dt = new DataTable();
            try
            {
                sqlcmd = new SqlCommand();
                sqlcmd.CommandText = "QMS_fetchTokenNumber";
                sqlcmd.Parameters.AddWithValue("@VisitID", VisitID);
                sqlcmd.CommandType = CommandType.StoredProcedure;
                Dt=ExecuteDataTable(ref sqlcmd);
                if (Dt != null)
                {
                    if (Dt.Rows.Count > 0)
                    {
                        Qms_TokenNo = Dt.Rows[0]["QMS_TokenNo"].ToString();
                    }
                }
            }
            catch (Exception ex)
            {

            }
            return Qms_TokenNo;
        }
        void SaveAuthorizationcode(string Authorizationcode, string User)
        {
            try
            {
                sqlcmd = new SqlCommand();
                sqlcmd.CommandText = "QMS_SaveAuthorizationcode";
                sqlcmd.CommandType = CommandType.StoredProcedure;
                sqlcmd.Parameters.AddWithValue("@Authorizationcode", Authorizationcode);
                sqlcmd.Parameters.AddWithValue("@CreatedUser", User);
                ExecuteNonQuery(ref sqlcmd);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public string FetchAuthorizationcode(string User)
        {
            string Code = "";
            DataTable Dt = new DataTable();
            try
            {
                sqlcmd = new SqlCommand();
                sqlcmd.CommandText = "QMS_FetchAuthorizationcode";
                sqlcmd.CommandType = CommandType.StoredProcedure;
                Dt = ExecuteDataTable(ref sqlcmd);
                if (Dt.Rows.Count == 0)
                {
                    string Body = "grant_type=" + HttpUtility.UrlEncode("password") + "&username=" + HttpUtility.UrlEncode("zawer") + "&password=" + HttpUtility.UrlEncode("1234");
                    Code=Authorization("POST", Body);
                    if (Code !="")
                    {
                        SaveAuthorizationcode(Code,User);
                    }
                }
                else
                {
                    Code = Dt.Rows[0]["AuthorizationCode"].ToString();
                }
            }
            catch (Exception ex)
            {
                SaveTokenLog("TokenCls.cs", "FetchAuthorizationcode", ex.Message);
            }
            return Code;
        }
        public DataSet MakeTokenTransaction(EventDataType Obj)
        {
            string Body = "";
            try
            {
                JavaScriptSerializer sr = new JavaScriptSerializer();
                Body = sr.Serialize(Obj);
                DataSet Ds = new System.Data.DataSet();
                TokenserviceUrl += "notifyServer";
                GetReponse_POST(TokenserviceUrl, Body);
                if (sResponse != "") { Ds = JsonToXML(sResponse); }
                return Ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataSet MakeTokenTransferTransaction(EventDataTypeTransfer Obj)
        {
            string Body = "";
            try
            {
                JavaScriptSerializer sr = new JavaScriptSerializer();
                Body = sr.Serialize(Obj);
                DataSet Ds = new System.Data.DataSet();
                TokenserviceUrl += "notifyServer";
                GetReponse_POST(TokenserviceUrl, Body);
                if (sResponse != "") { Ds = JsonToXML(sResponse); }
                return Ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public String GetJsonObject(EventDataType Obj)
        {
            string Body = "";
            try
            {
                JavaScriptSerializer sr = new JavaScriptSerializer();
                Body = sr.Serialize(Obj);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Body;
        }
        public void PopToken()
        {
            try
            {
               
            }
            catch (Exception ex)
            {

            }
        }
        public void UpdateTokenNoAgainstVisit(long VisitID, string QMS_TokenNo)
        {
            try
            {
                sqlcmd = new SqlCommand();
                sqlcmd.CommandText = "QMS_UpdateTokenNo";
                sqlcmd.CommandType = CommandType.StoredProcedure;
                sqlcmd.Parameters.AddWithValue("VisitID", VisitID);
                sqlcmd.Parameters.AddWithValue("QMS_TokenNo", QMS_TokenNo);
                ExecuteNonQuery(ref sqlcmd);
            }
            catch (Exception ex)
            {

            }
        }
        
       
        public DataSet getDivisions(String companyCode)
        {
            DataSet Ds = new System.Data.DataSet();
            try
            {
                TokenserviceUrl += "getDivisions?companyCode=" + companyCode;
                GetReponse_GET(TokenserviceUrl);
                if (sResponse != "") { Ds=JsonToXML(sResponse); }
                return Ds;
            }
            catch (Exception ex)
            {
             throw ex;
            }
        }
        public DataSet getDivision(String divisionCode)
        {
            DataSet Ds = new System.Data.DataSet();
            try
            {
                TokenserviceUrl += "getDivision?divisionCode=" + divisionCode;
                GetReponse_GET(TokenserviceUrl);
                if (sResponse != "") { Ds = JsonToXML(sResponse); }
                return Ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataSet getCompany(String companyCode)
        {
            DataSet Ds = new System.Data.DataSet();
            try
            {
                TokenserviceUrl += "getCompany?companyCode=" + companyCode;
                GetReponse_GET(TokenserviceUrl);
                if (sResponse != "") { Ds = JsonToXML(sResponse); }
                return Ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataSet getCategories(string divisionCode)
        {
            DataSet Ds = new System.Data.DataSet();
            try
            {
                TokenserviceUrl += "getCategories?divisionCode=" + divisionCode;
                GetReponse_GET(TokenserviceUrl);
                if (sResponse != "") { Ds = JsonToXML(sResponse); }
                return Ds;
            }
            catch (Exception ex)
            {
                throw ex;
            }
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
        public DataSet JsonToXML(string json)
        {
            XmlDocument doc = new XmlDocument();
            DataSet Ds = new DataSet();
            try
            {
                using (var reader = JsonReaderWriterFactory.CreateJsonReader(Encoding.UTF8.GetBytes(json), XmlDictionaryReaderQuotas.Max))
                {
                    XElement xml = XElement.Load(reader);
                    //doc.LoadXml(xml.ToString());
                    Ds = Get_NodesFromXML(xml.ToString());
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Ds;
        }
        public void GetReponse(String TokenserviceUrl, string Method,String Header)
        {
            try
            {
                string url = TokenserviceUrl;
                httpRequest = (HttpWebRequest)WebRequest.Create(url);
                httpRequest.Method = Method;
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
                    ResponseRemarks = "Some Error Occured";
                    ResponseStatus = false;
                }
            }
            catch (Exception ex)
            {
                ResponseRemarks = ex.Message;
                ResponseStatus = false;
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
        public void GetReponse_GET(String TokenserviceUrl)
        {
            try
            {
                string url = TokenserviceUrl;
                httpRequest = (HttpWebRequest)WebRequest.Create(url);
                httpRequest.Method = "GET";
                httpRequest.Headers.Add("Authorization", AuthorizationCode);
                httpRequest.ContentType = "application/x-www-form-urlencoded";
                //httpRequest.Accept = "application/xml";
                httpRequest.KeepAlive = false;
                httpRequest.Timeout = System.Threading.Timeout.Infinite;
                httpRequest.ProtocolVersion = HttpVersion.Version10;
                httpRequest.AllowWriteStreamBuffering = false;
                //httpRequest.ContentLength = "".Length;
                //stream = new MemoryStream();
                //writer = new StreamWriter(stream);
                //writer.Write("");
                //writer.Flush();
                //stream.Position = 0;
                //requestStream = httpRequest.GetRequestStream();
                //stream.CopyTo(requestStream);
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
                    ResponseRemarks = "Some Error Occured";
                    ResponseStatus = false;
                }
            }
            catch (Exception ex)
            {
                ResponseRemarks = ex.Message;
                ResponseStatus = false;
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
        public void GetReponse_POST(String TokenserviceUrl,string Body)
        {
            try
            {
                string url = TokenserviceUrl;
                httpRequest = (HttpWebRequest)WebRequest.Create(url);
                httpRequest.Method = "POST";
                httpRequest.Headers.Add("Authorization", AuthorizationCode);
                httpRequest.ContentType = "application/json";
                httpRequest.Accept = "application/json";
                //httpRequest.ContentType = "text/xml";
                httpRequest.KeepAlive = false;
                httpRequest.Timeout = System.Threading.Timeout.Infinite;
                httpRequest.ProtocolVersion = HttpVersion.Version10;
                httpRequest.AllowWriteStreamBuffering = false;
                httpRequest.ContentLength = Body.Length;
                stream = new MemoryStream();
                writer = new StreamWriter(stream);
                writer.Write(Body);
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
                    ResponseRemarks = "Some Error Occured";
                    ResponseStatus = false;
                }
            }
            catch (Exception ex)
            {
                ResponseRemarks = ex.Message;
                ResponseStatus = false;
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
        
        
        public string  Authorization(string Method, string Body)
        {
           String AuthCode = "";
            try
            {
                string url = TokenserviceUrl+"/Token" ;
                httpRequest = (HttpWebRequest)WebRequest.Create(url);
                httpRequest.Method = Method;
                httpRequest.ContentType = "application/x-www-form-urlencoded";
                httpRequest.KeepAlive = false;
                httpRequest.Timeout = System.Threading.Timeout.Infinite;
                httpRequest.ProtocolVersion = HttpVersion.Version10;
                httpRequest.AllowWriteStreamBuffering = false;
                httpRequest.ContentLength = Body.Length;
                stream = new MemoryStream();
                writer = new StreamWriter(stream);
                writer.Write(Body);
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
                    AuthCode = sResponse;
                }
                else
                {
                    ResponseRemarks = "Some Error Occured";
                    ResponseStatus = false;
                }
            }
            catch (Exception ex)
            {
                ResponseRemarks = ex.Message;
                ResponseStatus = false;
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
            return AuthCode;
        }
        
       
        public void SaveTokenLog(String Filename, String FunctionName, String Remarks)//Token_SaveLog
        {
            try
            {
                long TokenLog_ID = 0;
                sqlcmd  = new SqlCommand();
                sqlcmd.CommandText = "QMS_SaveLog";
                sqlcmd.CommandType = CommandType.StoredProcedure;
                sqlcmd.Parameters.AddWithValue("@Filename", Filename);
                sqlcmd.Parameters.AddWithValue("@FunctionName", FunctionName);
                sqlcmd.Parameters.AddWithValue("@Remarks", Remarks);
                sqlcmd.Parameters.AddWithValue("@LoginUser", LoginUser);
                sqlcmd.Parameters.AddWithValue("@TokenLog_ID", TokenLog_ID).Direction = ParameterDirection.InputOutput;
                ExecuteNonQuery(ref sqlcmd);
                TokenLog_ID = long.Parse(sqlcmd.Parameters["@TokenLog_ID"].Value.ToString());
            }
            catch (Exception ex)
            {

            }
        }
        

        
   
       
        public void CallNextFromReception(string IPNumberOrMachineName)
        {
            try
            {
                //NEXTTOKEN?COUNTER=COUNTER 2&FLOOR=GROUND FLOOR
                GetcounterDetails(IPNumberOrMachineName);
                //
                if (CounterName != "" && FloorName != "")
                {
                    Url = TokenserviceUrl + "/NEXTTOKEN?COUNTER=" + CounterName.Trim() + "&FLOOR=" + FloorName.Trim();
                    GetReponseAsJson(Url);
                    if (sResponse != "") convertJsonStringToDataSet();
                    if (Ds_Response.Tables[0].Rows.Count > 0) {TokenNumber = Ds_Response.Tables[0].Rows[0]["TokenNo"].ToString(); }
                    if (TokenNumber == "") { TokenMessage = Ds_Response.Tables[0].Rows[0]["Message"].ToString(); }
                }
            }
            catch (Exception ex)
            {
                SaveTokenLog("Token.cls", "CallNextFromReception", ex.Message);
            }
        }
        public void TransferToVitals(string TokenNo)
        {
            try
            {
                if (TokenNo != "")
                {
                    //  HTTP://172.19.0.10/TOKENAPI/TOKEN/ASSIGNROOM?TOKENNO=1010
                    Url = TokenserviceUrl + "/ASSIGNROOM?TOKENNO=" + TokenNo;
                    GetReponseAsJson(Url);
                    if (sResponse != "") convertJsonStringToDataSet();
                }
            }
            catch (Exception ex)
            {
                SaveTokenLog("Token.cls", "TransferToVitals", ex.Message);
            }
        }
       
        
        public void TransferToReception(string TokenNo, string IPNumberOrMachineName)
        {
            try
            {
                //HTTP://172.19.0.10/TOKENAPI/TOKEN/TReceptionist?TOKENNO=1010&FLOOR=GROUND FLOOR
                GetcounterDetails(IPNumberOrMachineName);//get counter details...
                if (CounterName != "" && FloorName != "")
                {
                    Url = TokenserviceUrl + "/TReceptionist?TOKENNO=" + TokenNo.Trim() + "&FLOOR=" + FloorName;
                    GetReponseAsJson(Url);
                    if (sResponse != "") convertJsonStringToDataSet();
                }

            }
            catch (Exception ex)
            {
                SaveTokenLog("Token.cls", "TransferToReception", ex.Message);
            }
        }
       */
    }
}