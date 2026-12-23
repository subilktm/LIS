using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Data;
using GMCLab_BL;
using System.Configuration;

public partial class Transactions_RackAllocation : System.Web.UI.Page
{
    Lab_BL objLab = new Lab_BL(ConfigurationManager.ConnectionStrings["ConnString"].ToString());
    Common_BL objCommon = new Common_BL();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Request["msg"] != null)
            {
                //lblMessage.Text = Request["msg"].ToString();
            }
            RackDisplay(); 
        }
    }
    private void RackDisplay()
    {
        DataTable Dt = new DataTable();
        objLab.Flag = 0;
        Dt = (DataTable)objLab.LN_LabRackSlotDetails();
        if (Dt.Rows.Count > 0)
        {
            ddl_RackName.DataTextField = "LabRack";
            ddl_RackName.DataValueField = "LabRack";
            ddl_RackName.DataSource = Dt;
            ddl_RackName.DataBind();
        }
        else
        {
            ddl_RackName.DataSource = null;
            ddl_RackName.DataBind();
        }
        ddl_RackName.Items.Insert(0, "Select");
        ddl_RackName.Items[0].Value = "0";
    }

    private DataTable RackSlotDisplay()
    {
        DataTable DtNew = new DataTable();
        int index = 0, Slot = 0, column = 1;
        DataTable Dt = new DataTable();
        objLab.Flag = 1;
        objLab.SlotId = 0;
        objLab.Slot = ddl_RackName.SelectedValue;
        objLab.BarCode = "";
        objLab.SavedBy = "";
        Dt = (DataTable)objLab.LN_LabRackSlotDetails();
        if (Dt.Rows.Count > 0)
        {
            if (Dt.Rows.Count >= 10)
            {
                for (int i = 0; i < 10; i++)
                {
                    DtNew.Columns.Add();
                }
            }
            else
            {
                for (int i = 0; i < Dt.Rows.Count; i++)
                {
                    DtNew.Columns.Add();
                }
            }
            column = (Dt.Rows.Count / 10)+1;

            for (int i = 0; i < column; i++)
            {
                DataRow DtNewRow = DtNew.NewRow();
                for (int j = 0; j < 10; j++)
                {
                    if (index < Dt.Rows.Count)
                    {
                        DtNewRow[j] = Dt.Rows[index]["PK_LabRackSlotId"].ToString() + "," + Dt.Rows[index]["LabRackSlot"].ToString() + "," + Dt.Rows[index]["Barcode"].ToString();
                        index++;
                    }
                }
                DtNew.Rows.Add(DtNewRow);
            }
        }
        return DtNew;
    }

    protected void Repeater1_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        DataTable dt = RackSlotDisplay();

        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            Repeater columnRepeater = e.Item.FindControl("RptItem") as Repeater;
            var row = e.Item.DataItem as System.Data.DataRowView;
            columnRepeater.DataSource = row.Row.ItemArray;
            columnRepeater.DataBind();
        }
    }

    protected void Repeater1_ItemCreated(object sender,
             System.Web.UI.WebControls.RepeaterItemEventArgs e)
    {
        Repeater columnRepeater = ((Repeater)e.Item.FindControl("RptItem"));
        columnRepeater.ItemDataBound += new RepeaterItemEventHandler(this.Item1_ItemDataBound);
        //columnRepeater.ItemCreated += new RepeaterItemEventHandler(this.Item1_ItemCreated);
    }

    protected void Item1_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            HiddenField hdnfdItem = e.Item.FindControl("hdnfdItem") as HiddenField;
            HiddenField hdnfdStatus = e.Item.FindControl("hdnfdStatus") as HiddenField;
            HiddenField hdnfdLabRackSlotId = e.Item.FindControl("hdnfdLabRackSlotId") as HiddenField;
            HiddenField hdnfdLabRackSlot = e.Item.FindControl("hdnfdLabRackSlot") as HiddenField;
            HiddenField hdnfdBarCode = e.Item.FindControl("hdnfdBarCode") as HiddenField;
            TextBox txtBarCode = e.Item.FindControl("txtBarCode") as TextBox;
            if (hdnfdItem.Value != "" && hdnfdItem.Value != "System.Data.DataRowView")
            {
                string[] ItemValue = hdnfdItem.Value.Split(',');
                hdnfdLabRackSlotId.Value = ItemValue[0].ToString();
                txtBarCode.ToolTip = ItemValue[1].ToString();
                hdnfdLabRackSlot.Value = ItemValue[1].ToString();
                hdnfdStatus.Value = "0";
                if (ItemValue[2].ToString() != "0")
                {
                    txtBarCode.Visible = true;
                    txtBarCode.Text = ItemValue[2].ToString();
                    hdnfdBarCode.Value = ItemValue[2].ToString();
                    hdnfdStatus.Value = "1";
                }
            }
            else
            {
                txtBarCode.Visible = false;
            }
        }
    }

    //protected void txtBarCode_OnTextChanged(object sender, EventArgs e)
    //{
    //    TextBox textBox = sender as TextBox;
        
    //    RepeaterItem currentRepeaterItem = (RepeaterItem)(textBox.NamingContainer);
    //    int currentRepeaterItemIndex = currentRepeaterItem.ItemIndex;


    //}

    protected void ddl_RackName_SelectedIndexChanged(object sender, EventArgs e)
    {
        DataTable dt = RackSlotDisplay();
        if (dt.Rows.Count > 0)
        {
            RptParent.DataSource = dt;
            RptParent.DataBind();
            btnRackSave.Visible = true;
            btnRackClear.Visible = true;
        }
        else
        {
            RptParent.DataSource = null;
            RptParent.DataBind();
            btnRackSave.Visible = false;
            btnRackClear.Visible = false;
        }
        if (ddl_RackName.SelectedValue == "0")
            tblRakSave.Visible = false;
        else
            tblRakSave.Visible = true;
    }

    protected void btnRackSave_Click(object sender, EventArgs e)
    {
        foreach (RepeaterItem grparent in RptParent.Items)
        {
            Repeater RptItem = (Repeater)grparent.FindControl("RptItem");
            foreach (RepeaterItem grchild in RptItem.Items)
            {
                TextBox txtBarCode = (TextBox)grchild.FindControl("txtBarCode");
                HiddenField hdnfdBarCode = (HiddenField)grchild.FindControl("hdnfdBarCode");
                HiddenField hdnfdLabRackSlotId = (HiddenField)grchild.FindControl("hdnfdLabRackSlotId");
                HiddenField hdnfdLabRackSlot = (HiddenField)grchild.FindControl("hdnfdLabRackSlot");
                if (txtBarCode.Visible == true)
                {
                    Int16 flag = 0;

                    if (hdnfdBarCode.Value != "")
                    { flag = 5; }
                    else
                    {
                        if (txtBarCode.Text != "")
                        {
                            flag = 3;
                        }
                        else
                        {
                            flag = 0;
                        }
                    }
                    if(flag != 0){
                    objLab.Flag = flag;
                    objLab.SlotId = 0;
                    objLab.Slot = ddl_RackName.SelectedValue;
                    objLab.BarCode = txtBarCode.Text;
                    objLab.SavedBy = Session["UserId"].ToString();
                    objLab.LabRackSlotId = Convert.ToInt64(hdnfdLabRackSlotId.Value);
                    DataTable Dt = (DataTable)objLab.LN_LabRackSlotDetails();
                    if (Convert.ToInt64(Dt.Rows[0][0]) > 0)
                    {
                        lblMessage.Text = "Barcode placed successfully!!";
                    }
                    else
                    {
                        if (Convert.ToInt64(Dt.Rows[0][0]) < 0)
                        {
                            lblMessage.Text = "Barcode already placed!!";
                            break;
                        }
                    }
                }
            }
        }}
        DataTable dt = RackSlotDisplay();
        RptParent.DataSource = dt;
        RptParent.DataBind();
    }
    
    protected void btnRackClear_Click(object sender, EventArgs e)
    {
        objLab.Flag = 4;
        objLab.SlotId = 0;
        objLab.Slot = ddl_RackName.SelectedValue;
        objLab.BarCode = "";
        objLab.SavedBy = Session["UserId"].ToString();
        objLab.LabRackSlotId = 0;
        DataTable Dt = (DataTable)objLab.LN_LabRackSlotDetails();
        DataTable dt = RackSlotDisplay();
        RptParent.DataSource = dt;
        RptParent.DataBind();
        lblMessage.Text = "";
    }
}