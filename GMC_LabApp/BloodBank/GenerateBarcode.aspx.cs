using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Configuration;
using System.Text;
using GMCLab_BL;
using System.Web.UI.HtmlControls;

public partial class BloodBank_GenerateBarcode : System.Web.UI.Page
{
    Lab_BL objLab = new Lab_BL();
    //Lab_BL objLDM;
    Common_BL objComm = new Common_BL();
    private string Location;
    private long VisitID;
    private short PType;
    string LabPrefix = ConfigurationManager.AppSettings["LabPrefix"].ToString();
    protected void Page_Load(object sender, EventArgs e)
    {
        Location = ConfigurationManager.AppSettings["LabLocation"].ToString();
        VisitID = Convert.ToInt64(Request["Vid"]);
        PType = Convert.ToInt16(Request["PType"]);

        if (Session["UserId"] == null)
        {
            ClientScript.RegisterStartupScript(this.GetType(), "close", "<script>window.close();</script>");
        }
        if (Session["UserId"].ToString() == "")
        {
            ClientScript.RegisterStartupScript(this.GetType(), "close", "<script>window.close();</script>");
        }
        objComm.UserId = Session["UserId"].ToString();
        objComm.FileName = "BloodBank/BBankBarcodeGen.aspx";
        if (!objComm.CheckUserRights())
        {
            Response.Redirect("../Exception.aspx?msgid=2");
        }
        if (!IsPostBack)
        {
            fillPatient(0);
            ValidateBarcodeGeneration();
            fillServices(1);
        }
    }
    private void Check_MergeDays()
    {

        string Invoice = "0";
        string Receipt = "0";
        objLab.Location = Location;
        objLab.VisitId = VisitID;
        objLab.PatientType = PType;

        DataTable dt = objLab.LN_ReceiptInvoiceNo();
        if (dt.Rows.Count > 0)
        {
            DataRow dr = dt.Rows[0];
            Invoice = dr["invoice"].ToString();
            Receipt = dr["receipt"].ToString();
        }

        if (Invoice == "0" && Receipt == "0")
        {
            //gvservices.FooterRow.FindControl("btnApprove").Visible = false;
        }
        else
        {
            //THIS IS APPLICABLE FOR ONLY OUTPATIENT AND DIRECT
            if (PType != 1)
            {
                DataTable dtMergDays = new DataTable();
                Int32 MergeDays = 0;
                objLab.Flag = 2;
                objLab.PvrId = 0;
                dtMergDays = objLab.LN_IsRefund_CHECK();
                if (dtMergDays.Rows.Count > 0)
                    MergeDays = Convert.ToInt32(dtMergDays.Rows[0]["Approval_Pharm"]);
                TimeSpan ts = DateTime.Today - Convert.ToDateTime(hdnVisitdate.Value);
                //GROUPID=2 - INSURACE COMPANY
                //THE PAYMENT TYPE IS INVOICE
                //VISIT DATE SHOULD NOT EXCEED MORE THAN 14 DAYS
                if (Convert.ToInt32(hdnGroupid.Value) == 2 && ts.Days >= MergeDays && Invoice != "0")
                {
                    if (gvservices.Rows.Count > 0)
                    {
                        gvservices.FooterRow.FindControl("btnApprove").Visible = false;
                        lblMessage.Text = "You cannot make Approval, after " + MergeDays + " Days from PVR Date";
                    }
                }
                else //THE PAYMENT TYPE IS RECEIPT
                {

                    if (ts.Days > 60)
                    {
                        //VISIT DATE SHOULD NOT EXCEED MORE THAN 32 DAYS
                        if (gvservices.Rows.Count > 0)
                        {
                            gvservices.FooterRow.FindControl("btnApprove").Visible = false;
                            lblMessage.Text = "You cannot make Approval, after 32 Days from PVR Date";
                        }
                    }
                }
            }
        }
    }
    private void fillPatient(Int16 Flag)
    {
        objLab.VisitId = VisitID;
        objLab.PatientType = PType;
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
        objLab.Flag = Flag;
        objLab.Location = Location;
        DataTable dt = objLab.BBank_GetPendingLabServices();
        if (dt.Rows.Count > 0)
        {
            lblpname.Text = dt.Rows[0]["pname"].ToString();
            lbldoctor.Text = dt.Rows[0]["docname"].ToString();
            lblvisitdate.Text = string.Format("{0:dd-MM-yyyy}", Convert.ToDateTime(dt.Rows[0]["visitdate"]));
            lblvisitid.Text = dt.Rows[0]["visitid"].ToString();
            lblcompany.Text = dt.Rows[0]["company"].ToString();
            hdnGroupid.Value = dt.Rows[0]["GroupID"].ToString();
            hdnVisitdate.Value = Convert.ToDateTime(dt.Rows[0]["visitdate"]).ToShortDateString();
            hdnHospno.Value = dt.Rows[0]["hospno"].ToString();
            lblHospNo.Text = dt.Rows[0]["hospno"].ToString();
        }
    }
    private void fillServices(Int16 Flag)
    {
        gvservices.DataSource = null;
        gvservices.DataBind();
        objLab.VisitId = VisitID;
        objLab.PatientType = PType;
        objLab.Flag = Flag;
        objLab.Location = Location;
        DataTable dt = objLab.BBank_GetPendingLabServices();
        objLab.Flag = 3;
        DataTable dtCount = objLab.BBank_GetPendingLabServices();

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

            

            if (gvservices.Rows.Count > 0)
                Check_MergeDays();
        }
        else
        {
            gvservices.DataSource = null;
            gvservices.DataBind();
        }
        if (dtCount.Rows.Count > 0)
        {
            lbltotal.Text = dtCount.Rows[0]["Total"].ToString();
            //if (Convert.ToInt32(dtCount.Rows[0]["BBankTotal"].ToString()) > 0)
            //    lblBBank.Text = dtCount.Rows[0]["BBankTotal"].ToString();
            lblapproved.Text = dtCount.Rows[0]["Approved"].ToString();
            lblnotapproved.Text = (Convert.ToInt32(dtCount.Rows[0]["Total"]) - Convert.ToInt32(dtCount.Rows[0]["Approved"])).ToString();
            if (Convert.ToInt16(dtCount.Rows[0]["PaymentNotDone"]) > 0)
            {
                lblPaymentCheck.Visible = true;
                lblPaymentCheck.Text = "Please confirm the payment..for " + dtCount.Rows[0]["PaymentNotDone"].ToString() + " Service(s)";
                lnkPaymentCheck.Visible = true;
            }
        }
        //if (dt != null && dt.Rows.Count > 0)
        //{
        //    foreach (DataRow drr in dt.Rows)
        //    {
        //        if (drr["ReqType"].ToString() == "Arrange")
        //        {

