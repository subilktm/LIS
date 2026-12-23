<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ConfirmedBatchReport.aspx.cs" Inherits="Phlebotomy_ConfirmedBatchReport" MasterPageFile="~/MasterPage.master" %>

<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script type="text/javascript">
         
        function validate() {
            var d1 = document.getElementById('<%= txtFromDate.ClientID %>');

            if (d1.value == '' || d1.value == undefined) {

                alert("Please select From Date");
                d1.focus();
                return false;

            }
        }
            
        function allowOnlyNumbers(event) {
            var key = event.which || event.keyCode;

            if (key == 8 || key == 9 || key == 46 ||
                key == 37 || key == 38 || key == 39 || key == 40) {
                return true;
            }

            if (key >= 48 && key <= 57) {
                return true;
            }

            return false;
        }
         
    </script>
<center>
     <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <table class="text" width="650" cellpadding="0" cellspacing="0" >
        <tr>
            <td class="heading lifted">
                View Batch</td>
        </tr>
        <tr>
        <td>
            <table class="page-content-area lifted padding-left-right">
                 <tr>
                            <td align="left" style="font-weight: bold; width: 90px">
                               Sent Date:
                            </td>
                      <td align="left" style="width: 1px">
                        :
                      </td>
                            <td style="width: 350px; height: 21px;" align="left">
                               <asp:TextBox ID="txtFromDate" runat="server" CssClass="textboxstyle"></asp:TextBox>

                               <asp:Image ID="Image1" runat="server" ImageUrl="~/images/ew_calendar.gif" />

                               <asp:CalendarExtender 
                                CssClass="MyCalendar" 
                                ID="cal1" 
                                runat="server"
                                TargetControlID="txtFromDate"
                                PopupButtonID="Image1"
                                Format="MM/dd/yyyy">
                            </asp:CalendarExtender>
                            </td>
                    
                        </tr>
                <tr>
                       <td align="left" style="font-weight: bold; " class="auto-style1">
                        Batch No.</td>
                    <td align="left" class="auto-style2">
                        :</td>
                     <td align="left" class="auto-style3">
                               <asp:TextBox ID="txtBatchNo" runat="server"/>
                            </td>
                </tr>
                <tr>
                        <td align="left" style="font-weight: bold;" class="auto-style1">
                            Visit No.
                        </td>
                        <td align="left" class="auto-style2">
                            :
                        </td>
                        <td align="left" class="auto-style3">
                            <asp:TextBox ID="txtVisitNo" runat="server" onkeypress="return allowOnlyNumbers(event);"
    ></asp:TextBox>
                        </td>
                    </tr>
                <tr>
                    <td align="left" style="font-weight: bold;" class="auto-style1">
                        Hosp No.
                    </td>
                    <td align="left" class="auto-style2">
                        :
                    </td>
                    <td align="left" class="auto-style3">
                        <asp:TextBox ID="txtHospNo" runat="server" onkeypress="return allowOnlyNumbers(event);"
    ></asp:TextBox>
                    </td>
                </tr>

                <tr>
                    <td align="left" style="font-weight: bold;" class="auto-style1">
                        Phone No.
                    </td>
                    <td align="left" class="auto-style2">
                        :
                    </td>
                    <td align="left" class="auto-style3">
                        <asp:TextBox ID="txtPhoneNo" runat="server" onkeypress="return allowOnlyNumbers(event);"
    ></asp:TextBox>
                    </td>
                </tr>

                <tr>
                    <td align="center" style="font-weight: bold;" colspan="3">
                        <asp:Button ID="btnSubmit" runat="server" CssClass="btn" 
                            Text="Filter" OnClick="btnSubmit_Click" OnClientClick="validate()" /></td>
                </tr>
            </table>
        </td>
        </tr>
    </table>
</center>
</asp:Content>


<asp:Content ID="Content2" runat="server" contentplaceholderid="Head">
    <style type="text/css">
        .auto-style1 {
            width: 90px;
            height: 21px;
        }
        .auto-style2 {
            width: 1px;
            height: 21px;
        }
        .auto-style3 {
            width: 350px;
            height: 21px;
        }
    </style>
</asp:Content>



