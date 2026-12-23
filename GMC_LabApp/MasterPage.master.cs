using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using GMCLab_BL;
using GMCLab_DL;
using System.Data.SqlClient;
using System.Configuration;

public partial class MasterPage : System.Web.UI.MasterPage
{
    Common_BL objCommon = new Common_BL();
    User_BL objUser = new User_BL();
    Lab_BL objLab = new Lab_BL(ConfigurationManager.ConnectionStrings["ConnString"].ToString());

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
            BindMenu();
            ReportHeading();
            objUser.UserId = Session["UserId"].ToString();
            lblWelcome.Text = objUser.LN_GetUserName();
        }
        BindApprovedCount();
        var context = HttpContext.Current;
       string  appPath = string.Format("{0}://{1}{2}{3}",
                                            context.Request.Url.Scheme,
                                         context.Request.Url.Host,
                                            context.Request.Url.Port == 80
                                                ? string.Empty
                                                : ":" + context.Request.Url.Port,
                                            context.Request.ApplicationPath);

       hdnAppPath.Value = appPath+"/";

       // hdnAppPath.Value = HttpContext.Current.Server.MapPath("~");
         int Isshowpopup = BindPopUp();
        if(Isshowpopup==0)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "blinker", "ShowMessage();", true);
            ScriptManager.RegisterStartupScript(this, this.GetType(), "blinker1", "NewShowMessage();", true);
        }
     

    }

    private void BindMenu()
    {
        objCommon.UserId = Session["UserID"].ToString();
        objCommon.UType = "LN";
        objCommon.Flag = 1;
        DataSet ds = objCommon.GetUserRights();
        ds.DataSetName = "Menus";
        ds.Tables[0].TableName = "Menu";
        DataRelation relation = new DataRelation("ParentChild", ds.Tables["Menu"].Columns["fileid"], ds.Tables["Menu"].Columns["Parentid"], false);
        relation.Nested = true;
        ds.Relations.Add(relation);
        Session["IP_Menus"] = ds;//added by bineesh on 17-07-2014
        if (ds != null)
        {
            if (ds.Tables[0].Rows.Count == 0)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('User Permissions are Not Set! Please Inform Administrator');", true);
            }
        }

        xmlDataSource.Data = ds.GetXml();
        xmlDataSource.DataBind();
        /*
        DataSet ds = null;
        if (Session["menu"] == null)
        {
            objCommon.Flag = 1;
            objCommon.UserId = Session["UserId"].ToString();
            objCommon.UType = "LN";
            DataTable dtData = objCommon.GetUserFiles();
            //DataSet ds = objCommon.GetUserRights();
            DataTable dt = new DataTable();
            dt.Columns.Add(new DataColumn("fileid", System.Type.GetType("System.Int32")));
            dt.Columns.Add("description");
            dt.Columns.Add("filename");
            dt.Columns.Add(new DataColumn("parentid", System.Type.GetType("System.Int32")));

            DataRow dr = dt.NewRow();
            dr["fileid"] = 1;
            dr["description"] = "Masters";
            dt.Rows.Add(dr);

            dr = dt.NewRow();
            dr["fileid"] = 2;
            dr["description"] = "Transactions";
            dt.Rows.Add(dr);

            dr = dt.NewRow();
            dr["fileid"] = 3;
            dr["description"] = "Reports";
            dt.Rows.Add(dr);

            dr = dt.NewRow();
            dr["fileid"] = 4;
            dr["description"] = "Blood Bank";
            dt.Rows.Add(dr);

            foreach (DataRow drn in dtData.Rows)
            {
                dr = dt.NewRow();
                dr["fileid"] = drn["fileid"];
                dr["description"] = drn["description"];
                dr["filename"] = drn["filename"];
                if (drn["screen"].ToString().Trim() == "M")
                {
                    dr["parentid"] = 1;
                }
                else if (drn["screen"].ToString().Trim() == "T")
                {
                    dr["parentid"] = 2;
                }
                else if (drn["screen"].ToString().Trim() == "R")
                {
                    dr["parentid"] = 3;
                }
                else
                {
                    dr["parentid"] = 4;
                }
                dt.Rows.Add(dr);
            }
            ds = new DataSet();
            ds.Tables.Add(dt);
            ds.DataSetName = "Menus";
            ds.Tables[0].TableName = "Menu";
            DataRelation relation = new DataRelation("ParentChild", ds.Tables["Menu"].Columns["FileID"], ds.Tables["Menu"].Columns["ParentID"], true);
            relation.Nested = true;
            ds.Relations.Add(relation);
            Session["menu"] = ds;
        }
        else
        {
            ds = (DataSet)Session["menu"];
        }
        xmlDataSource.Data = ds.GetXml();
        xmlDataSource.DataBind();
         * */
    }

    private void BindApprovedCount()
    {
        try
        {
            objLab.Flag = 1;
            objLab.LabId = 0;
            objLab.PatientType = 0;
            
            if (Session["AppCount"] == null || Session["AppCount"].ToString()=="0")
            {
                DataTable dt = objLab.LN_LabApprovedServiceDetails();
               // lnkbtnCount.Text = "Ins Approved Services [" + dt.Rows[0][0].ToString() + "]";

                Session["AppCount"] = dt.Rows[0][0].ToString();

                objLab.Flag = 3;
                dt = objLab.LN_LabRejectedServiceDetails();
                //lnkbtnPendingApprCount.Text = "Approval Pending Services [" + dt.Rows[0][0].ToString() + "]";

                Session["RejCount"] = dt.Rows[0][0].ToString();
            }
            hdnApprovedcount.Value = Session["AppCount"].ToString();
            hdnRejectedcount.Value = Session["RejCount"].ToString();
        }
        catch(System.Exception ex)
        {
        }

    }

    protected void lnkLogout_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/Login.aspx");
    }

    private void ReportHeading()
    {

        DataTable dtrpt = null;
        try
        {
            DataAccess obj = new DataAccess();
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
            //lblBranchName.Text = dtrpt.Rows[0]["branch"].ToString();
            lblBranch.Text = dtrpt.Rows[0]["branch"].ToString();
            lblPoBoxNo.Text = dtrpt.Rows[0]["poboxno"].ToString();
            lblPhoneNo.Text = dtrpt.Rows[0]["phoneno"].ToString();
            lblFax.Text = dtrpt.Rows[0]["fax"].ToString();
            // lblWeb.Text = "<a  target=_blank  href=http://" + dtrpt.Rows[0]["Website"].ToString() + "/> " + dtrpt.Rows[0]["Website"].ToString() + " </a> "; //dtrpt.Rows[0]["Website"].ToString();
            lblWeb.Text = "<a  target=_blank  href=http://" + dtrpt.Rows[0]["Website"].ToString() + "/> " + dtrpt.Rows[0]["Website"].ToString() + " </a> "; //dtrpt.Rows[0]["Website"].ToString();

            lblEmail.Text = "<a href=mailto:" + dtrpt.Rows[0]["Email"].ToString() + "> " + dtrpt.Rows[0]["Email"].ToString() + " </a> ";
        }
        else
        {
        }
    }

    protected void lnkbtnCount_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/Transactions/Sample_Processing.aspx");
    }

    protected void lnkbtnPendingApprCount_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/Transactions/InsuranceRejectedServices.aspx");
    }

    private int BindPopUp()
    {
            DataAccess obj = new DataAccess();
            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandType = CommandType.StoredProcedure;
            sqlCmd.CommandText = "Phlebotomy_Check_ShowPopUp";
            sqlCmd.Parameters.AddWithValue("@UserID", Session["UserID"].ToString());
            return Convert.ToInt16(obj.ExecuteScalar(sqlCmd));
    }

}
