using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.SqlClient;
namespace GMCLab_DL
{
    public class EligibilityService_DL : Properties
    {
        SqlCommand cmd;
        public EligibilityService_DL() : base() { }
        public EligibilityService_DL(string Cnstr) : base(Cnstr) { }

        public bool AddEligibilityCheckingdataToPVR(long eligibilityId, long pvrID, long visitid, int encounterType)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "AddEligibilityCheckingdataToPVR";
            cmd.Parameters.Add(new SqlParameter("@EligibilityId", eligibilityId));
            cmd.Parameters.Add(new SqlParameter("@EncounterId", visitid));
            cmd.Parameters.Add(new SqlParameter("@PvrID", pvrID));
            cmd.Parameters.Add(new SqlParameter("@EncounterType", encounterType));
            if (ExecuteNonQuery(cmd) > 0)
                return true;
            else
                return false;
        }
        public bool CancelEligibility(string EligibilityID, int EncounterType)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "CancelEligibility";
            cmd.Parameters.Add(new SqlParameter("@EligibilityId", EligibilityID));
            cmd.Parameters.Add(new SqlParameter("@EncounterType", EncounterType));
            if (ExecuteNonQuery( cmd) > 0)
                return true;
            else
                return false;
        }
        public bool AddEligibilityDetails(GetEligibilityResponseDTO response, long EncounterId, int EncounterType, int ServiceCategory, int ConsulationCategory, int UltrasoundCategory, string cardno, bool iscanceled = false,long pvrID=0)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "AddEligibilityCheckDetails";
            cmd.Parameters.Add(new SqlParameter("@EligibilityId", response.data.eligibilityCheck.eligibilityId));
            cmd.Parameters.Add(new SqlParameter("@EncounterId", EncounterId));
            cmd.Parameters.Add(new SqlParameter("@EncounterType", EncounterType));
            cmd.Parameters.Add(new SqlParameter("@Result", response.data.eligibilityCheck.result));
            cmd.Parameters.Add(new SqlParameter("@EligibilityIdentifier", response.data.eligibilityCheck.eligibilityIdentifier));
            if (response.data.eligibilityCheck.denial != null)
            {
                cmd.Parameters.Add(new SqlParameter("@DenialCode", response.data.eligibilityCheck.denial.denialCode));
                cmd.Parameters.Add(new SqlParameter("@DenialReason", response.data.eligibilityCheck.denial.denialReason));
            }
            else
            {
                cmd.Parameters.Add(new SqlParameter("@DenialCode", DBNull.Value));
                cmd.Parameters.Add(new SqlParameter("@DenialReason", DBNull.Value));
            }
            cmd.Parameters.Add(new SqlParameter("@ServiceCategory", ServiceCategory));

            if (ConsulationCategory > 0)
                cmd.Parameters.Add(new SqlParameter("@ConsulationCategory", ConsulationCategory));
            else
                cmd.Parameters.Add(new SqlParameter("@ConsulationCategory", DBNull.Value));
            if (UltrasoundCategory > 0)
                cmd.Parameters.Add(new SqlParameter("@UltrasoundCategory", UltrasoundCategory));
            else
                cmd.Parameters.Add(new SqlParameter("@UltrasoundCategory", DBNull.Value));
            cmd.Parameters.Add(new SqlParameter("@EmiratesId", response.data.eligibilityCheck.emiratesId));
            cmd.Parameters.Add(new SqlParameter("@CardNumber", cardno));
            cmd.Parameters.Add(new SqlParameter("@ClinicianLicense", response.data.eligibilityCheck.clinician.licenseNo));
            cmd.Parameters.Add(new SqlParameter("@PayerId", response.data.eligibilityCheck.payer.payerId));
            cmd.Parameters.Add(new SqlParameter("@IsCancelled", iscanceled));
            cmd.Parameters.Add(new SqlParameter("@TransactionDate", response.data.eligibilityCheck.transactionDate));
            cmd.Parameters.Add(new SqlParameter("@Status", response.status));
            cmd.Parameters.Add(new SqlParameter("@pvrID", pvrID));
            if (ExecuteNonQuery(cmd) > 0)
                return true;
            else
                return false;

        }
        public DataTable EligibilityDetails(Int64 EncounterId, int EncounterType)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "OpenJetEligibilityDetailsOfEncounter";
            cmd.Parameters.Add(new SqlParameter("@EncounterId", EncounterId));
            cmd.Parameters.Add(new SqlParameter("@EncounterType", EncounterType));
            return ExecuteDataTable(cmd);
        }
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
        public bool CheckEligibilityDone(long EncounterId, int EncounterType, int ServiceCategory, bool DateCheckRequired)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "OpenJetEligibilityExistsCheck";
            cmd.Parameters.Add(new SqlParameter("@EncounterId", EncounterId));
            cmd.Parameters.Add(new SqlParameter("@EncounterType", EncounterType));
            cmd.Parameters.Add(new SqlParameter("@ServiceCategory", ServiceCategory));
            cmd.Parameters.Add(new SqlParameter("@DateCheckReq", DateCheckRequired));
            var ReturnValue = (int)ExecuteScalar(cmd);
            if (ReturnValue == 1)
                return true;
            else
                return false;
        }
        public DataTable InitiateEligibilityCheck(long EncounterId, int EncounterType, long OrderId)
        {
            var ErrorMsg = "";
            var ReturnValue = 0;
            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "OpenJetEligibilityCheck";
            cmd.Parameters.Add(new SqlParameter("@EncounterId", EncounterId));
            cmd.Parameters.Add(new SqlParameter("@EncounterType", EncounterType));
            cmd.Parameters.Add(new SqlParameter("@OrderId", OrderId));
            cmd.Parameters.Add(new SqlParameter("@AppId", 4));
            cmd.Parameters.Add(new SqlParameter("@ErrorMessage", ErrorMsg)).Direction = ParameterDirection.Output;
            SqlParameter val = cmd.Parameters.Add("@ReturnValue", SqlDbType.Int);
            val.Direction = ParameterDirection.Output;

            DataTable dt = ExecuteDataTable(cmd);
            // ReturnValue = Convert.ToInt32(val.Value);
            return dt;
        }
        public void EligibilityRequiredCheck(long EncounterId, int EncounterType, long OrderId)
        {
            var ErrorMsg = "";
            var ReturnValue = 0;
            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "CheckOpenJetEligibilityRequired";
            cmd.Parameters.Add(new SqlParameter("@EncounterId", EncounterId));
            cmd.Parameters.Add(new SqlParameter("@EncounterType", EncounterType));
            cmd.Parameters.Add(new SqlParameter("@OrderId", OrderId));
            cmd.Parameters.Add(new SqlParameter("@AppId", 4)); 
            cmd.Parameters.Add(new SqlParameter("@ErrorMessage", ErrorMsg)).Direction = ParameterDirection.Output;
            SqlParameter val = cmd.Parameters.Add("@ReturnValue", SqlDbType.Int);
            val.Direction = ParameterDirection.Output;

            DataTable dt = ExecuteDataTable(cmd);
            
        }
        public void AddRequestAndResponse(EligibilityRequestDTO eligibilityRequestDTO, long visitid, int encountertype, long pvrID, string request, string response, String type, long eligibilityid = 0)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "AddOpenJetRequestAndResponse";

            cmd.Parameters.Add(new SqlParameter("@EncounterId", visitid));
            cmd.Parameters.Add(new SqlParameter("@EncounterType", encountertype));
            cmd.Parameters.Add(new SqlParameter("@ServiceCategory", eligibilityRequestDTO.serviceCategoryId));
            cmd.Parameters.Add(new SqlParameter("@ConsultationCategory", eligibilityRequestDTO.consultationCategoryId));
            cmd.Parameters.Add(new SqlParameter("@PayerId", eligibilityRequestDTO.payerId));
            cmd.Parameters.Add(new SqlParameter("@FacilityLicense", eligibilityRequestDTO.facilityLicense));
            cmd.Parameters.Add(new SqlParameter("@ClinicianLicense", eligibilityRequestDTO.clinicianLicense));
            cmd.Parameters.Add(new SqlParameter("@Request", request));
            cmd.Parameters.Add(new SqlParameter("@Response", response));
            cmd.Parameters.Add(new SqlParameter("@RequestDate", DateTime.Now));
            cmd.Parameters.Add(new SqlParameter("@ResponseDate", DateTime.Now));
            cmd.Parameters.Add(new SqlParameter("@Type", type.ToLower()));
        }
    }
}
