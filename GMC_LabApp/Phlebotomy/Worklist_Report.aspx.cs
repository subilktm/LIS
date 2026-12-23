using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Configuration;
using System.Text;

using System.Windows.Forms;
using System.Linq;

public partial class MIS_Phlebotomy_Worklist_Report : System.Web.UI.Page
{
    string ip;
    bool success;

    private Int64 VisitID;
    private int PType;
   
    public string constr;

    private string BilledStatus;
    private string Payment;
    private Int64 Hosno;
    private string Status;

    protected void Page_Load(object sender, EventArgs e)
    {
        ip = Request.ServerVariables["REMOTE_ADDR"];
        constr = ConfigurationManager.ConnectionStrings["ConnString"].ToString();

        VisitID = Convert.ToInt32(Request.QueryString["visitid"]);
        PType = Convert.ToInt32(Request.QueryString["PatientType"]);
        BilledStatus = Convert.ToString(Request.QueryString["Billed"]);
        Payment = Convert.ToString(Request.QueryString["Payment"]);
        Hosno = Convert.ToInt32(Request.QueryString["HospNo"]);
        Status = Convert.ToString(Request.QueryString["Status"]);

        CheckSessionExpiry();

        if (!IsPostBack)
        {
          

            Session["PreviousBarcodeForReprint"] = "0";
            Session["update"] = Server.UrlEncode(System.DateTime.Now.ToString());
            ViewState["update"] = Session["update"];
            fillPatient(0, VisitID, PType, BilledStatus, Payment, Hosno, Status);
            fillServices(1, VisitID, PType, BilledStatus, Payment, Hosno, Status);
        }



    }

    void CheckSessionExpiry()
    {
        if (Session["UserId"] == null) Response.Redirect("~/Login.aspx");
    }
    private void fillPatient(Int16 Flag, Int64 VisitID, int PType, string billedstatus, string paymentstatus, Int64 hosno, string status)
    {



        PhlebotomyCls _billing = new PhlebotomyCls(constr);
        DataTable dt = _billing.LN_GetPendingLabServices(VisitID, PType, Flag, ip, billedstatus, paymentstatus, hosno, status);
        if (dt.Rows.Count > 0)
        {
            lblpname.Text = dt.Rows[0]["pname"].ToString();
            lbldoctor.Text = dt.Rows[0]["docname"].ToString();
            lblvisitdate.Text = string.Format("{0:dd-MM-yyyy}", Convert.ToDateTime(dt.Rows[0]["visitdate"]));
         
            lblcompany.Text = dt.Rows[0]["company"].ToString();


           
            lblHospNo.Text = dt.Rows[0]["hospno"].ToString();

            lblAge.Text = dt.Rows[0]["age"].ToString();
            lblLocationid.Text = dt.Rows[0]["IpLocation"].ToString();
            lblMobile.Text = dt.Rows[0]["mobile"].ToString();


            try
            {
                lblGender.Text = dt.Rows[0]["gender"].ToString();
                lblDOB.Text = string.Format("{0:dd-MM-yyyy}", dt.Rows[0]["dob"]);
            }
            catch
            {
            }
        }
    }



    private void fillServices(Int16 Flag, Int64 VisitID, int PType, string billedstatus, string paymentstatus, Int64 hosno, string status)
    {

        gvservices.DataSource = null;
        gvservices.DataBind();

        PhlebotomyCls _billing = new PhlebotomyCls(constr);
        DataTable dt = _billing.LN_GetPendingLabServices(VisitID, PType, Flag, ip, billedstatus, paymentstatus, hosno, status);
        Flag = 3;

        DataTable dtCount = _billing.LN_GetPendingLabServices(VisitID, PType, Flag, ip, billedstatus, paymentstatus, hosno, status);
       
        if (dt.Rows.Count > 0)
        {
            
    
            gvservices.DataSource = dt;
            gvservices.DataBind();
            System.Web.UI.WebControls.Label lblTotal = (System.Web.UI.WebControls.Label)gvservices.FooterRow.FindControl("lblTotal");
            lblTotal.Text = string.Format("{0:0,0.00}", dt.Compute("sum(amount)", ""));


        }
        else
        {
            gvservices.DataSource = null;
            gvservices.DataBind();
        }

       


        
    }






   
    protected void gvservices_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            // Barcode
            object objBarcode = DataBinder.Eval(e.Row.DataItem, "Barcode");
            string barcode = objBarcode == null ? "" : objBarcode.ToString();

            // SampleType
            object objSample = DataBinder.Eval(e.Row.DataItem, "SampleType");
            string sampleType = objSample == null ? "" : objSample.ToString();
            // BilledStatus
            object objBill = DataBinder.Eval(e.Row.DataItem, "BilledStatus");
            string billedStatus = objBill == null ? "" : objBill.ToString();
          

           
        }
    }
 


    protected void btnClose_Click(object sender, EventArgs e)
    {
       
        Session.Remove("BarcodeIndex");
    }

 



}