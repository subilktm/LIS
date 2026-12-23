using System;
using System.Configuration;
using System.Data;
using System.IO;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;


public partial class ConfirmedSampleReport : System.Web.UI.Page
{
    
    String constr = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        CheckSessionExpiry();
        
            constr = ConfigurationManager.ConnectionStrings["ConnString"].ToString();



        if (!IsPostBack)
        {
           
            string strFileName = "Phlebotomy/ConfirmedSampleReport.aspx";
           


            txtFromDate.Text = DateTime.Now.ToShortDateString();
            txtToDate.Text = DateTime.Now.ToShortDateString();
            divGrid.Visible = false;


        }

        btnView.Attributes.Add("onclick", "return Validate();");

    }
    void CheckSessionExpiry()
    {
        if (Session["UserId"] == null) Response.Redirect("~/Login.aspx");
    }
    
    protected void btnView_Click(object sender, EventArgs e)
    {
       

       
            DateTime fromdate = Convert.ToDateTime(txtFromDate.Text);
            DateTime toDate = Convert.ToDateTime(txtToDate.Text);


        PhlebotomyCls _billing = new PhlebotomyCls(constr);
        DataTable dt = _billing.GetConfirmedSampleDetails(fromdate,toDate);
        StringBuilder sb = new StringBuilder();
        try
        {
            if (dt.Rows.Count > 0)
            {
                gvConfirmedRpt.DataSource = dt;
                gvConfirmedRpt.DataBind();
                divGrid.Visible = true;
            }
            else
            {
                divGrid.Visible = false;
                sb.Append("alert('No Record Found!!!!');");
                ScriptManager.RegisterStartupScript(this, this.GetType(), "ErrorWindowScript",
                    sb.ToString(), true);
            }
        }
        catch (System.Exception ex)
        {
            throw (ex);
        }
    }

    protected void btnExcel_Click(object sender, EventArgs e)
    {
        DateTime fromdate = Convert.ToDateTime(txtFromDate.Text);
        DateTime toDate = Convert.ToDateTime(txtToDate.Text);

        PhlebotomyCls _billing = new PhlebotomyCls(constr);
        DataTable dt = _billing.GetConfirmedSampleDetails(fromdate, toDate);
        if (dt == null || dt.Rows.Count == 0)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert",
                "alert('No Record Found!!!!');", true);
            return; 
        }
        GridView gv = new GridView();
        gv.DataSource = dt;
        gv.DataBind();

        Response.Clear();
        Response.Buffer = true;
        Response.AddHeader("content-disposition", "attachment;filename=ConfirmedSamplesReport.xls");
        Response.Charset = "";
        Response.ContentType = "application/vnd.ms-excel";

        using (StringWriter sw = new StringWriter())
        {
            using (HtmlTextWriter hw = new HtmlTextWriter(sw))
            {
                
                sw.Write("<table>");
                sw.Write("<tr>");
                sw.Write("<td colspan='" + dt.Columns.Count + "' style='font-size:18px;font-weight:bold;text-align:center;'>Confirmed Sample Report</td>");
                sw.Write("</tr>");

                sw.Write("<tr>");
                sw.Write("<td colspan='" + dt.Columns.Count + "' style='text-align:center;'>");
                sw.Write("From: " + fromdate.ToString("dd-MMM-yyyy") + " To: " + toDate.ToString("dd-MMM-yyyy"));
                sw.Write("</td>");
                sw.Write("</tr>");

               
                sw.Write("<tr><td colspan='" + dt.Columns.Count + "'></td></tr>");
                sw.Write("</table>");

             
                gv.RenderControl(hw);

                Response.Write(sw.ToString());
                Response.Flush();
                Response.End();
            }
        }
    }
    protected void btnClear_Click(object sender, EventArgs e)
    {
       
        string currentDate = DateTime.Now.ToString("MM/dd/yyyy");
        txtFromDate.Text = currentDate;
        txtToDate.Text = currentDate;
        gvConfirmedRpt.DataSource = null;
        gvConfirmedRpt.DataBind();


        divGrid.Visible = false;
        hdnClosingdate.Value = "";
    }
}