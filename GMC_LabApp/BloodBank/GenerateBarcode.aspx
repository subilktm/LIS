<%@ Page Language="C#" AutoEventWireup="true" CodeFile="GenerateBarcode.aspx.cs"
    Inherits="BloodBank_GenerateBarcode" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <meta http-equiv="X-UA-Compatible" content="IE=EmulateIE7" />
    <link href="../Style/MyStyle.css" rel="stylesheet" type="text/css" />
    <link href="../Style/lab_master.css" rel="stylesheet" type="text/css" />
    <link href="~/style/style.css" rel="stylesheet" type="text/css" />
    <link href="~/images/favicon.png" rel="shortcut icon" type="image/x-icon" />
    <title>Thumbay Lab</title>
    <script language="javascript" type="text/javascript">
        //        function ToggleLocaton(id) {
        //            var RptAvail = document.getElementById(id.replace('lblVisitDate', 'DrpRptAvailType'));
        //           
        //            var Location = document.getElementById(id.replace('lblVisitDate', 'DrpRptLocation'));
        //            var Bgrp = document.getElementById(id.replace('lblVisitDate', 'DrpBGroups'));
        //            Bgrp.disabled = true;
        //            Location.disabled = false;
        //            if (RptAvail.options[RptAvail.selectedIndex].value == "0") {
        //                Location.disabled = true;
        //            }
        //            else if (RptAvail.options[RptAvail.selectedIndex].value == "1") {
        //                
        //            }
        //            else if (RptAvail.options[RptAvail.selectedIndex].value == "2") 
        //            {
        //                Location.disabled = true;
        //            
        //            }
        //            return false; }

        function ValidateCheck() {
            var cnt = 0;
            var gv1 = document.getElementById('<%=gvservices.ClientID %>');
            if (gv1 == null)
                return false;
            var Inputs = gv1.getElementsByTagName("input");
            for (var n = 0; n < Inputs.length; ++n) {
                if (Inputs[n].type == 'checkbox') {
                    //                                if (Inputs[n].disabled == true)//&& cnt==0
                    //                                {
                    //                                     alert("please select blood group details ");
                    //                                     return false;
                    //                                }
                    if (Inputs[n].checked)
                        cnt = cnt + 1;
                }
            }
            if (parseInt(cnt) == 0) {
                alert("atleast one service to be selected");
                return false;
            }
            return true;

        }            
    </script>
    <style type="text/css">
        .modalBackground
        {
            background-color: Black;
            filter: alpha(opacity=60);
            opacity: 0.6;
        }
        .modalPopup
        {
            background-color: #FFFFFF;
            width: 300px;
            border: 3px solid #0DA9D0;
            border-radius: 12px;
            padding: 0;
        }
        .modalPopup .header1
        {
            background-color: #2FBDF1;
            height: 30px;
            color: White;
            line-height: 30px;
            text-align: center;
            font-weight: bold;
            border-top-left-radius: 6px;
            border-top-right-radius: 6px;
        }
        .modalPopup .body1
        {
            min-height: 50px;
            line-height: 30px;
            text-align: center;
        }
        .modalPopup .footer1
        {
            padding: 6px;
        }
        .modalPopup .yes, .modalPopup .no
        {
            height: 23px;
            color: White;
            line-height: 23px;
            text-align: center;
            font-weight: bold;
            cursor: pointer;
            border-radius: 4px;
        }
        .modalPopup .yes
        {
            background-color: #2FBDF1;
            border: 1px solid #0DA9D0;
        }
        .modalPopup .no
        {
            background-color: #9F9F9F;
            border: 1px solid #5C5C5C;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
    </asp:ToolkitScriptManager>
    <div class="text" style="width: 100%">
        <center>
            <table style="width: 100%">
                <tr>
                    <td class="heading">
                        APPROVE LAB TEST REQUEST
                    </td>
                </tr>
                <tr>
                    <td class="msg">
                        <asp:Label ID="lblMessage" runat="server"></asp:Label>
                        <asp:Literal ID="Literal1" runat="server"></asp:Literal>
                        <asp:LinkButton ID="barcodePrintlbl" runat="server" OnClick="barcodePrintlbl_Click"
                            Visible="false">Click here to print barcode again</asp:LinkButton>
                    </td>
                </tr>
                <tr>
                    <td align="center" style="padding-top: 15px">
                        <table style="text-align: left; width: 90%; border: 1px solid #222222" cellspacing="0"
                            cellpadding="5">
                            <tr>
                                <td>
                                    <b>Patient Name</b>
                                </td>
                                <td>
                                    <b>
                                        <asp:Label ID="lblVisitNoHeader" runat="server" Text="Visit No"></asp:Label>
                                    </b>
                                </td>
                                <td>
                                    <b>
                                        <asp:Label ID="lblVisitDateHeader" runat="server" Text="Visit Date"></asp:Label>
                                    </b>
                                </td>
                                <td>
                                    <b>Hospital No</b>
                                </td>
                                <td>
                                    <b>Doctor</b>
                                </td>
                                <td>
                                    <b>Company</b>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="lblpname" runat="server"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label ID="lblvisitid" runat="server"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label ID="lblvisitdate" runat="server"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label ID="lblHospNo" runat="server"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label ID="lbldoctor" runat="server"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label ID="lblcompany" runat="server"></asp:Label>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td align="right" style="padding-right: 5%">
                        <table>
                            <tr>
                                <td align="center" colspan="5">
                                    &nbsp;
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 100px" align="left">
                                    &nbsp;
                                </td>
                                <td align="center" colspan="3">
                                    <asp:Label ID="lblPaymentCheck" runat="server" Text="" ForeColor="Red" ViewStateMode="Enabled"
                                        Font-Bold="false"></asp:Label>
                                    <asp:LinkButton ID="lnkPaymentCheck" runat="server" OnCommand="lnkPaymentCheck_Command"
                                        Visible="False">Check ?</asp:LinkButton>
                                </td>
                                <td style="width: 100px" align="left">
                                    <asp:LinkButton ID="lnkServicePrint" runat="server" OnCommand="lnkServicePrint_Command">Print Request</asp:LinkButton>
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 100px" align="left">
                                </td>
                                <td align="right" style="width: 120px">
                                    <b>Total Services</b>
                                </td>
                                <td align="center" style="width: 20px">
                                    :
                                </td>
                                <td align="left" style="width: 100px">
                                    <asp:Label ID="lbltotal" runat="server"></asp:Label>
                                </td>
                                <td style="width: 100px" align="left">
                                    &nbsp;
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 100px" align="left">
                                </td>
                                <td align="right" style="width: 120px">
                                    <b>Approved</b>
                                </td>
                                <td align="center" style="width: 20px">
                                    :
                                </td>
                                <td align="left" style="width: 100px">
                                    <asp:Label ID="lblapproved" runat="server"></asp:Label>
                                </td>
                                <td style="width: 100px" align="left">
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 100px" align="left">
                                </td>
                                <td align="right" style="width: 120px">
                                    <b>Not Approved</b>
                                </td>
                                <td align="center" style="width: 20px">
                                    :
                                </td>
                                <td align="left" style="width: 100px">
                                    <asp:Label ID="lblnotapproved" runat="server"></asp:Label>
                                </td>
                                <td style="width: 100px" align="left">
                                </td>
                            </tr>
                            <%--<tr>
                                <td style="width: 100px" align="left">
                                    &nbsp;
                                </td>
                                <td align="right" style="width: 120px">
                                     <b>Blood Bank</b></td>
                                <td align="center" style="width: 20px">
                                    &nbsp;:
                                </td>
                                <td align="left" style="width: 100px">                                   
                                    <asp:Label ID="lblBBank" runat="server"></asp:Label>
                                </td>
                                <td style="width: 100px" align="left">
                                    &nbsp;
                                </td>
                            </tr>--%>
                            <tr>
                                <td align="left" colspan="5">
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td style="padding-left: 70px">
                        <div>
                            <asp:GridView ID="gvservices" runat="server" AutoGenerateColumns="False" DataKeyNames="pvrid"
                                ShowFooter="true" OnRowDataBound="gvservices_RowDataBound" Width="95%">
                                <Columns>
                                    <asp:TemplateField HeaderText="Sno." ItemStyle-Width="10px" ItemStyle-VerticalAlign="Middle">
                                        <ItemTemplate>
                                            <%#Container.DataItemIndex + 1%>
                                            <asp:HiddenField ID="hdnServiceID" runat="server" Value='<%#Eval("Serviceid") %>' />
                                            <asp:HiddenField ID="hdnOutside" runat="server" Value='<%#Eval("outside") %>' />
                                            <asp:HiddenField ID="hdnPvrID" runat="server" Value='<%#Eval("pvrid") %>' />
                                            <asp:HiddenField ID="hdVisitDate" runat="server" Value='<%#Eval("visitdate") %>' />
                                            <asp:HiddenField ID="hdIsManual" runat="server" Value='<%#Eval("ismanualtest") %>' />
                                            <asp:HiddenField ID="hdnIsBBank" runat="server" Value='<%#Eval("IsBBankService") %>' />
                                            <asp:HiddenField ID="hdnReqType" runat="server" Value='<%#Eval("ReqType") %>' />
                                            <asp:HiddenField ID="hdnBgrpId" runat="server" Value='<%#Eval("BloodGroupId") %>' />
                                            <asp:HiddenField ID="hdnReqDtlId" runat="server" Value='<%#Eval("ReqDtlId") %>' />
                                        </ItemTemplate>
                                        <ItemStyle Width="10px"></ItemStyle>
                                    </asp:TemplateField>
                                    <asp:BoundField ItemStyle-Width="70px" DataField="pvrid" HeaderText="PVR No">
                                        <ItemStyle Width="70px" HorizontalAlign="Left"></ItemStyle>
                                    </asp:BoundField>
                                    <asp:TemplateField HeaderText="Request Date">
                                        <ItemTemplate>
                                            <asp:Label ID="lblVisitDate" Width="100px" runat="server" Text='<%# String.Format("{0:dd-MM-yyyy}", Eval("visitdate")) %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="subdeptname" HeaderText="SubDepartment">
                                        <ItemStyle Width="160px" HorizontalAlign="Left"></ItemStyle>
                                    </asp:BoundField>
                                    <asp:BoundField DataField="Servicename" HeaderText="Service Name">
                                        <ItemStyle HorizontalAlign="Left" Width="250px"></ItemStyle>
                                    </asp:BoundField>
                                    <asp:TemplateField HeaderText="Req.B.Group">
                                        <ItemTemplate>
                                            <asp:Label ID="lblReqBgrp" runat="server" Text='<%#Eval("RegBgrp") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle Width="100px" />
                                    </asp:TemplateField>
                                    <%--<asp:TemplateField HeaderText="B.Group Status ">
                                    <ItemTemplate>
                                    <asp:DropDownList ID="DrpRptAvailType" runat="server" Enabled="false"  AutoPostBack="True" onselectedindexchanged="DrpRptAvailType_SelectedIndexChanged" >
                                    <asp:ListItem Value="0">Select</asp:ListItem>
                                     <asp:ListItem Value="1">Available</asp:ListItem>
                                          <asp:ListItem Value="2">Unavailable</asp:ListItem>
                                    </asp:DropDownList>
                                    </ItemTemplate>
                                    <ItemStyle Width="80px" />
                                   </asp:TemplateField>--%>
                                    <%--<asp:TemplateField HeaderText="Location" >
                                    <ItemTemplate>
                                    <asp:DropDownList ID="DrpRptLocation" runat="server" Enabled="false"  AutoPostBack="True" onselectedindexchanged="DrpRptLocation_SelectedIndexChanged" >
                                    <asp:ListItem Value="0">Select</asp:ListItem>
                                      <asp:ListItem Value="1">Inhouse</asp:ListItem>
                                          <asp:ListItem Value="2">Outhouse</asp:ListItem>
                                    </asp:DropDownList>
                                      <br />
                                       <asp:DropDownList ID="DrpBGroups" runat="server" Visible="false" AutoPostBack="true" OnSelectedIndexChanged="DrpBGroups_SelectedIndexChanged" >
                                                        </asp:DropDownList>
                                     
                                      

                                    </ItemTemplate>
                                   </asp:TemplateField>--%>
                                    <asp:TemplateField HeaderText="Select">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkcheck" runat="server" />
                                            <asp:Label ID="lblOutside" Visible="false" runat="server" Text="Outside" ForeColor="Red"></asp:Label>
                                            <asp:LinkButton ID="lnkRefund" Visible="false" runat="server" Text="" CommandArgument='<%#Eval("pvrid") %>'
                                                OnCommand="lnkRefund_Command"></asp:LinkButton>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:Button ID="btnApprove" CssClass="btn" runat="server" Text="APPROVE" OnClick="btnApprove_Click"
                                                OnClientClick="javascript:return ValidateCheck();" />
                                        </FooterTemplate>
                                        <ItemStyle HorizontalAlign="Center" />
                                        <FooterStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                </Columns>
                                <HeaderStyle Height="25px" HorizontalAlign="Center" />
                            </asp:GridView>
                        </div>
                    </td>
                </tr>
                <tr>
                    <td>
                    </td>
                </tr>
            </table>
        </center>
        <asp:ModalPopupExtender ID="ModalPopupExtender1" CancelControlID="btnClose" PopupControlID="pnlPopup"
            BackgroundCssClass="modalBackground" TargetControlID="HiddenForModal" runat="server">
        </asp:ModalPopupExtender>
    </div>
    <asp:Button runat="server" ID="HiddenForModal" Style="display: none" />
    <asp:Panel ID="pnlPopup" runat="server" CssClass="modalPopup" Style="display: none">
        <div class="header1">
            Barcode
        </div>
        <div class="body1">
            <p>
                <script type="text/javascript">
                    function printform() {
                        var printContent = document.getElementById('BarcodePrint');
                        var w = 600;
                        var h = 400;
                        var l = (window.screen.availWidth - w) / 2 + 50;
                        var t = (window.screen.availHeight - h) / 2;
                        sOption = "toolbar=no,location=no,directories=no,menubar=no,scrollbars=yes,width=" + w + ",height=" + h + ",left=" + l + ",top=" + t;
                        var sDivText = printContent.innerHTML;

                        var objWindow = window.open("", "Print", sOption);

                        objWindow.document.write("<html><head></head><body leftmargin='10'><div>" + sDivText + "</div></body></html>");

                        objWindow.document.close();

                        objWindow.print();

                        objWindow.close();
                    }
                </script>
                <asp:DataList ID="dlBarcode" runat="server">
                    <ItemTemplate>
                        <div id="BarcodePrint" style="padding-left: 120px;">
                            <asp:Label ID="Label1" runat="server" CssClass="largetext" Font-Size="7" Height="3px"
                                Text='<%#DataBinder.Eval(Container.DataItem, "hospno") %>'></asp:Label>
                            <br />
                          <%--  <asp:Label ID="lblMobNo" runat="server" CssClass="largetext" Font-Size="7" Height="3px"
                                Text='<%#DataBinder.Eval(Container.DataItem, "Initial") %>'></asp:Label>
                            <br />--%>
                            <asp:Label ID="lblBarcode" Font-Names="IDAutomationHC39M" runat="server" CssClass="largetext1"
                                Font-Size="12" Text='<%#DataBinder.Eval(Container.DataItem, "barcode") %>'></asp:Label></div>
                    </ItemTemplate>
                </asp:DataList></p>
        </div>
        <div class="footer1" align="right">
            <input id="Print" type="button" value="Print" class="no" onclick="printform()" />
            <asp:Button ID="btnClose" runat="server" Text="Close" CssClass="no" />
        </div>
    </asp:Panel>
    <asp:HiddenField ID="hdnGroupid" Value="0" runat="server" />
    <asp:HiddenField ID="hdnVisitdate" Value="" runat="server" />
    <asp:HiddenField ID="hdnHospno" Value="0" runat="server" />
    <asp:HiddenField ID="hdnVoucherType" Value="0" runat="server" />
    <asp:HiddenField ID="hdnVoucherNo" Value="0" runat="server" />
    <asp:HiddenField ID="hdnBTestAvail" Value="0" runat="server" />
    <asp:HiddenField ID="HdnBGender" Value="0" runat="server" />
    <asp:HiddenField ID="HdnInitial" Value="0" runat="server" />
    <asp:HiddenField ID="HdnBDOB" Value="0" runat="server" />
    </form>
</body>
</html>
