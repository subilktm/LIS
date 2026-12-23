using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Configuration;
using System.Text;
using GMCLab_BL;

public partial class Transactions_ApporveTestServices : System.Web.UI.Page
{
    Lab_BL objLab = new Lab_BL();
    //Lab_BL objLDM;
    Common_BL objComm = new Common_BL();
    private string Location;
    private long VisitID;
    private short PType;
    string LabPrefix = ConfigurationManager.AppSettings["LabPrefix"].ToString();
    EligibilityService_BL _eligService_bo = new EligibilityService_BL();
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
        objComm.FileName = "Transactions/ApproveTest.aspx";
        if (!objComm.CheckUserRights())
        {
            Response.Redirect("../Exception.aspx?msgid=2");
        }
        if (!IsPostBack)
        {
            Session["PreviousBarcodeForReprint"] = "0";
            Session["update"] = Server.UrlEncode(System.DateTime.Now.ToString());
            ViewState["update"] = Session["update"];
            fillPatient(0);
            fillServices(1);
            if (_eligService_bo.CheckFeatureRequired(70) == 1)
                CheckEligibilityrequired(Convert.ToInt64(Request["Vid"]));
        }
    }
    private void CheckEligibilityrequired(long visitid)
    {
        EligibilityService eligService = new EligibilityService();

        foreach (GridViewRow gvr in gvservices.Rows)
        {
            long Pvrid = Convert.ToInt64(gvservices.DataKeys[gvr.RowIndex].Value);
            _eligService_bo.EligibilityRequiredCheck(visitid, 2, Pvrid);
        }
        fillServices(1);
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
            gvservices.FooterRow.FindControl("btnApprove").Visible = false;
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
                       // gvservices.FooterRow.FindControl("btnApprove").Visible = false;
                        lblMessage.Text = "You cannot make Approval, after " + MergeDays + " Days from PVR Date";
                    }
                }
                else //THE PAYMENT TYPE IS RECEIPT
                {

                    if (ts.Days > 30)
                    {
                        //VISIT DATE SHOULD NOT EXCEED MORE THAN 32 DAYS
                        if (gvservices.Rows.Count > 0)
                        {
                           // gvservices.FooterRow.FindControl("btnApprove").Visible = false;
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
        DataTable dt = objLab.LN_GetPendingLabServices();
        if (dt.Rows.Count >0)
        {
            lblpname.Text = dt.Rows[0]["pname"].ToString();
            lbldoctor.Text = dt.Rows[0]["docname"].ToString();
            lblvisitdate.Text =string.Format("{0:dd-MM-yyyy}",Convert.ToDateTime(dt.Rows[0]["visitdate"]));
            lblvisitid.Text = dt.Rows[0]["visitid"].ToString();
            lblcompany.Text = dt.Rows[0]["company"].ToString();
            hdnGroupid.Value = dt.Rows[0]["GroupID"].ToString();
            hdnVisitdate.Value = Convert.ToDateTime(dt.Rows[0]["visitdate"]).ToShortDateString();
            hdnHospno.Value = dt.Rows[0]["hospno"].ToString();
            lblHospNo.Text = dt.Rows[0]["hospno"].ToString();

            HdnBGender.Value = dt.Rows[0]["BGender"].ToString();
            HdnInitial.Value = dt.Rows[0]["PatInit"].ToString();
            HdnBDOB.Value = dt.Rows[0]["BDOB"].ToString();
            lblAge.Text = dt.Rows[0]["age"].ToString();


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
    private void fillServices(Int16 Flag)
    {
        gvservices.DataSource = null;
        gvservices.DataBind();
        objLab.VisitId = VisitID;
        objLab.PatientType = PType;
        objLab.Flag = Flag;
        objLab.Location = Location;
        DataTable dt = objLab.LN_GetPendingLabServices();
        objLab.Flag = 3;
        DataTable dtCount = objLab.LN_GetPendingLabServices();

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
        if (_eligService_bo.CheckFeatureRequired(70) == 1)
        {
            gvservices.FooterRow.FindControl("btnApprove").Visible = true;
            gvservices.FooterRow.FindControl("btnCheckEligibility").Visible = true;
            gvservices.FooterRow.FindControl("btnCancelEligibilityCheck").Visible = true;

            var dtPending = dt.Select("(EligibilityStatus='Pending' or EligibilityStatus = null or EligibilityStatus='Processing' ) and EligibilityRequired='Yes' ");
            if (dtPending.Length > 0)
            {
                gvservices.FooterRow.FindControl("btnCheckEligibility").Visible = true;
                gvservices.FooterRow.FindControl("btnCancelEligibilityCheck").Visible = true;
                gvservices.FooterRow.FindControl("btnApprove").Visible = true;
            }
            else
            {
                var dtCompleted = dt.Select("((EligibilityStatus='Success' or EligibilityStatus='Failed') and EligibilityRequired='Yes' )");
                var dtEligReq = dt.Select("( EligibilityRequired='Yes') ");

                if (dtCompleted.Length == dtEligReq.Length && dtEligReq.Length != 0)
                {
                    //btnCheckEligibility.Visible = false;
                    gvservices.FooterRow.FindControl("btnApprove").Visible = true;
                }

            }
        }
        else
        {
            gvservices.FooterRow.FindControl("btnCheckEligibility").Visible = false;
            gvservices.FooterRow.FindControl("btnCancelEligibilityCheck").Visible = false;
            gvservices.FooterRow.FindControl("btnApprove").Visible = true;
        }
        if (dtCount.Rows.Count > 0)
        {
            lbltotal.Text = dtCount.Rows[0]["Total"].ToString();
            lblapproved.Text = dtCount.Rows[0]["Approved"].ToString();
            lblnotapproved.Text =( Convert.ToInt32(dtCount.Rows[0]["Total"]) - Convert.ToInt32(dtCount.Rows[0]["Approved"])).ToString();
            if (Convert.ToInt16(dtCount.Rows[0]["PaymentNotDone"]) > 0)
            {
                lblPaymentCheck.Visible = true;
                lblPaymentCheck.Text = "Please confirm the payment..for " + dtCount.Rows[0]["PaymentNotDone"].ToString() + " Service(s)";
                lnkPaymentCheck.Visible = true;
            }
        }
    }
    protected void btnCheckEligibility_Click(object sender, EventArgs e)
    {
        if (_eligService_bo.CheckFeatureRequired(70) == 1)
            CheckEligibility(Convert.ToInt64(Request["Vid"]));
    }
    private void CheckEligibility(long visitId)
    {

        EligibilityService elig_Service = new EligibilityService();
        string pvrIds = "";
        foreach (GridViewRow gvr in gvservices.Rows)
        {
            CheckBox chk = (CheckBox)gvr.FindControl("chkcheck");
            long Pvrid = Convert.ToInt64(gvservices.DataKeys[gvr.RowIndex].Value);
            Label isEligibilityRequired = ((Label)gvr.FindControl("lblEligibilityRequired"));
            Label EligibilityStatus = (Label)gvr.FindControl("lblEligibilityStatus");
            if (chk.Checked == true || (isEligibilityRequired.ToString().ToLower() == "yes" && (EligibilityStatus.ToString().ToLower() == "pending" || EligibilityStatus.ToString().ToLower() == "processing")))
            {
                var dtEligiblity = _eligService_bo.InitiateEligibilityCheck(visitId, 2, Convert.ToInt64(Pvrid));
                foreach (DataRow j in dtEligiblity.Select("Pending in(1,2)"))
                {
                    EligibilityRequestDTO eligibilityDto = new EligibilityRequestDTO();
                    eligibilityDto.cardNumber = Convert.ToString(j["CardNo"]);
                    eligibilityDto.clinicianLicense = Convert.ToString(j["ClinicianLicense"]);
                    eligibilityDto.consultationCategoryId = Convert.ToInt32(j["ConsultationCategoryId"]);
                    eligibilityDto.countryCode = Convert.ToString(j["countryCode"]);
                    eligibilityDto.emiratesId = Convert.ToString(j["emiratesId"]);
                    eligibilityDto.facilityLicense = Convert.ToString(j["facilityLicense"]);
                    eligibilityDto.isMaternity = Convert.ToBoolean(j["IsMaternity"]);
                    eligibilityDto.isPOD = Convert.ToBoolean(j["IsPOD"]);
                    eligibilityDto.payerId = Convert.ToInt32(j["payerId"]);
                    eligibilityDto.serviceCategoryId = Convert.ToInt32(j["serviceCategoryId"]);
                    eligibilityDto.isProxyEId = Convert.ToBoolean(j["isProxyEId"]);
                    //eligibilityDto.isSpecialOlympicsMember = Convert.ToBoolean(j["isSpecialOlympicsMember"]);
                    eligibilityDto.mobileNumber = Convert.ToString(j["MobileNumber"]);
                    //eligibilityDto.ultrasoundCategoryId = Convert.ToInt32(j["ultrasoundCategoryId"]);
                    if (j["Eligibilityid"] != DBNull.Value && Convert.ToInt64(j["Eligibilityid"]) > 0)
                    {

                        GetEligibilityResponseDTO getResponse = elig_Service.GetEligibilityById(Convert.ToInt64(j["Eligibilityid"]), eligibilityDto.facilityLicense, eligibilityDto,visitId);
                       if (getResponse.status > 0)
                        {
                            _eligService_bo.AddEligibilityDetails(getResponse, visitId, 2, eligibilityDto.serviceCategoryId.Value, eligibilityDto.consultationCategoryId ?? 0, eligibilityDto.ultrasoundCategoryId ?? 0, eligibilityDto.cardNumber, false, Pvrid);
                            //Insert the record in the table
                            //Response to the calling screen and take necessary action, allow billing
                            //if (_eligService_bo.CheckFeatureRequired(70) == 1)
                            //    CancelEligibility(visitId);
                        }
                        else
                        {

                            PostEligibilityResponseDTO resp = new PostEligibilityResponseDTO();
                            if (getResponse.errors.Length > 0)
                            {
                                resp.message = string.Join(",", getResponse.errors);
                            }
                            else
                            {
                                resp.message = "Eligiblity checking failed";
                            }
                            //GetEligibilityResponseDTO getResponse = new GetEligibilityResponseDTO();
                            getResponse.data = new GetEligibilityDataDTO();
                            getResponse.data.eligibilityCheck = new GetEligibilityCheckDTO();
                            getResponse.data.eligibilityCheck.denial = new GetEligibilityDenialDTO();
                            getResponse.data.eligibilityCheck.clinician = new ClinicianDTO();
                            getResponse.data.eligibilityCheck.payer = new PayerDto();
                            getResponse.data.eligibilityCheck.eligibilityId = Convert.ToInt64(j["Eligibilityid"]);
                            getResponse.data.eligibilityCheck.denial.denialCode = "Failed";
                            getResponse.data.eligibilityCheck.result = false;
                            getResponse.data.eligibilityCheck.emiratesId = eligibilityDto.emiratesId;
                            getResponse.data.eligibilityCheck.clinician.licenseNo = eligibilityDto.clinicianLicense;
                            getResponse.data.eligibilityCheck.payer.payerId = eligibilityDto.payerId ?? 0;
                            getResponse.data.eligibilityCheck.transactionDate = DateTime.Now;
                            getResponse.data.eligibilityCheck.denial.denialReason = resp.message;
                            _eligService_bo.AddEligibilityDetails(getResponse, visitId, 2, Convert.ToInt32(eligibilityDto.serviceCategoryId), Convert.ToInt32(eligibilityDto.consultationCategoryId), Convert.ToInt32(eligibilityDto.ultrasoundCategoryId), eligibilityDto.cardNumber, false, Pvrid);

                        }
                    }
                    else
                        elig_Service.PostEligibilityRequest(eligibilityDto, RestSharp.Method.POST, visitId, 2, Pvrid);
                }
            }
        }
        fillServices(1);

    }

    protected void btnCancelEligibility_Click(object sender, EventArgs e)
    {
        if (_eligService_bo.CheckFeatureRequired(70) == 1)
            CancelEligibility(Convert.ToInt64(Request["Vid"]));
    }
    private void CancelEligibility(long visitId)
    {
        EligibilityService eligService = new EligibilityService();
        foreach (GridViewRow grow in gvservices.Rows)
        {
            CheckBox chk = (CheckBox)grow.FindControl("chkcheck");

            HiddenField hdneligID = (HiddenField)grow.FindControl("hdnEligibilityID");
            if (!string.IsNullOrEmpty(hdneligID.Value.ToString()))
            {
                eligService.CancelEligibilityRequest(hdneligID.Value.ToString(), RestSharp.Method.POST, visitId, 2);
            }
        }
        fillServices(1);
    }
    protected void btnApprove_Click(object sender, EventArgs e)
    {
        if (Session["update"].ToString() == ViewState["update"].ToString())
        {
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
            /*--------------------------------------------------------------*/

            objLab.VisitId = VisitID;
            objLab.PatientType = PType;
            objLab.Flag = 0;
            objLab.Location = Location;
            DataTable dtPatient = objLab.LN_GetPendingLabServices();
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

            objLab.Barcode = LabPrefix + objLab.PatientType.ToString() + Convert.ToString(objLab.LabId);
            bool IsSaved = true;
            int ServCount = 0;
            if (objLab.LabId > 0)
            {
                try
                {
                    objLab.RequestId = objLab.LabId;
                    foreach (GridViewRow gvr in gvservices.Rows)
                    {
                        CheckBox chkcheck = (CheckBox)gvr.FindControl("chkcheck");
                        HiddenField hdnServiceID = (HiddenField)gvr.FindControl("hdnServiceID");
                        HiddenField hdnIsManual = (HiddenField)gvr.FindControl("hdIsManual");
                        if (chkcheck.Checked == true)
                        {
                            DataRow drService = dtLabService.NewRow();
                            drService["Serviceid"] = hdnServiceID.Value;
                            drService["PvrId"] = Convert.ToInt64(gvservices.DataKeys[gvr.RowIndex].Value);
                            drService["RequestDt"] = ((HiddenField)gvr.FindControl("hdVisitDate")).Value;
                            dtLabService.Rows.Add(drService);
                            ServCount++;
                        }
                    }

                    objLab.ConnectionString = ConfigurationManager.ConnectionStrings["ConnString"].ToString();
                    objLab.BeginTransaction();
                    try
                    {
                        objLab.dtServices = dtLabService;
                        if (dtLabService.Rows.Count > 0)
                        {
                            if (IsSaved)
                            {
                                if (!objLab.LN_SaveApproveServices())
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
                        Session["update"] = Server.UrlEncode(System.DateTime.Now.ToString());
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
        }
        fillServices(1); 
    }
    protected void gvservices_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        DataTable dtRefund = new DataTable();
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HiddenField hdnOutside = (HiddenField)e.Row.FindControl("hdnOutside");
            CheckBox chkcheck = (CheckBox)e.Row.FindControl("chkcheck");
            //Label lblOutside = (Label)e.Row.FindControl("lblOutside");
            HiddenField hdnPvrID = (HiddenField)e.Row.FindControl("hdnPvrID");
            long PvrId = Convert.ToInt64(hdnPvrID.Value);
            //if (Convert.ToInt16(hdnOutside.Value) != 1)
            //{
            //    lblOutside.Visible = false;
            //}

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


            //objLab.VisitId = VisitID;
            //objLab.PatientType = PType;
            //objLab.Flag = 0;
            //string Invoice = "0";
            //string Receipt = "0";
            //objLab.PvrId = PvrId;
            //DataTable dt = objLab.LN_ReceiptInvoiceNoForPVR();
            //if (dt.Rows.Count > 0)
            //{
            //    DataRow dr = dt.Rows[0];
            //    Invoice = dr["invoice"].ToString();
            //    Receipt = dr["receipt"].ToString();
            //}
            //if (Invoice == "0" && Receipt == "0")
            //{
            //    chkcheck.Enabled = false;
            //}
            //else
            //{

            //    //THIS IS APPLICABLE FOR ONLY OUTPATIENT AND DIRECT
            //    if (PType != 1)
            //    {
            //        DataTable dtMergDays = new DataTable();
                  
            //        objLab.Flag = 2;
            //        objLab.PvrId = 0;
            //        dtMergDays = objLab.LN_IsRefund_CHECK();
            //        if (dtMergDays.Rows.Count > 0)
            //            MergeDays = Convert.ToInt32(dtMergDays.Rows[0]["Approval_Pharm"]);
            //        TimeSpan ts = DateTime.Today - Convert.ToDateTime(hdnVisitdate.Value);
            //        //GROUPID=2 - INSURACE COMPANY
            //        //THE PAYMENT TYPE IS INVOICE
            //        //VISIT DATE SHOULD NOT EXCEED MORE THAN 14 DAYS
            //        if (Convert.ToInt32(hdnGroupid.Value) == 2 && ts.Days >= MergeDays && Invoice != "0")
            //        {                        
            //                chkcheck.Enabled = false;
                          
            //        }
            //        else //THE PAYMENT TYPE IS RECEIPT
            //        {

            //            if (ts.Days > 60)
            //            {
                           
            //                    chkcheck.Enabled = false;
                             
            //            }
            //        }
            //    }
            //}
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
        sb.Append("window.open('../Reports/ServiceRequestPrint.aspx?Vid=" + VisitID+ "&PType=" + PType + "','reportwindow','left=' + ((parseInt(screen.width)/2)-250) + ',top=' + ((screen.height/2)-300) + ',width=800,height=600,resizable=yes,scrollbars=yes');");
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
        barcode.Columns.Add("Initial", typeof(string));
        DataRow dr = barcode.NewRow();
        if (objLab.Barcode == null)
            objLab.Barcode = Session["PreviousBarcodeForReprint"].ToString();
        dr[0] = "*" + objLab.Barcode + "*";
        dr[1] = hdnHospno.Value + '-' + HdnBDOB.Value + '-' + HdnBGender.Value;
        dr["Initial"] = HdnInitial.Value;


        barcode.Rows.Add(dr);
        dlBarcode.DataSource = barcode;
        dlBarcode.DataBind();
        ModalPopupExtender1.Show();
    }



    protected void barcodePrintlbl_Click(object sender, EventArgs e)
    {
        printBarcode();
    }
}