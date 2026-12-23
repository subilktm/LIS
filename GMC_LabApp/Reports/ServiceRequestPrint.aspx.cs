using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Configuration;
using System.Text;
using GMCLab_BL;

public partial class Reports_ServiceRequestPrint : System.Web.UI.Page
{
    Lab_BL objLab = new Lab_BL();
    Common_BL objComm = new Common_BL();
    private string Location;
    private long VisitID;
    private short PType;
    protected void Page_Load(object sender, EventArgs e)
    {
        Location = ConfigurationManager.AppSettings["LabLocation"].ToString();
        VisitID = Convert.ToInt64(Request["Vid"]);
        PType = Convert.ToInt16(Request["PType"]);
        if (!IsPostBack)
        {
            fillPatientDetails(0);
            fillServiceRequests(1);            
        }
    }
    private void fillPatientDetails(Int16 Flag)
    {
        objLab.VisitId = VisitID;
        objLab.PatientType = PType;
        objLab.Flag = Flag;
        objLab.Location = Location;
        DataTable dt = objLab.LN_GetPendingLabServices();
        if (dt.Rows.Count > 0)
        {
            lblHospno.Text = dt.Rows[0]["hospno"].ToString();
            lblPatname.Text = dt.Rows[0]["pname"].ToString();
            lblDoctor.Text = dt.Rows[0]["docname"].ToString();
            lblVisitdate.Text = string.Format("{0:dd-MM-yyyy}", Convert.ToDateTime(dt.Rows[0]["visitdate"].ToString()));
            lblPvrno.Text = dt.Rows[0]["visitid"].ToString();
            lblSex.Text = dt.Rows[0]["gender"].ToString();
            lblage.Text = dt.Rows[0]["age"].ToString();
        }
    }
    private void fillServiceRequests(Int16 Flag)
    {
        objLab.VisitId = VisitID;
        objLab.PatientType = PType;
        objLab.Flag = Flag;
        objLab.Location = Location;
        DataTable dt = objLab.LN_GetPendingLabServices();    
        if (dt.Rows.Count > 0)
        {
            gvservices.DataSource = dt;
            gvservices.DataBind();
            Label lblTotal = (Label)gvservices.FooterRow.FindControl("lblTotal");
            lblTotal.Text = string.Format("{0:0,0.00}", dt.Compute("sum(amount)", ""));
        }        
    }
}