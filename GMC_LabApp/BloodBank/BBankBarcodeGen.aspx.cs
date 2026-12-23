using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Text;
using GMCLab_BL;
using System.Configuration;

public partial class BloodBank_BBankBarcodeGen : System.Web.UI.Page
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
        objComm.FileName = "BloodBank/BBankBarcodeGen.aspx";
        if (!objComm.CheckUserRights())
        {
            Response.Redirect("../Exception.aspx?msgid=2");
        }
        if (!IsPostBack)
        {
            txtVisitDt.Text = DateTime.Now.ToShortDateString();
            fillLabTest();
        }
    }
    private void fillLabTest()
    {
        objLab.HospitalNo = txtHospNo.Text == "" ? 0 : Convert.ToInt64(txtHospNo.Text);
        objLab.VisitDate = txtVisitDt.Text;
        objLab.PatientType = Convert.ToInt16(ddlPatientType.SelectedValue);
        objLab.Location = ConfigurationManager.AppSettings["LabLocation"].ToString();
        objLab.VisitId = txtVisitNo.Text == "" ? 0 : Convert.ToInt64(txtVisitNo.Text);
        DataTable dt = objLab.LN_GetLabRequestForApproval();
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
            lblVisitDt.Text = "Admission Date";
            lblVisitNo.Text = "Inpatient No";
        }
        else if (ddlPatientType.SelectedValue == "2")
        {
            lblVisitDt.Text = "Visit Date";
            lblVisitNo.Text = "Visit No";
        }
        else
        {
            lblVisitDt.Text = "Visit Date";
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
                e.Row.Cells[2].Text = "Admission Date";
                e.Row.Cells[1].Text = "Inpatient No";
            }
            else if (objLab.PatientType == 2)
            {
                e.Row.Cells[2].Text = "Visit Date";
                e.Row.Cells[1].Text = "Visit No";
                e.Row.Cells[4].Visible = false;
            }
            else
            {
                e.Row.Cells[2].Text = "Visit Date";
                e.Row.Cells[1].Text = "Direct Reg No";
                e.Row.Cells[4].Visible = false;
            }
        }
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if (objLab.PatientType != 1)
            {
                e.Row.Cells[4].Visible = false;
            }
        }
    }
}