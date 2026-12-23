using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using GMCLab_BL;
public partial class ChangePasswordNew : System.Web.UI.Page
{
    /* Created by muhammed thaha  on 07-Sep- 2013
     *  password change page     * 
     * */
    Common_BL objCommon = new Common_BL();
    protected void Page_Load(object sender, EventArgs e)
    {
      
        if (Session["Userid"] == null && lblUserId.Text == "")
        {

            ClientScript.RegisterStartupScript(this.GetType(), "alert", "<script>alert('Your Session Expires , please Login.');</script>");
            return;
        }
        else
        {
            if (Session["Userid"] != null)
            {
                lblUserId.Text = Session["Userid"].ToString();
                Session.Abandon();
            }
        }
        
        if (!IsPostBack)
        {

            if (Request.UrlReferrer != null)
            {

                string strurl = Request.UrlReferrer.ToString();
                Ref_logout.HRef = strurl;
            }
            objCommon.Flag  =1;
            objCommon.UserId = lblUserId.Text .Trim();
            DataTable Dt = objCommon.GetAdminUser();
           if (Dt.Rows.Count > 0)
           {
               TxtEmail_id.Text = Dt.Rows[0]["Email_Id"].ToString();
               if (Dt.Rows[0]["Empid"] == DBNull.Value || Dt.Rows[0]["Empid"].ToString()=="0")
                   TxtEmpCode.Text = "";
               else
                   TxtEmpCode.Text = Dt.Rows[0]["Empid"].ToString();
                   
           }
           else
           {
               ClientScript.RegisterStartupScript(this.GetType(), "alert", "<script>alert('This user is  not available');</script>");
           }
        }
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {

        objCommon.Password = txtOld.Text.Trim();
        objCommon.NewPassword = txtNew.Text.Trim();
        objCommon.UserId = lblUserId.Text.Trim();
        objCommon.EmailID = TxtEmail_id.Text.Trim();
        objCommon.EmpiID = TxtEmpCode.Text.Trim();
        int k = objCommon.Cryp_ChangePasswordWithMailID_EmpCode();
        if (k > 0)
        {
            lblAleret.Text = "Password changed sucessfully .Please Login with new Password";
            TxtEmpCode.Text = "";
            TxtEmail_id.Text = "";
        }
        else
        {
            lblAleret.Text = "Password not changed. Current Password is  Wrong";
        }

    }

    protected void Btn_clear_Click(object sender, EventArgs e)
    {
        txtOld.Text = "";
        txtNew.Text = "";
        TxtEmail_id.Text = "";
        txtConfirm.Text = "";
        TxtEmpCode.Text = "";
    }
}
