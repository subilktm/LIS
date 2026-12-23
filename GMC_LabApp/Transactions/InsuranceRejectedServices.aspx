<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true"
    CodeFile="InsuranceRejectedServices.aspx.cs" Inherits="InsuranceRejectedServices" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language="javascript" type="text/javascript">
        function GridviewCheck(txtRemark) {
            var Remark = document.getElementById(txtRemark)
            if (Remark.value == "") {
                alert("Please enter remarks.");
                Remark.focus();
                return false;
            }
            return true;
        }
    </script>
    <table class="content-table" cellspacing="0" width="100%">
        <tr>
            <td class="heading">
                INSURANCE REJECTED SERVICES
            </td>
        </tr>
        <tr>
            <td class="msg">
                <asp:Label ID="lblMessage" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td align="left">
                <table style="text-align: left; padding: 10px 10px; width: 100%;">
                    <tr>
                        <td>
                            <asp:GridView runat="server" ID="gdvwRejectedServices" AutoGenerateColumns="false" OnRowDataBound="gdvwRejectedServices_OnRowDataBound"
                                Width="100%">
                                <Columns>
                                    <asp:TemplateField HeaderText="Sl No">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblSlNo" Text='<%#Container.DataItemIndex + 1 %>' Width="50px"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Hosp No">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblHospNo" Text='<%#Eval("HospNo") %>' Width="80px"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="PVR No">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblPVRNo" Text='<%#Eval("VisitId") %>' Width="80px"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="PVR Date">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblPVRDate" Text='<%#Eval("VisitDate") %>' Width="100px"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Contact No">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblContactNo" Text='<%#Eval("ContactNo") %>' Width="100px"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="ServiceID">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblServiceId" Text='<%#Eval("ServiceId") %>' Width="100px"></asp:Label>
                                            <asp:HiddenField runat="server" ID="hdnPvrId" Value='<%#Eval("pvrid") %>' />
                                            <asp:HiddenField runat="server" ID="hdnPatType" Value='<%#Eval("PatType") %>' />
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="ServiceName">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblServiceName" Text='<%#Eval("ServiceName") %>' Width="200px"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Left" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Copay">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblCopay" Text='<%#Eval("Copay") %>' Width="60px"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Right" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="SelfPayPrice">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblSelfPayPrice" Text='<%#Eval("ServiceAmount") %>'
                                                Width="100px"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Right" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="BalanceAmount">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblBalanceAmount" Text='<%#Eval("BalanceAmount") %>'
                                                Width="100px"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Right" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Status">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblStatus" Text='<%#Eval("Status") %>'
                                                Width="100px"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Right" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Remark">
                                        <ItemTemplate>
                                            <asp:TextBox runat="server" ID="txtRemark" Width="100px" TextMode="MultiLine"></asp:TextBox>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:Button runat="server" ID="btnDiscard" Text="Discard Sample" OnClick="btnDiscard_Click" /><br />
                                            <br />
                                            <asp:Button runat="server" ID="btnSelfPay" Text="Self-Pay" OnClick="btnSelfPay_Click" />
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Left" />
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</asp:Content>
