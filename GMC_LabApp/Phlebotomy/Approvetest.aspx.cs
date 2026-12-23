using System;
using System.Data;
using System.Configuration;
//using MIS;
using System.Web.UI.WebControls;
using System.Web.UI;
using System.Text;
using System.Web;
using System.Web.UI.HtmlControls;

public partial class Approvetest : System.Web.UI.Page
{
    string constr = ConfigurationManager.ConnectionStrings["ConnString"].ToString();

    protected void Page_Load(object sender, EventArgs e)
    {

        CheckSessionExpiry();

        if (!IsPostBack)
        {
            // CommonCls _comm = new CommonCls(constr);
            //string strFileName = "Phlebotomy/Approvetest.aspx";
            //int intcheck = _comm.UserRights_Check(Session["UserId"].ToString(), strFileName);
            //if (intcheck == 0)
            //{
            //    StringBuilder sb = new StringBuilder();
            //    sb.Append("alert('You Dont Have the Permission to View this Page!');window.close();");
            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "CloseWindowScript", sb.ToString(), true);
            //    return;
            //}
            txtFromDate.Text = DateTime.Today.AddDays(-6).ToString("MM/dd/yyyy");
            txtToDate.Text = DateTime.Today.ToString("MM/dd/yyyy");
            ddlPatientType.SelectedValue = "0";
            //BindDoctors(0, 0);
            LoadGrid();

        }


    }

    void CheckSessionExpiry()
    {

        if (Session["UserId"] == null) Response.Redirect("~/Login.aspx");

    }

    //private void BindDoctors(int flag, int intDocDept)
    //{
    //    PhlebotomyCls _billing = new PhlebotomyCls(constr);
    //    DataTable dt = _billing.INS_RECP_doctors(flag, intDocDept);

    //    if (dt.Rows.Count > 0)
    //    {
    //        ddlDoctor.DataSource = dt;
    //        ddlDoctor.DataTextField = "DName";
    //        ddlDoctor.DataValueField = "empid";
    //        ddlDoctor.DataBind();
    //    }

    //    ddlDoctor.Items.Insert(0, new ListItem("---ALL---", "0"));
    //}

    private void LoadGrid()
    {
        PhlebotomyCls obj = new PhlebotomyCls(constr);

        long? hospNo = string.IsNullOrEmpty(txtHospitalID.Text)
            ? (long?)null
            : Convert.ToInt64(txtHospitalID.Text);

        int patientType = ddlPatientType.SelectedValue == "0"
            ? 0
            : Convert.ToInt32(ddlPatientType.SelectedValue);

        //int? doctorId = ddlDoctor.SelectedValue == "0"
        //    ? (int?)null
        //    : Convert.ToInt32(ddlDoctor.SelectedValue);

        //string billedStatus = ddlBilled.SelectedValue;
        //int elapsedTime = ddlTime.SelectedValue == "0"
        //    ? 0
        //    : Convert.ToInt32(ddlTime.SelectedValue);

        string patientName = txtPatientName.Text.Trim();
        //string paymentStatus = ddlInsurance.SelectedValue;
        string status = ddlStatus.SelectedValue;
        DateTime? fromDate = null;
        DateTime? toDate = null;

        if (!string.IsNullOrEmpty(txtFromDate.Text))
        {
            fromDate = DateTime.ParseExact(
                txtFromDate.Text,
                "MM/dd/yyyy",
                System.Globalization.CultureInfo.InvariantCulture);
        }

        if (!string.IsNullOrEmpty(txtToDate.Text))
        {
            toDate = DateTime.ParseExact(
                txtToDate.Text,
                "MM/dd/yyyy",
                System.Globalization.CultureInfo.InvariantCulture);
        }

        string phoneNo = txtPhoneNo.Text.Trim();

        long? pvrNo = string.IsNullOrEmpty(txtPvrNo.Text)
    ? (long?)null
    : Convert.ToInt64(txtPvrNo.Text);

        DataTable dt = obj.OP_GetRequestForApproval(
            hospNo,
            patientType,
            //doctorId,
            //billedStatus,
            //elapsedTime,
            patientName,
            //paymentStatus,
            status,
             fromDate,
             toDate,
             phoneNo,
             pvrNo
        );

        gvData.DataSource = dt;
        gvData.DataBind();
        gvData.SelectedIndex = -1;

    }
