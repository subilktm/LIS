using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using GMCLab_BL;
using System.Globalization;

public partial class BloodBank_ConfirmBBankReqCancel : System.Web.UI.Page
{
    Lab_BL objLab = new Lab_BL(ConfigurationManager.ConnectionStrings["ConnString"].ToString());
    Common_BL objComm = new Common_BL();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserId"] == null)
        {
            Response.Redirect("../Login.aspx");
        }
        objComm.UserId = Session["UserId"].ToString();
        objComm.FileName = "BloodBank/ConfirmBBankReqCancel.aspx";
        if (!objComm.CheckUserRights())
        {
            Response.Redirect("../Exception.aspx?msgid=2");
        }

        if (!IsPostBack)
        {
            FillDetails(0, "");
        }     
    }
    private void FillDetails(int Type, string Val)
    {
        DataTable dt = new DataTable();
        GvBBank.DataSource = null;
        GvBBank.DataBind();
        try
        {
            Int64 IPNo = 0;
            if (Type == 1)
                IPNo = (TxtSrch.Text == "" ? 0 : Convert.ToInt64(TxtSrch.Text));

            Int64 hospno = 0;
            if (Type == 2)
                hospno = (TxtSrch.Text == "" ? 0 : Convert.ToInt64(TxtSrch.Text));

            objLab.HospitalNo = hospno;
            objLab.IPNo = IPNo;
            objLab.Flag = 2;
            objLab.BBankReqDetailId = 0;
            objLab.ServiceId = 0;
            dt = objLab.GetBBankCancelDetails();
            DataView dv = dt.DefaultView;
            dv.RowFilter = "ConfirmFlag <> 2";           
            GvBBank.DataSource = dv.ToTable(); 
            GvBBank.DataBind();
        }
        catch (System.Exception ex)
        {
            lblMessage.Text = ex.Message.ToString();
        }
    }
    protected void btnReject_Click(object sender, EventArgs e)
    {
        Int64 retval = 0;
        try
        {
            objLab.HospitalNo = Convert.ToInt64(LblHospNo.Text);
            objLab.IPNo = Convert.ToInt64(LblIpNo.Text);
            objLab.Flag = 0;//Convert.ToInt16(RadCancelType.SelectedValue);
            objLab.BBankReqDetailId = Convert.ToInt64(HdnReqDtlId.Value);
            objLab.ServiceId = Convert.ToInt32(HdnServId.Value);
            objLab.PvrId = Convert.ToInt64(HdnPVRId.Value);
            objLab.UserId = Session["UserId"].ToString();
            objLab.IsConfirmed = 1;
            objLab.Remarks = TxtReason.Text.Trim();
            objLab.IsActive = false;
            retval = objLab.BBank_RequestCancel();
            if (retval > 0)
            {
                lblMessage.Text = "Request rejected";
                int type = Convert.ToInt32(DrpSrchBy.SelectedValue);
                FillDetails(type, TxtSrch.Text);
            }
        }
        catch (System.Exception ex)
        {
            lblMessage.Text = ex.Message.ToString();
        }
    }
    protected void btnApprove_Click(object sender, EventArgs e)
    {
        Int64 retval = 0;
        try
        {
            objLab.HospitalNo = Convert.ToInt64(LblHospNo.Text);
            objLab.IPNo = Convert.ToInt64(LblIpNo.Text);
            objLab.Flag =0; //Convert.ToInt16(RadCancelType.SelectedValue);
            objLab.BBankReqDetailId = Convert.ToInt64(HdnReqDtlId.Value);
            objLab.ServiceId = Convert.ToInt32(HdnServId.Value);
            objLab.PvrId=Convert.ToInt64(HdnPVRId.Value);
            objLab.UserId=Session["UserId"].ToString();
            objLab.IsConfirmed = 1; 
            objLab.IsActive = true;
            objLab.Remarks  =TxtReason.Text.Trim();
            retval = objLab.BBank_RequestCancel();           
            if (retval > 0)
            {
                lblMessage.Text = "Request confirmed";
                int type = Convert.ToInt32(DrpSrchBy.SelectedValue);
                FillDetails(type, TxtSrch.Text);
            }
        }
        catch (System.Exception ex)
        {
            lblMessage.Text = ex.Message.ToString();
        }
    }
    private void ClearControls()
    {
        lblMessage.Text = "";
        LblIpNo.Text = "";
        LblHospNo.Text = "";
        LblPName.Text = "";
        LblSrvc.Text = "";
        LblRType.Text = "";
        LblNurseRemarks.Text = "";
        HdnReqDtlId.Value = "";
        HdnPVRId.Value = "";
        HdnServId.Value = "";
        LblBgrp.Text = "";
        LblQty.Text = "";
        LblComponent.Text = "";
        LblPVRId.Text = "";
        LblInvno.Text = "";
        LblDesc.Text = "";
        btnApprove.Enabled = true;
        btnReject.Enabled = true;
        TxtReason.Text = "";
    }
    protected void LnkSelect_Click(object sender, EventArgs e)
    {
        ClearControls();
         DataTable Dt;
        try{
            LinkButton btn = (LinkButton)sender;
        GridViewRow row = (GridViewRow)btn.NamingContainer;
           
           
            Int64 IPNo = 0;
            int type = Convert.ToInt32(DrpSrchBy.SelectedValue);
            if (type == 1)
                IPNo = (TxtSrch.Text == "" ? 0 : Convert.ToInt64(TxtSrch.Text));

            Int64 hospno = 0;
            if (type == 2)
                hospno = (TxtSrch.Text == "" ? 0 : Convert.ToInt64(TxtSrch.Text));


            objLab.HospitalNo = hospno;
            objLab.IPNo = IPNo;
            objLab.Flag = 2;
            objLab.BBankReqDetailId = Convert.ToInt64(((HiddenField) row.FindControl("hdnReqDtlId")).Value);
            objLab.ServiceId = 0;
            Dt = objLab.GetBBankCancelDetails();
            if (Dt != null && Dt.Rows.Count > 0)
            {
                LblIpNo.Text = Dt.Rows[0]["InpatientId"].ToString();
                LblHospNo.Text = Dt.Rows[0]["HospNo"].ToString();
                LblPName.Text = Dt.Rows[0]["ipname"].ToString();
                LblSrvc.Text = Dt.Rows[0]["servicename"].ToString();
                LblRType.Text=Dt.Rows[0]["ReqType"].ToString();
                LblNurseRemarks.Text = Dt.Rows[0]["CancelReason"].ToString();
                HdnReqDtlId.Value = Dt.Rows[0]["ReqDtlId"].ToString();
                HdnPVRId.Value = Dt.Rows[0]["PvrId"].ToString();
                HdnServId.Value = Dt.Rows[0]["ServiceId"].ToString();
                LblBgrp.Text = Dt.Rows[0]["Bgrp"].ToString();
                LblQty.Text = Dt.Rows[0]["Qty"].ToString();
                LblComponent.Text = Dt.Rows[0]["ComponentType"].ToString();
                LblPVRId.Text = Dt.Rows[0]["VisitNo"].ToString();
                LblInvno.Text = Dt.Rows[0]["InvNo"].ToString();

                if (Dt.Rows[0]["IsFinal"].ToString() == "1")
                {
                    btnApprove.Enabled = false;
                    btnReject.Enabled = false;
                    LblDesc.Text = "Can't forward request; Final bill has been made for the patient.";
                    
                }
                //if( Dt.Rows[0]["IsCrossMatchReq"].ToString()=="2")
                 //   RadCancelType.SelectedValue ="1";
                //else
                //RadCancelType.SelectedValue ="2";
            }
            Page.ClientScript.RegisterStartupScript(this.GetType(), "alert", "ShowDiv("+btn.ClientID+");", true);
          
        }
        catch(System.Exception ex)
        {
        lblMessage.Text=ex.Message.ToString();
        }
    }
    protected void btnSrch_Click(object sender, EventArgs e)
    {
        lblMessage.Text = "";
        int type = Convert.ToInt32(DrpSrchBy.SelectedValue);
        FillDetails(type, TxtSrch.Text);
    }
}