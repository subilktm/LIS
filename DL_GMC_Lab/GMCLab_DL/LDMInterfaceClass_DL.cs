using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data;
using GMCCabri_DL;

namespace GMCLab_DL
{
    public  class LDMInterfaceClass_DL : Properties
    {
      public LDMInterfaceClass_DL() : base() {
          ObjOrc = new OracleDataAccess();
      }
      public LDMInterfaceClass_DL(String connString)
          : base()
      {
          ObjOrc = new OracleDataAccess(connString);
      }
      OracleDataAccess ObjOrc;

      public long SaveRequestDetails(DataTable Dt)
      {
          long Iret = 0;
          
          try
          {
             
              ObjOrc.InitializeOracleParameters(38);
              //ObjOrc.AddOracleParameters(0, "P_PATIENT_NO", FileNo, 1);
              ObjOrc.AddOracleParameters(0, "P_PATIENT_NO", LDMFileNo, 1);
              ObjOrc.AddOracleParameters(1, "P_PATIENT_FILE_NO", HospitalNo, 1);
              ObjOrc.AddOracleParameters(2, "P_VISIT_NO", VisitId, 1);
              ObjOrc.AddOracleParameters(3, "P_FIRST_NAME", FirstName, 1);
              ObjOrc.AddOracleParameters(4, "P_MIDDLE_NAME", MiddleName, 1);
              ObjOrc.AddOracleParameters(5, "P_LAST_NAME", LastName, 1);
              ObjOrc.AddOracleParameters(6, "P_DATE_OF_BIRTH", DOB, 1);
              ObjOrc.AddOracleParameters(7, "P_GENDER", sex=="M"?1:0, 1);
              ObjOrc.AddOracleParameters(8, "P_REQUEST_DATE", RequestDate.ToString(), 1);
              ObjOrc.AddOracleParameters(9, "P_LOCATION_ID", ReffferalId, 1);
              ObjOrc.AddOracleParameters(10, "P_ROOM_NO", 10, 1);
              ObjOrc.AddOracleParameters(11, "P_REF_DOCTOR", DocName, 1);
              ObjOrc.AddOracleParameters(12, "P_TEL_NO", Mobile, 1);
              ObjOrc.AddOracleParameters(13, "P_VIP", 0, 1);
              ObjOrc.AddOracleParameters(14, "P_URGENT", IsUrgent, 1);
              ObjOrc.AddOracleParameters(15, "P_BIOHAZARD", 0, 1);
              ObjOrc.AddOracleParameters(16, "P_DEAL_TYPE", 1, 1);
              ObjOrc.AddOracleParameters(17, "P_PRICE_LIST",PriceListId, 1);

              ObjOrc.AddOracleParameters(18, "P_PAYMENT_METHOD", 1, 1);
              ObjOrc.AddOracleParameters(19, "P_INSURANCE_CARD_NO","", 1);
              ObjOrc.AddOracleParameters(20, "P_INSURANCE_CARD_EXPIRY_DATE", DBNull.Value, 1);
              ObjOrc.AddOracleParameters(21, "P_CLAIM_NO", "", 1);
              ObjOrc.AddOracleParameters(22, "P_COPAYMENT", 1, 1);
              ObjOrc.AddOracleParameters(23, "P_CASH_DISCOUNT", 1, 1);


              ObjOrc.AddOracleParameters(24, "P_ONLINE_REGISTRATION", 1, 1);
              ObjOrc.AddOracleParameters(25, "P_IS_CANCELED", 0, 1);
              ObjOrc.AddOracleParameters(26, "P_RECEIVED_DATE", DBNull.Value, 1);
              ObjOrc.AddOracleParameters(27, "P_IS_RECEIVED",2, 1);
              ObjOrc.AddOracleParameters(28, "P_TRFNO", DBNull.Value, 1);
              ObjOrc.AddOracleParameters(29, "P_TEST_REQUEST_FLAG", 0, 1);

              ObjOrc.AddOracleParameters(30, "P_SERVICEXMLDATA", Dt, 1);
              ObjOrc.AddOracleParameters(31, "P_REQUEST", 0, 2);
              ObjOrc.AddOracleParameters(32, "P_EMAILID", EmailId, 1);
              ObjOrc.AddOracleParameters(33, "P_EMIRATESID", EmiratesId, 1);
              ObjOrc.AddOracleParameters(34, "P_DOCTMOBILENO", DoctorMobileNo, 1);

              ObjOrc.AddOracleParameters(35, "P_NATIONALITYCODE", NationalityCode, 1);
              
              ObjOrc.AddOracleParameters(36, "P_HASANAID", "", 1);
              ObjOrc.AddOracleParameters(37, "P_PASSPORTNO", PassportNo, 1);
              ObjOrc.ExecuteOracleNonquery("SP_LDMREQUESTGENERATE",true);
              Object obj = ObjOrc.GetOracleParameterValue(31);
              if (obj != null && obj != DBNull.Value )
              {
                  Iret = Convert.ToInt64(obj.ToString());
              }


          }
          catch(Exception ex)
          {
              throw ex;
          }
          return Iret;
      }
      public long SaveRequestServiceDetails()
      {
          long Iret = 0;
         
          try
          {
             
              ObjOrc.InitializeOracleParameters(6);
              ObjOrc.AddOracleParameters(0, "P_REQUEST_ID", RequestId, 1);
              ObjOrc.AddOracleParameters(1, "P_HIS_SERVICE_CODE", ServiceId, 1);
              ObjOrc.AddOracleParameters(2, "P_CASH_PAYMENT", CashAmt, 1);
              ObjOrc.AddOracleParameters(3, "P_CREDIT_PAYMENT", CreditCardAmt, 1);
              ObjOrc.AddOracleParameters(4, "P_RECEIVED_DATE", RequestDate, 1);
              ObjOrc.AddOracleParameters(5, "P_STATUS", 0, 2);
              ObjOrc.ExecuteOracleNonquery("SP_LDMREQUESTSERVICESAVE",true);
              Object obj = ObjOrc.GetOracleParameterValue(5);
              if (obj != null && obj != DBNull.Value)
              {
                  Iret = Convert.ToInt64(obj.ToString());
              }


          }
          catch (Exception ex)
          {
          }
          return Iret;
      }

