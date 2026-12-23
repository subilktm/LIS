using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Phlebotomy_ConfirmedBatchReport : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        CheckSessionExpiry();
        if (!IsPostBack)
        {
            txtFromDate.Text = DateTime.Now.ToString("MM/dd/yyyy");
        }
    }

    void CheckSessionExpiry()
    {
        if (Session["UserId"] == null)
        {
            Response.Redirect("~/Login.aspx");
        }

        if (Session["UserId"].ToString() == "")
        {
            Response.Redirect("~/Login.aspx");
        }
    }



    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        string batchno = txtBatchNo.Text == ""
             ? ""
             : Convert.ToString(txtBatchNo.Text);
        string visitno = txtVisitNo.Text == ""
        ? ""
        : Convert.ToString(txtVisitNo.Text);

        string hospno = txtHospNo.Text == ""
            ? ""
            : Convert.ToString(txtHospNo.Text);

        string phoneno = txtPhoneNo.Text == ""
            ? ""
            : Convert.ToString(txtPhoneNo.Text);

        DateTime? SentDate = null;

        if (!string.IsNullOrWhiteSpace(txtFromDate.Text))
        {
            SentDate = Convert.ToDateTime(txtFromDate.Text);
        }
        if(txtFromDate.Text!="")
        {
            Response.Redirect("BatchSummary.aspx?Batchno=" + batchno + "&Sentdate=" + SentDate + "&Visitno=" + visitno + "&Hospno=" + hospno +
                "&Phoneno=" + phoneno);
        }
    }
}