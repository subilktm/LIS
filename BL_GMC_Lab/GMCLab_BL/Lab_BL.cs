using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using GMCLab_DL;
namespace GMCLab_BL
{
    public class Lab_BL : Properties
    {
        Lab_DL objData;
        public Lab_BL()
        {
            objData = new Lab_DL();
        }
        public Lab_BL(string ConStr)
        {
            objData = new Lab_DL(ConStr);
        }
        private void SetProperties()
        {
            Common_BL objCommon = new Common_BL();
            objCommon.SetProperties(this, objData);
            objData.Transaction = Transaction;
        }

        #region HIMS
        public DataTable LN_GetPendingLabServices()
        {
            objData.Location = Location;
            objData.PatientType = PatientType;
            objData.Flag = Flag;
            objData.VisitId = VisitId;
            if(objData.CheckFeatureRequired(79)==1)
            {
                return objData.Phlebotomy_LN_GetPendingLabServices();
            }
            return objData.LN_GetPendingLabServices();
        }
        public DataSet LN_GetApprovedLabServices()
        {
            objData.Location = Location;
            objData.PatientType = PatientType;
            objData.VisitId = VisitId;
            return objData.LN_GetApprovedLabServices();
        }
        public Int64 LN_Laboratoryid_SAVE()
        {
            return objData.LN_Laboratoryid_SAVE();
        }
        public bool LN_SaveApproveServices()
        {
            objData.Location = Location;
            objData.Transaction = Transaction;
            objData.VisitId = VisitId;
            objData.PatientType = PatientType;
            objData.ApptTime = ApptTime;
            objData.UserId = UserId;
            objData.LabId = LabId;
            objData.dtServices = dtServices;
            objData.Barcode = Barcode;
            if(objData.CheckFeatureRequired(79)==1)
            {
                return objData.Phlebotomy_LN_SaveApproveServices();
            }
            return objData.LN_SaveApproveServices();
        }
        public DataTable LN_IsRefund_CHECK()
        {
            objData.Location = Location;
            objData.Flag = Flag;
            objData.PvrId = PvrId;
            objData.PatientType = PatientType;
            return objData.LN_IsRefund_CHECK();
        }
        public DataTable LN_GetApprovedServices()
        {
            objData.Location = Location;
            objData.Transaction = Transaction;
            objData.RequestId = RequestId;
            objData.PatientType = PatientType;
            objData.SubDeptId = SubDeptId;
            return objData.LN_GetApprovedServices();
        }
        public DataTable LN_GetVerifiedDetails()
        {
            objData.Location = Location;
            objData.RequestId = RequestId;
            objData.PatientType = PatientType;
            objData.SubDeptId = SubDeptId;
            return objData.LN_GetVerifiedDetails();
        }
        public DataSet LN_GetNonDescriptive()
        {
            objData.Location = Location;
            objData.ServiceId = ServiceId;
            objData.Age = Age;
            objData.MachineId = MachineId;
            objData.Flag = Flag;
            return objData.LN_GetNonDescriptive();
        }
        public DataTable LN_GetDescriptive()
        {
            objData.Location = Location;
            objData.ServiceId = ServiceId;
            objData.MachineId = MachineId;
            return objData.LN_GetDescriptive();
        }
        public DataTable LN_GetLabRequestForApproval()
        {
            objData.Location = Location;
            objData.HospitalNo = HospitalNo;
            objData.VisitId = VisitId;
            objData.VisitDate = VisitDate;
            objData.Mobile = Mobile;
            objData.PatientType = PatientType;
            if(objData.CheckFeatureRequired(79)==1)
            {
                return objData.Phlebotomy_LN_GetLabRequestForApproval();
            }
            return objData.LN_GetLabRequestForApproval();
        }
        public DataTable LN_GetLabRequest()
        {
            objData.Location = Location;
            objData.PatientType = PatientType;
            objData.HospitalNo = HospitalNo;
            objData.VisitId = VisitId;
            objData.Flag = Flag;
            objData.VisitDate = VisitDate;
            objData.RequestId = RequestId;
            objData.IsVerified = IsVerified;
            objData.IsPrinted = IsPrinted;
            objData.SubDeptId = SubDeptId;
            return objData.LN_GetLabRequest();
        }
        public bool LN_LabResultFlagChange()
        {
            objData.Location = Location;
            objData.Transaction = Transaction;
            objData.RequestId = RequestId;
            objData.ServiceId = ServiceId;
            objData.PatientType = PatientType;
            objData.UserId = UserId;
            objData.Flag = Flag;

            return objData.LN_LabResultFlagChange();
        }
        public bool LN_LabResultSave()
        {
            objData.Location = Location;
            objData.Transaction = Transaction;
            objData.RequestId = RequestId;
            objData.ServiceId = ServiceId;
            objData.TestCode = TestCode;
            objData.Result = Result;
            objData.PatientType = PatientType;
            objData.IsNoDescriptive = IsNoDescriptive;
            objData.Range = Range;
            objData.Unit = Unit;

            return objData.LN_LabResultSave();
        }
        //public bool LN_LabRemarkSave()
        //{
        //    objData.Location = Location;
        //    objData.Transaction = Transaction;
        //    objData.RequestId = RequestId;
        //    objData.UserId = UserId;
        //    objData.PatientType = PatientType;
        //    objData.IsNoDescriptive = IsNoDescriptive;
        //    objData.ServiceId = ServiceId;
        //    objData.Remark = Remark;
        //    return objData.LN_LabRemarkSave();
        //}
        //public DataTable LN_GetLabRangeValues()
        //{
        //    objData.Location = Location;
        //    objData.TestCode = TestCode;
        //    objData.MachineId = MachineId;
        //    objData.Age = Age;
        //    return objData.LN_GetLabRangeValues();
        //}

