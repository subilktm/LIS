<%@ Page Language="C#" AutoEventWireup="true" CodeFile="RefundRequestPrint.aspx.cs" Inherits="Reports_RefundRequestPrint" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="X-UA-Compatible" content="IE=EmulateIE7" />
    <title>Thumbay Lab</title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    <center>
    <table>
    <tr>
    <td>            
        </td>
    </tr>
    <tr>
    <td>
                    <span style="FONT-SIZE: 14pt; FONT-FAMILY: Arial">
                    <asp:Label ID="lblTitle" runat="server" Text="Title"></asp:Label>
                    </span>
        </td>
    </tr>
    <tr>
    <td>
                    <asp:Label ID="lblPoBoxNo" runat="server" Text="(PO Box:"></asp:Label>
                    <asp:Label ID="lblPhoneNo" runat="server" Text=",Phone No:"></asp:Label>
                    <asp:Label ID="lblFax" runat="server" Text=",Fax:"></asp:Label>
                    )</td>
    </tr>
    <tr>
    <td>
                    <asp:Label ID="lblWeb" runat="server" Text="Website:"></asp:Label>
                    ,<asp:Label ID="lblEmail" runat="server" Text="Email:"></asp:Label>
        </td>
    </tr>
    <tr style="font-weight:bold">
        <td>
            Receipt Refund Details
        </td>
    </tr>
    <tr>
    <td>
        <asp:GridView ID="gvservices" runat="server" AutoGenerateColumns="False" >
                    <Columns>
                        <asp:TemplateField HeaderText="Sno." ItemStyle-Width="10px">
                        <ItemTemplate >
                        <%#Container.DataItemIndex + 1%>                                
                        </ItemTemplate>
                        <ItemStyle Width="10px"></ItemStyle>
                        </asp:TemplateField>
                        <asp:BoundField  ItemStyle-Width="100px" DataField="serviceremark" HeaderText="Service Name" >
                            <ItemStyle Width="150px"  HorizontalAlign="Left"></ItemStyle>
                        </asp:BoundField>
                        
                        <asp:BoundField  ItemStyle-Width="50px" DataField="pname" HeaderText="Customer Name" >
                            <ItemStyle Width="150px"  HorizontalAlign="Left"></ItemStyle>
                        </asp:BoundField>

                        <asp:BoundField  ItemStyle-Width="50px" DataField="ReceiptNO" HeaderText="Receipt/Invoice" >
                            <ItemStyle Width="50px"  HorizontalAlign="Left"></ItemStyle>
                        </asp:BoundField>

                        <asp:BoundField  ItemStyle-Width="150px" DataField="Reason" HeaderText="Reason" >
                            <ItemStyle Width="150px"  HorizontalAlign="Left"></ItemStyle>
                        </asp:BoundField>

                        <asp:BoundField  ItemStyle-Width="50px" DataField="Amount" DataFormatString="{0:0.00}" HeaderText="Amount" >
                            <ItemStyle Width="50px"  HorizontalAlign="Left"></ItemStyle>
                        </asp:BoundField>

                        <asp:BoundField  ItemStyle-Width="50px" DataField="RequestedBy" HeaderText="Request By" >
                            <ItemStyle Width="50px"  HorizontalAlign="Left"></ItemStyle>
                        </asp:BoundField>

                        <asp:BoundField  ItemStyle-Width="100px" DataField="RequestDate" DataFormatString="{0:dd-MMM-yyyy}" HeaderText="Request Date" >
                            <ItemStyle Width="100px"  HorizontalAlign="Left"></ItemStyle>
                        </asp:BoundField>

                        <asp:BoundField  ItemStyle-Width="50px" DataField="RequestTime" HeaderText="Request Time" >
                            <ItemStyle Width="50px"  HorizontalAlign="Left"></ItemStyle>
                        </asp:BoundField>

                        <asp:BoundField  ItemStyle-Width="50px" DataField="VoucherNo" HeaderText="Voucher No" >
                            <ItemStyle Width="50px"  HorizontalAlign="Left"></ItemStyle>
                        </asp:BoundField>
                        
                    </Columns>
                </asp:GridView>
       </td>
    </tr>
    <tr>
    <td>
        </td>
    </tr>
    </table>
    </center>
    
    </div>
    </form>
</body>
</html>
