<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="ChangePassword.aspx.cs" Inherits="Masters_ChangePassword" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div align="center">
<script type="text/javascript">
    function validate() {
        var oldPwd = document.getElementById('<%= txtOldPassword.ClientID %>');
        var newPwd = document.getElementById('<%= txtPassword.ClientID %>');
        var confPwd = document.getElementById('<%= txtConfirmPwd.ClientID %>');
        if (oldPwd.value == '') {
            alert('Please enter old password');
            oldPwd.focus();
            return false;
        }
        if (newPwd.value == '') {
            alert('Please enter new password');
            newPwd.focus();
            return false;
        }
        if (newPwd.value != confPwd.value) {
            newPwd.value = '';
            confPwd.value = '';
            alert('Password and confirm password are not matching');
            newPwd.focus();
            return false;
        }
    }
</script>
<div align="center">

<table  >
    <tr><td colspan="3" class="heading">CHANGE PASSWORD</td></tr>
    <tr><td style="width:200px">Old Password</td><td style="width:5px">:</td><td>
        <asp:TextBox ID="txtOldPassword" runat="server" Width="150px" TextMode="Password" CssClass="txtBox"></asp:TextBox>
        </td></tr>
        <tr><td>New Password</td><td>:</td><td>
        <asp:TextBox ID="txtPassword" runat="server" Width="150px" TextMode="Password" CssClass="txtBox"></asp:TextBox>
            </td></tr>
            <tr><td>Confirm Password</td><td>:</td><td>
                <asp:TextBox ID="txtConfirmPwd" 
                    runat="server" Width="150px" TextMode="Password" CssClass="txtBox"></asp:TextBox></td></tr>
            <tr><td colspan="3" align="center">
                <asp:Button ID="btnSave" runat="server" Text="Save" class="btn" 
                    onclick="btnSave_Click"  OnClientClick="return validate();" />
                </td></tr>
</table>
</div>
</asp:Content>