        public DataTable LN_LabResultRemarkGet()
        {

            objData.Location = Location;
            objData.RequestId = RequestId;
            objData.ServiceId = ServiceId;
            objData.PatientType = PatientType;
            objData.IsNoDescriptive = IsNoDescriptive;
            objData.SubDeptId = SubDeptId;
            objData.VisitId = VisitId;
            return objData.LN_LabResultRemarkGet();
        }
        public DataTable LN_ReceiptInvoiceNo()
        {
            objData.Location = Location;
            objData.VisitId = VisitId;
            objData.PatientType = PatientType;
            return objData.LN_ReceiptInvoiceNo();
        }
        public DataTable LN_GetVerifiedLabResult()
        {

            objData.Location = Location;
            objData.PvrId = PvrId;
            objData.IsNoDescriptive = IsNoDescriptive;
            objData.PatientType = PatientType;
            return objData.LN_GetVerifiedLabResult();
        }
        //public bool LN_LabResultUpdate()
        //{
        //    objData.Location = Location;
        //    objData.RequestId = RequestId;
        //    objData.PatientType = PatientType;
        //    objData.ServiceId = ServiceId;
        //    objData.TestCode = TestCode;
        //    objData.IsNoDescriptive = IsNoDescriptive;
        //    objData.Result = Result;
        //    objData.UserId = UserId;
        //    return objData.LN_LabResultUpdate();
        //}
        public DataRow LN_ServiceStatus()
        {
            objData.Location = Location;
            objData.VisitId = VisitId;
            objData.PatientType = PatientType;
            return objData.LN_ServiceStatus();
        }
        public DataTable LN_WorkStatusReport()
        {
            objData.Location = Location;
            objData.FromDate = FromDate;
            objData.ToDate = ToDate;
            objData.HospitalNo = HospitalNo;
            objData.VisitId = VisitId;
            objData.PatientType = PatientType;
            objData.RequestId = RequestId;
            objData.ResultType = ResultType;
            objData.SubDeptId = SubDeptId;

            return objData.LN_WorkStatusReport();
        }
        public DataRow LN_PatientDetails()
        {
            objData.Location = Location;
            objData.PatientType = PatientType;
            objData.VisitId = VisitId;
            return objData.LN_PatientDetails();
        }

