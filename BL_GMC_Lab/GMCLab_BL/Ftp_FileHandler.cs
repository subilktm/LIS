using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;
using System.IO;
using System.Configuration;

namespace GMCLab_BL
{
    public class Ftp_FileHandler
    {
        #region Properties
        private String Ftp_host = "";
        /// <summary>
        /// Ftp Server IP, ex:172.26.53.4
        /// </summary>
        public string FtpHost
        {
            set { Ftp_host = value; }
            get { return Ftp_host; }
        }
        private String Ftp_Port = "21";
        /// <summary>
        /// Enter the port No, ex:21
        /// </summary>
        public string FtpPort
        {
            set { Ftp_Port = value; }
            get { return Ftp_Port; }
        }
        private string Ftp_UserName = "";
        /// <summary>
        /// Ftp login Username
        /// </summary>
        public string FtpUserName
        {
            set { Ftp_UserName = value; }
            get { return Ftp_UserName; }
        }
        private String Ftp_Password = "";
        /// <summary>
        /// Ftp login Password
        /// </summary>
        /// 
        public string FtpPassword
        {
            set { Ftp_Password = value; }
            get { return Ftp_Password; }
        }
        private Boolean _ResponseStatus = true;
        private String _Responsemessage = "Success";
        /// <summary>
        /// Get the Status of the Actions.
        /// </summary>
        public Boolean ResponseStatus
        {
            get { return _ResponseStatus; }
            set { _ResponseStatus = value; }
        }
        /// <summary>
        /// status Message of the Action.
        /// </summary>
        public String Responsemessage
        {
            get { return _Responsemessage; }
            set { _Responsemessage = value; }
        }
        private string FtppathwithCredents = "";
        public String Ftp_pathwithCredents
        {
            set { FtppathwithCredents = value; }
            get { return FtppathwithCredents; }
        }

        //private byte[] _file;
        //public byte[] file
        //{
        //    set { _file = value; }
        //    get { return _file; }
        //}
        private byte[] _file;
        public byte[] file
        {
            set { _file = value; }
            get { return _file; }
        }
        FtpWebRequest Ftp_WebReq = null;
        Boolean Exists = true;
        FtpWebResponse Ftp_Response = null;
        private string Filepath = "";
        private string Dirpath = "";
        string Protocol = "ftp://";
        string FtpMainFolder = "";
        #endregion
        #region Methods

