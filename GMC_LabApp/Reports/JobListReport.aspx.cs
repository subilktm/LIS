using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using GMCLab_BL;
using System.Globalization;
using System.Data;
using System.Text;
using System.IO;
using System.Web.UI.HtmlControls;
public partial class Reports_JobListReport : System.Web.UI.Page
{
    Lab_BL objLab = new Lab_BL();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            txtFromDate.Text = DateTime.Now.ToString("MM/dd/yyyy hh:mm:ss tt"); //+" 12:00:00 AM";
            txtToDate.Text = DateTime.Now.AddHours(1).ToString("MM/dd/yyyy hh:mm:ss tt");// +" 12:30:00 AM";
        }
    }
    DataTable tbl = null;
    protected void btnSearch_Click(object sender, EventArgs e)
    {

        //string ftime = (string.Format("{0}:{1}:{2} {3}", TSFromTime.Hour, TSFromTime.Minute, TSFromTime.Second, TSFromTime.AmPm));
        //DateTime dt;
        //string txtDt = txtDate.Text;
        //DateTime.TryParseExact(txtDt, "MM/dd/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out dt);
        //string fDate = dt.ToShortDateString() + " " + ftime;
        //objLab.FromDate = Convert.ToDateTime(fDate);



        //string ttime = (string.Format("{0}:{1}:{2} {3}", TSToTime.Hour, TSToTime.Minute, TSToTime.Second, TSToTime.AmPm));
        //string tDate = dt.ToShortDateString() + " " + ttime;
        //objLab.ToDate = Convert.ToDateTime(tDate);


        DateTime fromDt = DateTime.ParseExact(txtFromDate.Text, "MM/dd/yyyy hh:mm:ss tt", CultureInfo.InvariantCulture);
        DateTime toDt = DateTime.ParseExact(txtToDate.Text, "MM/dd/yyyy hh:mm:ss tt", CultureInfo.InvariantCulture);
        string SampleStatus = ddlSampleStatus.SelectedValue;
        if (fromDt > toDt)
        {
            lblMessage.Text = "From Date Should be less than To Date";
            return;
        }

        objLab.FromDate = fromDt;
        objLab.ToDate = toDt;

        tbl = new DataTable();
        tbl = objLab.GetJobList(SampleStatus);
        if (tbl.Rows.Count > 0)
        {
            gvJobList.DataSource = tbl;
            gvJobList.DataBind();
            lblMessage.Text = "";
            lblLocation.Text = "Location: " + System.Configuration.ConfigurationManager.AppSettings["LabLocation"].ToString();
            lblFromDate.Text = "From Date: " + fromDt.ToString("dd'-'MMM'-'yyyy hh:mm:ss tt");
            lblToDate.Text = "To Date: " + toDt.ToString("dd'-'MMM'-'yyyy hh:mm:ss tt");
            btnPrint.Visible = true;
            lblLocation.Visible = true;
            lblFromDate.Visible = true;
            lblToDate.Visible = true;
        }
        else
        {
            gvJobList.DataSource = null;
            gvJobList.DataBind();
            btnPrint.Visible = false;
            lblLocation.Visible = false;
            lblFromDate.Visible = false;
            lblToDate.Visible = false;
            lblMessage.Text = "No Records Found";
        }
    }
    protected void btnExport_Click(object sender, EventArgs e)
    {
        DateTime fromDt = Convert.ToDateTime(txtFromDate.Text);
        DateTime toDt = Convert.ToDateTime(txtToDate.Text);
        string SampleStatus = ddlSampleStatus.SelectedValue;
        if (fromDt > toDt)
        {
            lblMessage.Text = "From Date Should be less than To Date";
            return;
        }
        try
        {
            objLab.FromDate = fromDt;
            objLab.ToDate = toDt;
            tbl = new DataTable();
            tbl = objLab.GetJobList(SampleStatus);
            if (tbl.Rows.Count > 0)
            {
                if (tbl != null && tbl.Rows.Count > 0)
                {
                    string attachment = "attachment; filename=JobListReport_" + DateTime.Now.ToString("dd'-'MMM'-'yyyy") + ".xls";
                    Response.ClearContent();
                    Response.AddHeader("content-disposition", attachment);
                    Response.ContentType = "application/vnd.ms-excel";
                    string tab = "";
                    foreach (DataColumn dc in tbl.Columns)
                    {
                        Response.Write(tab + dc.ColumnName);
                        tab = "\t";
                    }
                    Response.Write("\n");
                    int i;
                    foreach (DataRow dr in tbl.Rows)
                    {
                        tab = "";
                        for (i = 0; i < tbl.Columns.Count; i++)
                        {
                            Response.Write(tab + dr[i].ToString());
                            tab = "\t";
                        }
                        Response.Write("\n");
                    }
                    Response.End();
                }
                else
                {
                    lblMessage.Text = "No Records Found";
                }
            }
        }
        catch (System.ApplicationException ex)
        {
            lblMessage.Text = ex.Message;
        }
    }

}