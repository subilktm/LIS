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

public partial class Worlist_ServiceApprove : System.Web.UI.Page
{
    string ip;
    bool success;
    string TestRepeat;

    private Int64 VisitID;
    private int PType;
    string LabPrefix;
    public string constr;

    private string BilledStatus;
    private string Payment;
    private Int64 Hosno;
    private string Status;
    string barcode;
    Int64 labId;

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
      
        DataTable LocationDetails = fillProviderDetails();

        LabPrefix = LocationDetails.Rows[0]["LabPrefix"].ToString();

        CheckSessionExpiry();

        if (!IsPostBack)
        {
            
            string strFileName = "Phlebotomy/Approvetest.aspx";
           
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

    protected void btnAutoRefresh_Click(object sender, EventArgs e)
    {
        fillPatient(0, VisitID, PType, BilledStatus, Payment, Hosno, Status);
        fillServices(1, VisitID, PType, BilledStatus, Payment, Hosno, Status);
    }

    private DataTable fillProviderDetails()
    {
        PhlebotomyCls _pb = new PhlebotomyCls(constr);
        DataTable dt = _pb.LocationDetails();
        return dt;
    }
    private void fillPatient(Int16 Flag, Int64 VisitID, int PType, string billedstatus, string paymentstatus, Int64 hosno, string status)
    {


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

        PhlebotomyCls _billing = new PhlebotomyCls(constr);
  
        DataTable dt = _billing.LN_GetPendingLabServices(VisitID, PType, Flag, ip, billedstatus, paymentstatus, hosno, status);
        if (dt.Rows.Count > 0)
        {
            lblpname.Text = dt.Rows[0]["pname"].ToString();
            lbldoctor.Text = dt.Rows[0]["docname"].ToString();
            lblvisitdate.Text = string.Format("{0:dd-MM-yyyy}", Convert.ToDateTime(dt.Rows[0]["visitdate"]));
            lblvisitid.Text = dt.Rows[0]["visitid"].ToString();
            lblcompany.Text = dt.Rows[0]["company"].ToString();

            hdnGroupid.Value = dt.Rows[0]["GroupID"].ToString();


            hdnHospno.Value = dt.Rows[0]["hospno"].ToString();
            lblHospNo.Text = dt.Rows[0]["hospno"].ToString();

            HdnBGender.Value = dt.Rows[0]["BGender"].ToString();
            HdnInitial.Value = dt.Rows[0]["PatInit"].ToString();
            HiddenFullname.Value = dt.Rows[0]["pname"].ToString();


            HdnBDOB.Value = dt.Rows[0]["BDOB"].ToString();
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
            /*------------- SHARHAH INVOICE -----------------*/
            hdnVoucherType.Value = "0";
            hdnVoucherNo.Value = "0";
            if (dt.Rows[0]["invoice"] != DBNull.Value && Convert.ToInt32(dt.Rows[0]["invoice"].ToString()) > 0)
            {
                hdnVoucherType.Value = "1";
                hdnVoucherNo.Value = dt.Rows[0]["invoice"].ToString();
            }
            else
            {
                hdnVoucherType.Value = "2";
                hdnVoucherNo.Value = dt.Rows[0]["receipt"].ToString();
            }

            /*------------------------------------------------*/
            gvservices.DataSource = dt;
            gvservices.DataBind();
            if (gvservices.Rows.Count > 0) { }

        }
        else
        {
            gvservices.DataSource = null;
            gvservices.DataBind();

        }

        bool hasBarcode = false;

        for (int i = 0; i < gvservices.Rows.Count; i++)
        {
            object barcodeObj = gvservices.DataKeys[i]["Barcode"];

            if (barcodeObj != null && barcodeObj.ToString().Trim() != "")
            {
                hasBarcode = true;
                break;
            }
        }

        barcodePrintlbl.Visible = hasBarcode;

        if (dtCount.Rows.Count > 0)
        {
            lbltotal.Text = dtCount.Rows[0]["Total"].ToString();
            lblapproved.Text = dtCount.Rows[0]["Approved"].ToString();
            lblnotapproved.Text = (Convert.ToInt32(dtCount.Rows[0]["Total"]) - Convert.ToInt32(dtCount.Rows[0]["Approved"])).ToString();
            lblIsclosed.Text = Convert.ToInt32(dtCount.Rows[0]["Isclosed"]).ToString();
            lblCustomerIsClosed.Text = Convert.ToInt32(dtCount.Rows[0]["ISCustomerClosed"]).ToString();
        }
    }




    protected void btnApprove_Click(object sender, EventArgs e)
    {
        bool isAnyChecked = false;
        PhlebotomyCls _billing = new PhlebotomyCls(constr);
        DataTable dt = _billing.CheckIP(ip);
        if (dt.Rows.Count == 0 ||
     string.IsNullOrWhiteSpace(dt.Rows[0]["Result"].ToString()))
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert",
                "alert('Invalid Lab Location IP!');", true);
            return;
        }

