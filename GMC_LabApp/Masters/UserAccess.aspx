<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="UserAccess.aspx.cs" Inherits="Masters_UserAccess" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
<div align="center">
<table style="width:100%; clear:both">
<tr><td class="heading">USER RIGHTS EDIT</td></tr>
<tr><td class="msg">
    <asp:Label ID="lblMessage" runat="server" Text="" ></asp:Label>
    </td></tr>
<tr><td align="center">

<table  style="text-align:left">
<tr><td style="text-align:right">Username</td><td>:</td>
<td ><asp:TextBox ID="txtUsername" runat="server" CssClass="txtBox"></asp:TextBox>
    </td><td >
            <asp:Button ID="btnSearch" runat="server" Text="Search" class="btn" onclick="btnSearch_Click" />
        </td></tr>
        </table>
        <table >
        <tr><td class="for-ie" align="center"  >
          <asp:Repeater ID="rptUser"  runat="server" onitemcommand="rptUser_ItemCommand">
       <HeaderTemplate>
       <table rules="all" border="none" cellspacing="0">
       <tr>
       <th style="width:150px; " >First Name</th>
       <th style="width:150px"  >Last Name</th>
        <th style="width:150px"  >Username</th>
        <th>&nbsp;</th>
       </tr>
       </HeaderTemplate>
       <ItemTemplate>
       <tr><td style="text-align:left"><%# Eval("fname") %>
       </td>
       <td style="text-align:left">
       <%# Eval("lname") %>
         </td>
         <td style="text-align:left">
         <%# Eval("adminid") %>
         </td>
         <td>
             <asp:LinkButton ID="lnkSelect" runat="server" CommandName="Select" CommandArgument='<%# Eval("adminid") %>' >Select</asp:LinkButton>
         </td>
         </tr>
       </ItemTemplate>
       <FooterTemplate>
       </table>
       </FooterTemplate>
       </asp:Repeater>
        </td></tr>
</table>

</td></tr>

<tr><td align="center">
    <asp:Panel ID="pnlFiles" runat="server" Visible="false">
     <table style="width:80%">
    <tr><th style="width:25%">MASTERS</th><th style="width:25%">TRANSACTIONS</th><th style="width:25%">REPORTS</th><th style="width:25%">BLOOD BANK</th></tr>
    
    <tr><td valign="top">
     <asp:Repeater ID="rptMaster" runat="server" onitemdatabound="rptDataBound">
   <HeaderTemplate>
   <table style="border:1px solid silver; width:100%" rules="all" cellspacing="0">
   <tr><th>File Name</th><th style="width:30px">Select</th></tr>
   </HeaderTemplate>
   <ItemTemplate>
   <tr><td><%# Eval("FileName") %></td><td>
       <asp:HiddenField ID="hdFileId" runat="server" Value='<%# Eval("FileId") %>' />
       <asp:CheckBox ID="chkSelect" runat="server" /> </td></tr>
   </ItemTemplate>
   <FooterTemplate>
   </table>
   </FooterTemplate>
   </asp:Repeater>
    </td>
    <td valign="top">
       <asp:Repeater ID="rptTransaction" runat="server" onitemdatabound="rptDataBound">
   <HeaderTemplate>
   <table style="border:1px solid silver; width:100%" rules="all" cellspacing="0">
   <tr><th>File Name</th><th style="width:30px">Select</th></tr>
   </HeaderTemplate>
   <ItemTemplate>
   <tr><td><%# Eval("FileName") %></td><td>
       <asp:HiddenField ID="hdFileId" runat="server" Value='<%# Eval("FileId") %>' />
       <asp:CheckBox ID="chkSelect" runat="server" /> </td></tr>
   </ItemTemplate>
   <FooterTemplate>
   </table>
   </FooterTemplate>
   </asp:Repeater>
    </td>
    <td valign="top">
       <asp:Repeater ID="rptReport" runat="server" onitemdatabound="rptDataBound">
   <HeaderTemplate>
   <table style="border:1px solid silver; width:100%" rules="all" cellspacing="0">
   <tr><th>File Name</th><th style="width:30px">Select</th></tr>
   </HeaderTemplate>
   <ItemTemplate>
   <tr><td><%# Eval("FileName") %></td><td>
       <asp:HiddenField ID="hdFileId" runat="server" Value='<%# Eval("FileId") %>' />
       <asp:CheckBox ID="chkSelect" runat="server" /> </td></tr>
   </ItemTemplate>
   <FooterTemplate>
   </table>
   </FooterTemplate>
   </asp:Repeater>
    </td>
     <td valign="top">
       <asp:Repeater ID="rptBloodBank" runat="server" onitemdatabound="rptDataBound">
   <HeaderTemplate>
   <table style="border:1px solid silver; width:100%" rules="all" cellspacing="0">
   <tr><th>File Name</th><th style="width:30px">Select</th></tr>
   </HeaderTemplate>
   <ItemTemplate>
   <tr><td><%# Eval("FileName") %></td><td>
       <asp:HiddenField ID="hdFileId" runat="server" Value='<%# Eval("FileId") %>' />
       <asp:CheckBox ID="chkSelect" runat="server" /> </td></tr>
   </ItemTemplate>
   <FooterTemplate>
   </table>
   </FooterTemplate>
   </asp:Repeater>
    </td>
    </tr>
  <tr><td colspan="3" align="center" style="padding-top:15px"><asp:Button ID="btnSave" runat="server" Text="Save" class="btn" 
                onclick="btnSave_Click" />
      <asp:HiddenField ID="hdUserId" runat="server" />
      </td></tr>
   </table>
    </asp:Panel>
   
</td></tr>
</table>
</div>
</asp:Content>

