using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Text;
using GMCLab_BL;
using System.Configuration;
public partial class Reports_ReportReprint : System.Web.UI.Page
{
    Lab_BL objLab = new Lab_BL();
    Common_BL objComm = new Common_BL();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.QueryString["ajaxfn"] != null)
        {
            AjaxServiceDetails();
        }
        if (Session["UserId"] == null)
        {
            Response.Redirect("../Login.aspx");
        }
        objComm.UserId = Session["UserId"].ToString();
        objComm.FileName = "Reports/ReportReprint.aspx";
        if (!objComm.CheckUserRights())
        {
            Response.Redirect("../Exception.aspx?msgid=2");
        }
        if (!IsPostBack)
        {
            hdnLabIdForPDFLabResult.Value = ConfigurationManager.AppSettings["LabIdForPDFLabResult"].ToString();
            txtVisitDt.Text = DateTime.Now.ToShortDateString();
            fillLabTest();
        }
    }
    private void AjaxServiceDetails()
    {
        Response.Clear();
        objLab.Location = ConfigurationManager.AppSettings["LabLocation"].ToString();
        objLab.SubDeptId = Convert.ToInt32(Request["sub"]);
        objLab.VisitId = Convert.ToInt64(Request["vid"]);
        objLab.PatientType = Convert.ToInt16(Request["pty"]);
        objLab.Flag = 2;
        objLab.RequestId = Convert.ToInt64(Request["lid"]);
        DataTable dt = objLab.LN_GetServices();
        foreach (DataRow dr in dt.Rows)
        {
            Response.Write(dr["servname"].ToString() + "<br>");
        }
        Response.End();
    }
    private void fillLabTest()
    {
        objLab.PatientType = Convert.ToInt16(ddlPatientType.SelectedValue);
        objLab.Location = ConfigurationManager.AppSettings["LabLocation"].ToString();
        objLab.HospitalNo = txtHospNo.Text == "" ? 0 : Convert.ToInt64(txtHospNo.Text);
        objLab.VisitId = txtVisitNo.Text == "" ? 0 : Convert.ToInt64(txtVisitNo.Text);
        objLab.Barcode = txtBarcode.Text.Trim();
        objLab.VisitDate = txtVisitDt.Text;
        objLab.FirstName = txtPatientName.Text;
        objLab.PhoneNumber = txtMobileNo.Text;
        DataTable dt = objLab.LN_VistDetailsForPrint();
        if (dt.Rows.Count > 0)
        {
            gvRequests.DataSource = dt;
            gvRequests.DataBind();
        }
        else
        {
            gvRequests.DataSource = null;
            gvRequests.DataBind();
        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        fillLabTest();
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
        fillLabTest();
    }

    protected void gvRequests_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {
            if (objLab.PatientType == 1)
            {
                e.Row.Cells[1].Text = "IP No";
            }
            else if (objLab.PatientType == 2)
            {
                e.Row.Cells[1].Text = "Visit No";
            }
            else
            {
                e.Row.Cells[1].Text = "Reg No";
            }
        }
    }
    protected void ddlLocation_SelectedIndexChanged(object sender, EventArgs e)
    {
        fillLabTest();
    }
}