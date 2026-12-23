<%@ Page Language="C#" AutoEventWireup="true" CodeFile="CancelletionDetailsRpt.aspx.cs" Inherits="BloodBank_CancelletionDetailsRpt" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
     <div>
    <center>
        <table cellpadding="0" cellspacing="0" style="width: 1000px">
            <tr>
                <td align="center" style="height: 28px">
                    <asp:Label ID="lblservice" runat="server" Font-Bold="True" Font-Names="Times New Roman"
                        Text="Blood Bank Cancellation Details "></asp:Label></td>
            </tr>
            <tr>
                <td align="center" style="height: 28px">
                <asp:Label ID="LblPeriod" runat="server"></asp:Label>
                   </td>
            </tr>
            <tr>
                <td align="center" style="height: 28px">
                    <asp:Label ID="lblMsg" runat="server" Font-Bold="true" ForeColor="Red"></asp:Label>
                    </td>
            </tr>
            <tr>
                <td align="center">
                    <asp:GridView ID="GrdLab" runat="server" AutoGenerateColumns="False"  BorderColor="Black" BorderStyle="Solid" BorderWidth="1px" Width="1200px"  >
                        <Columns>
                            <asp:TemplateField HeaderText="Sl.No.">
                                <ItemStyle HorizontalAlign="Center" Width="50px" BorderColor="Black" BorderStyle="Solid" BorderWidth="1px" />
                                <ItemTemplate>
                                    <asp:Label ID="lblslno" runat="server" Text='<%#Container.DataItemIndex + 1 %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle BorderColor="Black" BorderStyle="Solid" BorderWidth="1px" />
                            </asp:TemplateField>
                             <asp:TemplateField HeaderText="HospNo">
                                <ItemStyle HorizontalAlign="Center" Width="80px" BorderColor="Black" BorderStyle="Solid" BorderWidth="1px" />
                                <ItemTemplate>
                                    <asp:Label ID="lblbatch" runat="server" Text='<%#Eval("HospNo") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle BorderColor="Black" BorderStyle="Solid" BorderWidth="1px" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="InpatientId">
                                <ItemStyle HorizontalAlign="Center" Width="100px" BorderColor="Black" BorderStyle="Solid" BorderWidth="1px" />
                                <ItemTemplate>
                                    <asp:Label ID="lblbatch" runat="server" Text='<%#Eval("InpatientId") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle BorderColor="Black" BorderStyle="Solid" BorderWidth="1px" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="ServiceName">
                                <ItemStyle HorizontalAlign="Center" Width="250px" BorderColor="Black" BorderStyle="Solid" BorderWidth="1px" />
                                <ItemTemplate>
                                    <asp:Label ID="lblbatch" runat="server" Text='<%#Eval("servicename") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle BorderColor="Black" BorderStyle="Solid" BorderWidth="1px" />
                            </asp:TemplateField>                            
                            <asp:TemplateField HeaderText="ReqType">
                                <ItemStyle HorizontalAlign="Center" Width="100px" BorderColor="Black" BorderStyle="Solid" BorderWidth="1px" />
                                <ItemTemplate>
                                    <asp:Label ID="lblbatch" runat="server" Text='<%#Eval("ReqType") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle BorderColor="Black" BorderStyle="Solid" BorderWidth="1px" />
                            </asp:TemplateField>
                           
                            
                             <asp:TemplateField HeaderText="Bloog Group">
                                <ItemStyle HorizontalAlign="Center" Width="140px" BorderColor="Black" BorderStyle="Solid" BorderWidth="1px" />
                                <ItemTemplate>
                                    <asp:Label ID="lblReqOn" runat="server"    Text='<%#Bind("BGroup") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle BorderColor="Black" BorderStyle="Solid" BorderWidth="1px" />
                            </asp:TemplateField>


                            <asp:TemplateField HeaderText="NurseRemark">
                                <ItemStyle HorizontalAlign="Center" Width="100px" BorderColor="Black" BorderStyle="Solid" BorderWidth="1px" />
                                <ItemTemplate>
                                    <asp:Label ID="lblbatch" runat="server" Text='<%#Eval("NurseRemark") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle BorderColor="Black" BorderStyle="Solid" BorderWidth="1px" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="LabRemarks">
                                <ItemStyle HorizontalAlign="Center" Width="100px" BorderColor="Black" BorderStyle="Solid" BorderWidth="1px" />
                                <ItemTemplate>
                                    <asp:Label ID="lblbatch" runat="server" Text='<%#Eval("CancelReason") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle BorderColor="Black" BorderStyle="Solid" BorderWidth="1px" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="CancelType">
                                <ItemStyle HorizontalAlign="Center" Width="100px" BorderColor="Black" BorderStyle="Solid" BorderWidth="1px" />
                                <ItemTemplate>
                                    <asp:Label ID="lblexp" runat="server"  DataFormatString="{0:d}"  Text='<%#Bind("CancelType") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle BorderColor="Black" BorderStyle="Solid" BorderWidth="1px" />
                            </asp:TemplateField>                            
                        </Columns>
                        <RowStyle CssClass="gridrow" Font-Names="Times New Roman" Font-Size="12px" />
                        <HeaderStyle CssClass="gridhead" BackColor="Silver" Font-Size="14px" />
                    </asp:GridView>
                </td>
            </tr>
        </table>
      
    </center>
    </div>
    </form>
</body>
</html>
