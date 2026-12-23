using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Phlebotomy_ReceiveSample : System.Web.UI.Page
{
    PhlebotomyCls _pb = new PhlebotomyCls();
    protected void Page_Load(object sender, EventArgs e)
    {
        CheckSessionExpiry();
        if (!IsPostBack)
        {
            BindBatchdetails();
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
    private void BindBatchdetails()
    {
        DataTable Dt = new DataTable();
        try
        {
            int flag = 0;
            Dt = _pb.GetBatchDetailsForReceive(flag);
            gvBatches.DataSource = Dt;
            gvBatches.DataBind();
        }
        catch (System.Exception ex)
        {
            throw ex;
        }
    }
    protected void gvBatches_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gvBatches.PageIndex = e.NewPageIndex;
        BindBatchdetails();
    }
    protected void btnSelect_Command(object sender, CommandEventArgs e)
    {
        if (e.CommandName == "SelectRow")
        {
            string batchNo = e.CommandArgument.ToString();
            Response.Redirect("Sample_Processing.aspx?BatchNo=" + batchNo);
        }
    }
    protected void btnRefresh_Click(object sender, EventArgs e)
    {
        BindBatchdetails();
    }
}