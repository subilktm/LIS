<%@ Page Language="C#" AutoEventWireup="true" CodeFile="WorkStatusReportServices.aspx.cs" Inherits="Reports_WorkStatusReportServices" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="X-UA-Compatible" content="IE=EmulateIE8" />
    <link href="../Style/MyStyle.css"rel="stylesheet" type="text/css" />
    <link href="../Style/lab_master.css" rel="stylesheet" type="text/css" />
   <title>Thumbay Lab</title>
   <script type="text/javascript">
       function verify() {
           return confirm('Do You want to verify this service?');
       }
   </script>
</head>
<body>
    <form id="form1" runat="server">
    <div class="text">
    <center>
        <table width="100%">
        <tr>
            <td class="heading">
                LAB WORK STATUS REPORT</td>
        </tr>
        <tr><td class="msg"><asp:Label ID="lblMessage" runat="server"></asp:Label></td></tr>
        <tr>
            <td>
            <table style="text-align:left; width:100%; border:1px solid gray;">
            <tr><td style="width:25%"><b>Patient Name</b></td><td style="width:22.5%"><b>
            <asp:Label ID="lblVisitNoHeader" runat="server" Text="Visit No"></asp:Label></b></td>
            <td style="width:25%"><b> <asp:Label ID="lblVisitDateHeader" runat="server" Text="Visit Date"></asp:Label></b></td>
            <td style="width:25%"><b>Hospital No</b></td>
            </tr>
            <tr><td><asp:Label ID="lblpname" runat="server"></asp:Label></td>
            <td><asp:Label ID="lblvisitid" runat="server"></asp:Label></td>
            <td> <asp:Label ID="lblvisitdate" runat="server"></asp:Label></td>
            <td><asp:Label ID="lblHospitalNo" runat="server"></asp:Label></td>
            </tr>
            </table>
            </td>
        </tr>
        <tr><td align="right" style="padding-right:5%">
        <br />
        <table>
        <tr><td><b>Total Services</b></td><td>:</td><td>
        <asp:Label ID="lblServices" runat="server"></asp:Label>
        </td></tr>
         <tr><td><b>Total Approved</b></td><td>:</td><td>
        <asp:Label ID="lblApproved" runat="server"></asp:Label>
        </td></tr>
         <tr><td><b>Total Verified</b></td><td>:</td><td>
        <asp:Label ID="lblVerified" runat="server"></asp:Label>
        </td></tr>
         <tr><td><b>Total Printed</b></td><td>:</td><td>
        <asp:Label ID="lblPrinted" runat="server"></asp:Label>
        </td></tr>
        </table>
         <br />
            
            </td></tr>
            <tr>
            <td align="center">
            <div id="dvData" runat="server">
            </div>
      
            </div>
            <br />
            </td>
        </tr>
        <tr>
            
            <td align="center">
                </td>
        </tr>
        </table>
    </center>
    </div>
    </form>
</body>
</html>
