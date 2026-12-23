using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Data.SqlClient;
using System.Text;
using GMCLab_BL;

public partial class Reports_CytopathologyReportPrint : System.Web.UI.Page
{

    Common_BL objComm = new Common_BL();
    User_BL objUser = new User_BL();
    Lab_BL objLab = new Lab_BL();
    private int Verified;
    private long VisitID;
    private short PType;
    private short IsPrint;
    private int ServiceId;
    private int SubDeptId;
    private long RequestId;
    string Location;
    protected void Page_Load(object sender, EventArgs e)
    {

        Verified = Convert.ToInt32(Request["ver"]);
        VisitID = Convert.ToInt64(Request["Vid"]);
        PType = Convert.ToInt16(Request["PType"]);
        IsPrint = Convert.ToInt16(Request["isprint"]);
        imgF.Visible = false;
        imgS.Visible = false;
        RequestId = Convert.ToInt64(Request["lid"]);
        ServiceId = Convert.ToInt32(Request["servid"]);
        imgF.Visible = false;
        imgF.Visible = false;
        Location = ConfigurationManager.AppSettings["LabLocation"].ToString();
        if (Session["UserId"] == null || Session["UserId"].ToString() == "")
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("window.close();");
            ClientScript.RegisterClientScriptBlock(this.GetType(), "CloseWindowScript", sb.ToString(), true);
            return;
        }
        
