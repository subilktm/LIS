<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ReceiveSample.aspx.cs" Inherits="Phlebotomy_ReceiveSample"  MasterPageFile="~/MasterPage.master" %>

<%--<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
 
</asp:Content>--%>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <center>
    <div  style="width:600px;">
    <table cellpadding="0" cellspacing="0">
     <tr>
      <td class="heading lifted">Receive Sample Batches
      </td>
     </tr>
      <tr>
      <td class="page-content-area lifted padding-left-right">
      
    <table style="width: 600px;">
        <tr>
            <asp:GridView ID="gvBatches" runat="server" 
                            AllowPaging="true"
                            PageSize="50"
                            OnPageIndexChanging="gvBatches_PageIndexChanging"
                            AutoGenerateColumns="False"
                            Font-Names="Verdana,Arial,Helvetica,sans-serif" Font-Size="10pt"
                            BorderColor="White" BorderStyle="Ridge" BorderWidth="2px"
                            RowStyle-CssClass="gridalterrow"  DataKeyNames="batchno">

                            <Columns>
                                <asp:TemplateField HeaderText="Sl.No.">
                                    <ItemTemplate>
                                        <%# Container.DataItemIndex + 1 %>
                                    </ItemTemplate>
                                     <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>

                                <asp:BoundField DataField="Lab_LocationName" HeaderText="Location">
                                    <ItemStyle HorizontalAlign="Center" Width="200px" />
                                </asp:BoundField>

                                <asp:BoundField DataField="batchno" HeaderText="BatchNo.">
                                    <ItemStyle HorizontalAlign="Center" Width="200px" />
                                </asp:BoundField>
                             
                                <asp:TemplateField HeaderText="Action">
                                <ItemTemplate>
                                <asp:Button ID="btnSelect" CssClass="btn" runat="server"  Text="Select" CommandName="SelectRow" CommandArgument='<%# Eval("batchno") %>' OnCommand="btnSelect_Command"/>
                                </ItemTemplate>
                             <ItemStyle HorizontalAlign="Center" Width="200px" />
                               </asp:TemplateField>

                            </Columns>

                            <RowStyle CssClass="gridrow" ForeColor="Black" />
                            <HeaderStyle CssClass="gridhead" Font-Bold="True" ForeColor="Black" HorizontalAlign="Center" />
                            <AlternatingRowStyle CssClass="altrgridrow" />
                        </asp:GridView>
        </tr>
    </table>
          <br />
          <asp:Button ID="btnRefresh" runat="server"
    Text="Refresh"
    CssClass="btn"
    OnClick="btnRefresh_Click" />
    </td>
     </tr>
     </table>
    </div>
</center>
</asp:Content>