        public DataTable LN_WorkStatusReportServices()
        {
            objData.Location = Location;
            objData.PatientType = PatientType;
            objData.VisitId = VisitId;
            objData.SubDeptId = SubDeptId;
            return objData.LN_WorkStatusReportServices();
        }
        public DataTable LN_GetAntibioticDetails()
        {
            objData.Location = Location;
            objData.PvrId = PvrId;
            objData.PatientType = PatientType;
            return objData.LN_GetAntibioticDetails();
        }
        //public bool LN_SaveCultureDetails()
        //{
        //    objData.Location = Location;
        //    objData.Transaction = Transaction;
        //    objData.ServiceId = ServiceId;
        //    objData.VisitId = VisitId;
        //    objData.Specimen = Specimen;
        //    objData.WCells = WCells;
        //    objData.RCells = RCells;
        //    objData.Epehtelial = Epehtelial;
        //    objData.Organism = Organism;
        //    objData.ColorCount = ColorCount;
        //    objData.LabId = LabId;
        //    objData.PatientType = PatientType;
        //    objData.PvrId = PvrId;

        //    return objData.LN_SaveCultureDetails();
        //}
        //public bool LN_SaveAntibioticDetails()
        //{
        //    objData.Location = Location;
        //    objData.Transaction = Transaction;
        //    objData.VisitId = VisitId;
        //    objData.ServiceId = ServiceId;
        //    objData.AntibioticId = AntibioticId;
        //    objData.Result = Result;
        //    objData.LabId = LabId;
        //    objData.Strength = Strength;
        //    objData.RecordCount = RecordCount;
        //    objData.PatientType = PatientType;
        //    objData.PvrId = PvrId;
        //    return objData.LN_SaveAntibioticDetails();
        //}
        public DataTable LN_GetVerifiedServices()
        {
            objData.Location = Location;
            objData.PatientType = PatientType;
            objData.VisitId = VisitId;
            objData.Flag = Flag;
            objData.LabId = LabId;
            objData.SubDeptId = SubDeptId;
            return objData.LN_GetVerifiedServices();
        }
        public DataTable LN_GetBarcodeWiseServices()
        {
            objData.Location = Location;
            objData.PatientType = PatientType;
            objData.VisitId = VisitId;
            objData.LabId = LabId;
            objData.Flag = Flag;
            objData.SubDeptId = SubDeptId;
            return objData.LN_GetBarcodeWiseServices();
        }
        public DataTable LN_GetDirectServices()
        {
            objData.PatientType = PatientType;
            objData.Location = Location;
            objData.VisitId = VisitId;
            objData.Flag = Flag;
            objData.SubDeptId = SubDeptId;
            objData.LabId = LabId;
            return objData.LN_GetDirectServices();
        }
        public DataTable LN_GetDescriptiveResult()
        {
            objData.Location = Location;
            objData.PatientType = PatientType;
            objData.VisitId = VisitId;
            objData.SubDeptId = SubDeptId;
            objData.RequestId = RequestId;
            return objData.LN_GetDescriptiveResult();
        }
        public DataTable LN_GetNonDescriptiveResult()
        {
            objData.Location = Location;
            objData.PatientType = PatientType;
            objData.VisitId = VisitId;
            objData.CategoryId = CategoryId;
            objData.ServiceId = ServiceId;
            objData.RequestId = RequestId;
            return objData.LN_GetNonDescriptiveResult();
        }
        public DataSet LN_GetCultureResult()
        {
            objData.Location = Location;
            objData.VisitId = VisitId;
            objData.ServiceId = ServiceId;
            objData.PatientType = PatientType;
            objData.RequestId = RequestId;
            return objData.LN_GetCultureResult();
        }
        public DataRow LN_DateTimeDetails()
        {
            objData.Location = Location;
            objData.RequestId = RequestId;
            objData.ServiceId = ServiceId;
            objData.PatientType = PatientType;
            objData.SubDeptId = SubDeptId;
            return objData.LN_DateTimeDetails();
        }
        public DataTable LN_GetSubDepartents()
        {
            return objData.LN_GetSubDepartents();
        }

