using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Phlebotomy_Sample_Processing : System.Web.UI.Page
{
    bool success_msg;

    PhlebotomyCls _pb = new PhlebotomyCls();
    protected void Page_Load(object sender, EventArgs e)
    {
        CheckSessionExpiry();
        DataTable dtDropdown;
        lblBatch.Text = "Batch Name: ";
        txtBatchno.Text = Request.QueryString["BatchNo"];
        lblMessage.Visible = false;
        if (!IsPostBack)
        {
          
            if (Request.QueryString["BatchNo"] != null)
            {
                lblBatch.Text = "Batch Name: ";
                txtBatchno.Text = Request.QueryString["BatchNo"];
                lblBatch.Visible = true;
                txtBatchno.Visible = true;
                dtDropdown = _pb.BindRejectRemarks();
                ViewState["DropdownData"] = dtDropdown;
                BindBatchSampledetails(Request.QueryString["BatchNo"],null,null);
            }
        }
    }
    void CheckSessionExpiry()
    {
        if (Session["UserId"] == null)
        {
            Response.Redirect("~/Login.aspx");
        }

        if (Session["UserId"].ToString() == "")
        {
            Response.Redirect("~/Login.aspx");
        }
    }
    private void BindBatchSampledetails(string batchNo, int? hospno, int? barcode )
    {
        DataTable Dt = new DataTable();
        try
        {
            int Flag = 0;
            Dt = _pb.GetBatchSearchSampleDetails(batchNo, Flag, hospno, barcode);
            gvBatchDetails.DataSource = Dt;
            gvBatchDetails.DataBind();

        }
        catch (System.Exception ex)
        {
            throw ex;
        }
    }
    protected void gvBatchDetails_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gvBatchDetails.PageIndex = e.NewPageIndex;
        BindBatchSampledetails(Request.QueryString["BatchNo"],null,null);
    }
    protected void ddlRejectReasons_SelectedIndexChanged(object sender, EventArgs e)
    {
        DropDownList ddl = (DropDownList)sender;
        GridViewRow row = (GridViewRow)ddl.NamingContainer;

        TextBox txtRemarks = (TextBox)row.FindControl("txtRemarks");

        if (ddl.SelectedValue == "3")
        {
            txtRemarks.Visible = true;
        }
        else
        {
            txtRemarks.Visible = false;
        }
    }
    protected void btnBack_click(object sender, EventArgs e)
    {
        Response.Redirect("ReceiveSample.aspx");
    }
    protected void gvBatchDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            DropDownList ddl = (DropDownList)e.Row.FindControl("ddlRejectReasons");

            // Get dropdown data from ViewState instead of DB
            DataTable dtDropdown = (DataTable)ViewState["DropdownData"];

            ddl.DataSource = dtDropdown;
            ddl.DataTextField = "Remarks";
            ddl.DataValueField = "PK_RemarksId";
            ddl.DataBind();
            ddl.Items.Insert(0, new ListItem("--Select--", "0"));

            ddl.SelectedValue = "0";

            int OPToIPMergeStatus= Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "IsTransferedfromOP"));
            if (OPToIPMergeStatus == 1)
            {
                e.Row.Attributes["style"] = "background-color:LightPink !important;";
                //e.Row.BackColor = System.Drawing.Color.LightPink;
            }
            int CanceldService = Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "isdeleted"));
            if (CanceldService == 1)
            {
                e.Row.Attributes["style"] = "background-color:LightYellow  !important;";
                //e.Row.BackColor = System.Drawing.Color.LightPink;
            }

        }
    }


    protected void gvBatchDetails_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Reject")
        {
            Button btn = (Button)e.CommandSource;

            GridViewRow row = (GridViewRow)btn.NamingContainer;
            int rowIndex = row.RowIndex;

            string barcode = gvBatchDetails.DataKeys[rowIndex]["barcode"].ToString();
            //Int64 activityid = Convert.ToInt64(gvBatchDetails.DataKeys[rowIndex]["ActivityId"].ToString());

            DropDownList ddlRejectReason = (DropDownList)row.FindControl("ddlRejectReasons");
            string Rejectreason = ddlRejectReason.SelectedValue;

            TextBox tbRejectReasondetails = (TextBox)row.FindControl("txtRemarks");
            string Rejectreasondetails = tbRejectReasondetails.Text;

            string batchno = Request.QueryString["BatchNo"].ToString();

            if (ddlRejectReason.SelectedValue == "0")
            {
                lblMessage.Visible = true;
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "Please select Reject Reason!!";
                return;
            }

            string activityid = gvBatchDetails.DataKeys[rowIndex]["ActivityId"].ToString();

            StringBuilder xml = new StringBuilder();
            xml.Append("<Activities>");

            foreach (string id in activityid.Split(','))
            {
                xml.Append("<ActivityId>");
                xml.Append(id.Trim());
                xml.Append("</ActivityId>");
            }

            xml.Append("</Activities>");



            int result = _pb.SaveSampleRejection(batchno, barcode, Rejectreason, Rejectreasondetails, Session["UserID"].ToString(), xml.ToString());

                if (result > 0)
                {
                lblBatch.Text = "Batch Name: ";
                txtBatchno.Text = Request.QueryString["BatchNo"];
                lblBatch.Visible = true;
                txtBatchno.Visible = true;
                lblMessage.Visible = true;
                lblMessage.Text = "Samples rejected Successfully";
                BindBatchSampledetails(Request.QueryString["BatchNo"],null,null);
            }
        }
    }
    /****Commented to remove group by sample type for barcode generation****/
    //protected void btnConfirm_Click(object sender, EventArgs e)
    //{
    //    bool IsUpdate = false;
    //    try
    //    {
    //        int IsLDMLocallyPassed = 0;
    //        string LDMInterface = "";
    //        string LabLocation = "";
    //        string LabPrefix = "";
    //        int ReferralIdInCabri = 0;
    //        int flag = 0;

    //        bool isSelected = false;

    //        foreach (GridViewRow row in gvBatchDetails.Rows)
    //        {
    //            CheckBox chk = row.FindControl("chkSelect") as CheckBox;

    //            if (chk != null && chk.Checked)
    //            {
    //                isSelected = true;

    //            }
    //        }

    //        if (!isSelected)
    //        {
    //            lblMessage.Visible = true;
    //            lblMessage.ForeColor = System.Drawing.Color.Red;
    //            lblMessage.Text = "Please select at least one record.";
    //            return;
    //        }

    //        DataTable LocationDetails =  fillProviderDetails();
    //        LabLocation = LocationDetails.Rows[0]["LabLocation"].ToString();
    //        LabPrefix = LocationDetails.Rows[0]["LabPrefix"].ToString();
    //        LDMInterface = LocationDetails.Rows[0]["LDMInterface"].ToString();
    //        IsLDMLocallyPassed = Convert.ToInt16(LocationDetails.Rows[0]["IsLDMLocallyPassed"]);
    //        ReferralIdInCabri = Convert.ToInt32(LocationDetails.Rows[0]["ReferralIdInCabri"]);

    //        Lab_BL_New objLab = new Lab_BL_New(ConfigurationManager.ConnectionStrings["ConnString"].ToString());
    //        long LDMVisit = 0, LdmHeadAJM = 0;
    //        lblMessage.Text = "";
    //        Boolean BUrgent = false;
    //        string reqdate = null;
    //        int ServCount = 0;
    //        Int64 hospno;
    //        string barcode;
    //        string batchno;
    //        string lid;
    //        StringBuilder sb = new StringBuilder();

    //        //To check intial validation if for barcode any samples are pending to route
    //        //objLab.Flag = 3;
    //        //objLab.PatientType = Convert.ToInt16(hdnPatType.Value);
    //        //objLab.UserId = Session["UserId"].ToString();
    //        //objLab.Location = ConfigurationManager.AppSettings["LabLocation"].ToString();
    //        //string loc = txtBarCode.Text.Substring(0, 1);
    //        //string vId = txtBarCode.Text.Substring(2);
    //        //if (loc == "6" || loc == "7")
    //        //{
    //        //    vId = txtBarCode.Text.Substring(3);
    //        //}
    //        //objLab.LabId = Convert.ToInt64(vId);

    //        //DataSet ds = objLab.LN_LabApprovedServiceDetail();


    //        ////objLab.Flag = 3;
    //        //objLab.VisitId = Convert.ToInt64(hdnVisitId.Value);
    //        ////objLab.PatientType = Convert.ToInt16(hdnPatType.Value);
    //        ////objLab.UserId = Session["UserId"].ToString();
    //        ////objLab.Location = ConfigurationManager.AppSettings["LabLocation"].ToString();

    //        ////DataSet ds = objLab.LN_LabApprovedServiceDetail();

    //        //if (ds.Tables[0].Rows.Count == 0)
    //        //{
    //        //    lblMessage.Text = "Samples are Already Routed";
    //        //    return;
    //        //}

    //        foreach (GridViewRow row in gvBatchDetails.Rows)
    //        {
    //            CheckBox chk = (CheckBox)row.FindControl("chkSelect");

    //            if (chk != null && chk.Checked)
    //            {


    //                DataTable dtRecServices = new DataTable();
    //                dtRecServices.Columns.Add("ServiceId");
    //                dtRecServices.Columns.Add("LabId");
    //                dtRecServices.Columns.Add("flag");
    //                dtRecServices.Columns.Add("PvrId");

    //                DataTable dtLabService = new DataTable();
    //                dtLabService.Columns.Add("Serviceid");
    //                dtLabService.Columns.Add("PvrId");
    //                dtLabService.Columns.Add("RequestDt");

    //                DataTable dtOracleLDM = new DataTable();
    //                dtOracleLDM.Columns.Add("HIS_SERVICE_CODE");
    //                dtOracleLDM.Columns.Add("CASH_PAYMENT");
    //                dtOracleLDM.Columns.Add("CREDIT_PAYMENT");
    //                dtOracleLDM.Columns.Add("RECEIVED_DATE");
    //                dtOracleLDM.Columns.Add("SAMPLING_DATE");
    //                dtOracleLDM.Columns.Add("RECEIPTNO");
    //                dtOracleLDM.Columns.Add("INVOICENO");
    //                dtOracleLDM.Columns.Add("CIS_URGENT");
    //                dtOracleLDM.Columns.Add("HIS_SELLINGPRICE");

    //                DataRow drOracleLDM;
    //                DataRow drService;
    //                DataRow drRecServices;

    //               hospno = Convert.ToInt64(gvBatchDetails.DataKeys[row.RowIndex]["hospitalno"].ToString());
    //               barcode = gvBatchDetails.DataKeys[row.RowIndex]["barcode"].ToString();
    //               batchno = Request.QueryString["BatchNo"].ToString();
    //               lid= gvBatchDetails.DataKeys[row.RowIndex]["lid"].ToString();
    //                flag = 4;
    //               DataTable dtbatchdetails = _pb.LN_LabApprovedServiceDetails(flag, batchno, barcode, hospno);

    //                foreach (DataRow drow in dtbatchdetails.Rows)
    //                 {
    //                    /* Already commeneted code in old application
    //                    //if (ddlReceive.SelectedValue.Equals("2") || ddlReceive.SelectedValue.Equals("1"))
    //                    //{*/

    //                        drService = dtLabService.NewRow();

    //                        drRecServices = dtRecServices.NewRow();

    //                        drOracleLDM = dtOracleLDM.NewRow();
    //                        drRecServices["ServiceId"] = drow["serviceid"];
    //                        drRecServices["LabId"] = drow["lid"];
    //                        drRecServices["flag"] = 0;
    //                        drRecServices["PvrId"] = Convert.ToInt64(drow["pvrid"]);
    //                        dtRecServices.Rows.Add(drRecServices);

    //                        drService["Serviceid"] = drow["serviceid"];
    //                        drService["PvrId"] = Convert.ToInt64(drow["pvrid"]);
    //                        drService["RequestDt"] = Convert.ToDateTime(drow["requestdate"]);
    //                        dtLabService.Rows.Add(drService);

    //                        drOracleLDM["HIS_SERVICE_CODE"] = drow["serviceid"];
    //                        drOracleLDM["CASH_PAYMENT"] = drow["amount"];
    //                        drOracleLDM["CREDIT_PAYMENT"] = 0;
    //                        drOracleLDM["RECEIVED_DATE"] = DateTime.Now.ToString("dd-MMM-yyyy ");
    //                        drOracleLDM["SAMPLING_DATE"] = Convert.ToDateTime(drow["approvaldate"]);
    //                        drOracleLDM["RECEIPTNO"] = Convert.ToInt64(drow["receipt"]);
    //                        drOracleLDM["INVOICENO"] = Convert.ToInt64(drow["invoice"]);
    //                        drOracleLDM["HIS_SELLINGPRICE"] = Convert.ToDouble(drow["HisSellingPrice"]);


    //                        if (Convert.ToString(drow["urgent"]) == "")
    //                            drow["urgent"] = "0";
    //                        drOracleLDM["CIS_URGENT"] = (Convert.ToInt16(drow["urgent"]) == 1 ? 1 : 2);

    //                        dtOracleLDM.Rows.Add(drOracleLDM);

    //                        if (Convert.ToString(drow["urgent"]) == "1")
    //                            BUrgent = true;

    //                        ServCount++;

    //                        reqdate = Convert.ToDateTime(drow["requestdate"]).ToString();

    //                    }

    //                flag = 3;
    //                DataSet dsbatchdetails = _pb.LN_LabApprovedServiceDetail(flag, batchno, barcode, hospno);
    //                DataRow dr = null;

    //                if (dsbatchdetails != null &&
    //                    dsbatchdetails.Tables.Count > 0 &&
    //                    dsbatchdetails.Tables[0].Rows.Count > 0)
    //                {
    //                    dr = dsbatchdetails.Tables[0].Rows[0];
    //                }

    //                if (dsbatchdetails.Tables[0].Rows.Count == 0)
    //                {
    //                    // lblMessage.Text = "Samples are Already Routed";
    //                    string message = "Samples are Already Routed";
    //                    sb.Append(barcode).Append("_").Append(message);
    //                    return;
    //                }


    //                DataTable dtServices = dtLabService;
    //               // DataTable dtRecServices = dtRecServices;
    //                try
    //                {

    //                    objLab.ConnectionString = ConfigurationManager.ConnectionStrings["ConnString"].ToString();

    //                    LDMServiceASMX.LDMServiceSoapClient objLDMService = new LDMServiceASMX.LDMServiceSoapClient();
    //                    LDMServiceASMX.LDMData objLDMData = new LDMServiceASMX.LDMData();
    //                    LDMServiceASMX.LabResponse objLabResponse = new LDMServiceASMX.LabResponse();

    //                    if (ServCount > 0)
    //                    {
    //                        /* Already commeneted code in old application
    //                        ObjLDMAJM.VisitId = Convert.ToInt64(LabPrefix + objLab.PatientType.ToString() + Convert.ToString(LDMVisit));
    //                        ObjLDMAJM.FileNo = Convert.ToInt32(LabPrefix + objLab.PatientType.ToString() + Convert.ToString(objLab.PatientType == 3 ? Convert.ToInt32(dr["visitid"].ToString()) : Convert.ToInt32(dr["hospno"].ToString())));
    //                        ObjLDMAJM.LDMFileNo = Convert.ToString(LabPrefix + objLab.PatientType.ToString() + (((objLab.PatientType != 3) || (objLab.PatientType == 3 && Convert.ToInt64(dr["hospno"].ToString()) > 0)) ? dr["hospno"].ToString() : "D" + dr["visitid"].ToString()));

    //                        ObjLDMAJM.HospitalNo = Convert.ToInt32(dr["hospno"].ToString());
    //                        ObjLDMAJM.FirstName = dr["fname"].ToString();
    //                        ObjLDMAJM.MiddleName = dr["mname"].ToString() == "" ? "" : dr["mname"].ToString();
    //                        ObjLDMAJM.LastName = dr["lname"].ToString();
    //                        ObjLDMAJM.DOB = Convert.ToDateTime(dr["dob"].ToString());
    //                        ObjLDMAJM.sex = dr["gender"].Equals("Male") ? "M" : "F";
    //                        ObjLDMAJM.RequestDate = reqdate;
    //                        ObjLDMAJM.ReffferalId = Convert.ToInt32(ReferralIdInCabri);
    //                        ObjLDMAJM.EmailId = dr["email"].ToString();
    //                        ObjLDMAJM.PriceListId = 1;//pricelist id of cabri net price list
    //                        ObjLDMAJM.DocName = dr["docname"].ToString();
    //                        ObjLDMAJM.Mobile = dr["mobile"].ToString();
    //                        if (BUrgent)
    //                            ObjLDMAJM.IsUrgent = 1;
    //                        ObjLDMAJM.ReceivedDate = DateTime.Now.ToString("dd-MMM-yyyy");


    //                        ObjLDMAJM.EmiratesId = dr["EmiratesId"].ToString();
    //                        ObjLDMAJM.DoctorMobileNo = dr["DoctMobileNo"].ToString();
    //                        ObjLDMAJM.NationalityCode = dr["NationalityCode"].ToString();
    //                        ObjLDMAJM.PassportNo = dr["PassportNo"].ToString();
    //                        LdmHeadAJM = ObjLDMAJM.SaveRequestDetails(dtOracleLDM);
    //                        */

    //                        /*LDMService.LDMServiceClient objLDMService = new LDMService.LDMServiceClient();
    //                        LDMService.LDMData objLDMData = new LDMService.LDMData();
    //                        LDMService.LabResponse objLabResponse = new LDMService.LabResponse();*/
    //                        /* Already commeneted code in old application*/


    //                        objLDMData.P_PATIENT_NO = Convert.ToString(LabPrefix + dr["PatientType"].ToString() + (((Convert.ToInt16(dr["PatientType"]) != 3) || (Convert.ToInt16(dr["PatientType"]) == 3 && Convert.ToInt64(dr["hospno"].ToString()) > 0)) ? dr["hospno"].ToString() : "D" + dr["visitid"].ToString()));
    //                        objLDMData.P_PATIENT_FILE_NO = Convert.ToInt32(dr["hospno"].ToString());
    //                        objLDMData.P_VISIT_NO = Convert.ToInt64(LabPrefix + dr["PatientType"].ToString() + Convert.ToString(lid));
    //                        objLDMData.P_FIRST_NAME = dr["fname"].ToString();
    //                        objLDMData.P_MIDDLE_NAME = dr["mname"].ToString() == "" ? "" : dr["mname"].ToString();
    //                        objLDMData.P_LAST_NAME = dr["lname"].ToString();
    //                        objLDMData.P_DATE_OF_BIRTH = Convert.ToDateTime(dr["dob"].ToString());
    //                        objLDMData.P_GENDER = dr["gender"].Equals("Male") ? 1 : 0;/* dr["gender"].Equals("Male") ? "M" : "F";*/
    //                        objLDMData.P_REQUEST_DATE = Convert.ToDateTime(reqdate);
    //                        objLDMData.P_LOCATION_ID = Convert.ToInt32(ReferralIdInCabri);/*ReffferalId*/
    //                        objLDMData.P_REF_DOCTOR = dr["docname"].ToString();
    //                        objLDMData.P_TRFNO = "";
    //                        objLDMData.P_TEL_NO = dr["mobile"].ToString();
    //                        objLDMData.P_URGENT = 0;
    //                        if (BUrgent)
    //                            objLDMData.P_URGENT = 1;
    //                        objLDMData.P_DEAL_TYPE = 1;
    //                        objLDMData.P_PRICE_LIST = 1;//pricelist id of cabri net price list
    //                        objLDMData.P_INSURANCE_CARD_NO = "";
    //                        objLDMData.P_INSURANCE_CARD_EXPIRY_DATE = null;
    //                        objLDMData.P_CLAIM_NO = "";
    //                        objLDMData.P_COMMENTS = "";
    //                        objLDMData.P_EMAILID = dr["email"].ToString();
    //                        objLDMData.P_EMIRATESID = dr["EmiratesId"].ToString();
    //                        objLDMData.P_DOCTMOBILENO = dr["DoctMobileNo"].ToString();
    //                        objLDMData.P_NATIONALITYCODE = dr["NationalityCode"].ToString();
    //                        objLDMData.P_HASANAID = "";
    //                        objLDMData.P_PASSPORTNO = dr["PassportNo"].ToString();
    //                        objLDMData.P_PIDNO = "";


    //                        objLab.VisitId = Convert.ToInt64(dr["visitid"]);
    //                        objLab.dtServices = dtServices;
    //                        objLab.dtRecServices = dtRecServices;
    //                        objLab.PatientType = Convert.ToInt16(dr["PatientType"]);
    //                        objLab.Barcode = barcode;
    //                        objLab.UserId = Session["UserID"].ToString();
    //                        /* Already commeneted code in old application
    //                        /*DataTable dtServices = new DataTable();
    //                        dtServices.Columns.Add("HIS_SERVICE_CODE", typeof(long));
    //                        foreach (DataRow drSelect in dtOracleLDM.Rows)
    //                        {
    //                            DataRow drnew = dtServices.NewRow();
    //                            drnew["HIS_SERVICE_CODE"] = drSelect["HIS_SERVICE_CODE"];
    //                            dtServices.Rows.Add(drnew);
    //                        }
    //                        dtServices.TableName = "SERVICE";*/
    //                        /* Already commeneted code in old application*/

    //                        dtOracleLDM.TableName = "SERVICE";
    //                        objLDMData.dtOracleLDM = dtOracleLDM;

    //                        /* Already commeneted code in old application*/
    //                        //objLDMData.dtOracleLDM = dtServices;
    //                        /* Already commeneted code in old application*/

    //                        if (Convert.ToBoolean(IsLDMLocallyPassed)== false)/*Saving directly to 55 server and sql LDM*/
    //                        {
    //                            objLabResponse = objLDMService.SaveLabServiceToLDM(objLDMData);
    //                        }
    //                        else/*Save to another LDM based on this config(LDMInterface) and then save to sql LDM through service*/
    //                        {
    //                            LDMInterfaceClass_New objLdmInterface = new LDMInterfaceClass_New(LDMInterface);
    //                            LDMData_New lDMData = new LDMData_New();
    //                            lDMData = objLDMData.MapProperties<LDMData_New>();
    //                            LabResponse_New labResponse = objLdmInterface.SaveRequestDetails_Hospital_Clinic(lDMData);
    //                            objLabResponse = labResponse.MapProperties<LDMServiceASMX.LabResponse>();
    //                            if (labResponse.ErrorStatus == false)
    //                            {
    //                                objLDMData.ORA_LDM_REQUESTID = labResponse.retval;
    //                                objLabResponse = objLDMService.SaveLabServiceToThumbayLabs(objLDMData);
    //                            }
    //                        }


    //                        if (objLabResponse.ErrorStatus == false)
    //                        {
    //                            LdmHeadAJM = objLabResponse.retval;
    //                            string msg = string.IsNullOrEmpty(objLabResponse.ErrorRemarks)
    //                                ? "Sample Received Successfully.."
    //                                : objLabResponse.ErrorRemarks;

    //                            sb.Append(barcode).Append("_").Append(msg);
    //                        }

    //                        else
    //                        {
    //                            sb.Append(barcode).Append("_").Append(objLabResponse.ErrorRemarks ?? "");
    //                           // lblMessage.Text = objLabResponse.ErrorRemarks;
    //                        }

    //                        sb.Append(", ");

    //                        //LdmHeadAJM = 1; // Comment this code
    //                        if (LdmHeadAJM <= 0)
    //                        {
    //                            IsUpdate = false;
    //                            goto h;
    //                        }
    //                        objLab.BeginTransaction();

    //                        if (!objLab.LN_UpdateSampleReceive_New())
    //                        {
    //                            IsUpdate = false;
    //                            goto h;
    //                        }
    //                        IsUpdate = true;
    //                    }
    //                    else
    //                    {
    //                        lblMessage.Text = "Please Select Services And Lab!!";
    //                        return;
    //                    }
    //                h:
    //                     lblMessage.Text = objLabResponse.ErrorRemarks;

    //                    //sb.Append(barcode).Append("_").Append(objLabResponse.ErrorRemarks ?? "");
    //                    //sb.Append(", ");
    //                    /*if (LdmHeadAJM == -8)
    //                        lblMessage.Text = "Location not found in LDM";
    //                    else if (LdmHeadAJM == -12)
    //                        lblMessage.Text = "Dealer not found in LDM";
    //                    else if (LdmHeadAJM == -14)
    //                        lblMessage.Text = "Contract not found in LDM";
    //                    else if (LdmHeadAJM == -3)
    //                        lblMessage.Text = "Service not found in LDM";
    //                    else if (LdmHeadAJM < 1)
    //                        lblMessage.Text = "Connection error, try again";*/

    //                }
    //                catch (System.Exception ex)
    //                {
    //                    IsUpdate = false;
    //                    lblMessage.Text = ex.ToString();

    //                }
    //                finally
    //                {
    //                    if (IsUpdate)
    //                    {
    //                        try
    //                        {
    //                            //ObjLDMAJM.CommitOracleTransaction();

    //                            objLab.EndTransaction();


    //                        }
    //                        catch (System.Exception ex)
    //                        {
    //                            //ObjLDMAJM.RollbackOracleTransaction();
    //                            if (objLab.Transaction != null)
    //                                objLab.RollbackTransaction();


    //                            if (lblMessage.Text == "")
    //                                lblMessage.Text = "Error occured while saving data..";
    //                            cleardata();
    //                        }
    //                    }
    //                    else
    //                    {
    //                        if (lblMessage.Text == "")
    //                            lblMessage.Text = "Error occured while saving data..";
    //                        cleardata();
    //                        //ObjLDMAJM.RollbackOracleTransaction();
    //                        if (objLab.Transaction != null)
    //                            objLab.RollbackTransaction();


    //                    }
    //                }
    //            }
    //            else
    //            {
    //                lblMessage.Text = "Please Select Services And Lab!!";
    //               // return;
    //            }
    //        }
    //        lblMessage.Text = sb.ToString().TrimEnd(',', ' ');
    //        lblMessage.Visible = true;
    //    }
    //    catch (System.Exception ex)
    //    {
    //        lblMessage.Text = ex.ToString();
    //    }

    //    if (IsUpdate)
    //        cleardata();
    //    //  Response.Redirect("Sample_Processing.aspx?msg=Sample Received Successfully..");
    //}
    /****Commented to remove group by sample type for barcode generation****/

    protected void btnConfirm_Click(object sender, EventArgs e)
    {
        string errorMessage = "";
        success_msg = false;
        bool IsUpdate = false;
        try
        {
            int IsLDMLocallyPassed = 0;
            string LDMInterface = "";
            string LabLocation = "";
            string LabPrefix = "";
            int ReferralIdInCabri = 0;
            int flag = 0;

            bool isSelected = false;

            foreach (GridViewRow row in gvBatchDetails.Rows)
            {
                CheckBox chk = row.FindControl("chkSelect") as CheckBox;

                if (chk != null && chk.Checked)
                {
                    isSelected = true;

                }
            }

            if (!isSelected)
            {
                lblMessage.Visible = true;
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "Please select at least one record.";
                return;
            }

            DataTable LocationDetails =  fillProviderDetails();
            LabLocation = LocationDetails.Rows[0]["LabLocation"].ToString();
            LabPrefix = LocationDetails.Rows[0]["LabPrefix"].ToString();
            LDMInterface = LocationDetails.Rows[0]["LDMInterface"].ToString();
            IsLDMLocallyPassed = Convert.ToInt16(LocationDetails.Rows[0]["IsLDMLocallyPassed"]);
            ReferralIdInCabri = Convert.ToInt32(LocationDetails.Rows[0]["ReferralIdInCabri"]);

            Lab_BL_New objLab = new Lab_BL_New(ConfigurationManager.ConnectionStrings["ConnString"].ToString());
            long LDMVisit = 0, LdmHeadAJM = 0;
            lblMessage.Text = "";
            Boolean BUrgent = false;
            string reqdate = null;
            int ServCount = 0;
            Int64 hospno;
            string barcode;
            string batchno;
            string lid;
            Int64 activityid;
            StringBuilder sb = new StringBuilder();

            //To check intial validation if for barcode any samples are pending to route
            //objLab.Flag = 3;
            //objLab.PatientType = Convert.ToInt16(hdnPatType.Value);
            //objLab.UserId = Session["UserId"].ToString();
            //objLab.Location = ConfigurationManager.AppSettings["LabLocation"].ToString();
            //string loc = txtBarCode.Text.Substring(0, 1);
            //string vId = txtBarCode.Text.Substring(2);
            //if (loc == "6" || loc == "7")
            //{
            //    vId = txtBarCode.Text.Substring(3);
            //}
            //objLab.LabId = Convert.ToInt64(vId);

            //DataSet ds = objLab.LN_LabApprovedServiceDetail();


            ////objLab.Flag = 3;
            //objLab.VisitId = Convert.ToInt64(hdnVisitId.Value);
            ////objLab.PatientType = Convert.ToInt16(hdnPatType.Value);
            ////objLab.UserId = Session["UserId"].ToString();
            ////objLab.Location = ConfigurationManager.AppSettings["LabLocation"].ToString();

            ////DataSet ds = objLab.LN_LabApprovedServiceDetail();

            //if (ds.Tables[0].Rows.Count == 0)
            //{
            //    lblMessage.Text = "Samples are Already Routed";
            //    return;
            //}
            Dictionary<string, string> barcodeActivityIds = new Dictionary<string, string>();

            foreach (GridViewRow gridRow in gvBatchDetails.Rows)
            {
                CheckBox chk = (CheckBox)gridRow.FindControl("chkSelect");

                if (chk != null && chk.Checked)
                {
                    string labbarcode = gvBatchDetails.DataKeys[gridRow.RowIndex]["barcode"].ToString();
                    string activityId = gvBatchDetails.DataKeys[gridRow.RowIndex]["ActivityId"].ToString();

                    if (barcodeActivityIds.ContainsKey(labbarcode))
                    {
                        barcodeActivityIds[labbarcode] += "," + activityId;
                    }
                    else
                    {
                        barcodeActivityIds.Add(labbarcode, activityId);
                    }
                }
            }
            //Dictionary<string, List<string>> barcodeActivityIds = new Dictionary<string, List<string>>();

            //foreach (GridViewRow gridRow in gvBatchDetails.Rows)
            //{
            //    CheckBox chk = (CheckBox)gridRow.FindControl("chkSelect");

            //    if (chk != null && chk.Checked)
            //    {
            //        string labbarcode = gvBatchDetails.DataKeys[gridRow.RowIndex]["barcode"].ToString();
            //        string labactivityId = gvBatchDetails.DataKeys[gridRow.RowIndex]["ActivityId"].ToString();

            //        if (!barcodeActivityIds.ContainsKey(labbarcode))
            //        {
            //            barcodeActivityIds[labbarcode] = new List<string>();
            //        }

            //        barcodeActivityIds[labbarcode].Add(labactivityId);
            //    }
            //}

            HashSet<string> processedBarcodes = new HashSet<string>();

            string key = null;

            foreach (var k in barcodeActivityIds.Keys)
            {
                key = k;
                break;
            }

            foreach (GridViewRow row in gvBatchDetails.Rows)
            {
                CheckBox chk = (CheckBox)row.FindControl("chkSelect");
                BUrgent = false;
                ServCount = 0;

                if (chk != null && chk.Checked)
                {
                   


                    DataTable dtRecServices = new DataTable();
                    dtRecServices.Columns.Add("ServiceId");
                    dtRecServices.Columns.Add("LabId");
                    dtRecServices.Columns.Add("flag");
                    dtRecServices.Columns.Add("PvrId");

                    DataTable dtLabService = new DataTable();
                    dtLabService.Columns.Add("Serviceid");
                    dtLabService.Columns.Add("PvrId");
                    dtLabService.Columns.Add("RequestDt");

                    DataTable dtOracleLDM = new DataTable();
                    dtOracleLDM.Columns.Add("HIS_SERVICE_CODE");
                    dtOracleLDM.Columns.Add("CASH_PAYMENT");
                    dtOracleLDM.Columns.Add("CREDIT_PAYMENT");
                    dtOracleLDM.Columns.Add("RECEIVED_DATE");
                    dtOracleLDM.Columns.Add("SAMPLING_DATE");
                    dtOracleLDM.Columns.Add("RECEIPTNO");
                    dtOracleLDM.Columns.Add("INVOICENO");
                    dtOracleLDM.Columns.Add("CIS_URGENT");
                    dtOracleLDM.Columns.Add("HIS_SELLINGPRICE");

                    DataRow drOracleLDM;
                    DataRow drService;
                    DataRow drRecServices;

                    hospno = Convert.ToInt64(gvBatchDetails.DataKeys[row.RowIndex]["hospitalno"].ToString());
                    barcode = gvBatchDetails.DataKeys[row.RowIndex]["barcode"].ToString();
                    batchno = Request.QueryString["BatchNo"].ToString();
                    lid = gvBatchDetails.DataKeys[row.RowIndex]["lid"].ToString();
                    //activityid = Convert.ToInt64(gvBatchDetails.DataKeys[row.RowIndex]["ActivityId"].ToString());
                    //if (processedBarcodes.Contains(key) )
                    if (processedBarcodes.Contains(barcode))
                        continue;
                    processedBarcodes.Add(barcode);


                    flag = 4;

                    DataTable dtbatchdetails = _pb.LN_LabApprovedServiceDetails(flag, batchno, barcode, hospno);

                    string activityIds = gvBatchDetails.DataKeys[row.RowIndex]["ActivityId"].ToString();

                    string[] ids = activityIds.Split(',');

                    //DataTable dtFiltered = dtbatchdetails.Clone();

                    //foreach (DataRow dsr in dtbatchdetails.Rows)
                    //{
                    //    string pvrid = dsr["pvrid"].ToString().Trim();


                    //    foreach (string id in ids)
                    //    {
                    //        if (pvrid == id.Trim())
                    //        {
                    //            dtFiltered.ImportRow(dsr);
                    //            break; // No need to check remaining IDs
                    //        }
                    //    }
                    //}

                    //// Use the filtered table
                    //dtbatchdetails = dtFiltered;

                    // Get all Activity IDs from barcodeActivityIds
                    List<string> activityIdss = new List<string>();

                    foreach (string value in barcodeActivityIds.Values)
                    {
                        string[] arr = value.Split(',');

                        foreach (string id in arr)
                        {
                            string activityId = id.Trim();

                            if (!string.IsNullOrEmpty(activityId))
                                activityIdss.Add(activityId);
                        }
                    }

                    DataTable dtFiltered = dtbatchdetails.Clone();

                    foreach (DataRow dsr in dtbatchdetails.Rows)
                    {
                        string pvrid = dsr["pvrid"].ToString().Trim();

                        foreach (string activityId in activityIdss)
                        {
                            if (pvrid == activityId)
                            {
                                dtFiltered.ImportRow(dsr);
                                break;
                            }
                        }
                    }

                    // Use the filtered table
                    dtbatchdetails = dtFiltered;



                    foreach (DataRow drow in dtbatchdetails.Rows)
                    {
                        /* Already commeneted code in old application
                        //if (ddlReceive.SelectedValue.Equals("2") || ddlReceive.SelectedValue.Equals("1"))
                        //{*/
                        string barcod = drow["barcode"].ToString();
                        string actId = drow["pvrid"].ToString();

                        //                    bool exists = barcodeActivityIds[barcod]
                        //.SelectMany(x => x.Split(','))
                        //.Select(x => x.Trim())
                        //.Contains(actId.ToString());

                        bool exists = barcodeActivityIds.ContainsKey(barcod) &&
              barcodeActivityIds[barcod]
                  .Split(',')
                   .Select(x => x.Trim())
                  .Contains(actId.Trim());

                        if (barcodeActivityIds.ContainsKey(barcod)
                            && exists)
                            //barcodeActivityIds[barcod].Contains(actId))
                        {

                            drService = dtLabService.NewRow();

                            drRecServices = dtRecServices.NewRow();

                            drOracleLDM = dtOracleLDM.NewRow();
                            drRecServices["ServiceId"] = drow["serviceid"];
                            drRecServices["LabId"] = drow["lid"];
                            drRecServices["flag"] = 0;
                            drRecServices["PvrId"] = Convert.ToInt64(drow["pvrid"]);
                            dtRecServices.Rows.Add(drRecServices);

                            drService["Serviceid"] = drow["serviceid"];
                            drService["PvrId"] = Convert.ToInt64(drow["pvrid"]);
                            drService["RequestDt"] = Convert.ToDateTime(drow["requestdate"]);
                            dtLabService.Rows.Add(drService);

                            drOracleLDM["HIS_SERVICE_CODE"] = drow["serviceid"];
                            drOracleLDM["CASH_PAYMENT"] = drow["amount"];
                            drOracleLDM["CREDIT_PAYMENT"] = 0;
                            drOracleLDM["RECEIVED_DATE"] = DateTime.Now.ToString("dd-MMM-yyyy ");
                            drOracleLDM["SAMPLING_DATE"] = Convert.ToDateTime(drow["approvaldate"]);
                            drOracleLDM["RECEIPTNO"] = Convert.ToInt64(drow["receipt"]);
                            drOracleLDM["INVOICENO"] = Convert.ToInt64(drow["invoice"]);
                            drOracleLDM["HIS_SELLINGPRICE"] = Convert.ToDouble(drow["HisSellingPrice"]);


                            if (Convert.ToString(drow["urgent"]) == "")
                                drow["urgent"] = "0";
                            drOracleLDM["CIS_URGENT"] = (Convert.ToInt16(drow["urgent"]) == 1 ? 1 : 2);

                            dtOracleLDM.Rows.Add(drOracleLDM);

                            if (Convert.ToString(drow["urgent"]) == "1")
                                BUrgent = true;

                            ServCount++;

                            reqdate = Convert.ToDateTime(drow["requestdate"]).ToString();

                        }
                    }

                 

                    flag = 3;
                    DataSet dsbatchdetails = _pb.LN_LabApprovedServiceDetail(flag, batchno, barcode, hospno);
                    DataRow dr = null;

                    if (dsbatchdetails != null &&
                        dsbatchdetails.Tables.Count > 0 &&
                        dsbatchdetails.Tables[0].Rows.Count > 0)
                    {
                        dr = dsbatchdetails.Tables[0].Rows[0];
                    }

                    if (dsbatchdetails.Tables[0].Rows.Count == 0)
                    {
                        // lblMessage.Text = "Samples are Already Routed";
                        string message = "Samples are Already Routed";
                        sb.Append(barcode).Append("_").Append(message);
                        return;
                    }


                    DataTable dtServices = dtLabService;
                   // DataTable dtRecServices = dtRecServices;
                    try
                    {

                        objLab.ConnectionString = ConfigurationManager.ConnectionStrings["ConnString"].ToString();

                        LDMServiceASMX.LDMServiceSoapClient objLDMService = new LDMServiceASMX.LDMServiceSoapClient();
                        LDMServiceASMX.LDMData objLDMData = new LDMServiceASMX.LDMData();
                        LDMServiceASMX.LabResponse objLabResponse = new LDMServiceASMX.LabResponse();

                        if (ServCount > 0)
                        {
                            /* Already commeneted code in old application
                            ObjLDMAJM.VisitId = Convert.ToInt64(LabPrefix + objLab.PatientType.ToString() + Convert.ToString(LDMVisit));
                            ObjLDMAJM.FileNo = Convert.ToInt32(LabPrefix + objLab.PatientType.ToString() + Convert.ToString(objLab.PatientType == 3 ? Convert.ToInt32(dr["visitid"].ToString()) : Convert.ToInt32(dr["hospno"].ToString())));
                            ObjLDMAJM.LDMFileNo = Convert.ToString(LabPrefix + objLab.PatientType.ToString() + (((objLab.PatientType != 3) || (objLab.PatientType == 3 && Convert.ToInt64(dr["hospno"].ToString()) > 0)) ? dr["hospno"].ToString() : "D" + dr["visitid"].ToString()));

                            ObjLDMAJM.HospitalNo = Convert.ToInt32(dr["hospno"].ToString());
                            ObjLDMAJM.FirstName = dr["fname"].ToString();
                            ObjLDMAJM.MiddleName = dr["mname"].ToString() == "" ? "" : dr["mname"].ToString();
                            ObjLDMAJM.LastName = dr["lname"].ToString();
                            ObjLDMAJM.DOB = Convert.ToDateTime(dr["dob"].ToString());
                            ObjLDMAJM.sex = dr["gender"].Equals("Male") ? "M" : "F";
                            ObjLDMAJM.RequestDate = reqdate;
                            ObjLDMAJM.ReffferalId = Convert.ToInt32(ReferralIdInCabri);
                            ObjLDMAJM.EmailId = dr["email"].ToString();
                            ObjLDMAJM.PriceListId = 1;//pricelist id of cabri net price list
                            ObjLDMAJM.DocName = dr["docname"].ToString();
                            ObjLDMAJM.Mobile = dr["mobile"].ToString();
                            if (BUrgent)
                                ObjLDMAJM.IsUrgent = 1;
                            ObjLDMAJM.ReceivedDate = DateTime.Now.ToString("dd-MMM-yyyy");


                            ObjLDMAJM.EmiratesId = dr["EmiratesId"].ToString();
                            ObjLDMAJM.DoctorMobileNo = dr["DoctMobileNo"].ToString();
                            ObjLDMAJM.NationalityCode = dr["NationalityCode"].ToString();
                            ObjLDMAJM.PassportNo = dr["PassportNo"].ToString();
                            LdmHeadAJM = ObjLDMAJM.SaveRequestDetails(dtOracleLDM);
                            */

                            /*LDMService.LDMServiceClient objLDMService = new LDMService.LDMServiceClient();
                            LDMService.LDMData objLDMData = new LDMService.LDMData();
                            LDMService.LabResponse objLabResponse = new LDMService.LabResponse();*/
                            /* Already commeneted code in old application*/


                            objLDMData.P_PATIENT_NO = Convert.ToString(LabPrefix + dr["PatientType"].ToString() + (((Convert.ToInt16(dr["PatientType"]) != 3) || (Convert.ToInt16(dr["PatientType"]) == 3 && Convert.ToInt64(dr["hospno"].ToString()) > 0)) ? dr["hospno"].ToString() : "D" + dr["visitid"].ToString()));
                            objLDMData.P_PATIENT_FILE_NO = Convert.ToInt32(dr["hospno"].ToString());
                            objLDMData.P_VISIT_NO = Convert.ToInt64(LabPrefix + dr["PatientType"].ToString() + Convert.ToString(lid));
                            objLDMData.P_FIRST_NAME = dr["fname"].ToString();
                            objLDMData.P_MIDDLE_NAME = dr["mname"].ToString() == "" ? "" : dr["mname"].ToString();
                            objLDMData.P_LAST_NAME = dr["lname"].ToString();
                            objLDMData.P_DATE_OF_BIRTH = Convert.ToDateTime(dr["dob"].ToString());
                            objLDMData.P_GENDER = dr["gender"].Equals("Male") ? 1 : 0;/* dr["gender"].Equals("Male") ? "M" : "F";*/
                            objLDMData.P_REQUEST_DATE = Convert.ToDateTime(reqdate);
                            objLDMData.P_LOCATION_ID = Convert.ToInt32(ReferralIdInCabri);/*ReffferalId*/
                            objLDMData.P_REF_DOCTOR = dr["docname"].ToString();
                            objLDMData.P_TRFNO = "";
                            objLDMData.P_TEL_NO = dr["mobile"].ToString();
                            objLDMData.P_URGENT = 0;
                            if (BUrgent)
                                objLDMData.P_URGENT = 1;
                            objLDMData.P_DEAL_TYPE = 1;
                            objLDMData.P_PRICE_LIST = 1;//pricelist id of cabri net price list
                            objLDMData.P_INSURANCE_CARD_NO = "";
                            objLDMData.P_INSURANCE_CARD_EXPIRY_DATE = null;
                            objLDMData.P_CLAIM_NO = "";
                            if (dr["RoomNo"].ToString() != "")
                                objLDMData.P_COMMENTS = "Room No:" + dr["RoomNo"].ToString();
                            else
                                objLDMData.P_COMMENTS = "";
                            //objLDMData.P_COMMENTS = "";
                            objLDMData.P_EMAILID = dr["email"].ToString();
                            objLDMData.P_EMIRATESID = dr["EmiratesId"].ToString();
                            objLDMData.P_DOCTMOBILENO = dr["DoctMobileNo"].ToString();
                            objLDMData.P_NATIONALITYCODE = dr["NationalityCode"].ToString();
                            objLDMData.P_HASANAID = "";
                            objLDMData.P_PASSPORTNO = dr["PassportNo"].ToString();
                            objLDMData.P_PIDNO = "";


                            objLab.VisitId = Convert.ToInt64(dr["visitid"]);
                            objLab.dtServices = dtServices;
                            objLab.dtRecServices = dtRecServices;
                            objLab.PatientType = Convert.ToInt16(dr["PatientType"]);
                            objLab.Barcode = barcode;
                            objLab.UserId = Session["UserID"].ToString();
                            /* Already commeneted code in old application
                            /*DataTable dtServices = new DataTable();
                            dtServices.Columns.Add("HIS_SERVICE_CODE", typeof(long));
                            foreach (DataRow drSelect in dtOracleLDM.Rows)
                            {
                                DataRow drnew = dtServices.NewRow();
                                drnew["HIS_SERVICE_CODE"] = drSelect["HIS_SERVICE_CODE"];
                                dtServices.Rows.Add(drnew);
                            }
                            dtServices.TableName = "SERVICE";*/
                            /* Already commeneted code in old application*/

                            dtOracleLDM.TableName = "SERVICE";
                             objLDMData.dtOracleLDM = dtOracleLDM;

                            /* Already commeneted code in old application*/
                            //objLDMData.dtOracleLDM = dtServices;
                            /* Already commeneted code in old application*/
                            
                                if (Convert.ToBoolean(IsLDMLocallyPassed) == false)/*Saving directly to 55 server and sql LDM*/
                                {
                          
                                    objLabResponse = objLDMService.SaveLabServiceToLDM(objLDMData);

                                }
                            
                           
                            else/*Save to another LDM based on this config(LDMInterface) and then save to sql LDM through service*/
                            {
                                LDMInterfaceClass_New objLdmInterface = new LDMInterfaceClass_New(LDMInterface);
                                LDMData_New lDMData = new LDMData_New();
                                lDMData = objLDMData.MapProperties<LDMData_New>();
                                LabResponse_New labResponse = objLdmInterface.SaveRequestDetails_Hospital_Clinic(lDMData);
                                objLabResponse = labResponse.MapProperties<LDMServiceASMX.LabResponse>();
                                if (labResponse.ErrorStatus == false)
                                {
                                    objLDMData.ORA_LDM_REQUESTID = labResponse.retval;
                                    objLabResponse = objLDMService.SaveLabServiceToThumbayLabs(objLDMData);
                                }
                            }

                            //if (objLabResponse.ErrorStatus == false && success_msg == false)
                            //{
                            //    success_msg = true;
                            //    LdmHeadAJM = objLabResponse.retval;
                            //    string msg = string.IsNullOrEmpty(objLabResponse.ErrorRemarks)
                            //        ? "Sample Received Successfully.."
                            //        : objLabResponse.ErrorRemarks;

                            //   sb.Append("").Append(msg);
                            //}

                            //else
                            //{
                            //    sb.Append(barcode).Append("_").Append(objLabResponse.ErrorRemarks ?? "");
                            //   // lblMessage.Text = objLabResponse.ErrorRemarks;
                            //}
                        
                            if (objLabResponse.ErrorStatus == false)
                            {
                                success_msg = true;
                                LdmHeadAJM = objLabResponse.retval;
                                
                            }
                            else
                            {
                                errorMessage = objLabResponse.ErrorRemarks;
                            }
 

                            // sb.Append(", ");

                            //LdmHeadAJM = 1; // Comment this code
                            if (LdmHeadAJM <= 0)
                            {
                                IsUpdate = false;
                                goto h;
                            }
                            objLab.BeginTransaction();
                            
                            if (!objLab.LN_UpdateSampleReceive_New())
                            {
                                IsUpdate = false;
                                goto h;
                            }
                            IsUpdate = true;
                        }
                        else
                        {
                            lblMessage.Text = "Please Select Services And Lab!!";
                            return;
                        }
                    h:
                         lblMessage.Text = objLabResponse.ErrorRemarks;

                        //sb.Append(barcode).Append("_").Append(objLabResponse.ErrorRemarks ?? "");
                        //sb.Append(", ");
                        /*if (LdmHeadAJM == -8)
                            lblMessage.Text = "Location not found in LDM";
                        else if (LdmHeadAJM == -12)
                            lblMessage.Text = "Dealer not found in LDM";
                        else if (LdmHeadAJM == -14)
                            lblMessage.Text = "Contract not found in LDM";
                        else if (LdmHeadAJM == -3)
                            lblMessage.Text = "Service not found in LDM";
                        else if (LdmHeadAJM < 1)
                            lblMessage.Text = "Connection error, try again";*/

                    }
                    catch (System.Exception ex)
                    {
                        IsUpdate = false;
                        lblMessage.Text = ex.ToString();

                    }
                    finally
                    {
                        if (IsUpdate)
                        {
                            try
                            {
                                //ObjLDMAJM.CommitOracleTransaction();

                                objLab.EndTransaction();


                            }
                            catch (System.Exception ex)
                            {
                                //ObjLDMAJM.RollbackOracleTransaction();
                                if (objLab.Transaction != null)
                                    objLab.RollbackTransaction();


                                if (lblMessage.Text == "")
                                    lblMessage.Text = "Error occured while saving data..";
                                cleardata();
                            }
                        }
                        else
                        {
                            if (lblMessage.Text == "")
                                lblMessage.Text = "Error occured while saving data..";
                            cleardata();
                            //ObjLDMAJM.RollbackOracleTransaction();
                            if (objLab.Transaction != null)
                                objLab.RollbackTransaction();


                        }
                    }
                }
                else
                {
                    lblMessage.Text = "Please Select Services And Lab!!";
                   // return;
                }
            }
            lblMessage.Text = sb.ToString().TrimEnd(',', ' ');
            lblMessage.Visible = true;
        }
        catch (System.Exception ex)
        {
            lblMessage.Text = ex.ToString();
        }

        if (IsUpdate)
            cleardata();

        if (success_msg)
        {
            lblMessage.Text = "Sample Received Successfully..";
        }
        else
        {
            lblMessage.Text = errorMessage;
        }

        lblMessage.Visible = true;
        //  Response.Redirect("Sample_Processing.aspx?msg=Sample Received Successfully..");
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        string searchValue = txtSearch.Text.Trim();

        if ((ddlSearchType.SelectedValue == "1" || ddlSearchType.SelectedValue == "2") && string.IsNullOrWhiteSpace(searchValue))
        {
            lblMessage.Visible = true;
            lblMessage.ForeColor = System.Drawing.Color.Red;
            lblMessage.Text = "Please enter a search value.";
            return;
        }

        int? hospno = null;
        int? barcode = null;

        if (ddlSearchType.SelectedValue == "1")
        {
            hospno = Convert.ToInt32(searchValue);
        }
        else if (ddlSearchType.SelectedValue == "2")
        {
            barcode = Convert.ToInt32(searchValue);
        }

        BindBatchSampledetails(Request.QueryString["BatchNo"], hospno, barcode);
    }
    protected void ddlSearchType_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtSearch.Enabled = ddlSearchType.SelectedIndex > 0;

        btnSearch.Enabled = true;

        txtSearch.Text = "";

        if (ddlSearchType.SelectedValue == "1")
        {
            txtSearch.Attributes["placeholder"] = "Enter Hospital No";
        }
        else if (ddlSearchType.SelectedValue == "2")
        {
            txtSearch.Attributes["placeholder"] = "Enter Accession No";
        }
        else if (ddlSearchType.SelectedValue == "0")
        {
            txtSearch.Attributes["placeholder"] = "Please enter a search value.";
        }
    }
    private DataTable fillProviderDetails()
    {
        DataTable dt = _pb.LocationDetails();
        return dt;
    }
    private void cleardata()
    {
        if (Request.QueryString["BatchNo"] != null)
        {
            DataTable dtDropdown;
            lblBatch.Text = "Batch Name: ";
            txtBatchno.Text = Request.QueryString["BatchNo"];
            lblBatch.Visible = true;
            txtBatchno.Visible = true;
            dtDropdown = _pb.BindRejectRemarks();
            ViewState["DropdownData"] = dtDropdown;
            BindBatchSampledetails(Request.QueryString["BatchNo"],null,null);
            lblMessage.Visible = true;
        }
    }
}