        /// <summary>
        /// Uploading Files to Server
        /// </summary>
        /// <param name="FileName">ex:FileName.extention</param>
        /// <param name="FileBytes">Content As Byte Array</param>
        /// <param name="DirectoryPath">Path of the File Saving Directory  ex:ApprovalReports/Folder</param>
        ///  <param name="NeedToCheckDirectory">check wheather the DirectoryPath is exist or not(true)</param>
        public void FTP_UPloadFile(string FileName, byte[] FileBytes, string DirectoryPath, Boolean NeedToCheckDirectory = false)
        {
            Stream Ftp_RequestStream = null;
            Ftp_Response = null;
            try
            {
                Fill_Credentials();
                if (NeedToCheckDirectory == true && DirectoryPath != "")
                {
                    Ftp_CheckDirectoryExist(DirectoryPath);
                    //if (this.ResponseStatus == false) { return; }
                    if (Exists == false)
                    {
                        Ftp_MakeDirectory(DirectoryPath);
                        if (this.ResponseStatus == false) { return; }
                    }
                }
                Filepath = FillDirectoryPath(DirectoryPath) + "/" + FileName;

                Ftp_WebReq = (FtpWebRequest)WebRequest.Create(Filepath);
                Ftp_WebReq.Credentials = new NetworkCredential(Ftp_UserName, Ftp_Password);
                Ftp_WebReq.Method = WebRequestMethods.Ftp.UploadFile;
                Ftp_WebReq.UseBinary = true;
                Ftp_WebReq.KeepAlive = true;
                Ftp_RequestStream = Ftp_WebReq.GetRequestStream();
                Ftp_RequestStream.Write(FileBytes, 0, FileBytes.Length);
                if (Ftp_RequestStream != null) { Ftp_RequestStream.Close(); Ftp_RequestStream.Dispose(); Ftp_RequestStream = null; }
                Ftp_Response = (FtpWebResponse)Ftp_WebReq.GetResponse();
                if (Ftp_Response != null)
                {
                    if (Ftp_Response.StatusCode == FtpStatusCode.ClosingData)
                    {

                        this.Responsemessage = "File Uploaded Successfully!";

                    }
                }
            }
            catch (Exception ex)
            {
                this.ResponseStatus = false;
                this.Responsemessage = ex.Message;
            }
            finally
            {
                if (Ftp_Response != null) { Ftp_Response.Close(); Ftp_Response = null; }
                Ftp_WebReq = null;
            }
        }
        /// <summary>
        /// Created By : Subil Ummer | Created on 29-12-2014
        /// </summary>
        /// <param name="FileName"></param>
        /// <param name="NewName"></param>
        /// <param name="DirectoryPath"></param>
        public void FTP_RenameFile(string FileName, string NewName, string DirectoryPath)
        {
            Ftp_Response = null;
            try
            {
                Fill_Credentials();

                Filepath = FillDirectoryPath(DirectoryPath) + "/" + FileName;

                Ftp_WebReq = (FtpWebRequest)WebRequest.Create(Filepath);
                Ftp_WebReq.Credentials = new NetworkCredential(Ftp_UserName, Ftp_Password);
                Ftp_WebReq.Method = WebRequestMethods.Ftp.Rename;
                Ftp_WebReq.RenameTo = NewName;
                Ftp_Response = (FtpWebResponse)Ftp_WebReq.GetResponse();
                if (Ftp_Response != null)
                {
                    if (Ftp_Response.StatusCode == FtpStatusCode.FileActionOK)
                    {
                        this.Responsemessage = "File Renamed Successfully!";
                    }
                }
            }
            catch (Exception ex)
            {
                this.ResponseStatus = false;
                this.Responsemessage = ex.Message;
            }
            finally
            {
                if (Ftp_Response != null) { Ftp_Response.Close(); Ftp_Response = null; }
                Ftp_WebReq = null;
            }
        }
        /// <summary>
        /// Created By : Subil Ummer | Created on 29-12-2014
        /// </summary>
        /// <param name="FileName"></param>
        /// <param name="DirectoryPath"></param>
        public void FTP_DownloadImage(string FileName, string DirectoryPath)
        {
            FtpWebRequest Ftp_WebReq;
            Ftp_Response = null;
            Stream Ftp_RequestStream = null;
            try
            {
                Fill_Credentials();

                Filepath = FillDirectoryPath(DirectoryPath) + "/" + FileName;
                Ftp_WebReq = (FtpWebRequest)WebRequest.Create(Filepath);
                Ftp_WebReq.Method = WebRequestMethods.Ftp.DownloadFile;
                Ftp_WebReq.Credentials = new NetworkCredential(Ftp_UserName, Ftp_Password);
                Ftp_WebReq.UseBinary = true;
                Ftp_WebReq.KeepAlive = true;
                Ftp_Response = (FtpWebResponse)Ftp_WebReq.GetResponse();
                Ftp_RequestStream = Ftp_Response.GetResponseStream();
                //DownloadedImg = Image.FromStream(Ftp_RequestStream);
                Ftp_RequestStream.Close();
            }
            catch (Exception ex)
            {
                this.ResponseStatus = false;
                this.Responsemessage = ex.Message;
            }
            finally
            {
                if (Ftp_Response != null) { Ftp_Response.Close(); Ftp_Response = null; }
                Ftp_WebReq = null;
            }
        }
        void Fill_Credentials()
        {
            try
            {
                if (Ftp_UserName == "") { Ftp_UserName = ConfigurationManager.AppSettings["FtpUser"]; }
                if (Ftp_Password == "") { Ftp_Password = ConfigurationManager.AppSettings["FtpPassword"]; }
                if (Ftp_host == "") { Ftp_host = ConfigurationManager.AppSettings["FileServer"]; }
                if (Ftp_Port == "") { Ftp_Port = ConfigurationManager.AppSettings["FtpPort"]; }
                //if (FtpMainFolder == "") { FtpMainFolder = ConfigurationManager.AppSettings["FtpMainFolder"]; }
            }
            catch (Exception ex)
            {
                this.ResponseStatus = false;
                this.Responsemessage = ex.Message;
            }
        }
        /// <summary>
        /// Checking Weather the Directory path is Existing Or not
        /// </summary>
        /// <param name="DirectoryPath">Enter the Directory Path ex:Folder/Folder</param>
        public bool Ftp_CheckDirectoryExist(string DirectoryPath)
        {
            Exists = false;
            try
            {
                Fill_Credentials();
                Dirpath = FillDirectoryPath(DirectoryPath) + "/" + DirectoryPath + "/";
                Ftp_WebReq = (FtpWebRequest)WebRequest.Create(Dirpath);
                Ftp_WebReq.Credentials = new NetworkCredential(Ftp_UserName, Ftp_Password);
                Ftp_WebReq.Method = WebRequestMethods.Ftp.ListDirectory;
                Ftp_Response = (FtpWebResponse)Ftp_WebReq.GetResponse();
                if (Ftp_Response != null)
                {
                    if (Ftp_Response.StatusCode == FtpStatusCode.DataAlreadyOpen || Ftp_Response.StatusCode == FtpStatusCode.OpeningData)
                    {
                        this.ResponseStatus = true;
                        this.Responsemessage = "Directory is Available";
                        Exists = true;
                    }
                }
            }
            catch (WebException ex)
            {
                this.ResponseStatus = false;
                this.Responsemessage = ex.Message;
                if (ex.Response != null)
                {
                    Ftp_Response = (FtpWebResponse)ex.Response;
                    if (Ftp_Response.StatusCode == FtpStatusCode.ActionNotTakenFileUnavailable)
                    {
                        Exists = false;
                        this.ResponseStatus = false;
                        this.Responsemessage = "Directory is Unavailable";
                    }
                }
            }
            finally
            {
                if (Ftp_Response != null) { Ftp_Response.Close(); Ftp_Response = null; }
                Ftp_WebReq = null;
            }
            return Exists;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="FilePath"></param>
        /// <returns></returns>
        public bool Ftp_CheckFileExist(string FilePath)
        {
            Exists = false;
            try
            {
                Fill_Credentials();
                Dirpath = FillDirectoryPath("") + "/" + FilePath;
                Ftp_WebReq = (FtpWebRequest)WebRequest.Create(Dirpath);
                Ftp_WebReq.Credentials = new NetworkCredential(Ftp_UserName, Ftp_Password);
                Ftp_WebReq.UseBinary = true;
                Ftp_WebReq.Method = WebRequestMethods.Ftp.GetDateTimestamp;
                Ftp_Response = (FtpWebResponse)Ftp_WebReq.GetResponse();

                if (Ftp_Response != null)
                {
                    if (Ftp_Response.StatusCode == FtpStatusCode.FileStatus)
                    {
                        this.ResponseStatus = true;
                        this.Responsemessage = "File is Available";
                        Exists = true;
                    }
                }
            }
            catch (WebException ex)
            {
                this.ResponseStatus = false;
                this.Responsemessage = ex.Message;
                if (ex.Response != null)
                {
                    Ftp_Response = (FtpWebResponse)ex.Response;
                    if (Ftp_Response.StatusCode == FtpStatusCode.ActionNotTakenFileUnavailable)
                    {
                        Exists = false;
                        this.ResponseStatus = false;
                        this.Responsemessage = "File is Unavailable";
                    }
                }
            }
            finally
            {
                if (Ftp_Response != null) { Ftp_Response.Close(); Ftp_Response = null; }
                Ftp_WebReq = null;
            }
            return Exists;
        }
        /// <summary>
        /// Creates the Directory in Specified path
        /// </summary>
        /// <param name="DirectoryPath">Enter the Directory Path ,ex:Folder/Folder</param>
        public void Ftp_MakeDirectory(string DirectoryPath)
        {
            try
            {
                Fill_Credentials();
                Dirpath = FillDirectoryPath(DirectoryPath) + "/";
                Ftp_WebReq = (FtpWebRequest)WebRequest.Create(Dirpath);
                Ftp_WebReq.Credentials = new NetworkCredential(Ftp_UserName, Ftp_Password);
                Ftp_WebReq.Method = WebRequestMethods.Ftp.MakeDirectory;
                Ftp_Response = (FtpWebResponse)Ftp_WebReq.GetResponse();
                if (Ftp_Response != null)
                {
                    if (Ftp_Response.StatusCode == FtpStatusCode.PathnameCreated)
                    {
                        this.ResponseStatus = true;
                        this.Responsemessage = "Directory Created SuccessFully!";
                    }
                }
            }
            catch (WebException ex)
            {
                this.ResponseStatus = false;
                this.Responsemessage = ex.Message;
            }
            finally
            {
                if (Ftp_Response != null) { Ftp_Response.Close(); Ftp_Response = null; }
                Ftp_WebReq = null;
            }
        }
        /// <summary>
        /// Deleting File From Ftp Server
        /// </summary>
        /// <param name="FileName">FileName Which Want to Delete, ex:FileName.extension</param>
        /// <param name="DirectoryPath">File Conataining Directory Path, ex:Folder/Folder</param>
        public void Ftp_DeleteFile(string FileName, string DirectoryPath)
        {
            try
            {
                Fill_Credentials();
                Filepath = FillDirectoryPath(DirectoryPath) + "/" + FileName;
                Ftp_WebReq = (FtpWebRequest)WebRequest.Create(Filepath);
                Ftp_WebReq.Credentials = new NetworkCredential(Ftp_UserName, Ftp_Password);
                Ftp_WebReq.Method = WebRequestMethods.Ftp.DeleteFile;
                Ftp_Response = (FtpWebResponse)Ftp_WebReq.GetResponse();

                if (Ftp_Response != null)
                {
                    if (Ftp_Response.StatusCode == FtpStatusCode.FileActionOK)
                    {
                        this.ResponseStatus = true;
                        this.Responsemessage = "File Deleted SuccessFully!";
                    }
                }
            }
            catch (WebException ex)
            {
                this.ResponseStatus = false;
                this.Responsemessage = ex.Message;
                if (ex.Response != null)
                {
                    Ftp_Response = (FtpWebResponse)ex.Response;
                    if (Ftp_Response.StatusCode == FtpStatusCode.ActionNotTakenFileUnavailable)
                    {
                        //
                    }
                }
            }
        }
        /// <summary>
        /// Get the FtpPath with Credentials
        /// </summary>
        public void FtpPath_withCredents()
        {
            try
            {
                Fill_Credentials();
                FtppathwithCredents = Protocol + Ftp_UserName + ":" + Ftp_Password + "@" + Ftp_host + ":" + Ftp_Port;
            }
            catch (Exception ex)
            {
                this.ResponseStatus = false;
                this.Responsemessage = ex.Message;
            }
        }

        public void FTP_DownloadFile(string FileName, string DirectoryPath, bool isFromRptdownload = false)
        {
            FtpWebRequest Ftp_WebReq;
            Ftp_Response = null;
            Stream Ftp_RequestStream = null;
            try
            {
                Fill_Credentials();

                Filepath = FillDirectoryPath(DirectoryPath, isFromRptdownload) + "/" + FileName;
                Ftp_WebReq = (FtpWebRequest)WebRequest.Create(Filepath);
                Ftp_WebReq.Credentials = new NetworkCredential(Ftp_UserName, Ftp_Password);
                Ftp_WebReq.Method = WebRequestMethods.Ftp.DownloadFile;
                Ftp_WebReq.UseBinary = true;
                Ftp_WebReq.KeepAlive = true;
                Ftp_WebReq.EnableSsl = false;
                Ftp_Response = (FtpWebResponse)Ftp_WebReq.GetResponse();
                Ftp_RequestStream = Ftp_Response.GetResponseStream();
                using (MemoryStream ms = new MemoryStream())
                {
                    Ftp_RequestStream.CopyTo(ms);
                    file = ms.ToArray();
                }
                Ftp_RequestStream.Close();
            }
            //catch (WebException ex)
            //{
            //    this.ResponseStatus = false;
            //    this.Responsemessage = ((FtpWebResponse)ex.Response).StatusDescription;
            //}
            catch (Exception ex)
            {
                this.ResponseStatus = false;
                this.Responsemessage = ex.Message + ",  " + ex.StackTrace;
            }
            finally
            {
                if (Ftp_Response != null) { Ftp_Response.Close(); Ftp_Response = null; }
                Ftp_WebReq = null;
            }
        }

        #endregion

        private string FillDirectoryPath(string DirectoryPath, bool isFromRptdownload = false)
        {
            string Directory = Protocol + Ftp_host + ":" + Ftp_Port;
            if (isFromRptdownload == false && FtpMainFolder != "")
                Directory += "/" + FtpMainFolder;
            if (DirectoryPath != "")
                Directory += "/" + DirectoryPath;
            return Directory;
        }

    }
}
