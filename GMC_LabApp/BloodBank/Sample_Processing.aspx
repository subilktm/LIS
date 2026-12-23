<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true"
    CodeFile="Sample_Processing.aspx.cs" Inherits="Transactions_Sample_Processing" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type='text/javascript' src='~/Scripts/jquery-1.11.1.min.js'></script>
    <script type="text/javascript">
        function validate() {
            var barcode = document.getElementById('<%= txtBarCode.ClientID %>');
            //            var ReceiveSample = document.getElementById('<%=gdvwReceiveSample.ClientID %>');

            if (barcode.value == '') {
                alert('Please scan the sample or enter the barcode!!');
                barcode.focus();
                return false;
            }

            //            var count1 = 0;
            //            for (var i = 0; i < ReceiveSample.all.length; i++) {
            //                var node = ReceiveSample.all[i];
            //                if (node != null && node.type == "checkbox" && node.checked) {
            //                    count1 = count1 + 1;
            //                }
            //            }
            //            if (count1 == 0) {
            //                alert("Please Select Service!!");
            //                return false;
            //            }

            if ($("#<%=gdvwServiceDetails.ClientID%> input[id*='chkSelect']:checkbox:checked").length == 0) {

                alert("Select Service!!");
                return false;
            }
            else { return true; }

            return true;
        }

        function validate2() {
            var txtHospNo = document.getElementById('<%= txtHospNo.ClientID %>');
            var ddlPatientType = document.getElementById('<%= ddlPatientType.ClientID %>');


            if (txtHospNo.value == '') {
                alert('Please enter hospno or fileno!!');
                txtHospNo.focus();
                return false;
            }

//            if (ddlPatientType.value == 0) {
//                alert("Please select a Patient Type");
//                ddlPatientType.focus();
//                return false

//            }

            return true;
        }

        function Reprint(id) {

            var txtbarcode = document.getElementById('<%= txtBarCode.ClientID %>');

            if (txtbarcode.value == "") {
                alert('Please enter barcode');
                return false;
            }
            if (txtbarcode.value.length <= 2) {
                alert('Please enter valid barcode');
                return false;
            }
            else {
                var width = screen.width - 200;
                var height = screen.height - 200;

                window.open('../Reports/ServiceRequestDetailsPrint.aspx?barcode=' + txtbarcode.value, 'MyHandle', 'left=100,top=100,width=' + width + ',height=' + height + ',scrollbars=1');

                return false;
            }
            return false;
        }
    </script>
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <div align="center">
        <table class="content-table" cellspacing="0" width="90%">
            <tr>
                <td class="heading">
                    RECEIVE SAMPLE - BLOOD BANK
                </td>
            </tr>
            <tr>
                <td class="msg">
                    <asp:Label ID="lblMessage" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td width="95%">
                    <table>
                        <tr>
                            <td width="2%">
                            </td>
                            <td width="20%" valign="top">
                                <table width="100%">
                                    <tr>
                                        <td>
                                            <b>Hosp No:</b>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtHospNo" runat="server" CssClass="txtBox"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="flHospNo" runat="server" FilterType="Numbers" TargetControlID="txtHospNo">
                                            </cc1:FilteredTextBoxExtender>
                                        </td>
                                        <td>
                                            <asp:DropDownList runat="server" ID="ddlPatientType">
                                            <asp:ListItem Value="0" Selected ="True">Select</asp:ListItem>
                                            <asp:ListItem Value="1">Inpatient</asp:ListItem>
                                            <asp:ListItem Value="2">Outpatient</asp:ListItem>
                                            <asp:ListItem Value="3">Direct</asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                        <td>
                                            <asp:Button ID="btnSearch" runat="server" Text="Search" class="btn" OnClick="btnSearch_Click"  OnClientClick="return validate2();"/>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="4">
                                            <asp:GridView runat="server" ID="gdvwReceiveSample" AutoGenerateColumns="false" PageSize="20"
                                                AllowPaging="true" OnPageIndexChanging="gdvwReceiveSample_PageIndexChanging">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Pvr No">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblPvrNo" Text='<%#Eval("VisitId") %>' Width="80px"></asp:Label>
                                                            <asp:HiddenField runat="server" ID="hdnfdPatType" Value='<%#Eval("PatType") %>' />
                                                        </ItemTemplate>
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Hosp No">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblHospNo" Text='<%#Eval("HospNo") %>' Width="80px"></asp:Label>
                                                        </ItemTemplate>
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Pvr Date">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblPvrDate" Text='<%#String.Format("{0:dd-MM-yyyy}",Eval("VisitDate"))%>'
                                                                Width="100px"></asp:Label>
                                                        </ItemTemplate>
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="PatientType">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblPatType" Text='<%#Eval("PatientType") %>' Width="100px"></asp:Label>
                                                        </ItemTemplate>
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Rack Slot">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblLabRackSlot" Text='<%#Eval("LabRackSlot") %>' Width="100px"></asp:Label>
                                                        </ItemTemplate>
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="BarCode">
                                                        <ItemTemplate>
                                                            <asp:LinkButton runat="server" ID="lblServiceCount" Text='<%#Eval("BarCode") %>'
                                                                Width="70px" CommandArgument='<%#Eval("LabId") %>' OnClick="lblServiceCount_OnClick"></asp:LinkButton>
                                                        </ItemTemplate>
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:TemplateField>
                                                </Columns>
                                                <RowStyle Height="20px" />
                                            </asp:GridView>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                            <td width="5%">
                            </td>
                            <td width="74%" style="text-align: left;" valign="top">
                                <table align="left" runat="server" id="tblPvrDetails" visible="false" width="100%">
                                    <tr>
                                        <td width="70px">
                                            <b>HospNo</b>
                                        </td>
                                        <td>
                                            :
                                        </td>
                                        <td width="70px">
                                            <asp:Label runat="server" ID="lblHospNo"></asp:Label>
                                        </td>
                                        <td width="20px">
                                            &nbsp;
                                        </td>
                                        <td width="100px">
                                            <b>PVR Date</b>
                                        </td>
                                        <td>
                                            :
                                        </td>
                                        <td width="100px">
                                            <asp:Label runat="server" ID="lblVisitDate"></asp:Label>
                                        </td>
                                        <td width="20px">
                                            &nbsp;
                                        </td>
                                        <td width="100px">
                                            <b>Patient Type</b>
                                        </td>
                                        <td>
                                            :
                                        </td>
                                        <td width="100px">
                                            <asp:Label runat="server" ID="lblPatientType"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <b>PvrNo</b>
                                        </td>
                                        <td>
                                            :
                                        </td>
                                        <td width="70px">
                                            <asp:Label runat="server" ID="lblPvrNo"></asp:Label>
                                        </td>
                                        <td>
                                        </td>
                                        <td>
                                            <b>Patient Name</b>
                                        </td>
                                        <td>
                                            :
                                        </td>
                                        <td width="100px" colspan="5">
                                            <asp:Label runat="server" ID="lblPatientName"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <%--<td colspan="3">
                                            <asp:DropDownList runat="server" ID="ddlRackSlot" Width="200px" AutoPostBack="true"
                                                OnSelectedIndexChanged="ddlRackSlot_SelectedIndexChanged">
                                            </asp:DropDownList>
                                        </td>
                                        <td>
                                        </td>--%>
                                        <td colspan="5">
                                            <asp:TextBox runat="server" ID="txtBarCode" Width="200px" AutoPostBack="true" MaxLength="50"
                                                OnTextChanged="txtBarCode_TextChanged"></asp:TextBox>
                                        </td>
                                        <td width="90px" colspan="2">
                                            <asp:LinkButton ID="lnkView" runat="server" CssClass="lnkbtn" OnClientClick="return Reprint(this.id); return false;">Print Details</asp:LinkButton>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="11">
                                            <asp:GridView ID="gdvwServiceDetails" runat="server" AutoGenerateColumns="False" DataKeyNames="pvrid"
                                                CssClass="grid-view" BorderColor="#222222" BorderStyle="Solid" BorderWidth="1px"
                                                ShowFooter="true" Width="100%" OnRowDataBound="gdvwServiceDetails_RowDataBound">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="SNo." ItemStyle-Width="10px" ItemStyle-VerticalAlign="Middle"
                                                        ItemStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblSlNo" Text='<%#Container.DataItemIndex + 1 %>' Width="50px"></asp:Label>
                                                            <asp:HiddenField ID="hdnServiceID" runat="server" Value='<%#Eval("Serviceid") %>' />
                                                            <asp:HiddenField ID="hdnPvrID" runat="server" Value='<%#Eval("pvrid") %>' />
                                                            <asp:HiddenField ID="hdnAmt" runat="server" Value='<%#Eval("amount") %>' />
                                                            <asp:HiddenField ID="hdVisitDate" runat="server" Value='<%#Eval("visitdate") %>' />
                                                            <asp:HiddenField ID="hdLabId" runat="server" Value='<%#Eval("lid") %>' />
                                                            <asp:HiddenField ID="hdappdate" runat="server" Value='<%#Eval("approvaldate") %>' />
                                                            <asp:HiddenField ID="hdreqdate" runat="server" Value='<%#Eval("requestdate") %>' />
                                                            <asp:HiddenField ID="hdnStkIssued" runat="server" Value='<%#Eval("IsStockIssued") %>' />
                                                            <asp:HiddenField ID="HdnSrvc" runat="server" Value='<%#Eval("Servicename") %>' />
                                                            <asp:HiddenField ID="HdnBgroupId" runat="server" Value='<%#Eval("BloodGroupId") %>' />
                                                            <asp:HiddenField ID="HdnReqDtlId" runat="server" Value='<%#Eval("ReqDtlId") %>' />
                                                            <asp:HiddenField ID="hdInvoice" runat="server" Value='<%#Eval("invoice") %>' />
                                                            <asp:HiddenField ID="HdReceipt" runat="server" Value='<%#Eval("receipt") %>' />
                                                            <asp:HiddenField ID="HdnIsUrgent" runat="server" Value='<%#Eval("urgent") %>' />
                                                            <asp:HiddenField ID="hdnSerApproved" runat="server" Value='<%#Eval("status") %>' />
                                                        </ItemTemplate>
                                                        <ItemStyle Width="10px"></ItemStyle>
                                                    </asp:TemplateField>
                                                   
                                                    <asp:TemplateField HeaderText="Request Date">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblRequestDate" Text='<%#Eval("requestdate") %>' Width="150px"></asp:Label>
                                                        </ItemTemplate>
                                                        <ItemStyle HorizontalAlign="Left" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Sub Department">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblSubDep" Text='<%#Eval("subdeptname") %>' Width="200px"></asp:Label>
                                                        </ItemTemplate>
                                                        <ItemStyle HorizontalAlign="Left" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Service Name">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblServiceName" Text='<%#Eval("servicename") %>' Width="200px"></asp:Label>
                                                        </ItemTemplate>
                                                        <ItemStyle HorizontalAlign="Left" />
                                                    </asp:TemplateField>
                                                    <asp:BoundField DataField="Qty" HeaderText="Quantity">
                                                        <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="Bgrp" HeaderText="Blood Group">
                                                        <ItemStyle HorizontalAlign="left" Width="120px"></ItemStyle>
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="ReqType" HeaderText="Req.Type">
                                                        <ItemStyle HorizontalAlign="left" Width="180px"></ItemStyle>
                                                    </asp:BoundField>
                                                    <%--<asp:TemplateField HeaderText="Receive At !!">
                                                        <ItemTemplate>
                                                            <asp:DropDownList ID="ddlReceive" runat="server">
                                                                <asp:ListItem Value="0" Text="Select"></asp:ListItem>
                                                                <asp:ListItem Value="1" Text="CABRI"></asp:ListItem>
                                                                <asp:ListItem Value="2" Text="Thumbay Hospital" Selected="True"></asp:ListItem>
                                                            </asp:DropDownList>
                                                        </ItemTemplate>
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:TemplateField>--%>
                                                    <asp:TemplateField HeaderText="Select">
                                                        <ItemTemplate>
                                                            <asp:CheckBox runat="server" ID="chkSelect" />
                                                        </ItemTemplate>
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:TemplateField>
                                                </Columns>
                                                <HeaderStyle Height="25px" HorizontalAlign="Center" />
                                            </asp:GridView>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="9" align="center">
                                            <asp:Button runat="server" ID="btnConfirm" Text="Confirm" CssClass="btn" OnClick="btnConfirm_Click"
                                                OnClientClick="return validate();" />
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
        <asp:HiddenField runat="server" ID="hdnPatType" />
        <asp:HiddenField runat="server" ID="hdnVisitId" />
        <asp:HiddenField runat="server" ID="hdnLabId" />
    </div>
</asp:Content>
