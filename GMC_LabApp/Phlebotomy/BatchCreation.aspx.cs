using System;
using System.Data;
using System.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;
//using MIS;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Web.UI.HtmlControls;

public partial class BatchCreation : System.Web.UI.Page
{
    string constr = ConfigurationManager.ConnectionStrings["ConnString"].ToString();

    protected void Page_Load(object sender, EventArgs e)
    {
        CheckSessionExpiry();

        if (!IsPostBack)
        {
            //CommonCls _comm = new CommonCls(constr);
            //string strFileName = "Phlebotomy/BatchCreation.aspx";
            //int intcheck = _comm.UserRights_Check(Session["UserId"].ToString(), strFileName);
            //if (intcheck == 0)
            //{
            //    StringBuilder sb = new StringBuilder();
            //    sb.Append("alert('You Dont Have the Permission to View this Page!');window.close();");
            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "CloseWindowScript", sb.ToString(), true);
            //    return;
            //}
            LoadGrid();
            LoadBatchList();
        }
    }

    void CheckSessionExpiry()
    {
        if (Session["UserId"] == null) Response.Redirect("~/Login.aspx");
    }
    private void LoadGrid()
    {
        string ip = Request.ServerVariables["REMOTE_ADDR"];

        PhlebotomyCls obj = new PhlebotomyCls(constr);

        DataTable dt = obj.GET_Batchdetails(ip);
        foreach (DataRow row in dt.Rows)
        {
            if (row["Sampletype"] != DBNull.Value)
            {
                string distinctSampleTypes = string.Join(", ",
                    row["Sampletype"].ToString()
                        .Split(',')
                        .Select(x => x.Trim())
                        .Where(x => !string.IsNullOrWhiteSpace(x))
                        .GroupBy(x => x.Replace(" ", "").ToLower())
                        .Select(g => g.First().Trim()));

                row["Sampletype"] = distinctSampleTypes;
            }
        }
        gvBatch.DataSource = dt;
        gvBatch.DataBind();
    }

    protected void gvBatch_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gvBatch.PageIndex = e.NewPageIndex;
        LoadGrid();
    }

    protected void gvBatch_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            //int rowIndex = e.Row.RowIndex;
            //int pageIndex = gvBatch.PageIndex;
            //int pageSize = gvBatch.PageSize;

            //int serialNumber = (pageIndex * pageSize) + rowIndex + 1;

            //Label lblSno = (Label)e.Row.FindControl("lblSno");
            //if (lblSno != null)
            //{
            //    lblSno.Text = serialNumber.ToString();
            //}

            HtmlImage imgNhi = (HtmlImage)e.Row.FindControl("imgnhiview");
            HtmlImage imgHospVip = (HtmlImage)e.Row.FindControl("imgishospvipview");

            object objNhi = DataBinder.Eval(e.Row.DataItem, "IsNHI");
            object objHospVip = DataBinder.Eval(e.Row.DataItem, "IsHospVIP");

            string isNhi = objNhi == null || objNhi == DBNull.Value
                ? ""
                : objNhi.ToString();

            string isHospVip = objHospVip == null || objHospVip == DBNull.Value
                ? ""
                : objHospVip.ToString();

            // NHI
            if (isNhi == "1" )
            {
                imgNhi.Src = ResolveUrl("~/images/NHII.png");
                imgNhi.Visible = true;
            }
            else
            {
                imgNhi.Visible = false;
            }

            // HospVIP
            if (isHospVip == "1" )
            {
                imgHospVip.Src = ResolveUrl("~/images/HospVIP.png");
                imgHospVip.Visible = true;
            }
            else
            {
                imgHospVip.Visible = false;
            }


            int OPToIPMergeStatus = Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "IsTransferedfromOP"));
            if (OPToIPMergeStatus == 1)
            {
                e.Row.Attributes["style"] = "background-color:LightPink !important;";
                //e.Row.BackColor = System.Drawing.Color.LightPink;
            }
        }
    }

    protected void btnCreateBatch_Click(object sender, EventArgs e)
    {
        List<string> selectedIds = new List<string>();
        List<string> selectedLocations = new List<string>();
        bool isSelected = false;

        foreach (GridViewRow row in gvBatch.Rows)
        {
            CheckBox chk = (CheckBox)row.FindControl("chkConfirm");

            if (chk != null && chk.Checked)
            {
                isSelected = true;

            }
        }

        if (!isSelected)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(),
                "msg", "alert('Please select atleast one record');", true);
            return;
        }

        foreach (GridViewRow row in gvBatch.Rows)
        {
            CheckBox chk = (CheckBox)row.FindControl("chkConfirm");

            if (chk != null && chk.Checked)
            {
                //string pvrid = gvBatch.DataKeys[row.RowIndex]["Pvrid"].ToString();
                object locObj = gvBatch.DataKeys[row.RowIndex]["Labcode"];
                string locationId = (locObj == DBNull.Value || locObj == null)
                    ? ""
                    : locObj.ToString();

                string barcode = gvBatch.DataKeys[row.RowIndex]["Barcode"].ToString();
                selectedIds.Add(barcode);
                //selectedIds.Add(pvrid);
                selectedLocations.Add(locationId);
            }
        }

        if (selectedIds.Count > 0)
        {
            string ids = string.Join(",", selectedIds);

            string validLocation = "";

            foreach (string loc in selectedLocations)
            {
                if (loc != null && loc.Trim() != "")
                {
                    validLocation = loc;
                    break;
                }
            }

            string username = Session["UserId"].ToString();

            PhlebotomyCls obj = new PhlebotomyCls(constr);
            string locationname = validLocation;
          

            string batchNo = obj.CREATE_Batch(ids, locationname, username);

            ScriptManager.RegisterStartupScript(this, this.GetType(),
               "msg", "alert('Batch Created: " + batchNo + "');", true);

            LoadBatchList();
            LoadGrid();

        }
    }


   

    protected void lnkPrint_Click(object sender, EventArgs e)
    {
        LinkButton lnk = (LinkButton)sender;

        string batchNo = lnk.CommandArgument;


        DataTable batchdet = new DataTable();
        batchdet.Columns.Add("batchNo", typeof(string));

        DataRow dr = batchdet.NewRow();
        dr["batchNo"] = batchNo;
        batchdet.Rows.Add(dr);


        dlBarcode.DataSource = batchdet;

        dlBarcode.DataBind();
        ModalPopupExtender1.Show();

       
    }

    protected void lnkSendToLab_Click(object sender, EventArgs e)
    {
        LinkButton lnk = (LinkButton)sender;

        string batchNo = lnk.CommandArgument;
        string username = Session["UserId"].ToString();

        PhlebotomyCls obj = new PhlebotomyCls(constr);

        obj.SEND_Batch_ToLab(batchNo, username);

        ScriptManager.RegisterStartupScript(this, this.GetType(),
            "msg", "alert('Batch sent to lab successfully');", true);

        LoadBatchList(); 
    }
    private void LoadBatchList()
    {
        string ip = Request.ServerVariables["REMOTE_ADDR"];


        PhlebotomyCls obj = new PhlebotomyCls(constr);

        DataTable dt = obj.GET_BatchList(ip);


        gvBatchList.DataSource = dt;
        gvBatchList.DataBind();
    }
    protected void btnRefresh_Click(object sender, EventArgs e)
    {
        LoadGrid();
        LoadBatchList();
    }
}