<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true"
    CodeFile="WorkOverdueReport.aspx.cs" Inherits="Reports_WorkOverdueReport" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript">
        function validate() {
            var frmdt = document.getElementById('<%= txtFromDate.ClientID %>');
            var todt = document.getElementById('<%= txtToDate.ClientID %>');
            var ptype = document.getElementById('<%= ddlPatientType.ClientID %>');
            var serv = document.getElementById('<%= ddlService.ClientID %>');
            var subdept = document.getElementById('<%= ddlSubDepartment.ClientID %>');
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
            window.open('WorkOverdueReportPrint.aspx?fdt=' + frmdt.value + '&tdt=' + todt.value + '&ptype=' + ptype.value + '&subdep=' + subdept.value
        + '&ser=' + serv.value, 'statusrpt', 'left=100,top=100,width=' + width + ',height=' + height + ',scrollbars=1');
            return false;
        }
     
    </script>
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <div align="center" style="width: 100%;">
        <table class="content-table" cellspacing="0">
            <tr>
                <td class="heading">
                    WORK OVERDUE REPORT
                </td>
            </tr>
            <tr>
                <td class="msg">
                    <asp:Label ID="lblMessage" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td align="center">
                    <table style="padding: 20px 50px; text-align: left">
                        <tr>
                            <td>
                                <b>From Date</b> &nbsp;&nbsp;
                                <img src="../Image/questionmark.jpg" alt="Sample Received Date" style="width: 20px" />
                                    
                            </td>
                            <td>
                                <asp:TextBox ID="txtFromDate" runat="server" CssClass="txtBox"></asp:TextBox>
                                <cc1:CalendarExtender ID="calFromDate" runat="server" TargetControlID="txtFromDate"
                                    CssClass="MyCalendar">
                                </cc1:CalendarExtender>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <b>To Date</b> &nbsp;&nbsp;
                                <img src="../Image/questionmark.jpg" alt="Sample Received Date" style=" width: 19px" />
                            </td>
                            <td>
                                <asp:TextBox ID="txtToDate" runat="server" CssClass="txtBox"></asp:TextBox>
                                <cc1:CalendarExtender ID="calToDate" runat="server" TargetControlID="txtToDate" CssClass="MyCalendar">
                                </cc1:CalendarExtender>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <b>Department</b>
                            </td>
                            <td>
                                <asp:DropDownList ID="ddlSubDepartment" runat="server" CssClass="txtBox" Width="300px"
                                    OnSelectedIndexChanged="ddlSubDepartment_SelectedIndexChanged" AutoPostBack="true">
                                </asp:DropDownList>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <b>Service</b>
                            </td>
                            <td>
                                <asp:UpdatePanel ID="up1" runat="server">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="ddlService" runat="server" CssClass="txtBox" Width="300px">
                                            <asp:ListItem Text="--ALL--" Value="0"></asp:ListItem>
                                        </asp:DropDownList>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="ddlSubDepartment" EventName="SelectedIndexChanged" />
                                    </Triggers>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <b>Patient Type</b>
                            </td>
                            <td>
                                <asp:DropDownList ID="ddlPatientType" runat="server" CssClass="txtBox ddl">
                                    <asp:ListItem Text="--ALL--" Value="0"></asp:ListItem>
                                    <asp:ListItem Text="Inpatient" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="Outpatient" Value="2" Selected="True"></asp:ListItem>
                                    <asp:ListItem Text="Direct Patient" Value="3"></asp:ListItem>
                                </asp:DropDownList>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2" style="text-align: center">
                                <asp:Button ID="btnSearch" runat="server" Text="Search" class="btn" OnClientClick="return validate();" />
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
