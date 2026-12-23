using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using GMCLab_BL;
public partial class BloodBank_CancelletionDetailsRpt : System.Web.UI.Page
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
        objComm.FileName = "BloodBank/CancellationReport.aspx";
        if (!objComm.CheckUserRights())
        {
            Response.Redirect("../Exception.aspx?msgid=2");
        }
        if (!IsPostBack)
        {            
            LblPeriod.Text = "( " + Convert.ToDateTime(Request.QueryString["Fdt"].ToString()).ToString("MM/dd/yyyy") + " - " + Convert.ToDateTime(Request.QueryString["Tdt"].ToString()).ToString("MM/dd/yyyy") + " ) ";
            FillDetails();
        }
    }
    private void FillDetails()
    {
        DataTable Dt = new DataTable();
        GrdLab.DataSource = null;
        GrdLab.DataBind();
        try
        {
            objLab.FromDate = Convert.ToDateTime(Request.QueryString["Fdt"].ToString());
            objLab.ToDate = Convert.ToDateTime(Request.QueryString["Tdt"].ToString());
            Dt = objLab.GetCancelledServiceDetails();

            GrdLab.DataSource = Dt;
            GrdLab.DataBind();
        }
        catch (System.Exception ex)
        {
            lblMsg.Text = ex.Message.ToString();
        }
    }
}