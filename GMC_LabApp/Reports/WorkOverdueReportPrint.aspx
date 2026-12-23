<%@ Page Language="C#" AutoEventWireup="true" CodeFile="WorkOverdueReportPrint.aspx.cs" Inherits="Reports_WorkOverdueReportPrint" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Thumbay Lab</title>
    <meta http-equiv="X-UA-Compatible" content="IE=EmulateIE8" />
    <link href="../Style/MyStyle.css"rel="stylesheet" type="text/css" />
    <link href="../Style/lab_master.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <form id="form1" runat="server">
    <div class="text">
    <center>
        <table width="100%">
        <tr><td>&nbsp;</td></tr>
        <tr>
            <td align="center" style="font-weight:bold; ">
                LAB WORK OVERDUE REPORT</td>
        </tr>
        <tr><td class="msg" align="center"><asp:Label ID="lblMessage" runat="server"></asp:Label></td></tr>
        <tr></tr>
        <tr><td style="text-align:left"><span style="background-color:#F07E67;">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</span>&nbsp; <b>Time taken beyond TAT</b></td></tr>
        <tr><td style="text-align:left"><span style="background-color:#7AD658;">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</span>&nbsp; <b>Time taken within TAT</b></td></tr>
        <tr><td style="text-align:right">No. of Test Done : <b><span id="spnTotalTest" runat="server"></span></b></td></tr>
        <tr><td style="text-align:right">No. of Test In TAT : <b><span id="spnTotalTestInTAT" runat="server"></span></b></td></tr>
        <tr><td style="text-align:right">No. of Test Beyond TAT : <b><span id="spnTotalTestBeyondTAT" runat="server"></span></b></td></tr>
        <tr><td align="center">
        <div id="dvData" runat="server">
        </div>
        </td></tr>
        </table>
    </center>
    </div>
    </form>
</body>
</html>
