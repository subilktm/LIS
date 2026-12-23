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

public partial class InsuranceRejectedServices : System.Web.UI.Page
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

    protected void gdvwRejectedServices_OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Button btnDiscard = (Button)e.Row.FindControl("btnDiscard");
            Button btnSelfPay = (Button)e.Row.FindControl("btnSelfPay");
            TextBox txtRemark = (TextBox)e.Row.FindControl("txtRemark");
            btnDiscard.Attributes.Add("onclick", "javascript:return GridviewCheck('" + txtRemark.ClientID + "');");
            btnSelfPay.Attributes.Add("onclick", "javascript:return GridviewCheck('" + txtRemark.ClientID + "');");
        }
    }

    private void BindApprovedPVRDetails()
    {
        objLab.Flag = 1;
        DataTable dt = objLab.LN_LabRejectedServiceDetails();
        gdvwRejectedServices.DataSource = dt;
        gdvwRejectedServices.DataBind();
    }

    protected void btnDiscard_Click(object sender, EventArgs e)
    {
        Button btn = sender as Button;
        GridViewRow row = (GridViewRow)btn.NamingContainer;
        Label lblPVRNo = (Label)row.FindControl("lblPVRNo");
        HiddenField hdnPvrId = (HiddenField)row.FindControl("hdnPvrId");
        HiddenField hdnPatType = (HiddenField)row.FindControl("hdnPatType");
        Label lblServiceId = (Label)row.FindControl("lblServiceId");
        TextBox txtRemark = (TextBox)row.FindControl("txtRemark");

        objLab.Flag = 2;
        objLab.VisitId = Convert.ToInt64(lblPVRNo.Text);
        objLab.PvrId = Convert.ToInt64(hdnPvrId.Value);
        objLab.ServiceId = Convert.ToInt32(lblServiceId.Text);
        objLab.PatientType = Convert.ToInt16(hdnPatType.Value);
        objLab.SavedBy = Session["UserId"].ToString();
        objLab.Remark = txtRemark.Text;
        objLab.Status = 1;
        DataTable dt = objLab.LN_LabRejectedServiceDetails();
        if (dt.Rows.Count > 0)
        {
            if (Convert.ToInt64(dt.Rows[0][0]) > 0)
            {
                lblMessage.Text = "Saved Successfully!!";
            }
            else
            {
                lblMessage.Text = "Already saved!!";
            }
        }

        BindApprovedPVRDetails();
    }

    protected void btnSelfPay_Click(object sender, EventArgs e)
    {
        Button btn = sender as Button;
        GridViewRow row = (GridViewRow)btn.NamingContainer;
        Label lblPVRNo = (Label)row.FindControl("lblPVRNo");
        HiddenField hdnPvrId = (HiddenField)row.FindControl("hdnPvrId");
        HiddenField hdnPatType = (HiddenField)row.FindControl("hdnPatType");
        Label lblServiceId = (Label)row.FindControl("lblServiceId");
        TextBox txtRemark = (TextBox)row.FindControl("txtRemark");

        objLab.Flag = 2;
        objLab.VisitId = Convert.ToInt64(lblPVRNo.Text);
        objLab.PvrId = Convert.ToInt64(hdnPvrId.Value);
        objLab.ServiceId = Convert.ToInt32(lblServiceId.Text);
        objLab.PatientType = Convert.ToInt16(hdnPatType.Value);
        objLab.SavedBy = Session["UserId"].ToString();
        objLab.Remark = txtRemark.Text;
        objLab.Status = 2;
        DataTable dt = objLab.LN_LabRejectedServiceDetails();
        if (dt.Rows.Count > 0)
        {
            if (Convert.ToInt64(dt.Rows[0][0]) > 0)
            {
                lblMessage.Text = "Saved Successfully!!";
            }
            else
            {
                lblMessage.Text = "Already saved!!";
            }
        }

        BindApprovedPVRDetails();
    }

}