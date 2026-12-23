using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.SqlClient;
namespace GMCLab_DL
{
    public class Lab_DL : Properties
    {
        SqlCommand cmd;
        public Lab_DL() : base() { }
        public Lab_DL(string Cnstr) : base(Cnstr) { }

        #region AJMAN HIMS 
        //public DataTable LN_GetLabRangeValues()
        //{
        //    SetDataConnection("AJM");
        //    cmd = new SqlCommand();
        //    cmd.CommandText = "LN_GetLabRangeValues";
        //    cmd.CommandType = CommandType.StoredProcedure;
        //    cmd.Parameters.AddWithValue("@TestId", TestCode);
        //    cmd.Parameters.AddWithValue("@MachineId", MachineId);
        //    cmd.Parameters.AddWithValue("@Age", Age);
        //    return ExecuteDataTable(cmd);
        //}
       
        public Int64 LN_Laboratoryid_SAVE()
        {
            
            try
            {
                SetDataConnection("AJM");
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "LN_Laboratoryid_SAVE";
                cmd.Parameters.Add("@LabID", SqlDbType.BigInt).Direction = ParameterDirection.Output;
                cmd.Parameters["@LabID"].Value = 0;
                ExecuteNonQuery(cmd);

            }
            catch
            {
            }
            return Convert.ToInt64(cmd.Parameters["@LabID"].Value);
        }
        public DataSet LN_GetNonDescriptive()
        {
            SetDataConnection("AJM");
            cmd = new SqlCommand();
            cmd.CommandText = "LN_GetNonDescriptive";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@ServiceId", ServiceId));
            cmd.Parameters.Add(new SqlParameter("@Age", Age));
            cmd.Parameters.Add(new SqlParameter("@MachineId", MachineId));
            cmd.Parameters.Add(new SqlParameter("@Flag", Flag));
            return ExecuteDataset(cmd);
        }
        public DataTable LN_GetDescriptive()
        {
            SetDataConnection("AJM");
            cmd = new SqlCommand();
            cmd.CommandText = "LN_GetDescriptive";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@ServiceId", ServiceId));
            cmd.Parameters.Add(new SqlParameter("@MachineId", MachineId));
            return ExecuteDataTable(cmd);
        }
        #endregion

