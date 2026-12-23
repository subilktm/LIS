<%@ Page Language="C#" AutoEventWireup="true" CodeFile="WorkStatusReportPrint.aspx.cs" Inherits="Reports_WorkStatusReportPrint" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="X-UA-Compatible" content="IE=EmulateIE8" />
    <link href="../Style/MyStyle.css"rel="stylesheet" type="text/css" />
    <link href="../Style/lab_master.css" rel="stylesheet" type="text/css" />
    <title></title>
    <script type="text/jscript">
        function openwindow(id) {
            var hdVisitType = document.getElementById(id.replace('lnkView', 'hdPType'));
            var hdVisitId = document.getElementById(id.replace('lnkView', 'hdVisitNo'));
            var sub = document.getElementById('<%= hdSubDept.ClientID %>');
            var width = screen.width - 200;
            var height = screen.height - 200;
            window.open('WorkStatusReportServices.aspx?PType=' + hdVisitType.value + '&Vid=' + hdVisitId.value + '&sub=' + sub.value, 'MyHandle', 'left=100,top=100,width=' + width + ',height=' + height + ',scrollbars=1');
            return false;
        }
    </script>
    
</head>
<body>
    <form id="form1" runat="server">
    <div style="width:100%; text-align:center" class="text">
    <table style="width:100%">
    <tr><td><h2>Thumbay Lab</h2></td></tr>
    <tr><td></td></tr>
    <tr><td class="heading">LAB WORK STATUS REPORT</td></tr>
    <tr>
    <td>
    <table style="width:100%;" cellspacing="0" class="tblrpt">
   <tr>
    <th style="width:50px">SL No</th>
    <th style="width:100px">Hosp No</th>
    <th style="width:100px"><asp:Label ID="lblVisitNoHd" runat="server" Text="Visit No"></asp:Label></th>
<%--    <th style="width:100px">Approved On</th>--%>
    <th>Patient Name</th>
    <th style="width:70px">Services Requested</th>
    <th style="width:70px">Services Approved</th>
    <th style="width:70px">Result Entered</th>
    <th style="width:70px">Result Verified</th>
    <th style="width:70px">Result Printed</th>
    <th style="width:50px">&nbsp;</th></tr>
    <asp:Repeater ID="rptRequest" runat="server" 
            onitemdatabound="rptRequest_ItemDataBound">
    <ItemTemplate>
    <tr>
    <td> <%# Container.ItemIndex + 1 %>
     <asp:HiddenField ID="hdPType" runat="server" Value='<%# Eval("VisitType") %>' />
     <asp:HiddenField ID="hdVisitNo" runat="server" Value='<%# Eval("VisitNo") %>' />
    </td>
    <td><%# Eval("PatientNo")%></td><td><%# Eval("VisitNo")%></td>
    <td style="text-align:left"><%# Eval("PatientName")%></td><td><%# Eval("Requested")%></td>
    <td><%# Eval("Approved")%></td><td><%# Eval("Verified")%></td><td><%# Eval("HODVerified")%></td>
    <td><%# Eval("Printed")%></td>
    <td><asp:LinkButton ID="lnkView" runat="server" OnClientClick="openwindow(this.id); return false;">View</asp:LinkButton></td>
    </tr>
    </ItemTemplate>
    </asp:Repeater>
    <tr style="background-color:Silver"><td colspan="4" style="text-align:center"><b>Total</b> </td>
    <td>
    <b><asp:Label ID="lblRequestTot" runat="server"></asp:Label></b>
    </td>
    <td>
    <b><asp:Label ID="lblApproveTot" runat="server"></asp:Label></b>
    </td><td>
    <b><asp:Label ID="lblResultEnteredTot" runat="server"></asp:Label></b>
    </td><td>
    <b><asp:Label ID="lblResultVerifyTot" runat="server"></asp:Label></b>
    
    </td><td>
    <b><asp:Label ID="lblPrintTot" runat="server"></asp:Label></b>
    </td>
    </tr>
    </table>
    
    </td>
    </tr>
    </table>
    
    </div>
    <asp:HiddenField ID="hdLocation" runat="server" />
    <asp:HiddenField ID="hdSubDept" runat="server" />
    </form>
</body>
</html>
