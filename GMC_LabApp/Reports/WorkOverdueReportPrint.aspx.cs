using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Text;
using GMCLab_BL;
using System.Configuration;
public partial class Reports_WorkOverdueReportPrint : System.Web.UI.Page
{
    Lab_BL objLab = new Lab_BL();
    Common_BL objComm = new Common_BL();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            BindData();
        }
    }
    private void BindData()
    {
        objLab.SubDeptId = Convert.ToInt32(Request["subdep"]);
        objLab.ServiceId = Convert.ToInt32(Request["ser"]);
        objLab.FromDate = Convert.ToDateTime(Request["fdt"]);
        objLab.ToDate = Convert.ToDateTime(Request["tdt"]);
        objLab.Location = ConfigurationManager.AppSettings["LabLocation"].ToString();
        objLab.PatientType = Convert.ToInt16(Request["ptype"]);
        DataTable dt = objLab.LN_WorkOverdueReport();
        StringBuilder sb = new StringBuilder();
        sb.Append("<table style='width:100%;' class='tblrpt' cellspacing='0' cellpadding='5'>");
        sb.Append("<tr><th style='width:50px'>SL No</th>");
        sb.Append("<th style='width:100px'>Hosp No</th>");
        sb.Append("<th>Department</th>");
        sb.Append("<th>Test Name</th>");
        sb.Append("<th style='width:120px'>Received On</th>");
        sb.Append("<th style='width:120px'>HOD Verified On</th>");
        sb.Append("<th style='width:75px; text-align:right'>TAT (Hours)</th>");
        sb.Append("<th style='width:75px; text-align:right'>Duration Taken (HH:MM)</th>");
        sb.Append("<th style='width:75px; text-align:right'>Over Due (HH:MM)</th>");
        sb.Append("<th style='width:50px'>Status</th></tr>");
        int slno = 1;
        int TotalTest = 0;
        int TotalTestInTAT = 0;
        int count = dt.Rows.Count;
        foreach (DataRow dr in dt.Rows)
        {
            sb.Append("<tr><td>" + slno.ToString() + "</td>");
            sb.Append("<td>" + dr["hospno"].ToString() + "</td>");
            sb.Append("<td>" + dr["subdeptname"].ToString() + "</td>");
            sb.Append("<td>" + dr["ServiceName"].ToString() + "</td>");
            sb.Append("<td>" + String.Format("{0:dd-MM-yyyy hh:mm}", dr["receiveddate"]) + "</td>");
            sb.Append("<td>" + String.Format("{0:dd-MM-yyyy hh:mm}", dr["hodverifydate"]) + "</td>");
            sb.Append("<td style='text-align:right'>" + dr["TotalHoursRequired"].ToString() + "</td>");
            sb.Append("<td style='text-align:right'>" + dr["HHTaken"].ToString() + ":" + String.Format("{0:00}", dr["MMTaken"]) + "</td>");
            if (Convert.ToDecimal(dr["TotalHoursRequired"]) >= Convert.ToDecimal(dr["TotalHoursTaken"]))
            {
                sb.Append("<td style='text-align:right'>" + dr["HH"].ToString() + ":" + String.Format("{0:00}", dr["MM"]) + "</td>");
            }
            else
            {
                sb.Append("<td style='text-align:right'>-" + dr["HH"].ToString() + ":" + String.Format("{0:00}", dr["MM"]) + "</td>");
            }
            //Test In TAT
            if (Convert.ToDecimal(dr["TotalHoursRequired"]) >= Convert.ToDecimal(dr["TotalHoursTaken"]))
            {
                sb.Append("<td style='background-color:#7AD658'>&nbsp;</td>");
                TotalTestInTAT++;
            }
            else //Test Not In TAT
            {

                sb.Append("<td style='background-color:#F07E67'>&nbsp;</td>");
            }
            sb.Append("</tr>");
            slno++;
            TotalTest++;
        }
        sb.Append("</table>");
        dvData.InnerHtml = sb.ToString();
        spnTotalTest.InnerText = TotalTest.ToString();
        spnTotalTestInTAT.InnerText = TotalTestInTAT.ToString();
        spnTotalTestBeyondTAT.InnerText = (TotalTest - TotalTestInTAT).ToString();
    }
}