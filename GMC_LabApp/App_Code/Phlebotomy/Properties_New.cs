using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
namespace GMCLab_DL
{
    public class Properties_New : DataAccess
    {
        public Properties_New() : base() { }
        public Properties_New(string Cnstr) : base(Cnstr) { }

        Int16 _IsUrgent = 0;

        public Int16 IsUrgent
        {
            get
            {
                return _IsUrgent;
            }
            set
            { _IsUrgent = value; }
        }
        public int MinVal
        {
            get;
            set;
        }
        public int MaxVal
        {
            get;
            set;
        }
        public int PriceListId
        {
            get;
            set;
        }
        public int CardNo
        {
            get;
            set;
        }
        public DateTime CardExpDate
        {
            get;
            set;
        }
        public DateTime SampleCollectionDate
        {
            get;
            set;
        }
        public int Age
        {
            get;
            set;
        }
        public int ClientCode
        {
            get;
            set;
        }
        public bool IsActive
        {
            get;
            set;
        }
        public int FileId
        {
            get;
            set;
        }
        public string Screen
        {
            get;
            set;
        }
        public string Range
        {
            get;
            set;
        }
        public int MachineId
        {
            get;
            set;
        }
        public string Remark
        {
            get;
            set;
        }
        public string ConnectionString
        {
            get;
            set;
        }
        public Int64 HospitalNo
        {
            get;
            set;
        }
        public Int64 VisitId
        {
            get;
            set;
        }
        public Int64 CashAmt
        {
            get;
            set;
        }
        public Int64 CreditCardAmt
        {
            get;
            set;
        }
        public Int64 PvrId
        {
            get;
            set;
        }
        public Int64 LabId
        {
            get;
            set;
        }
        public Int16 OutLabId
        {
            get;
            set;
        }
        public string UserId
        {
            get;
            set;
        }
        public string VisitDate
        {
            get;
            set;
        }
        public Int16 PatientType
        {
            get;
            set;
        }
        public Int16 Flag
        {
            get;
            set;
        }
        public string ApptTime
        {
            get;
            set;
        }
        public string FirstName
        {
            get;
            set;
        }
        public string MiddleName
        {
            get;
            set;
        }
        public string LastName
        {
            get;
            set;
        }
        public DateTime DOB
        {
            get;
            set;
        }
        public int ServiceId
        {
            get;
            set;
        }
        public string ServiceName
        {
            get;
            set;
        }
        public string Password
        {
            get;
            set;
        }
        public short Gender
        {
            get;
            set;
        }
        public Int64 RequestId
        {
            get;
            set;
        }
        public Int64 RequestsetId
        {
            get;
            set;
        }
        public string RequestDate
        {
            get;
            set;
        }
        public int RetId
        {
            get;
            set;
        }

        public Int64 ResultId
        {
            get;
            set;
        }
        public string TestCode
        {
            get;
            set;
        }
        public string Result
        {
            get;
            set;
        }
        public int trf
        {
            get;
            set;
        }
        public string Unit
        {
            get;
            set;
        }
        public int RangeFrom
        {
            get;
            set;
        }
        public int RangeTo
        {
            get;
            set;
        }
        public Int16 IsCulture
        {
            get;
            set;
        }
        public string ResultDate
        {
            get;
            set;
        }
        public string LastResultDate
        {
            get;
            set;
        }
        public string Barcode
        {
            get;
            set;
        }
        public Int16 IsCanceled
        {
            get;
            set;
        }
        public string Comments
        {
            get;
            set;
        }
        public string InsertedDate
        {
            get;
            set;
        }
        public string ReceivedDate
        {
            get;
            set;
        }
        public Int16 IsReceived
        {
            get;
            set;
        }
        public bool IsNoDescriptive
        {
            get;
            set;
        }
        public Transactions_DL Transaction
        {
            get;
            set;
        }
        public String LDMFileNo
        {
            get;
            set;
        }
        public int CategoryId
        {
            get;
            set;
        }
        public string Fields
        {
            get;
            set;
        }
        public string RequestDetIds
        {
            get;
            set;
        }
        public string TableName
        {
            get;
            set;
        }
        public string Condition
        {
            get;
            set;
        }
        public string UType
        {
            get;
            set;
        }
        public string FileName
        {
            get;
            set;
        }
        public string Location
        {
            get;
            set;
        }
        public bool HasMachineValues
        {
            get;
            set;
        }
        public DateTime FromDate
        {
            get;
            set;
        }
        public DateTime ToDate
        {
            get;
            set;
        }
        public string WCells
        {
            get;
            set;
        }
        public string RCells
        {
            get;
            set;
        }
        public string Epehtelial
        {
            get;
            set;
        }
        public string Organism
        {
            get;
            set;
        }
        public string ColorCount
        {
            get;
            set;
        }
        public string Specimen
        {
            get;
            set;
        }
        public int RecordCount
        {
            get;
            set;
        }
        public int AntibioticId
        {
            get;
            set;
        }
        public string Strength
        {
            get;
            set;
        }
        public int SubDeptId
        {
            get;
            set;
        }
        public Int16 IsVerified
        {
            get;
            set;
        }
        public Int16 ResultType
        {
            get;
            set;
        }
        public Int16 IsPrinted
        {
            get;
            set;
        }
        public string PhoneNumber
        {
            get;
            set;
        }
        public string EmailId
        {
            get;
            set;
        }
        public string Mobile
        {
            get;
            set;
        }
        public int FileNo
        {
            get;
            set;
        }
        public int ReffferalId
        {
            get;
            set;
        }
        public Int64 HospNo
        {
            get;
            set;
        }
        public string EmiratesId
        {
            get;
            set;
        }
        public int NationId
        {
            get;
            set;
        }
        public string sex
        {
            get;
            set;
        }
        public string cabDOB
        {
            get;
            set;
        }
        public int CreatedBy
        {
            get;
            set;
        }
        public string DocName
        {
            get;
            set;
        }
        public decimal GrossAmount
        {
            get;
            set;
        }
        public decimal Discount
        {
            get;
            set;
        }
        public decimal CopayAmount
        {
            get;
            set;
        }
        public decimal FixedAmount
        {
            get;
            set;
        }
        public Int16 AccountClose
        {
            get;
            set;
        }
        public decimal NetAmount
        {
            get;
            set;
        }
        public string ChequeNo
        {
            get;
            set;
        }
        public Int32 CounterNo
        {
            get;
            set;
        }
        public string Remarks
        {
            get;
            set;
        }
        public string NewPassword
        {
            get;
            set;
        }
        public string EmailID
        {
            get;
            set;
        }
        public string EmpiID
        {
            get;
            set;
        }
        public int SlotId
        {
            get;
            set;
        }
        public string Slot
        {
            get;
            set;
        }
        public string BarCode
        {
            get;
            set;
        }
        public string SavedBy
        {
            get;
            set;
        }
        public Int64 LabRackSlotId
        {
            get;
            set;
        }
        public Int16 Status
        {
            get;
            set;
        }

