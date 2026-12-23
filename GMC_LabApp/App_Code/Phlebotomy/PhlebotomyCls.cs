using GMCLab_DL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for PhlebotomyCls
/// </summary>
public class PhlebotomyCls:DataAccess
{
    SqlCommand sqlCmd;
    public PhlebotomyCls()
            : base() { }

    public PhlebotomyCls(string constr)
        : base(constr) { }

    
    public DataTable GetBatchDetails(int flag,string ip,string batchno,DateTime? sentDate, int? visitid, int? hospno, int? phoneno)
    {
        sqlCmd = new SqlCommand();
        sqlCmd.CommandType = CommandType.StoredProcedure;
        sqlCmd.CommandText = "Phlebotomy_FetchLabBatchDetails";
        sqlCmd.Parameters.AddWithValue("@flag", flag);
        sqlCmd.Parameters.AddWithValue("@ip", ip);
        sqlCmd.Parameters.AddWithValue("@batchno", batchno);
        sqlCmd.Parameters.Add("@visitid", SqlDbType.Int).Value =
               (object)visitid ?? DBNull.Value;
        sqlCmd.Parameters.Add("@hospno", SqlDbType.Int).Value =
              (object)hospno ?? DBNull.Value;
        sqlCmd.Parameters.Add("@phoneno", SqlDbType.Int).Value =
              (object)phoneno ?? DBNull.Value;
        sqlCmd.Parameters.AddWithValue("@sentDate", sentDate);
        return ExecuteDataTable(sqlCmd);
    }
    public DataTable GetBatchSampleDetails(string batchNo, int flag, int? visitid, int? hospno, int? phoneno)
    {
        sqlCmd = new SqlCommand();
        sqlCmd.CommandType = CommandType.StoredProcedure;
        sqlCmd.CommandText = "Phlebotomy_FetchLabBatchSampleDetails";
        sqlCmd.Parameters.AddWithValue("@BatchNo", batchNo);
        sqlCmd.Parameters.AddWithValue("@flag", flag);
        sqlCmd.Parameters.Add("@visitid", SqlDbType.Int).Value =
               (object)visitid ?? DBNull.Value;
        sqlCmd.Parameters.Add("@hospid", SqlDbType.Int).Value =
               (object)hospno ?? DBNull.Value;
        sqlCmd.Parameters.Add("@phoneno", SqlDbType.Int).Value =
               (object)phoneno ?? DBNull.Value;

        return ExecuteDataTable(sqlCmd);
    }
    public DataTable GetBatchSearchSampleDetails(string batchNo, int flag, int? hospno , int? barcode)
    {
        sqlCmd = new SqlCommand();
        sqlCmd.CommandType = CommandType.StoredProcedure;
        sqlCmd.CommandText = "Phlebotomy_FetchLabBatchSampleDetails";
        sqlCmd.Parameters.AddWithValue("@BatchNo", batchNo);
        sqlCmd.Parameters.AddWithValue("@flag", flag);
        sqlCmd.Parameters.AddWithValue("@Hospno", hospno);
        sqlCmd.Parameters.AddWithValue("@Barcode", barcode);
        return ExecuteDataTable(sqlCmd);
    }