        //            lblMessage.Text = "The request is in 'Arrange' status; you can't approve blood bank services ";
        //            gvservices.FooterRow.FindControl("btnApprove").Visible = false;
                    
        //        }
        //    }
        //}
    }
    protected void btnApprove_Click(object sender, EventArgs e)
    {
        int cnt = 0;

        /*----------------- UPDATED ON 1-FEB-2014 ----------------------*/
        DataTable dtLabService = new DataTable();
        dtLabService.Columns.Add("ServiceId");
        dtLabService.Columns.Add("PvrId");
        dtLabService.Columns.Add("RequestDt");

        DataTable dtAutoService = new DataTable();
        dtAutoService.Columns.Add("ServiceId");
        dtAutoService.Columns.Add("PvrId");
        dtAutoService.Columns.Add("RequestDt");

        //Lab_BL objLabAjmInv = new Lab_BL();
        DataTable DtBBank = new DataTable();
        DtBBank.Columns.Add("ServiceId", typeof(Int32));
        DtBBank.Columns.Add("BBankReqDtlId", typeof(Int64));
        DtBBank.Columns.Add("BgroupId", typeof(Int32));

        int ServCount = 0;
        /*--------------------------------------------------------------*/

        objLab.VisitId = VisitID;
        objLab.PatientType = PType;
        objLab.Flag = 0;
        objLab.Location = Location;
        DataTable dtPatient = objLab.BBank_GetPendingLabServices();
        objLab.HospitalNo = Convert.ToInt64(dtPatient.Rows[0]["hospno"].ToString());
        objLab.FirstName = dtPatient.Rows[0]["fname"].ToString();
        objLab.MiddleName = dtPatient.Rows[0]["mname"].ToString();
        objLab.LastName = dtPatient.Rows[0]["lname"].ToString();
        objLab.Gender = Convert.ToInt16(dtPatient.Rows[0]["genderval"]);
        objLab.DOB = Convert.ToDateTime(dtPatient.Rows[0]["DOB"]);
        objLab.LabId = objLab.LN_Laboratoryid_SAVE();
        objLab.VisitDate = dtPatient.Rows[0]["visitdate"].ToString();
        objLab.ApptTime = Convert.ToString(DateTime.Now.ToShortTimeString());
        objLab.Location = Location;
        objLab.UserId = Session["UserId"].ToString();

        foreach (GridViewRow gvr in gvservices.Rows)
        {
            CheckBox chkcheck = (CheckBox)gvr.FindControl("chkcheck");
            HiddenField hdnServiceID = (HiddenField)gvr.FindControl("hdnServiceID");
            HiddenField hdnIsManual = (HiddenField)gvr.FindControl("hdIsManual");
            HiddenField hdnIsBBank = (HiddenField)gvr.FindControl("hdnIsBBank");
            //TextBox txtRmks = (TextBox)gvr.FindControl("txtRmks");
            if (chkcheck.Checked == true)
            {
                cnt++;
                //if (Convert.ToInt32(hdnIsBBank.Value) == 1 && txtRmks.Text=="")
                //{
                //    lblMessage.Text = "Please enter sample collection remarks";
                //    return;
                //}

                DataRow drService = dtLabService.NewRow();
                drService["Serviceid"] = hdnServiceID.Value;
                drService["PvrId"] = Convert.ToInt64(gvservices.DataKeys[gvr.RowIndex].Value);
                drService["RequestDt"] = ((HiddenField)gvr.FindControl("hdVisitDate")).Value;
                dtLabService.Rows.Add(drService);

                DataRow drBBank = DtBBank.NewRow();
                drBBank["ServiceId"] = Convert.ToInt32(hdnServiceID.Value);
                drBBank["BBankReqDtlId"] = Convert.ToInt64(((HiddenField)gvr.FindControl("hdnReqDtlId")).Value);
                if (Convert.ToInt32(((HiddenField)gvr.FindControl("hdnBgrpId")).Value) > 0)
                {
                    drBBank["BgroupId"] = Convert.ToInt32(((HiddenField)gvr.FindControl("hdnBgrpId")).Value);
                }
                else
                {
                    if (Convert.ToInt32(hdnBTestAvail.Value) == 0 && Convert.ToInt32(hdnServiceID.Value) != 442)
                        drBBank["BgroupId"] = Convert.ToInt32(((DropDownList)gvr.FindControl("DrpBGroups")).SelectedValue);
                    else
                        drBBank["BgroupId"] = 0;
                }
                DtBBank.Rows.Add(drBBank);
                ServCount++;
            }
        }
        if (cnt == 0)
        {
            lblMessage.Text = "No rows selected";
            return;
        }

        int RepeatCount = 0;
        DataRow DrParent=null;
        foreach (DataRow Drt in dtLabService.Rows)
        {
            DrParent = Drt;
            foreach (DataRow DrChild in dtLabService.Rows)
            {
                if (DrParent["Serviceid"].ToString() == DrChild["Serviceid"].ToString())
                {
                    RepeatCount++;
                }
            }
            if (RepeatCount > 1)
            {
                break;
            }
        }
        if(RepeatCount>1)
        {
            lblMessage.Text = "Service is Repeating in Single Approval ServiceID " + DrParent["Serviceid"].ToString();
            return;
        }
        objLab.Barcode = LabPrefix + objLab.PatientType.ToString() + Convert.ToString(objLab.LabId);
        bool IsSaved = true;
       
        if (objLab.LabId > 0)
        {
            try
            {
                objLab.RequestId = objLab.LabId;
               
                objLab.ConnectionString = ConfigurationManager.ConnectionStrings["ConnString"].ToString();
                objLab.BeginTransaction();
                try
                {
                    objLab.dtServices = dtLabService;
                    objLab.dtBBank = DtBBank;
                    if (dtLabService.Rows.Count > 0)
                    {
                        if (IsSaved)
                        {
                            if (!objLab.BBank_SaveApproveServices())
                            {
                                IsSaved = false;
                            }
                        }
                    }
                }

                catch (System.Exception ex)
                {
                    IsSaved = false;
                    lblMessage.Text = ex.ToString();
                }

                if (IsSaved && ServCount > 0)
                {
                    objLab.EndTransaction();
                    Session["PreviousBarcodeForReprint"] = objLab.Barcode;
                    ClientScript.RegisterStartupScript(this.GetType(), "reload", "<script>window.opener.location.reload(false);</script>");
                    printBarcode();
                    Literal1.Text = "Lab Services Saved Successfully...";
                    barcodePrintlbl.Visible = true;
                }
                else
                {
                    objLab.RollbackTransaction();

                }
            }
            catch (System.Exception ex)
            {
                lblMessage.Text = ex.ToString();
            }
        }
        else
        {
            lblMessage.Text = "Error occured while saving data...";
        }

        fillServices(1);
    }
    protected void gvservices_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        DataTable dtRefund = new DataTable();
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            TextBox Txtrmks = (TextBox)e.Row.FindControl("txtRmks");
            HiddenField hdnOutside = (HiddenField)e.Row.FindControl("hdnOutside");
            CheckBox chkcheck = (CheckBox)e.Row.FindControl("chkcheck");
            //Label lblOutside = (Label)e.Row.FindControl("lblOutside");
            HiddenField hdnPvrID = (HiddenField)e.Row.FindControl("hdnPvrID");
            long PvrId = Convert.ToInt64(hdnPvrID.Value);
            //DropDownList DrpBGroups = (DropDownList)e.Row.FindControl("DrpBGroups");
            //BindBloodGroups(DrpBGroups);
            HiddenField hdnBgrpId = (HiddenField)e.Row.FindControl("hdnBgrpId");
            HiddenField hdnReqType = (HiddenField)e.Row.FindControl("hdnReqType");
             HiddenField hdnServiceID = (HiddenField)e.Row.FindControl("hdnServiceID"); 
            //Label lblReqBgrp = (Label)e.Row.FindControl("lblReqBgrp");
            
            //if (Convert.ToInt16(hdnOutside.Value) != 1)
            //{
            //    lblOutside.Visible = false;
            //}

            //if (Convert.ToInt32(((HiddenField)e.Row.FindControl("hdnIsBBank")).Value) == 1)
            //    Txtrmks.Enabled = true;

            /*------------------ ADDED BY : SUBIL | 23-7-2014*/
            Int32 MergeDays = 0;
            objLab.PatientType = PType;
            objLab.Flag = 2;
            objLab.PvrId = 0;
            MergeDays = Convert.ToInt32(objLab.LN_IsRefund_CHECK().Rows[0]["Approval_Pharm"]);

            /*------------------ END 23-7-2014*/

            objLab.Flag = 0;
            objLab.PvrId = PvrId;
            objLab.Location = Location;
            objLab.PatientType = PType;
            dtRefund = objLab.LN_IsRefund_CHECK();
            LinkButton lnkRefund = (LinkButton)e.Row.FindControl("lnkRefund");
            if (dtRefund.Rows.Count > 0)
            {
                if (Convert.ToInt16(dtRefund.Rows[0]["cancelservice"]) == 1)
                {
                    lnkRefund.Visible = true;
                    lnkRefund.Text = "Please Check Before Approving,<font color=green><b>MONEY REFUNDED</b></font>";
                    chkcheck.Enabled = false;
                }
            }
            if (Convert.ToInt32(hdnBgrpId.Value) == 0)
            {
                if (Convert.ToInt32(hdnBTestAvail.Value) == 0)
                {
                    //((DropDownList)e.Row.FindControl("DrpRptAvailType")).Enabled = true;
                    //((DropDownList)e.Row.FindControl("DrpRptLocation")).Enabled = false;
                    chkcheck.Enabled = false;
                }

                //else
                //{
                //    ((DropDownList)e.Row.FindControl("DrpBGroups")).Enabled = true;
                //}
                if (Convert.ToInt32(hdnServiceID.Value) == 442)
                {
                    chkcheck.Enabled = true; ;
                    //((DropDownList)e.Row.FindControl("DrpRptAvailType")).Enabled = false;
                    //((DropDownList)e.Row.FindControl("DrpRptLocation")).Enabled = false;
                }
            }
            if (hdnReqType.Value == "Arrange")
            {
                chkcheck.Enabled = false;
               e.Row.ToolTip = "The request is in 'Arrange' status; you can't approve blood bank services ";
            }

        }
    }
    private void BindBloodGroups(DropDownList drp)
    {
        try
        {
            objLab.Location = Location;

            DataTable Dt=new DataTable();
            Dt = objLab.GetBloodGroups();
            if (Dt != null && Dt.Rows.Count > 0)
            {
                drp.DataSource = Dt;
                drp.DataValueField = "Gid";
                drp.DataTextField = "Description";
                drp.DataBind();
                drp.Items.Insert(0, new ListItem("Select B.Group", "Select"));
            }
               
        }
        catch(System.Exception ex)
        {

        }
        
    }
    protected void lnkRefund_Command(object sender, CommandEventArgs e)
    {
        StringBuilder sb = new StringBuilder();
        sb.Append("window.open('../Reports/RefundRequestPrint.aspx?Pvrid=" + e.CommandArgument.ToString() + "','reportwindow','left=' + ((parseInt(screen.width)/2)-250) + ',top=' + ((screen.height/2)-300) + ',width=800,height=600,resizable=yes,scrollbars=yes');");
        ClientScript.RegisterClientScriptBlock(this.GetType(), "ErrorWindowScript", sb.ToString(), true);
    }
    protected void lnkServicePrint_Command(object sender, CommandEventArgs e)
    {
        StringBuilder sb = new StringBuilder();
        sb.Append("window.open('../Reports/ServiceRequestPrint.aspx?Vid=" + VisitID + "&PType=" + PType + "','reportwindow','left=' + ((parseInt(screen.width)/2)-250) + ',top=' + ((screen.height/2)-300) + ',width=800,height=600,resizable=yes,scrollbars=yes');");
        ClientScript.RegisterClientScriptBlock(this.GetType(), "ErrorWindowScript", sb.ToString(), true);
    }
    protected void lnkPaymentCheck_Command(object sender, CommandEventArgs e)
    {
        DataTable dtlink = new DataTable();
        objComm.UType = "LP";
        objComm.Location = Location;
        dtlink = objComm.PreviousLinks();
        StringBuilder sb = new StringBuilder();
        sb.Append("window.open('" + dtlink.Rows[0]["previouslink"].ToString() + "?visitid=" + VisitID + "&hospno=" + hdnHospno.Value + "&UserID=" + Session["UserId"] + "','paymentcheck','left=' + ((parseInt(screen.width)/2)-250) + ',top=' + ((screen.height/2)-300) + ',width=800,height=600,resizable=yes,scrollbars=yes');");
        ClientScript.RegisterClientScriptBlock(this.GetType(), "ErrorWindowScript", sb.ToString(), true);
    }

    public void printBarcode()
    {
        DataTable barcode = new DataTable();
        barcode.Columns.Add("barcode", typeof(string));
        barcode.Columns.Add("hospno", typeof(string));
        DataRow dr = barcode.NewRow();
        if (objLab.Barcode == null)
            objLab.Barcode = Session["PreviousBarcodeForReprint"].ToString();
        dr[0] = "*" + objLab.Barcode + "*";
        dr[1] = hdnHospno.Value;
        barcode.Rows.Add(dr);
        dlBarcode.DataSource = barcode;
        dlBarcode.DataBind();
        ModalPopupExtender1.Show();
    }



    protected void barcodePrintlbl_Click(object sender, EventArgs e)
    {
        printBarcode();
    }
    protected void DrpRptAvailType_SelectedIndexChanged(object sender, EventArgs e)
    {
        DropDownList drp = (DropDownList)sender;
        GridViewRow row = (GridViewRow)drp.NamingContainer;
        ((DropDownList)row.FindControl("DrpBGroups")).Visible = false;
        ((CheckBox)row.FindControl("chkcheck")).Enabled = false;
       DropDownList DrpRptLocation=  ((DropDownList)row.FindControl("DrpRptLocation"));
       DrpRptLocation.SelectedIndex = 0;
        if (drp.SelectedValue == "1")
        {
            DrpRptLocation.Enabled = true;
        }
        else
        {
            DrpRptLocation.Enabled = false;

        }
    }
    protected void DrpRptLocation_SelectedIndexChanged(object sender, EventArgs e)
    {
        DropDownList drp = (DropDownList)sender;
        GridViewRow row = (GridViewRow)drp.NamingContainer;
        ((DropDownList)row.FindControl("DrpBGroups")).Visible = false;
        ((CheckBox)row.FindControl("chkcheck")).Enabled = false;
       
        if (drp.SelectedValue == "1")
        {
            if (((DropDownList)row.FindControl("DrpRptAvailType")).SelectedValue == "1")
            {
                 ((DropDownList)row.FindControl("DrpBGroups")).Visible  = true;
                
                
            }
        }  
    }
    protected void DrpBGroups_SelectedIndexChanged(object sender, EventArgs e)
    {
        DropDownList drp = (DropDownList)sender;
        GridViewRow row = (GridViewRow)drp.NamingContainer;
        if (drp.SelectedValue == "0")
        {
            ((CheckBox)row.FindControl("chkcheck")).Enabled = false;
        }
        else
        {
            ((CheckBox)row.FindControl("chkcheck")).Enabled = true;
        }
    }
    private void ValidateBarcodeGeneration()
    {
        try
        {
              objLab.Location = Location;
            objLab.IPNo=Convert.ToInt64( lblvisitid.Text);
            int retval = objLab.BBank_ValidateBarcodeGeneration();
            hdnBTestAvail.Value = retval.ToString();
        }
        catch (System.Exception ex)
        {
            hdnBTestAvail.Value = "0";
        }
    }
}