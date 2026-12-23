<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="BBankWorkListReport.aspx.cs" Inherits="BloodBank_BBankWorkListReport" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
<div align="center" style="width:100%;">
<table style="width:100%;">
<tr><td class="heading">LAB WORK STATUS REPORT(BLOOD BANK)</td></tr>
<tr><td class="msg"><asp:Label ID="lblMessage" runat="server"></asp:Label></td></tr>
<tr><td align="center">
<table>
<tr>
<td><b>Date</b></td><td>:</td><td>
    <asp:TextBox ID="txtFromDate" runat="server" CssClass="txtBox"></asp:TextBox>
    <cc1:CalendarExtender ID="calFromDate" runat="server" CssClass="MyCalendar" 
        TargetControlID="txtFromDate">
    </cc1:CalendarExtender>
    </td>
    <td>
    <asp:Button ID="btnView" runat="server" Text="View" class="btn"  
            OnClientClick="return validate();" onclick="btnView_Click" />
    </td>
</tr>
</table>
<asp:GridView ID="gvRequests" runat="server" Font-Size="12px" BorderColor="#222222" BorderStyle="Solid" BorderWidth="1px" AutoGenerateColumns="False" Width="90%"
                                    >
                                    <Columns>
                                        <asp:TemplateField HeaderText="Sl No." >
                                        <ItemTemplate>
                                        <%#Container.DataItemIndex + 1%>
                                        </ItemTemplate>
                                         <ItemStyle HorizontalAlign="Center" Width="70px" />
                                        </asp:TemplateField>
                                         <asp:BoundField ItemStyle-Width="150px" ItemStyle-HorizontalAlign="Center" 
                                            DataField="RequiredOn" HeaderText="Required On"
                                            HtmlEncode="false" DataFormatString="{0:dd/MM/yyyy hh:mm:ss tt}" >
                                        <ItemStyle HorizontalAlign="Center" Width="150px" />
                                        </asp:BoundField>
                                        <asp:BoundField ItemStyle-Width="100px" ItemStyle-HorizontalAlign="Center"  
                                            DataField="HospitalNumber" HeaderText="Hospital No." >
                                        <ItemStyle HorizontalAlign="Center" Width="100px" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="PName" HeaderText="Patient Name" 
                                            ItemStyle-HorizontalAlign="Left" >
                                        <ItemStyle HorizontalAlign="Left" />
                                        </asp:BoundField>

                                        <asp:TemplateField HeaderText="A POSITIVE">
                                            <ItemTemplate>
                                                <asp:Label ID="LblAP" runat="server" Text='<%# Bind("[A POSITIVE]") %>'></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" Width="75px" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="A NEGATIVE">
                                            <ItemTemplate>
                                                <asp:Label ID="LblAN" runat="server" Text='<%# Bind("[A NEGATIVE]") %>'></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" Width="75px" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="B POSITIVE">
                                            <ItemTemplate>
                                                <asp:Label ID="LblBP" runat="server" Text='<%# Bind("[B POSITIVE]") %>'></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" Width="75px" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="B NEGATIVE">
                                            <ItemTemplate>
                                                <asp:Label ID="LblBN" runat="server" Text='<%# Bind("[B NEGATIVE]") %>'></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" Width="75px" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="AB POSITIVE">
                                            <ItemTemplate>
                                                <asp:Label ID="LblABP" runat="server" Text='<%# Bind("[AB POSITIVE]") %>'></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" Width="75px" />
                                        </asp:TemplateField>
                                         <asp:TemplateField HeaderText="AB NEGATIVE">
                                            <ItemTemplate>
                                                <asp:Label ID="LblABN" runat="server" Text='<%# Bind("[AB NEGATIVE]") %>'></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" Width="75px" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="O POSITIVE">
                                            <ItemTemplate>
                                                <asp:Label ID="LblOP" runat="server" Text='<%# Bind("[O POSITIVE]") %>'></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" Width="75px" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="O NEGATIVE">
                                            <ItemTemplate>
                                                <asp:Label ID="LblON" runat="server" Text='<%# Bind("[O NEGATIVE]") %>'></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" Width="75px" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Status in SBB">
                                            <ItemTemplate>
                                                <asp:Label ID="LblStstus" runat="server" Text='<%# Bind("SampleExist") %>'></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" Width="75px" />
                                        </asp:TemplateField>
                                    </Columns>
                                    <EmptyDataTemplate>
                                    <asp:Label ID="lblMss" Text="No details available for the selected Date" runat="server" ForeColor="Red" Font-Bold="true"></asp:Label>
                                    </EmptyDataTemplate>
                                    <EmptyDataRowStyle HorizontalAlign="Center" Width="250px" />
                                    
                                </asp:GridView>

</td>
</tr>
</table>
</div>
</asp:Content>

