using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Reports_InsuranceApprovedServiceReport : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserId"] == null)
        {
            Response.Redirect("~/Login.aspx");
        }

        if (Session["UserId"].ToString() == "")
        {
            Response.Redirect("~/Login.aspx");
        }

        if (!IsPostBack)
        {
            txtFromDate.Text = DateTime.Today.AddDays(-7).ToShortDateString();
            txtToDate.Text = DateTime.Today.ToShortDateString();
        }
    }
}