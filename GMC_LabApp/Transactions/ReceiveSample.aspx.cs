using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using GMCLab_BL;
public partial class Transactions_ReceiveSample : System.Web.UI.Page
{
    Lab_BL objLab = new Lab_BL(ConfigurationManager.ConnectionStrings["ConnString"].ToString());
   // Lab_BL objCabri = new Lab_BL(ConfigurationManager.ConnectionStrings["ConnStringCabri"].ToString());
    LDMInterfaceClass_BL ObjLDMAJM = new LDMInterfaceClass_BL(ConfigurationManager.ConnectionStrings["OracleDB"].ToString());
    string counter = ConfigurationManager.AppSettings["Counter"];
    Common_BL objCommon = new Common_BL();
    string LabPrefix = ConfigurationManager.AppSettings["LabPrefix"].ToString();
    string UserIdInCabri = ConfigurationManager.AppSettings["UserIdInCabri"].ToString();
    string ReferralIdInCabri = ConfigurationManager.AppSettings["ReferralIdInCabri"].ToString();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            txtBarcode.Focus();
            btnReceive.Visible = false;
            if (Request["msg"] != null)
            {
                lblMessage.Text = Request["msg"].ToString();
            }
           
        }
    }
    protected void btnReceive_Click(object sender, EventArgs e)
    {
        bool IsUpdate = false;
        try
        {
            long LDMVisit = 0,LdmHeadAJM=0;
            lblMessage.Text="";
            Boolean BUrgent = false;
           
           
            string reqdate = null;
            objLab.PatientType = Convert.ToInt16(hdVisitType.Value);
            objLab.Barcode = txtBarcode.Text;
            objLab.UserId = Session["UserId"].ToString();
            objLab.Location = ConfigurationManager.AppSettings["LabLocation"].ToString();
            string loc = txtBarcode.Text.Substring(0, 1);
            string vId = txtBarcode.Text.Substring(2);
            if (loc == "6")
            {
               
                vId = txtBarcode.Text.Substring(3);
            }
            objLab.VisitId = Convert.ToInt64(vId);
            DataSet ds = objLab.LN_GetApprovedLabServices();

            if (ds.Tables[0].Rows.Count == 0 || ds.Tables[1].Rows.Count==0)
            {
                lblMessage.Text = "Samples are Already Routed";
                return;
            }
            int ServCount = 0;
            DataTable dtLabService = new DataTable();
            dtLabService.Columns.Add("ServiceId");
            dtLabService.Columns.Add("LabId");
            dtLabService.Columns.Add("flag");
            dtLabService.Columns.Add("PvrId");


            DataTable dtOracleLDM = new DataTable();
            dtOracleLDM.Columns.Add("HIS_SERVICE_CODE");
            dtOracleLDM.Columns.Add("CASH_PAYMENT");
            dtOracleLDM.Columns.Add("CREDIT_PAYMENT");
            dtOracleLDM.Columns.Add("RECEIVED_DATE");
            dtOracleLDM.Columns.Add("SAMPLING_DATE");
            dtOracleLDM.Columns.Add("RECEIPTNO");
            dtOracleLDM.Columns.Add("INVOICENO");

            DataRow drOracleLDM;
            DataRow drService;
            foreach (GridViewRow gvr in gvservicesre.Rows)
            {
                DropDownList ddlReceive = (DropDownList)gvr.FindControl("ddlReceive");
                HiddenField hdnServiceID = (HiddenField)gvr.FindControl("hdnServiceID");
                HiddenField hdnLID = (HiddenField)gvr.FindControl("hdLabId");
                HiddenField hdnPvrId = (HiddenField)gvr.FindControl("hdnPvrID");
                LDMVisit = Convert.ToInt64(hdnLID.Value);
                HiddenField hdnAmt = (HiddenField)gvr.FindControl("hdnAmt");
                HiddenField hdnappdate = (HiddenField)gvr.FindControl("hdappdate");

                HiddenField HdnIsUrgent = (HiddenField)gvr.FindControl("hdnUrgent");
                HiddenField HdnReceipt = (HiddenField)gvr.FindControl("HdReceipt");
                HiddenField HdnInvoice = (HiddenField)gvr.FindControl("hdInvoice");
             
               
               
                if (ddlReceive.SelectedValue.Equals("2") || ddlReceive.SelectedValue.Equals("1"))
                {
                     drService = dtLabService.NewRow();

                     drOracleLDM = dtOracleLDM.NewRow();

                    drService["ServiceId"] = hdnServiceID.Value;
                    drService["LabId"] = hdnLID.Value;
                    drService["flag"] = 0;
                    drService["PvrId"] = Convert.ToInt64(hdnPvrId.Value);
                    dtLabService.Rows.Add(drService);

                    drOracleLDM["HIS_SERVICE_CODE"] = hdnServiceID.Value;
                    drOracleLDM["CASH_PAYMENT"] = hdnAmt.Value;
                    drOracleLDM["CREDIT_PAYMENT"] = 0;
                    drOracleLDM["RECEIVED_DATE"] = DateTime.Now.ToString("dd-MMM-yyyy ");
                    drOracleLDM["SAMPLING_DATE"] =Convert.ToDateTime( hdnappdate.Value);
                    drOracleLDM["RECEIPTNO"] = Convert.ToInt64(HdnReceipt.Value);
                    drOracleLDM["INVOICENO"] = Convert.ToInt64(HdnInvoice.Value);

                    dtOracleLDM.Rows.Add(drOracleLDM);

                    if (HdnIsUrgent.Value=="1")
                        BUrgent = true;
                    ServCount++;
                }
            }
            DataRow dr = ds.Tables[0].Rows[0];
            DataRow dr1 = ds.Tables[1].Rows[0];
            reqdate = Convert.ToDateTime(dr1["requestdate"].ToString()).ToString();
           
            objLab.dtServices = dtLabService;
            try
            {
                objLab.ConnectionString = ConfigurationManager.ConnectionStrings["ConnString"].ToString();


                if (ServCount > 0)
                {



                    ObjLDMAJM.VisitId = Convert.ToInt64(LabPrefix + objLab.PatientType.ToString() + Convert.ToString(LDMVisit));
                    ObjLDMAJM.FileNo = Convert.ToInt32(LabPrefix + objLab.PatientType.ToString() + Convert.ToString(objLab.PatientType == 3 ? Convert.ToInt32(dr["visitid"].ToString()) : Convert.ToInt32(dr["hospno"].ToString())));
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
                    dtOracleLDM.TableName = "SERVICE";
                    LdmHeadAJM = ObjLDMAJM.SaveRequestDetails(dtOracleLDM);
                    if (LdmHeadAJM <= 0)
                    {
                        IsUpdate = false;
                        goto h;
                    }
                    objLab.BeginTransaction();
                    if (!objLab.LN_UpdateSampleReceive())
                    {
                        IsUpdate = false;
                        goto h;
                    }
                    IsUpdate = true;
                }
                else
                {
                    lblMessage.Text = "Please Select Lab";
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
                    //txtBarcode.Text = "";
                    //txtBarcode.Focus();
                   // cleardata();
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
        Response.Redirect("ReceiveSample.aspx?msg=Sample Received Saved Successfully..");
    }
    private void cleardata()
    {
        lblHospNo.Text = "";
        lblPatientName.Text = "";
        lblVisitDt.Text = "";
        lblVisitNo.Text = "";
        gvservicesre.DataSource = null;
        gvservicesre.DataBind();
    }
    protected void txtBarcode_TextChanged(object sender, EventArgs e)
    {
        if (!txtBarcode.Text.ToString().Equals("") && txtBarcode.Text.ToString().Length > 2)
        {
            cleardata();
            string ptype = txtBarcode.Text.Substring(1, 1);
            string loc = txtBarcode.Text.Substring(0, 1);
            string vId = txtBarcode.Text.Substring(2);
            if (loc == "6")
            {
                 ptype = txtBarcode.Text.Substring(2, 1);
               
                 vId = txtBarcode.Text.Substring(3);
            }
            objLab.Location = loc;
            objLab.PatientType = Convert.ToInt16(ptype);
            objLab.VisitId = Convert.ToInt64(vId);
            DataSet ds = objLab.LN_GetApprovedLabServices();
            if (ds.Tables[0].Rows.Count > 0 && ds.Tables[1].Rows.Count > 0)
            {

                DataRow dr = ds.Tables[0].Rows[0];
                btnReceive.Visible = true;


                objCommon.Fields = "receivedby";
                objCommon.Condition = "receivedby<>NULL";
                if (objLab.PatientType == 1)
                {
                    lblVisitDateHeader.Text = "Admission Date";
                    lblVisitNoHeader.Text = "Inpatient No";
                    objCommon.TableName = "in_services_approved";

                }
                else if (objLab.PatientType == 2)
                {
                    lblVisitDateHeader.Text = "Visit Date";
                    lblVisitNoHeader.Text = "Visit No";
                    objCommon.TableName = "lab_services_approved";
                }
                else
                {
                    lblVisitDateHeader.Text = "Visit Date";
                    lblVisitNoHeader.Text = "Direct Reg No";
                    objCommon.TableName = "local_approved";
                }
                hdVisitType.Value = objLab.PatientType.ToString();
                hdLocation.Value = loc;
                lblPatientName.Text = dr["pname"].ToString();
                lblVisitDt.Text = string.Format("{0:dd-MM-yyyy}", Convert.ToDateTime(dr["visitdate"]));
                lblVisitNo.Text = dr["visitid"].ToString();
                lblHospNo.Text = dr["hospno"].ToString();
               

                gvservicesre.DataSource = ds.Tables[1];
                gvservicesre.DataBind();

            }
            else
            {
                lblMessage.Text = "No data found !! or Barcode already scanned !!";
            }
        }
        else
        {
            lblMessage.Text = "Please scan or enter a BARCODE !!";
        }
    }
}