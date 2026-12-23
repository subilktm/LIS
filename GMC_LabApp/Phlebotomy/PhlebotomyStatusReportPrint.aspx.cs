using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Reports_PhlebotomyStatusReportPrint : System.Web.UI.Page
{
    PhlebotomyCls _pb = new PhlebotomyCls();
    protected void Page_Load(object sender, EventArgs e)
    {
        CheckSessionExpiry();
        GenerateReport();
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
    private void GenerateReport()
    {
        Int16 PType = Convert.ToInt16(Request.QueryString["ptype"]);

        DateTime? FromDate = null;
        DateTime? ToDate = null;

        if (!string.IsNullOrWhiteSpace(Request.QueryString["fdt"]))
        {
            FromDate = Convert.ToDateTime(Request.QueryString["fdt"]);
        }

        if (!string.IsNullOrWhiteSpace(Request.QueryString["tdt"]))
        {
            ToDate = Convert.ToDateTime(Request.QueryString["tdt"]);
        }
        DataTable dt = _pb.GetPhlebotomyStatusReport(PType, FromDate, ToDate);

        if (dt.Rows.Count>0)
        {
            gvPhlebotomyData.DataSource = dt;
            gvPhlebotomyData.DataBind();
        }
    }

    protected void btnExport_Click(object sender, EventArgs e)
    {
        DateTime fromDt = Convert.ToDateTime(Request.QueryString["fdt"]);
        DateTime toDt = Convert.ToDateTime(Request.QueryString["tdt"]);
        Int16 PType = Convert.ToInt16(Request.QueryString["ptype"]);
        try
        {
            DataTable dtExport = new DataTable();
            dtExport = _pb.GetPhlebotomyStatusReport(PType, fromDt, toDt);
            if (dtExport.Rows.Count > 0)
            {
                if (dtExport != null && dtExport.Rows.Count > 0)
                {
                    string attachment = "attachment; filename=PhlebotomyStatusReport" + DateTime.Now.ToString("dd'-'MMM'-'yyyy") + ".xls";
                    Response.ClearContent();
                    Response.AddHeader("content-disposition", attachment);
                    Response.ContentType = "application/vnd.ms-excel";
                    string tab = "";
                    foreach (DataColumn dc in dtExport.Columns)
                    {
                        Response.Write(tab + dc.ColumnName);
                        tab = "\t";
                    }
                    Response.Write("\n");
                    int i;
                    foreach (DataRow dr in dtExport.Rows)
                    {
                        tab = ""; for (i = 0; i < dtExport.Columns.Count; i++) 
                        { 
                            string value = dr[i].ToString().Replace("\t", " ").Replace("\r", " ").Replace("\n", " "); 
                            Response.Write(tab + value); tab = "\t";
                        }
                        Response.Write("\r\n");
                    }
                    Response.End();
                }
                else
                {
                    lblMessage.Text = "No Records Found";
                    lblMessage.Visible = true;

                }
            }
        }
        catch (System.Exception ex)
        {
            lblMessage.Text = ex.Message;
            lblMessage.Visible = true;

        }
    }
}