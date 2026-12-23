using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Configuration;
using System.Text;
using GMCLab_BL;

public partial class Reports_WorkStatusReportServices : System.Web.UI.Page
{
    Lab_BL objLab = new Lab_BL();
    Common_BL objComm = new Common_BL();
    Lab_BL objLDM = new Lab_BL(ConfigurationManager.ConnectionStrings["ConnstringLab"].ToString());
    private string Location;
    private long VisitID;
    private short PType;
    private int SubDeptId;
    protected void Page_Load(object sender, EventArgs e)
    {
        Location = ConfigurationManager.AppSettings["LabLocation"].ToString();
        VisitID = Convert.ToInt64(Request["Vid"]);
        PType = Convert.ToInt16(Request["PType"]);
        SubDeptId = Convert.ToInt32(Request["sub"]);
        if (Session["UserId"] == null)
        {
            ClientScript.RegisterStartupScript(this.GetType(), "close", "<script>window.close();</script>");
        }
        objComm.UserId = Session["UserId"].ToString();
        objComm.FileName = "Reports/WorkStatusReport.aspx";
        if (!objComm.CheckUserRights())
        {
            Response.Redirect("../Exception.aspx?msgid=2");
        }
        if (!IsPostBack)
        {
            fillDetails();
        }
    }

    private void fillDetails()
    {
        objLab.Location = Location;
        objLab.VisitId = VisitID;
        objLab.PatientType = PType;
        objLab.SubDeptId = SubDeptId;
        if (PType == 1)
        {
            lblVisitDateHeader.Text = "Admission Date";
            lblVisitNoHeader.Text = "Inpatient No";
        }
        else if (PType == 2)
        {
            lblVisitDateHeader.Text = "Visit Date";
            lblVisitNoHeader.Text = "Visit No";
        }
        else
        {
            lblVisitDateHeader.Text = "Visit Date";
            lblVisitNoHeader.Text = "Direct Reg No";
        }
        DataTable dtServices = objLab.LN_WorkStatusReportServices();

        DataRow drPatient = objLab.LN_PatientDetails();
        lblpname.Text = drPatient["PatientName"].ToString();
        lblvisitdate.Text = string.Format("{0:dd-MM-yyyy}", Convert.ToDateTime(drPatient["VisitDate"].ToString()));
        lblvisitid.Text = drPatient["VisitNo"].ToString();
        lblHospitalNo.Text = drPatient["PatientNo"].ToString();
   
        DataRow dr = objLab.LN_ServiceStatus();
        lblServices.Text = dr["TotService"].ToString();
        lblApproved.Text = dr["TotApproved"].ToString();
        lblVerified.Text = dr["TotVerified"].ToString();
        lblPrinted.Text = dr["TotPrinted"].ToString();
        StringBuilder sb = new StringBuilder();
        sb.Append("<table style='width:100%;' class='tblrpt' cellspacing='0'>");
        sb.Append("<tr><th style='width:20px'>SL No</th>");
        sb.Append("<th>Service Name</th>");
        sb.Append("<th style='width:100px'>Barcode</th>");
        sb.Append("<th style='width:100px'>Requested On</th>");
        sb.Append("<th style='width:100px'>Test Approved</th>");
        sb.Append("<th style='width:100px'>Sample Received</th>");
        sb.Append("<th style='width:100px'>Result Verified</th>");
        sb.Append("<th style='width:100px'>HOD Verified</th>");
        sb.Append("<th style='width:100px'>Result Printed</th></tr>");
        int slno = 1;
        foreach (DataRow drSer in dtServices.Rows)
        {
            sb.Append("<tr><td>" + slno.ToString() + "</td>");
            sb.Append("<td>" + drSer["servicename"].ToString() + "<br />[" + drSer["subdept"].ToString() + "]</td>");
            sb.Append("<td>&nbsp;" + drSer["barcode"].ToString() + "</td>");
            sb.Append("<td>" + drSer["RequestDate"].ToString() + "</td>");
            sb.Append("<td>" + (drSer["ApprovedOn"].ToString() == "" ? "Nil" : drSer["ApprovedOn"].ToString()) + ",<br />");
            sb.Append((drSer["ApprovedBy"].ToString() == "" ? "Nil" : drSer["ApprovedBy"].ToString()) + "</td>");
            sb.Append("<td>" + (drSer["receiveddate"].ToString() == "" ? "Nil" : drSer["receiveddate"].ToString()) + ",<br />");
            sb.Append((drSer["receivedby"].ToString() == "" ? "Nil" : drSer["receivedby"].ToString()) + "</td>");
            sb.Append("<td>" + (drSer["resultdate"].ToString() == "" ? "Nil" : drSer["resultdate"].ToString()) + ",<br />");
            sb.Append((drSer["resultby"].ToString() == "" ? "Nil" : drSer["resultby"].ToString()) + "</td>");
            sb.Append("<td>" + (drSer["hodverifydate"].ToString() == "" ? "Nil" : drSer["hodverifydate"].ToString()) + ",<br />");
            sb.Append((drSer["hodverifyby"].ToString() == "" ? "Nil" : drSer["hodverifyby"].ToString()) + "</td>");
            sb.Append("<td>" + (drSer["printdate"].ToString() == "" ? "Nil" : drSer["printdate"].ToString()) + ",<br />");
            sb.Append((drSer["printby"].ToString() == "" ? "Nil" : drSer["printby"].ToString()) + "</td></tr>");
            slno++;
        }
        dvData.InnerHtml = sb.ToString();
    }
   
}