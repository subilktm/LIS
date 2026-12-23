<%@ Page Language="C#" AutoEventWireup="true" CodeFile="CytopathologyReportPrint.aspx.cs" Inherits="Reports_CytopathologyReportPrint" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>CABRI</title>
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
    <link href="../Style/MyStyle.css" rel="stylesheet" type="text/css" />
        <script  type="text/javascript" language="javascript">
            function CallPrint(divID) {
//                var divToPrint = document.getElementById(divID);
//                var popupWin = window.open('', '_blank', 'width=500,height=300,location=no,left=200px');
//                popupWin.document.open();
//                popupWin.document.write('<html><body onload="window.print()">' + divToPrint.innerHTML + '</html>');
//                popupWin.document.close();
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
<style type="text/css"> 
     
    </style>
</head>
<body>
    <form id="form1" runat="server">
     <table style="width:100%;">
   <tr> <td align="center">
    <div id="printbutton">
           <asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="btn"
             OnClientClick="CallPrint('docPrint')"/>
        &nbsp;<asp:Button ID="btnVerify" runat="server" Text="HOD Verification" CssClass="btn" Width="100px"
            onclick="btnVerify_Click" />&nbsp;<asp:Button ID="btnClose" runat="server" Text="Close" CssClass="btn"
            onclick="btnClose_Click" /></div>
        </td>
        <td> <div id="printbutton1">
            <asp:CheckBox ID="cbImage" runat="server" Text="Select to hide the image" onclick="HideImage()" /> </div></td>
        </tr>
   </table>


   <div id="docPrint" align="center" style="font-family: Arial, Helvetica, sans-serif; font-size: 12px; font-weight: normal;">

     <table width="800px"  style="text-align:center; font-family: Arial, Helvetica, sans-serif; font-size: 12px; font-weight: normal;">
   

    <thead style="display: table-header-group;width:100%" >  
    <tr><td style="">&nbsp;</br></br></br></br></br></br></br></br>
    <table   style="width:100%"  >

  
     <tr>
             <td align="right" style="font-weight:bold;">
                 Accession No. <asp:Label ID="lblAccessNo" runat="server"></asp:Label>
             </td>
         </tr>
        <tr>
            <td style="text-align:center">
               <strong> CYTOPATHOLOGY REPORT</strong></td>
        </tr>
          <tr>
    <td style="text-align:left" valign="top">
        <table style="width:100%; font-family: Arial, Helvetica, sans-serif; font-size: 12px; font-weight: normal;">
        <tr><td style="width:50%" valign="top">
        <table style="width:100%; font-family: Arial, Helvetica, sans-serif; font-size: 12px; font-weight: normal;">
        <tr><td style="width:125px"><strong>File No</strong></td><td>:</td><td><asp:Label ID="lblFileNo" runat="server"></asp:Label></td></tr>
        <tr><td><strong>PatientName</strong></td><td>:</td><td><asp:Label ID="lblPatname" runat="server"></asp:Label></td></tr>
         <tr><td><strong>Company</strong></td><td>:</td><td> <asp:Label ID="lblCompany" runat="server"></asp:Label></td></tr>
        </table>
        </td>
        <td valign="top">
        <table style="text-align:left; width:100%; font-family: Arial, Helvetica, sans-serif; font-size: 12px; font-weight: normal;">
        <tr><td><strong>Reference Dr.</strong></td><td>:</td><td> <asp:Label ID="lblDoctor" runat="server"></asp:Label></td></tr>
         <tr><td><strong>Sex</strong></td><td>:</td><td> <asp:Label ID="lblSex" runat="server"></asp:Label></td></tr>
          <tr><td><strong>Age</strong></td><td>:</td><td> <asp:Label ID="lblage" runat="server"></asp:Label></td></tr>
         
         
        </table>
        </td>
        </tr>
        </table>
        </td>
    </tr>  
    <tr>
    
      <td style="text-align:left" valign="top">
        <table style="width:100%; font-family: Arial, Helvetica, sans-serif; font-size: 12px; font-weight: normal;">
        <tr><td style="width:50%" valign="top">
        <table style="width:100%; font-family: Arial, Helvetica, sans-serif; font-size: 12px; font-weight: normal;">
        <tr><td style="width:125px"><strong>Nature of Specimen</strong></td><td>:</td><td><asp:Label ID="lblNatofspecimen" runat="server"></asp:Label></td></tr>
        <tr><td><strong>Date of Procedure</strong></td><td>:</td><td><asp:Label ID="lbldateofProc" runat="server"></asp:Label></td></tr>
        <tr><td><strong>Date of Receipt of specimen</strong></td><td>:</td><td> <asp:Label ID="lbldateofRecp" runat="server"></asp:Label></td></tr>
         <tr><td><strong>Fixative Used</strong></td><td>:</td><td> <asp:Label ID="lblfixative" runat="server"></asp:Label></td></tr>
          <tr><td><strong>Specimen submitted for histopathology</strong></td><td>:</td><td> <asp:Label ID="lblspecimen" runat="server"></asp:Label></td></tr>
          <tr><td><strong>Previous cytology</strong></td><td>:</td><td> <asp:Label ID="lblPrevCyto" runat="server"></asp:Label></td></tr>
           <tr><td><b>Cyto No</b></td><td>:</td><td> <asp:Label ID="Label1" runat="server"></asp:Label></td></tr>
        </table>
        </td>
        <td valign="top">
        <table style="text-align:left; width:100%; font-family: Arial, Helvetica, sans-serif; font-size: 12px; font-weight: normal;">
        <tr><td style="width:225px"><strong>Sample Collection Date &amp; Time</strong></td><td>:</td><td><asp:Label ID="lblCollectDt" runat="server"></asp:Label></td></tr>
        <tr><td><strong>Sample Received Date &amp; Time</strong></td><td>:</td><td><asp:Label ID="lblReceiveDt" runat="server"></asp:Label></td></tr>
        <tr><td><strong>Result Generated Date &amp; Time</strong></td><td>:</td><td> <asp:Label ID="lblResultDt" runat="server"></asp:Label></td></tr>
        <tr><td><strong>Verification Date &amp; Time</strong></td><td>:</td><td> <asp:Label ID="lblVerificationDt" runat="server"></asp:Label></td></tr>
         <tr><td><strong>Report Print Date &amp; Time</strong></td><td>:</td><td> <asp:Label ID="lblReportDate" runat="server"></asp:Label></td></tr>
          <tr><td><b>Cyto No</b></td><td>:</td><td> <asp:Label ID="lblCytoNo" runat="server"></asp:Label></td></tr>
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
                    <td class="textsmall" align="center">
                    </td>
                </tr>


                <tr>
  
    </tr>   





               
                <tr>
                    <td align="left" style="font-weight: bold">
                        Summary of Clinical Data:</td>
                </tr>
                <tr>
                    <td align="left" style="text-align: justify" >
                        <asp:Label ID="lblsummary" runat="server"></asp:Label><br />
                        <br />
                    </td>                   
                </tr>
                
                <tr>
                    <td align="left" style="text-align: justify" >
                        <b>Clinical Diagnosis:</b><asp:Label ID="lblDiagnosis" runat="server"></asp:Label></td>
                </tr>
                <tr>
                    <td align="left" ><br />
                    </td>
                </tr>
                <tr>
                    <td style="font-weight: bold; text-decoration: underline" align="left">
                        GROSS EXAMINATION: (<asp:Label ID="lblDupCytoNo" runat="server"></asp:Label>)</td>
                </tr>
                <tr>
                    <td align="left"  >
                        </td>
                </tr>
                <tr>
                    <td align="left"   >
                        <table id="Tbl_GrossExam1" runat="server" visible="false" style="font-family: Arial, Helvetica, sans-serif; font-size: 12px; font-weight: normal;">
                            <tr>
                                <td >
                        <asp:Label ID="lblgross" runat="server" Text=" One vial of PreserveCyt solution marked as a liquid based cervical cytology is received."></asp:Label></td>
                            </tr>
                        </table>
                        <table id="Tbl_GrossExam2" runat="server" visible="false" style="font-family: Arial, Helvetica, sans-serif; font-size: 12px; font-weight: normal;">
                            <tr>
                                <td >
                                    <asp:Label ID="lblSlides" runat="server"></asp:Label>
                                    slides (smears) fixed in Alcohol in a coplin jar labeled as 
                                    <asp:Label ID="lblSlides1" runat="server"></asp:Label>&nbsp;were received.&nbsp;</td>
                            </tr>
                        </table>
                        <table id="Tbl_GrossExam3" runat="server" visible="false" style="font-family: Arial, Helvetica, sans-serif; font-size: 12px; font-weight: normal;">
                            <tr>
                                <td>
                                 <asp:Label ID="lblGrossExam3" runat="server"  Text=""></asp:Label>
                                </td>
                            </tr>
                        </table>
                        </td>
                </tr>
                <tr>
                    <td style="font-weight: bold; text-decoration: underline" align="left">
                        MICROSCOPIC EXAMINATION:</td>
                </tr>
                <tr>
                    <td align="left" style="text-align: justify" >
                        <asp:Label ID="lblmicro" runat="server"></asp:Label>                        
                        </td>
                        
                </tr>
                <tr>
                    <td align="left" style="font-weight: bold; text-decoration: underline"><br />
                        INTERPRETATION/RESULT:</td>
                </tr>
                <tr>
                    <td align="left" style="text-align: justify">
                        <asp:Label ID="lblInterp" runat="server"></asp:Label></td>
                </tr>
                <tr>
                    <td align="left" style="font-weight: bold; text-decoration: underline">
                        COMMENT:</td>
                </tr>
                <tr>
                    <td align="left" style="text-align: justify">
                        <asp:Label ID="lblComments" runat="server"></asp:Label></td>
                </tr>
                

                <tr>
                    <td align="left"  >
                        <table width="100%; style="font-family: Arial, Helvetica, sans-serif; font-size: 12px; font-weight: normal;"">
                            <tr>
                                <td  >
                                <div id="Image1">
                                <img id="imgF" src=""  width="200" height="200" runat="server" alt="" /></div>
                                  </td>
                                <td><div id="Image2"><img id="imgS"  src=""  width="200" height="200" runat="server" alt="" /></div>
                                   </td>
                            </tr>
                           
                        </table>
                    </td>
                </tr>
              
           <%-- <tfoot style="display: table-footer-group;"><tr><td style="text-align:center; line-height:60px">This is a computer generated report and does not need a physical signature.</td></tr></tfoot>
            --%></table>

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
            <table style="width:100%; style="font-family: Arial, Helvetica, sans-serif; font-size: 12px; font-weight: normal;"">
            <tr><td>
            <asp:Image ID="imgPathologist1" runat="server" ImageUrl="~/Pathologist/Kalpana.jpg" style=" width:200px; height:100px;" />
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
              generated report and does not need a physical signature.</div>  </div>
        
    </div>
      <asp:HiddenField ID="hdHISHospNo" Value="0"  runat="server" />
     <asp:HiddenField ID="hdCompanyId" Value="0"  runat="server" />
     <asp:HiddenField ID="hdHISVisitNo" Value="0"  runat="server" />
      <asp:HiddenField ID="hdHISVisitType" Value="0"  runat="server" />
       <asp:HiddenField ID="hdHISLabId" Value="0"  runat="server" />
    </form>
</body>
</html>