        public string DoctorMobileNo
        {
            get;
            set;
        }

        private string _NationalityCode = "";
        public string NationalityCode
        {
            get { return _NationalityCode; }
            set { _NationalityCode = value; }
        }

        private string _PassportNo = "";
        public string PassportNo
        {
            get { return _PassportNo; }
            set { _PassportNo = value; }
        }

        #region Integration Change

        string _PrevCyto = "";
        public string PrevCyto
        {
            get { return _PrevCyto; }
            set { _PrevCyto = value; }
        }

        string _NatofSpec = "";
        public string NatofSpec
        {
            get { return _NatofSpec; }
            set { _NatofSpec = value; }
        }

        public string DateofProc
        {
            get;
            set;
        }
        public string DateofRcpt
        {
            get;
            set;
        }

        public string Fixative
        {
            get;
            set;
        }


        public string Summary
        {
            get;
            set;
        }
        public string Diagnosis
        {
            get;
            set;
        }
        public string GrossExam
        {
            get;
            set;
        }
        public Int16 GrossExam1
        {
            get;
            set;
        }
        public Int16 GrossExam2
        {
            get;
            set;
        }
        public Int16 GrossExam3
        {
            get;
            set;
        }
        public string Slides
        {
            get;
            set;
        }
        public string Slides1
        {
            get;
            set;
        }
        public string MicroScopic
        {
            get;
            set;
        }
        public string Interpret
        {
            get;
            set;
        }
        int _DoctorId = 0;
        public int DoctorId
        {
            get { return _DoctorId; }
            set { _DoctorId = value; }
        }
        public string AccNo
        {
            get;
            set;
        }
        public byte[] Image
        {
            get;
            set;
        }

        public Int64 FileSize
        {
            get;
            set;
        }
        public string ContentType
        {
            get;
            set;
        }
        public Int32 CabriImageKey
        {
            get;
            set;
        }
        public Int32 ImageId
        {
            get;
            set;
        }
        #endregion

        #region SharjahInvoice
        // created on 25-Dec-2013
        public DataTable dtServices
        {
            get;
            set;
        }
        public DataTable dtRecServices
        {
            get;
            set;
        }
        public int VoucherType
        {
            get;
            set;
        }
        public Int64 VoucherNo
        {
            get;
            set;
        }

        #endregion

        #region "BBank"
        public Int64 IPNo
        {
            get;
            set;
        }
        //public string StoreLocation
        //{
        //    get;
        //    set;
        //}
        public Int64 BBankReqDetailId
        {
            get;
            set;
        }
        public Int16 IsConfirmed
        {
            get;
            set;
        }
        public Int16 IsCrossMatchReq
        {
            get;
            set;
        }
        public DataTable dtBBank
        {
            get;
            set;
        }
        public int BGroupId
        {
            get;
            set;
        }
        public string BGroup
        {
            get;
            set;
        }
        //public DateTime PurchaseDate
        //{
        //    get;
        //    set;
        //}
        //public DateTime ExpiryDate
        //{
        //    get;
        //    set;
        //}
        //public string Batch
        //{
        //    get;
        //    set;
        //}
        //public Int16 IsRequired
        //{
        //    get;
        //    set;
        //}
        public string ReqType
        {
            get;
            set;
        }
        public string DoneBy
        {
            get;
            set;
        }
        public DateTime DoneOn
        {
            get;
            set;
        }
        //public string CResult
        //{
        //    get;
        //    set;
        //}
        //public string PVRIDs
        //{
        //    get;
        //    set;
        //}
        public decimal Rate
        {
            get;
            set;
        }
        public decimal Qty
        {
            get;
            set;
        }

        #endregion

        public void BeginTransaction()
        {
            Transactions_DL obj = new Transactions_DL();
            obj.ConStr = ConnectionString;
            obj.BeginTransaction();
            Transaction = obj;
        }
        public void EndTransaction()
        {
            Transactions_DL obj = Transaction;
            obj.EndTransaction();
        }
        public void RollbackTransaction()
        {
            Transactions_DL obj = Transaction;
            obj.RollBackTransaction();
        }
    }
}
