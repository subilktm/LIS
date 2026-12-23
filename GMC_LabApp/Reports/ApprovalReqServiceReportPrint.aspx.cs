using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using GMCLab_BL;
using GMCLab_DL;
using System.Data.SqlClient;
using System.Configuration;
using System.Data;


public partial class Reports_ApprovalReqServiceReportPrint : System.Web.UI.Page
{
    Common_BL objCommon = new Common_BL();
    User_BL objUser = new User_BL();
    Lab_BL objLab = new Lab_BL(ConfigurationManager.ConnectionStrings["ConnString"].ToString());

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserId"] == null)
        {
            Response.Redirect("~/Login.aspx");
        }

        if (Session["UserId"].ToString() == "")
        {
            Response.Redirect("~/Login.aspx");
        }

        if (!IsPostBack)
        {
            BindApprovedPVRDetails();
        }
    }
    private void BindApprovedPVRDetails()
    {
        objLab.Flag = 1;
        objLab.FromDate = Convert.ToDateTime(Request["fdt"]);
        objLab.ToDate = Convert.ToDateTime(Request["tdt"]);
        objLab.PatientType = Convert.ToInt16(Request["ptype"]);
        DataTable dt = objLab.LN_LabServiceReportDetails_New();
        rptRequest.DataSource = dt;
        rptRequest.DataBind();
    }
}