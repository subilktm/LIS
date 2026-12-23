<%@ Page Language="C#"  AutoEventWireup="true" CodeFile="ChangePasswordNew.aspx.cs" Inherits="ChangePasswordNew" Title="Thumaby Lab " %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<link href="MyStyle.css" rel="stylesheet" type="text/css" />
<head id="Head1" runat="server">
    <link href="../Style/lab_master.css" rel="stylesheet" type="text/css" />
    <link href="../Style/MyStyle.css" rel="stylesheet" type="text/css" />
<script src="../Scripts/PasswordValidation.js" javascript" type="text/javascript" ></script>

 <script language="JavaScript" type="text/javascript">


     function validatePwd() {


         //debugger;
         var pw0 = document.getElementById("<%=txtOld.ClientID %>");
         var pw1 = document.getElementById("<%=txtNew.ClientID %>");
         var pw2 = document.getElementById("<%=txtConfirm.ClientID %>");
         var emailid = document.getElementById('<%=TxtEmail_id.ClientID %>');
         var EmpCode = document.getElementById('<%=TxtEmpCode.ClientID %>');

         if (!ValidatePassword(pw0, pw1, pw2)) {
             return false;
         }
         if (!validateEmployeeId(EmpCode)) {
             return false;
         }

         if (!validateEmailID(emailid)) {
             return false;
         }
         return true;

     }




</script>
    <style type="text/css">
        .style1
        {
            height: 14px;
            width: 167px;
        }
        .style2
        {
            width: 167px;
        }
        .style3
        {
            height: 22px;
            width: 167px;
        }
    </style>
</head>
<body class="bground">
    <form id="form1" runat="server">
               <br />
               <br />
               <center>
    <table cellspacing="0" style="border: 1px solid #d2b48c; width: 609px; text-align: left;">
        <tr>
            <td class="heading" colspan="5" 
                style="font-weight: bolder; height: 26px; background-color: #d2b48c" 
                align="center">
                Change Password</td>
        </tr>
        <tr>
            <td style="width: 53px; height: 14px">
            </td>
            <td class="style1">
            </td>
            <td style="width: 1px; height: 14px">
            </td>
            <td style="width: 218px; height: 14px">
            </td>
            <td style="width: 218px; height: 14px">
                &nbsp;</td>
        </tr>
        <tr>
            <td style="width: 53px">
            </td>
            <td style="font-weight: bolder;" class="style2">
                User Name</td>
            <td style="width: 1px">
                :</td>
            <td style="width: 218px">
                <asp:Label ID="lblUserId" runat="server" Font-Bold="True"></asp:Label></td>
            <td style="width: 218px" align="right"> <a runat="server" id="Ref_logout" href="Default.aspx"> Login</a>
                &nbsp;</td>
        </tr>
        <tr>
            <td style="width: 53px">
            </td>
            <td style="font-weight: bold;" class="style2">
                Current Password</td>
            <td style="width: 1px">
                :</td>
            <td style="width: 218px">
                <asp:TextBox ID="txtOld" runat="server" CssClass="textboxstyle" TextMode="Password" ValidationGroup="x"></asp:TextBox>
                </td>
            <td style="width: 218px">
                &nbsp;</td>
        </tr>
        <tr style="color: #000000">
            <td style="font-weight: bold; width: 53px; height: 22px">
            </td>
            <td style="font-weight: bold; " class="style3">
                New Password</td>
            <td style="width: 1px; height: 22px;">
                :</td>
            <td style="width: 218px; height: 22px;">
                <asp:TextBox ID="txtNew" runat="server" CssClass="textboxstyle" TextMode="Password" ValidationGroup="x"></asp:TextBox>
                </td>
            <td style="width: 218px; height: 22px;">
                <asp:Label ID="lbl_password" runat="server" Visible="false"  Text="  one number and one special character (!@#$%^&*)" ForeColor="Red"></asp:Label>
                </td>
        </tr>
        <tr>
            <td style="width: 53px">
            </td>
            <td style="font-weight: bold;" class="style2">
                Confirm Password</td>
            <td style="width: 1px">
                :</td>
            <td style="width: 218px">
                <asp:TextBox ID="txtConfirm" runat="server" CssClass="textboxstyle" TextMode="Password" ValidationGroup="x"></asp:TextBox>
                </td>
            <td style="width: 218px">
                &nbsp;</td>
        </tr>
         <tr>
            <td style="width: 53px">
            </td>
            <td style="font-weight: bold;" class="style2">
               Employee Id</td>
            <td style="width: 1px">
                :</td>
            <td style="width: 218px">
                <asp:TextBox ID="TxtEmpCode" runat="server"   
                    onkeypress="return NumberValidateTextBox(event)"   CssClass="textboxstyle"  
                    ValidationGroup="x" AutoCompleteType="Disabled"></asp:TextBox>
                </td>
            <td style="width: 218px">
                &nbsp;</td>
        </tr>
         <tr>
            <td style="width: 53px">
            </td>
            <td style="font-weight: bold;" class="style2">
                E-Mail Id</td>
            <td style="width: 1px">
                :</td>
            <td style="width: 218px">
                <asp:TextBox ID="TxtEmail_id" runat="server" CssClass="textboxstyle" 
                    ValidationGroup="x" AutoCompleteType="Email"></asp:TextBox>
                </td>
            <td style="width: 218px">
                &nbsp;</td>
        </tr>
        <tr>
            <td align="center" colspan="1" style="width: 53px; height: 21px">
            </td>
            <td align="center" colspan="3" style="width: 400px">
                </td>
            <td align="center" style="width: 400px">
                &nbsp;</td>
        </tr>
        <tr>
            <td align="center" colspan="5">
                <asp:Label ID="lblAleret" runat="server" Font-Bold="True" ForeColor="Red"></asp:Label>
            </td>
        </tr>
        <tr>
            <td align="center" colspan="5">
            <asp:Button ID="Btn_clear" CssClass="buttonstyle1" runat="server" Text="Clear" onclick="Btn_clear_Click" 
                  />
                <asp:Button ID="btnSave" runat="server" CssClass="buttonstyle1" OnClientClick = "return validatePwd()" OnClick="btnSave_Click"
                    Text="Save" Width="57px" />
                
            </td>
        </tr>
        <tr>
            <td style="height: 8px" colspan="5">
               <U><strong>Hints for choosing Secured Password</strong></U></td>
            
        </tr>
      <!--  <tr>
            <td class="heading" colspan="4" style="height: 5px">
            </td>
            <td class="heading" style="height: 5px">
                &nbsp;</td>
        </tr>-->
         <tr>
                    <td align="left" colspan="5" style="width: 541px; height: 21px" valign="middle">
                        <ol>
                            <li>Password should contain atleast one digit[0-9], one alphabet[A-Z] [a-z] , one 
                                special charecter[!@#$%^&*] and minimum characters should be 7.</li>
                            <li>Please avoid password choosing that is generic in nature, guessable or inferable.</li>
                            <li>Avoid password that can be easily linked your personal information such as name,date
                                of birth, address, phone number or car number.</li>
                            <li>It is good practice to commit your password to rather than to write down some where.</li>
                        </ol>
                    </td>
                </tr>

    </table>
    </center>
    </form>
    </body>
    </html>


