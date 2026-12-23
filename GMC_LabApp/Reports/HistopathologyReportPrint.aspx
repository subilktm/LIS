<%@ Page Language="C#" AutoEventWireup="true" CodeFile="HistopathologyReportPrint.aspx.cs" Inherits="Reports_HistopathologyReportPrint" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
<link href="../Style/MyStyle.css" rel="stylesheet" type="text/css" />
    <title>Thumbay Lab</title>
    <style type="text/css">
    @media screen {
        div.divFooter {
            display: none;;display:table;
        }
    }
    @media print {
        div.divFooter {
            position: fixed;
            bottom: 0;;display:table;
        }
    }
</style>
     <script  type="text/javascript" language="javascript">
         function CallPrint(divID) {
//             var divToPrint = document.getElementById(divID);
//             var popupWin = window.open('', '_blank', 'width=500,height=300,location=no,left=200px');
//             popupWin.document.open();
//             popupWin.document.write('<html><body onload="window.print()">' + divToPrint.innerHTML + '</html>');
//             popupWin.document.close();
             document.getElementById('printbutton').style.display = "none";
             document.getElementById('printbutton1').style.display = "none";
             window.print();
         }

         function GetAttachements() {
             var key = "ReqDtlId";
             var regex = new RegExp("[\\?&]" + key + "=([^&#]*)");
             var qs = regex.exec(window.location.href);
             if (qs == null)
                 return;
             window.open('LabResultFiles.aspx?ReqDtlId=' + qs[1]);
         }

         function HideImage() {
             if (document.getElementById('<%=cbImage.ClientID%>').checked == true) {
                 document.getElementById('Image1').style.display = 'none';
                 document.getElementById('Image2').style.display = 'none';
            }
            else {
                document.getElementById('Image1').style.display = 'block';
                document.getElementById('Image2').style.display = 'block';
            }
            
         }
