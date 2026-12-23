using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Configuration;
using GMCLab_BL;
public partial class Reports_WorkStatusReport : System.Web.UI.Page
{
    Lab_BL objLab = new Lab_BL();
    Common_BL objComm = new Common_BL();
    protected void Page_Load(object sender, EventArgs e)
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
        if (!IsPostBack)
        {
            txtFromDate.Text = DateTime.Now.ToShortDateString();
            txtToDate.Text = DateTime.Now.ToShortDateString();
            BindSubDepartment();
          
        }
    }
    private void BindSubDepartment()
    {
       ddlSubDepartment.DataSource=  objLab.LN_GetSubDepartents();
       ddlSubDepartment.DataTextField = "subdeptname";
       ddlSubDepartment.DataValueField = "subdeptid";
       ddlSubDepartment.DataBind();
       ddlSubDepartment.Items.Insert(0, new ListItem("--ALL--", "0"));
    }
    protected void ddlPatientType_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlPatientType.SelectedValue == "1")
        {
            lblVisitNo.Text = "Inpatient No";
        }
        else if (ddlPatientType.SelectedValue == "2")
        {
            lblVisitNo.Text = "Visit No";
        }
        else
        {
            lblVisitNo.Text = "Direct Reg No";
        }
    }

}