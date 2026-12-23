<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Login.aspx.cs" Inherits="Login" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="X-UA-Compatible" content="IE=EmulateIE9" />
    <title>Thumbay Labs</title>
    <link href="Style/diagnostics.css" rel="stylesheet" type="text/css" />
    <link href="images/favicon.png" rel="shortcut icon" type="image/x-icon" />
    <!--[if IE 9 ]> 
<style>
    .text_area {
        padding-top:5px!important; height:18px!important;
    }
</style>
<![endif]-->
    <script type="text/javascript">
        function validate() {
            var uid = document.getElementById('<%= txtUN.ClientID %>');
            var pwd = document.getElementById('<%= txtPWD.ClientID %>');
            if (uid.value == '') {
                alert('Please enter User Id');
                uid.focus();
                return false;
            }
            if (pwd.value == '') {
                alert('Please enter Password');
                pwd.focus();
                return false;
            }
        }
    </script>
    <style type="text/css">
        
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <div class="outer">
        <div class="header">
            <div class="logo">
                <a href="#" target="_blank">
                    <img src="images/Thumbay_Lab_logo.png" alt="" /></a></div>
            <div class="top_icon">
                <div class="thumbay_logo">
                    <a href="http://www.thumbay.com/" target="_blank">
                        <img src="Image/thumbay_logo.jpg" alt="" /></a></div>
            </div>
        </div>
        <div class="main">
            <div class="main_section">
                <div class="banner">
                    <img src="images/banner.jpg" /></div>
                <div class="diagnostics">
                    <div class="heading">
                        Thumbay Labs</div>
                    <div class="contant">
                        Thumbay Labs has been launched as a part of Thumbay Group's strategic expansion
                        plan. The Group started by Mr. Thumbay Moideen in 1998 has developed into a conglomerate
                        having multiple business activities and operations spread across the globe with
                        medical education as the flagship business. The Group operates in 13 different sectors
                        with over 2200 employees of different nationalities.</div>
                </div>
                <div class="form">
                    <div class="heading">
                        <h1>
                            Sign-in to your account</h1>
                    </div>
                    <table width="342" border="0" cellspacing="0" cellpadding="0" style="padding-top: 8px">
                        <tr>
                            <td class="name" style="margin-top: 12px">
                                Username :
                            </td>
                            <td width="282" style="padding-top: 5px">
                                <label>
                                    <asp:TextBox ID="txtUN" runat="server" CssClass="text_area"></asp:TextBox>
                                </label>
                            </td>
                        </tr>
                        <tr>
                            <td class="name" style="margin-top: 10px">
                                Password :
                            </td>
                            <td style="padding-top: 4px">
                                <label>
                                    <asp:TextBox ID="txtPWD" runat="server" TextMode="Password" CssClass="text_area"></asp:TextBox>
                                </label>
                            </td>
                        </tr>
                        <tr>
                            <td class="name" style="margin-top: 3px">
                                Location :
                            </td>
                            <td style="padding-top: 3px; padding-left: 10px">
                                <asp:Label ID="lblBranchName" ForeColor="#222222" Font-Bold="true" runat="server"
                                    Text="Dubai"> </asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td> 
                                &nbsp;
                            </td>
                            <td align="right">
                                <asp:Button ID="btnLogin" Text="Login" runat="server" OnClick="btnLogin_Click" class="btn"
                                    OnClientClick="return validate();" CssClass="btn" />
                            </td>
                        </tr>
                    </table>
                </div>
                <div class="footer effect2">
                    <%--<div class="copy_right">P.O. Box 4184 Ajman, United Arab Emirates, Tel : +971 6 7463333, Fax: +971 6 7464444, Email : <a href="mailto: Thumbaychospital@ac.ae"> ThumbayHospital@ac.ae<br />
  </a>©All Rights Reserved - Thumbay Lab </div>
</div>
                    --%>
                    <div class="copy_right">
                        P.O.Box:
                        <asp:Label ID="lblPoBoxNo" runat="server" Text="48450"></asp:Label>,
                        <asp:Label ID="lblBranch" runat="server" Text="Dubai"></asp:Label>, Tel:
                        <asp:Label ID="lblPhoneNo" runat="server" Text="+97146030555"></asp:Label>; Fax:<asp:Label
                            ID="lblFax" runat="server" Text="+971 7464444"></asp:Label>, E-mail:<asp:Label ID="lblEmail"
                                runat="server" Text="gmchrc@gmail.com"></asp:Label>, Website :
                        <asp:Label ID="lblWeb" runat="server" Text="www.thumbayhospital.com"></asp:Label><br />
                        &copy; All Rights Reserved - Thumbay Group
                    </div>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
