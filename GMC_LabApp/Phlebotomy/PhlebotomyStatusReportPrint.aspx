<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PhlebotomyStatusReportPrint.aspx.cs" Inherits="Reports_PhlebotomyStatusReportPrint" MasterPageFile="~/MasterPage.master"%>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<div>
             <div  style="padding-left:550px; margin-bottom:10px;">
    <asp:Label 
        ID="Label1" 
        runat="server" 
        Font-Bold="True" 
        Font-Names="Times New Roman"
        Text="Phlebotomy Status Report">
    </asp:Label>
        </div>
    <div>
        <asp:Label ID="lblMessage" runat="server" Visible="false"></asp:Label>
    </div>
        <div style="width: 100%">
            <section>
                <div>
                    <asp:LinkButton ID="btnExport" runat="server" OnClick="btnExport_Click">Click Here To Download</asp:LinkButton> 
                    <asp:GridView ID="gvPhlebotomyData" runat="server" CssClass="table table-bordered" EnableViewState="false">
                        <Columns>
                            <asp:TemplateField HeaderText="SINo">
                                <ItemTemplate>
                                    <%# Container.DataItemIndex + 1 %>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </section>
        </div>
    </div>

</asp:Content>