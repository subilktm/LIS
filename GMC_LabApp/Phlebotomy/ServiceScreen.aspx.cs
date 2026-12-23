using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;


public partial class ServiceScreen : System.Web.UI.Page
{
    string constr = ConfigurationManager.ConnectionStrings["ConnString"].ToString();

    protected void Page_Load(object sender, EventArgs e)
    {
        CheckSessionExpiry();

        if (!IsPostBack)
        {
            gvData.Visible = false;
        }
    }

    private void CheckSessionExpiry()
    {
        if (Session["UserId"] == null)
        {
            Response.Redirect("~/Login.aspx");
        }
    }

    private void LoadGrid()
    {
  
        long? serviceId = string.IsNullOrEmpty(txtServiceId.Text)
? (long?)null
: Convert.ToInt64(txtServiceId.Text);
        string serviceName =  txtServiceName.Text.Trim().ToString();

        PhlebotomyCls obj = new PhlebotomyCls(constr);

        DataTable dt = obj.GetService(serviceId, serviceName);

        gvData.DataSource = dt;
        gvData.DataBind();

        gvData.Visible = true;
    }

    protected void lnkSelect_Click(object sender, EventArgs e)
    {
        LinkButton lnk = (LinkButton)sender;

        GridViewRow row = (GridViewRow)lnk.NamingContainer;

        string serviceId = lnk.CommandArgument;

        hfServiceId.Value = serviceId;

        lblServiceId.Text = serviceId;

        lblServiceName.Text =
            gvData.DataKeys[row.RowIndex]["ServiceName"].ToString();

        txtSampleType.Text =
            gvData.DataKeys[row.RowIndex]["SampleType"].ToString();

        pnlUpdate.Visible = true;

        ScriptManager.RegisterStartupScript(
     this,
     this.GetType(),
     "scrollBottom",
     @"
        setTimeout(function(){
            window.scrollTo({ 
                top: document.body.scrollHeight, 
                behavior: 'smooth' 
            });
        }, 300);

        setTimeout(function(){
            var txt = document.getElementById('" + txtSampleType.ClientID + @"');
            if(txt){ 
                txt.focus();
                txt.select();
            }
        }, 700);
        ",
     true
 );
    }

    protected void btnFilter_Click(object sender, EventArgs e)
    {
        string serviceId = txtServiceId.Text.Trim();
        string serviceName = txtServiceName.Text.Trim();

        if (string.IsNullOrWhiteSpace(serviceId) &&
            string.IsNullOrWhiteSpace(serviceName))
        {
            ScriptManager.RegisterStartupScript(
                this,
                this.GetType(),
                "msg",
                "alert('Please enter Service ID or Service Name.');",
                true);

            return;
        }

        gvData.PageIndex = 0;

        pnlUpdate.Visible = false;

        LoadGrid();
    }

    protected void btnUpdate_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(hfServiceId.Value))
        {
            ScriptManager.RegisterStartupScript(
                this,
                this.GetType(),
                "msg",
                "alert('Please select a service.');",
                true);

            return;
        }

        if (string.IsNullOrWhiteSpace(txtSampleType.Text))
        {
            ScriptManager.RegisterStartupScript(
                this,
                this.GetType(),
                "msg",
                "alert('Please enter Sample Type.');",
                true);

            return;
        }

        long serviceId = Convert.ToInt64(hfServiceId.Value);

        string sampleType = txtSampleType.Text.Trim();

        string user = Session["UserId"].ToString();


        PhlebotomyCls obj = new PhlebotomyCls(constr);

        obj.UpdateServiceSampleType(
            serviceId,
            sampleType,
            user
        );

       
            ScriptManager.RegisterStartupScript(
                this,
                this.GetType(),
                "msg",
                "alert('Sample Type updated successfully.');",
                true);

            pnlUpdate.Visible = false;

            hfServiceId.Value = "";
            lblServiceId.Text = "";
            lblServiceName.Text = "";
            txtSampleType.Text = "";

            LoadGrid();
        
    }

    protected void btnCancelUpdate_Click(object sender, EventArgs e)
    {
        pnlUpdate.Visible = false;

        hfServiceId.Value = "";
        lblServiceId.Text = "";
        lblServiceName.Text = "";
        txtSampleType.Text = "";
    }

    protected void btnClear_Click(object sender, EventArgs e)
    {
        txtServiceId.Text = "";
        txtServiceName.Text = "";

        gvData.DataSource = null;
        gvData.DataBind();
        pnlUpdate.Visible = false;
        gvData.Visible = false;
    }

    protected void gvData_PageIndexChanging(
        object sender,
        GridViewPageEventArgs e)
    {
        gvData.PageIndex = e.NewPageIndex;     
        LoadGrid();
    }
}