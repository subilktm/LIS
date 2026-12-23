using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Configuration;
using System.Text;
using GMCLab_BL;

public partial class Reports_CultureResultPrint : System.Web.UI.Page
{
    Lab_BL objLab = new Lab_BL();
    Common_BL objComm = new Common_BL();
    Lab_BL objLDM = new Lab_BL(ConfigurationManager.ConnectionStrings["ConnstringLab"].ToString());
    User_BL objUser = new User_BL();
    private long VisitID;
    private short PType;
    private int ServiceId;
    private int SubDeptId;
    private short IsPrint;
    private int Verified;
    private long RequestId;
    private string Location;
    protected void Page_Load(object sender, EventArgs e)
    {
        Location = ConfigurationManager.AppSettings["LabLocation"].ToString();
        VisitID = Convert.ToInt64(Request["Vid"]);
        PType = Convert.ToInt16(Request["PType"]);
        ServiceId = Convert.ToInt32(Request["servid"]);
        SubDeptId = Convert.ToInt32(Request["subid"]);
        Verified = Convert.ToInt32(Request["ver"]);
        IsPrint = Convert.ToInt16(Request["isprint"]);
        RequestId = Convert.ToInt64(Request["lid"]);
        if (Session["UserId"] == null)
        {
            ClientScript.RegisterStartupScript(this.GetType(), "close", "<script>window.close();</script>");
        }
        objComm.UserId = Session["UserId"].ToString();
        objComm.FileName = "Reports/ReportReprint.aspx";
        if (!objComm.CheckUserRights())
        {
            objComm.FileName = "Transactions/HodVerification.aspx";
            if (!objComm.CheckUserRights())
            {
                Response.Redirect("../Exception.aspx?msgid=2");
            }
        }
        if (!IsPostBack)
        {

            fillPatientDetails();
            setPathologist(SubDeptId);
            fillServiceRequests();
            fillDateTimeDetails();
            //MICROSCOPIC PART FOR URINE CULTURE ONLY
            if (ServiceId != 412)
            {
                tblMicorscop.Visible = false;
            }
        }
    }
    private void setPathologist(int subdeptid)
    {
        switch (subdeptid)
        {
            case 29:
                lblPathologist.Text = "Dr. Sajit Khan";
                break;
            default:
                lblPathologist.Text = "Dr. Ishtiyaq Shaafie";
                break;
        }
    }
    private void fillDateTimeDetails()
    {
        objLab.Location = Location;
        objLab.RequestId = RequestId;
        objLab.ServiceId = ServiceId;
        objLab.PatientType = PType;
        objLab.SubDeptId = 0;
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
            lblResultDt.Text = "-";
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


        objLDM.RequestId = RequestId;
        objLDM.ServiceId = Convert.ToInt32(dr["serviceid"]);
        if (objUser.UserId != "")
        {
            lblApprovedBy.Text = dr["resultby"].ToString();
        }
        if (objUser.UserId != "")
        {
            lblVerifiedBy.Text = dr["hodverifyby"].ToString();
        }

        /*COMMENTED BY: SUBIL | COMMENTED ON : 21-3-2013
        DataRow drReceive = objLDM.LDM_GetSampleReceive();
        if (drReceive != null)
        {
            lblReceiveDt.Text = String.Format("{0:dd-MMM-yyyy hh:mm:ss}", drReceive["ReceivedDate"]);
        }
        */

    }
    private void fillPatientDetails()
    {
        objLab.VisitId = VisitID;
        objLab.PatientType = PType;
        objLab.Location = Location;

        DataRow drPatient = objLab.LN_PatientDetails();
        lblPatname.Text = drPatient["PatientName"].ToString();
        lblDoctor.Text = drPatient["Doctor"].ToString();
        lblReportDate.Text = string.Format("{0:dd-MM-yyyy}", Convert.ToDateTime(drPatient["VisitDate"]));
        lblFileNo.Text = drPatient["PatientNo"].ToString();
        lblSex.Text = drPatient["Gender"].ToString();
        TimeSpan ts = DateTime.Now - Convert.ToDateTime(drPatient["DOB"]);
        lblage.Text = (ts.Days / 360).ToString();


        objComm.TableName = "subdept";
        objComm.Fields = "subdeptname";
        objComm.Condition = "subdeptid=" + SubDeptId;
        lblSubDept.Text = objComm.GetCommonAll().Rows[0][0].ToString();

        objComm.TableName = "service";
        objComm.Fields = "servicename";
        objComm.Condition = "serviceid=" + ServiceId;
        lblServiceName.Text = objComm.GetCommonAll().Rows[0][0].ToString();

        objLab.SubDeptId = SubDeptId;
        objLab.ServiceId = ServiceId;
        objLab.IsNoDescriptive = true;
        objLab.RequestId = RequestId;
        DataTable dtRemarks = objLab.LN_LabResultRemarkGet();
        lblRemarks.Text = "";
        foreach (DataRow dr in dtRemarks.Rows)
        {
            lblRemarks.Text += dr["remark"].ToString() + "<br />";
        }

    }
    private void fillServiceRequests()
    {
        objLab.Location = Location;
        objLab.ServiceId = ServiceId;
        objLab.VisitId = VisitID;
        objLab.PatientType = PType;
        objLab.RequestId = RequestId;
        DataSet ds = objLab.LN_GetCultureResult();
        DataTable dtDetails = ds.Tables[0];
        DataTable dtAntibiotics = ds.Tables[1];
       
        if (dtDetails.Rows.Count > 0)
        {
            DataRow drDet = dtDetails.Rows[0];
            lblColonyCount.Text = drDet["colo"].ToString();
            lblECells.Text = drDet["epith"].ToString();
            lblOrganisms.Text = drDet["org"].ToString();
            lblRCells.Text = drDet["rcells"].ToString();
            lblSpecimen.Text = drDet["specimen"].ToString();
            lblWCells.Text = drDet["wcells"].ToString();
        }
        if (dtAntibiotics.Rows.Count > 0)
        {
            pnlAntibiotic.Visible = true;
            DataTable dt1 = new DataTable();
            dt1.Columns.Add("SLNo");
            dt1.Columns.Add("Antibiotic");
            dt1.Columns.Add("Result");

            DataTable dt2 = dt1.Clone();

            DataRow drNew;
            int nIndex = 1;
            int nMid = dtAntibiotics.Rows.Count /2;
            if (dtAntibiotics.Rows.Count > 1)
            {
                for (int i = 0; i < nMid; i++)
                {
                    DataRow dr = dtAntibiotics.Rows[i];
                    drNew = dt1.NewRow();
                    drNew["SLNo"] = nIndex;
                    drNew["Antibiotic"] = dr["Antibiotic"].ToString();
                    drNew["Result"] = dr["Result"].ToString();
                    dt1.Rows.Add(drNew);
                    nIndex++;
                }
                for (int i = nMid; i < dtAntibiotics.Rows.Count; i++)
                {
                    DataRow dr = dtAntibiotics.Rows[i];
                    drNew = dt2.NewRow();
                    drNew["SLNo"] = nIndex;
                    drNew["Antibiotic"] = dr["Antibiotic"].ToString();
                    drNew["Result"] = dr["Result"].ToString();
                    dt2.Rows.Add(drNew);
                    nIndex++;
                }
            }
            else
            {
                foreach (DataRow dr in dtAntibiotics.Rows)
                {
                    drNew = dt1.NewRow();
                    drNew["SLNo"] = nIndex;
                    drNew["Antibiotic"] = dr["Antibiotic"].ToString();
                    drNew["Result"] = dr["Result"].ToString();
                    dt1.Rows.Add(drNew);
                }
            }
            rptAnti1.DataSource = dt1;
            rptAnti1.DataBind();

            rptAnti2.DataSource = dt2;
            rptAnti2.DataBind();
            
        }
        btnVerify.Visible = false;
        if (IsPrint == 0)
        {
            objComm.TableName = "LN_HODDetails";
            objComm.Fields = "COUNT(*)";
            objComm.Condition = "userid='" + Session["UserId"].ToString() + "'";
            DataTable dtHod = objComm.GetCommonAll();
            if (Convert.ToInt16(dtHod.Rows[0][0]) > 0)
            {
                if (Verified == 0)
                    btnVerify.Visible = true;
            }

        }
        else
        {
            objLab.Flag = 3;
            objLab.VisitId = VisitID;
            objLab.UserId = Session["UserId"].ToString();
            objLab.PatientType = PType;
            objLab.ServiceId = ServiceId;
            objLab.RequestId = RequestId;
            bool IsSaved = true;
            if (!objLab.LN_LabResultFlagChange())
            {
                IsSaved = false;
            }
            if (IsSaved)
            {
                //ClientScript.RegisterStartupScript(this.GetType(), "reload", "<script>window.opener.location.reload(false);</script>");
                //lblMessage.Text = "Verified Successfully..";
                btnVerify.Visible = false;
            }
            else
            {
                lblMessage.Text = "Error occured while doing printing..";
            }
            btnVerify.Visible = false;

            ClientScript.RegisterStartupScript(this.GetType(), "print", "<script>window.print();</script>");
        }
            
    }
    
    protected void btnVerify_Click(object sender, EventArgs e)
    {
        objLab.Location = Location;
        objLab.Flag = 2;
        objLab.VisitId = VisitID;
        objLab.UserId = Session["UserId"].ToString();
        objLab.PatientType = PType;
        objLab.ServiceId = ServiceId;
        objLab.RequestId = RequestId;
        bool IsSaved = true;
        if (!objLab.LN_LabResultFlagChange())
        {
            IsSaved = false;
        }
        if (IsSaved)
        {
            ClientScript.RegisterStartupScript(this.GetType(), "reload", "<script>window.opener.location.reload(false);</script>");
            lblMessage.Text = "Verified Successfully..";
            btnVerify.Visible = false;
        }
        else
        {
            lblMessage.Text = "Error occured while doing verification..";
        }
    }
}