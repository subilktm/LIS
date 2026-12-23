using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using GMCLab_BL;
using System.Data;
public partial class Reports_WorkStatusReportPrint : System.Web.UI.Page
{
    Lab_BL objLab = new Lab_BL();
    Common_BL objComm = new Common_BL();
    Lab_BL objLDM = new Lab_BL(ConfigurationManager.ConnectionStrings["ConnstringLab"].ToString());
    int TotServRequested = 0;
    int TotSerApproved = 0;
    int TotResultEntered = 0;
    int TotalResultVerified = 0;
    int TotalPrinted = 0;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Session["UserId"] == null)
            {
                Response.Redirect("../Login.aspx");
            }
            objComm.UserId = Session["UserId"].ToString();
            objComm.FileName = "Reports/WorkStatusReport.aspx";
            if (!objComm.CheckUserRights())
            {
                Response.Redirect("../Exception.aspx?msgid=2");
            }
            fillData();
        }
    }
    private void fillData()
    {
        rptRequest.DataSource = null;
        rptRequest.DataBind();
        lblRequestTot.Text = "";
        lblApproveTot.Text = "";
        lblResultEnteredTot.Text = "";
        lblResultVerifyTot.Text = "";
        lblPrintTot.Text = "";
        objLab.HospitalNo = Request["hno"].ToString() == "" ? 0 : Convert.ToInt64(Request["hno"]);
        objLab.VisitId = Request["vno"].ToString() == "" ? 0 : Convert.ToInt64(Request["vno"]);
        objLab.RequestId = Request["lid"].ToString() == "" ? 0 : Convert.ToInt64(Request["lid"]);
        objLab.FromDate = Convert.ToDateTime(Request["fdt"]);
        objLab.ToDate = Convert.ToDateTime(Request["tdt"]);
        objLab.PatientType = Convert.ToInt16(Request["ptype"]);

        objLab.Location = ConfigurationManager.AppSettings["LabLocation"].ToString();
        objLab.ResultType = Convert.ToInt16(Request["rtype"]);
        objLab.SubDeptId = Convert.ToInt16(Request["subdep"]);
        hdLocation.Value = ConfigurationManager.AppSettings["LabLocation"].ToString();
        hdSubDept.Value = Request["subdep"].ToString();
        
        if (Request["bar"].ToString() != "")
        {
            objLDM.Barcode = Request["bar"].ToString();
            objLDM.RequestId = 0;
            DataTable dtReqDetails = objLDM.LDM_GetRequestDetails();
            if (dtReqDetails.Rows.Count > 0)
            {
                objLab.VisitId = Convert.ToInt64(dtReqDetails.Rows[0]["VisitNo"]);
            }
        }
        DataTable dt = objLab.LN_WorkStatusReport();
        rptRequest.DataSource = dt;
        rptRequest.DataBind();
        lblRequestTot.Text = TotServRequested.ToString();
        lblApproveTot.Text = TotSerApproved.ToString();
        lblResultEnteredTot.Text = TotResultEntered.ToString();
        lblResultVerifyTot.Text = TotalResultVerified.ToString();
        lblPrintTot.Text = TotalPrinted.ToString();
        if (objLab.PatientType == 1)
        {
            lblVisitNoHd.Text = "Inpatient No";
        }
        else if (objLab.PatientType == 2)
        {
            lblVisitNoHd.Text = "Visit No";
        }
        else
        {
            lblVisitNoHd.Text = "File No";
        }

    }
    protected void rptRequest_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            TotServRequested += Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "Requested"));
            TotSerApproved += Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "Approved"));
            TotResultEntered += Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "Verified"));
            TotalResultVerified += Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "HODVerified"));
            TotalPrinted += Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "Printed"));
        }
    }
}