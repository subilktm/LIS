using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using GMCLab_BL;
using System.Configuration;
public partial class Reports_WorkOverdueReport : System.Web.UI.Page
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
        objComm.FileName = "Reports/WorkOverdueReport.aspx";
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
        ddlSubDepartment.DataSource = objLab.LN_GetSubDepartents();
        ddlSubDepartment.DataTextField = "subdeptname";
        ddlSubDepartment.DataValueField = "subdeptid";
        ddlSubDepartment.DataBind();
        ddlSubDepartment.Items.Insert(0, new ListItem("--ALL--", "0"));
    }
    private void BindService(int SubdeptId)
    {
        objComm.Fields = "serviceid,servicename";
        objComm.TableName = "service";
        if (SubdeptId == 0)
            objComm.Condition = "isdeleted=0";
        else
            objComm.Condition = "isdeleted=0 and subdeptid=" + SubdeptId.ToString() + " ORDER BY servicename";
        ddlService.DataSource = objComm.GetCommonAll();
        ddlService.DataTextField = "servicename";
        ddlService.DataValueField = "serviceid";
        ddlService.DataBind();
        ddlService.Items.Insert(0, new ListItem("--ALL--", "0"));
    } 
    protected void ddlSubDepartment_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindService(Convert.ToInt32(ddlSubDepartment.SelectedValue));
    }

}