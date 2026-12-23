using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using GMCLab_BL;
public partial class BloodBank_BBankWorkListReport : System.Web.UI.Page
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
        objComm.FileName = "BloodBank/BBankWorkListReport.aspx";
        if (!objComm.CheckUserRights())
        {
            Response.Redirect("../Exception.aspx?msgid=2");
        }
        if (!IsPostBack)
        {
            txtFromDate.Text = DateTime.Now.ToString("MM/dd/yyyy");
        }
    }
    protected void btnView_Click(object sender, EventArgs e)
    {
        FillWorkListDetails();
    }
    private void FillWorkListDetails()
    {
        DataTable Dt;
        try
        {
            objLab.FromDate = Convert.ToDateTime(txtFromDate.Text);
            Dt = objLab.BBank_GetLabWorkListReport();
            gvRequests.DataSource = Dt;
            gvRequests.DataBind();
        }
        catch (System.Exception ex)
        {
            lblMessage.Text = ex.Message.ToString();
        }
    }
}