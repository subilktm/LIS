using System;
using System.Data;
using System.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;
//using MIS;
using System.Text;
using System.IO;

public partial class AuditLog : System.Web.UI.Page
{
    string constr =  ConfigurationManager.ConnectionStrings["ConnString"].ToString();

    protected void Page_Load(object sender, EventArgs e)
    {
        CheckSessionExpiry();
        if (!IsPostBack)
        {
           // CommonCls _comm = new CommonCls(constr);
            string strFileName = "Phlebotomy/AuditLog.aspx";
            //int intcheck = _comm.UserRights_Check(Session["UserId"].ToString(), strFileName);
            //if (intcheck == 0)
            //{
            //    StringBuilder sb = new StringBuilder();
            //    sb.Append("alert('You Dont Have the Permission to View this Page!');window.close();");
            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "CloseWindowScript", sb.ToString(), true);
            //    return;
            //}

            txtFromDate.Text = DateTime.Now.ToShortDateString();
            txtToDate.Text = DateTime.Now.ToShortDateString();
        }
       
    }

    void CheckSessionExpiry()
    {
        if (Session["UserId"] == null) Response.Redirect("~/SessionExpire.aspx");
    }
    protected void btnFilter_Click(object sender, EventArgs e)
    {
        LoadAuditGrid();
    }

    private void LoadAuditGrid()
    {
        int status = Convert.ToInt32(ddlAuditStatus.SelectedValue);

        if (status == -1)
            return;

        DateTime? FromDate = null;
        DateTime? ToDate = null;

        if (!string.IsNullOrWhiteSpace(txtFromDate.Text))
        {
            FromDate = Convert.ToDateTime(txtFromDate.Text);
        }

        if (!string.IsNullOrWhiteSpace(txtToDate.Text))
        {
            ToDate = Convert.ToDateTime(txtToDate.Text);
        }
        PhlebotomyCls obj = new PhlebotomyCls(constr);
        DataTable dt = obj.GetAuditData(status, FromDate, ToDate);

        // Hide all grids
        gvAcknowledge.Visible = false;
        gvSentToBatch.Visible = false;
        gvBatchCreation.Visible = false;
        gvApproved.Visible = false;
        gvEscalation.Visible = false;

        if (status == 1)
        {
            gvAcknowledge.Visible = true;
            gvAcknowledge.DataSource = dt;
            gvAcknowledge.DataBind();
        }
        else if (status == 2)
        {
            gvSentToBatch.Visible = true;
            gvSentToBatch.DataSource = dt;
            gvSentToBatch.DataBind();
        }
        else if (status == 3)
        {
            gvBatchCreation.Visible = true;
            gvBatchCreation.DataSource = dt;
            gvBatchCreation.DataBind();
        }

        else if (status == 4)
        {
            gvApproved.Visible = true;
            gvApproved.DataSource = dt;
            gvApproved.DataBind();
        }
        else if (status == 5)
        {
            gvEscalation.Visible = true;
            gvEscalation.DataSource = dt;
            gvEscalation.DataBind();
        }
        

        // store data for paging
        ViewState["AuditData"] = dt;
    }

    private DataTable GetAuditData(int status)
    {
        DataTable dt = new DataTable();

        using (System.Data.SqlClient.SqlConnection con =
            new System.Data.SqlClient.SqlConnection(constr))
        {
            using (System.Data.SqlClient.SqlCommand cmd =
                new System.Data.SqlClient.SqlCommand("SP_Worklist_Report", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IsAcknowleged", status);

                using (System.Data.SqlClient.SqlDataAdapter da =
                    new System.Data.SqlClient.SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
        }

        return dt;
    }

    protected void gv_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GridView gv = (GridView)sender;

        gv.PageIndex = e.NewPageIndex;

        DataTable dt = ViewState["AuditData"] as DataTable;

        gv.DataSource = dt;
        gv.DataBind();
    }

    protected void btnExcel_Click(object sender, EventArgs e)
    {

        int status = Convert.ToInt32(ddlAuditStatus.SelectedValue);

        if (status == -1)
            return;

        DateTime FromDate = Convert.ToDateTime(txtFromDate.Text);
        DateTime ToDate = Convert.ToDateTime(txtToDate.Text);

        //if (!string.IsNullOrWhiteSpace(txtFromDate.Text))
        //{
        //    FromDate = Convert.ToDateTime(txtFromDate.Text);
        //}

        //if (!string.IsNullOrWhiteSpace(txtToDate.Text))
        //{
        //    ToDate = Convert.ToDateTime(txtToDate.Text);
        //}
        PhlebotomyCls obj = new PhlebotomyCls(constr);
        DataTable dt = obj.GetAuditData(status, FromDate, ToDate);

        if (dt == null || dt.Rows.Count == 0)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert",
                "alert('No Record Found!!!!');", true);
            return;
        }
        GridView gv = new GridView();
        gv.DataSource = dt;
        gv.DataBind();

        Response.Clear();
        Response.Buffer = true;
        Response.AddHeader("content-disposition", "attachment;filename=Audit_Report.xls");
        Response.Charset = "";
        Response.ContentType = "application/vnd.ms-excel";

        using (StringWriter sw = new StringWriter())
        {
            using (HtmlTextWriter hw = new HtmlTextWriter(sw))
            {

                sw.Write("<table>");
                sw.Write("<tr>");
                sw.Write("<td colspan='" + dt.Columns.Count + "' style='font-size:18px;font-weight:bold;text-align:center;'>Audit_Report</td>");
                sw.Write("</tr>");

                sw.Write("<tr>");
                sw.Write("<td colspan='" + dt.Columns.Count + "' style='text-align:center;'>");
                sw.Write("From: " + FromDate.ToString("dd-MMM-yyyy") + " To: " + ToDate.ToString("dd-MMM-yyyy"));
                //sw.Write($"From: {fromDate.Value:dd-MMM-yyyy} To: {toDate.Value:dd-MMM-yyyy}");
                sw.Write("</td>");
                sw.Write("</tr>");


                sw.Write("<tr><td colspan='" + dt.Columns.Count + "'></td></tr>");
                sw.Write("</table>");


                gv.RenderControl(hw);

                Response.Write(sw.ToString());
                Response.Flush();
                Response.End();
            }
        }
    }



    protected void btnClear_Click(object sender, EventArgs e)
    {

        int status = Convert.ToInt32(ddlAuditStatus.SelectedValue);
        string currentDate = DateTime.Now.ToString("MM/dd/yyyy");
        txtFromDate.Text = currentDate;
        txtToDate.Text = currentDate;
        if (status == 1)
        {
            gvAcknowledge.Visible = false;
            gvAcknowledge.DataSource = null;
            gvAcknowledge.DataBind();
        }
        else if (status == 2)
        {
            gvSentToBatch.Visible = false;
            gvSentToBatch.DataSource = null;
            gvSentToBatch.DataBind();
        }
        else if (status == 3)
        {
            gvBatchCreation.Visible = false;
            gvBatchCreation.DataSource = null;
            gvBatchCreation.DataBind();
        }

        else if (status == 4)
        {
            gvApproved.Visible = false;
            gvApproved.DataSource = null;
            gvApproved.DataBind();
        }
        else if (status == 5)
        {
            gvEscalation.Visible = false;
            gvEscalation.DataSource = null;
            gvEscalation.DataBind();
        }

        ddlAuditStatus.SelectedValue = "-1";



    }

}