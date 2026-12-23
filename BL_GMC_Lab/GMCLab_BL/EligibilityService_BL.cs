using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using GMCLab_DL;
namespace GMCLab_BL
{
    public class EligibilityService_BL : Properties
    {
        EligibilityService_DL objData;
        public EligibilityService_BL()
        {
            objData = new EligibilityService_DL();
        }
        public EligibilityService_BL(string ConStr)
        {
            objData = new EligibilityService_DL(ConStr);
        }
        private void SetProperties()
        {
            Common_BL objCommon = new Common_BL();
            objCommon.SetProperties(this, objData);
            objData.Transaction = Transaction;
        }

       
        public bool AddEligibilityCheckingdataToPVR(long eligibilityId, long pvrID,long visitid, int encountertype)
        {
            return objData.AddEligibilityCheckingdataToPVR(eligibilityId, pvrID, visitid, encountertype);
        }
        public bool AddEligibilityDetails(GetEligibilityResponseDTO response, long EncounterId, int EncounterType, int ServiceCategory, int ConsulationCategory, int UltrasoundCategory, string cardno, bool iscanceled = false, long pvrID = 0)
        {
            return objData.AddEligibilityDetails(response, EncounterId, EncounterType, ServiceCategory, ConsulationCategory, UltrasoundCategory, cardno, iscanceled, pvrID);
        }
         public bool CancelEligibility(string eligibilityID,int encounterType)
        {
            return objData.CancelEligibility(eligibilityID, encounterType);
        }
        public DataTable EligibilityDetails(Int64 EncounterId, int EncounterType)
        {
            return objData.EligibilityDetails(EncounterId, EncounterType);
        }
        public int CheckFeatureRequired(int featureid)
        {
            return objData.CheckFeatureRequired(featureid);
        }

        public bool CheckEligibilityDone(long EncounterId, int EncounterType, int ServiceCategory, bool DateCheckRequired)
        {
            return objData.CheckEligibilityDone(EncounterId,  EncounterType,  ServiceCategory,  DateCheckRequired);
        }
        public DataTable InitiateEligibilityCheck(long EncounterId, int EncounterType, long OrderId)
        {
            return objData.InitiateEligibilityCheck(EncounterId, EncounterType, OrderId);
        }
        public void EligibilityRequiredCheck(long EncounterId, int EncounterType, long OrderId)
        {
             objData.EligibilityRequiredCheck(EncounterId, EncounterType, OrderId);
        }
        public void AddRequestAndResponse(EligibilityRequestDTO eligibilityRequestDTO, long visitid, int encountertype, long pvrID, string request, string response, String type, long eligibilityid = 0)
        {
            objData.AddRequestAndResponse(eligibilityRequestDTO, visitid, encountertype, pvrID, request, response, type, eligibilityid);
        }
    }
}
