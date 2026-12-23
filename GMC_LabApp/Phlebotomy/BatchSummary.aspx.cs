using System;
using System.Web.UI.WebControls;
using System.Data;


public partial class Phlebotomy_BatchSummary : System.Web.UI.Page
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
            string ip = Request.ServerVariables["REMOTE_ADDR"];
            string batchno=Request.QueryString["BatchNo"];
            string visitid = Request.QueryString["Visitno"];
            string hospno = Request.QueryString["Hospno"];
            string phoneno = Request.QueryString["Phoneno"]; 

            int? visitNo = string.IsNullOrEmpty(visitid)
                ? (int?)null
                : Convert.ToInt32(visitid);

            int? hospNo = string.IsNullOrEmpty(hospno)
              ? (int?)null
              : Convert.ToInt32(hospno);

            int? phoneNo = string.IsNullOrEmpty(phoneno)
              ? (int?)null
              : Convert.ToInt32(phoneno);



            if (string.IsNullOrEmpty(batchno))
            {
                batchno = "";
            }
            DateTime? Sentdate=Convert.ToDateTime(Request.QueryString["Sentdate"]);
            int flag = 1;
            Dt = _pb.GetBatchDetails(flag, ip, batchno, Sentdate, visitNo, hospNo,phoneNo);
            gvBatches.DataSource = Dt;
            gvBatches.DataBind();
            CalculateSummary();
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
    private void CalculateSummary()
    {
        int total = 0;
        int acknowledged = 0;
        int rejected = 0;
        int notAcknowledged = 0;

        foreach (GridViewRow row in gvBatches.Rows)
        {
            if (row.RowType == DataControlRowType.DataRow)
            {
                total++;

                string status = Convert.ToString(gvBatches.DataKeys[row.RowIndex]["Lab_Status"]);

                if (status == "Received")
                    acknowledged++;
                else if (status == "Rejected")
                    rejected++;
                else
                    notAcknowledged++;
            }
        }

        BindSummary(total, acknowledged, rejected, notAcknowledged);
    }
    private void BindSummary(int total, int ack, int rej, int notAck)
    {
        DataTable dt = new DataTable();

        dt.Columns.Add("TotalSent", typeof(int));
        dt.Columns.Add("Acknowledged", typeof(int));
        dt.Columns.Add("Rejected", typeof(int));
        dt.Columns.Add("NotAcknowledged", typeof(int));

        DataRow dr = dt.NewRow();

        dr["TotalSent"] = total;
        dr["Acknowledged"] = ack;
        dr["Rejected"] = rej;
        dr["NotAcknowledged"] = notAck;

        dt.Rows.Add(dr);

        gvSummary.DataSource = dt;
        gvSummary.DataBind();
    }
    protected void btnBack_click(object sender, EventArgs e)
    {
        Response.Redirect("ConfirmedBatchReport.aspx");
    }
    protected void lnkPrint_Click(object sender, EventArgs e)
    {
        LinkButton lnk = (LinkButton)sender;

        string batchNo = lnk.CommandArgument;


        DataTable batchdet = new DataTable();
        batchdet.Columns.Add("batchNo", typeof(string));

        DataRow dr = batchdet.NewRow();
        dr["batchNo"] = batchNo;
        batchdet.Rows.Add(dr);


        dlBarcode.DataSource = batchdet;

        dlBarcode.DataBind();
        ModalPopupExtender1.Show();


    }
}