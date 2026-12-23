<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true"
    CodeFile="RackAllocation.aspx.cs" Inherits="Transactions_RackAllocation" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <style type="text/css">
        .CellStyle
        {
            width: 30px;
            height: 40px;
            text-align: center;
        }
    </style>
    <script type="text/javascript">

        function validate() {
            var btn = document.getElementById('<%=btnRackClear.ClientID %>');
            var Status = confirm("Are you sure you want to clear the rack!!");
            if (Status == true) {
                Status = confirm("Confirm??");
                if (Status == true) {
                    return true;
                }
                else {
                    btn.focus();
                    return false;
                }
            }
            else {
                btn.focus();
                return false;
            }
        }

    </script>
    <div align="center">
        <%-- <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <asp:UpdatePanel ID="up4" runat="server">
            <ContentTemplate>--%>
        <table class="content-table" cellspacing="0" width="90%">
            <tr>
                <td class="heading">
                    RACK ALLOCATION
                </td>
            </tr>
            <tr>
                <td class="msg">
                    <asp:Label ID="lblMessage" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td align="left">
                    <table style="text-align: left; padding: 20px 50px; width: 100%;">
                        <tr>
                            <td width="80px">
                                Rack Name
                            </td>
                            <td width="5px">
                                <b>:</b>
                            </td>
                            <td align="left" width="85%">
                                <asp:DropDownList runat="server" ID="ddl_RackName" OnSelectedIndexChanged="ddl_RackName_SelectedIndexChanged"
                                    AutoPostBack="true">
                                </asp:DropDownList>
                            </td>
                            <%--    <td align="center" width="40%">
                                <table>
                                    <tr>
                                        <td width="25px">
                                            BarCode
                                        </td>
                                        <td width="25px">
                                            <b>:</b>
                                        </td>
                                        <td width="200px">
                                            <asp:TextBox runat="server" ID="txtBarCode"></asp:TextBox>
                                            <asp:HiddenField runat="server" ID="hdnfdRackSlotID" />
                                        </td>
                                        <td>
                                            <asp:Button runat="server" ID="btnRackSave" Text="Save" CssClass="btn" OnClick="btnRackSave_Click" OnClientClick="return validate();"/>
                                        </td>
                                        <td>
                                            <asp:Button runat="server" ID="btnRackClear" Text="Clear" CssClass="btn" OnClick="btnRackClear_Click" />
                                        </td>
                                    </tr>
                                </table>
                            </td>--%>
                        </tr>
                        <tr>
                            <td colspan="4">
                                <table cellpadding="2" cellspacing="0" frame="border" rules="all" style="width: 100%;">
                                    <asp:Repeater ID="RptParent" runat="server" OnItemDataBound="Repeater1_ItemDataBound"
                                        OnItemCreated="Repeater1_ItemCreated">
                                        <ItemTemplate>
                                            <tr>
                                                <asp:Repeater ID="RptItem" runat="server">
                                                    <ItemTemplate>
                                                        <td class="CellStyle">
                                                            <asp:TextBox runat="server" ID="txtBarCode" Width="80px" Height="20px"/>
                                                            <asp:HiddenField runat="server" ID="hdnfdItem" Value='<%#Container.DataItem %>'  />
                                                            <asp:HiddenField runat="server" ID="hdnfdBarCode" />
                                                            <asp:HiddenField runat="server" ID="hdnfdLabRackSlotId" />
                                                            <asp:HiddenField runat="server" ID="hdnfdLabRackSlot" />
                                                            <asp:HiddenField runat="server" ID="hdnfdStatus" />
                                                        </td>
                                                    </ItemTemplate>
                                                </asp:Repeater>
                                            </tr>
                                        </ItemTemplate>
                                    </asp:Repeater>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="4" align="center">
                                <table runat="server" id="tblRakSave">
                                    <tr>
                                        <td>
                                            <asp:Button runat="server" ID="btnRackSave" Text="Save" CssClass="btn" OnClick="btnRackSave_Click" Visible="false"/>
                                        </td>
                                        <td>
                                            <asp:Button runat="server" ID="btnRackClear" Text="Clear" CssClass="btn" OnClick="btnRackClear_Click" OnClientClick="return validate();" Visible="false"/>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
        <%--    </ContentTemplate>
        </asp:UpdatePanel>--%>
    </div>
</asp:Content>
