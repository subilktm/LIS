using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


public partial class Phlebotomy_BatchDetails : System.Web.UI.Page
{
    PhlebotomyCls _pb = new PhlebotomyCls();
    protected void Page_Load(object sender, EventArgs e)
    {
        CheckSessionExpiry();
        DataTable dtDropdown;
        if (!IsPostBack)
        {
            if (Request.QueryString["BatchNo"] != null)
            {
                lblBatch.Text = "Batch Name: ";
                txtBatchno.Text = Request.QueryString["BatchNo"];
                lblBatch.Visible = true;
                txtBatchno.Visible = true;
                string visitid = Request.QueryString["visitid"];
                string hospno = Request.QueryString["Hospno"];
                string phoneno = Request.QueryString["Phoneno"];
                //dtDropdown = _pb.BindRejectRemarks();
                //ViewState["DropdownData"] = dtDropdown;
                BindBatchSampledetails(Request.QueryString["BatchNo"], visitid,hospno,phoneno);
            }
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
    private void BindBatchSampledetails(string batchNo,string visitid, string hospno, string phoneno)
    {
        DataTable Dt = new DataTable();
        try
        {
            int flag = 1;
            int? visitNo = string.IsNullOrEmpty(visitid)
    ? (int?)null
    : Convert.ToInt32(visitid);

            int? hospNo = string.IsNullOrEmpty(hospno)
   ? (int?)null
   : Convert.ToInt32(hospno);

            int? phoneNo = string.IsNullOrEmpty(phoneno)
   ? (int?)null
   : Convert.ToInt32(phoneno);

            Dt = _pb.GetBatchSampleDetails(batchNo,flag, visitNo,hospNo,phoneNo);
            gvBatchDetails.DataSource = Dt;
            gvBatchDetails.DataBind();

        }
        catch (System.Exception ex)
        {
            throw ex;
        }
    }
    protected void btnBack_click(object sender, EventArgs e)
    {
        if (Convert.ToString(Request.QueryString["flag"]) == "1")
        {
            Response.Redirect("BatchSummary.aspx?Sentdate=" + Request.QueryString["Sentdate"]+"&Visitno=" + Request.QueryString["visitid"] + "&Hospno=" + Request.QueryString["Hospno"] + "&Phoneno=" + Request.QueryString["Phoneno"]);
        }
        if (Convert.ToString(Request.QueryString["flag"]) == "2")
        {
            Response.Redirect("BatchCreation.aspx");
        }
    }
    protected void gvBatchDetails_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gvBatchDetails.PageIndex = e.NewPageIndex;
        BindBatchSampledetails(Request.QueryString["BatchNo"], Request.QueryString["Visitno"], Request.QueryString["Hospno"], Request.QueryString["Phoneno"]);
    }
    protected void gvBatchDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            CheckBox chk = (CheckBox)e.Row.FindControl("chkSelect");

            if (chk != null)
            {
                DataRowView drv = (DataRowView)e.Row.DataItem;

                int isAck = drv["IsAcknowleged"] != DBNull.Value
                            ? Convert.ToInt32(drv["IsAcknowleged"])
                            : 0;

                chk.Checked = (isAck == 1);
                chk.Enabled = false;
            }

            int OPToIPMergeStatus = Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "IsTransferedfromOP"));
            if (OPToIPMergeStatus == 1)
            {
                e.Row.Attributes["style"] = "background-color:LightPink !important;";
                //e.Row.BackColor = System.Drawing.Color.LightPink;
            }
        }
    }
}