using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;
using System.Text;
using GMCLab_BL;
public partial class BloodBank_LabIntimationReport : System.Web.UI.Page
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
        objComm.FileName = "BloodBank/LabIntimationReport.aspx";
        if (!objComm.CheckUserRights())
        {
            Response.Redirect("../Exception.aspx?msgid=2");
        }
        if (!IsPostBack)
        {
            if (Convert.ToInt32(DateTime.Now.Month) >= 10)
                txtFromDate.Text = DateTime.Now.Month.ToString() + "/" + "01/" + DateTime.Now.Year.ToString();
            else
                txtFromDate.Text = "0" + DateTime.Now.Month.ToString() + "/01/" + DateTime.Now.Year.ToString();
            txtToDate.Text = DateTime.Now.ToString("MM/dd/yyyy");
        }
    }
    protected void BtnView_Click(object sender, EventArgs e)
    {
        DateTime dStime;
        DateTime.TryParseExact(txtFromDate.Text, "MM/dd/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out dStime);
        DateTime dEtime;
        DateTime.TryParseExact(txtToDate.Text, "MM/dd/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out dEtime);
        StringBuilder sb = new StringBuilder();
        sb.Append("window.open('LabIntimationReportDetails.aspx?Fdt=" + dStime + "&Tdt=" + dEtime + "','','focus=0,left=50,top=30,bottom=30,height=600, menubar=yes, width=1000,scrollbars=yes,location=0,resizable=0')");
        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "ErrorWindowScript",
        sb.ToString(), true);
    }
}