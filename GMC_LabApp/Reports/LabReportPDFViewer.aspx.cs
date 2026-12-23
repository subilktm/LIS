using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Net;
using GMCLab_BL;
using System.Data;
using System.Configuration;
using FtpLib;
using System.Net.Sockets;


public partial class Reports_LabReportPDFViewer : System.Web.UI.Page
{
    private long VisitID;
    private short PType;
    private long LabId;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            try
            {
                VisitID = Convert.ToInt64(Request["Vid"]);
                PType = Convert.ToInt16(Request["PType"]);
                LabId = Convert.ToInt64(Request["lid"]);
                Lab_BL objLab = new Lab_BL();
                objLab.PatientType = PType;
                objLab.VisitId = VisitID;
                objLab.LabId = LabId;
                DataTable Dt = objLab.GetLabResultPDFFiles();
                if (Dt.Rows.Count > 0)
                {
                    AddChilds(Dt, null);
                }
            }
            catch
            {
            }
        }
    }
    private void AddChilds(DataTable Dt, TreeNode tnParent)
    {
        
            TreeNode tnChild = new TreeNode("Result Files", "", "Images/folder.png");
            tnChild.SelectAction = TreeNodeSelectAction.Expand;
            if (tnParent == null)
            {
                tvFiles.Nodes.Add(tnChild);
            }
            else
            {
                tnParent.ChildNodes.Add(tnChild);
            }
            foreach (DataRow dr in Dt.Rows)
            {
                if (dr["pdfName"].ToString().ToLower().Contains("pdf"))
                {
                    tnChild.ChildNodes.Add(new TreeNode(dr["ServiceName"].ToString(), dr["pdfName"].ToString(), "Images/file.png"));

                    
                }
            }
            tnChild.ExpandAll();
    }
    protected void tvFiles_SelectedNodeChanged(object sender, EventArgs e)
    {
        if (tvFiles.SelectedNode.Depth > 0)
        {
            if (tvFiles.SelectedNode.Value.Contains("PDF") || tvFiles.SelectedNode.Value.Contains("pdf"))
            {
                hdFilePath.Value = tvFiles.SelectedNode.Value;
                InitPage();
            }
            else
            {
                hdTempFilePath.Value = "";
                ShowReport();
            }
        }
        else
        {
            hdTempFilePath.Value = "";
            ShowReport();
        }
    }
    private void InitPage()
    {
        try
        {
            if (hdFilePath.Value.Contains("PDF") || hdFilePath.Value.Contains("pdf"))
            {
                string st = Request.ServerVariables["REMOTE_ADDR"];
                string STime = DateTime.Now.Minute.ToString() + DateTime.Now.Second.ToString() + DateTime.Now.Millisecond.ToString();
                st = st.Replace("::", "");
                string CurrUrl = "Temp\\TempPdfPath\\" + st + STime + ".pdf";
                string NewUrl = "Temp\\TempPdfPath\\" + st + STime + "_1.pdf";
                string MapUrl = "";
                string Url = "";


                try
                {
                    DirectoryInfo di = new DirectoryInfo(Server.MapPath("~/") + "Reports\\Temp\\TempPdfPath\\");
                    foreach (FileInfo fi in di.GetFiles())
                    {
                        if (fi.LastAccessTime < DateTime.Now.AddMinutes(-8))
                            fi.Delete();
                    }
                }
                catch (System.Exception Ex12)
                {
                }

                if (System.IO.File.Exists(Server.MapPath(CurrUrl)))
                {
                    MapUrl = Server.MapPath(NewUrl);
                    Url = NewUrl;
                    System.IO.File.Delete(Server.MapPath(CurrUrl));
                }
                else
                {
                    MapUrl = Server.MapPath(CurrUrl);
                    Url = CurrUrl;
                    if (System.IO.File.Exists(Server.MapPath(NewUrl)))
                        System.IO.File.Delete(Server.MapPath(NewUrl));
                }

                /* string ftpusername = ConfigurationManager.AppSettings["FtpUser"].ToString(),
                    ftppassword = ConfigurationManager.AppSettings["FtpPassword"].ToString(),
                    ip = ConfigurationManager.AppSettings["FtpIP"].ToString();
                 int FtpPort = Convert.ToInt16(ConfigurationManager.AppSettings["FtpPort"].ToString());
                 using (FtpConnection _ftp = new FtpConnection(ip, FtpPort, ftpusername, ftppassword))
                 {
                     try
                     {
                        
                         _ftp.Open();
                         _ftp.Login();
                         _ftp.GetFile(hdFilePath.Value, MapUrl, false);
                         PdfSharp.Pdf.PdfDocument doc = PdfSharp.Pdf.IO.PdfReader.Open(MapUrl);
                         hdTotalPage.Value = doc.PageCount.ToString();
                     }
                     catch (FtpException ex)
                     {
                         //ScriptManager.RegisterStartupScript(this, this.GetType(), "alertt", "<script>alert('" + ex.Message + ".');</script>", false);

                         //Response.Write(ex.Message.ToString());
                     }
                     finally
                     {
                         _ftp.Close();
                     }
                 }
                 */

                Ftp_FileHandler objFtp = new Ftp_FileHandler();
                objFtp.FtpHost = ConfigurationManager.AppSettings["FtpIP"].ToString();
                objFtp.FtpUserName = ConfigurationManager.AppSettings["FtpUser"].ToString();
                objFtp.FtpPassword = ConfigurationManager.AppSettings["FtpPassword"].ToString();
                objFtp.FtpPort = ConfigurationManager.AppSettings["FtpPort"].ToString();
                objFtp.FTP_DownloadFile(hdFilePath.Value, "");
                //ScriptManager.RegisterStartupScript(this, this.GetType(), "alertt", "<script>alert(" + hdFilePath.Value + ");</script>", false);
                if (objFtp.file != null)
                {
                    byte[] fileData = objFtp.file;
                    using (FileStream file = File.Create(MapUrl))
                    {
                        file.Write(fileData, 0, fileData.Length);
                        file.Close();
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alertt", "<script>alert('File not found....');</script>", false);

                }


                var appPath = string.Empty;

                var context = HttpContext.Current;

                if (context != null)
                {

                    appPath = string.Format("{0}://{1}{2}{3}",
                                            context.Request.Url.Scheme,
                                           context.Request.Url.Host,
                                            context.Request.Url.Port == 80
                                                ? string.Empty
                                                : ":" + context.Request.Url.Port,
                                            context.Request.ApplicationPath);
                }

                hdTempFilePath.Value = appPath +"/Reports/"+ Url.Replace("//", "/"); ;

                hdZoomLevel.Value = "75";
                ddlSize.SelectedValue = "75";
                hdCurrentPage.Value = "1";
               // hdTempFilePath.Value = Url;
                SetPage(true);
            }
            else
            {
                ShowReport();
            }

        }
        catch ( System.Exception  Ex1)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alertt", "<script>alert('File not found....');</script>", false);
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alertt", "<script>alert('" + Ex1.Message + ".');</script>", false);


            SetPage(false);
        }

    }
    private void SetPage(bool ShowPage)
    {
        if (ShowPage)
        {
            pnlTools.Visible = true;
            dvPdf.InnerHtml = "<iframe id='iFramePdf' style='width:100%; height:100%' src='" + hdTempFilePath.Value + "#navpanes=0&toolbar=0&page=" + hdCurrentPage.Value + "&view=FitH&RT="+ DateTime.Now.ToString()+"' ></iframe>";
            PageLabel.Text = hdCurrentPage.Value + " of " + hdTotalPage.Value;
            if (hdPnlVis.Value == "0")
            {
                tdSidePanel.Style.Add("display", "none");
            }
            else
            {
                tdSidePanel.Style.Add("display", "");
            }
        }
        else
        {
            hdFilePath.Value = "";
            hdTotalPage.Value = "0";
            hdCurrentPage.Value = "0";
            PageLabel.Text = "";
            hdZoomLevel.Value = "";
            ddlSize.SelectedValue = "75";
            dvPdf.InnerHtml = "&nbsp;";
        }

    }
    private void ShowReport()
    {
        pnlTools.Visible = false;
        dvPdf.InnerHtml = "<iframe  id='iFramePdf' style='width:100%; height:100%' src='" + hdTempFilePath.Value + "' ></iframe>";
    }
    private void ShowPdf()
    {
        pnlTools.Visible = true;
        dvPdf.InnerHtml = "<iframe id='iFramePdf' style='width:100%; height:100%' src='" + hdTempFilePath.Value + "#navpanes=0&toolbar=0&zoom=" + hdZoomLevel.Value + "%&page=" + hdCurrentPage.Value + "&un=" + DateTime.Now.Ticks + "' ></iframe>";
        PageLabel.Text = hdCurrentPage.Value + " of " + hdTotalPage.Value;
        if (hdPnlVis.Value == "0")
        {
            tdSidePanel.Style.Add("display", "none");
        }
        else
        {
            tdSidePanel.Style.Add("display", "");
        }
    }
    protected void btnNext_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            int CurrPage = Convert.ToInt16(hdCurrentPage.Value);
            int TotalPage = Convert.ToInt16(hdTotalPage.Value);
            if (CurrPage < TotalPage)
            {
                CurrPage += 1;
                hdCurrentPage.Value = CurrPage.ToString();
                ShowPdf();
            }
        }
        catch
        {
        }
    }
    protected void btnPrev_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            int CurrPage = Convert.ToInt16(hdCurrentPage.Value);
            if (CurrPage > 1)
            {
                CurrPage -= 1;
                hdCurrentPage.Value = CurrPage.ToString();
                ShowPdf();
            }
        }
        catch
        {
        }
    }
    protected void txtPageNo_TextChanged(object sender, EventArgs e)
    {
        try
        {
        int CurrPage = Convert.ToInt16(hdCurrentPage.Value);
        int PageNo = Convert.ToInt16(txtPageNo.Text);
        int MaxPage = Convert.ToInt16(hdTotalPage.Value);
        if (PageNo > 0 && PageNo <= MaxPage)
        {
            hdCurrentPage.Value = PageNo.ToString();
            ShowPdf();
        }
        }
        catch
        {
        }
    }
    protected void ddlSize_SelectedIndexChanged(object sender, EventArgs e)
    {
        hdZoomLevel.Value = ddlSize.SelectedValue;
        ShowPdf();
    }
    protected void btnZoomOut_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            int CurrZoom = Convert.ToInt16(hdZoomLevel.Value);
            if (CurrZoom > 25)
            {
                CurrZoom -= 25;
                hdZoomLevel.Value = CurrZoom.ToString();
                ShowPdf();
            }
        }
        catch
        {
        }

    }
    protected void btnZoomIn_Click(object sender, ImageClickEventArgs e)
    {
        try
        {

            int CurrZoom = Convert.ToInt16(hdZoomLevel.Value);
            if (CurrZoom <= 175)
            {
                CurrZoom += 25;
                hdZoomLevel.Value = CurrZoom.ToString();
                ShowPdf();
            }
        }
        catch
        {
        }
    }
    protected void btnFitToWidth_Click(object sender, ImageClickEventArgs e)
    {
        dvPdf.InnerHtml = "<iframe id='iFramePdf' style='width:100%; height:100%' src='" + hdTempFilePath.Value + "#navpanes=0&toolbar=0&page=" + hdCurrentPage.Value + "&view=FitH' ></iframe>";
        if (hdPnlVis.Value == "0")
        {
            tdSidePanel.Style.Add("display", "none");
        }
        else
        {
            tdSidePanel.Style.Add("display", "");
        }
    }
    protected void btnFitToScreen_Click(object sender, ImageClickEventArgs e)
    {
        dvPdf.InnerHtml = "<iframe  id='iFramePdf' style='width:100%; height:100%' src='" + hdTempFilePath.Value + "#navpanes=0&toolbar=0&page=" + hdCurrentPage.Value + "&view=Fit' ></iframe>";
    }
    protected void ImageFullPrint_Click(object sender, ImageClickEventArgs e)
    {
        
        VisitID = Convert.ToInt64(Request["Vid"]);
        PType = Convert.ToInt16(Request["PType"]);
        LabId = Convert.ToInt64(Request["lid"]);
        Lab_BL objLab = new Lab_BL();
        objLab.PatientType = PType;
        objLab.VisitId = VisitID;
        objLab.LabId = LabId;
        DataTable Dt = objLab.GetLabResultPDFFiles();
        string st = Request.ServerVariables["REMOTE_ADDR"];
        st = st.Replace("::", "");
        string CurrUrl = "Temp\\TempPdfPath\\" + st + ".pdf";
        string NewUrl = "Temp\\TempPdfPath\\" + st + "_1.pdf";
        string MapUrl = "";
        string Url = "";
        PdfSharp.Pdf.PdfDocument Destination = new PdfSharp.Pdf.PdfDocument();
        foreach (DataRow dr in Dt.Rows)
        {
            if (dr["pdfName"].ToString().ToLower().Contains("pdf"))
            {


                hdFilePath.Value = dr["pdfName"].ToString();
               
                if (System.IO.File.Exists(Server.MapPath(CurrUrl)))
                {
                    MapUrl = Server.MapPath(NewUrl);
                    Url = NewUrl;
                    System.IO.File.Delete(Server.MapPath(CurrUrl));
                }
                else
                {
                    MapUrl = Server.MapPath(CurrUrl);
                    Url = CurrUrl;
                    if (System.IO.File.Exists(Server.MapPath(NewUrl)))
                        System.IO.File.Delete(Server.MapPath(NewUrl));
                }

                string ftpusername = ConfigurationManager.AppSettings["FtpUser"].ToString(),
                   ftppassword = ConfigurationManager.AppSettings["FtpPassword"].ToString(),
                   ip = ConfigurationManager.AppSettings["FtpIP"].ToString();
                int FtpPort = Convert.ToInt16(ConfigurationManager.AppSettings["FtpPort"].ToString());
                using (FtpConnection _ftp = new FtpConnection(ip, FtpPort, ftpusername, ftppassword))
                {
                    try
                    {
                        _ftp.Open();
                        _ftp.Login();
                        _ftp.GetFile(hdFilePath.Value, MapUrl, false);
                        using (PdfSharp.Pdf.PdfDocument SourceFile = PdfSharp.Pdf.IO.PdfReader.Open(MapUrl, PdfSharp.Pdf.IO.PdfDocumentOpenMode.Import))
                        {
                            CopyPages(SourceFile, Destination);
                        }
                       
                    }
                    catch (FtpException ex)
                    {
                    }
                    finally
                    {
                        _ftp.Close();
                    }
                }

            }
        }

        Url = "Temp\\TempPdfPath\\" + st + "_2.pdf";
        MapUrl = Server.MapPath(Url);
        Destination.Save(MapUrl);
        PdfSharp.Pdf.PdfDocument doc = PdfSharp.Pdf.IO.PdfReader.Open(MapUrl);
        hdTotalPage.Value = doc.PageCount.ToString();
        hdZoomLevel.Value = "75";
        ddlSize.SelectedValue = "75";
        hdCurrentPage.Value = "1";
        hdTempFilePath.Value = Url;
        SetPage(true);
    }

    void CopyPages(PdfSharp.Pdf.PdfDocument Source, PdfSharp.Pdf.PdfDocument Destination)
    {
        for (int i = 0; i < Source.PageCount; i++)
        {
            Destination.AddPage(Source.Pages[i]);
        }
    }
    
}