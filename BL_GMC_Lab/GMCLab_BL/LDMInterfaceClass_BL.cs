using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using GMCLab_DL;
using GMCCabri_DL;

namespace GMCLab_BL
{
    public class LDMInterfaceClass_BL : Properties
    {
        public LDMInterfaceClass_BL() : base() { ObjLDM = new LDMInterfaceClass_DL(); }
        public LDMInterfaceClass_BL(String connString) : base() { ObjLDM = new LDMInterfaceClass_DL(connString); }
        LDMInterfaceClass_DL ObjLDM;
        public long SaveRequestDetails(DataTable Dt)
        {
            long Iret = 0;

            try
            {

                ObjLDM.FileNo = FileNo;
                ObjLDM.LDMFileNo = LDMFileNo;
                ObjLDM.HospitalNo = HospitalNo;
                ObjLDM.VisitId = VisitId;
                ObjLDM.FirstName = FirstName;
                ObjLDM.MiddleName = MiddleName;
                ObjLDM.LastName = LastName;
                ObjLDM.DOB = DOB;
                ObjLDM.sex = sex;
                ObjLDM.RequestDate = RequestDate;
                ObjLDM.ReffferalId = ReffferalId;
                ObjLDM.PriceListId = PriceListId;
                ObjLDM.DocName = DocName;
                ObjLDM.Mobile = Mobile;
                ObjLDM.EmailId = EmailId;
                ObjLDM.IsUrgent = IsUrgent;
                ObjLDM.ReceivedDate = ReceivedDate;
                ObjLDM.EmiratesId = EmiratesId;
                ObjLDM.DoctorMobileNo = DoctorMobileNo;
                ObjLDM.NationalityCode = NationalityCode;
                ObjLDM.PassportNo = PassportNo;
                Iret = ObjLDM.SaveRequestDetails(Dt);
            }
            catch (System.Exception ex)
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

                ObjLDM.RequestId = RequestId;
                ObjLDM.ServiceId = ServiceId;
                ObjLDM.CashAmt = CashAmt;
                ObjLDM.CreditCardAmt = CreditCardAmt;
                ObjLDM.RequestDate = RequestDate;

                Iret = ObjLDM.SaveRequestServiceDetails();


            }
            catch
            {
            }
            return Iret;
        }
        public void CommitOracleTransaction()
        {
            try
            {
                ObjLDM.CommitOracleTransaction();
            }
            catch (Exception ex)
            {
                throw ex;

            }
        }

        public void RollbackOracleTransaction()
        {
            try
            {
                ObjLDM.RollbackOracleTransaction();
            }
            catch (Exception ex)
            {
                throw ex;

            }
        }
        public LabResponse SaveRequestDetails_Hospital_Clinic(LDMData lDMData)
        {
            LabResponse labResponse = new LabResponse();

            try
            {
                labResponse = ObjLDM.SaveRequestDetails_Hospital_Clinic(lDMData);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return labResponse;
        }
    }
}
