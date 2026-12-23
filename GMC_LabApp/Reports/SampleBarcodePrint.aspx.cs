using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using GMCLab_BL;
using System.Data;

public partial class Reports_SampleBarcodePrint : System.Web.UI.Page
{
    private short PType;
    private long Labid;
  
    protected void Page_Load(object sender, EventArgs e)
    {
        Labid = Convert.ToInt64(Request["lid"]);
        PType = Convert.ToInt16(Request["PType"]);
       
        BindSampleBarcode();
    }

    private void BindSampleBarcode()
    {
       
       Lab_BL ObjLab =new Lab_BL();
        ObjLab.PatientType=PType;
        ObjLab.LabId=Labid;
       
        DataTable Dt = ObjLab.LN_GetLabRequestBarcode();

        if (Dt != null && Dt.Rows.Count > 0)
        {
            DataRow Dr = Dt.Rows[0];
            lblHospNo.Text = Dr["PatInit"].ToString();
            lblMobNo.Text = Dr["hospno"].ToString() + "-" + Dr["DOB"].ToString() + "-" + Dr["Gender"].ToString();
            myBarCode.ImageUrl = "~/GenerateBarcodeImage.aspx?d=" + Dr["Barcode"].ToString() + "&h=50&w=160&bc=&fc=&t=Code 128&il=True&if=GIF&align=c ";
        }

       

    }
}