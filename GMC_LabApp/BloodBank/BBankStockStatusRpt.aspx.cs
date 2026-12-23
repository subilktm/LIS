using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using GMCLab_BL;
using System.Configuration;
public partial class BloodBank_BBankStockStatusRpt : System.Web.UI.Page
{
    Lab_BL objLab = new Lab_BL();
    Common_BL objComm = new Common_BL();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserId"] == null)
        {
            Response.Redirect("../Login.aspx");
        }
        objComm.UserId = Session["UserId"].ToString();
        objComm.FileName = "BloodBank/BBankStockStatusRpt.aspx";
        if (!objComm.CheckUserRights())
        {
            Response.Redirect("../Exception.aspx?msgid=2");
        }
        if (!IsPostBack)
        {
            FillBBankServices();
        }
    }
    private void FillReportDetails()
    {
        DataTable Dt = new DataTable();
        DataView dv;
         DataTable FilteredDt;
         GrdStore.DataSource = null;
         GrdStore.DataBind();
        try
        {
            objLab.ServiceId = Convert.ToInt32(ddl_BBankSeevices.SelectedValue);
           Dt= objLab.BBank_GetStockStatus();

           if (Dt != null && Dt.Rows.Count > 0)
           {
                dv= Dt.DefaultView;
               dv.RowFilter = "Flag=1 ";
               FilteredDt = dv.ToTable();
               GrdStore.DataSource = FilteredDt;
               GrdStore.DataBind();
               LblStore.Visible = true;

               dv = Dt.DefaultView;
               dv.RowFilter = "Flag=2 ";
               FilteredDt = dv.ToTable();
               GrdIssue.DataSource = FilteredDt;
               GrdIssue.DataBind();
               LblIssue.Visible = true;

                dv = Dt.DefaultView;
               dv.RowFilter = "Flag=3 ";
               FilteredDt = dv.ToTable();
               GrdArrange.DataSource = FilteredDt;
               GrdArrange.DataBind();
               LblArrange.Visible = true;

               dv = Dt.DefaultView;
               dv.RowFilter = "Flag=4 ";
               FilteredDt = dv.ToTable();
               if (Convert.ToInt32(ddl_BBankSeevices.SelectedValue) == 440 || Convert.ToInt32(ddl_BBankSeevices.SelectedValue) == 1537)
               {
                   GrdCrossMatch.DataSource = FilteredDt;
                   GrdCrossMatch.DataBind();
                   LblCross.Visible = true;
               }

               dv = Dt.DefaultView;
               dv.RowFilter = "Flag=5 ";
               FilteredDt = dv.ToTable();
               GrdExpiry.DataSource = FilteredDt;
               GrdExpiry.DataBind();
               LblExpiry.Visible = true;
           }
           
        }
        catch (System.Exception ex)
        {
            lblmsg.Text = ex.Message.ToString();
        }
    }
    private void FillBBankServices()
    {
        DataTable Dt=new DataTable();
        Dt = objLab.BBANK_SERVICEDISPLAY();
        ddl_BBankSeevices.DataSource = Dt;
        ddl_BBankSeevices.DataTextField = "servicename";
        ddl_BBankSeevices.DataValueField = "serviceid";
        ddl_BBankSeevices.DataBind();
        ddl_BBankSeevices.Items.Insert(0, new ListItem("All", "0"));
        ddl_BBankSeevices.SelectedValue = "0";
     
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        FillReportDetails();
    }
    protected void GrdStore_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {
            GridView HeaderGrid = (GridView)sender;
            GridViewRow HeaderGridRow = new GridViewRow(0, 0, DataControlRowType.Header, DataControlRowState.Insert);  //creating new Header Type 
            TableCell HeaderCell = new TableCell(); //creating HeaderCell
            HeaderCell.Text = "A";
            HeaderCell.Font.Bold = true;
            HeaderCell.HorizontalAlign = HorizontalAlign.Center;
            HeaderCell.ColumnSpan = 2;
            HeaderGridRow.Cells.Add(HeaderCell);

            HeaderCell = new TableCell();
            HeaderCell.Text = "B";
            HeaderCell.Font.Bold = true;
            HeaderCell.HorizontalAlign = HorizontalAlign.Center;
            HeaderCell.ColumnSpan = 2;
            HeaderGridRow.Cells.Add(HeaderCell);

            HeaderCell = new TableCell();
            HeaderCell.Text = "AB";
            HeaderCell.Font.Bold = true;
            HeaderCell.HorizontalAlign = HorizontalAlign.Center;
            HeaderCell.ColumnSpan = 2;
            HeaderGridRow.Cells.Add(HeaderCell);

            HeaderCell = new TableCell();
            HeaderCell.Text = "O";
            HeaderCell.Font.Bold = true;
            HeaderCell.HorizontalAlign = HorizontalAlign.Center;
            HeaderCell.ColumnSpan = 2;
            HeaderGridRow.Cells.Add(HeaderCell);

            GrdStore.Controls[0].Controls.AddAt(0, HeaderGridRow);
        }
        //if (e.Row.RowType == DataControlRowType.DataRow)
        //{
        //    //if(((HiddenField)e.Row.FindControl("hdnRHType")).Value=="0")
        //    //    ((Label)e.Row.FindControl("LblRHType")).Text="RH+";
        //    //else
        //    //    ((Label)e.Row.FindControl("LblRHType")).Text = "RH-";
        //}
    }
    protected void GrdIssue_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {
            GridView HeaderGrid = (GridView)sender;
            GridViewRow HeaderGridRow = new GridViewRow(0, 0, DataControlRowType.Header, DataControlRowState.Insert);  //creating new Header Type 
            TableCell HeaderCell = new TableCell(); //creating HeaderCell
            HeaderCell.Text = "A";
            HeaderCell.Font.Bold = true;
            HeaderCell.HorizontalAlign = HorizontalAlign.Center;
            HeaderCell.ColumnSpan = 2;
            HeaderGridRow.Cells.Add(HeaderCell);

            HeaderCell = new TableCell();
            HeaderCell.Text = "B";
            HeaderCell.Font.Bold = true;
            HeaderCell.HorizontalAlign = HorizontalAlign.Center;
            HeaderCell.ColumnSpan = 2;
            HeaderGridRow.Cells.Add(HeaderCell);

            HeaderCell = new TableCell();
            HeaderCell.Text = "AB";
            HeaderCell.Font.Bold = true;
            HeaderCell.HorizontalAlign = HorizontalAlign.Center;
            HeaderCell.ColumnSpan = 2;
            HeaderGridRow.Cells.Add(HeaderCell);

            HeaderCell = new TableCell();
            HeaderCell.Text = "O";
            HeaderCell.Font.Bold = true;
            HeaderCell.HorizontalAlign = HorizontalAlign.Center;
            HeaderCell.ColumnSpan = 2;
            HeaderGridRow.Cells.Add(HeaderCell);

            GrdIssue.Controls[0].Controls.AddAt(0, HeaderGridRow);
        }


        //if (e.Row.RowType == DataControlRowType.DataRow)
        //{
        //    if (((HiddenField)e.Row.FindControl("hdnRHType")).Value == "0")
        //        ((Label)e.Row.FindControl("LblRHType")).Text = "RH+";
        //    else
        //        ((Label)e.Row.FindControl("LblRHType")).Text = "RH-";
        //}
    }
    protected void GrdArrange_RowDataBound(object sender, GridViewRowEventArgs e)
    {

        if (e.Row.RowType == DataControlRowType.Header)
        {
            GridView HeaderGrid = (GridView)sender;
            GridViewRow HeaderGridRow = new GridViewRow(0, 0, DataControlRowType.Header, DataControlRowState.Insert);  //creating new Header Type 
            TableCell HeaderCell = new TableCell(); //creating HeaderCell
            HeaderCell.Text = "A";
            HeaderCell.Font.Bold = true;
            HeaderCell.HorizontalAlign = HorizontalAlign.Center;
            HeaderCell.ColumnSpan = 2;
            HeaderGridRow.Cells.Add(HeaderCell);

            HeaderCell = new TableCell();
            HeaderCell.Text = "B";
            HeaderCell.Font.Bold = true;
            HeaderCell.HorizontalAlign = HorizontalAlign.Center;
            HeaderCell.ColumnSpan = 2;
            HeaderGridRow.Cells.Add(HeaderCell);

            HeaderCell = new TableCell();
            HeaderCell.Text = "AB";
            HeaderCell.Font.Bold = true;
            HeaderCell.HorizontalAlign = HorizontalAlign.Center;
            HeaderCell.ColumnSpan = 2;
            HeaderGridRow.Cells.Add(HeaderCell);

            HeaderCell = new TableCell();
            HeaderCell.Text = "O";
            HeaderCell.Font.Bold = true;
            HeaderCell.HorizontalAlign = HorizontalAlign.Center;
            HeaderCell.ColumnSpan = 2;
            HeaderGridRow.Cells.Add(HeaderCell);

            GrdArrange.Controls[0].Controls.AddAt(0, HeaderGridRow);
        }

        //if (e.Row.RowType == DataControlRowType.DataRow)
        //{
        //    if (((HiddenField)e.Row.FindControl("hdnRHType")).Value == "0")
        //        ((Label)e.Row.FindControl("LblRHType")).Text = "RH+";
        //    else
        //        ((Label)e.Row.FindControl("LblRHType")).Text = "RH-";
        //}
    }
    protected void GrdCrossMatch_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {
            GridView HeaderGrid = (GridView)sender;
            GridViewRow HeaderGridRow = new GridViewRow(0, 0, DataControlRowType.Header, DataControlRowState.Insert);  //creating new Header Type 
            TableCell HeaderCell = new TableCell(); //creating HeaderCell
            HeaderCell.Text = "A";
            HeaderCell.Font.Bold = true;
            HeaderCell.HorizontalAlign = HorizontalAlign.Center;
            HeaderCell.ColumnSpan = 2;
            HeaderGridRow.Cells.Add(HeaderCell);

            HeaderCell = new TableCell();
            HeaderCell.Text = "B";
            HeaderCell.Font.Bold = true;
            HeaderCell.HorizontalAlign = HorizontalAlign.Center;
            HeaderCell.ColumnSpan = 2;
            HeaderGridRow.Cells.Add(HeaderCell);

            HeaderCell = new TableCell();
            HeaderCell.Text = "AB";
            HeaderCell.Font.Bold = true;
            HeaderCell.HorizontalAlign = HorizontalAlign.Center;
            HeaderCell.ColumnSpan = 2;
            HeaderGridRow.Cells.Add(HeaderCell);

            HeaderCell = new TableCell();
            HeaderCell.Text = "O";
            HeaderCell.Font.Bold = true;
            HeaderCell.HorizontalAlign = HorizontalAlign.Center;
            HeaderCell.ColumnSpan = 2;
            HeaderGridRow.Cells.Add(HeaderCell);

            GrdCrossMatch.Controls[0].Controls.AddAt(0, HeaderGridRow);
        }

        //if (e.Row.RowType == DataControlRowType.DataRow)
        //{
        //    if (((HiddenField)e.Row.FindControl("hdnRHType")).Value == "0")
        //        ((Label)e.Row.FindControl("LblRHType")).Text = "RH+";
        //    else
        //        ((Label)e.Row.FindControl("LblRHType")).Text = "RH-";
        //}
    }
    protected void GrdExpiry_RowDataBound(object sender, GridViewRowEventArgs e)
    {

        if (e.Row.RowType == DataControlRowType.Header)
        {
            GridView HeaderGrid = (GridView)sender;
            GridViewRow HeaderGridRow = new GridViewRow(0, 0, DataControlRowType.Header, DataControlRowState.Insert);  //creating new Header Type 
            TableCell HeaderCell = new TableCell(); //creating HeaderCell
            HeaderCell.Text = "A";
            HeaderCell.Font.Bold = true;
            HeaderCell.HorizontalAlign = HorizontalAlign.Center;
            HeaderCell.ColumnSpan = 2;
            HeaderGridRow.Cells.Add(HeaderCell);

            HeaderCell = new TableCell();
            HeaderCell.Text = "B";
            HeaderCell.Font.Bold = true;
            HeaderCell.HorizontalAlign = HorizontalAlign.Center;
            HeaderCell.ColumnSpan = 2;
            HeaderGridRow.Cells.Add(HeaderCell);

            HeaderCell = new TableCell();
            HeaderCell.Text = "AB";
            HeaderCell.Font.Bold = true;
            HeaderCell.HorizontalAlign = HorizontalAlign.Center;
            HeaderCell.ColumnSpan = 2;
            HeaderGridRow.Cells.Add(HeaderCell);

            HeaderCell = new TableCell();
            HeaderCell.Text = "O";
            HeaderCell.Font.Bold = true;
            HeaderCell.HorizontalAlign = HorizontalAlign.Center;
            HeaderCell.ColumnSpan = 2;
            HeaderGridRow.Cells.Add(HeaderCell);

            GrdExpiry.Controls[0].Controls.AddAt(0, HeaderGridRow);
        }
        //if (e.Row.RowType == DataControlRowType.DataRow)
        //{
        //    if (((HiddenField)e.Row.FindControl("hdnRHType")).Value == "0")
        //        ((Label)e.Row.FindControl("LblRHType")).Text = "RH+";
        //    else
        //        ((Label)e.Row.FindControl("LblRHType")).Text = "RH-";
        //}
    }
}