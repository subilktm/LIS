<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="WorkStatusReport.aspx.cs" Inherits="Reports_WorkStatusReport" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script type="text/javascript">
     function validate() {
         var frmdt = document.getElementById('<%= txtFromDate.ClientID %>');
         var todt = document.getElementById('<%= txtToDate.ClientID %>');
         var ptype = document.getElementById('<%= ddlPatientType.ClientID %>');
         var hno = document.getElementById('<%= txtHospNo.ClientID %>');
         var vno = document.getElementById('<%= txtVisitNo.ClientID %>');
         var lid = document.getElementById('<%= txtLabId.ClientID %>');
         var rtype = document.getElementById('<%= ddlResultType.ClientID %>');
         var subdept =  document.getElementById('<%= ddlSubDepartment.ClientID %>');
         var bar = document.getElementById('<%= txtBarcode.ClientID %>');
         var width = screen.width - 200;
         var height = screen.height - 200;
         if (frmdt.value == '') {
             alert("Please select From Date..");
             frmdt.focus();
             return false;
         }
         if (todt.value == '') {
             alert("Please select To Date..");
             todt.focus();
             return false;
         }
         var dateParts = frmdt.value.split("/");
         var dtFrom = new Date(dateParts[2], dateParts[0] - 1, dateParts[1]);
         dateParts = todt.value.split("/");
         var dtTo = new Date(dateParts[2], dateParts[0] - 1, dateParts[1]);
         if (dtFrom > dtTo) {
             alert("To Date should be greater than From Date..");
             frmdt.focus();
             return false;
         }
         window.open('WorkStatusReportPrint.aspx?fdt=' + frmdt.value + '&tdt=' + todt.value + '&ptype=' + ptype.value + '&hno=' + hno.value + '&vno=' + vno.value
         + '&lid=' + lid.value + '&rtype=' + rtype.value + '&subdep=' + subdept.value + '&bar=' + bar.value, 'statusrpt', 'left=100,top=100,width=' + width + ',height=' + height + ',scrollbars=1');
         return false;
     }
</script>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <script type="text/javascript" language="javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            if (args.get_error() != undefined) {
                args.set_errorHandled(true);
            }
        }
</script>
<div align="center" style="width:100%;">
<table style="width:100%;">
<tr><td class="heading">LAB WORK STATUS REPORT</td></tr>
<tr><td class="msg"><asp:Label ID="lblMessage" runat="server"></asp:Label></td></tr>
<tr><td align="center">
<table style="text-align:left">
<tr><td colspan="2" style="text-align:center"><b>Approval Date</b></td></tr>
<tr><td style="text-align:center"><b>From Date</b></td>
<td style="text-align:center"><b>To Date</b></td>
<td style="text-align:center"><b>Hospital No</b></td>
<td style="text-align:center"><b>
<asp:UpdatePanel ID="UpdatePanel3" runat="server">
    <ContentTemplate>
<asp:Label ID="lblVisitNo" Text="Visit No" runat="server"></asp:Label>
</ContentTemplate>
 <Triggers>
    <asp:AsyncPostBackTrigger ControlID="ddlPatientType" EventName="SelectedIndexChanged" />
    </Triggers>
</asp:UpdatePanel>
</b></td>
<td><b>Barcode</b></td>
<td style="text-align:center"><b>Lab Id</b></td>
<td style="width:250px"></td>
</tr>
<tr>
<td><asp:TextBox ID="txtFromDate" runat="server" CssClass="txtBox"></asp:TextBox>
   <cc1:calendarextender ID="calFromDate" runat="server" TargetControlID="txtFromDate" CssClass="MyCalendar" >
   </cc1:calendarextender></td>
<td><asp:TextBox ID="txtToDate" runat="server" CssClass="txtBox"></asp:TextBox>
   <cc1:calendarextender ID="calToDate" runat="server" TargetControlID="txtToDate" CssClass="MyCalendar" >
   </cc1:calendarextender></td>
<td><asp:TextBox ID="txtHospNo" runat="server" CssClass="txtBox"></asp:TextBox>
    <cc1:filteredtextboxextender ID="flHospNo" runat="server" FilterType="Numbers" TargetControlID="txtHospNo">
    </cc1:filteredtextboxextender></td>
    <td><asp:TextBox ID="txtVisitNo" runat="server" CssClass="txtBox"></asp:TextBox>
    <cc1:filteredtextboxextender ID="flVisitNo" runat="server" FilterType="Numbers" TargetControlID="txtVisitNo">
    </cc1:filteredtextboxextender></td>
    <td><asp:TextBox ID="txtBarcode" runat="server" CssClass="txtBox"></asp:TextBox></td>
    <td>
    <asp:TextBox ID="txtLabId" runat="server" CssClass="txtBox" Width="120px"></asp:TextBox>
    <cc1:FilteredTextBoxExtender ID="flLabId" runat="server" FilterType="Numbers" TargetControlID="txtLabId">
    </cc1:FilteredTextBoxExtender>
   
    </td>
    <td>
        <asp:Button ID="btnSearch" runat="server" Text="Search" class="btn"  
            OnClientClick="return validate();" /></td>
</tr>

                <tr><td colspan="2"><b>Status</b></td><td colspan="3"><b>Department</b></td><td><b>Patient Type</b></td></tr>
                <tr>
                <td colspan="2">
    <asp:DropDownList ID="ddlResultType" 
            runat="server" CssClass="txtBox" 
            onselectedindexchanged="ddlPatientType_SelectedIndexChanged" AutoPostBack="true">
    <asp:ListItem Text="All" Value="0"></asp:ListItem>
     <asp:ListItem Text="Verification Pending" Value="2"></asp:ListItem>
     <asp:ListItem Text="HOD Verification pending" Value="3"></asp:ListItem>
      <asp:ListItem Text="Print Pending" Value="4"></asp:ListItem>
    </asp:DropDownList>
                </td>
<td colspan="3">
    <asp:DropDownList ID="ddlSubDepartment" runat="server" CssClass="txtBox" Width="100%"></asp:DropDownList>
                    </td><td> <asp:DropDownList ID="ddlPatientType" 
            runat="server" CssClass="txtBox" 
            onselectedindexchanged="ddlPatientType_SelectedIndexChanged" AutoPostBack="true">
    <asp:ListItem Text="Inpatient" Value="1"></asp:ListItem>
    <asp:ListItem Text="Outpatient" Value="2" Selected="True"></asp:ListItem>
     <asp:ListItem Text="Direct Patient" Value="3"></asp:ListItem>
    </asp:DropDownList></td></tr>

</table>

</td></tr>
<tr><td>&nbsp;</td></tr>
<tr><td>&nbsp;</td></tr>
</table>
</div>

</asp:Content>