        #region COMMON HIMS Region
        public DataRow LN_PatientDetails()
        {
            SetDataConnection(Location);
            cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "LN_PatientDetails";
            cmd.Parameters.AddWithValue("@VisitType", PatientType);
            cmd.Parameters.AddWithValue("@VisitNo", VisitId);
            DataTable dt = ExecuteDataTable(cmd);
            if (dt.Rows.Count > 0)
            {
                return dt.Rows[0];
            }
            return null;
        }
        public DataTable LN_GetLabRequestForApproval()
        {
            SetDataConnection(Location);
            cmd = new SqlCommand();
            cmd.CommandText = "LN_GetRequestForApproval";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@HospNo", HospitalNo));
            cmd.Parameters.Add(new SqlParameter("@VisitNo", VisitId));
            if (VisitDate == "")
                cmd.Parameters.Add(new SqlParameter("@VisitDate", DBNull.Value));
            else
                cmd.Parameters.Add(new SqlParameter("@VisitDate", VisitDate));
            cmd.Parameters.Add(new SqlParameter("@PatientType", PatientType));
            cmd.Parameters.Add(new SqlParameter("@MobileNo", Mobile));
            return ExecuteDataTable(cmd);
        }
        public DataTable LN_GetPendingLabServices()
        {
            SetDataConnection(Location);
            cmd = new SqlCommand();
            cmd.CommandText = "LN_ServicesToApprove_SELECT";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@VisitID", VisitId));
            cmd.Parameters.Add(new SqlParameter("@PatType", PatientType));
            cmd.Parameters.Add(new SqlParameter("@Flag", Flag));
            return ExecuteDataTable(cmd);
        }
        public DataSet LN_GetApprovedLabServices()
        {
            SetDataConnection(Location);
            cmd = new SqlCommand();
            cmd.CommandText = "LN_ServicesToReceivewithLabID";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@VisitID", VisitId));//visitid=labid
            cmd.Parameters.Add(new SqlParameter("@PatType", PatientType));
            return ExecuteDataset(cmd);
        }
        public bool LN_SaveApproveServices()
        {
            try
            {
                SetDataConnection(Location);
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "LN_ServiceReqApprove_SAVE";
                cmd.Parameters.AddWithValue("@visitID", VisitId);
                cmd.Parameters.AddWithValue("@VisitType", PatientType);
                cmd.Parameters.AddWithValue("@Apptime", ApptTime);
                cmd.Parameters.AddWithValue("@UserId", UserId);
                cmd.Parameters.AddWithValue("@LabID", LabId);
                cmd.Parameters.AddWithValue("@DtLabService", dtServices);
                cmd.Parameters.AddWithValue("@Barcode", Barcode);
                cmd.Parameters.Add("@RID", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters["@RID"].Value = 0;
                ExecuteNonQuery(cmd, Transaction);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            if (Convert.ToInt32(cmd.Parameters["@RID"].Value) > 0)
            {
                return true;
            }
            return false;
        }
        public DataTable LN_IsRefund_CHECK()
        {
            SetDataConnection(Location);
            cmd = new SqlCommand();
            cmd.CommandText = "LN_IsRefund_CHECK";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@Flag", SqlDbType.SmallInt).Value = Flag;
            cmd.Parameters.Add("@PvrID", SqlDbType.BigInt).Value = PvrId;
            cmd.Parameters.Add("@PType", SqlDbType.BigInt).Value = PatientType;
            return ExecuteDataTable(cmd);
        }
        public DataTable LN_GetApprovedServices()
        {
            SetDataConnection(Location);
            cmd = new SqlCommand();
            cmd.CommandText = "LN_GetApprovedDetails";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@RequestId", RequestId));
            cmd.Parameters.Add(new SqlParameter("@VisitType", PatientType));
            cmd.Parameters.Add(new SqlParameter("@subdeptid", SubDeptId));
            return ExecuteDataTable(cmd);
        }
        public DataTable LN_GetVerifiedDetails()
        {
            SetDataConnection(Location);
            cmd = new SqlCommand();
            cmd.CommandText = "LN_GetVerifiedDetails";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@RequestId", RequestId));
            cmd.Parameters.Add(new SqlParameter("@VisitType", PatientType));
            cmd.Parameters.Add(new SqlParameter("@subdeptid", SubDeptId));
            return ExecuteDataTable(cmd);
        }
        public DataTable LN_GetLabRequest()
        {
            SetDataConnection(Location);
            cmd = new SqlCommand();
            cmd.CommandText = "LN_LabServiceRequest";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@PatientType", PatientType));
            cmd.Parameters.Add(new SqlParameter("@HospNo", HospitalNo));
            cmd.Parameters.Add(new SqlParameter("@VisitNo", VisitId));
            cmd.Parameters.Add(new SqlParameter("@Flag", Flag));
            cmd.Parameters.Add(new SqlParameter("@VisitDate", VisitDate));
            cmd.Parameters.Add(new SqlParameter("@RequestId", RequestId));
            cmd.Parameters.Add(new SqlParameter("@isresult", IsVerified));
            cmd.Parameters.Add(new SqlParameter("@isprint", IsPrinted));
            cmd.Parameters.Add(new SqlParameter("@subdeptid", SubDeptId));
            return ExecuteDataTable(cmd);
        }
        public bool LN_LabResultFlagChange()
        {
            SetDataConnection(Location);
            cmd = new SqlCommand();
            cmd.CommandText = "LN_LabResultFlagChange";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@RequestId", RequestId));
            cmd.Parameters.Add(new SqlParameter("@ServiceCode", ServiceId));
            cmd.Parameters.Add(new SqlParameter("@PatientType", PatientType));
            cmd.Parameters.Add(new SqlParameter("@UserId", UserId));
            cmd.Parameters.Add(new SqlParameter("@Flag", Flag));
            if (Transaction == null)
            {
                if (ExecuteNonQuery(cmd) > 0)
                {
                    return true;
                }
            }
            else
            {
                if (ExecuteNonQuery(cmd, Transaction) > 0)
                {
                    return true;
                }
            }
            return false;
        }
        public bool LN_LabResultSave()
        {
            SetDataConnection(Location);
            cmd = new SqlCommand();
            cmd.CommandText = "LN_LabResultSave";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@RequestId", RequestId));
            cmd.Parameters.Add(new SqlParameter("@ServiceId", ServiceId));
            cmd.Parameters.Add(new SqlParameter("@TestId", TestCode));
            cmd.Parameters.Add(new SqlParameter("@Result", Result == "" ? "-" : Result));
            cmd.Parameters.Add(new SqlParameter("@PatentType", PatientType));
            cmd.Parameters.Add(new SqlParameter("@IsNonDescriptive", IsNoDescriptive));
            cmd.Parameters.Add(new SqlParameter("@Range", Range));
            cmd.Parameters.Add(new SqlParameter("@Unit", Unit));
            try
            {
                if (ExecuteNonQuery(cmd, Transaction) > 0)
                {
                    return true;
                }
            }
            catch
            {
            }
            return false;
        }
        //public bool LN_LabRemarkSave()
        //{
        //    SetDataConnection(Location);
        //    cmd = new SqlCommand();
        //    cmd.CommandText = "LN_LabResultRemarkSave";
        //    cmd.CommandType = CommandType.StoredProcedure;
        //    cmd.Parameters.Add(new SqlParameter("@RequestId", RequestId));
        //    cmd.Parameters.Add(new SqlParameter("@UserId", UserId));
        //    cmd.Parameters.Add(new SqlParameter("@PatientType", PatientType));
        //    cmd.Parameters.Add(new SqlParameter("@IsNonDescriptive", IsNoDescriptive));
        //    cmd.Parameters.Add(new SqlParameter("@ServiceId", ServiceId));
        //    cmd.Parameters.Add(new SqlParameter("@Remark", Remark));
        //    try
        //    {
        //        if (Transaction == null)
        //        {
        //            if (ExecuteNonQuery(cmd) > 0)
        //            {
        //                return true;
        //            }
        //        }
        //        else
        //        {
        //            if (ExecuteNonQuery(cmd, Transaction) > 0)
        //            {
        //                return true;
        //            }
        //        }
        //    }
        //    catch
        //    {
        //    }
        //    return false;
        //}
        public DataTable LN_LabResultRemarkGet()
        {
            SetDataConnection(Location);
            cmd = new SqlCommand();
            cmd.CommandText = "LN_LabResultRemarkGet";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@RequestId", RequestId);
            cmd.Parameters.AddWithValue("@ServiceId", ServiceId);
            cmd.Parameters.AddWithValue("@PatientType", PatientType);
            cmd.Parameters.AddWithValue("@IsNonDescriptive", IsNoDescriptive);
            cmd.Parameters.AddWithValue("@SubdeptId", SubDeptId);
            cmd.Parameters.AddWithValue("@VisitId", VisitId);
            return ExecuteDataTable(cmd);
        }
        public DataTable LN_ReceiptInvoiceNo()
        {
            SetDataConnection(Location);
            cmd = new SqlCommand();
            cmd.CommandText = "LN_GetReceiptInvoice";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@VisitId", VisitId);
            cmd.Parameters.AddWithValue("@PatientType", PatientType);
            return ExecuteDataTable(cmd);
        }
        public DataTable LN_GetVerifiedLabResult()
        {
            SetDataConnection(Location);
            cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "LN_GetVerifiedLabResult";
            cmd.Parameters.AddWithValue("@PatientType", PatientType);
            cmd.Parameters.AddWithValue("@IsNonDescriptive", IsNoDescriptive);
            cmd.Parameters.AddWithValue("@PvrId", PvrId);
            return ExecuteDataTable(cmd);
        }
        //public bool LN_LabResultUpdate()
        //{
        //    SetDataConnection(Location);
        //    cmd = new SqlCommand();
        //    cmd.CommandType = CommandType.StoredProcedure;
        //    cmd.CommandText = "LN_LabResultUpdate";
        //    cmd.Parameters.AddWithValue("@RequestId", RequestId);
        //    cmd.Parameters.AddWithValue("@PatientType", PatientType);
        //    cmd.Parameters.AddWithValue("@ServiceId", ServiceId);
        //    cmd.Parameters.AddWithValue("@TestId", TestCode);
        //    cmd.Parameters.AddWithValue("@IsNonDescriptive", IsNoDescriptive);
        //    cmd.Parameters.AddWithValue("@Result", Result);
        //    cmd.Parameters.AddWithValue("@UserId", UserId);
        //    if (ExecuteNonQuery(cmd) > 0)
        //    {
        //        return true;
        //    }
        //    return false;

        //}
        public DataRow LN_ServiceStatus()
        {
            SetDataConnection(Location);
            cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "LN_ServiceStatus";
            cmd.Parameters.AddWithValue("@PatientType", PatientType);
            cmd.Parameters.AddWithValue("@VisitID", VisitId);
            DataTable dt = ExecuteDataTable(cmd);
            if (dt.Rows.Count > 0)
            {
                return dt.Rows[0];
            }
            return null;
        }
        public DataTable LN_WorkStatusReport()
        {
            SetDataConnection(Location);
            cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "LN_WorkStatusReport";
            cmd.Parameters.AddWithValue("@FromDt", FromDate);
            cmd.Parameters.AddWithValue("@ToDt", ToDate);
            cmd.Parameters.AddWithValue("@PatientType", PatientType);
            cmd.Parameters.AddWithValue("@HospitalNo", HospitalNo);
            cmd.Parameters.AddWithValue("@VisitNo", VisitId);
            cmd.Parameters.AddWithValue("@ResultType", ResultType);
            cmd.Parameters.AddWithValue("@SubDeptId", SubDeptId);
            cmd.Parameters.AddWithValue("@LabId", RequestId);
            return ExecuteDataTable(cmd);

        }
        public DataTable LN_WorkStatusReportServices()
        {
            SetDataConnection(Location);
            cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "LN_WorkStatusReportServices";
            cmd.Parameters.AddWithValue("@PatientType1", PatientType);
            cmd.Parameters.AddWithValue("@VisitId1", VisitId);
            cmd.Parameters.AddWithValue("@SubDeptId1", SubDeptId);
            return ExecuteDataTable(cmd);
        }
        public DataTable LN_GetAntibioticDetails()
        {
            SetDataConnection(Location);
            cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "LN_GetAntibioticDetails";
            cmd.Parameters.AddWithValue("@VisitType", PatientType);
            cmd.Parameters.AddWithValue("@PvrId", PvrId);
            return ExecuteDataTable(cmd);
        }
        //public bool LN_SaveCultureDetails()
        //{
        //    SetDataConnection(Location);
        //    cmd = new SqlCommand();
        //    cmd.CommandType = CommandType.StoredProcedure;
        //    cmd.CommandText = "LN_SaveCultureDetails";
        //    cmd.Parameters.AddWithValue("@ServiceId", ServiceId);
        //    cmd.Parameters.AddWithValue("@VisitId", VisitId);
        //    cmd.Parameters.AddWithValue("@specimen", Specimen);
        //    cmd.Parameters.AddWithValue("@wcells", WCells);
        //    cmd.Parameters.AddWithValue("@rcells", RCells);
        //    cmd.Parameters.AddWithValue("@epith", Epehtelial);
        //    cmd.Parameters.AddWithValue("@org", Organism);
        //    cmd.Parameters.AddWithValue("@colo", ColorCount);
        //    cmd.Parameters.AddWithValue("@lid", LabId);
        //    cmd.Parameters.AddWithValue("@ptype", PatientType);
        //    cmd.Parameters.AddWithValue("@pvrid", PvrId);
        //    if (Transaction == null)
        //    {
        //        if (ExecuteNonQuery(cmd) > 0)
        //        {
        //            return true;
        //        }
        //    }
        //    else
        //    {
        //        if (ExecuteNonQuery(cmd, Transaction) > 0)
        //        {
        //            return true;
        //        }
        //    }
        //    return false;

        //}
        //public bool LN_SaveAntibioticDetails()
        //{
        //    SetDataConnection(Location);
        //    cmd = new SqlCommand();
        //    cmd.CommandType = CommandType.StoredProcedure;
        //    cmd.CommandText = "LN_SaveAntibioticDetails";
        //    cmd.Parameters.AddWithValue("@VisitId", VisitId);
        //    cmd.Parameters.AddWithValue("@ServiceId", ServiceId);
        //    cmd.Parameters.AddWithValue("@AntibioticId", AntibioticId);
        //    cmd.Parameters.AddWithValue("@Result", Result);
        //    cmd.Parameters.AddWithValue("@lid", LabId);
        //    cmd.Parameters.AddWithValue("@strength", Strength);
        //    cmd.Parameters.AddWithValue("@RecordCount", RecordCount);
        //    cmd.Parameters.AddWithValue("@ptype", PatientType);
        //    cmd.Parameters.AddWithValue("@PvrId", PvrId);
        //    if (Transaction == null)
        //    {
        //        if (ExecuteNonQuery(cmd) > 0)
        //        {
        //            return true;
        //        }
        //    }
        //    else
        //    {
        //        if (ExecuteNonQuery(cmd, Transaction) > 0)
        //        {
        //            return true;
        //        }
        //    }
        //    return false;
        //}
        public DataTable LN_GetVerifiedServices()
        {
            SetDataConnection(Location);
            cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "LN_GetVerifiedServices";
            cmd.Parameters.AddWithValue("@PatientType", PatientType);
            cmd.Parameters.AddWithValue("@VisitId", VisitId);
            cmd.Parameters.AddWithValue("@Flag", Flag);
            cmd.Parameters.AddWithValue("@subdeptid", SubDeptId);
            cmd.Parameters.AddWithValue("@LabId", LabId);
            return ExecuteDataTable(cmd);
        }
        public DataTable LN_GetBarcodeWiseServices()
        {
            SetDataConnection(Location);
            cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "LN_GetBarcodeWiseServices";
            cmd.Parameters.AddWithValue("@PatientType", PatientType);
            cmd.Parameters.AddWithValue("@VisitId", VisitId);
            cmd.Parameters.AddWithValue("@Labid", LabId);
            cmd.Parameters.AddWithValue("@Flag", Flag);
            cmd.Parameters.AddWithValue("@SubDeptId", SubDeptId);
            return ExecuteDataTable(cmd);
        }
        public DataTable LN_GetDirectServices()
        {
            SetDataConnection(Location);
            cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "LN_GetDirectServices";
            cmd.Parameters.AddWithValue("@PatientType", PatientType);
            cmd.Parameters.AddWithValue("@VisitId", VisitId);
            cmd.Parameters.AddWithValue("@SubDeptId", SubDeptId);
            cmd.Parameters.AddWithValue("@Flag", Flag);
            cmd.Parameters.AddWithValue("@LabId", LabId);
            return ExecuteDataTable(cmd);
        }
        public DataTable LN_GetDescriptiveResult()
        {
            SetDataConnection(Location);
            cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "LN_GetDescriptiveResult";
            cmd.Parameters.AddWithValue("@PatientType", PatientType);
            cmd.Parameters.AddWithValue("@VisitId", VisitId);
            cmd.Parameters.AddWithValue("@SubDeptId", SubDeptId);
            cmd.Parameters.AddWithValue("@RequestId", RequestId);
            return ExecuteDataTable(cmd);
        }
        public DataTable LN_GetNonDescriptiveResult()
        {
            SetDataConnection(Location);
            cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "LN_GetNonDescriptiveResult";
            cmd.Parameters.AddWithValue("@PatientType", PatientType);
            cmd.Parameters.AddWithValue("@VisitId", VisitId);
            cmd.Parameters.AddWithValue("@ServiceId", ServiceId);
            cmd.Parameters.AddWithValue("@CategoryId", CategoryId);
            cmd.Parameters.AddWithValue("@RequestId", RequestId);
            return ExecuteDataTable(cmd);
        }
        public DataSet LN_GetCultureResult()
        {
            SetDataConnection(Location);
            cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "LN_GetCultureResult";
            cmd.Parameters.AddWithValue("@VisitId", VisitId);
            cmd.Parameters.AddWithValue("@ServiceId", ServiceId);
            cmd.Parameters.AddWithValue("@PType", PatientType);
            cmd.Parameters.AddWithValue("@RequestId", RequestId);
            return ExecuteDataset(cmd);
        }

        public DataRow LN_DateTimeDetails()
        {
            SetDataConnection(Location);
            cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "LN_DateTimeDetails";
            cmd.Parameters.AddWithValue("@RequestId", RequestId);
            cmd.Parameters.AddWithValue("@ServiceId", ServiceId);
            cmd.Parameters.AddWithValue("@PatientType", PatientType);
            cmd.Parameters.AddWithValue("@SubDeptId", SubDeptId);
            return ExecuteDataTable(cmd).Rows[0];
        }
        public DataTable LN_GetSubDepartents()
        {
            cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "LN_GetSubDepartments";
            return ExecuteDataTable(cmd);
        }
        public DataTable LN_GetServices()
        {
            SetDataConnection(Location);
            cmd = new SqlCommand();
            cmd.CommandText = "LN_GetServices";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@RequestId", RequestId));
            cmd.Parameters.Add(new SqlParameter("@VisitType", PatientType));
            cmd.Parameters.Add(new SqlParameter("@subdeptid", SubDeptId));
            cmd.Parameters.Add(new SqlParameter("@VisitId", VisitId));
            cmd.Parameters.Add(new SqlParameter("@Flag", Flag));
            return ExecuteDataTable(cmd);
        }

        public bool LN_UpdateSampleReceive()
        {
            SetDataConnection(Location);
            cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "LN_UpdateSampleReceive";
            cmd.Parameters.Add(new SqlParameter("@PatientType", PatientType));
            cmd.Parameters.Add(new SqlParameter("@Barcode", Barcode));
            cmd.Parameters.Add(new SqlParameter("@UserId", UserId));
            cmd.Parameters.AddWithValue("@DtLabService", dtServices);
            cmd.Parameters.Add("@RID", SqlDbType.Int).Direction = ParameterDirection.Output;
            cmd.Parameters["@RID"].Value = 0;
            ExecuteNonQuery(cmd, Transaction);

            if (Convert.ToInt32(cmd.Parameters["@RID"].Value) > 0)
            {
                return true;
            }
            return false;
        }

        public bool LN_UpdateSampleReceive_New()
        {
            SetDataConnection(Location);
            cmd = new SqlCommand();
            cmd.CommandTimeout = 600;
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "LN_UpdateSampleReceive_New";
            cmd.Parameters.Add(new SqlParameter("@VisitId", VisitId));
            cmd.Parameters.Add(new SqlParameter("@PatientType", PatientType));
            cmd.Parameters.Add(new SqlParameter("@Barcode", Barcode));
            cmd.Parameters.Add(new SqlParameter("@UserId", UserId));
            cmd.Parameters.AddWithValue("@DtLabService", dtServices);
            cmd.Parameters.AddWithValue("@DtLabRecServices", dtRecServices);
            cmd.Parameters.Add("@RID", SqlDbType.Int).Direction = ParameterDirection.Output;
            cmd.Parameters["@RID"].Value = 0;
            ExecuteNonQuery(cmd, Transaction);

            if(Convert.ToInt32(cmd.Parameters["@RID"].Value) > 0)
            {
                return true;
            }
            return false;
        }

        public DataTable LN_VistDetailsForPrint()
        {
            SetDataConnection(Location);
            cmd = new SqlCommand();
            cmd.CommandText = "LN_VistDetailsForPrint";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@PatientType", PatientType));
            cmd.Parameters.Add(new SqlParameter("@HospNo", HospitalNo));
            cmd.Parameters.Add(new SqlParameter("@VisitNo", VisitId));
            cmd.Parameters.Add(new SqlParameter("@VisitDate", VisitDate));
            cmd.Parameters.Add(new SqlParameter("@PatientName", FirstName));
            cmd.Parameters.Add(new SqlParameter("@PhoneNumber", PhoneNumber));
            cmd.Parameters.Add(new SqlParameter("@BarCode", Barcode));
            return ExecuteDataTable(cmd);
        }
        public DataTable LN_VistDetailsForBarcodePrint()
        {
            SetDataConnection(Location);
            cmd = new SqlCommand();
            cmd.CommandText = "LN_VistDetailsForBarcodeRePrint";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@PatientType", PatientType));
            cmd.Parameters.Add(new SqlParameter("@HospNo", HospitalNo));
            cmd.Parameters.Add(new SqlParameter("@VisitNo", VisitId));
            cmd.Parameters.Add(new SqlParameter("@VisitDate", VisitDate));
            cmd.Parameters.Add(new SqlParameter("@PatientName", FirstName));
            cmd.Parameters.Add(new SqlParameter("@PhoneNumber", PhoneNumber));
            cmd.Parameters.Add(new SqlParameter("@BarCode", Barcode));
            return ExecuteDataTable(cmd);
        }
        public DataTable LN_WorkOverdueReport()
        {
            SetDataConnection(Location);
            cmd = new SqlCommand();
            cmd.CommandText = "LN_WorkOverdueReport";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@FromDate", FromDate));
            cmd.Parameters.Add(new SqlParameter("@ToDate", ToDate));
            cmd.Parameters.Add(new SqlParameter("@SubdeptId", SubDeptId));
            cmd.Parameters.Add(new SqlParameter("@PatientType", PatientType));
            cmd.Parameters.Add(new SqlParameter("@ServiceId", ServiceId));
            return ExecuteDataTable(cmd);
        }
        public DataTable selectOutsideLabDetails()
        {
            cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "LN_OutsideLabDetails";
            return ExecuteDataTable(cmd);
        }

        public DataTable LN_LabRackSlotDetails()
        {
            SetDataConnection(Location);
            cmd = new SqlCommand();
            cmd.CommandText = "LN_LabRackSlotDetails";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@Flag", Flag));
            cmd.Parameters.Add(new SqlParameter("@SlotId", SlotId));
            cmd.Parameters.Add(new SqlParameter("@Slot", Slot));
            cmd.Parameters.Add(new SqlParameter("@BarCode", BarCode));
            cmd.Parameters.Add(new SqlParameter("@SavedBy", SavedBy));
            cmd.Parameters.Add(new SqlParameter("@LabRackSlotId", LabRackSlotId));
            return ExecuteDataTable(cmd);
        }

        public DataTable LN_LabApprovedServiceDetails()
        {
            SetDataConnection(Location);
            cmd = new SqlCommand();
            cmd.CommandText = "LN_LabApprovedServiceDetails";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@Flag", Flag));
            cmd.Parameters.Add(new SqlParameter("@LabId", LabId));
            cmd.Parameters.Add(new SqlParameter("@PatientType", PatientType));
            cmd.Parameters.Add(new SqlParameter("@BarCode", BarCode));
            cmd.Parameters.Add(new SqlParameter("@HospNo", HospNo));
            return ExecuteDataTable(cmd);
        }
        
        public DataSet LN_LabApprovedServiceDetail()
        {
            SetDataConnection(Location);
            cmd = new SqlCommand();
            cmd.CommandText = "LN_LabApprovedServiceDetails";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@Flag", Flag));
            cmd.Parameters.Add(new SqlParameter("@LabId", LabId));
            cmd.Parameters.Add(new SqlParameter("@PatientType", PatientType));
            cmd.Parameters.Add(new SqlParameter("@BarCode", BarCode));
            return ExecuteDataset(cmd);
        }

        public DataTable LN_LabRejectedServiceDetails()
        {
            SetDataConnection(Location);
            cmd = new SqlCommand();
            cmd.CommandText = "LN_LabRejectedServiceDetails";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@Flag", Flag));
            cmd.Parameters.Add(new SqlParameter("@VisitId", VisitId));
            cmd.Parameters.Add(new SqlParameter("@PvrID", PvrId));
            cmd.Parameters.Add(new SqlParameter("@ServiceID", ServiceId));
            cmd.Parameters.Add(new SqlParameter("@PatientType", PatientType));
            cmd.Parameters.Add(new SqlParameter("@SavedBy", SavedBy));
            cmd.Parameters.Add(new SqlParameter("@Remark", Remark));
            cmd.Parameters.Add(new SqlParameter("@Status", Status));
            return ExecuteDataTable(cmd);
        }

        public DataTable LN_LabServiceReportDetails_New()
        {
            SetDataConnection(Location);
            cmd = new SqlCommand();
            cmd.CommandText = "LN_LabServiceReportDetails_New";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@Flag", Flag));
            cmd.Parameters.Add(new SqlParameter("@FromDate", FromDate));
            cmd.Parameters.Add(new SqlParameter("@ToDate", ToDate));
            cmd.Parameters.Add(new SqlParameter("@HospNo", HospNo));
            cmd.Parameters.Add(new SqlParameter("@PatientType", PatientType));
            cmd.Parameters.Add(new SqlParameter("@Status", Status));
            return ExecuteDataTable(cmd);
        }
        #endregion
        

        #region LDMPart

        public bool LDM_SaveLabServices()
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "LDM_LabServices_Save";
                cmd.Parameters.AddWithValue("@RequestId", RequestId);
                cmd.Parameters.AddWithValue("@PatientNo", HospitalNo);
                cmd.Parameters.AddWithValue("@VisitNo", VisitId);
                cmd.Parameters.AddWithValue("@FirstName", FirstName);
                cmd.Parameters.AddWithValue("@MiddleName", "");
                cmd.Parameters.AddWithValue("@LastName", "");
                cmd.Parameters.AddWithValue("@DOB", DOB);
                cmd.Parameters.AddWithValue("@Gender", Gender);
                //cmd.Parameters.AddWithValue("@DtLabService", dtServices);
                cmd.Parameters.AddWithValue("@ServiceId", ServiceId);
                cmd.Parameters.AddWithValue("@VisitType", PatientType);
                cmd.Parameters.AddWithValue("@Location", Location);
                cmd.Parameters.Add("@Return", SqlDbType.BigInt).Direction = ParameterDirection.Output;
                cmd.Parameters["@Return"].Value = 0;
                if (Transaction == null)
                {
                    if (Convert.ToInt32(ExecuteNonQuery(cmd)) > 0)
                    {
                        return true;
                    }
                }
                else
                {
                    ExecuteNonQuery(cmd, Transaction);
                    if (Convert.ToInt32(cmd.Parameters["@Return"].Value) > -1)
                    {
                        return true;
                    }
                }
            }
            catch
            {
            }
            return false;
        }
        public DataRow LDM_GetLabTestStatus()
        {
            cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "LDM_LabTestStatus";
            cmd.Parameters.AddWithValue("@RequestId", RequestId);
            cmd.Parameters.AddWithValue("@ServiceCode", ServiceId);
            return ExecuteDataTable(cmd).Rows[0];
        }
        public DataTable LDM_GetLabTestResult()
        {
            cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "LDM_GetLabTestResult";
            cmd.Parameters.AddWithValue("@RequestId", RequestId);
            cmd.Parameters.AddWithValue("@ServiceCode", ServiceId);
            cmd.Parameters.AddWithValue("@IsNoDescriptive", IsNoDescriptive);
            return ExecuteDataTable(cmd);
        }

