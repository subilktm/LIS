using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using GMCLab_BL;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

public partial class Reports_ServiceRequestDetailsPrint : System.Web.UI.Page
{
    Lab_BL objLab = new Lab_BL();
    string constring = ConfigurationManager.ConnectionStrings["ConnString"].ToString();
    Common_BL objComm = new Common_BL();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserId"] == null)
        {
            ClientScript.RegisterStartupScript(this.GetType(), "close", "<script>window.close();</script>");
        }

        if (!IsPostBack)
        {
            fillDetails();
        }
    }

    private void fillDetails()
    {
        objLab.Barcode = Request["barcode"];
        DataSet ds = ServiceRequestDetails(objLab.Barcode);

        if (ds.Tables[0].Rows.Count > 0)
        {
            DataTable dt = ds.Tables[0];
            DataTable dt1 = ds.Tables[1];

            if (dt.Rows.Count > 0)
            {
                lblPname.Text = dt.Rows[0]["PatientName"].ToString();
                lblHospNo.Text = dt.Rows[0]["hospno"].ToString();
                lblVisitID.Text = dt.Rows[0]["VisitId"].ToString();
                lblVdate.Text = string.Format("{0:dd-MM-yyyy}", Convert.ToDateTime(dt.Rows[0]["VisitDate"].ToString()));
                lbldob.Text = string.Format("{0:dd-MM-yyyy}", Convert.ToDateTime(dt.Rows[0]["dob"].ToString()));
                lblBarcode.Text = Request["barcode"];
                lblVisitIDName.Text = dt.Rows[0]["VisitIdName"].ToString();
                lblVdateName.Text = dt.Rows[0]["VisitDateName"].ToString();

                if (dt.Rows[0]["dob"].ToString() != "")
                {
                    DateTime dtDob = Convert.ToDateTime(dt.Rows[0]["dob"]);
                    double dAgeDays = DateTime.Now.Subtract(dtDob).TotalDays;
                    double dAge = dAgeDays / 365;

                    if (dAge < 1)
                        objLab.Age = 0;
                    else
                        objLab.Age = Convert.ToInt32(dAge);
                }

                lblAge.Text = objLab.Age.ToString();
                lblDrSign.Text = "Dr." + dt.Rows[0]["DoctorName"].ToString();
                LblDr.Text = "Dr." + dt.Rows[0]["DoctorName"].ToString();

                gvSelected.DataSource = dt;
                gvSelected.DataBind();
            }

            if (dt1.Rows.Count > 0)
            {
                gvCodeByDoctors.DataSource = dt1;
                gvCodeByDoctors.DataBind();
            }

            if (ds.Tables.Count == 3)
            {
                dt = ds.Tables[2];
                if (dt != null && dt.Rows.Count > 0)
                {
                    lblChiefComp.Text = dt.Rows[0]["ChiefComplaints"].ToString();
                }
            }

            lblHeading.Visible = true;
            lblSubhead.Visible = true;
        }
        else
        {
            lblMsg.Text = "No data found";
            lblHeading.Visible = false;
            lblSubhead.Visible = false;
        }
    }

    public DataSet ServiceRequestDetails(string barcode)
    {
        DataSet ds = new DataSet();
        SqlConnection sqlCon = new SqlConnection(constring);

        try
        {
            sqlCon.Open();
            SqlCommand sqlCmd = new SqlCommand("", sqlCon);
            sqlCmd.CommandType = CommandType.StoredProcedure;
            sqlCmd.CommandText = "Lab_serviceRequestDetails";
            sqlCmd.Parameters.Add("@barcode", SqlDbType.VarChar, 15).Value = barcode;
            SqlDataAdapter da = new SqlDataAdapter(sqlCmd);
            da.Fill(ds);
            sqlCon.Close();
        }
        catch (System.Exception ex)
        {
        }
        return ds;
    }
}