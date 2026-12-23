using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Configuration;
using GMCLab_BL;
public partial class Masters_UserAccess : System.Web.UI.Page
{
    User_BL obj = new User_BL();
    Common_BL objComm = new Common_BL();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserId"] == null)
        {
            Response.Redirect("~/Login.aspx");
        }
        objComm.UserId = Session["UserId"].ToString();
        objComm.FileName = "Masters/UserAccess.aspx";
        if (!objComm.CheckUserRights())
        {
            Response.Redirect("~/Exception.aspx?msgid=2");
        }
        if (!IsPostBack)
        {
           
        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        obj.UserId = txtUsername.Text;
        rptUser.Visible = true;
        pnlFiles.Visible = false;
        if(txtUsername.Text != "")
        {
            rptUser.DataSource = obj.LN_GetUsers();
            rptUser.DataBind();
        }
        else
        {
            rptUser.DataSource = null;
            rptUser.DataBind();
        }
        
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        if (!SaveUserRights(rptMaster))
        {
            return;
        }
        if (!SaveUserRights(rptTransaction))
        {
            return;
        }
        if (!SaveUserRights(rptReport))
        {
            return;
        }
        if (!SaveUserRights(rptBloodBank))
        {
            return;
        }
        lblMessage.Text = "User Rights Saved Successfully..";
    }
    private bool SaveUserRights(Repeater rptContent)
    {
        foreach (RepeaterItem item in rptContent.Items)
        {
            obj.FileId = Convert.ToInt32(((HiddenField)item.FindControl("hdFileId")).Value);
            obj.UserId = hdUserId.Value;
            if (((CheckBox)item.FindControl("chkSelect")).Checked)
                obj.IsActive = true;
            else
                obj.IsActive = false;
            if (obj.LN_SaveUserRight())
            {
                continue;
            }
            else
            {
                lblMessage.Text = "Error occured while saving data..";
                return false;
            }
        }
        return true;
    }
    protected void rptUser_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        if (e.CommandName == "Select")
        {
            txtUsername.Text = e.CommandArgument.ToString();
            pnlFiles.Visible = true;
            rptUser.Visible = false;
            obj.UserId = txtUsername.Text;
            hdUserId.Value = obj.UserId;
            DataSet ds = obj.LN_UserFiles();
            rptMaster.DataSource = ds.Tables[0];
            rptMaster.DataBind();

            rptTransaction.DataSource = ds.Tables[1];
            rptTransaction.DataBind();

            rptReport.DataSource = ds.Tables[2];
            rptReport.DataBind();

            rptBloodBank.DataSource = ds.Tables[3];
            rptBloodBank.DataBind();
        }
    }

    protected void rptDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            if (Convert.ToInt16(DataBinder.Eval(e.Item.DataItem, "Available")) == 1)
            {
                ((CheckBox)e.Item.FindControl("chkSelect")).Checked = true;
            }
            else
            {
                ((CheckBox)e.Item.FindControl("chkSelect")).Checked = false;
            }
        }
    }
}