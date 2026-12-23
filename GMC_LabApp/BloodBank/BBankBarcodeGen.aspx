<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="BBankBarcodeGen.aspx.cs" Inherits="BloodBank_BBankBarcodeGen" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript">
        function openwindow(id) {
            var hdVisitType = document.getElementById(id.replace('lnkView', 'hdVisitType'));
            var hdVisitId = document.getElementById(id.replace('lnkView', 'hdVisitId'));
            var width = screen.width - 200;
            var height = screen.height - 200;
            window.open('GenerateBarcode.aspx?PType=' + hdVisitType.value + '&Vid=' + hdVisitId.value, 'MyHandle', 'left=100,top=100,width=' + width + ',height=' + height + ',scrollbars=1');
            return false;
        }
    </script>
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <div align="center">
        <table style="width: 100%;">
            <tr>
                <td class="heading">
                    APPROVE BLOOD TEST REQUEST
                </td>
            </tr>
            <tr>
                <td class="msg">
                    <asp:Label ID="lblMessage" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td align="center">
                    <table style="text-align: left">
                        <tr>
                            <td>
                                <b>Hospital No</b>
                            </td>
                            <td>
                                <b>
                                    <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                                        <ContentTemplate>
                                            <asp:Label ID="lblVisitNo" Text="Visit No" runat="server"></asp:Label>
                                        </ContentTemplate>
                                        <Triggers>
                                            <asp:AsyncPostBackTrigger ControlID="ddlPatientType" EventName="SelectedIndexChanged" />
                                        </Triggers>
                                    </asp:UpdatePanel>
                                </b>
                            </td>
                            <td>
                                <b>
                                    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                        <ContentTemplate>
                                            <asp:Label ID="lblVisitDt" Text="Visit Date" runat="server"></asp:Label>
                                        </ContentTemplate>
                                        <Triggers>
                                            <asp:AsyncPostBackTrigger ControlID="ddlPatientType" EventName="SelectedIndexChanged" />
                                        </Triggers>
                                    </asp:UpdatePanel>
                                </b>
                            </td>
                            <td>
                                <b>Patient Type</b>
                            </td>
                            
                        </tr>
                        <tr>
                            <td>
                                <asp:TextBox ID="txtHospNo" runat="server" CssClass="txtBox"></asp:TextBox>
                                <cc1:FilteredTextBoxExtender ID="flHospNo" runat="server" FilterType="Numbers" TargetControlID="txtHospNo">
                                </cc1:FilteredTextBoxExtender>
                            </td>
                            <td>
                                <asp:TextBox ID="txtVisitNo" runat="server" CssClass="txtBox"></asp:TextBox>
                                <cc1:FilteredTextBoxExtender ID="flVisitNo" runat="server" FilterType="Numbers" TargetControlID="txtVisitNo">
                                </cc1:FilteredTextBoxExtender>
                            </td>
                            <td>
                                <asp:TextBox ID="txtVisitDt" runat="server" CssClass="txtBox"></asp:TextBox>
                                <cc1:CalendarExtender ID="calVisitDt" runat="server" TargetControlID="txtVisitDt"
                                    CssClass="MyCalendar">
                                </cc1:CalendarExtender>
                            </td>
                            <td>
                                <asp:DropDownList ID="ddlPatientType" runat="server" CssClass="txtBox" OnSelectedIndexChanged="ddlPatientType_SelectedIndexChanged"
                                    AutoPostBack="true">
                                    <asp:ListItem Text="Inpatient" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="Outpatient" Value="2" Selected="True"></asp:ListItem>
                                    <asp:ListItem Text="Direct Patient" Value="3"></asp:ListItem>
                                </asp:DropDownList>
                            </td>
                            <td>
                                <asp:Button ID="btnSearch" runat="server" Text="Search" class="btn" OnClick="btnSearch_Click" />
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td align="center">
                    <div style="max-height: 600px; overflow: auto;">
                        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                            <ContentTemplate>
                                <asp:GridView ID="gvRequests" runat="server" CssClass="grid-view" BorderColor="#222222" BorderStyle="Solid" BorderWidth="1px" AutoGenerateColumns="False" Width="90%"
                                    OnRowDataBound="gvRequests_RowDataBound">
                                    <Columns>
                                        <asp:BoundField ItemStyle-Width="100px" ItemStyle-HorizontalAlign="Center"  DataField="hospno" HeaderText="Hospital No" />
                                        <asp:BoundField DataField="visitid" ItemStyle-HorizontalAlign="Center" HeaderText="PVR No" ItemStyle-Width="75px" />
                                        <asp:BoundField ItemStyle-Width="85px" ItemStyle-HorizontalAlign="Center" DataField="visitdate" HeaderText="Visit Date"
                                            DataFormatString="{0:dd-MM-yyyy}" />
                                        <asp:BoundField DataField="PatientName" HeaderText="Patient Name" ItemStyle-HorizontalAlign="Left" />
                                        <asp:BoundField DataField="Room" HeaderText="Room" ItemStyle-HorizontalAlign="Left"
                                            ItemStyle-Width="100px" />
                                        <asp:BoundField ItemStyle-Width="250px" DataField="Company" HeaderText="Company"
                                            ItemStyle-ForeColor="Green" ItemStyle-Font-Bold="true" ItemStyle-HorizontalAlign="Left" />
                                        <asp:TemplateField ItemStyle-Width="30px">
                                            <ItemTemplate>
                                                <asp:HiddenField ID="hdVisitType" Value='<%#Eval("ptype") %>' runat="server" />
                                                <asp:HiddenField ID="hdVisitId" Value='<%#Eval("visitid") %>' runat="server" />                                               
                                                <asp:LinkButton ID="lnkView" runat="server" CommandArgument='<%# Eval("ptype") %>'
                                                    OnClientClick="openwindow(this.id); return false;">View</asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </ContentTemplate>
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="btnSearch" EventName="Click" />
                                <asp:AsyncPostBackTrigger ControlID="ddlPatientType" EventName="SelectedIndexChanged" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </div>
                </td>
            </tr>
        </table>
    </div>
</asp:Content>