        foreach (GridViewRow gvr in gvservices.Rows)
        {
            System.Web.UI.WebControls.CheckBox chkcheck = (System.Web.UI.WebControls.CheckBox)gvr.FindControl("chkcheck");

            if (chkcheck.Checked)
            {
                isAnyChecked = true;
                break;
            }
        }
        if (!isAnyChecked)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert",
                "alert('No samples selected. Please select at least one sample to Approve.');", true);
            return;
        }

        if (Session["update"].ToString() == ViewState["update"].ToString())
        {

            DataTable dtLabService = new DataTable();
            dtLabService.Columns.Add("ServiceId");
            dtLabService.Columns.Add("PvrId");
            dtLabService.Columns.Add("RequestDt");
            dtLabService.Columns.Add("RejectedBarcode");
            dtLabService.Columns.Add("Sampletype");
            dtLabService.Columns.Add("IsRepeatTest");


            DataTable dtAutoService = new DataTable();
            dtAutoService.Columns.Add("ServiceId");
            dtAutoService.Columns.Add("PvrId");
            dtAutoService.Columns.Add("RequestDt");


            int Flag = 0;

            DataTable dtPatient = _billing.LN_GetPendingLabServices(VisitID, PType, Flag, ip, BilledStatus, Payment, Hosno, Status);
           
            Int64 HospitalNo = Convert.ToInt64(dtPatient.Rows[0]["hospno"].ToString());
            string FirstName = dtPatient.Rows[0]["fname"].ToString();
            string MiddleName = dtPatient.Rows[0]["mname"].ToString();
            string LastName = dtPatient.Rows[0]["lname"].ToString();
            short Gender = Convert.ToInt16(dtPatient.Rows[0]["genderval"]);
            DateTime DOB = Convert.ToDateTime(dtPatient.Rows[0]["DOB"]);
            string VisitDate = dtPatient.Rows[0]["visitdate"].ToString();
            string ApptTime = Convert.ToString(DateTime.Now.ToShortTimeString());

            string UserId = Session["UserId"].ToString();

            Flag = 1;
            DataTable dtSampleList = _billing.LN_GetPendingLabServices(VisitID, PType, Flag, ip, BilledStatus, Payment, Hosno, Status);



            int ServCount = 0;
            foreach (GridViewRow gvr in gvservices.Rows)
            {
                System.Web.UI.WebControls.CheckBox chkcheck = (System.Web.UI.WebControls.CheckBox)gvr.FindControl("chkcheck");
                HiddenField hdnServiceID = (HiddenField)gvr.FindControl("hdnServiceID");
                HiddenField hdnIsManual = (HiddenField)gvr.FindControl("hdIsManual");
                if (chkcheck.Checked == true)
                {
                    DataRow drService = dtLabService.NewRow();
                    drService["Serviceid"] = hdnServiceID.Value;
                    drService["PvrId"] = Convert.ToInt64(gvservices.DataKeys[gvr.RowIndex].Value);
                    drService["RequestDt"] = ((HiddenField)gvr.FindControl("hdVisitDate")).Value;
                    drService["RejectedBarcode"] = ((HiddenField)gvr.FindControl("hdRejectedBarcode")).Value;
                    drService["SampleType"] = ((HiddenField)gvr.FindControl("hdSampletype")).Value;
                    drService["IsRepeatTest"] = ((HiddenField)gvr.FindControl("hdrepeattest")).Value;

                    dtLabService.Rows.Add(drService);
                    ServCount++;
                }
            }

            List<BarcodeItem> barcodeList = new List<BarcodeItem>();

            if (dtSampleList != null && dtSampleList.Rows.Count > 0)
            {
                labId = _billing.LN_Laboratoryid_SAVE();
                barcode = LabPrefix + PType + labId.ToString();
                barcodeList.Add(new BarcodeItem
                {
                    Barcode = barcode,
                });
                List<string> pvrIds = new List<string>();

                foreach (DataRow row in dtLabService.Rows)
                {
                    if (row["PvrId"] != DBNull.Value)
                    {
                        pvrIds.Add(row["PvrId"].ToString());
                    }
                }

                string pvrId = string.Join(",", pvrIds);

                success = _billing.LN_SaveApproveServices(VisitID, PType, ApptTime, UserId, labId, pvrId, dtLabService, barcode, ip);


            }
            foreach (GridViewRow gvr in gvservices.Rows)
            {
                System.Web.UI.WebControls.CheckBox chkcheck =
                    (System.Web.UI.WebControls.CheckBox)gvr.FindControl("chkcheck");

                if (chkcheck != null)
                {
                    if (chkcheck.Checked)
                    {
                        chkcheck.Checked = false;
                    }
                    chkcheck.Checked = false;
                }
            }

            if (success)

            {

                Session["BarcodeList"] = barcodeList;
                Session["BarcodeIndex"] = 0;
                printBarcode();
                fillServices(1, VisitID, PType, BilledStatus, Payment, Hosno, Status);

            }
            else
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("alert('Error occured. Please retry!');window.close();");
                ScriptManager.RegisterStartupScript(this, this.GetType(), "CloseWindowScript", sb.ToString(), true);
                return;
            }
        }
    }


    public void printBarcode()
    {
        List<BarcodeItem> barcodeList = Session["BarcodeList"] as List<BarcodeItem>;

        DataTable barcode = new DataTable();
        barcode.Columns.Add("barcode", typeof(string));
        barcode.Columns.Add("hospno", typeof(string));
        barcode.Columns.Add("Initial", typeof(string));
        barcode.Columns.Add("Fullname", typeof(string));
        barcode.Columns.Add("SampleType", typeof(string));
        barcode.Columns.Add("Patientname", typeof(string));


        foreach (var item in barcodeList)
        {
            DataRow dr = barcode.NewRow();

            if (string.IsNullOrEmpty(item.Barcode))
            {
                dr["barcode"] = "";
            }
            else
            {
                dr["barcode"] = "*" + item.Barcode + "*";
            }
            dr["hospno"] = hdnHospno.Value + '-' + HdnBDOB.Value + '-' + HdnBGender.Value;
            dr["Initial"] = HdnInitial.Value;
            dr["SampleType"] = item.SampleType;
            if (string.IsNullOrEmpty(item.Barcode))
            {
                dr["Patientname"] = lblpname.Text;

            }
            else
            {
                dr["Patientname"] = "";
            }


            barcode.Rows.Add(dr);
        }

        dlBarcode.DataSource = barcode;
        dlBarcode.DataBind();

        ModalPopupExtender1.Show();
        lblSuccess.Visible = true;
        lblSuccess.Text = "Lab Services Saved Successfully...";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "hideMsg","setTimeout(function(){ document.getElementById('" + lblSuccess.ClientID + "').style.display='none'; }, 3000);",
    true);
    }

    public void printallBarcode()
    {
        PhlebotomyCls _billing = new PhlebotomyCls(constr);
        DataTable dtSampleList = _billing.LN_GetPendingLabServices(VisitID, PType, 1, ip, BilledStatus, Payment, Hosno, Status);


        List<BarcodeItem> barcodeList = new List<BarcodeItem>();

   
        var filteredBarcodeItems = dtSampleList.AsEnumerable()
            .Where(row => !string.IsNullOrEmpty(row.Field<string>("Barcode")))
            .Select(row => new BarcodeItem
            {
                Barcode = row.Field<string>("Barcode"),
                SampleType = row.Field<string>("SampleType")
            }).ToList();

        barcodeList.AddRange(filteredBarcodeItems);
        DataTable barcode = new DataTable();
        barcode.Columns.Add("barcode", typeof(string));
        barcode.Columns.Add("hospno", typeof(string));
        barcode.Columns.Add("Initial", typeof(string));
        barcode.Columns.Add("SampleType", typeof(string));
        barcode.Columns.Add("Patientname", typeof(string));


        foreach (var item in barcodeList)
        {
            DataRow dr = barcode.NewRow();

            if (!string.IsNullOrEmpty(item.Barcode) && lblcompany.Text != "Self Payment")
            {
                if (string.IsNullOrEmpty(item.Barcode))
                {
                    dr["barcode"] = "";
                }
                else
                {
                    dr["barcode"] = "*" + item.Barcode + "*";
                }
                dr["hospno"] = hdnHospno.Value + '-' + HdnBDOB.Value + '-' + HdnBGender.Value;
                dr["Initial"] = HdnInitial.Value;
                dr["SampleType"] = item.SampleType;
                if (string.IsNullOrEmpty(item.Barcode))
                {
                    dr["Patientname"] = lblpname.Text;

                }
                else
                {
                    dr["Patientname"] = "";
                }

                barcode.Rows.Add(dr);
            }
            else if (lblcompany.Text == "Self Payment")
            {
                if (!string.IsNullOrEmpty(item.Barcode))
                {
                   
                    dr["barcode"] = "*" + item.Barcode + "*";
                   
                    dr["hospno"] = hdnHospno.Value + '-' + HdnBDOB.Value + '-' + HdnBGender.Value;
                    dr["Initial"] = HdnInitial.Value;
                    dr["SampleType"] = item.SampleType;
                    if (string.IsNullOrEmpty(item.Barcode))
                    {
                        dr["Patientname"] = lblpname.Text;

                    }
                    else
                    {
                        dr["Patientname"] = "";
                    }

                    barcode.Rows.Add(dr);
                }
            }
        }

        dlBarcode.DataSource = barcode;
        dlBarcode.DataBind();

        ModalPopupExtender1.Show();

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

            object objCol = DataBinder.Eval(e.Row.DataItem, "IsSampledCollected");
            string isCollect = objCol == null ? "" : objCol.ToString();

            // IsRepeatTest
            object objRepeat = DataBinder.Eval(e.Row.DataItem, "IsRepeatTest");
            string isRepeat = objRepeat == null ? "" : objRepeat.ToString();



            // Controls
            System.Web.UI.WebControls.CheckBox chk = (System.Web.UI.WebControls.CheckBox)e.Row.FindControl("chkcheck");
            System.Web.UI.WebControls.CheckBox chkCollect =  (System.Web.UI.WebControls.CheckBox)e.Row.FindControl("chkCollect");

            LinkButton lnkPrint = (LinkButton)e.Row.FindControl("LinkButton1");

            if (lnkPrint != null) lnkPrint.Visible = true;


            if (billedStatus == "NO" || billedStatus == "")
            {


                if (PType != 1)
                {
                    e.Row.BackColor = System.Drawing.Color.FromArgb(255, 243, 205);
                    e.Row.ForeColor = System.Drawing.Color.DarkGoldenrod;
                }
            }

            if (chkCollect != null)
            {
                if (billedStatus == "NO")
                {
                    chkCollect.Visible = true;
                    chkCollect.InputAttributes["data-collect-allowed"] = "true";
                }
                else
                {
                    chkCollect.Visible = false;
                    chkCollect.InputAttributes["data-collect-allowed"] = "false";
                }

                
               
            }

            if (string.IsNullOrEmpty(sampleType) || sampleType == "")
            {

                e.Row.BackColor = System.Drawing.Color.FromArgb(255, 204, 204);
                e.Row.ForeColor = System.Drawing.Color.DarkRed;
            }


            if (isRepeat == "1")
            {

                e.Row.BackColor = System.Drawing.Color.FromArgb(200, 230, 200);
                e.Row.ForeColor = System.Drawing.Color.Black;

                e.Row.ToolTip = "Repeat Test Sample";
            }

            if (isCollect == "True")
            {
                chkCollect.Visible = false;
                chkCollect.InputAttributes["data-collect-allowed"] = "false";
            }

            if (hdnGroupid.Value == "0")
            {
                if (string.IsNullOrEmpty(barcode) || barcode == "")
                {
                    lnkPrint.Visible = false;
                }
            }

           
            if (string.IsNullOrEmpty(barcode) || barcode == "")

            {
                if ((billedStatus == "NO") || billedStatus == "")
                {
                    if (chk != null)
                        chk.Visible = false;
                }

                if ((billedStatus == "YES"))
                {
                    if (lnkPrint != null)
                        lnkPrint.Visible = false;
                }

            }

            if (string.IsNullOrEmpty(sampleType) || sampleType == "")
            {

                if (chk != null)
                    chk.Visible = false;

                if (lnkPrint != null)
                    lnkPrint.Visible = false;
            }
            if ((billedStatus == "NO") || billedStatus == "")
            {

                if (chk != null)
                    chk.Visible = false;

            }
        }
    }
    protected void barcodePrintRow_Click(object sender, EventArgs e)
    {

        LinkButton lnk = (LinkButton)sender;


        string[] args = lnk.CommandArgument.Split('|');

        string pvrId = args[0];
        string Barcode = args[1];
        long pvrIdLong = Convert.ToInt64(pvrId);


        PhlebotomyCls _billing = new PhlebotomyCls(constr);
        //if (string.IsNullOrEmpty(Barcode))
        //{
        //    _billing.UpdateSampleCollection(pvrIdLong, true, DateTime.Now, PType);
        //}
            

        DataTable dtSampleList = _billing.LN_GetPendingLabServices(VisitID, PType, 1, ip, BilledStatus, Payment, Hosno, Status);




        var filteredBarcodeItems = dtSampleList.AsEnumerable()
    .Where(row =>
        string.Equals(
            row["Barcode"] == null ? null : row["Barcode"].ToString(),
            Barcode,
            StringComparison.OrdinalIgnoreCase
        ) &&
        Convert.ToInt64(row["PvrId"]) == pvrIdLong
    )
    .Select(row => new BarcodeItem
    {
        Barcode = row["Barcode"] == null ? null : row["Barcode"].ToString(),
        SampleType = row["SampleType"] == null ? null : row["SampleType"].ToString()
    }).ToList();


        List<BarcodeItem> barcodeList = new List<BarcodeItem>();

        barcodeList.AddRange(filteredBarcodeItems);

        DataTable barcode = new DataTable();
        barcode.Columns.Add("barcode", typeof(string));
        barcode.Columns.Add("hospno", typeof(string));
        barcode.Columns.Add("Initial", typeof(string));
        barcode.Columns.Add("FullInitial", typeof(string));
        barcode.Columns.Add("SampleType", typeof(string));
        barcode.Columns.Add("Patientname", typeof(string));
      

        foreach (var item in barcodeList)
        {
            DataRow dr = barcode.NewRow();
            if (string.IsNullOrEmpty(item.Barcode))
            {
                dr["barcode"] = "";
            }
            else
            {
                dr["barcode"] = "*" + item.Barcode + "*";
            }

            dr["hospno"] = hdnHospno.Value + '-' + HdnBDOB.Value + '-' + HdnBGender.Value;
            dr["Initial"] = HdnInitial.Value;
            string name = HiddenFullname.Value.Trim();
            dr["FullInitial"] = name.Substring(0, Math.Min(name.Length, 22));

            dr["SampleType"] = item.SampleType;
            if (string.IsNullOrEmpty(item.Barcode))
            {
                dr["Patientname"] = lblpname.Text;

            }
            else
            {
                dr["Patientname"] = "";
            }

            barcode.Rows.Add(dr);
        }

        //dlBarcode.DataSource = barcode;
        //dlBarcode.DataBind();
        //DataList1.DataSource = barcode;
        //DataList1.DataBind();
        if (string.IsNullOrEmpty(Barcode))
        {
            DataList1.DataSource = barcode;
            DataList1.DataBind();

            ModalPopupExtender2.Show();
        }
        else
        {
            dlBarcode.DataSource = barcode;
            dlBarcode.DataBind();

            ModalPopupExtender1.Show();
        }
    }



    protected void btnClose_Click(object sender, EventArgs e)
    {
       
        Session.Remove("BarcodeIndex");
    }

    protected void barcodePrintlbl_Click(object sender, EventArgs e)
    {
        printallBarcode();
    }

    protected void lnkServicePrint_Command(object sender, CommandEventArgs e)
    {

       
        string visitId = Convert.ToString(VisitID);
        string hospNo = Convert.ToString(Hosno);
        string payment = Payment;
        string billed = BilledStatus;
        string patientType = Convert.ToString(PType);


        StringBuilder sb = new StringBuilder();
        sb.Append("window.open('Worklist_Report.aspx?");

        sb.Append("HospNo=" + hospNo);
        sb.Append("&visitid=" + visitId);

        if (!string.IsNullOrEmpty(payment))
        {
            sb.Append("&Payment=" + HttpUtility.UrlEncode(payment));
        }

        if (!string.IsNullOrEmpty(billed))
        {
            sb.Append("&Billed=" + billed);
        }

        if (patientType != "0")
        {
            sb.Append("&PatientType=" + patientType);
        }

        if (!string.IsNullOrEmpty(Status))
        {
            sb.Append("&Status=" + Status);
        }

        sb.Append("','reportwindow',");
        sb.Append("'left=' + ((screen.width/2)-600) + ");
        sb.Append("',top=' + ((screen.height/2)-400) + ");
        sb.Append("',width=1200,height=800,resizable=yes,scrollbars=yes');");

        ScriptManager.RegisterStartupScript(
            this,
            this.GetType(),
            "window.open",
            sb.ToString(),
            true
        );


    }
    protected void btnBack_click(object sender, EventArgs e)
    {
        {
            Response.Redirect("Approvetest.aspx");
        }
    }

    protected void btnCollect_Click(object sender, EventArgs e)
    {
        try
        {
            bool isAnyChecked = false;

            PhlebotomyCls _billing = new PhlebotomyCls(constr);

            foreach (GridViewRow gvr in gvservices.Rows)
            {
                System.Web.UI.WebControls.CheckBox chkCollect =
                    (System.Web.UI.WebControls.CheckBox)gvr.FindControl("chkCollect");

                if (chkCollect != null && chkCollect.Checked)
                {
                    isAnyChecked = true;
                    break;
                }
            }

            if (!isAnyChecked)
            {
                ScriptManager.RegisterStartupScript(
                    this,
                    this.GetType(),
                    "alert",
                    "alert('No samples selected. Please select at least one sample to Collect.');",
                    true);

                return;
            }

            foreach (GridViewRow gvr in gvservices.Rows)
            {
                System.Web.UI.WebControls.CheckBox chkCollect =
                    (System.Web.UI.WebControls.CheckBox)gvr.FindControl("chkCollect");

                if (chkCollect != null && chkCollect.Checked)
                {
                    long pvrId =
                        Convert.ToInt64(gvservices.DataKeys[gvr.RowIndex]["pvrid"]);

                    // Collect sample
                    _billing.UpdateSampleCollection(
                        pvrId,
                        true,
                        DateTime.Now,
                        PType
                    );
                }
            }

            // Refresh grid
            fillServices(
                1,
                VisitID,
                PType,
                BilledStatus,
                Payment,
                Hosno,
                Status
            );

            ScriptManager.RegisterStartupScript(
                this,
                this.GetType(),
                "success",
                "alert('Sample(s) collected successfully.');",
                true);
        }
        catch (System.Exception ex)
        {
            ScriptManager.RegisterStartupScript(
                this,
                this.GetType(),
                "error",
                "alert('Error while collecting sample: " +
                HttpUtility.JavaScriptStringEncode(ex.Message) +
                "');",
                true);
        }
    }

}