        public DataTable LN_GetServices()
        {
            objData.Location = Location;
            objData.RequestId = RequestId;
            objData.PatientType = PatientType;
            objData.SubDeptId = SubDeptId;
            objData.VisitId = VisitId;
            objData.Flag = Flag;
            return objData.LN_GetServices();
        }

        public bool LN_UpdateSampleReceive()
        {
            objData.dtServices = dtServices;
            objData.PatientType = PatientType;
            objData.Barcode = Barcode;
            objData.UserId = UserId;
            objData.Transaction = Transaction;
            return objData.LN_UpdateSampleReceive();
        }

        public bool LN_UpdateSampleReceive_New()
        {
            objData.VisitId = VisitId;
            objData.dtServices = dtServices;
            objData.dtRecServices = dtRecServices;
            objData.PatientType = PatientType;
            objData.Barcode = Barcode;
            objData.UserId = UserId;
            objData.Transaction = Transaction;
            if(objData.CheckFeatureRequired(79)==1)
            {
                return objData.Phlebotomy_LN_UpdateSampleReceive_New();
            }
            return objData.LN_UpdateSampleReceive_New();
        }
        public DataTable LN_VistDetailsForPrint()
        {
            objData.Location = Location;
            objData.PatientType = PatientType;
            objData.HospitalNo = HospitalNo;
            objData.VisitId = VisitId;
            objData.VisitDate = VisitDate;
            objData.Barcode = Barcode;
            objData.FirstName = FirstName;
            objData.PhoneNumber = PhoneNumber;
            return objData.LN_VistDetailsForPrint();
        }
        public DataTable LN_VistDetailsForBarcodePrint()
        {
            objData.Location = Location;
            objData.PatientType = PatientType;
            objData.HospitalNo = HospitalNo;
            objData.VisitId = VisitId;
            objData.VisitDate = VisitDate;
            objData.Barcode = Barcode;
            objData.FirstName = FirstName;
            objData.PhoneNumber = PhoneNumber;
            return objData.LN_VistDetailsForBarcodePrint();
        }
        public DataTable LN_WorkOverdueReport()
        {
            objData.Location = Location;
            objData.PatientType = PatientType;
            objData.FromDate = FromDate;
            objData.ToDate = ToDate;
            objData.SubDeptId = SubDeptId;
            objData.ServiceId = ServiceId;
            return objData.LN_WorkOverdueReport();
        }
        public DataTable selectOutsideLabDetails()
        {
            SetProperties();
            return objData.selectOutsideLabDetails();
        }
        
        public DataTable LN_LabRackSlotDetails()
        {
            objData.Flag = Flag;
            objData.SlotId = SlotId;
            objData.Slot = Slot;
            objData.BarCode = BarCode;
            objData.SavedBy = SavedBy;
            objData.LabRackSlotId = LabRackSlotId;
            return objData.LN_LabRackSlotDetails();
        }

        public DataTable LN_LabApprovedServiceDetails()
        {
            objData.Flag = Flag;
            objData.LabId = LabId;
            objData.PatientType = PatientType;
            objData.BarCode = BarCode;
            objData.HospNo = HospNo;
            if(objData.CheckFeatureRequired(79)==1)
                {
                return objData.Phlebotomy_LN_LabApprovedServiceDetails();
            }
            return objData.LN_LabApprovedServiceDetails();
        }

        public DataSet LN_LabApprovedServiceDetail()
        {
            objData.Flag = Flag;
            objData.LabId = LabId;
            objData.PatientType = PatientType;
            objData.BarCode = BarCode;
            return objData.LN_LabApprovedServiceDetail();
        }

        public DataTable LN_LabRejectedServiceDetails()
        {
            objData.Flag = Flag;
            objData.VisitId = VisitId;
            objData.PvrId = PvrId;
            objData.ServiceId = ServiceId;
            objData.PatientType = PatientType;
            objData.SavedBy = BarCode;
            objData.Remark = Remark;
            objData.Status = Status;
            return objData.LN_LabRejectedServiceDetails();
        }

