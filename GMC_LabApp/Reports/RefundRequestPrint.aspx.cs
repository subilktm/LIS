using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Configuration;
using System.Text;
using GMCLab_BL;

public partial class Reports_RefundRequestPrint : System.Web.UI.Page
{
    Lab_BL objLab = new Lab_BL();
    Common_BL objComm = new Common_BL();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            RefundDetails();
            ReportHeading();
        }
    }
    private void RefundDetails()
    {
        gvservices.DataSource = null;
        gvservices.DataBind();
        DataTable dt = new DataTable();
        objLab.Flag = 1;
        objLab.PvrId = Convert.ToInt64(Request["Pvrid"]);
        objLab.Location = ConfigurationManager.AppSettings["LabLocation"].ToString();
        dt = objLab.LN_IsRefund_CHECK();
        if (dt.Rows.Count > 0)
        {
            gvservices.DataSource = dt;
            gvservices.DataBind();
        }
    }
    private void ReportHeading()
    {
        DataTable dtrpt = new DataTable();
        objComm.UType = "INS";
        objComm.Location = ConfigurationManager.AppSettings["LabLocation"].ToString();
        dtrpt = objComm.ReportHeading();
        if (dtrpt.Rows.Count > 0)
        {
            lblTitle.Text = dtrpt.Rows[0]["Title"].ToString();
            lblPoBoxNo.Text = lblPoBoxNo.Text + dtrpt.Rows[0]["poboxno"].ToString();
            lblPhoneNo.Text = lblPhoneNo.Text + dtrpt.Rows[0]["phoneno"].ToString();
            lblFax.Text = lblFax.Text + dtrpt.Rows[0]["fax"].ToString();
            lblWeb.Text = lblWeb.Text + dtrpt.Rows[0]["Website"].ToString();
            lblEmail.Text = lblEmail.Text + dtrpt.Rows[0]["Email"].ToString();
            
        }
    }
}