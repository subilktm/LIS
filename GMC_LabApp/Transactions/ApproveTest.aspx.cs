using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Text;
using GMCLab_BL;
using System.Configuration;
using System.Web.UI.HtmlControls;

public partial class Transactions_ApproveTest : System.Web.UI.Page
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
        objComm.FileName = "Transactions/ApproveTest.aspx";
        if (!objComm.CheckUserRights())
        {
            Response.Redirect("../Exception.aspx?msgid=2");
        }
        if (!IsPostBack)
        {
            txtVisitDt.Text = DateTime.Now.ToShortDateString();
            fillLabTest();
        }
    }
    private void fillLabTest()
    {
        objLab.HospitalNo = txtHospNo.Text == "" ? 0 : Convert.ToInt64(txtHospNo.Text);
        objLab.VisitDate = txtVisitDt.Text;
        objLab.PatientType = Convert.ToInt16(ddlPatientType.SelectedValue);
        objLab.Location = ConfigurationManager.AppSettings["LabLocation"].ToString();
        objLab.Mobile = txtMobileNo.Text.Trim();
        objLab.VisitId = txtVisitNo.Text == "" ? 0 : Convert.ToInt64(txtVisitNo.Text);
        DataTable dt = objLab.LN_GetLabRequestForApproval();
        if (dt.Rows.Count > 0)
        {
            gvRequests.DataSource = dt;
            gvRequests.DataBind();
        }
        else
        {
            gvRequests.DataSource = null;
            gvRequests.DataBind();
        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        fillLabTest();
    }

    protected void ddlPatientType_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlPatientType.SelectedValue == "1")
        {
            lblVisitDt.Text = "Admission Date";
            lblVisitNo.Text = "Inpatient No";
        }
        else if (ddlPatientType.SelectedValue == "2")
        {
            lblVisitDt.Text = "Visit Date";
            lblVisitNo.Text = "Visit No";
        }
        else
        {
            lblVisitDt.Text = "Visit Date";
            lblVisitNo.Text = "Direct Reg No";
        }
        fillLabTest();
    }

    protected void gvRequests_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {
            if (objLab.PatientType == 1)
            {
                e.Row.Cells[2].Text = "Admission Date";
                e.Row.Cells[1].Text = "Inpatient No";
            }
            else if (objLab.PatientType == 2)
            {
                e.Row.Cells[2].Text = "Visit Date";
                e.Row.Cells[1].Text = "Visit No";
                e.Row.Cells[4].Visible = false;
            }
            else
            {
                e.Row.Cells[2].Text = "Visit Date";
                e.Row.Cells[1].Text = "Direct Reg No";
                e.Row.Cells[4].Visible = false;
            }
        }
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HtmlImage imgNhi = (HtmlImage)e.Row.FindControl("imgnhiview");
            HtmlImage imgHospVip = (HtmlImage)e.Row.FindControl("imgishospvipview");

            object objNhi = DataBinder.Eval(e.Row.DataItem, "IsNhi");
            object objHospVip = DataBinder.Eval(e.Row.DataItem, "ishospvip");

            string isNhi = objNhi == null ? "" : objNhi.ToString();
            string isHospVip = objHospVip == null ? "" : objHospVip.ToString();

            // NHI image
            if (isNhi == "1")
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
            if (objLab.PatientType != 1)
            {
                e.Row.Cells[4].Visible = false;
            }
        }

       

    }

    protected void btnTokenCall_Click(object sender, EventArgs e)
    {
        Button btn = (Button)sender;
        if (btn != null)
        {

            //Get the row that contains this button
            GridViewRow gvr = (GridViewRow)btn.NamingContainer;
            if (gvr != null)
            {
                HiddenField hdToken = (HiddenField)gvr.FindControl("hdToken"); ;
                if (hdToken != null && hdToken.Value != "0")
                {

                    if (ConfigurationManager.AppSettings["LabPrefix"].ToString() == "3")
                    {
                        Token Obj = new Token();
                        string IP = Request.ServerVariables["REMOTE_ADDR"];
                        string machineName = "";//= System.Environment.MachineName;
                        machineName = System.Net.Dns.GetHostEntry(IP).HostName;
                        Obj.CallFromDoctorOrVitals(hdToken.Value, machineName);
                    }
                    else if (ConfigurationManager.AppSettings["LabPrefix"].ToString() == "75")
                    {

                        CounterCallForJackys(hdToken.Value);
                    }
                }
            }
        }
    }
    //protected void ddlLocation_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    fillLabTest();
    //}


    protected void CounterCallForJackys( String QMSTokenNo)
    {
        TokenJackys ObjToken = new TokenJackys();
        ObjToken.LoginUser = Session["UserId"].ToString();

        try
        {
            DataSet Ds_Response = null;
            string UrlPath = "";
            string Url = "";
            string ip = Request.ServerVariables["REMOTE_ADDR"];
            string CounterNo = "";
            Url = System.Configuration.ConfigurationManager.AppSettings["TokenUrl"];
            
            DataTable Dt_Roomnumber = null;
            Dt_Roomnumber = ObjToken.GetBillingServiceNumber(ip, 1);

            if (Dt_Roomnumber != null)
            {
                if (Dt_Roomnumber.Rows.Count > 0)
                    CounterNo = Dt_Roomnumber.Rows[0]["RoomNumber"].ToString();
            }



            
            //CAll Ticket
            UrlPath = Url + "guiVersion=2&json=2&command=counterCall&counterNo=" + CounterNo + "&staffId=" + Session["UserId"].ToString() + "&ticketNo=" + QMSTokenNo + "&serviceNo=0";
            Ds_Response = ObjToken.CallTicket(UrlPath);
            String Error;

            if (Ds_Response != null)
            {
                if (Ds_Response.Tables.Contains("Error"))
                {
                    if (Ds_Response.Tables["Error"].Rows[0][0].ToString() == "8")
                    {
                        Error = Ds_Response.Tables["Error"].Rows[0][1].ToString();
                        StringBuilder sb = new StringBuilder();
                        sb.Append("alert('" + Error + "')");
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Windowsays", sb.ToString(), true);
                    }
                    else if (Ds_Response.Tables["Error"].Rows[0][0].ToString() == "100")
                    {
                        //log into Counter
                        UrlPath = Url + "guiVersion=2&json=2&command=counterOpen&counterNo=" + CounterNo + "&staffId=" + Session["UserId"].ToString() + "&serviceNo=0";
                        Ds_Response = ObjToken.LoginToCounter(UrlPath);
                        //CAll Ticket
                        UrlPath = Url + "guiVersion=2&json=2&command=counterCall&counterNo=" + CounterNo + "&staffId=" + Session["UserId"].ToString() + "&ticketNo=" + QMSTokenNo + "&serviceNo=0";
                        Ds_Response = ObjToken.CallTicket(UrlPath);

                        //if (Ds_Response.Tables.Contains("CounterCurrentTicket"))
                        //   // Btn.Text = "RECALL";
                        //else
                        //{
                        //    Error = "There is No Waiting TokenNumber To Call!";
                        //    StringBuilder sb = new StringBuilder();
                        //    sb.Append("alert('" + Error + "')");
                        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "Windowsays", sb.ToString(), true);
                        //}
                    }
                }
                else
                {
                    if (Ds_Response.Tables.Contains("CounterCurrentTicket"))
                    {
                       // Btn.Text = "RECALL";
                        //btncallnext.Visible = false;
                        //btnrecallTokenNo.Visible = true;
                        //btnrecallTokenNo.Text = "RECALL TOKEN NUMBER [" + Ds_Response.Tables["CounterCurrentTicket"].Rows[0][0].ToString() + "]";
                    }
                    else
                    {
                        Error = "There is No Waiting TokenNumber To Call!";
                        StringBuilder sb = new StringBuilder();
                        sb.Append("alert('" + Error + "')");
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Windowsays", sb.ToString(), true);
                    }
                }
            }
        }
        catch (System.Exception ex)
        {
           // ObjToken.SaveTokenLog("DoctorsDesk_Ins_Nurse_MedicalRecordNew.aspx", "btnrecallTokenNo_Click", ex.Message);
        }
    }
}