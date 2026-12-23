using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using GMCLab_BL;
using System.Configuration;
using System.Data;
public partial class BloodBank_UpdateBGroup : System.Web.UI.Page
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
        objComm.FileName = "BloodBank/UpdateBGroup.aspx";
        if (!objComm.CheckUserRights())
        {
            Response.Redirect("../Exception.aspx?msgid=2");
        }
        if (!IsPostBack)
        {
            FillGrid();
            FillBGroups();
        }
    }
    private void FillGrid( )
    {
        DataTable Dt=new DataTable();
        try
        {
            objLab.Location = ConfigurationManager.AppSettings["LabLocation"].ToString();
            objLab.BBankReqDetailId=0;
            Dt = objLab.BBank_GetRequestswithoutBGroup();
            gvRequests.DataSource = Dt;
            gvRequests.DataBind();
        }
        catch(System.Exception ex)
        {
            gvRequests.DataSource = Dt;
            gvRequests.DataBind();
        
        }
        
    }
    private void ClearControls()
    {
        lblMessage.Text = "";
        DrpBloodGroups.SelectedIndex = 0;
        LblIpNo.Text = "";
        LblHospNo.Text = "";
        LblSrvc.Text = "";
        LblQty.Text = "";
        LblReqOn.Text = "";
        LblComponent.Text = "";
        LblRType.Text = "";
        LblPName.Text = "";
        HdnReqDtlId.Value = "0";
        LblPVRId.Text = "";
    }
    protected void lnkEdit_Click(object sender, EventArgs e)
    {
        ClearControls();
        DataTable Dt = new DataTable();
        try
        {
            LinkButton btn = (LinkButton)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;
            Int64 ReqDtlId = Convert.ToInt64(((HiddenField)row.FindControl("HdnReqDtlId")).Value);

            objLab.Location = ConfigurationManager.AppSettings["LabLocation"].ToString();
            objLab.BBankReqDetailId = ReqDtlId;
            Dt = objLab.BBank_GetRequestswithoutBGroup();
            if (Dt != null && Dt.Rows.Count > 0)
            {
                LblIpNo.Text = Dt.Rows[0]["InpatientId"].ToString();
                LblHospNo.Text = Dt.Rows[0]["HospNo"].ToString();
                LblSrvc.Text = Dt.Rows[0]["servicename"].ToString();
                LblQty.Text = Dt.Rows[0]["Qty"].ToString();
                LblReqOn.Text = Dt.Rows[0]["RequiredOn"].ToString();
                LblComponent.Text = Dt.Rows[0]["ComponentType"].ToString();
                LblRType.Text = Dt.Rows[0]["ReqType"].ToString();
                LblPName.Text = Dt.Rows[0]["PName"].ToString();
                HdnReqDtlId.Value = Dt.Rows[0]["ReqDtlId"].ToString();
                LblPVRId.Text = Dt.Rows[0]["VisitNo"].ToString();
                Page.ClientScript.RegisterStartupScript(this.GetType(), "alert", "ShowDiv();", true);
            }
        }
        catch (System.Exception ex)
        {
            lblMessage.Text = ex.Message.ToString();
        }

        
    }
    protected void btnUpdate_Click(object sender, EventArgs e)
    {
        Int64 retval = 0;
        try
        {
           objLab.Location = ConfigurationManager.AppSettings["LabLocation"].ToString();
           objLab.BBankReqDetailId = Convert.ToInt64(HdnReqDtlId.Value);
           objLab.BGroupId = Convert.ToInt32(DrpBloodGroups.SelectedValue);
           objLab.UserId = Session["UserId"].ToString();
           retval= objLab.BBank_UpdateRequestwithBGroup();
           if (retval > 0)
           {
               lblMessage.Text = "Blood Group updated ";
               FillGrid();
           }
           else
           {
               lblMessage.Text = "Error while updating Blood Group";
           }

        }
        catch (System.Exception ex)
        {
            lblMessage.Text = ex.Message.ToString();
        }
    }
    private void FillBGroups()
    {
        DataTable Dt=new DataTable();
        objLab.Location = ConfigurationManager.AppSettings["LabLocation"].ToString();
        Dt = objLab.GetBloodGroups();
        DrpBloodGroups.DataSource = Dt;
        DrpBloodGroups.DataTextField = "Description";
        DrpBloodGroups.DataValueField = "Gid";
        DrpBloodGroups.DataBind();
        DrpBloodGroups.Items.Insert(0, new ListItem("Select", "0"));
    }
}