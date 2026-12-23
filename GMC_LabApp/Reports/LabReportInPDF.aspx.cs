using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Net;
using System.IO;
using FtpLib;
using System.Configuration;

public partial class Reports_LabReportInPDF : System.Web.UI.Page
{

    private string Location;
    private long VisitID;
    private short PType;
    private int ServiceId;
    private int SubDeptId;
    
    private long RequestId;

    protected void Page_Load(object sender, EventArgs e)
    {

        try
        {

            VisitID = Convert.ToInt64(Request["Vid"]);
            PType = Convert.ToInt16(Request["PType"]);
            Location = ConfigurationManager.AppSettings["LabLocation"].ToString();
            ServiceId = Convert.ToInt32(Request["servid"]);
            SubDeptId = Convert.ToInt32(Request["subid"]);
            RequestId = Convert.ToInt64(Request["lid"]);
            string SourceFileName = "", FileName = "";
            if (Location == "AJM")
            {
                SourceFileName = "2";
            }
            else if (Location == "SHJ")
            {
                SourceFileName = "3";
            }
            SourceFileName = SourceFileName + PType.ToString();
            SourceFileName = SourceFileName + RequestId.ToString();
            SourceFileName = SourceFileName + "_";
            FileName = SourceFileName + ServiceId.ToString() + ".pdf";


            string ftpusername = ConfigurationManager.AppSettings["FtpUser"].ToString(),
                    ftppassword = ConfigurationManager.AppSettings["FtpPassword"].ToString(),
                    ip = ConfigurationManager.AppSettings["FtpIP"].ToString();
            int FtpPort = Convert.ToInt16(ConfigurationManager.AppSettings["FtpPort"].ToString());

            string dirName = Server.MapPath("~/") + "Temp//View//";
            string[] files = Directory.GetFiles(dirName);
            foreach (string file in files)
            {
                FileInfo fi = new FileInfo(file);
                if (fi.LastAccessTime < DateTime.Now.AddMinutes(-15))
                    fi.Delete();
            }

            using (FtpConnection _ftp = new FtpConnection(ip, FtpPort, ftpusername, ftppassword))
            {
                try
                {

                    _ftp.Open();
                    _ftp.Login();

                    _ftp.GetFile(FileName, dirName + FileName, false);

                   
                }

                catch (FtpException ex)
                {
                    try
                    {
                        FileName = FileName = SourceFileName + "0.pdf";
                        _ftp.GetFile(FileName, dirName + FileName, false);
                    }
                    catch (FtpException ex1)
                    {
                        throw ex1;

                    }
                }
                finally
                {
                    _ftp.Close();
                }
            }
            string filePath = "//Temp//View//" + FileName;

            string path = Server.MapPath("~");
            WebClient client = new WebClient();
            Byte[] buffer = client.DownloadData(path + filePath);

            if (buffer != null)
            {
                Response.ContentType = "application/pdf";
                Response.AddHeader("content-length", buffer.Length.ToString());
                Response.BinaryWrite(buffer);

            }
        }
        catch (System.Exception   ex)
        {
            Response.Write("File Not Found");
        }
    }
}