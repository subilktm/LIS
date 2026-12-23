using System;
using System.Data;
using System.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;

public partial class Supervisorscreen : System.Web.UI.Page
{
    string constr = ConfigurationManager.ConnectionStrings["ConnString"].ToString();

    protected void Page_Load(object sender, EventArgs e)
    {
        CheckSessionExpiry();
        if (!IsPostBack)
        {

           
            string strFileName = "Phlebotomy/Supervisorscreen.aspx";
          
            cal1.EndDate = DateTime.Today;
            txtReqDate.Text= DateTime.Now.ToShortDateString();

            BindCloseReasons();
        }




    }
    void CheckSessionExpiry()
    {
        if (Session["UserId"] == null) Response.Redirect("~/Login.aspx");
    }
    private void LoadGrid()
    {
        PhlebotomyCls obj = new PhlebotomyCls(constr);
        if (ddlPatientType.SelectedValue == "")
        {
            return;

        }
        int patientType = ddlPatientType.SelectedValue == "0"
            ? 0
            : Convert.ToInt32(ddlPatientType.SelectedValue);

        DateTime? RequestedDate = null;

        //if (!string.IsNullOrWhiteSpace(txtReqDate.Text))
        //{
        //    RequestedDate = Convert.ToDateTime(txtReqDate.Text);
        //}


        if (!string.IsNullOrWhiteSpace(txtReqDate.Text))
            RequestedDate = Convert.ToDateTime(txtReqDate.Text);

        string searchvalue = txtSearch.Text.Trim();

        string phoneNo = null;
        string hospNo = null;
        

        if (ddlSearchType.SelectedValue == "1")
        {
            hospNo = txtSearch.Text.Trim();
        }
        else if (ddlSearchType.SelectedValue == "2")
        {
            phoneNo = txtSearch.Text.Trim();
        }

        DataTable dt = obj.GetEscalatedDetails(patientType,
                                               RequestedDate,
                                               hospNo,
                                               phoneNo);

        //DataTable dt = obj.GetEscalatedDetails(patientType, RequestedDate);

        gvData.DataSource = dt;
        gvData.DataBind();
        gvData.Visible = true;
        if (gvData.Rows.Count == 0)
        {
            pnlClose.Visible = false;
           
        }

    }

    protected void tmrAutoRefresh_Tick(object sender, EventArgs e)
    {
        gvData.PageIndex = 0;
        LoadGrid();
        pnlClose.Visible = false;
    }

    protected void btnFilter_Click(object sender, EventArgs e)
    {

        if (ddlPatientType.SelectedValue == "")
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(),
                "msg", "alert('Please select Patient Type');", true);
            return;
        }
        if (txtReqDate.Text == "")
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(),
                "msg", "alert('Please select date');", true);
            return;
        }
        if ((ddlSearchType.SelectedValue == "1" || ddlSearchType.SelectedValue == "2") && string.IsNullOrWhiteSpace(txtSearch.Text.Trim()))
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(),
                "msg", "alert('Please enter a search value.');", true);
            return;
        }
        gvData.PageIndex = 0;
        pnlClose.Visible = false;
        LoadGrid();
    }

    protected void gvData_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            string status = DataBinder.Eval(e.Row.DataItem, "Status").ToString();

            Label lblDot = (Label)e.Row.FindControl("lblDot");
            Label lblStatus = (Label)e.Row.FindControl("lblStatus");


        }

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Style["min-height"] = "50px";
            e.Row.Style["height"] = "auto";
        }
    }
    
    protected void gvData_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gvData.PageIndex = e.NewPageIndex;
        LoadGrid();
        pnlClose.Visible = false;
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
        var ddl = document.getElementById('" + ddlPatientType.ClientID + @"');
        if(ddl){ ddl.focus(); }
    }, 700);