        public DataTable LN_LabServiceReportDetails_New()
        {
            objData.Flag = Flag;
            objData.FromDate = FromDate;
            objData.ToDate = ToDate;
            objData.HospNo = HospNo;
            objData.PatientType = PatientType;
            objData.Status = Status;
            return objData.LN_LabServiceReportDetails_New();
        }
        //public bool insertOutsideLabDetails()
        //{
        //    SetProperties();
        //    return objData.insertOutsideLab();
        //}
        #endregion

        #region LDM
        public bool LDM_SaveLabServices()
        {
            SetProperties();
            return objData.LDM_SaveLabServices();
        }
        public DataRow LDM_GetLabTestStatus()
        {
            objData.RequestId = RequestId;
            objData.ServiceId = ServiceId;
            return objData.LDM_GetLabTestStatus();
        }

        public DataTable LDM_GetLabTestResult()
        {
            objData.ServiceId = ServiceId;
            objData.RequestId = RequestId;
            objData.IsNoDescriptive = IsNoDescriptive;
            return objData.LDM_GetLabTestResult();
        }

        public bool LDM_ResultReceived()
        {
            objData.Transaction = Transaction;
            objData.RequestId = RequestId;
            objData.ServiceId = ServiceId;

            return objData.LDM_ResultReceived();
        }
        public DataTable LDM_GetAllResult()
        {
            objData.RequestId = RequestId;
            objData.ServiceId = ServiceId;
            return objData.LDM_GetAllResult();
        }

        public DataTable LDM_GetRequestDetails()
        {
            objData.Barcode = Barcode;
            objData.RequestId = RequestId;
            return objData.LDM_GetRequestDetails();
        }


        public DataRow LDM_GetResultDetails()
        {
            objData.RequestId = RequestId;
            objData.ServiceId = ServiceId;
            return objData.LDM_GetResultDetails();
        }
        public DataTable LDM_GetBarcodeData()
        {
            objData.Barcode = Barcode;
            return objData.LDM_GetBarcodeData();
        }

        #endregion

        #region Histo Cyto

        public bool SaveHistopathResult()
        {
            try
            {
                objData.Transaction = Transaction;
                objData.RequestId = RequestId;
                objData.ServiceId = ServiceId;
                objData.PatientType = PatientType;
                objData.HospitalNo = HospitalNo;
                objData.NatofSpec = NatofSpec;
                objData.DateofProc = DateofProc;
                objData.DateofRcpt = DateofRcpt;
                objData.Fixative = Fixative;
                objData.Summary = Summary;
                objData.GrossExam = GrossExam;
                objData.MicroScopic = MicroScopic;
                objData.Diagnosis = Diagnosis;
                objData.Comments = Comments;
                objData.DoctorId = DoctorId;
                objData.UserId = UserId;
                objData.AccNo = AccNo;
                return objData.SaveHistopathResult();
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
                objData.Transaction = Transaction;
                objData.RequestId = RequestId;
                objData.ServiceId = ServiceId;
                objData.PatientType = PatientType;
                objData.HospitalNo = HospitalNo;
                objData.NatofSpec = NatofSpec;
                objData.DateofProc = DateofProc;
                objData.DateofRcpt = DateofRcpt;
                objData.Fixative = Fixative;
                objData.Specimen = Specimen;
                objData.PrevCyto = PrevCyto;
                objData.Summary = Summary;
                objData.Diagnosis = Diagnosis;
                objData.GrossExam = GrossExam;
                objData.GrossExam1 = GrossExam1;
                objData.GrossExam2 = GrossExam2;
                objData.GrossExam3 = GrossExam3;
                objData.Slides = Slides;
                objData.Slides1 = Slides1;

                objData.MicroScopic = MicroScopic;
                objData.Interpret = Interpret;
                objData.Comments = Comments;
                objData.DoctorId = DoctorId;
                objData.UserId = UserId;
                objData.AccNo = AccNo;
                return objData.SaveCytopathResult();
            }

            catch
            {
            }
            return false;
        }