</script>
</head>
<body>
<center>
    <form id="form1" runat="server">
     <table style="width:100%">
   <tr> <td align="center">
   <div id="printbutton">
           <asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="btn"
             OnClientClick="CallPrint('docPrint')"/>
        &nbsp;<asp:Button ID="btnVerify" runat="server" Text="HOD Verification" CssClass="btn" Width="100px"
            onclick="btnVerify_Click" />&nbsp;<asp:Button ID="btnClose" runat="server" Text="Close" CssClass="btn"
            onclick="btnClose_Click" /></div>
        </td>
        <td><div id="printbutton1">
            <asp:CheckBox ID="cbImage" runat="server" Text="Select to hide the image" onclick="HideImage()" /></div> </td>
        </tr>
   </table>

    <div id="docPrint" align="center" style="width:100%; font-family: Arial, Helvetica, sans-serif; font-size: 12px; font-weight: normal;">



     <table width="800px; font-family: Arial, Helvetica, sans-serif; font-size: 12px; font-weight: normal;">
    <thead style="display: table-header-group;width:100%" >  
    <tr><td style=" height:130px">&nbsp;</br></br></br></br></br></br></br></br>
    <table   style="width:100%"  >

  
     <tr>
            <td style="font-weight: bold;" align="right">
                             Accession No. <asp:Label ID="lblAccessNo" runat="server"></asp:Label>
                        </td>
         </tr>
     
        <tr>
            <td style="text-align:center"> 
                 <strong>HISTOPATHOLOGY REPORT</strong>
            </td>
        </tr>
                 <tr>
    <td style="text-align:left" valign="top">
        <table style="width:100%; text-align:left; font-family: Arial, Helvetica, sans-serif; font-size: 12px; font-weight: normal;">
        <tr><td style="width:50%" valign="top">
        <table style="width:100%; text-align:left; font-family: Arial, Helvetica, sans-serif; font-size: 12px; font-weight: normal;">
        <tr><td style="width:125px"><b>File No</b></td><td>:</td><td><asp:Label ID="lblFileNo" runat="server"></asp:Label></td></tr>
        <tr><td><b>PatientName</b></td><td>:</td><td><asp:Label ID="lblPatname" runat="server"></asp:Label></td></tr>
          <tr><td><strong>Company</strong></td><td>:</td><td> <asp:Label ID="lblCompany" runat="server"></asp:Label></td></tr>
          
         
        </table>
        </td>
        <td valign="top">
        <table style="text-align:left; width:100%; font-family: Arial, Helvetica, sans-serif; font-size: 12px; font-weight: normal;">
        <tr><td><b>Reference Dr.</b></td><td>:</td><td> <asp:Label ID="lblDoctor" runat="server"></asp:Label></td></tr>
         <tr><td><b>Sex</b></td><td>:</td><td> <asp:Label ID="lblSex" runat="server"></asp:Label></td></tr>
          <tr><td><b>Age</b></td><td>:</td><td> <asp:Label ID="lblage" runat="server"></asp:Label></td></tr>
        </table>
        </td>
        </tr>
        </table>
        </td>
    </tr>   
     <tr>
                

                      <td style="text-align:left" valign="top">
        <table style="width:100%; text-align:left; font-family: Arial, Helvetica, sans-serif; font-size: 12px; font-weight: normal;">
        <tr><td style="width:50%" valign="top">
        <table style="width:100%; text-align:left; font-family: Arial, Helvetica, sans-serif; font-size: 12px; font-weight: normal;">
        <tr><td style="width:125px"><b>Nature of Specimen</b></td><td>:</td><td><asp:Label ID="lblspecimen" runat="server"></asp:Label></td></tr>
        <tr><td><b>Date of Procedure</b></td><td>:</td><td><asp:Label ID="lbldateofProc" runat="server"></asp:Label></td></tr>
        <tr><td><b>Date of Receipt of specimen</b></td><td>:</td><td> <asp:Label ID="lbldateofRecp" runat="server"></asp:Label></td></tr>
         <tr><td><b>Fixative Used</b></td><td>:</td><td> <asp:Label ID="lblfixative" runat="server"></asp:Label></td></tr>
         <tr><td><b>Histo No</b></td><td>:</td><td> <asp:Label ID="lblHistoNo" runat="server"></asp:Label></td></tr>
          
        </table>
        </td>
        <td valign="top">
        <table style="text-align:left; width:100%; font-family: Arial, Helvetica, sans-serif; font-size: 12px; font-weight: normal;">
        <tr><td style="width:225px"><b>Sample Collection Date &amp; Time</b></td><td>:</td><td><asp:Label ID="lblCollectDt" runat="server"></asp:Label></td></tr>
        <tr><td><b>Sample Received Date &amp; Time</b></td><td>:</td><td><asp:Label ID="lblReceiveDt" runat="server"></asp:Label></td></tr>
        <tr><td><b>Result Generated Date &amp; Time</b></td><td>:</td><td> <asp:Label ID="lblResultDt" runat="server"></asp:Label></td></tr>
        <tr><td><b>Verification Date &amp; Time</b></td><td>:</td><td> <asp:Label ID="lblVerificationDt" runat="server"></asp:Label></td></tr>
         <tr><td><b>Report Print Date &amp; Time</b></td><td>:</td><td> <asp:Label ID="lblReportDate" runat="server"></asp:Label></td></tr>
        </table>
        </td>
        </tr>
        </table>
        </td>
                </tr>
    </table>
    
    
    </td>
    
    </tr>
    </thead>
   
        <tr><td class="msg"><asp:Label ID="lblMessage" runat="server"></asp:Label></td></tr> 
       
         <tr>
             <td align="left">
            <table style="width:100%"  >                            
    
               
                <tr><td><b>Summary of Clinical Data</b></td></tr>
                 <tr><td><asp:Label ID="lblsummary" runat="server"></asp:Label></td></tr>
                <tr>
                    <td style="font-weight: bold; text-decoration: underline; text-align:left" align="left">
                        GROSS EXAMINATION: (<asp:Label ID="lblDupHistoNo" runat="server"></asp:Label>)</td>
                </tr>
                <tr>
                    <td style="text-align:justify;"  >
                        <asp:Label ID="lblgross" runat="server"></asp:Label></td>
                </tr>
                <tr>
                    <td align="left">
                        </td>
                </tr>
                <tr>
                    <td style="font-weight: bold; text-decoration: underline" align="left">
                        MICROSCOPIC EXAMINATION:</td>
                </tr>
                <tr>
                    <td  style="text-align:justify;">
                        <asp:Label ID="lblmicro" runat="server"></asp:Label><br />
                    </td>
                </tr>
                <tr>
                    <td style="font-weight: bold; text-decoration: underline" align="left">
                        DIAGNOSIS:</td>
                </tr>
                <tr>
                    <td style="text-align:justify;">
                        <asp:Label ID="lbldiagnosis" runat="server"></asp:Label><br />
                    </td>
                </tr>
                
                <tr>
                    <td align="left"  >
                        <table width="100%; font-family: Arial, Helvetica, sans-serif; font-size: 12px; font-weight: normal;">

                          <tr>

                                <td  >
                                <div id="Image1">
                                <img id="imgF" src="" width="200" height="200"  runat="server" alt=""  />
                                 </div> </td>
                                <td>
                                <div id="Image2">
                                <img id="imgS"  src=""  width="200" height="200" runat="server" alt="" />
                                  </div> </td>
                            </tr>
                            <tr>
                                <td align="left" colspan="2" style="font-weight: bold; text-decoration: underline">
                        COMMENTS:</td>
                            </tr>
                            <tr>
                                <td style="text-align:justify;" colspan="2" >
                        <asp:Label ID="lblcomments" runat="server"></asp:Label></td>
                            </tr>
                           
                        </table>
                    </td>
                </tr>

            </table>
             </td>
         </tr>
           
         <%-- <tfoot style="display: table-footer-group;"><tr><td style="text-align:center; line-height:60px"> This is a computer 
              generated report and does not need a physical signature.</td></tr></tfoot>--%>
     </table>
     <div  class="divFooter" >  
     <table>
       <tr><td><b>
    Approved By :
    <asp:Label ID="lblApprovedBy" runat="server"></asp:Label><br /><br />
    Verified By&nbsp;&nbsp;&nbsp; :
    <asp:Label ID="lblVerifiedBy" runat="server"></asp:Label>
        </b></td><td style="text-align:right;"><b>
    Pathologist :  
            <asp:Label ID="lblPathologist" runat="server" Text="" Width="150px"></asp:Label><br />
            </b></td></tr>

             <tr><td colspan="2" align="center">
            <table style="width:100%; font-family: Arial, Helvetica, sans-serif; font-size: 12px; font-weight: normal;">
            <tr><td style="bottom: 0px;">
            <asp:Image ID="Image3" runat="server" ImageUrl="~/Pathologist/Kalpana.jpg" style=" width:200px; height:100px;" />
            </td><td style=" width:200px;">&nbsp;
            </td><td style=" width:200px;">&nbsp;
            </td>
            <td style=" width:200px;">&nbsp;

            </td></tr>
            </table>

             
            </td></tr>

     
     
     </table>
     <div style="text-align:center;">
      This is a computer 
              generated report and does not need a physical signature.  </div>
     </div>
       <asp:HiddenField ID="hdHISHospNo" Value="0"  runat="server" />
     <asp:HiddenField ID="hdCompanyId" Value="0"  runat="server" />
     <asp:HiddenField ID="hdHISVisitNo" Value="0"  runat="server" />
      <asp:HiddenField ID="hdHISVisitType" Value="0"  runat="server" />
       <asp:HiddenField ID="hdHISLabId" Value="0"  runat="server" />
    </form>
    </center>
    
</body>
</html>
