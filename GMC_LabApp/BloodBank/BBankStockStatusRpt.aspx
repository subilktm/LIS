<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterPage.master" CodeFile="BBankStockStatusRpt.aspx.cs" Inherits="BloodBank_BBankStockStatusRpt" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
<div align="center">
    <table style="width:700px">
    <tr>
    <td style="text-align:center"><strong><u>BLOOD BAG REPORT</u></strong></td>
    </tr>
    <tr>
    <td style="text-align:center;width:700px">
        &nbsp;</td>
    </tr>
    <tr>
    <td style="text-align:center;width:700px">
       <table>
       <tr>
       <td style="font-weight:bold;font-size:12px;">Service</td><td>:</td><td>

        <asp:DropDownList ID="ddl_BBankSeevices" runat="server" 
            CssClass="cmb"  
            Width="150px">
        </asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:Button ID="btnSearch" runat="server" CssClass="btn" OnClick="btnSearch_Click" 
                                             Text="View" />
           </td>
       </tr>
       </table>

       </td>
    </tr>
    <tr>
    <td style="text-align:left;width:700px">
    <table><tr><td style="font-weight:bold;text-align:center"> 
                    <asp:Label ID="lblMessage" ForeColor="Red"  runat="server"></asp:Label>
        </td></tr>
        <tr><td style="font-weight:bold;font-size:12px;">
        <asp:Label ID="LblStore" runat="server" Visible="false">No.of Blood Bag in store:</asp:Label>
         </td></tr>
    <tr><td>
       <asp:GridView ID="GrdStore" runat="server" AutoGenerateColumns="False"
                                Width="100%" onrowdatabound="GrdStore_RowDataBound">
                                <Columns>
                                    <%--<asp:TemplateField   ItemStyle-VerticalAlign="Middle" ItemStyle-Width="100px">
                                        
                                        <ItemTemplate>
                                        <asp:HiddenField ID="hdnRHType" runat="server" Value='<%#Eval("Typ") %>' />
                                            <asp:Label ID="LblRHType" Font-Bold="true" Width="100px" runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle Width="100px" HorizontalAlign="Center"></ItemStyle>
                                    </asp:TemplateField>--%>
                                    
                                    <asp:TemplateField HeaderText="+">
                                        <ItemTemplate>
                                            <asp:Label ID="lbAP"  Width="100px" Font-Bold="true" runat="server" Text='<%# Bind("AP") %>'></asp:Label>
                                        </ItemTemplate>                                        
                                        <ItemStyle HorizontalAlign="Center" Width="100px" />
                                    </asp:TemplateField>
                                     <asp:TemplateField HeaderText="-">
                                        <ItemTemplate>
                                            <asp:Label ID="lbAN"  Width="100px" Font-Bold="true" runat="server" Text='<%# Bind("AN") %>'></asp:Label>
                                        </ItemTemplate>                                        
                                        <ItemStyle HorizontalAlign="Center" Width="100px" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="+">
                                        <ItemTemplate>
                                            <asp:Label ID="lbBP" Width="100px" Font-Bold="true" runat="server" Text='<%# Bind("BP") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" Width="100px" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="-">
                                        <ItemTemplate>
                                            <asp:Label ID="lbBN" Width="100px" Font-Bold="true" runat="server" Text='<%# Bind("BN") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" Width="100px" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="+">
                                        <ItemTemplate>
                                            <asp:Label ID="lbABP" Width="100px" Font-Bold="true" runat="server" Text='<%# Bind("ABP") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" Width="100px" />
                                    </asp:TemplateField>
                                     <asp:TemplateField HeaderText="-">
                                        <ItemTemplate>
                                            <asp:Label ID="lbABN" Width="100px" Font-Bold="true" runat="server" Text='<%# Bind("ABN") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" Width="100px" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="+">
                                        <ItemTemplate>
                                            <asp:Label ID="lbOP"  Width="100px" Font-Bold="true" runat="server" Text='<%# Bind("OP") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" Width="100px" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="-">
                                        <ItemTemplate>
                                            <asp:Label ID="lbON"  Width="100px" Font-Bold="true" runat="server" Text='<%# Bind("ON") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" Width="100px" />
                                    </asp:TemplateField>
                                   
                                </Columns>
                                <HeaderStyle  HorizontalAlign="Center" />
                                <RowStyle Font-Size="10px" />
                                <EmptyDataTemplate>
                                                <asp:Label ID="Lbl_GridMessage" runat="server" ForeColor="Red" 
                                                    Text="No stock found ">
                                            </asp:Label>
                                            </EmptyDataTemplate>
                            </asp:GridView>
                            </td></tr>
      
      <tr><td style="height:15px"></td></tr>   
      
      <tr><td style="font-weight:bold;font-size:12px;">
      <asp:Label ID="LblIssue" runat="server" Visible="false">No.of Issue Request:</asp:Label>
       </td></tr>
      
      <tr><td>
       <asp:GridView ID="GrdIssue" runat="server" AutoGenerateColumns="False"
                                Width="100%" onrowdatabound="GrdIssue_RowDataBound">
                                <Columns>
                                   <%-- <asp:TemplateField   ItemStyle-VerticalAlign="Middle" ItemStyle-Width="100px">
                                        <ItemTemplate>
                                        <asp:HiddenField ID="hdnRHType" runat="server" Value='<%#Eval("Typ") %>' />
                                            <asp:Label ID="LblRHType" Font-Bold="true" Width="100px" runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle Width="100px" HorizontalAlign="Center"></ItemStyle>
                                    </asp:TemplateField>--%>
                                    
                                    <asp:TemplateField HeaderText="+">
                                        <ItemTemplate>
                                            <asp:Label ID="lbAP"  Width="100px" Font-Bold="true" runat="server" Text='<%# Bind("AP") %>'></asp:Label>
                                        </ItemTemplate>                                        
                                        <ItemStyle HorizontalAlign="Center" Width="100px" />
                                    </asp:TemplateField>
                                     <asp:TemplateField HeaderText="-">
                                        <ItemTemplate>
                                            <asp:Label ID="lbAN"  Width="100px" Font-Bold="true" runat="server" Text='<%# Bind("AN") %>'></asp:Label>
                                        </ItemTemplate>                                        
                                        <ItemStyle HorizontalAlign="Center" Width="100px" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="+">
                                        <ItemTemplate>
                                            <asp:Label ID="lblBP" Width="100px" Font-Bold="true" runat="server" Text='<%# Bind("BP") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" Width="100px" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="-">
                                        <ItemTemplate>
                                            <asp:Label ID="lblBN" Width="100px" Font-Bold="true" runat="server" Text='<%# Bind("BN") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" Width="100px" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="+">
                                        <ItemTemplate>
                                            <asp:Label ID="lblABP" Width="100px" Font-Bold="true" runat="server" Text='<%# Bind("ABP") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" Width="100px" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="-">
                                        <ItemTemplate>
                                            <asp:Label ID="lblABN" Width="100px" Font-Bold="true" runat="server" Text='<%# Bind("ABN") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" Width="100px" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="+">
                                        <ItemTemplate>
                                            <asp:Label ID="lblOP"  Width="100px" Font-Bold="true" runat="server" Text='<%# Bind("OP") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" Width="100px" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="-">
                                        <ItemTemplate>
                                            <asp:Label ID="lblON"  Width="100px" Font-Bold="true" runat="server" Text='<%# Bind("ON") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" Width="100px" />
                                    </asp:TemplateField>
                                </Columns>
                                <HeaderStyle  HorizontalAlign="Center" />
                                <RowStyle Font-Size="10px" />
                                <EmptyDataTemplate>
                                                <asp:Label ID="Lbl_GridMessage" runat="server" ForeColor="Red" 
                                                    Text="No issue request found ">
                                            </asp:Label>
                                            </EmptyDataTemplate>
                            </asp:GridView>
      </td></tr> 
      
      <tr><td style="height:15px"></td></tr>   
      
      <tr><td style="font-weight:bold;font-size:12px;">
      <asp:Label ID="LblArrange" runat="server" Visible="false">No.of Arrange Request:</asp:Label>
       </td></tr>
      <tr><td>
      <asp:GridView ID="GrdArrange" runat="server" AutoGenerateColumns="False"
                                Width="100%" onrowdatabound="GrdArrange_RowDataBound">
                                <Columns>
                                    <%--<asp:TemplateField   ItemStyle-VerticalAlign="Middle" ItemStyle-Width="100px">
                                        <ItemTemplate>
                                        <asp:HiddenField ID="hdnRHType" runat="server" Value='<%#Eval("Typ") %>' />
                                            <asp:Label ID="LblRHType" Font-Bold="true" Width="100px" runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle Width="100px" HorizontalAlign="Center"></ItemStyle>
                                    </asp:TemplateField>--%>
                                    
                                    <asp:TemplateField HeaderText="+">
                                        <ItemTemplate>
                                            <asp:Label ID="lblAP"  Width="100px" Font-Bold="true" runat="server" Text='<%# Bind("AP") %>'></asp:Label>
                                        </ItemTemplate>                                        
                                        <ItemStyle HorizontalAlign="Center" Width="100px" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="_">
                                        <ItemTemplate>
                                            <asp:Label ID="lblAN"  Width="100px" Font-Bold="true" runat="server" Text='<%# Bind("AN") %>'></asp:Label>
                                        </ItemTemplate>                                        
                                        <ItemStyle HorizontalAlign="Center" Width="100px" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="+">
                                        <ItemTemplate>
                                            <asp:Label ID="lblBP" Width="100px" Font-Bold="true" runat="server" Text='<%# Bind("BP") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" Width="100px" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="-">
                                        <ItemTemplate>
                                            <asp:Label ID="lblBN" Width="100px" Font-Bold="true" runat="server" Text='<%# Bind("BN") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" Width="100px" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="+">
                                        <ItemTemplate>
                                            <asp:Label ID="lblABP" Width="100px" Font-Bold="true" runat="server" Text='<%# Bind("ABP") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" Width="100px" />
                                    </asp:TemplateField>
                                     <asp:TemplateField HeaderText="-">
                                        <ItemTemplate>
                                            <asp:Label ID="lblABN" Width="100px" Font-Bold="true" runat="server" Text='<%# Bind("ABN") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" Width="100px" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="+">
                                        <ItemTemplate>
                                            <asp:Label ID="lblOP"  Width="100px" Font-Bold="true" runat="server" Text='<%# Bind("OP") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" Width="100px" />
                                    </asp:TemplateField>
                                   <asp:TemplateField HeaderText="-">
                                        <ItemTemplate>
                                            <asp:Label ID="lblON"  Width="100px" Font-Bold="true" runat="server" Text='<%# Bind("ON") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" Width="100px" />
                                    </asp:TemplateField>
                                </Columns>
                                <HeaderStyle  HorizontalAlign="Center" />
                                <RowStyle Font-Size="10px" />
                                <EmptyDataTemplate>
                                                <asp:Label ID="Lbl_GridMessage" runat="server" ForeColor="Red" 
                                                    Text="No arrange requests found">
                                            </asp:Label>
                                            </EmptyDataTemplate>
                            </asp:GridView>
      </td></tr>
      
      <tr><td style="height:15px"></td></tr>   
      
      <tr><td style="font-weight:bold;font-size:12px;">
      <asp:Label ID="LblCross" runat="server" Visible="false">No.of Blood bag Cross Matched:</asp:Label>
       </td></tr>
      
      <tr><td>
       <asp:GridView ID="GrdCrossMatch" runat="server" AutoGenerateColumns="False"
                                Width="100%" onrowdatabound="GrdCrossMatch_RowDataBound">
                                <Columns>
                                   <%-- <asp:TemplateField   ItemStyle-VerticalAlign="Middle" ItemStyle-Width="100px">
                                        <ItemTemplate>
                                        <asp:HiddenField ID="hdnRHType" runat="server" Value='<%#Eval("Typ") %>' />
                                            <asp:Label ID="LblRHType" Font-Bold="true" Width="100px" runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle Width="100px" HorizontalAlign="Center"></ItemStyle>
                                    </asp:TemplateField>--%>
                                    
                                    <asp:TemplateField HeaderText="+">
                                        <ItemTemplate>
                                            <asp:Label ID="lblAP"  Width="100px" Font-Bold="true" runat="server" Text='<%# Bind("AP") %>'></asp:Label>
                                        </ItemTemplate>                                        
                                        <ItemStyle HorizontalAlign="Center" Width="100px" />
                                    </asp:TemplateField>
                                     <asp:TemplateField HeaderText="-">
                                        <ItemTemplate>
                                            <asp:Label ID="lblAN"  Width="100px" Font-Bold="true" runat="server" Text='<%# Bind("AN") %>'></asp:Label>
                                        </ItemTemplate>                                        
                                        <ItemStyle HorizontalAlign="Center" Width="100px" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="+">
                                        <ItemTemplate>
                                            <asp:Label ID="lblBP" Width="100px" Font-Bold="true" runat="server" Text='<%# Bind("BP") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" Width="100px" />
                                    </asp:TemplateField>
                                     <asp:TemplateField HeaderText="-">
                                        <ItemTemplate>
                                            <asp:Label ID="lblBN" Width="100px" Font-Bold="true" runat="server" Text='<%# Bind("BN") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" Width="100px" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="+">
                                        <ItemTemplate>
                                            <asp:Label ID="lblABP" Width="100px" Font-Bold="true" runat="server" Text='<%# Bind("ABP") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" Width="100px" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="-">
                                        <ItemTemplate>
                                            <asp:Label ID="lblABN" Width="100px" Font-Bold="true" runat="server" Text='<%# Bind("ABN") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" Width="100px" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="+">
                                        <ItemTemplate>
                                            <asp:Label ID="lblOP"  Width="100px" Font-Bold="true" runat="server" Text='<%# Bind("OP") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" Width="100px" />
                                    </asp:TemplateField>
                                   <asp:TemplateField HeaderText="-">
                                        <ItemTemplate>
                                            <asp:Label ID="lblON"  Width="100px" Font-Bold="true" runat="server" Text='<%# Bind("ON") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" Width="100px" />
                                    </asp:TemplateField>
                                </Columns>
                                <HeaderStyle  HorizontalAlign="Center" />
                                <RowStyle Font-Size="10px" />
                                <EmptyDataTemplate>
                                                <asp:Label ID="Lbl_GridMessage" runat="server" ForeColor="Red" 
                                                    Text="No cross match records found">
                                            </asp:Label>
                                            </EmptyDataTemplate>
                            </asp:GridView>
      </td></tr>
      
      <tr><td style="height:15px"></td></tr>   
      
      <tr><td style="font-weight:bold;font-size:12px;">
      <asp:Label ID="LblExpiry" runat="server" Visible="false">No.of Blood bag Expired:</asp:Label>
       </td></tr>
      <tr><td>
       <asp:GridView ID="GrdExpiry" runat="server" AutoGenerateColumns="False"
                                Width="100%" onrowdatabound="GrdExpiry_RowDataBound">
                                <Columns>
                                   <%-- <asp:TemplateField   ItemStyle-VerticalAlign="Middle" ItemStyle-Width="100px">
                                        <ItemTemplate>
                                        <asp:HiddenField ID="hdnRHType" runat="server" Value='<%#Eval("Typ") %>' />
                                            <asp:Label ID="LblRHType" Font-Bold="true" Width="100px" runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle Width="100px" HorizontalAlign="Center"></ItemStyle>
                                    </asp:TemplateField>--%>
                                    
                                    <asp:TemplateField HeaderText="+">
                                        <ItemTemplate>
                                            <asp:Label ID="lblAP"  Width="100px" Font-Bold="true" runat="server" Text='<%# Bind("AP") %>'></asp:Label>
                                        </ItemTemplate>                                        
                                        <ItemStyle HorizontalAlign="Center" Width="100px" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="-">
                                        <ItemTemplate>
                                            <asp:Label ID="lblAN"  Width="100px" Font-Bold="true" runat="server" Text='<%# Bind("AN") %>'></asp:Label>
                                        </ItemTemplate>                                        
                                        <ItemStyle HorizontalAlign="Center" Width="100px" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="+">
                                        <ItemTemplate>
                                            <asp:Label ID="lblBP" Width="100px" Font-Bold="true" runat="server" Text='<%# Bind("BP") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" Width="100px" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="-">
                                        <ItemTemplate>
                                            <asp:Label ID="lblBN" Width="100px" Font-Bold="true" runat="server" Text='<%# Bind("BN") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" Width="100px" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="+">
                                        <ItemTemplate>
                                            <asp:Label ID="lblABP" Width="100px" Font-Bold="true" runat="server" Text='<%# Bind("ABP") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" Width="100px" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="-">
                                        <ItemTemplate>
                                            <asp:Label ID="lblABN" Width="100px" Font-Bold="true" runat="server" Text='<%# Bind("ABN") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" Width="100px" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="+">
                                        <ItemTemplate>
                                            <asp:Label ID="lblOP"  Width="100px" Font-Bold="true" runat="server" Text='<%# Bind("OP") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" Width="100px" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="-">
                                        <ItemTemplate>
                                            <asp:Label ID="lblON"  Width="100px" Font-Bold="true" runat="server" Text='<%# Bind("ON") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" Width="100px" />
                                    </asp:TemplateField>
                                </Columns>
                                <HeaderStyle  HorizontalAlign="Center" />
                                <RowStyle Font-Size="10px" />
                                <EmptyDataTemplate>
                                                <asp:Label ID="Lbl_GridMessage" runat="server" ForeColor="Red" 
                                                    Text="No expiry records found">
                                            </asp:Label>
                                            </EmptyDataTemplate>
                            </asp:GridView>
      </td></tr>                    
                            </table>

        </td>
    </tr>
    <tr>
    <td style="text-align:center">
        <asp:Label ID="lblmsg" runat="server" Font-Bold="true" EnableViewState="False" ForeColor="Red"></asp:Label>
        </td>
    </tr>
    </table>
    </div>
    
</asp:Content>