        public DataTable GetHistopathResult()
        {
            objData.ServiceId = ServiceId;
            objData.RequestId = RequestId;
            return objData.GetHistopathResult();

        }

        public DataTable GetCytopathResult()
        {
            objData.ServiceId = ServiceId;
            objData.RequestId = RequestId;
            return objData.GetCytopathResult();

        }
        public long SaveUploadedImage()
        {
            long ImageKey = 0;
            objData.Transaction = Transaction;
            objData.ServiceId = ServiceId;
            objData.RequestId = RequestId;
            objData.Image = Image;
            objData.FileName = FileName;
            objData.ContentType = ContentType;
            objData.FileSize = FileSize;
            objData.CabriImageKey = CabriImageKey;
            ImageKey = objData.SaveUploadedImage();
            return ImageKey;
        }
        public DataTable GetAttachedFiles()
        {
            objData.ServiceId = ServiceId;
            objData.ImageId = ImageId;
            objData.RequestId = RequestId;
            return objData.GetAttachedFiles();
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
        //        objData.FirstName = FirstName;
        //        objData.VisitId = VisitId;
        //        objData.HospitalNo = HospitalNo;
        //        objData.VoucherType = VoucherType;
        //        objData.VoucherNo = VoucherNo;
        //        objData.dtServices = dtServices;
        //        objData.Transaction = Transaction;
        //        ReturnKey= objData.SharjahSampleLabInvoice();
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //    finally
        //    {

        //    }
        //    return ReturnKey;
        //}

        #endregion

        #region PDF Files
        public DataTable GetLabResultPDFFiles()
        {
            DataTable dt = new DataTable();

            try
            {
                objData.PatientType = PatientType;
                objData.VisitId = VisitId;
                objData.LabId = LabId;
                dt = objData.GetLabResultPDFFiles();
            }
            catch
            { }
            return dt;
        }
        #endregion

        #region cabri
        public long InsertPatientDetailsCabri()
        {
            objData.FileNo = FileNo;
            objData.ReffferalId = ReffferalId;
            objData.HospNo = HospNo;
            objData.FirstName = FirstName;
            objData.MiddleName = MiddleName;
            objData.LastName = LastName;
            objData.sex = sex;
            objData.cabDOB = cabDOB;
            objData.EmailId = EmailId;
            objData.PhoneNumber = PhoneNumber;
            objData.Mobile = Mobile;
            objData.NationId = NationId;
            objData.EmiratesId = EmiratesId;
            objData.CreatedBy = CreatedBy;
            objData.Transaction = Transaction;
            return objData.InsertPatientDetailsCabri();
        }

        public Int64 SaveTestRequest()
        {
            objData.FileNo = FileNo;
            objData.DocName = DocName;
            objData.CreatedBy = CreatedBy;
            objData.ReffferalId = ReffferalId;
            objData.VisitId = VisitId;
            objData.PatientType = PatientType;
            objData.Transaction = Transaction;
            return objData.SaveTestRequest();
        }
        public DataTable LN_SaveHisTestServices(ref int RetVal)
        {
            objData.Transaction = Transaction;
            objData.RequestId = RequestId;
            objData.FileNo = FileNo;
            objData.dtServices = dtServices;
            objData.CreatedBy = CreatedBy;
            objData.CounterNo = CounterNo;
            objData.VisitId = VisitId;
            objData.PatientType = PatientType;
            objData.DocName = DocName;
            return objData.LN_SaveHisTestServices(ref RetVal);
        }


        public DataTable GetAllRequestedTestDtls()
        {
            try
            {
                objData.Flag = Flag;
                objData.RequestId = RequestId;
            }
            catch
            {
            }
            return objData.GetRequestedTestFullExtDetails();
        }
        public DataTable GetRequestedTestApprovalDetails()
        {
            try
            {
                objData.Flag = Flag;
                objData.RequestDetIds = RequestDetIds;
            }
            catch
            {
            }
            return objData.GetRequestedTestApprovalDetails();
        }

        public int SaveInvoice()
        {
            objData.Flag = Flag;
            objData.GrossAmount = GrossAmount;
            objData.Discount = Discount;
            objData.CopayAmount = CopayAmount;
            objData.FixedAmount = FixedAmount;
            objData.NetAmount = NetAmount;
            objData.AccountClose = AccountClose;
            objData.ReffferalId = ReffferalId;
            objData.ChequeNo = ChequeNo;
            objData.Remarks = Remarks;
            objData.CounterNo = CounterNo;
            objData.CreatedBy = CreatedBy;
            objData.RequestId = RequestId;
            objData.RequestDetIds = RequestDetIds;
            objData.Transaction = Transaction;
            return objData.SaveInvoice();
        }

        public bool LN_SaveApprovedServices()
        {
            objData.RequestsetId = RequestsetId;
            objData.UserId = UserId;
            objData.LabId = LabId;
            //objData.Transaction = Transaction;
            return objData.LN_SaveApprovedServices();
        }

        public DataTable GetJobList(string sampleStatus)
        {
            objData.FromDate = FromDate;
            objData.ToDate = ToDate;
            return objData.GetJobList(sampleStatus);
        }
        public DataTable LN_GetLabRequestBarcode()
        {
           
            objData.PatientType = PatientType;
            objData.LabId = LabId;
            
            return objData.LN_GetLabRequestBarcode();
        }


        #endregion


        #region "Blood Bank"
        public DataTable BBank_GetservicesforLab()
        {
            objData.Location = Location;
            objData.PatientType = PatientType;
            objData.HospitalNo = HospitalNo;
            objData.VisitId = VisitId;
            objData.VisitDate = VisitDate;
            objData.Flag = Flag;
            return objData.BBank_GetservicesforLab();
        }
        public int BBank_LabtoDoctorIntimation()
        {

            objData.Location = Location;
            objData.VisitId = VisitId;
            objData.PvrId = PvrId;
            objData.ServiceId = ServiceId;
            objData.Flag = Flag;
            objData.Remarks = Remarks;
            objData.UserId = UserId;
            objData.BBankReqDetailId = BBankReqDetailId;
            return objData.BBank_LabtoDoctorIntimation();
        }
        public DataTable BBank_GetLabWorkListReport()
        {
            objData.Location = Location;
            objData.FromDate = FromDate;
            return objData.BBank_GetLabWorkListReport();
        }
        public DataTable GetBloodGroups()
        {
            objData.Location = Location;
            return objData.GetBloodGroups();
        }
        public DataTable GetPVRDetails()
        {
            objData.Location = Location;
            objData.PvrId = PvrId;
            return objData.GetPVRDetails();
        }
        public DataTable GetBloodStock()
        {
            objData.Location = Location;
            objData.ServiceId = ServiceId;
            return objData.GetBloodStock();
        }
        public double GetBBankServiceAmount()
        {
            objData.Location = Location;
            objData.ServiceId = ServiceId;
            return objData.GetBBankServiceAmount();
        }
        public DataTable BBank_GetStockStatus()
        {
            objData.Location = Location;
            objData.ServiceId = ServiceId;
            return objData.BBank_GetStockStatus();
        }
        public DataTable BBANK_SERVICEDISPLAY()
        {
            objData.Location = Location;
            return objData.BBANK_SERVICEDISPLAY();
        }
        public DataSet BBank_GetApprovedLabServices()
        {
            objData.Location = Location;
            objData.PatientType = PatientType;
            objData.VisitId = VisitId;
            return objData.BBank_GetApprovedLabServices();
        }
        public DataTable BBank_GetPendingLabServices()
        {
            objData.Location = Location;
            objData.PatientType = PatientType;
            objData.Flag = Flag;
            objData.VisitId = VisitId;
            return objData.BBank_GetPendingLabServices();
        }
        public DataTable BBank_GetServiceReqStatus()
        {
            objData.Location = Location;
            objData.HospitalNo = HospitalNo;
            objData.IPNo = IPNo;
            objData.ServiceId = ServiceId;
            return objData.BBank_GetServiceReqStatus();
        }
        public int BBank_CancelServiceRequest()
        {
            objData.Location = Location;
            objData.HospitalNo = HospitalNo;
            objData.PvrId = PvrId;
            objData.ServiceId = ServiceId;
            return objData.BBank_CancelServiceRequest();
        }
        public DataTable GetBBankCancelDetails()
        {
            objData.Location = Location;
            objData.HospitalNo = HospitalNo;
            objData.IPNo = IPNo;
            objData.Flag = Flag;
            objData.BBankReqDetailId = BBankReqDetailId;
            objData.ServiceId = ServiceId;
            return objData.GetBBankCancelDetails();
        }
        public Int64 BBank_RequestCancel()
        {
            objData.Location = Location;
            objData.HospitalNo = HospitalNo;
            objData.IPNo = IPNo;
            objData.Flag = Flag;
            objData.BBankReqDetailId = BBankReqDetailId;
            objData.ServiceId = ServiceId;
            objData.PvrId = PvrId;
            objData.IsConfirmed = IsConfirmed;
            objData.UserId = UserId;
            objData.Remarks = Remarks;
            objData.IsActive = IsActive;
            return objData.BBank_RequestCancel();
        }
        public bool BBank_SaveApproveServices()
        {
            objData.Location = Location;
            objData.Transaction = Transaction;
            objData.VisitId = VisitId;
            objData.PatientType = PatientType;
            objData.ApptTime = ApptTime;
            objData.UserId = UserId;
            objData.LabId = LabId;
            objData.dtServices = dtServices;
            objData.dtBBank = dtBBank;
            objData.Barcode = Barcode;
            return objData.BBank_SaveApproveServices();
        }

        public bool BBank_UpdateSampleReceive()
        {
            objData.Location = Location;
            objData.Transaction = Transaction;
            objData.PatientType = PatientType;
            objData.Barcode = Barcode;
            objData.UserId = UserId;
            objData.dtServices = dtServices;
            return objData.BBank_UpdateSampleReceive();

        }
        public int BBank_ValidateBarcodeGeneration()
        {
            objData.Location = Location;
            objData.IPNo = IPNo;
            return objData.BBank_ValidateBarcodeGeneration();
        }
        public DataTable BBank_GetRequestswithoutBGroup()
        {
            objData.Location = Location;
            objData.BBankReqDetailId = BBankReqDetailId;
            return objData.BBank_GetRequestswithoutBGroup();
        }
        public int BBank_UpdateRequestwithBGroup()
        {
            objData.Location = Location;
            objData.BBankReqDetailId = BBankReqDetailId;
            objData.BGroupId = BGroupId;
            objData.UserId = UserId;
            return objData.BBank_UpdateRequestwithBGroup();
        }
        public int BBank_UpdateCrossmatchStatus()
        {
            objData.Location = Location;
            objData.BBankReqDetailId = BBankReqDetailId;
            objData.Remarks = Remarks;
            objData.IsCrossMatchReq = IsCrossMatchReq;
            objData.UserId = UserId;
            return objData.BBank_UpdateCrossmatchStatus();
        }
        public DataTable BBank_GetDetailsForCrossMatchUpdate()
        {
            objData.Location = Location;
            objData.BBankReqDetailId = BBankReqDetailId;
            return objData.BBank_GetDetailsForCrossMatchUpdate();
        }
        public DataTable GetLabIntimationReport()
        {
            objData.Location = Location;
            objData.FromDate = FromDate;
            objData.ToDate = ToDate;
            return objData.GetLabIntimationReport();
        }
        public DataTable GetCancelledServiceDetails()
        {
            objData.Location = Location;
            objData.FromDate = FromDate;
            objData.ToDate = ToDate;
            return objData.GetCancelledServiceDetails();
        }

        public DataTable GetIntimationStatus()
        {

            return objData.GetIntimationStatus();
        }
        #endregion

    }
}
