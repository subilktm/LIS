using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using GMCLab_BL;
using System.Web.Services;
using System.Configuration;
using System.Data;
using System.Web.Script.Serialization;

public partial class Index : System.Web.UI.Page
{

    #region Pending For Approval Class
    private class PendingStatus
    {
        public Int16 CancelCount { get; set; }
        public Int16 IntimateCount { get; set; }


    }
    #endregion
    [WebMethod]
    public static string GetApprovalCount()
    {
        PendingStatus obj = new PendingStatus();
        Lab_BL objLab = new Lab_BL(ConfigurationManager.ConnectionStrings["ConnString"].ToString());
        objLab.Location = ConfigurationManager.AppSettings["LabLocation"].ToString();
        List<PendingStatus> PendingStatusList = new List<PendingStatus>();

        obj.CancelCount = 0;
        obj.IntimateCount = 0;
        DataTable Dt = objLab.GetIntimationStatus();

        foreach (DataRow dr in Dt.Rows)
        {
            if (dr["CountType"].ToString() == "Cancel")
                obj.CancelCount = Convert.ToInt16(dr["ConfirmCount"].ToString());
            else
                obj.IntimateCount = Convert.ToInt16(dr["ConfirmCount"].ToString());

        }

        PendingStatusList.Add(obj);
        JavaScriptSerializer jscript = new JavaScriptSerializer();

        return jscript.Serialize(PendingStatusList);
    }
    protected void Page_Load(object sender, EventArgs e)
    {

    }
}
