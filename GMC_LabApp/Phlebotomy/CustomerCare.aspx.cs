using System;
using System.Data;
using System.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;
//using MIS;
using System.Text;

public partial class CustomerCare : System.Web.UI.Page
{
    string constr = ConfigurationManager.ConnectionStrings["ConnString"].ToString();

    protected void Page_Load(object sender, EventArgs e)
    {
        CheckSessionExpiry();
        if (!IsPostBack)
        {
           // CommonCls _comm = new CommonCls(constr);
            //string strFileName = "Phlebotomy/CustomerCare.aspx";
            //int intcheck = _comm.UserRights_Check(Session["UserId"].ToString(), strFileName);
            //if (intcheck == 0)
            //{
            //    StringBuilder sb = new StringBuilder();
            //    sb.Append("alert('You Dont Have the Permission to View this Page!');window.close();");
            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "CloseWindowScript", sb.ToString(), true);
            //    return;
            //}
            txtFromDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
        }
    }

    void CheckSessionExpiry()
    {
        if (Session["UserId"] == null) Response.Redirect("~/Login.aspx");
    }
    protected void btnFilter_Click(object sender, EventArgs e)
    {
        LoadGrid();
    }

    private void LoadGrid()
    {
        PhlebotomyCls obj = new PhlebotomyCls(constr);

        string date = txtFromDate.Text;

        DataTable dt = obj.SP_CustomerCare_FollowUpDetails(date);

        gvData.DataSource = dt;
        gvData.DataBind();

        pnlRemarks.Visible = false;

        //if (dt.Rows.Count == 0)
        //{
        //    dt.Rows.Add(dt.NewRow());
        //    gvData.DataSource = dt;
        //    gvData.DataBind();

        //    gvData.Rows[0].Cells.Clear();
        //    gvData.Rows[0].Cells.Add(new TableCell());
        //    gvData.Rows[0].Cells[0].ColumnSpan = gvData.Columns.Count;
        //    gvData.Rows[0].Cells[0].Text = "No records found";
        //    gvData.Rows[0].Cells[0].HorizontalAlign = HorizontalAlign.Center;
        //}
    }

    
    protected void gvData_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            object objReject = DataBinder.Eval(e.Row.DataItem, "Reasonid");
            string isRepeat = objReject == null ? "" : objReject.ToString();
            if (isRepeat == "3")
            {
                object objRejectReason = DataBinder.Eval(e.Row.DataItem, "RejectRemarksDetails");
            string Rejectreason = objRejectReason == null ? "" : objRejectReason.ToString();
                Label lblRejectedReason =
                (Label)e.Row.FindControl("lblRejectedReason");

                if (lblRejectedReason != null)
                {
                    lblRejectedReason.ToolTip = Rejectreason;
                }
            }
      
            Label r1 = (Label)e.Row.FindControl("lblR1");
            Label r2 = (Label)e.Row.FindControl("lblR2");
            Label r3 = (Label)e.Row.FindControl("lblR3");
            CheckBox chk = (CheckBox)e.Row.FindControl("chkSelect");

            object obj1 = DataBinder.Eval(e.Row.DataItem, "Reason1");
            object obj2 = DataBinder.Eval(e.Row.DataItem, "Reason2");
            object obj3 = DataBinder.Eval(e.Row.DataItem, "Reason3");

            string reason1 = obj1 == null ? "" : obj1.ToString();
            string reason2 = obj2 == null ? "" : obj2.ToString();
            string reason3 = obj3 == null ? "" : obj3.ToString();

            
            if (string.IsNullOrEmpty(reason1))
            {
                r1.Text = "NO";
                r1.CssClass = "no";
            }
            else
            {
                r1.Text = "YES";
                r1.ToolTip = reason1;
                r1.CssClass = "yes";
            }

           
            if (string.IsNullOrEmpty(reason2))
            {
                r2.Text = "NO";
                r2.CssClass = "no";
            }
            else
            {
                r2.Text = "YES";
                r2.ToolTip = reason2;
                r2.CssClass = "yes";
            }

           
            if (string.IsNullOrEmpty(reason3))
            {
                r3.Text = "NO";
                r3.CssClass = "no";
            }
            else
            {
                r3.Text = "YES";
                r3.ToolTip = reason3;
                r3.CssClass = "yes";
            }

            if (!string.IsNullOrEmpty(reason1) &&
    !string.IsNullOrEmpty(reason2) &&
    !string.IsNullOrEmpty(reason3))
            {
                chk.Enabled = false;
            }
            else
            {
                chk.Enabled = true;
            }
        }
    }

    protected void chkSelect_CheckedChanged(object sender, EventArgs e)
    {
       
        txtOtherRemark.Text = "";
        ddlReason.SelectedIndex = 0;
        trOther.Visible = false;
        CheckBox selectedChk = (CheckBox)sender;
        GridViewRow selectedRow = (GridViewRow)selectedChk.NamingContainer;

        foreach (GridViewRow row in gvData.Rows)
        {
            CheckBox chk = (CheckBox)row.FindControl("chkSelect");

            if (chk != null && chk != selectedChk)
            {
                chk.Checked = false; 
            }
        }

        ToggleRemarksPanel();
    }

    private void ToggleRemarksPanel()
    {
        bool isAnyChecked = false;

        foreach (GridViewRow row in gvData.Rows)
        {
            CheckBox chk = (CheckBox)row.FindControl("chkSelect");

            if (chk != null && chk.Checked)
            {
                isAnyChecked = true;
                break;
            }
        }

        pnlRemarks.Visible = isAnyChecked;
    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        //txtRemarks.Text = "";
        txtOtherRemark.Text = "";
        ddlReason.SelectedIndex = 0;
        trOther.Visible = false;
        //pnlRemarks.Visible = false; // optional (hide panel)


        //foreach (GridViewRow row in gvData.Rows)
        //{
        //    CheckBox chk = (CheckBox)row.FindControl("chkSelect");
        //    if (chk != null)
        //    {
        //        chk.Checked = false;
        //    }
        //}
    }

    protected void ddlReason_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlReason.SelectedValue == "3") 
        {
            trOther.Visible = true;
        }
        else
        {
            trOther.Visible = false;
            txtOtherRemark.Text = "";
        }
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        PhlebotomyCls obj = new PhlebotomyCls(constr);

        //string remarks = txtRemarks.Text.Trim();
        string otherremarks = txtOtherRemark.Text.Trim();
        int reasonType = Convert.ToInt32(ddlReason.SelectedValue);

        if (reasonType == 0)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(),
                "alert", "alert('Please select follow-up reason');", true);
            return;
        }


        //if (string.IsNullOrEmpty(remarks))
        //{
        //    ScriptManager.RegisterStartupScript(this, this.GetType(),
        //        "alert", "alert('Please enter remarks');", true);
        //    return;
        //}

        if (trOther.Visible == true && string.IsNullOrEmpty(otherremarks))
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(),
                "alert", "alert('Please enter Otherremarks');", true);
            return;
        }



        string savedBy = Session["UserId"].ToString();

        foreach (GridViewRow row in gvData.Rows)
        {
            CheckBox chk = (CheckBox)row.FindControl("chkSelect");

            if (chk != null && chk.Checked)
            {
                var isConverted = gvData.DataKeys[row.RowIndex]["IsServicesConvertedtoIP"];

                if (isConverted != null && Convert.ToInt32(isConverted) == 1)
                {
                    txtOtherRemark.Text = "";
                    ddlReason.SelectedIndex = 0;
                    trOther.Visible = false;
                    LoadGrid();
                    ScriptManager.RegisterStartupScript(this, this.GetType(),
               "alert", "alert('Selected record is already converted to IP.');", true);
                    return;
                 
                }
                int visitid = Convert.ToInt32(gvData.DataKeys[row.RowIndex]["visitid"]);
                int hospno = Convert.ToInt32(gvData.DataKeys[row.RowIndex]["hospno"]);
                int patientType = Convert.ToInt32(gvData.DataKeys[row.RowIndex]["Ptype"]);
                int labid = Convert.ToInt32(gvData.DataKeys[row.RowIndex]["labid"]);
                //int Pvrid = Convert.ToInt32(gvData.DataKeys[row.RowIndex]["Pvrid"]);
                string Pvrids = gvData.DataKeys[row.RowIndex]["Pvrid"].ToString();

                StringBuilder xml = new StringBuilder();
                xml.Append("<Pvrids>");

                foreach (string id in Pvrids.Split(','))
                {
                    xml.Append("<Pvrid>");
                    xml.Append(id.Trim());
                    xml.Append("</Pvrid>");
                }

                xml.Append("</Pvrids>");


                obj.SavePhlebotomyFollowUp(
                    hospno,
                    visitid,
                    patientType,
                    labid,
                    savedBy,
                    reasonType,
                    otherremarks,
                     xml.ToString()
                );

                break; 
            }
        }
        ScriptManager.RegisterStartupScript(this, this.GetType(),
            "alert", "alert('Saved successfully');", true);
        //txtRemarks.Text = "";
        txtOtherRemark.Text = "";
        ddlReason.SelectedIndex = 0;
        trOther.Visible = false;
        LoadGrid(); 
    }
}