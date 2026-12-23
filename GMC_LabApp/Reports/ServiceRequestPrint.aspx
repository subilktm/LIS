<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ServiceRequestPrint.aspx.cs"
    Inherits="Reports_ServiceRequestPrint" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="X-UA-Compatible" content="IE=EmulateIE7" />
    <title>Thumbay Lab</title>
    <link href="~/style/style.css" rel="stylesheet" type="text/css" />
    <link href="~/images/favicon.png" rel="shortcut icon" type="image/x-icon" />
    <style type="text/css">
        .style1
        {
            width: 100%;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <center>
            <table>
                <tr>
                    <td>
                        &nbsp;
                    </td>
                </tr>
                <tr>
                    <td align="center">
                        <u><b>DEPARTMENT OF LABORATORY</b></u>
                    </td>
                </tr>
                <tr>
                    <td>
                        <table class="style1">
                            <tr>
                                <td align="left" style="width: 95px">
                                    PatientName
                                </td>
                                <td align="left" style="width: 2px">
                                    :
                                </td>
                                <td align="left" colspan="4">
                                    <asp:Label ID="lblPatname" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td align="left" style="width: 95px">
                                    Hospital No.
                                </td>
                                <td align="left" style="width: 2px">
                                    :
                                </td>
                                <td align="left" width="130px">
                                    <asp:Label ID="lblHospno" runat="server"></asp:Label>
                                </td>
                                <td align="left" style="width: 50px">
                                    Date
                                </td>
                                <td align="left" style="width: 2px">
                                    :
                                </td>
                                <td align="left">
                                    <asp:Label ID="lblVisitdate" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td align="left" style="width: 95px">
                                    PvrNo.
                                </td>
                                <td align="left" style="width: 2px">
                                    :
                                </td>
                                <td align="left">
                                    <asp:Label ID="lblPvrno" runat="server"></asp:Label>
                                </td>
                                <td align="left" style="width: 50px">
                                    Sex
                                </td>
                                <td align="left" style="width: 2px">
                                    :
                                </td>
                                <td align="left">
                                    <asp:Label ID="lblSex" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td align="left" style="width: 95px">
                                    Age
                                </td>
                                <td align="left" style="width: 2px">
                                    :
                                </td>
                                <td align="left">
                                    <asp:Label ID="lblage" runat="server"></asp:Label>
                                </td>
                                <td align="left" style="width: 50px">
                                    Doctor
                                </td>
                                <td align="left" style="width: 2px">
                                    :
                                </td>
                                <td align="left">
                                    <asp:Label ID="lblDoctor" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td align="left" style="width: 25px">
                                    &nbsp;
                                </td>
                                <td align="left" colspan="6">
                                    &nbsp;
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:GridView ID="gvservices" runat="server" AutoGenerateColumns="False" ShowFooter="true">
                            <Columns>
                                <asp:TemplateField HeaderText="Sno." ItemStyle-Width="10px">
                                    <ItemTemplate>
                                        <%#Container.DataItemIndex + 1%>
                                    </ItemTemplate>
                                    <ItemStyle Width="10px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:BoundField ItemStyle-Width="100px" DataField="servicename" HeaderText="Service Name"
                                    FooterText="Total:" FooterStyle-HorizontalAlign="Right">
                                    <ItemStyle Width="350px" HorizontalAlign="Left"></ItemStyle>
                                </asp:BoundField>
                                <asp:TemplateField ItemStyle-Width="100px" HeaderText="Amount" ItemStyle-HorizontalAlign="Right"
                                    ItemStyle-VerticalAlign="Top">
                                    <ItemTemplate>
                                        <asp:Label ID="lblamount" Text='<%# string.Format("{0:0.00}",Eval("amount")) %>'
                                            runat="server"></asp:Label>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        <asp:Label ID="lblTotal" runat="server" Text=""></asp:Label>
                                    </FooterTemplate>
                                    <ItemStyle Width="50px"></ItemStyle>
                                    <FooterStyle HorizontalAlign="Right" />
                                </asp:TemplateField>
                                <asp:BoundField ItemStyle-Width="50px" DataField="doctor_desc" HeaderText="Doctor'sDescription">
                                    <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                </asp:BoundField>
                            </Columns>
                        </asp:GridView>
                    </td>
                </tr>
            </table>
        </center>
    </div>
    </form>
</body>
</html>
