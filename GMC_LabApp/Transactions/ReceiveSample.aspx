<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true"
    CodeFile="ReceiveSample.aspx.cs" Inherits="Transactions_ReceiveSample" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript">
        function validate() {
            var barcode = document.getElementById('<%= txtBarcode.ClientID %>');
            if (barcode.value == '') {
                alert('Please scan the sample or enter the barcode');
                barcode.focus();
                return false;
            }
            return true;
        }
        function Reprint(id) {

            var txtbarcode = document.getElementById('<%= txtBarcode.ClientID %>');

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

                window.open('../Reports/ServiceRequestDetailsPrint.aspx?barcode=' + document.getElementById('<%= txtBarcode.ClientID %>').value, 'MyHandle', 'left=100,top=100,width=' + width + ',height=' + height + ',scrollbars=1');

                return false;


            }
            return false;
        }
    </script>
    <div align="center">
        <table class="content-table" cellspacing="0">
            <tr>
                <td class="heading">
                    RECEIVE SAMPLE
                </td>
            </tr>
            <tr>
                <td class="msg">
                    <asp:ScriptManager ID="ScriptManager1" runat="server">
                    </asp:ScriptManager>
                    <asp:UpdatePanel ID="up4" runat="server">
                        <ContentTemplate>
                            <asp:Label ID="lblMessage" runat="server"></asp:Label>
                        </ContentTemplate>
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="txtBarcode" EventName="TextChanged" />
                        </Triggers>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr>
                <td align="center">
                    <table style=" text-align: left; padding:20px 50px">
                        <tr>
                            <td colspan="2">
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2">
                                <table>
                                    <tr>
                                        <td>
                                            Barcode
                                        </td>
                                        <td>
                                        </td>
                                        <td>
                                            <asp:UpdatePanel ID="up5" runat="server">
                                                <ContentTemplate>
                                                    <asp:TextBox ID="txtBarcode" Text="" runat="server" Width="200px" OnTextChanged="txtBarcode_TextChanged"></asp:TextBox>
                                                </ContentTemplate>
                                                <Triggers>
                                                    <asp:AsyncPostBackTrigger ControlID="txtBarcode" EventName="TextChanged" />
                                                </Triggers>
                                            </asp:UpdatePanel>
                                        </td>
                                        <td align="center">
                                            <asp:LinkButton ID="lnkView" runat="server" CssClass="lnkbtn" OnClientClick="return Reprint(this.id); return false;">Print Details</asp:LinkButton>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td align="left" style="vertical-align: top">
                                <asp:UpdatePanel ID="up2" runat="server">
                                    <ContentTemplate>
                                        <table style="width: 100%">
                                            <tr>
                                                <td colspan="2" style="text-align: center" class=" heading">
                                                    <b>PATIENT DETAILS</b>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width: 150px">
                                                    <b>Patient Name</b>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblPatientName" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <b>Hospital No</b>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblHospNo" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <b>
                                                        <asp:Label ID="lblVisitNoHeader" Text="Visit No" runat="server"></asp:Label>
                                                    </b>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblVisitNo" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <b>
                                                        <asp:Label ID="lblVisitDateHeader" Text="Visit Date" runat="server"></asp:Label>
                                                    </b>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblVisitDt" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="txtBarcode" EventName="TextChanged" />
                                    </Triggers>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <tr>
                            <td style="vertical-align: top">
                                <asp:UpdatePanel ID="up1" runat="server">
                                    <ContentTemplate>
                                        <table style="width: 800px; text-align: left">
                                            <tr>
                                                <td>
                                                    <div>
                                                        <asp:GridView ID="gvservicesre" runat="server" AutoGenerateColumns="False" DataKeyNames="pvrid"
                                                            CssClass="grid-view" BorderColor="#cccccc" BorderStyle="Solid" BorderWidth="1px"
                                                            ShowFooter="false" Width="90%">
                                                            <AlternatingRowStyle BackColor="White" />
                                                            <Columns>
                                                                <asp:TemplateField HeaderText="Sno." ItemStyle-Width="10px" ItemStyle-VerticalAlign="Middle">
                                                                    <ItemTemplate>
                                                                        <%#Container.DataItemIndex + 1%>
                                                                        <asp:HiddenField ID="hdnServiceID" runat="server" Value='<%#Eval("Serviceid") %>' />
                                                                        <asp:HiddenField ID="hdnPvrID" runat="server" Value='<%#Eval("pvrid") %>' />
                                                                        <asp:HiddenField ID="hdnAmt" runat="server" Value='<%#Eval("amount") %>' />
                                                                        <asp:HiddenField ID="hdVisitDate" runat="server" Value='<%#Eval("visitdate") %>' />
                                                                        <asp:HiddenField ID="hdLabId" runat="server" Value='<%#Eval("lid") %>' />
                                                                        <asp:HiddenField ID="hdappdate" runat="server" Value='<%#Eval("approvaldate") %>' />
                                                                        <asp:HiddenField ID="hdInvoice" runat="server" Value='<%#Eval("invoice") %>' />
                                                                        <asp:HiddenField ID="HdReceipt" runat="server" Value='<%#Eval("receipt") %>' />
                                                                        <asp:HiddenField ID="hdnUrgent" runat="server" Value='<%#Eval("urgent") %>' />
                                                                    </ItemTemplate>
                                                                    <ItemStyle Width="10px"></ItemStyle>
                                                                </asp:TemplateField>
                                                                <asp:BoundField ItemStyle-Width="70px" DataField="pvrid" HeaderText="PVR No">
                                                                    <ItemStyle Width="70px" HorizontalAlign="Left"></ItemStyle>
                                                                </asp:BoundField>
                                                                <asp:TemplateField HeaderText="Request Date">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblVisitDate" runat="server" Text='<%# String.Format("{0:dd-MM-yyyy}", Eval("visitdate")) %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:BoundField DataField="subdeptname" HeaderText="SubDepartment">
                                                                    <ItemStyle Width="200px" HorizontalAlign="Left"></ItemStyle>
                                                                </asp:BoundField>
                                                                <asp:BoundField DataField="Servicename" HeaderText="Service Name">
                                                                    <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                                                </asp:BoundField>
                                                                <asp:TemplateField HeaderText="Receive At !!">
                                                                    <ItemTemplate>
                                                                        <asp:DropDownList ID="ddlReceive" runat="server">
                                                                            <asp:ListItem Value="0" Text="Select"></asp:ListItem>
                                                                            <asp:ListItem Value="1" Text="CABRI" Selected="True"></asp:ListItem>
                                                                        </asp:DropDownList>
                                                                    </ItemTemplate>
                                                                    <ItemStyle HorizontalAlign="Center" />
                                                                </asp:TemplateField>
                                                            </Columns>
                                                            <HeaderStyle Height="25px" HorizontalAlign="Center" />
                                                        </asp:GridView>
                                                        <!-- <asp:ListItem Value="2" Text="GMC Hospital" Selected="True"></asp:ListItem>-->
                                                    </div>
                                                </td>
                                            </tr>
                                        </table>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="txtBarcode" EventName="TextChanged" />
                                    </Triggers>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2">
                                <asp:UpdatePanel ID="up3" runat="server">
                                    <ContentTemplate>
                                        <asp:Button ID="btnReceive" runat="server" Text="Confirm" CssClass="btn" OnClientClick="return validate();"
                                            OnClick="btnReceive_Click" />
                                        <asp:HiddenField ID="hdVisitType" runat="server" />
                                        <asp:HiddenField ID="hdLocation" runat="server" />
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="txtBarcode" EventName="TextChanged" />
                                    </Triggers>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