protected void btnFilter_Click(object sender, EventArgs e)
    {
        DateTime fromDate;
        DateTime toDate;

        if (!DateTime.TryParseExact(
            txtFromDate.Text,
            "MM/dd/yyyy",
            System.Globalization.CultureInfo.InvariantCulture,
            System.Globalization.DateTimeStyles.None,
            out fromDate))
        {
            ScriptManager.RegisterStartupScript(
                this,
                this.GetType(),
                "dateError",
                "alert('Please enter a valid From Date.');",
                true);
            return;
        }

        if (!DateTime.TryParseExact(
            txtToDate.Text,
            "MM/dd/yyyy",
            System.Globalization.CultureInfo.InvariantCulture,
            System.Globalization.DateTimeStyles.None,
            out toDate))
        {
            ScriptManager.RegisterStartupScript(
                this,
                this.GetType(),
                "dateError",
                "alert('Please enter a valid To Date.');",
                true);
            return;
        }

        DateTime maxToDate = fromDate.AddDays(6);

   
        if (toDate > maxToDate)
        {
            toDate = maxToDate;
        }

        if (toDate > DateTime.Today)
        {
            toDate = DateTime.Today;
        }

        txtToDate.Text = toDate.ToString("MM/dd/yyyy");

        LoadGrid();
    }


    //protected void btnAction_Click(object sender, EventArgs e)
    //{
    //    var btn = (Button)sender;
    //    string visitId = btn.CommandArgument;

    //    Response.Redirect("ApproveTestDetails.aspx?VisitID=" + visitId);
    //}

    protected void gvData_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            string status = DataBinder.Eval(e.Row.DataItem, "Status").ToString();

            Label lblDot = (Label)e.Row.FindControl("lblDot");
            Label lblStatus = (Label)e.Row.FindControl("lblStatus");

            object objRepeat = DataBinder.Eval(e.Row.DataItem, "IsRepeatTest");
            string isRepeat = objRepeat == null ? "" : objRepeat.ToString();

            if (isRepeat == "1")
            {

                e.Row.BackColor = System.Drawing.Color.FromArgb(230, 245, 230);
                e.Row.ForeColor = System.Drawing.Color.FromArgb(40, 80, 40);

                e.Row.ToolTip = "Repeat Test Sample";
            }

            HtmlImage imgNhi = (HtmlImage)e.Row.FindControl("imgnhiview");
            HtmlImage imgHospVip = (HtmlImage)e.Row.FindControl("imgishospvipview");

            object objNhi = DataBinder.Eval(e.Row.DataItem, "IsNhi");
            object objHospVip = DataBinder.Eval(e.Row.DataItem, "ishospvip");

            string isNhi = objNhi == null ? "" : objNhi.ToString();
            string isHospVip = objHospVip == null ? "" : objHospVip.ToString();

            // NHI image
            if (isNhi == "1" )
            {
                imgNhi.Src = ResolveUrl("~/images/NHII.png");
                imgNhi.Visible = true;
            }
            else
            {
                imgNhi.Visible = false;
            }

            // HospVIP image
            if (isHospVip == "1")
            {
                imgHospVip.Src = ResolveUrl("~/images/HospVIP.png");
                imgHospVip.Visible = true;
            }
            else
            {
                imgHospVip.Visible = false;
            }


            if (status.Contains("Pending"))
            {
                lblDot.Text = "🟡";
                lblStatus.ForeColor = System.Drawing.Color.Black;
            }
            //else if (status == "Pending – Rejected")
            //{
            //    lblDot.Text = "🟡";
            //    //lblStatus.ForeColor = System.Drawing.Color.Blue;
            //}
            //else if (status == "Pending – Partially Approved")
            //{
            //    lblDot.Text = "🟡";
            //    //lblStatus.ForeColor = System.Drawing.Color.Blue;
            //}
            else if (status.Contains("Escalated"))
            {
                lblDot.Text = "🔴";
                lblStatus.ForeColor = System.Drawing.Color.Black;
            }
            else if (status.Contains("Approved"))
            {
                lblDot.Text = "🟢";
                lblStatus.ForeColor = System.Drawing.Color.Black;
            }
        }
    }

    //protected void btnAction_Click(object sender, EventArgs e)
    //{
    //    Button btn = (Button)sender;
    //    GridViewRow row = (GridViewRow)btn.NamingContainer;

    //    string visitId = gvData.DataKeys[row.RowIndex]["visitid"].ToString();
    //    string hospNo = gvData.DataKeys[row.RowIndex]["hospno"].ToString();
    //    string payment = gvData.DataKeys[row.RowIndex]["PaymentStatus"].ToString();
    //    string billed = gvData.DataKeys[row.RowIndex]["BilledStatus"].ToString();
    //    string patientType = gvData.DataKeys[row.RowIndex]["ptype"].ToString();


    //    StringBuilder sb = new StringBuilder();

    //    sb.Append("window.open('Worlist_ServiceApprove.aspx?");
    //    sb.Append("HospNo=" + hospNo);
    //    sb.Append("&visitid=" + visitId);
    //    sb.Append("&Payment=" + payment);
    //    sb.Append("&Billed=" + billed);
    //    sb.Append("&PatientType=" + patientType);
    //    sb.Append("','_blank');");

    //    ScriptManager.RegisterStartupScript(this, this.GetType(),
    //        "OpenWindow", sb.ToString(), true);
    //}

    protected void btnAction_Click(object sender, EventArgs e)
    {
        Button btn = (Button)sender;
        GridViewRow row = (GridViewRow)btn.NamingContainer;

        string visitId = gvData.DataKeys[row.RowIndex]["visitid"].ToString();
        string hospNo = gvData.DataKeys[row.RowIndex]["hospno"].ToString();
        string payment = gvData.DataKeys[row.RowIndex]["PaymentStatus"].ToString();
        string billed = gvData.DataKeys[row.RowIndex]["BilledStatus"].ToString();
        string patientType = gvData.DataKeys[row.RowIndex]["ptype"].ToString();

        //StringBuilder sb = new StringBuilder();
        //sb.Append("window.open('Worlist_ServiceApprove.aspx?");

        //sb.Append("HospNo=" + hospNo);
        //sb.Append("&visitid=" + visitId);

        //if (ddlInsurance.SelectedValue != "0")
        //{
        //    sb.Append("&Payment=" + HttpUtility.UrlEncode(payment));
        //}

        //if (ddlBilled.SelectedValue != "0")
        //{
        //    sb.Append("&Billed=" + billed);
        //}

        //if (ddlPatientType.SelectedValue != "0")
        //{
        //sb.Append("&PatientType=" + patientType);
        //}

        //if (ddlStatus.SelectedValue != "0")
        //{
        //    sb.Append("&Status=" + ddlStatus.SelectedValue);
        //}



        //sb.Append("','_blank');");
        Response.Redirect("Worlist_ServiceApprove.aspx?HospNo=" + hospNo +
                  "&visitid=" + visitId +
                  "&PatientType=" + patientType);

        //ScriptManager.RegisterStartupScript(this, this.GetType(),
        //    "OpenWindow", sb.ToString(), true);
    }

    protected void gvData_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gvData.PageIndex = e.NewPageIndex;
        LoadGrid();
        ScriptManager.RegisterStartupScript(this, this.GetType(),
 "scrollBottom",
 @"
    setTimeout(function(){
        window.scrollTo({ 
            top: document.body.scrollHeight, 
            behavior: 'smooth' 
        });
    }, 300);

    setTimeout(function(){
        var ddl = document.getElementById('" + btnFilter.ClientID + @"');
        if(ddl){ ddl.focus(); }
    }, 700);
",
 true);
    }

    protected void btnClear_Click(object sender, EventArgs e)
    {
        ddlPatientType.SelectedValue = "0";
        ddlStatus.SelectedValue = "0";

        //ddlDoctor.SelectedValue = "0";
        //ddlInsurance.SelectedValue = "0";
        //ddlBilled.SelectedValue = "0";
        //ddlTime.SelectedValue = "0";

        txtHospitalID.Text = "";
        txtPatientName.Text = "";
        txtPvrNo.Text = "";
        txtPhoneNo.Text = "";

        LoadGrid();
    }

    //protected void btnAutoRefresh_Click(object sender, EventArgs e)
    //{
    //    PhlebotomyCls obj = new PhlebotomyCls(constr);

    //    long? hospNo = string.IsNullOrEmpty(txtHospitalID.Text)
    //        ? (long?)null
    //        : Convert.ToInt64(txtHospitalID.Text);
    //    ddlPatientType.SelectedValue = "2";
    //    int patientType = 2;

    //    int? doctorId = ddlDoctor.SelectedValue == "0"
    //        ? (int?)null
    //        : Convert.ToInt32(ddlDoctor.SelectedValue);

    //    string billedStatus = ddlBilled.SelectedValue;
    //    int elapsedTime = ddlTime.SelectedValue == "0"
    //        ? 0
    //        : Convert.ToInt32(ddlTime.SelectedValue);

    //    string patientName = txtPatientName.Text.Trim();
    //    string paymentStatus = ddlInsurance.SelectedValue;
    //    string status = ddlStatus.SelectedValue;

    //    DataTable dt = obj.OP_GetRequestForApproval(
    //        hospNo,
    //        patientType,
    //        doctorId,
    //        billedStatus,
    //        elapsedTime,
    //        patientName,
    //        paymentStatus,
    //        status
    //    );

    //    gvData.DataSource = dt;
    //    gvData.DataBind();
    //    gvData.SelectedIndex = -1;
    //}
}