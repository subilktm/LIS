using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Text;
using GMCLab_BL;
using System.Configuration;

public partial class BloodBank_DoctorIntimation : System.Web.UI.Page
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
        objComm.FileName = "BloodBank/DoctorIntimation.aspx";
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
    private void fillLabTest()
    {
        gvservices.Visible = false;
        objLab.HospitalNo = txtHospNo.Text == "" ? 0 : Convert.ToInt64(txtHospNo.Text);
        objLab.VisitDate = txtVisitDt.Text;
        objLab.PatientType = Convert.ToInt16(ddlPatientType.SelectedValue);
        objLab.Flag = 0;
        objLab.Location = ConfigurationManager.AppSettings["LabLocation"].ToString();
        objLab.VisitId = txtVisitNo.Text == "" ? 0 : Convert.ToInt64(txtVisitNo.Text);
        DataTable dt = objLab.BBank_GetservicesforLab();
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
        lblMessage.Text = "";
        fillLabTest();
    }
    private void Fillservices(Int64 VisitId)
    {
        gvservices.Visible = true;
        objLab.HospitalNo = 0; 
        objLab.VisitDate = "";
        objLab.PatientType = Convert.ToInt16(ddlPatientType.SelectedValue); 
        objLab.Flag = 1;
        objLab.Location = ConfigurationManager.AppSettings["LabLocation"].ToString();
        objLab.VisitId = VisitId;
        DataTable dt = objLab.BBank_GetservicesforLab();
        gvservices.DataSource = dt;
        gvservices.DataBind();
    }
    protected void lnkView_Click(object sender, EventArgs e)
    {
        lblMessage.Text = "";
        LinkButton btn = (LinkButton)sender;
        GridViewRow row = (GridViewRow)btn.NamingContainer;
        Int64 Visitid = Convert.ToInt64(((HiddenField)row.FindControl("hdVisitId")).Value);
        Fillservices(Visitid);

    }
    protected void BtnIntimate_Click(object sender, EventArgs e)
    {
        try
        {
            objLab.VisitId = Convert.ToInt64(hdnvisitid.Value);
            objLab.ServiceId = Convert.ToInt32(hdnservid.Value);
            objLab.PvrId = Convert.ToInt64(hdnPVRId.Value);
            objLab.UserId = Session["UserId"].ToString();
            objLab.Flag = Convert.ToInt16(radBtnStatus.SelectedValue);
            objLab.Remarks = TxtLabRemarks.Text.Trim();
            objLab.BBankReqDetailId = Convert.ToInt64(hdnReqDtlId.Value);
            int retval = objLab.BBank_LabtoDoctorIntimation();
            if (retval > 0)
            {
                lblMessage.Text = "Doctor Intimation send successfully";
                TxtLabRemarks.Text = "";
                gvRequests.DataSource = null;
                gvRequests.DataBind();
                //Fillservices(Convert.ToInt64(hdnvisitid.Value));
            }
            else
            {
                lblMessage.Text = "Doctor Intimation failed";
            }
        }
        catch (System.Exception ex)
        {
            lblMessage.Text = ex.Message.ToString();
        }
        
     
    }
    protected void gvservices_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if (Convert.ToInt16(((HiddenField)e.Row.FindControl("HdnBgroupId")).Value) == 0)
            {
                LinkButton lnk = (LinkButton)e.Row.FindControl("LnkIntimate");
                lnk.Visible = false;
                lnk.ToolTip = "Blood Group not mapped for the service.";
                ((Label)e.Row.FindControl("LblInvalidBGrp")).Text = "Blood Group not mapped for this patient";
            }            
        }
    }
}