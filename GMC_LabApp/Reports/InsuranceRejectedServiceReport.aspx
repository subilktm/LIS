<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true"
    CodeFile="InsuranceRejectedServiceReport.aspx.cs" Inherits="Reports_InsuranceRejectedServiceReport" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript">
        function validate() {
            var frmdt = document.getElementById('<%= txtFromDate.ClientID %>');
            var todt = document.getElementById('<%= txtToDate.ClientID %>');
            var status = document.getElementById('<%= ddlStatus.ClientID %>');
            var hno = document.getElementById('<%= txtHospNo.ClientID %>').value;
            var width = screen.width - 200;
            var height = screen.height - 200;
            if (document.getElementById('<%= txtHospNo.ClientID %>').value == '')
            hno = "0"; 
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
            window.open('InsuranceRejectedServiceReportPrint.aspx?fdt=' + frmdt.value + '&tdt=' + todt.value + '&ptype=0&hno=' + hno + '&status=' + status.value, 'statusrpt', 'left=100,top=100,width=' + width + ',height=' + height + ',scrollbars=1');
            return false;
        }
    </script>
    <asp:ScriptManager ID="ScriptManager2" runat="server">
    </asp:ScriptManager>
    <div align="center" style="width: 100%;">
        <table style="width: 100%;">
            <tr>
                <td class="heading">
                    Lab Test -Insurance Rejected Services Report
                </td>
            </tr>
            <tr>
                <td class="msg">
                    <asp:Label ID="Label1" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td align="center">
                    <table style="text-align: left">
                        <tr>
                            <td style="text-align: center">
                                <b>From Date</b>
                            </td>
                            <td style="text-align: center">
                                <b>To Date</b>
                            </td>
                            <td style="text-align: center">
                                <b>Hospital No</b>
                            </td>
                            <td>
                                <b>Status</b>
                            </td>
                           <%-- <td>
                                <b>Patient Type</b>
                            </td>--%>
                            <td style="width: 100px">
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:TextBox ID="txtFromDate" runat="server" CssClass="txtBox"></asp:TextBox>
                                <cc1:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtFromDate"
                                    CssClass="MyCalendar">
                                </cc1:CalendarExtender>
                            </td>
                            <td>
                                <asp:TextBox ID="txtToDate" runat="server" CssClass="txtBox"></asp:TextBox>
                                <cc1:CalendarExtender ID="CalendarExtender2" runat="server" TargetControlID="txtToDate"
                                    CssClass="MyCalendar">
                                </cc1:CalendarExtender>
                            </td>
                            <td>
                                <asp:TextBox ID="txtHospNo" runat="server" CssClass="txtBox"></asp:TextBox>
                                <cc1:FilteredTextBoxExtender ID="flHospNo" runat="server" FilterType="Numbers" TargetControlID="txtHospNo">
                                </cc1:FilteredTextBoxExtender>
                            </td>
                            <td>
                                <asp:DropDownList ID="ddlStatus" runat="server" CssClass="txtBox">
                                    <asp:ListItem Value="0">Select</asp:ListItem>
                                    <asp:ListItem Value="1">Discard Sample</asp:ListItem>
                                    <asp:ListItem Value="2">Self-Pay</asp:ListItem>
                                </asp:DropDownList>
                            </td>
                          <%--  <td>
                                <asp:DropDownList ID="ddlPatientType" runat="server" CssClass="txtBox">
                                    <asp:ListItem Text="Inpatient" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="Outpatient" Value="2" Selected="True"></asp:ListItem>
                                    <asp:ListItem Text="Direct Patient" Value="3"></asp:ListItem>
                                </asp:DropDownList>
                            </td>--%>
                            <td>
                                <asp:Button ID="Button1" runat="server" Text="Search" class="btn" OnClientClick="return validate();" />
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td>
                    &nbsp;
                </td>
            </tr>
            <tr>
                <td>
                    &nbsp;
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