",
 true);
    }


    protected void lnkSelect_Click(object sender, EventArgs e)
    {


        ddlCloseReason.SelectedIndex = 0;
        txtRemarks.Text = "";
        LinkButton lnk = (LinkButton)sender;
        GridViewRow row = (GridViewRow)lnk.NamingContainer;


        foreach (GridViewRow r in gvData.Rows)
        {
            r.CssClass = r.RowIndex % 2 == 0 ? "" : "";
        }


        row.CssClass = "selected-row";



        string hospno = lnk.CommandArgument;
        string pvrno = gvData.DataKeys[row.RowIndex]["Pvrno"].ToString();
        int ptype = Convert.ToInt32(gvData.DataKeys[row.RowIndex]["ptype"].ToString());
        int visitid = Convert.ToInt32(gvData.DataKeys[row.RowIndex]["visitid"].ToString());

        hfVisit.Value = Convert.ToString(gvData.DataKeys[row.RowIndex]["visitid"]);


        hfPvrno.Value = pvrno;

        hfHospNo.Value = hospno;

        LoadHistoryList(ptype, visitid);

        pnlClose.Visible = true;
        hfPType.Value = gvData.DataKeys[row.RowIndex]["ptype"].ToString();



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
        var ddl = document.getElementById('" + ddlCloseReason.ClientID + @"');
        if(ddl){ ddl.focus(); }
    }, 700);
",
 true);
    }


    protected void btnSave_Click(object sender, EventArgs e)   
    {
        string remarks = txtRemarks.Text;
        if (ddlCloseReason.SelectedValue == "0")
        {

            ScriptManager.RegisterStartupScript(this, this.GetType(),
                "msg", "alert('Please select a valid close reason.');", true);
            return;
        }
        if (remarks.Length > 500)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert",
                "alert('Remarks cannot exceed 500 characters');", true);
            return;
        }

      

        Int64 ptype = Convert.ToInt64(hfPType.Value);

        //Int64 pvrno = Convert.ToInt64(hfPvrno.Value);
        Int64 hosno = Convert.ToInt64(hfHospNo.Value);
        string user = Session["UserId"].ToString();
        Int64 reason = Convert.ToInt64(ddlCloseReason.SelectedValue);
        // string remarks = txtRemarks.Text;
        // Int64 ptype = Convert.ToInt64(ddlPatientType.SelectedValue);
        string pvrids = hfPvrno.Value;
        Int64 visitid = Convert.ToInt64(hfVisit.Value);



        PhlebotomyCls obj = new PhlebotomyCls(constr);

        bool isSaved = obj.SaveSupervisorEscalation(
            ptype,
            pvrids,
            remarks,
            reason,
            user,
            hosno,
            visitid
        );



        if (isSaved)
        {

            ScriptManager.RegisterStartupScript(this, this.GetType(),
                "msg", "alert('Saved Successfully');", true);


            ddlCloseReason.SelectedIndex = 0;
            txtRemarks.Text = "";

            pnlClose.Visible = false;

            LoadGrid();
        }
        else
        {

            ScriptManager.RegisterStartupScript(this, this.GetType(),
                "msg", "alert('Error while saving');", true);

            pnlClose.Visible = true;
        }




    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        pnlClose.Visible = false;

        ddlCloseReason.SelectedIndex = 0;
        txtRemarks.Text = "";
    }
    private void LoadHistoryList(int ptype, int visitid)
    {

        PhlebotomyCls obj = new PhlebotomyCls(constr);

        DataTable dt = obj.GetEscalatedHistoryDetails(ptype, visitid);

        if (dt.Rows.Count > 0)
        {
            lblHistory.Visible = true;
        }
        else
        {
            lblHistory.Visible = false;
        }

        gvhistoryList.DataSource = dt;
        gvhistoryList.DataBind();
    }

    private void BindCloseReasons()
    {
        PhlebotomyCls obj = new PhlebotomyCls(constr);

        ddlCloseReason.DataSource = obj.GetPhlebotomyEscalationReasons();
        ddlCloseReason.DataTextField = "Escale_Reason";
        ddlCloseReason.DataValueField = "EscalationreasonId";
        ddlCloseReason.DataBind();
    }
    protected void ddlSearchType_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtSearch.Text = "";
        txtSearch.Enabled = ddlSearchType.SelectedIndex > 0;

    }

    protected void btnClear_Click(object sender, EventArgs e)
    {

        ddlPatientType.SelectedValue = "" ;
        txtReqDate.Text = "";
        gvData.DataSource = null;
        gvData.DataBind();
        gvhistoryList.DataSource = null;
        gvhistoryList.DataBind();
        lblHistory.Visible = false;
        pnlClose.Visible = false;
        gvData.Visible = false;
        ddlSearchType.SelectedIndex = 0;
        txtSearch.Text = "";
        txtSearch.Enabled = false;

    }

}