    public DataTable BindRejectRemarks()
    {
        sqlCmd = new SqlCommand();
        sqlCmd.CommandType = CommandType.StoredProcedure;
        sqlCmd.CommandText = "Phlebotomy_FetchLabRejectRemarks";
        return ExecuteDataTable(sqlCmd);
    }
    public int SaveSampleRejection(string batchno,string barcode,string Rejectreason, string Rejectreasondetails, string userid, string activityid)
    {
        try
        {
            sqlCmd = new SqlCommand();
            sqlCmd = new SqlCommand("Phlebotomy_SavePhlebotomySampleRejection");
            sqlCmd.CommandType = CommandType.StoredProcedure;
            sqlCmd.Parameters.AddWithValue("@batchno", batchno);
            sqlCmd.Parameters.AddWithValue("@barcode", barcode);
            sqlCmd.Parameters.AddWithValue("@Rejectreason", Rejectreason);
            sqlCmd.Parameters.AddWithValue("@Rejectreasondetails", Rejectreasondetails);
            sqlCmd.Parameters.AddWithValue("@userid", userid);
            sqlCmd.Parameters.AddWithValue("@activityids", activityid);

            return ExecuteNonQuery(sqlCmd);

        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }
    //public DataTable LN_LabPendingServiceDetails(string batchno)
    //{
    //    sqlCmd = new SqlCommand();
    //    sqlCmd.CommandType = CommandType.StoredProcedure;
    //    sqlCmd.CommandText = "FetchpendingServiceDetails";
    //    sqlCmd.Parameters.AddWithValue("@batchno", batchno);
    //    return ExecuteDataTable(ref sqlCmd);
    //}
    public DataTable LN_LabApprovedServiceDetails(int flag,string batchno,string barcode,Int64 hospno)
    {
        sqlCmd = new SqlCommand();
        sqlCmd.CommandType = CommandType.StoredProcedure;
        sqlCmd.CommandText = "Phlebotomy_LN_LabApprovedServiceDetails";
        sqlCmd.Parameters.AddWithValue("@Flag", flag);
        sqlCmd.Parameters.AddWithValue("@BatchNo", batchno);
        sqlCmd.Parameters.AddWithValue("@BarCode", barcode);
        sqlCmd.Parameters.AddWithValue("@HospNo", hospno);
        return ExecuteDataTable(sqlCmd);
    }
    public DataSet LN_LabApprovedServiceDetail(int flag, string batchno, string barcode, Int64 hospno)
    {
        sqlCmd = new SqlCommand();
        sqlCmd.CommandType = CommandType.StoredProcedure;
        sqlCmd.CommandText = "Phlebotomy_LN_LabApprovedServiceDetails";
        sqlCmd.Parameters.AddWithValue("@Flag", flag);
        sqlCmd.Parameters.AddWithValue("@BatchNo", batchno);
        sqlCmd.Parameters.AddWithValue("@BarCode", barcode);
        sqlCmd.Parameters.AddWithValue("@HospNo", hospno);
        return ExecuteDataset(sqlCmd);
    }
    public DataTable GetBatchDetailsForReceive(int flag)
    {
        sqlCmd = new SqlCommand();
        sqlCmd.CommandType = CommandType.StoredProcedure;
        sqlCmd.CommandText = "Phlebotomy_FetchLabBatchDetailsForReceive";
        sqlCmd.Parameters.AddWithValue("@flag", flag);
        return ExecuteDataTable(sqlCmd);
    }


    public DataTable LN_GetPendingLabServices(Int64 VisitId, int PatientType, int Flag, string ip, string billedstatus, string paymentstatus, Int64 hospno, string status)
    {
        SqlCommand sqlcmd = new SqlCommand();
        sqlcmd.CommandText = "Phlebotomy_GET_Lab_ServicesToApprove_SELECT";
        sqlcmd.CommandType = CommandType.StoredProcedure;
        sqlcmd.Parameters.Add(new SqlParameter("@VisitID", VisitId));
        sqlcmd.Parameters.Add(new SqlParameter("@PatType", PatientType));
        sqlcmd.Parameters.Add(new SqlParameter("@Flag", Flag));
        sqlcmd.Parameters.Add(new SqlParameter("@IP", ip));
        sqlcmd.Parameters.Add(new SqlParameter("@BilledStatus", billedstatus));
        sqlcmd.Parameters.Add(new SqlParameter("@PaymentStatus", paymentstatus));
        sqlcmd.Parameters.Add(new SqlParameter("@HospNo", hospno));
        sqlcmd.Parameters.Add(new SqlParameter("@Status", status));



        return ExecuteDataTable(sqlcmd);
    }

    public int UpdateSampleCollection(
      long pvrId,
      bool isSampleCollected,
      DateTime sampleCollectedDate,
      int pType)
    {
        try
        {
            SqlCommand sqlcmd = new SqlCommand();
            sqlcmd.CommandType = CommandType.StoredProcedure;
            sqlcmd.CommandText = "SP_UpdateSampleCollection";

            sqlcmd.Parameters.Add("@PvrId", SqlDbType.BigInt).Value = pvrId;
            sqlcmd.Parameters.Add("@IsSampledCollected", SqlDbType.Bit).Value = isSampleCollected;
            sqlcmd.Parameters.Add("@SampledCollectionDate", SqlDbType.DateTime).Value = sampleCollectedDate;
            sqlcmd.Parameters.Add("@ptype", SqlDbType.TinyInt).Value = pType;

            return ExecuteNonQuery(sqlcmd);
        }
        catch (Exception)
        {
            throw;
        }
    }

    public bool LN_SaveApproveServices(Int64 VisitId, int PatientType, string ApptTime, string UserId, Int64 LabId, string PvrID, DataTable dtServices, string Barcode, string LocationID)
    {
        try
        {
            SqlCommand ccmd = new SqlCommand();

            ccmd = new SqlCommand();
            ccmd.CommandType = CommandType.StoredProcedure;
            ccmd.CommandText = "Phlebotomy_Lab_ServiceReqApprove_SAVE";
            ccmd.Parameters.AddWithValue("@visitID", VisitId);
            ccmd.Parameters.AddWithValue("@VisitType", PatientType);
            ccmd.Parameters.AddWithValue("@Apptime", ApptTime);
            ccmd.Parameters.AddWithValue("@UserId", UserId);
            ccmd.Parameters.AddWithValue("@LabID", LabId);
            ccmd.Parameters.AddWithValue("@PvrIDs", PvrID);
            ccmd.Parameters.AddWithValue("@LocationID", LocationID);

            //ccmd.Parameters.AddWithValue("@DtLabService", dtServices);
            ccmd.Parameters.AddWithValue("@Barcode", Barcode);
            ccmd.Parameters.Add("@RID", SqlDbType.Int).Direction = ParameterDirection.Output;
            ccmd.Parameters["@RID"].Value = 0;
            ExecuteNonQuery(ccmd);

            if (Convert.ToInt32(ccmd.Parameters["@RID"].Value) > 0)
            {
                return true;
            }
            else
            {
                return false;
            }

        }
        catch (Exception ex)
        {
            return false;
            throw ex;
        }
        //if (Convert.ToInt32(ccmd.Parameters["@RID"].Value) > 0)

        //return true;
    }

    public DataTable CheckIP(string ip)
    {
        try
        {
            SqlCommand sqlcmd = new SqlCommand();
            sqlcmd.CommandType = CommandType.StoredProcedure;
            sqlcmd.CommandText = "Phlebotomy_sp_CheckLabLocationIP";
            sqlcmd.Parameters.AddWithValue("@IP", ip);
            return ExecuteDataTable(sqlcmd);
        }
        catch (Exception)
        {
            throw;
        }
    }
    public Int64 LN_Laboratoryid_SAVE()
    {
        SqlCommand sqlcmd = new SqlCommand();

        //try
        //{
        sqlcmd.CommandType = CommandType.StoredProcedure;
        sqlcmd.CommandText = "LN_Laboratoryid_SAVE";

        sqlcmd.Parameters.Add("@LabID", SqlDbType.BigInt).Direction = ParameterDirection.Output;

        ExecuteNonQuery(sqlcmd);

        if (sqlcmd.Parameters["@LabID"].Value != DBNull.Value)
        {
            return Convert.ToInt64(sqlcmd.Parameters["@LabID"].Value);
        }
        else
        {
            return 0; // or throw exception
        }
        //}
        //catch (Exception ex)
        //{
        //    // Log the error instead of ignoring it
        //    throw; // or return 0 depending on your design
        //}
    }
    public DataTable GetEscalatedDetails(
        int patientType,
        DateTime? RequestedDate,
        string hospNo,
        string phoneNo)
    {
        try
        {
            SqlCommand sqlcmd = new SqlCommand();
            sqlcmd.CommandType = CommandType.StoredProcedure;
            sqlcmd.CommandText = "Phlebotomy_GET_EscalationDetails";

            sqlcmd.Parameters.AddWithValue("@PatientType", patientType);

            sqlcmd.Parameters.Add("@RequestedDate", SqlDbType.DateTime).Value =
                RequestedDate.HasValue ? (object)RequestedDate.Value : DBNull.Value;

            sqlcmd.Parameters.AddWithValue("@Hospno",
                string.IsNullOrWhiteSpace(hospNo) ? (object)DBNull.Value : hospNo);

            sqlcmd.Parameters.AddWithValue("@PhoneNo",
                string.IsNullOrWhiteSpace(phoneNo) ? (object)DBNull.Value : phoneNo);

            return ExecuteDataTable(sqlcmd);
        }
        catch
        {
            throw;
        }
    }

    public bool SaveSupervisorEscalation(Int64 patientType, string pvrids, string remarks, Int64 reason, string user, Int64 hosno, Int64 visitid)
    {
        try
        {
            SqlCommand ccmd = new SqlCommand();

            ccmd.CommandType = CommandType.StoredProcedure;
            ccmd.CommandText = "Phlebotomy_SupervisorEscalation_SAVE";

            ccmd.Parameters.AddWithValue("@PatientType", patientType);
            ccmd.Parameters.AddWithValue("@HospNo", hosno);

            ccmd.Parameters.AddWithValue("@PvrIDs", pvrids);
            ccmd.Parameters.AddWithValue("@Remarks", string.IsNullOrEmpty(remarks) ? "" : remarks);
            ccmd.Parameters.AddWithValue("@ReasonRemarks", reason);
            ccmd.Parameters.AddWithValue("@user", user);
            ccmd.Parameters.AddWithValue("@visitId", visitid);



            // OUTPUT PARAM
            ccmd.Parameters.Add("@RID", SqlDbType.Int).Direction = ParameterDirection.Output;
            ccmd.Parameters["@RID"].Value = 0;

            ExecuteNonQuery(ccmd);

            int result = Convert.ToInt32(ccmd.Parameters["@RID"].Value);

            return result == 1; // true = success
        }
        catch (Exception)
        {
            throw;
        }
    }
    public DataTable GetEscalatedHistoryDetails(

int patientType,
int visitid
)
    {
        try
        {
            SqlCommand sqlcmd = new SqlCommand();
            sqlcmd.CommandType = CommandType.StoredProcedure;
            sqlcmd.CommandText = "Phlebotomy_GET_EscalationDetailsHistory";



            sqlcmd.Parameters.AddWithValue("@PType", patientType);
            sqlcmd.Parameters.AddWithValue("@Visitid", visitid);




            return ExecuteDataTable(sqlcmd);
        }
        catch (Exception)
        {
            throw;
        }
    }

    public DataTable GetConfirmedSampleDetails(DateTime fromDate, DateTime toDate)
    {
        try
        {
            SqlCommand sqlcmd = new SqlCommand();
            sqlcmd.CommandText = "Phlebotomy_GET_ConfirmedSampleReport";
            sqlcmd.CommandType = CommandType.StoredProcedure;

            sqlcmd.Parameters.Add("@fromdate", SqlDbType.DateTime)
                             .Value = fromDate;

            sqlcmd.Parameters.Add("@todate", SqlDbType.DateTime)
                             .Value = toDate;



            return ExecuteDataTable(sqlcmd);
        }
        catch (Exception)
        {
            throw;
        }
    }
    public DataTable INS_RECP_doctors(int flag, int docdept)
    {
        try
        {
            SqlCommand sqlcmd = new SqlCommand();
            sqlcmd.CommandText = "INS_RECP_doctors";
            sqlcmd.CommandType = CommandType.StoredProcedure;
            sqlcmd.Parameters.Add("@flag", SqlDbType.Int).Value = flag;
            sqlcmd.Parameters.Add("@docdept", SqlDbType.Int).Value = docdept;

            return ExecuteDataTable(sqlcmd);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public DataTable OP_GetRequestForApproval(
long? hospNo,
int patientType,
//int? doctorId,
//string billedStatus,
//int elapsedTime,
string patientName,
//string paymentStatus,
string status,
  DateTime? fromDate,
    DateTime? toDate,
    string phoneNo,
    long? pvrNo)
    {
        try
        {
            SqlCommand sqlcmd = new SqlCommand();
            sqlcmd.CommandType = CommandType.StoredProcedure;
            sqlcmd.CommandText = "Phlebotomy_OP_GetRequestForApproval";

            sqlcmd.Parameters.Add("@HospNo", SqlDbType.BigInt)
                .Value = hospNo == null ? (object)DBNull.Value : hospNo;

            sqlcmd.Parameters.Add("@PatientType", SqlDbType.TinyInt)
                .Value = patientType;

            //sqlcmd.Parameters.Add("@DoctorId", SqlDbType.Int)
            //    .Value = doctorId == null || doctorId == 0 ? (object)DBNull.Value : doctorId;

            //sqlcmd.Parameters.Add("@BilledStatus", SqlDbType.VarChar)
            //    .Value = string.IsNullOrEmpty(billedStatus) || billedStatus == "0" ? (object)DBNull.Value : billedStatus;

            //sqlcmd.Parameters.Add("@ElapsedTime", SqlDbType.Int)
            //    .Value = elapsedTime == 0 ? (object)DBNull.Value : elapsedTime;

            sqlcmd.Parameters.Add("@PatientName", SqlDbType.VarChar)
                .Value = string.IsNullOrEmpty(patientName) ? (object)DBNull.Value : patientName;

            //sqlcmd.Parameters.Add("@PaymentStatus", SqlDbType.VarChar)
            //    .Value = string.IsNullOrEmpty(paymentStatus) || paymentStatus == "0" ? (object)DBNull.Value : paymentStatus;

            sqlcmd.Parameters.Add("@Status", SqlDbType.VarChar)
                .Value = string.IsNullOrEmpty(status) || status == "0" ? (object)DBNull.Value : status;
            sqlcmd.Parameters.Add("@FromDate", SqlDbType.DateTime)
           .Value = fromDate == null
               ? (object)DBNull.Value
               : fromDate.Value;

            sqlcmd.Parameters.Add("@ToDate", SqlDbType.DateTime)
                .Value = toDate == null
                    ? (object)DBNull.Value
                    : toDate.Value;

            sqlcmd.Parameters.Add("@PhoneNo", SqlDbType.NVarChar, 20)
          .Value = string.IsNullOrEmpty(phoneNo)
              ? (object)DBNull.Value
              : phoneNo;

            sqlcmd.Parameters.Add("@PvrNo", SqlDbType.BigInt)
          .Value = pvrNo == null
              ? (object)DBNull.Value
              : pvrNo;

            return ExecuteDataTable(sqlcmd);
        }
        catch (Exception)
        {
            throw;
        }
    }

    public DataTable GetAuditData(

int status,
DateTime? FromDate,
DateTime? ToDate
)
    {
        try
        {
            SqlCommand sqlcmd = new SqlCommand();
            sqlcmd.CommandType = CommandType.StoredProcedure;
            sqlcmd.CommandText = "Phlebotomy_SP_Worklist_Report";



            sqlcmd.Parameters.Add("@ReportType", SqlDbType.TinyInt)
               .Value = status;

            sqlcmd.Parameters.AddWithValue("@IsAcknowleged", status);
            sqlcmd.Parameters.AddWithValue("@FromDate", FromDate);
            sqlcmd.Parameters.AddWithValue("@ToDate", ToDate);



            return ExecuteDataTable(sqlcmd);
        }
        catch (Exception)
        {
            throw;
        }
    }


    public DataTable SP_CustomerCare_FollowUpDetails(string date)
    {
        try
        {
            SqlCommand sqlcmd = new SqlCommand();
            sqlcmd.CommandType = CommandType.StoredProcedure;
            sqlcmd.CommandText = "Phlebotomy_SP_CustomerCare_FollowUpDetails";

            sqlcmd.Parameters.Add("@Date", SqlDbType.VarChar)
                .Value = string.IsNullOrEmpty(date) ? (object)DBNull.Value : date;

            return ExecuteDataTable(sqlcmd);
        }
        catch (Exception)
        {
            throw;
        }
    }

    public int SavePhlebotomyFollowUp(
 int hospno,
 int visitid,
 int patientType,
 int labid,
 string savedBy,
 int reasonId,
 string otherreason,
 string Pvrid)
    {
        try
        {
            SqlCommand sqlcmd = new SqlCommand();
            sqlcmd.CommandType = CommandType.StoredProcedure;
            sqlcmd.CommandText = "Phlebotomy_SP_Save_Phlebotomy_FollowUpDetails";

            sqlcmd.Parameters.Add("@Hospno", SqlDbType.Int).Value = hospno;
            sqlcmd.Parameters.Add("@VisitID", SqlDbType.Int).Value = visitid;
            sqlcmd.Parameters.Add("@PatientType", SqlDbType.Int).Value = patientType;
            sqlcmd.Parameters.Add("@LabId", SqlDbType.Int).Value = labid;
            sqlcmd.Parameters.Add("@FollowUp_Reason", SqlDbType.NVarChar).Value = otherreason;
            sqlcmd.Parameters.Add("@SavedBy", SqlDbType.NVarChar).Value = savedBy;
            sqlcmd.Parameters.Add("@ReasonId", SqlDbType.Int).Value = reasonId;
            sqlcmd.Parameters.Add("@Pvrids", SqlDbType.Xml).Value = Pvrid;




            return ExecuteNonQuery(sqlcmd);
        }
        catch (Exception)
        {
            throw;
        }
    }

    public DataTable GET_Batchdetails(string ip)
    {
        try
        {
            SqlCommand sqlcmd = new SqlCommand();
            sqlcmd.CommandType = CommandType.StoredProcedure;
            sqlcmd.CommandText = "Phlebotomy_GET_Batchdetials";
            sqlcmd.Parameters.AddWithValue("@Locationip", ip);


            return ExecuteDataTable(sqlcmd);
        }
        catch (Exception)
        {
            throw;
        }
    }
    public string CREATE_Batch(string pvrIds, string locationCode, string username)
    {
        SqlCommand cmd = new SqlCommand();
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.CommandText = "Phlebotomy_CREATE_Batch";

        cmd.Parameters.Add("@Barcodes", SqlDbType.VarChar).Value = pvrIds;
        cmd.Parameters.Add("@LocationCode", SqlDbType.VarChar).Value = locationCode;
        cmd.Parameters.Add("@Savedby", SqlDbType.VarChar).Value = username;


        DataTable dt = ExecuteDataTable(cmd);

        if (dt.Rows.Count > 0)
        {
            return dt.Rows[0]["BatchNo"].ToString();
        }

        return "";
    }
    public void SEND_Batch_ToLab(string batchNo, string userName)
    {
        SqlCommand cmd = new SqlCommand();
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.CommandText = "Phlebotomy_SEND_Batch_ToLab";

        cmd.Parameters.Add("@BatchNo", SqlDbType.VarChar).Value = batchNo;
        cmd.Parameters.Add("@UserName", SqlDbType.VarChar).Value = userName;

        ExecuteNonQuery(cmd);
    }

    public DataTable GET_BatchList(string ip)
    {
        SqlCommand cmd = new SqlCommand();
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.CommandText = "Phlebotomy_GET_BatchList";
        cmd.Parameters.AddWithValue("@Locationip", ip);

        return ExecuteDataTable(cmd);
    }

    public DataTable GetPhlebotomyEscalationReasons()
    {
        try
        {
            SqlCommand sqlcmd = new SqlCommand();
            sqlcmd.CommandType = CommandType.StoredProcedure;
            sqlcmd.CommandText = "HIS_SP_GetPhlebotomyEscalationReasons";

            return ExecuteDataTable(sqlcmd);
        }
        catch (Exception)
        {
            throw;
        }
    }

    public DataTable LocationDetails()
    {
        sqlCmd = new SqlCommand();
        sqlCmd.CommandType = CommandType.StoredProcedure;
        sqlCmd.CommandText = "Phlebotomy_ProviderDetails";


        try
        {
            return ExecuteDataTable(sqlCmd);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    public DataTable GetPhlebotomyStatusReport(Int16 PType,DateTime? FromDate,DateTime? ToDate)
    {
        try
        {
            SqlCommand sqlcmd = new SqlCommand();
            sqlcmd.CommandType = CommandType.StoredProcedure;
            sqlcmd.CommandText = "Phlebotomy_FetchStatusReport";

            sqlcmd.Parameters.Add("@PType", SqlDbType.TinyInt)
               .Value = PType;
            sqlcmd.Parameters.AddWithValue("@FromDate", FromDate);
            sqlcmd.Parameters.AddWithValue("@ToDate", ToDate);

            return ExecuteDataTable(sqlcmd);
        }
        catch (Exception)
        {
            throw;
        }
    }

    public DataTable GetService(long? serviceId, string serviceName)
    {
        DataTable dt = new DataTable();

        using (SqlCommand sqlCmd = new SqlCommand())
        {
            sqlCmd.CommandType = CommandType.StoredProcedure;
            sqlCmd.CommandText = "Phlebotomy_SP_GetService";

            sqlCmd.Parameters.Add("@ServiceId", SqlDbType.BigInt).Value =
                (object)serviceId ?? DBNull.Value;

            sqlCmd.Parameters.Add("@ServiceName", SqlDbType.VarChar, 200).Value =
                (object)serviceName ?? DBNull.Value;


            dt = ExecuteDataTable(sqlCmd);

        }

        return dt;
    }

    public void UpdateServiceSampleType(
    long serviceId,
    string sampleType,
    string updatedBy)
    {
        SqlCommand sqlcmd = new SqlCommand();
        sqlcmd.CommandType = CommandType.StoredProcedure;
        sqlcmd.CommandText = "HIS_SP_UpdateServiceSampleType";

        sqlcmd.Parameters.Add("@ServiceId", SqlDbType.BigInt).Value = serviceId;

        sqlcmd.Parameters.Add("@SampleType", SqlDbType.VarChar, 200).Value =
            sampleType.Trim();

        sqlcmd.Parameters.Add("@UpdatedBy", SqlDbType.VarChar, 100).Value =
            updatedBy;

        ExecuteNonQuery(sqlcmd);

    }

}