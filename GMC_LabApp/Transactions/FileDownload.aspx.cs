using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;
using GMCLab_BL;
using System.IO;
using System.Net;
using System.Configuration;

public partial class Transactions_FileDownload : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        DataSet ds = new DataSet();
        try
        {
            Lab_BL objLab = new Lab_BL();
            objLab.ServiceId = 0;
            objLab.RequestId = 0;
            objLab.ImageId = Convert.ToInt32(Request.QueryString["Pkey"]);
            DataTable dt = objLab.GetAttachedFiles();
            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                string name = (string)row["FileName"];
                string contentType = (string)row["ContentType"];
                Byte[] data = (Byte[])row["Result"];
              objLab.CabriImageKey=Convert.ToInt32(row["CabriImageKey"]);
                string[] str = name.Split('.');
                string extn = "jpg";
                if (str.Length > 0)
                {
                    extn = str[str.Length - 1];
                }
                string pdfPath = ConfigurationManager.AppSettings["FtpIP"].ToString() + "/" + objLab.CabriImageKey + "." + extn;

                 FtpWebRequest request = (FtpWebRequest)FtpWebRequest.Create(new Uri(pdfPath));
                request.Method = WebRequestMethods.Ftp.DownloadFile;
                request.Credentials = new NetworkCredential(ConfigurationManager.AppSettings["FtpUser"].ToString(), ConfigurationManager.AppSettings["FtpPassword"].ToString());

                FtpWebResponse response = (FtpWebResponse)request.GetResponse();
                Stream stream = response.GetResponseStream();
                byte[] bytes = new byte[2048];
                int i = 0;
                MemoryStream mStream = new MemoryStream();
                do
                {
                    i = stream.Read(bytes, 0, bytes.Length);
                    mStream.Write(bytes, 0, i);
                } while (i != 0);

                Response.AddHeader("Content-type", contentType);
                Response.AddHeader("Content-Disposition", "attachment; filename=" + name);
                Response.BinaryWrite(mStream.GetBuffer());
                Response.Flush();
                Response.End();

            }
        }
        catch (System.Exception ex)
        {
        }
        finally
        {

        }
    }

    
}