        if (!IsPostBack)
        {
            if (IsPrint == 1)
            {
                btnVerify.Visible = false;
                btnClose.Visible = false;
             
            }
           
            BindReportDetails();
            fillPatientDetails();
            fillDateTimeDetails();
            BindFiles();
           
        }
    }
    private void BindFiles()
    {
        
        imgF.Visible = false;
        imgS.Visible = false;
        objLab.ServiceId = ServiceId;
        objLab.RequestId = RequestId;
        DataTable dt = objLab.GetAttachedFiles();
        if (dt.Rows.Count > 0)
        {
            imgF.Visible = true;
            imgF.Src = "../Transactions/FileDownload.aspx?Pkey=" + dt.Rows[0]["ImageKey"].ToString()+"&TIME="+DateTime.Now;
            if (dt.Rows.Count > 1)
            {
                imgS.Visible = true;
                imgS.Src = "../Transactions/FileDownload.aspx?Pkey=" + dt.Rows[1]["ImageKey"].ToString() + "&TIME=" + DateTime.Now;
            }
        }
         
    }
    
    private void fillPatientDetails()
    {
        objLab.VisitId = VisitID;
        objLab.PatientType = PType;
        objLab.Location = Location;
        DataRow drPatient = objLab.LN_PatientDetails();
        if (drPatient != null)
        {

            lblPatname.Text = drPatient["PatientName"].ToString();
            lblDoctor.Text = drPatient["Doctor"].ToString();
            // lblReportDate.Text = string.Format("{0:dd-MMM-yyyy}", Convert.ToDateTime(drPatient["RequestDate"]));
            lblFileNo.Text = drPatient["PatientNo"].ToString();
            lblSex.Text = drPatient["Gender"].ToString();
            TimeSpan ts = DateTime.Now - Convert.ToDateTime(drPatient["DOB"]);
            lblage.Text = (ts.Days / 360).ToString();
            // // lblAccessNo.Text = drPatient["AccNo"].ToString();
            // lblCompany.Text = drPatient["Company"].ToString();


        }


    }
    public void BindReportDetails()
    {
        DataTable dt = new DataTable();
        objLab.ServiceId = ServiceId;
        objLab.RequestId = RequestId;
        dt = objLab.GetCytopathResult();
        if (dt.Rows.Count > 0)
        {
            DataRow dr = dt.Rows[0];

            lblNatofspecimen.Text = dr["NatofSpec"].ToString();
            lbldateofProc.Text = Convert.ToDateTime(dr["DateofProc"]).ToShortDateString();
            lbldateofRecp.Text = Convert.ToDateTime(dr["DateofRcpt"]).ToShortDateString();
            lblfixative.Text = dr["Fixative"].ToString();
            lblspecimen.Text = dr["Specimen"].ToString();
            lblPrevCyto.Text = dr["PrevCyto"].ToString();
            lblsummary.Text = dr["Summary"].ToString();
            lblDiagnosis.Text = dr["Diagnosis"].ToString();
            if (dr["GrossExam1"].ToString() == "1")
            {
                Tbl_GrossExam1.Visible = true;
            }
            else
                Tbl_GrossExam1.Visible = false;
            if (dr["GrossExam2"].ToString() == "1")
            {
                Tbl_GrossExam2.Visible = true;
                lblSlides.Text = dr["slides"].ToString();
                lblSlides1.Text = dr["slides1"].ToString();
            }
            else
                Tbl_GrossExam2.Visible = false;
            if (dr["GrossExam3"].ToString() == "1")
            {
                Tbl_GrossExam3.Visible = true;
                lblGrossExam3.Text = dr["GrossExam"].ToString().Trim();
            }
            else
            {
                Tbl_GrossExam3.Visible = false;
            }
            lblComments.Text = dr["Comment"].ToString().Trim();
            lblmicro.Text = dr["MicroScopic"].ToString().Trim();
            lblInterp.Text = dr["Interpret"].ToString();
            lblPathologist.Text = dr["pathologistname"].ToString();
            lblCytoNo.Text = dr["accessionNo"].ToString();
            lblDupCytoNo.Text = dr["accessionNo"].ToString();
        }
    }

    private void fillDateTimeDetails()
    {
        objLab.Location = Location;
        objLab.RequestId = RequestId;
        objLab.ServiceId = ServiceId;
        objLab.SubDeptId = 0;
        objLab.PatientType = PType;
        DataRow dr = objLab.LN_DateTimeDetails();
        if (dr["approvedon"].ToString() != "")
            lblCollectDt.Text = String.Format("{0:dd-MMM-yyyy hh:mm:ss}", dr["approvedon"]);
        else
            lblCollectDt.Text = "-";
        if (dr["approvedon"].ToString() != "")
            lblReceiveDt.Text = String.Format("{0:dd-MMM-yyyy hh:mm:ss}", dr["approvedon"]);
        lblReceiveDt.Text = "-";
        if (dr["resultdate"].ToString() != "")
            lblResultDt.Text = String.Format("{0:dd-MMM-yyyy hh:mm:ss}", dr["resultdate"]);
        else
            lblResultDt.Text = String.Format("{0:dd-MMM-yyyy hh:mm:ss}", DateTime.Now);
        if (dr["hodverifydate"].ToString() != "")
            lblVerificationDt.Text = String.Format("{0:dd-MMM-yyyy hh:mm:ss}", dr["hodverifydate"]);
        else
            lblVerificationDt.Text = "-";
        if (dr["printdate"].ToString() != "")
            lblReportDate.Text = string.Format("{0:dd-MM-yyyy hh:mm:ss}", Convert.ToDateTime(dr["printdate"]));
        else
            lblReportDate.Text = "-";

        //--NEW CODE ADDED ON 21-3-2013
        if (dr["receiveddate"].ToString() != "")
            lblReceiveDt.Text = String.Format("{0:dd-MMM-yyyy hh:mm:ss}", dr["receiveddate"]);
        else
            lblReceiveDt.Text = "-";
        //-----------------------------

        if (objUser.UserId != "")
        {
            lblApprovedBy.Text = dr["resultby"].ToString();
        }
        if (objUser.UserId != "")
        {
            lblVerifiedBy.Text = dr["hodverifyby"].ToString();
        }
    }
    //private void BindAttachedCodes()
    //{

    //    objCytoHisto.CategoryId = 0;
    //    objCytoHisto.RequestDetId = RequestDetId;
    //    objCytoHisto.TestId = TestId;
    //    objCytoHisto.Flag = 1;
    //    gvCode.DataSource = objCytoHisto.GetAttachedLabCodes();
    //    gvCode.DataBind();
    //}
    protected void btnVerify_Click(object sender, EventArgs e)
    {
        /*
        objLab.Flag = 2;
        objLab.LabId = LabId;
        objLab.UserId = Convert.ToInt32(Session["UserId"]);
        objLab.TestId = TestId;
        bool IsSaved = true;

        HospitalDataMove objhspdMove = new HospitalDataMove();

        long.TryParse(hdHISHospNo.Value, out objhspdMove.HISHospNo);
        long.TryParse(hdHISVisitNo.Value, out objhspdMove.HISVisitNo);
        long.TryParse(hdHISLabId.Value, out objhspdMove.HISLabId);
        objhspdMove.CompanyId = Convert.ToInt16(hdCompanyId.Value);
        objhspdMove.HISVisitType = Convert.ToInt16(hdHISVisitType.Value);
        if (objhspdMove.HISHospNo > 0 && objhspdMove.HISVisitNo > 0)
        {
            long retval = objhspdMove.CytolagyResulttMoving(TestId, LabId, RequestId, RequestDetId);
            if (retval <= 0)
                IsSaved = false;
        }
        if (IsSaved)
        {

            if (!objLab.LN_LabResultFlagChange())
            {
                IsSaved = false;
            }
        }
        if (IsSaved)
        {
            btnVerify.Visible = false;
            lblMessage.Text = "Verified Successfully..";
            Response.Redirect("~/Transactions/HodVerificationServices.aspx?RE=1");
        }
        else
        {
            lblMessage.Text = "Error occured while doing verification..";
        }
         * */
    }
    protected void btnClose_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/Transactions/HodVerificationServices.aspx?RE=1");
    }
}
