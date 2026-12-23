using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using GMCLab_BL;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using GMCLab_DL;
public partial class Login : System.Web.UI.Page
{
    Common_BL objCommon = new Common_BL();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            txtUN.Focus();
            Session["UserId"] = null;
            Session.Abandon();
            ReportHeading();
        }
    }
    protected void btnLogin_Click(object sender, EventArgs e)
    {
        objCommon.UserId = txtUN.Text.Trim();
        objCommon.Password = txtPWD.Text.Trim();
        int UserId = objCommon.CheckLogin();
        DataTable dt = objCommon.CheckLandingPage();
        string landingpage = "";
        if (dt.Rows.Count > 0)
        {
            if (dt.Rows[0]["landingpage"] != DBNull.Value)
            {
                landingpage = Convert.ToString(dt.Rows[0]["landingpage"]);
                if (landingpage != "" && UserId >0)
                {
                    Session["UserId"] = txtUN.Text.Trim();
                    Response.Redirect(landingpage);
                }
            }
        }
        if (UserId > 0)
        {
            Session["UserId"] = txtUN.Text.Trim();
            Response.Redirect("Index.aspx");
        }
        else if (UserId == -10)
        {/*
          * Modified on 25-06-2014
          * Jibna Navas
          * 
          * */
            Session["UserId"] = txtUN.Text.Trim();
            Response.Redirect("Transactions/ChangePasswordNew.aspx");
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Error", "alert('Wrong username or password');", true);
            txtUN.Focus();
        }
    }

    private void ReportHeading()
    {

        DataTable dtrpt = null;
         try
        {
         DataAccess obj= new DataAccess();
        SqlCommand sqlCmd = new SqlCommand();
        sqlCmd.CommandType = CommandType.StoredProcedure;
        sqlCmd.CommandText = "MIS_ReportHeadingSelect";

        sqlCmd.Parameters.AddWithValue("@PType", "LAB");


        dtrpt = obj.ExecuteDataTable(sqlCmd);
        }
        catch (System.Exception ex)
        {
           
        }

         if (dtrpt.Rows.Count > 0)
         {
             lblBranchName.Text = dtrpt.Rows[0]["branch"].ToString();
             lblBranch.Text = dtrpt.Rows[0]["branch"].ToString();
             lblPoBoxNo.Text = dtrpt.Rows[0]["poboxno"].ToString();
             lblPhoneNo.Text = dtrpt.Rows[0]["phoneno"].ToString();
             lblFax.Text = dtrpt.Rows[0]["fax"].ToString();
             //lblWeb.Text = "<a  target=_blank  href=" + dtrpt.Rows[0]["Website"].ToString() + "> " + dtrpt.Rows[0]["Website"].ToString() + " </a> "; //dtrpt.Rows[0]["Website"].ToString();
             lblWeb.Text = "<a  target=_blank  href=http://" + dtrpt.Rows[0]["Website"].ToString() + "/> " + dtrpt.Rows[0]["Website"].ToString() + " </a> "; //dtrpt.Rows[0]["Website"].ToString();
          
             lblEmail.Text = "<a href=mailto:" + dtrpt.Rows[0]["Email"].ToString() + "> " + dtrpt.Rows[0]["Email"].ToString() + " </a> ";
         }
         else
         {
         }
    }
}