        public bool LDM_ResultReceived()
        {
            cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "LDM_LabResultReceive";
            cmd.Parameters.AddWithValue("@RequestId", RequestId);
            cmd.Parameters.AddWithValue("@ServiceCode", ServiceId);
            if (ExecuteNonQuery(cmd, Transaction) > 0)
            {
                return true;
            }
            return false;
        }
        public DataTable LDM_GetAllResult()
        {
            cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "LDM_GetAllTestResult";
            cmd.Parameters.AddWithValue("@RequestId", RequestId);
            cmd.Parameters.AddWithValue("@ServiceCode", ServiceId);
            return ExecuteDataTable(cmd);
        }
    
        public DataTable LDM_GetRequestDetails()
        {
            cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "LDM_GetRequestDetails";
            cmd.Parameters.AddWithValue("@Barcode", Barcode);
            cmd.Parameters.AddWithValue("@RequestId", RequestId);
            return ExecuteDataTable(cmd);
        }

        /*COMMENTED BY: SUBIL | COMMENTED ON : 21-3-2013
         * CAN REMOVE SP: LDM_GetSampleReceive,LDM_SaveSampleReceive
         * CAN REMOVE TABLE: LDM_SampleReceive
         * 
        public bool LDM_SaveSampleReceive()
        {
            cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "LDM_SaveSampleReceive";
            cmd.Parameters.AddWithValue("@Username", UserId);
            cmd.Parameters.AddWithValue("@Barcode", Barcode);
            if (ExecuteNonQuery(cmd) > 0)
            {
                return true;
            }
            return false;
        }

        public DataRow LDM_GetSampleReceive()
        {
            cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "LDM_GetSampleReceive";
            cmd.Parameters.AddWithValue("@RequestId", RequestId);
            cmd.Parameters.AddWithValue("@ServiceCode", ServiceId);
            DataTable dt = ExecuteDataTable(cmd);
            if (dt.Rows.Count > 0)
            {
                return dt.Rows[0];
            }
            return null;
        }
        */
        public DataRow LDM_GetResultDetails()
        {
            cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "LDM_GetResultDetails";
            cmd.Parameters.AddWithValue("@RequestId", RequestId);
            cmd.Parameters.AddWithValue("@ServiceCode", ServiceId);
            DataTable dt = ExecuteDataTable(cmd);
            if (dt.Rows.Count > 0)
            {
                return dt.Rows[0];
            }
            return null;
        }