      public void CommitOracleTransaction()
      {
          try
          {
              ObjOrc.CommitOracleTransaction();
          }
          catch( Exception ex)
          {
              throw ex;

          }
      }

      public void RollbackOracleTransaction()
      {
          try
          {
              ObjOrc.RollbackOracleTransaction();
          }
          catch (Exception ex)
          {
              throw ex;

          }

      }
        public LabResponse SaveRequestDetails_Hospital_Clinic(LDMData lDMData)
        {
            long Iret = 0;

            LabResponse labResponse = new LabResponse();

            try
            {

                ObjOrc.InitializeOracleParameters(38);
                ObjOrc.AddOracleParameters(0, "P_PATIENT_NO", lDMData.P_PATIENT_NO, 1);
                ObjOrc.AddOracleParameters(1, "P_PATIENT_FILE_NO", lDMData.P_PATIENT_FILE_NO, 1);
                ObjOrc.AddOracleParameters(2, "P_VISIT_NO", Convert.ToDecimal(lDMData.P_VISIT_NO), 1);
                ObjOrc.AddOracleParameters(3, "P_FIRST_NAME", lDMData.P_FIRST_NAME, 1);
                ObjOrc.AddOracleParameters(4, "P_MIDDLE_NAME", lDMData.P_MIDDLE_NAME, 1);
                ObjOrc.AddOracleParameters(5, "P_LAST_NAME", lDMData.P_LAST_NAME, 1);
                ObjOrc.AddOracleParameters(6, "P_DATE_OF_BIRTH", lDMData.P_DATE_OF_BIRTH, 1);
                ObjOrc.AddOracleParameters(7, "P_GENDER", lDMData.P_GENDER, 1);
                ObjOrc.AddOracleParameters(8, "P_REQUEST_DATE", lDMData.P_REQUEST_DATE.ToString(), 1);
                ObjOrc.AddOracleParameters(9, "P_LOCATION_ID", lDMData.P_LOCATION_ID, 1);
                ObjOrc.AddOracleParameters(10, "P_ROOM_NO", 10, 1);
                ObjOrc.AddOracleParameters(11, "P_REF_DOCTOR", lDMData.P_REF_DOCTOR, 1);
                ObjOrc.AddOracleParameters(12, "P_TEL_NO", lDMData.P_TEL_NO, 1);
                ObjOrc.AddOracleParameters(13, "P_VIP", 0, 1);
                ObjOrc.AddOracleParameters(14, "P_URGENT", lDMData.P_URGENT, 1);
                ObjOrc.AddOracleParameters(15, "P_BIOHAZARD", 0, 1);
                ObjOrc.AddOracleParameters(16, "P_DEAL_TYPE", lDMData.P_DEAL_TYPE, 1);
                ObjOrc.AddOracleParameters(17, "P_PRICE_LIST", lDMData.P_PRICE_LIST, 1);

                ObjOrc.AddOracleParameters(18, "P_PAYMENT_METHOD", 1, 1);
                ObjOrc.AddOracleParameters(19, "P_INSURANCE_CARD_NO", lDMData.P_INSURANCE_CARD_NO, 1);
                if (lDMData.P_INSURANCE_CARD_EXPIRY_DATE != null)
                    ObjOrc.AddOracleParameters(20, "P_INSURANCE_CARD_EXPIRY_DATE", lDMData.P_INSURANCE_CARD_EXPIRY_DATE.ToString(), 1);
                else
                    ObjOrc.AddOracleParameters(20, "P_INSURANCE_CARD_EXPIRY_DATE", DBNull.Value, 1);

                ObjOrc.AddOracleParameters(21, "P_CLAIM_NO", lDMData.P_CLAIM_NO, 1);
                ObjOrc.AddOracleParameters(22, "P_COPAYMENT", 1, 1);
                ObjOrc.AddOracleParameters(23, "P_CASH_DISCOUNT", 1, 1);


                ObjOrc.AddOracleParameters(24, "P_ONLINE_REGISTRATION", 1, 1);
                ObjOrc.AddOracleParameters(25, "P_IS_CANCELED", 0, 1);
                ObjOrc.AddOracleParameters(26, "P_RECEIVED_DATE", DBNull.Value, 1);
                ObjOrc.AddOracleParameters(27, "P_IS_RECEIVED", 2, 1);
                ObjOrc.AddOracleParameters(28, "P_TRFNO", AccNo, 1);
                ObjOrc.AddOracleParameters(29, "P_TEST_REQUEST_FLAG", 0, 1);
                //ObjOrc.AddOracleParameters(30, "P_COMMENTS", lDMData.P_COMMENTS, 1);
                //
                //ObjOrc.AddOracleParameters(30, "P_SAMPLING_DATE", SampleCollectionDate, 1);
                ObjOrc.AddOracleParameters(30, "P_SERVICEXMLDATA", lDMData.dtOracleLDM, 1);
                ObjOrc.AddOracleParameters(31, "P_REQUEST", 0, 2);
                ObjOrc.AddOracleParameters(32, "P_DREMAILID", lDMData.P_EMAILID, 1);
                ObjOrc.AddOracleParameters(33, "P_EMIRATESID", lDMData.P_EMIRATESID, 1);
                ObjOrc.AddOracleParameters(34, "P_DOCTMOBILENO", lDMData.P_DOCTMOBILENO, 1);
                ObjOrc.AddOracleParameters(35, "P_NATIONALITYCODE", lDMData.P_NATIONALITYCODE, 1);

                ObjOrc.AddOracleParameters(36, "P_HASANAID", lDMData.P_HASANAID, 1);
                ObjOrc.AddOracleParameters(37, "P_PASSPORTNO", lDMData.P_PASSPORTNO, 1);
                //ObjOrc.AddOracleParameters(39, "P_PIDNO", lDMData.P_PIDNO, 1);

                ObjOrc.ExecuteOracleNonquery("SP_LDMREQUESTGENERATE", true);
                Object obj = ObjOrc.GetOracleParameterValue(31);
                if (obj != null && obj != DBNull.Value)
                {
                    Iret = Convert.ToInt64(obj.ToString());
                }

                labResponse.retval = Iret;
                if (Iret == -8)
                {
                    labResponse.ErrorStatus = true;
                    labResponse.ErrorRemarks = "Location not found in LDM";
                }
                else if (Iret == -12)
                {
                    labResponse.ErrorStatus = true;
                    labResponse.ErrorRemarks = "Dealer not found in LDM";
                }
                else if (Iret == -14)
                {
                    labResponse.ErrorStatus = true;
                    labResponse.ErrorRemarks = "Contract not found in LDM";
                }
                else if (Iret == -3)
                {
                    labResponse.ErrorStatus = true;
                    labResponse.ErrorRemarks = "Service not found in LDM";
                }
                else if (Iret == -1400)
                {
                    labResponse.ErrorStatus = true;
                    labResponse.ErrorRemarks = "Cannot insert Null, in oracle";
                }
                else if (Iret < 1)
                {
                    labResponse.ErrorStatus = true;
                    labResponse.ErrorRemarks = "Connection error, try again";
                }
                if (labResponse.ErrorStatus == false)
                    ObjOrc.CommitOracleTransaction();

            }
            catch (Exception ex)
            {
                //throw ex;
                labResponse.ErrorStatus = true;
                labResponse.ErrorRemarks = ex.Message;
                ObjOrc.RollbackOracleTransaction();
            }
            return labResponse;
        }
    }
}

