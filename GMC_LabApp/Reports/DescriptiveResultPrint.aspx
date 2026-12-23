<%@ Page Language="C#" AutoEventWireup="true" CodeFile="DescriptiveResultPrint.aspx.cs" Inherits="Reports_DescriptiveResultPrint" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="X-UA-Compatible" content="IE=EmulateIE7" />
   <title>Thumbay Lab</title>
     <link href="../Style/MyStyle.css" rel="stylesheet" type="text/css" />
    <style type="text/css">
        .style1
        {
            width: 200px;
        }
        .style2
        {
            width: 260px;
        }
        .style3
        {
            width: 189px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    <center>
    <table style="width:900px">
    <tr>
    <td style="line-height:60px">&nbsp;</td>
    </tr>
    <tr>
    <td><u><b>DEPARTMENT OF LABORATORY</b></u>
        
    </td>
    </tr>
    <tr>
    <td>
        <table style="width:100%">
            <tr>
                <td align="left" class="style1">
                    PatientName</td>
                <td align="left">
                    :</td>
                <td align="left" class="style2">
                    <asp:Label ID="lblPatname" runat="server"></asp:Label>
                </td>
                 <td align="left" class="style3">
                    File No</td>
                <td align="left">
                    :</td>
                <td align="left">
                    <asp:Label ID="lblFileNo" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td align="left" class="style1">
                    Reference Dr.</td>
                <td align="left">
                    :</td>
                <td align="left" class="style2">
                    <asp:Label ID="lblDoctor" runat="server"></asp:Label>
                </td>
                <td align="left" class="style3">
                    Report Date</td>
                <td align="left">
                    :</td>
                <td align="left">
                    <asp:Label ID="lblReportDate" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                
                <td align="left" class="style1">
                    Sex</td>
                <td align="left" style="width: 2px">
                    :</td>
                <td align="left" class="style2">
                    <asp:Label ID="lblSex" runat="server"></asp:Label>
                </td>
                 <td align="left" class="style3">
                    Age</td>
                <td align="left">
                    :</td>
                <td align="left">
                    <asp:Label ID="lblage" runat="server"></asp:Label>
                </td>
            </tr> <tr>
                
                <td align="left" class="style1">
                    Sample Collection Date &amp; Time</td>
                <td align="left" style="width: 2px">
                    :</td>
                <td align="left" class="style2">
                    <asp:Label ID="lblCollectDt" runat="server"></asp:Label>
                </td>
                 <td align="left" class="style3">
                     Sample Received Date &amp; Time</td>
                <td align="left">
                    :</td>
                <td align="left">
                    <asp:Label ID="lblReceiveDt" runat="server"></asp:Label>
                </td>
            </tr>
           
            <tr>
                
                <td align="left" class="style1">
                    Result Generated Date &amp; Time</td>
                <td align="left" style="width: 2px">
                    :</td>
                <td align="left" class="style2">
                    <asp:Label ID="lblResultDt" runat="server"></asp:Label>
                </td>
                 <td align="left" class="style3">
                     Verification Date &amp; Time</td>
                <td align="left">
                    :</td>
                <td align="left">
                    <asp:Label ID="lblVerificationDt" runat="server"></asp:Label>
                </td>
            </tr>
           
        </table>
        </td>
    </tr>   
    <tr><td><u><asp:Label ID="lblSubDept" runat="server" Text="SUB DEPARTMENT"></asp:Label> </u></td></tr>
    <tr><td class="msg"><asp:Label ID="lblMessage" runat="server"></asp:Label></td></tr> 
    <tr>
    <td>
       <asp:Repeater ID="rptDescriptive" runat="server">
                <HeaderTemplate>
                <table style="width:100%; text-align:left; vertical-align:top" cellspacing="0">
                 <tr style=" vertical-align:top;"><th>Test Description</th><th style="width:100px;">Obs. Val</th><th style="width:75px;">Unit</th><th style="width:400px;">Range</th></tr>
                </HeaderTemplate>
                 <ItemTemplate>
                <tr><td style="text-align:left; vertical-align:top">
                <%# Eval("servicename")%>
                <asp:HiddenField ID="hdServiceId" runat="server" Value='<%# Eval("serviceid") %>' />
                </td>
                <td style="text-align:left; vertical-align:top"> 
                <%# Eval("result")%>
                </td>
                <td style="text-align:left; vertical-align:top">
                 <%# Eval("default_unit")%>
                </td>
                <td style="text-align:left; vertical-align:top"> <%# Eval("range_default")%>
                </td>
                </tr>
                </ItemTemplate>
                <FooterTemplate>
                </table>
                
                </FooterTemplate>
                </asp:Repeater>
                </td>
    </tr>
    <tr><td colspan="2">&nbsp;</td></tr>
    <tr><td style="text-align:left">
    <table style="width:100%"><tr><td colspan="2">
    <b><u>Remarks</u></b> <br />
        <asp:Label ID="lblRemarks" runat="server" Text=""></asp:Label>

    </td></tr>
   <tr><td colspan="2">&nbsp;</td></tr>
    <tr><td><b>
    Approved By :
    <asp:Label ID="lblApprovedBy" runat="server"></asp:Label><br /><br />
    Verified By&nbsp;&nbsp;&nbsp; :
    <asp:Label ID="lblVerifiedBy" runat="server"></asp:Label>
        </b></td><td style="text-align:right;"><b>
    Pathologist :  
            <asp:Label ID="lblPathologist" runat="server" Text=""></asp:Label><br />
            </b></td></tr>
                                               <tr><td colspan="2" align="center">
            <table style="width:100%">
            <tr><td>
            <asp:Image ID="imgPathologist1" runat="server" ImageUrl="~/Pathologist/pkmenon.jpg" style=" width:250px; height:150px;" />
            </td><td>
            <asp:Image ID="imgPathologist2" runat="server" ImageUrl="~/Pathologist/ishtiyaq.jpg" style=" width:250px; height:150px;" />
            </td><td>
             <asp:Image ID="imgPathologist3" runat="server" ImageUrl="~/Pathologist/sajithkhan.jpg" style=" width:250px; height:150px;" />
            </td>
            <td>
                &nbsp;</td></tr>
            </table>
            </td></tr>
    <tr style="line-height:60px; text-align:center"><td colspan="2">
    This is a computer generated report and does not need a physical signature.
    
    </td></tr>
    <tr><td><asp:Button ID="btnVerify" runat="server" Text="HOD Verification" CssClass="btn" Width="100px"
            onclick="btnVerify_Click" /></td></tr>
    </table>
    </td></tr>
    </table>
    </center>
    </div>
    </form>
</body>
</html>
