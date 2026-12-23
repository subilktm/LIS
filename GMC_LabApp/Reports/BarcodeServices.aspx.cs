using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Configuration;
using System.Text;
using GMCLab_BL;

public partial class Reports_BarcodeServices : System.Web.UI.Page
{
    Lab_BL objLab = new Lab_BL();
    Common_BL objComm = new Common_BL();
    private long VisitID;
    private short PType;
    private long Labid;
    private string Location;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserId"] == null)
        {
            ClientScript.RegisterStartupScript(this.GetType(), "close", "<script>window.close();</script>");
            return;
        }
        VisitID = Convert.ToInt64(Request["Vid"]);
        Labid = Convert.ToInt64(Request["lid"]);
        PType = Convert.ToInt16(Request["PType"]);
        Location = ConfigurationManager.AppSettings["LabLocation"].ToString();
      
        hdUserId.Value = Session["UserId"].ToString();

        objComm.UserId = Session["UserId"].ToString();
        objComm.FileName = "Reports/BarcodeReprint.aspx";
        if (!objComm.CheckUserRights())
        {
            Response.Redirect("../Exception.aspx?msgid=2");
        }
        if (Request.QueryString["ajaxfn"] != null)
        {
            AjaxServiceDetails();
        }
        if (!IsPostBack)
        {
            if (Request["success"] != null)
            {
                if (Request["success"].ToString() == "1")
                    lblMessage.Text = "Verified successfully";
                else
                    lblMessage.Text = "Error occured while doing verfication..";
            }
            hdLocation.Value = Location;
            hdPType.Value = PType.ToString();
            hdVisitNo.Value = VisitID.ToString();
            fillPatient();
            fillTestResult();
        }
    }
    private void AjaxServiceDetails()
    {
        Response.Clear();
        objLab.Location = Location;
        objLab.SubDeptId = Convert.ToInt32(Request["subid"]);
        objLab.VisitId = VisitID;
        objLab.PatientType = PType;
        objLab.Flag = 1;
        objLab.LabId = Convert.ToInt64(Request["lid"]);
        DataTable dt = objLab.LN_GetBarcodeWiseServices();
        foreach (DataRow dr in dt.Rows)
        {
            Response.Write(dr["servicename"].ToString() + "<br>");
        }
        Response.End();
    }
    private void fillTestResult()
    {
        objLab.Location = Location;
        objLab.PatientType = PType;
        objLab.VisitId = VisitID;
        objLab.LabId = Labid;
       
        DataTable dt = objLab.LN_GetBarcodeWiseServices();
        gvApproved.DataSource = dt;
        gvApproved.DataBind();
    }
    private void fillPatient()
    {
        objLab.Location = Location;
        objLab.VisitId = VisitID;
        objLab.PatientType = PType;
        if (PType == 1)
        {
            lblVisitDateHeader.Text = "Admission Date";
            lblVisitNoHeader.Text = "Inpatient No";
        }
        else if (PType == 2)
        {
            lblVisitDateHeader.Text = "Visit Date";
            lblVisitNoHeader.Text = "Visit No";
        }
        else
        {
            lblVisitDateHeader.Text = "Visit Date";
            lblVisitNoHeader.Text = "Direct Reg No";
        }
        DataRow drPatient = objLab.LN_PatientDetails();
        lblpname.Text = drPatient["PatientName"].ToString();
        lbldoctor.Text = drPatient["Doctor"].ToString();
        lblvisitdate.Text = string.Format("{0:dd-MM-yyyy}", Convert.ToDateTime(drPatient["VisitDate"]));
        lblvisitid.Text = drPatient["VisitNo"].ToString();
        lblcompany.Text = drPatient["Company"].ToString();
        lblHospitalNo.Text = drPatient["PatientNo"].ToString();
    }
    protected void gvApproved_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if (Convert.ToInt16(DataBinder.Eval(e.Row.DataItem, "groupid")) == 0)
            {
                ((LinkButton)e.Row.FindControl("lnkDetails")).Visible = true;
                ((LinkButton)e.Row.FindControl("lnkDetails")).Text = DataBinder.Eval(e.Row.DataItem, "TotServices").ToString() + " Services";
            }
            else
                ((LinkButton)e.Row.FindControl("lnkDetails")).Visible = false;

        }
    }
}