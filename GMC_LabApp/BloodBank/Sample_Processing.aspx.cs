using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using GMCLab_BL;
using GMCLab_DL;
using System.Data.SqlClient;
using System.Configuration;
using System.Data;

public partial class Transactions_Sample_Processing : System.Web.UI.Page
{
    Common_BL objCommon = new Common_BL();
    User_BL objUser = new User_BL();
    Lab_BL objLab = new Lab_BL(ConfigurationManager.ConnectionStrings["ConnString"].ToString());
    LDMInterfaceClass_BL ObjLDMAJM = new LDMInterfaceClass_BL(ConfigurationManager.ConnectionStrings["OracleDB"].ToString());
    string counter = ConfigurationManager.AppSettings["Counter"];
    string LabPrefix = ConfigurationManager.AppSettings["LabPrefix"].ToString();
    string UserIdInCabri = ConfigurationManager.AppSettings["UserIdInCabri"].ToString();
    string ReferralIdInCabri = ConfigurationManager.AppSettings["ReferralIdInCabri"].ToString();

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
            BindApprovedPVRDetails();
            btnConfirm.Visible = false;
            if (Request["msg"] != null)
            {
                lblMessage.Text = Request["msg"].ToString();
            }
        }
    }

    private void BindRackSlot()
    {

    }

    private void BindApprovedPVRDetails()
    {
        objLab.Flag = 2;
        objLab.LabId = 0;
        objLab.PatientType = 0;
        DataTable dt = objLab.LN_LabApprovedServiceDetails();
        gdvwReceiveSample.DataSource = dt;
        gdvwReceiveSample.DataBind();
    }

    protected void lblServiceCount_OnClick(object sender, EventArgs e)
    {
        cleardata();
        try
        {
            LinkButton btn = sender as LinkButton;
            GridViewRow row = (GridViewRow)btn.NamingContainer;
            HiddenField hdnfdPatType = (HiddenField)row.FindControl("hdnfdPatType");
            Label lblPvrDate = (Label)row.FindControl("lblPvrDate");
            Label lblVisitId = (Label)row.FindControl("lblPvrNo");

            hdnPatType.Value = hdnfdPatType.Value;
            hdnLabId.Value = btn.CommandArgument.ToString();
            hdnVisitId.Value = lblVisitId.Text;

            objLab.Flag = 3;
            objLab.LabId = Convert.ToInt64(btn.CommandArgument);
            objLab.PatientType = Convert.ToInt16(hdnfdPatType.Value);
            DataSet ds = objLab.LN_LabApprovedServiceDetail();

            if (ds.Tables.Count > 0)
            {
                tblPvrDetails.Visible = true;
                if (ds.Tables[0].Rows.Count > 0)
                {
                    lblHospNo.Text = ds.Tables[0].Rows[0]["hospno"].ToString();
                    lblPatientName.Text = ds.Tables[0].Rows[0]["pname"].ToString();
                    lblPvrNo.Text = ds.Tables[0].Rows[0]["visitid"].ToString();
                    lblVisitDate.Text = String.Format("{0:dd-MM-yyyy}", Convert.ToDateTime(ds.Tables[0].Rows[0]["visitdate"]));
                    if (ds.Tables[0].Rows[0]["PatType"].ToString() == "1")
                    {
                        lblPatientType.Text = "Inpatient";
                    }
                    if (ds.Tables[0].Rows[0]["PatType"].ToString() == "2")
                    {
                        lblPatientType.Text = "Outpatient";
                    }
                    if (ds.Tables[0].Rows[0]["PatType"].ToString() == "3")
                    {
                        lblPatientType.Text = "Directpatient";
                    }
                }
                else
                {
                    lblHospNo.Text = "";
                    lblPatientName.Text = "";
                    lblPvrNo.Text = "";
                    lblVisitDate.Text = "";
                    lblPatientType.Text = "";
                }
            }
            else
            {
                tblPvrDetails.Visible = false;
            }

            lblMessage.Text = "";
        }
        catch (System.Exception ex)
        {
            lblMessage.Text = ex.ToString();
            cleardata();
        }
    }

    protected void gdvwReceiveSample_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gdvwReceiveSample.PageIndex = e.NewPageIndex;
        BindApprovedPVRDetails();
    }

    protected void gdvwServiceDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            CheckBox chkSelect = (CheckBox)e.Row.FindControl("chkSelect");
            HiddenField hdnSerApproved = (HiddenField)e.Row.FindControl("hdnSerApproved");
            if (txtBarCode.Text != "" && hdnSerApproved.Value == "1")
            {
                chkSelect.Visible = true;
                chkSelect.Checked = true;
            }
            else
                chkSelect.Visible = false;
        }
    }

    protected void txtBarCode_TextChanged(object sender, EventArgs e)
    {
        //if (txtBarCode.Text.TrimStart('[') == ddlRackSlot.SelectedValue)
        //{
        objLab.Flag = 5;
        objLab.LabId = Convert.ToInt64(hdnLabId.Value);
        objLab.PatientType = Convert.ToInt16(hdnPatType.Value);
        objLab.BarCode = txtBarCode.Text;
        DataTable dt = objLab.LN_LabApprovedServiceDetails();

        DataView dv = dt.DefaultView;
        dv.RowFilter = "IsBBankService>0 or serviceid=442";
        dt = dv.ToTable();

        if (dt.Rows.Count > 0)
        {
            gdvwServiceDetails.DataSource = dt;
            gdvwServiceDetails.DataBind();
            btnConfirm.Visible = true;
        }
        else
        {
            gdvwServiceDetails.DataSource = null;
            gdvwServiceDetails.DataBind();
            btnConfirm.Visible = false;
        }
        lblMessage.Text = "";
    }

    protected void btnConfirm_Click(object sender, EventArgs e)
    {
        bool IsUpdate = false;
        try
        {
            long LDMVisit = 0, LdmHeadAJM = 0;
            lblMessage.Text = "";
            Boolean BUrgent = false;
            string reqdate = null;
            int ServCount = 0;

            objLab.Flag = 3;
            objLab.PatientType = Convert.ToInt16(hdnPatType.Value);
            objLab.UserId = Session["UserId"].ToString();
            objLab.Location = ConfigurationManager.AppSettings["LabLocation"].ToString();
            string loc = txtBarCode.Text.Substring(0, 1);
            string vId = txtBarCode.Text.Substring(2);
            if (loc == "6" || loc == "7")
            {
                vId = txtBarCode.Text.Substring(3);
            }
            objLab.LabId = Convert.ToInt64(vId);

            DataSet ds = objLab.LN_LabApprovedServiceDetail();


            //objLab.Flag = 3;
            objLab.VisitId = Convert.ToInt64(hdnVisitId.Value);
            //objLab.PatientType = Convert.ToInt16(hdnPatType.Value);
            //objLab.UserId = Session["UserId"].ToString();
            //objLab.Location = ConfigurationManager.AppSettings["LabLocation"].ToString();

            //DataSet ds = objLab.LN_LabApprovedServiceDetail();

            if (ds.Tables[0].Rows.Count == 0)
            {
                lblMessage.Text = "Samples are Already Routed";
                return;
            }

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

            DataRow drOracleLDM;
            DataRow drService;
            DataRow drRecServices;
            foreach (GridViewRow gvr in gdvwServiceDetails.Rows)
            {
                DropDownList ddlReceive = (DropDownList)gvr.FindControl("ddlReceive");
                HiddenField hdnServiceID = (HiddenField)gvr.FindControl("hdnServiceID");
                HiddenField hdnLID = (HiddenField)gvr.FindControl("hdLabId");
                HiddenField hdnPvrId = (HiddenField)gvr.FindControl("hdnPvrID");
                LDMVisit = Convert.ToInt64(hdnLID.Value);
                HiddenField hdnAmt = (HiddenField)gvr.FindControl("hdnAmt");
                HiddenField hdnappdate = (HiddenField)gvr.FindControl("hdappdate");
                HiddenField hdreqdate = (HiddenField)gvr.FindControl("hdreqdate");
                HiddenField HdnIsUrgent = (HiddenField)gvr.FindControl("HdnIsUrgent");
                HiddenField HdnReceipt = (HiddenField)gvr.FindControl("HdReceipt");
                HiddenField HdnInvoice = (HiddenField)gvr.FindControl("hdInvoice");
                Label lblBarCode = (Label)gvr.FindControl("lblBarCode");
                CheckBox chkSelect = (CheckBox)gvr.FindControl("chkSelect");

                if (chkSelect.Checked)
                {

                    drService = dtLabService.NewRow();

                    drRecServices = dtRecServices.NewRow();

                    drOracleLDM = dtOracleLDM.NewRow();

                    drRecServices["ServiceId"] = hdnServiceID.Value;
                    drRecServices["LabId"] = hdnLID.Value;
                    drRecServices["flag"] = 0;
                    drRecServices["PvrId"] = Convert.ToInt64(hdnPvrId.Value);
                    dtRecServices.Rows.Add(drRecServices);

                    drService["Serviceid"] = hdnServiceID.Value;
                    drService["PvrId"] = Convert.ToInt64(hdnPvrId.Value);
                    drService["RequestDt"] = Convert.ToDateTime(hdreqdate.Value);
                    dtLabService.Rows.Add(drService);

                    drOracleLDM["HIS_SERVICE_CODE"] = hdnServiceID.Value;
                    drOracleLDM["CASH_PAYMENT"] = hdnAmt.Value;
                    drOracleLDM["CREDIT_PAYMENT"] = 0;
                    drOracleLDM["RECEIVED_DATE"] = DateTime.Now.ToString("dd-MMM-yyyy ");
                    drOracleLDM["SAMPLING_DATE"] = Convert.ToDateTime(hdnappdate.Value);
                    drOracleLDM["RECEIPTNO"] = Convert.ToInt64(HdnReceipt.Value);
                    drOracleLDM["INVOICENO"] = Convert.ToInt64(HdnInvoice.Value);


                    if (HdnIsUrgent.Value == "")
                        HdnIsUrgent.Value = "0";
                    drOracleLDM["CIS_URGENT"] = (Convert.ToInt16(HdnIsUrgent.Value) == 1 ? 1 : 2);

                    dtOracleLDM.Rows.Add(drOracleLDM);

                    if (HdnIsUrgent.Value == "1")
                        BUrgent = true;

                    ServCount++;

                    reqdate = Convert.ToDateTime(hdreqdate.Value).ToString();

                }
            }

            DataRow dr = ds.Tables[0].Rows[0];

            objLab.dtServices = dtLabService;
            objLab.dtRecServices = dtRecServices;
            try
            {
                objLab.ConnectionString = ConfigurationManager.ConnectionStrings["ConnString"].ToString();


                if (ServCount > 0)
                {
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

                    dtOracleLDM.TableName = "SERVICE";
                    ObjLDMAJM.EmiratesId = dr["EmiratesId"].ToString();
                    ObjLDMAJM.DoctorMobileNo = dr["DoctMobileNo"].ToString();
                    ObjLDMAJM.NationalityCode = dr["NationalityCode"].ToString();
                    ObjLDMAJM.PassportNo = dr["PassportNo"].ToString();
                    LdmHeadAJM = ObjLDMAJM.SaveRequestDetails(dtOracleLDM);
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

                if (LdmHeadAJM == -8)
                    lblMessage.Text = "Location not found in LDM";
                else if (LdmHeadAJM == -12)
                    lblMessage.Text = "Dealer not found in LDM";
                else if (LdmHeadAJM == -14)
                    lblMessage.Text = "Contract not found in LDM";
                else if (LdmHeadAJM == -3)
                    lblMessage.Text = "Service not found in LDM";
                else if (LdmHeadAJM < 1)
                    lblMessage.Text = "Connection error, try again";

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
                        ObjLDMAJM.CommitOracleTransaction();

                        objLab.EndTransaction();


                    }
                    catch (System.Exception ex)
                    {
                        ObjLDMAJM.RollbackOracleTransaction();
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
                    ObjLDMAJM.RollbackOracleTransaction();
                    if (objLab.Transaction != null)
                        objLab.RollbackTransaction();


                }
            }
        }
        catch (System.Exception ex)
        {
            lblMessage.Text = ex.ToString();
        }

        if (IsUpdate)
            Response.Redirect("Sample_Processing.aspx?msg=Sample Received Successfully..");
    }

    private void cleardata()
    {
        lblHospNo.Text = "";
        lblPatientName.Text = "";
        lblPvrNo.Text = "";
        hdnPatType.Value = "0";
        txtBarCode.Text = "";
        btnConfirm.Visible = false;
        tblPvrDetails.Visible = false;
        gdvwServiceDetails.DataSource = null;
        gdvwServiceDetails.DataBind();
    }

    protected void ddlRackSlot_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtBarCode.Text = "";
        gdvwServiceDetails.DataSource = null;
        gdvwServiceDetails.DataBind();
        btnConfirm.Visible = false;
        lblMessage.Text = "";
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        objLab.HospitalNo = 0;
        objLab.Flag = 2;
        objLab.LabId = 0;
        objLab.PatientType = Convert.ToInt16(ddlPatientType.SelectedItem.Value);
        if (txtHospNo.Text != "")
            objLab.HospNo = Convert.ToInt64(txtHospNo.Text.Trim());
        DataTable dt = objLab.LN_LabApprovedServiceDetails();
        if (dt.Rows.Count > 0)
        {
            gdvwReceiveSample.DataSource = dt;
            gdvwReceiveSample.DataBind();
        }
        else
        {
            gdvwReceiveSample.DataSource = null;
            gdvwReceiveSample.DataBind();
        }
        txtHospNo.Text = "";
        ddlPatientType.SelectedItem.Value = "0";
    }
}