        public DataTable LDM_GetBarcodeData()
        {
            cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "LDM_GetTestDetails";
            cmd.Parameters.AddWithValue("@Barcode", Barcode);
            return ExecuteDataTable(cmd);
        }
        #endregion

        #region HIsto Cyto
        
        public bool SaveHistopathResult()
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandText = "LN_SaveHistopathResult";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@RequestId", RequestId);
                cmd.Parameters.AddWithValue("@ServiceId", ServiceId);
                cmd.Parameters.AddWithValue("@PatentType", PatientType);
                cmd.Parameters.AddWithValue("@HospNo", HospitalNo);
                cmd.Parameters.AddWithValue("@NatofSpec", NatofSpec);
                cmd.Parameters.AddWithValue("@DateofProc", DateofProc);
                cmd.Parameters.AddWithValue("@DateofRcpt", DateofRcpt);
                cmd.Parameters.AddWithValue("@Fixative", Fixative);
                cmd.Parameters.AddWithValue("@Summary", Summary);
                cmd.Parameters.AddWithValue("@GrossExam", GrossExam);
                cmd.Parameters.AddWithValue("@MicroExam", MicroScopic);
                cmd.Parameters.AddWithValue("@Diagnosis", Diagnosis);
                cmd.Parameters.AddWithValue("@Comments", Comments);
                cmd.Parameters.AddWithValue("@Pathologist", DoctorId);
                cmd.Parameters.AddWithValue("@UserId", UserId);
                cmd.Parameters.AddWithValue("@AccNo", AccNo);
                if (Transaction == null)
                {
                    if (ExecuteNonQuery(cmd) > 0)
                    {
                        return true;
                    }
                }
                else
                {
                    if (ExecuteNonQuery(cmd, Transaction) > 0)
                    {
                        return true;
                    }
                }
            }
            catch
            {
            }
            return false;

        }
        public bool SaveCytopathResult()
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandText = "[LN_SaveCytopathResult]";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@RequestId", RequestId);
                cmd.Parameters.AddWithValue("@ServiceId", ServiceId);
                cmd.Parameters.AddWithValue("@PatentType", PatientType);
                cmd.Parameters.AddWithValue("@HospNo", HospitalNo);
                cmd.Parameters.AddWithValue("@NatofSpec", NatofSpec);
                cmd.Parameters.AddWithValue("@DateofProc", DateofProc);
                cmd.Parameters.AddWithValue("@DateofRcpt", DateofRcpt);
                cmd.Parameters.AddWithValue("@Fixative", Fixative);
                cmd.Parameters.AddWithValue("@Specimen", Specimen);
                cmd.Parameters.AddWithValue("@PrevCyto", PrevCyto);
                cmd.Parameters.AddWithValue("@Summary", Summary);
                cmd.Parameters.AddWithValue("@Diagnosis", Diagnosis);
                cmd.Parameters.AddWithValue("@GrossExam", GrossExam);
                cmd.Parameters.AddWithValue("@GrossExam1", GrossExam1);
                cmd.Parameters.AddWithValue("@GrossExam2", GrossExam2);
                cmd.Parameters.AddWithValue("@GrossExam3", GrossExam3);
                cmd.Parameters.AddWithValue("@Slides", Slides);
                cmd.Parameters.AddWithValue("@Slides1", Slides1);
                cmd.Parameters.AddWithValue("@MicroScopic", MicroScopic);
                cmd.Parameters.AddWithValue("@Interpret", Interpret);
                cmd.Parameters.AddWithValue("@Pathologist", DoctorId);
                cmd.Parameters.AddWithValue("@Comments", Comments);
                cmd.Parameters.AddWithValue("@UserId", UserId);
                cmd.Parameters.AddWithValue("@AccNo", AccNo);
                if (Transaction == null)
                {
                    if (ExecuteNonQuery(cmd) > 0)
                    {
                        return true;
                    }
                }
                else
                {
                    if (ExecuteNonQuery(cmd, Transaction) > 0)
                    {
                        return true;
                    }
                }
            }
            catch
            {
            }
            return false;

        }
        public DataTable GetHistopathResult()
        {
            cmd = new SqlCommand();
            cmd.CommandText = "[LN_GetHistopathResult]";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@RequestId", RequestId);
            cmd.Parameters.AddWithValue("@ServiceId", ServiceId);
            return ExecuteDataTable(cmd);

        }
        public DataTable GetCytopathResult()
        {
            cmd = new SqlCommand();
            cmd.CommandText = "[LN_GetCytopathResult]";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@RequestId", RequestId);
            cmd.Parameters.AddWithValue("@ServiceId", ServiceId);
            return ExecuteDataTable(cmd);

        }
        public long SaveUploadedImage()
        {
            long ImageKey = 0;
            try
            {
                cmd = new SqlCommand();
                cmd.CommandText = "LN_SaveUploadedImage";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@RequestId", RequestId);
                cmd.Parameters.AddWithValue("@Result", Image);
                cmd.Parameters.AddWithValue("@FileName", FileName);
                cmd.Parameters.AddWithValue("@FileSize", FileSize);
                cmd.Parameters.AddWithValue("@ContentType", ContentType);
                cmd.Parameters.AddWithValue("@ServiceId", ServiceId);
                cmd.Parameters.AddWithValue("@CabriImageKey", CabriImageKey);
                cmd.Parameters.Add("@FileKey", SqlDbType.BigInt).Direction = ParameterDirection.Output;
                cmd.Parameters["@FileKey"].Value = 0;
                if (ExecuteNonQuery(cmd, Transaction) > 0)
                {
                    if (cmd.Parameters["@FileKey"].Value != DBNull.Value)
                        ImageKey = Convert.ToInt32(cmd.Parameters["@FileKey"].Value);

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                cmd.Dispose();
            }
            return ImageKey;
        }
        public DataTable GetAttachedFiles()
        {
            cmd = new SqlCommand();
            cmd.CommandText = "LN_GetAttachedFiles";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@RequestId", RequestId);
            cmd.Parameters.AddWithValue("@ServiceId", ServiceId);
            cmd.Parameters.AddWithValue("@ImageId", ImageId);
            return ExecuteDataTable(cmd);
        }
        #endregion

        #region PDF Files
        public DataTable GetLabResultPDFFiles()
        {
            DataTable dt=new DataTable();

            try
            {
                cmd = new SqlCommand();
                cmd.CommandText = "Ln_GetLabResultPDFFiles";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PatientType", PatientType);
                cmd.Parameters.AddWithValue("@VisitId", VisitId);
                cmd.Parameters.AddWithValue("@LabId", LabId);
                dt = ExecuteDataTable(cmd);
            }
            catch
            { }
            return dt;
        }
        #endregion

        #region SharjahInvoice
        // created on 25-Dec-2013
        //
        //public long SharjahSampleLabInvoice()
        //{
        //    long ReturnKey = 0;
        //    try
        //    {
        //        cmd = new SqlCommand();
        //        cmd.CommandText = "LN_SharjahSampleLabInvoice";
        //        cmd.CommandType = CommandType.StoredProcedure;
        //        cmd.Parameters.AddWithValue("@Pname", FirstName);
        //        cmd.Parameters.AddWithValue("@pvrno", VisitId);
        //        cmd.Parameters.AddWithValue("@hospno", HospitalNo);
        //        cmd.Parameters.AddWithValue("@VoucherType", VoucherType);
        //        cmd.Parameters.AddWithValue("@VoucherNo", VoucherNo);
        //        cmd.Parameters.AddWithValue("@DtLabService", dtServices);

        //        cmd.Parameters.Add("@Return", SqlDbType.BigInt).Direction = ParameterDirection.Output;
        //        cmd.Parameters["@Return"].Value = 0;
        //        if (ExecuteNonQuery(cmd, Transaction) > 0)
        //        {
        //            if (cmd.Parameters["@Return"].Value != DBNull.Value)
        //                ReturnKey = Convert.ToInt32(cmd.Parameters["@Return"].Value);

        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //    finally
        //    {
        //        cmd.Dispose();
        //    }
        //    return ReturnKey;
        //}

        #endregion

        #region cabri

        public long InsertPatientDetailsCabri()
        {
            long iret = 0;
            try
            {
                cmd = new SqlCommand();
                cmd.CommandText = "[DBP_IU_PATIENTSREGISTRATION]";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@FileNo", FileNo));
                cmd.Parameters.Add(new SqlParameter("@ReferralId", ReffferalId));
                cmd.Parameters.Add(new SqlParameter("@HISHospNo", HospNo));
                cmd.Parameters.Add(new SqlParameter("@FirstName", FirstName));
                cmd.Parameters.Add(new SqlParameter("@MiddleName", MiddleName));
                cmd.Parameters.Add(new SqlParameter("@LastName", LastName));
                cmd.Parameters.Add(new SqlParameter("@Gender", sex));
                cmd.Parameters.Add(new SqlParameter("@DOB", cabDOB));
                cmd.Parameters.Add(new SqlParameter("@EmailId", EmailId));
                cmd.Parameters.Add(new SqlParameter("@TelephoneNo", PhoneNumber));
                cmd.Parameters.Add(new SqlParameter("@MobileNo", Mobile));
                cmd.Parameters.Add(new SqlParameter("@NationId", NationId));
                cmd.Parameters.Add(new SqlParameter("@EmiratesId", EmiratesId));
                cmd.Parameters.Add(new SqlParameter("@CreatedBy", CreatedBy));
                cmd.Parameters.Add(new SqlParameter("@IRET", 0));
                cmd.Parameters["@IRET"].Direction = ParameterDirection.Output;
                int i = ExecuteNonQuery(cmd, Transaction);
                //int i = ExecuteNonQuery(cmd);
                if (cmd.Parameters["@IRET"].Value != DBNull.Value)
                {
                    iret = long.Parse(cmd.Parameters["@IRET"].Value.ToString());
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                cmd.Dispose();
            }

            return iret;
        }

        public Int64 SaveTestRequest()
        {
            cmd = new SqlCommand();
            cmd.CommandText = "sp_SaveFindTestRequestHIS";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@FileNo", FileNo));
            cmd.Parameters.Add(new SqlParameter("@ReqDoctor", DocName));
            cmd.Parameters.Add(new SqlParameter("@UserId", CreatedBy));
            cmd.Parameters.Add(new SqlParameter("@ReferralId", ReffferalId));
            cmd.Parameters.Add(new SqlParameter("@HISVisitNo", VisitId));
            cmd.Parameters.Add(new SqlParameter("@HISVisitType", PatientType));
            cmd.Parameters.Add(new SqlParameter("@RetVal", RequestId));
            cmd.Parameters["@RetVal"].Direction = ParameterDirection.Output;
            try
            {
                ExecuteNonQuery(cmd, Transaction);
                return Convert.ToInt64(cmd.Parameters["@RetVal"].Value);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return 0;
        }

        public DataTable LN_SaveHisTestServices(ref int RetVal)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandTimeout = 0;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "sp_SaveTestRequestDetailsClientDirectly";
                cmd.Parameters.AddWithValue("@FileNo", FileNo);

                cmd.Parameters.AddWithValue("@ReqDoctor", DocName);
                cmd.Parameters.Add(new SqlParameter("@HISVisitNo", VisitId));
                cmd.Parameters.Add(new SqlParameter("@HISVisitType", PatientType));
                cmd.Parameters.AddWithValue("@DtLabService", dtServices);
                cmd.Parameters.AddWithValue("@CreatedBy", CreatedBy);
                cmd.Parameters.AddWithValue("@CounterNo", CounterNo);
                SqlParameter ReqId = new SqlParameter("@RID",0);
                ReqId.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(ReqId);
                DataTable dtDet = ExecuteDataTable(cmd,Transaction);
                RetVal = Convert.ToInt32(ReqId.Value);
                return dtDet;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                cmd.Dispose();
            }
        }


        public DataTable GetRequestedTestFullDetails()
        {

            cmd = new SqlCommand();
            try
            {
                cmd.CommandText = "[DBP_SEL_REQUEST_DETAILS]";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@flag", Flag);
                cmd.Parameters.AddWithValue("@RequestId", RequestId);
                return ExecuteDataTable(cmd);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                cmd.Dispose();
            }
            

        }

        public DataTable GetRequestedTestFullExtDetails()
        {
            cmd = new SqlCommand();
            try
            {
                cmd.CommandText = "[DBP_SEL_REQUEST_DETAILS]";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@flag", Flag);
                cmd.Parameters.AddWithValue("@RequestId", RequestId);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                cmd.Dispose();
            }
            return ExecuteDataTable(cmd);
        }

        public DataTable GetRequestedTestApprovalDetails()
        {

            cmd = new SqlCommand();
            try
            {
                cmd.CommandText = "[DBP_SEL_REQUEST_DETAILS]";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@flag", Flag);
                cmd.Parameters.AddWithValue("@RequestDetId", RequestDetIds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                cmd.Dispose();
            }
            return ExecuteDataTable(cmd);

        }

        public int SaveInvoice()
        {
            cmd = new SqlCommand();
            cmd.CommandText = "M_DBP_IU_INVOICE";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@flag", Flag);
            cmd.Parameters.AddWithValue("@GrossAmount", GrossAmount);
            cmd.Parameters.AddWithValue("@Discount", Discount);
            cmd.Parameters.AddWithValue("@CopayAmt", CopayAmount);
            cmd.Parameters.AddWithValue("@FixedAmt", FixedAmount);
            cmd.Parameters.AddWithValue("@NetAmount", NetAmount);
            cmd.Parameters.AddWithValue("@AccountClose", AccountClose);
            cmd.Parameters.AddWithValue("@ReferralId", ReffferalId);
            cmd.Parameters.AddWithValue("@ChequeNo", ChequeNo);
            cmd.Parameters.AddWithValue("@Remarks", Remarks);
            cmd.Parameters.AddWithValue("@CounterNo", CounterNo);
            cmd.Parameters.AddWithValue("@CreatedBy", CreatedBy);
            cmd.Parameters.AddWithValue("@RequestId", RequestId);
            cmd.Parameters.AddWithValue("@RequestDetId", RequestDetIds);
            SqlParameter val = cmd.Parameters.Add("@returnValue", SqlDbType.BigInt);
            val.Direction = ParameterDirection.ReturnValue;
            ExecuteNonQuery(cmd,Transaction);
            return Convert.ToInt32(val.Value);
        }

        public bool LN_SaveApprovedServices()
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "LN_ServiceReqApprove_SAVE";
                cmd.Parameters.Add(new SqlParameter("@RequestDetId", RequestsetId));
                cmd.Parameters.Add(new SqlParameter("@LabId", LabId));
                cmd.Parameters.Add(new SqlParameter("@UserId", UserId));
                cmd.Parameters.Add("@RetId", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters["@RetId"].Value = 0;
                //ExecuteNonQuery(cmd, Transaction);
                ExecuteNonQuery(cmd);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            if (Convert.ToInt32(cmd.Parameters["@RetId"].Value) > 0)
            {
                return true;
            }
            return false;
        }

        public DataTable GetJobList(string sampleStatus)
        {
            cmd = new SqlCommand();
            try
            {
                cmd.CommandText = "[DBP_GET_APPROVED_SERVICE_TAT]";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@FromDateTime", FromDate);
                cmd.Parameters.AddWithValue("@ToDateTime", ToDate);
                cmd.Parameters.AddWithValue("@SampleStatus", sampleStatus);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                cmd.Dispose();
            }
            return ExecuteDataTable(cmd);
        }

        public DataTable LN_GetLabRequestBarcode()
        {
          
            cmd = new SqlCommand();
             try
            {
                cmd.CommandText = "LN_GetLabRequestBarcode";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@PType", PatientType));
            cmd.Parameters.Add(new SqlParameter("@LabID", LabId));
           
            return ExecuteDataTable(cmd);
            }
             catch (Exception ex)
             {
                 throw ex;
             }
             finally
             {
                 cmd.Dispose();
             }
        }
        #endregion

        #region "Blood Bank"
        public DataTable BBank_GetservicesforLab()
        {
            SetDataConnection(Location);
            cmd = new SqlCommand();
            cmd.CommandText = "BBank_GetservicesforLab";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@HospNo", HospitalNo));
            cmd.Parameters.Add(new SqlParameter("@VisitID", VisitId));
            cmd.Parameters.Add(new SqlParameter("@PatType", PatientType));
            cmd.Parameters.Add(new SqlParameter("@Flag", Flag));
            if (VisitDate == "")
                cmd.Parameters.Add(new SqlParameter("@VisitDate", DBNull.Value));
            else
                cmd.Parameters.Add(new SqlParameter("@VisitDate", VisitDate));


            return ExecuteDataTable(cmd);
        }
        public int BBank_LabtoDoctorIntimation()
        {
            int retval = 0;
            SetDataConnection(Location);
            cmd = new SqlCommand();
            cmd.CommandText = "BBank_LabtoDoctorIntimation";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@VisitId", VisitId));
            cmd.Parameters.Add(new SqlParameter("@PVRId", PvrId));
            cmd.Parameters.Add(new SqlParameter("@ServiceId", ServiceId));
            cmd.Parameters.Add(new SqlParameter("@IsAvail", Flag));
            cmd.Parameters.Add(new SqlParameter("@Remarks", Remarks));
            cmd.Parameters.Add(new SqlParameter("@UserName", UserId));
            cmd.Parameters.Add(new SqlParameter("@BBankReqDtlId", BBankReqDetailId));
            SqlParameter val = cmd.Parameters.Add("@Retval", SqlDbType.Int);
            val.Direction = ParameterDirection.Output;
            ExecuteNonQuery(cmd);

            if (val.Value != DBNull.Value)
                retval = Convert.ToInt32(val.Value);
            else
                retval = 0;
            return retval;
        }
        public DataTable BBank_GetLabWorkListReport()
        {
            DataTable dt = new DataTable();
            try
            {
                SetDataConnection(Location);
                cmd = new SqlCommand();
                cmd.CommandText = "BBank_GetLabWorkListReport";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@SelDate", FromDate));
                dt = ExecuteDataTable(cmd);
            }
            catch (System.Exception ex)
            {
            }
            return dt;
        }
        public DataTable GetBloodGroups()
        {
            DataTable Dt = new DataTable();
            try
            {
                SetDataConnection(Location);
                cmd = new SqlCommand();
                cmd.CommandText = "BBANK_GetBloodGroups";
                cmd.CommandType = CommandType.StoredProcedure;
                Dt = ExecuteDataTable(cmd);
            }
            catch (System.Exception ex)
            {
            }
            return Dt;
        }

        public DataTable GetPVRDetails()
        {
            DataTable Dt = new DataTable(); ;
            try
            {
                SetDataConnection(Location);
                cmd = new SqlCommand();
                cmd.CommandText = "BBANK_PVRDETAILS";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@pvrid", PvrId));
                Dt = ExecuteDataTable(cmd);
            }
            catch (System.Exception ex)
            {
            }
            return Dt;
        }

        public DataTable GetBloodStock()
        {
            DataTable Dt = new DataTable(); ;
            try
            {
                SetDataConnection(Location);
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "BBANK_GETSTOCKBLOODISSUE";
                cmd.Parameters.Add(new SqlParameter("@serviceid", ServiceId));
                Dt = ExecuteDataTable(cmd);
            }
            catch (System.Exception ex)
            {
            }
            return Dt;
        }



        public double GetBBankServiceAmount()
        {
            double ServiceAmt = 0;
            try
            {
                SetDataConnection(Location);
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "BBANK_SERVICEAMOUNT";
                cmd.Parameters.Add(new SqlParameter("@serviceid", ServiceId));
                DataTable Dt = ExecuteDataTable(cmd);
                if (Dt != null && Dt.Rows.Count > 0)
                    ServiceAmt = Convert.ToDouble(Convert.ToString(Dt.Rows[0]["amt"]));
            }
            catch (System.Exception ex)
            {
                ServiceAmt = 0;
            }
            return ServiceAmt;
        }
        public DataTable BBank_GetStockStatus()
        {
            DataTable Dt = new DataTable(); ;
            try
            {
                SetDataConnection(Location);
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "BBank_GetStockStatus";
                cmd.Parameters.Add(new SqlParameter("@serviceid", ServiceId));
                Dt = ExecuteDataTable(cmd);
            }
            catch (System.Exception ex)
            {
            }
            return Dt;
        }
        public DataTable BBANK_SERVICEDISPLAY()
        {
            DataTable Dt = new DataTable(); ;
            try
            {
                SetDataConnection(Location);
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "BBANK_SERVICEDISPLAY";
                cmd.Parameters.Add(new SqlParameter("@flag", 1));
                cmd.Parameters.Add(new SqlParameter("@serviceid", ServiceId));
                Dt = ExecuteDataTable(cmd);
            }
            catch (System.Exception ex)
            {
            }
            return Dt;
        }
        public DataSet BBank_GetApprovedLabServices()
        {
            SetDataConnection(Location);
            cmd = new SqlCommand();
            cmd.CommandText = "BBank_ServicesToReceivewithLabID";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@VisitID", VisitId));//visitid=labid
            cmd.Parameters.Add(new SqlParameter("@PatType", PatientType));
            return ExecuteDataset(cmd);
        }
        public DataTable BBank_GetPendingLabServices()
        {
            SetDataConnection(Location);
            cmd = new SqlCommand();
            cmd.CommandText = "BBank_ServicesToApprove_SELECT";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@VisitID", VisitId));
            cmd.Parameters.Add(new SqlParameter("@PatType", PatientType));
            cmd.Parameters.Add(new SqlParameter("@Flag", Flag));
            return ExecuteDataTable(cmd);
        }
        public DataTable BBank_GetServiceReqStatus()
        {
            DataTable Dt = new DataTable();
            SetDataConnection(Location);
            cmd = new SqlCommand();
            cmd.CommandText = "BBank_GetServiceReqStatus";
            cmd.Parameters.Add(new SqlParameter("@HospNo", HospitalNo));
            cmd.Parameters.Add(new SqlParameter("@IpNo", IPNo));
            cmd.Parameters.Add(new SqlParameter("@ServiceId", ServiceId));
            cmd.CommandType = CommandType.StoredProcedure;
            return ExecuteDataTable(cmd);
        }

        public int BBank_CancelServiceRequest()
        {
            int retval = 0;
            SetDataConnection(Location);
            cmd = new SqlCommand();
            cmd.CommandText = "BBank_GetServiceReqStatus";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@HospNo", HospitalNo));
            cmd.Parameters.Add(new SqlParameter("@PvrId", PvrId));
            cmd.Parameters.Add(new SqlParameter("@ServiceId", ServiceId));
            SqlParameter val = cmd.Parameters.Add("@Retval", SqlDbType.Int);
            val.Direction = ParameterDirection.Output;
            ExecuteNonQuery(cmd);

            if (val.Value != DBNull.Value)
                retval = Convert.ToInt32(val.Value);
            else
                retval = 0;

            return retval;
        }

        public DataTable GetBBankCancelDetails()
        {
            DataTable Dt = new DataTable();
            try
            {
                SetDataConnection(Location);
                cmd = new SqlCommand();
                cmd.CommandText = "BBank_GetPendingServicesToCancel";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@HospNo", HospitalNo));
                cmd.Parameters.Add(new SqlParameter("@IpNo", IPNo));
                cmd.Parameters.Add(new SqlParameter("@Flag", Flag));
                if (BBankReqDetailId > 0)
                    cmd.Parameters.Add(new SqlParameter("@ReqDtlId", BBankReqDetailId));
                if (ServiceId > 0)
                    cmd.Parameters.Add(new SqlParameter("@ServiceId", ServiceId));

                Dt = ExecuteDataTable(cmd);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Dt;
        }
        public Int64 BBank_RequestCancel()
        {
            Int64 retval = 0;
            try
            {
                SetDataConnection(Location);
                cmd = new SqlCommand();
                cmd.CommandText = "BBank_RequestCancel";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@ReqDtlId", BBankReqDetailId));
                cmd.Parameters.Add(new SqlParameter("@HospNo", HospitalNo));
                cmd.Parameters.Add(new SqlParameter("@IPNo", IPNo));
                cmd.Parameters.Add(new SqlParameter("@PvrId", PvrId));
                cmd.Parameters.Add(new SqlParameter("@ServiceId", ServiceId));
                cmd.Parameters.Add(new SqlParameter("@IsConfirmed", IsConfirmed));
                cmd.Parameters.Add(new SqlParameter("@UserId", UserId));
                cmd.Parameters.Add(new SqlParameter("@Reason", Remarks));
                cmd.Parameters.Add(new SqlParameter("@CancelType", Flag));
                if (IsActive == false)
                    cmd.Parameters.Add(new SqlParameter("@Isdeleted", 1));
                SqlParameter val = cmd.Parameters.Add("@Retval", SqlDbType.BigInt);
                val.Direction = ParameterDirection.Output;
                ExecuteNonQuery(cmd);

                if (val.Value != DBNull.Value)
                    retval = Convert.ToInt64(val.Value);
                else
                    retval = 0;

            }
            catch (System.Exception ex)
            {
                throw ex;
            }
            return retval;
        }
        public bool BBank_SaveApproveServices()
        {
            try
            {
                SetDataConnection(Location);
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "BBank_ServiceReqApprove_SAVE";
                cmd.Parameters.AddWithValue("@visitID", VisitId);
                cmd.Parameters.AddWithValue("@VisitType", PatientType);
                cmd.Parameters.AddWithValue("@Apptime", ApptTime);
                cmd.Parameters.AddWithValue("@UserId", UserId);
                cmd.Parameters.AddWithValue("@LabID", LabId);
                cmd.Parameters.AddWithValue("@DtLabService", dtServices);
                cmd.Parameters.AddWithValue("@DtBBank", dtBBank);
                cmd.Parameters.AddWithValue("@Barcode", Barcode);
                cmd.Parameters.Add("@RID", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters["@RID"].Value = 0;
                ExecuteNonQuery(cmd, Transaction);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            if (Convert.ToInt32(cmd.Parameters["@RID"].Value) > 0)
            {
                return true;
            }
            return false;
        }


        public bool BBank_UpdateSampleReceive()
        {

            SetDataConnection(Location);
            cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "BBank_UpdateSampleReceive";
            cmd.Parameters.Add(new SqlParameter("@PatientType", PatientType));
            cmd.Parameters.Add(new SqlParameter("@Barcode", Barcode));
            cmd.Parameters.Add(new SqlParameter("@UserId", UserId));
            cmd.Parameters.AddWithValue("@DtLabService", dtServices);
            cmd.Parameters.Add("@RID", SqlDbType.Int).Direction = ParameterDirection.Output;
            cmd.Parameters["@RID"].Value = 0;
            ExecuteNonQuery(cmd, Transaction);

            if (Convert.ToInt32(cmd.Parameters["@RID"].Value) > 0)
            {
                return true;
            }
            return false;
        }
        public int BBank_ValidateBarcodeGeneration()
        {
            int retval = 0;
            try
            {
                SetDataConnection(Location);
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "BBank_ValidateBarcodeGeneration";
                cmd.Parameters.Add(new SqlParameter("@IPNo", IPNo));
                SqlParameter val = cmd.Parameters.Add("@RetVal", SqlDbType.BigInt);
                val.Direction = ParameterDirection.Output;
                ExecuteNonQuery(cmd);

                if (val.Value != DBNull.Value)
                    retval = Convert.ToInt32(val.Value);
                else
                    retval = 0;
            }
            catch (System.Exception ex)
            {
                throw ex;
            }
            return retval;
        }
        public DataTable BBank_GetRequestswithoutBGroup()
        {
            DataTable Dt = new DataTable();
            try
            {
                SetDataConnection(Location);
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "BBank_GetRequestswithoutBGroup";
                cmd.Parameters.Add(new SqlParameter("@ReqDtlId", BBankReqDetailId));
                Dt = ExecuteDataTable(cmd);
            }
            catch (System.Exception ex)
            {
                throw ex;
            }
            return Dt;
        }

        public DataTable BBank_GetDetailsForCrossMatchUpdate()
        {
            DataTable Dt = new DataTable();
            try
            {
                SetDataConnection(Location);
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "BBank_GetDetailsForCrossMatchUpdate";
                cmd.Parameters.Add(new SqlParameter("@ReqDtlId", BBankReqDetailId));
                Dt = ExecuteDataTable(cmd);
            }
            catch (System.Exception ex)
            {
                throw ex;
            }
            return Dt;
        }
        public int BBank_UpdateRequestwithBGroup()
        {
            int retval = 0;
            try
            {
                SetDataConnection(Location);
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "BBank_UpdateRequestwithBGroup";
                cmd.Parameters.Add(new SqlParameter("@ReqDtlId", BBankReqDetailId));
                cmd.Parameters.Add(new SqlParameter("@BGroupId", BGroupId));
                cmd.Parameters.Add(new SqlParameter("@UserId", UserId));
                SqlParameter val = cmd.Parameters.Add("@RetVal", SqlDbType.BigInt);
                val.Direction = ParameterDirection.Output;
                ExecuteNonQuery(cmd);

                if (val.Value != DBNull.Value)
                    retval = Convert.ToInt32(val.Value);
                else
                    retval = 0;
            }
            catch (System.Exception ex)
            {
                throw ex;
            }
            return retval;
        }
        public int BBank_UpdateCrossmatchStatus()
        {
            int retval = 0;
            try
            {
                SetDataConnection(Location);
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "BBank_UpdateCrossMatchStatus";
                cmd.Parameters.Add(new SqlParameter("@ReqDtlId", BBankReqDetailId));
                cmd.Parameters.Add(new SqlParameter("@CrossMatchReq", IsCrossMatchReq));
                cmd.Parameters.Add(new SqlParameter("@Remarks", Remarks));
                cmd.Parameters.Add(new SqlParameter("@UserId", UserId));
                SqlParameter val = cmd.Parameters.Add("@RetVal", SqlDbType.BigInt);
                val.Direction = ParameterDirection.Output;
                ExecuteNonQuery(cmd);

                if (val.Value != DBNull.Value)
                    retval = Convert.ToInt32(val.Value);
                else
                    retval = 0;
            }
            catch (System.Exception ex)
            {
                throw ex;
            }
            return retval;
        }

        public DataTable GetLabIntimationReport()
        {
            SetDataConnection(Location);
            cmd = new SqlCommand();
            cmd.CommandText = "BBank_GetLabIntimationReport";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@FromDate", FromDate);
            cmd.Parameters.AddWithValue("@TillDate", ToDate);
            return ExecuteDataTable(cmd);
        }

        public DataTable GetCancelledServiceDetails()
        {
            SetDataConnection(Location);
            cmd = new SqlCommand();
            cmd.CommandText = "BBank_GetCancelledServiceDetails";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@FromDate", FromDate);
            cmd.Parameters.AddWithValue("@TillDate", ToDate);
            return ExecuteDataTable(cmd);
        }

        public DataTable GetIntimationStatus()
        {
            SetDataConnection(Location);
            cmd = new SqlCommand();
            cmd.CommandText = "BBank_GetIntimationStatus";
            cmd.CommandType = CommandType.StoredProcedure;
            return ExecuteDataTable(cmd);
        }

        #endregion

        #region "Phlebotomy"
        public int CheckFeatureRequired(int featureid)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "INS_Feature_Select";

                cmd.Parameters.AddWithValue("@FeatureID", featureid);

                return Convert.ToInt16(ExecuteScalar(cmd));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable Phlebotomy_LN_GetLabRequestForApproval()
        {
            SetDataConnection(Location);
            cmd = new SqlCommand();
            cmd.CommandText = "Phlebotomy_Feature_LN_GetRequestForApproval";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@HospNo", HospitalNo));
            cmd.Parameters.Add(new SqlParameter("@VisitNo", VisitId));
            if (VisitDate == "")
                cmd.Parameters.Add(new SqlParameter("@VisitDate", DBNull.Value));
            else
                cmd.Parameters.Add(new SqlParameter("@VisitDate", VisitDate));
            cmd.Parameters.Add(new SqlParameter("@PatientType", PatientType));
            cmd.Parameters.Add(new SqlParameter("@MobileNo", Mobile));
            return ExecuteDataTable(cmd);
        }
        public DataTable Phlebotomy_LN_LabApprovedServiceDetails()
        {
            SetDataConnection(Location);
            cmd = new SqlCommand();
            cmd.CommandText = "Phlebotomy_Feature_LN_LabApprovedServiceDetails";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@Flag", Flag));
            cmd.Parameters.Add(new SqlParameter("@LabId", LabId));
            cmd.Parameters.Add(new SqlParameter("@PatientType", PatientType));
            cmd.Parameters.Add(new SqlParameter("@BarCode", BarCode));
            cmd.Parameters.Add(new SqlParameter("@HospNo", HospNo));
            return ExecuteDataTable(cmd);
        }
        public bool Phlebotomy_LN_SaveApproveServices()
        {
            try
            {
                SetDataConnection(Location);
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "Phlebotomy_Feature_LN_ServiceReqApprove_SAVE";
                cmd.Parameters.AddWithValue("@visitID", VisitId);
                cmd.Parameters.AddWithValue("@VisitType", PatientType);
                cmd.Parameters.AddWithValue("@Apptime", ApptTime);
                cmd.Parameters.AddWithValue("@UserId", UserId);
                cmd.Parameters.AddWithValue("@LabID", LabId);
                cmd.Parameters.AddWithValue("@DtLabService", dtServices);
                cmd.Parameters.AddWithValue("@Barcode", Barcode);
                cmd.Parameters.Add("@RID", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters["@RID"].Value = 0;
                ExecuteNonQuery(cmd, Transaction);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            if (Convert.ToInt32(cmd.Parameters["@RID"].Value) > 0)
            {
                return true;
            }
            return false;
        }
        public DataTable Phlebotomy_LN_GetPendingLabServices()
        {
            SetDataConnection(Location);
            cmd = new SqlCommand();
            cmd.CommandText = "Phlebotomy_Feature_LN_ServicesToApprove_SELECT";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@VisitID", VisitId));
            cmd.Parameters.Add(new SqlParameter("@PatType", PatientType));
            cmd.Parameters.Add(new SqlParameter("@Flag", Flag));
            return ExecuteDataTable(cmd);
        }
        public bool Phlebotomy_LN_UpdateSampleReceive_New()
        {
            SetDataConnection(Location);
            cmd = new SqlCommand();
            cmd.CommandTimeout = 600;
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "Phlebotomy_Feature_LN_UpdateSampleReceive_New";
            cmd.Parameters.Add(new SqlParameter("@VisitId", VisitId));
            cmd.Parameters.Add(new SqlParameter("@PatientType", PatientType));
            cmd.Parameters.Add(new SqlParameter("@Barcode", Barcode));
            cmd.Parameters.Add(new SqlParameter("@UserId", UserId));
            cmd.Parameters.AddWithValue("@DtLabService", dtServices);
            cmd.Parameters.AddWithValue("@DtLabRecServices", dtRecServices);
            cmd.Parameters.Add("@RID", SqlDbType.Int).Direction = ParameterDirection.Output;
            cmd.Parameters["@RID"].Value = 0;
            ExecuteNonQuery(cmd, Transaction);

            if (Convert.ToInt32(cmd.Parameters["@RID"].Value) > 0)
            {
                return true;
            }
            return false;
        }
        #endregion

    }

}
