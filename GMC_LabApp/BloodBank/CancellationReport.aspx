<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="CancellationReport.aspx.cs" Inherits="BloodBank_CancellationReport" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<asp:ScriptManager runat="server" ID="scptmgr">
            </asp:ScriptManager>
            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                            <ContentTemplate>

             <div align="center">

        <table style="width:500px">
    <tr>
    <td style="text-align:center;width:400"><strong><u>Blood Bank Cancel Report</u></strong></td>
    <td></td>
    </tr>
    <tr>
    <td style="text-align:center;width:400px">
        &nbsp;</td>
        <td></td>
    </tr>
    <tr>
    <td colspan="2" style="text-align:center;width:500px;">
     <table>
                                        <tr>
                                            <td style="width: 100px">
                                                Date From</td>
                                                <td style="width:1px">:</td>
                                            <td style="width: 100px">
                                                <asp:TextBox ID="txtFromDate" runat="server" AutoPostBack="True" 
                                                    CssClass="textboxstyle" onkeydown="javascript: return false;" Width="120px" />
                                                <asp:CalendarExtender ID="cleFromDate" runat="server" CssClass="MyCalendar" 
                                                    Format="MM/dd/yyyy" PopupButtonID="txtFromDate" TargetControlID="txtFromDate" />
                                            </td>
                                            <td>
                                                &nbsp;</td>
                                        </tr>
                                        <tr>
                                            <td style="width: 100px">
                                                Date Till</td>
                                                <td style="width:1px">:</td>
                                            <td style="width: 100px">
                                                <asp:TextBox ID="txtToDate" runat="server" CssClass="textboxstyle" 
                                                    onkeydown="javascript: return false;" Width="120px" />
                                                <asp:CalendarExtender ID="cleToDate" runat="server" CssClass="MyCalendar" 
                                                    Format="MM/dd/yyyy" PopupButtonID="txtToDate" TargetControlID="txtToDate" />
                                            </td>
                                            <td>
                                                &nbsp;</td>
                                        </tr>
                                        <tr>
                                            <td colspan="3" style="text-align:center">
                                                <asp:Button ID="BtnView" runat="server" CssClass="btn" 
                                                    OnClientClick="return valData();" Text="View"  
                                                    onclick="BtnView_Click" />
                                            </td>
                                            <td>
                                                &nbsp;</td>
                                        </tr>
                                    </table>
       </td>
    </tr>
    </table>
           
        
    </div>
     </ContentTemplate></asp:UpdatePanel>
</asp:Content>

