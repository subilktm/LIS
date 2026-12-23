<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ServiceRequestDetailsPrint.aspx.cs" Inherits="Reports_ServiceRequestDetailsPrint" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="~/style/style.css" rel="stylesheet" type="text/css" />
    <link href="~/images/favicon.png" rel="shortcut icon" type="image/x-icon" />
</head>
<body onload="window.print();">
    <form id="form1" runat="server">
        <center>
            <table class="text" style="width: 800px" cellpadding="0" cellspacing="0">
                <tr>
                    <td style="height: 80px; padding-top: 10px; padding-bottom: 10px; text-align: center">
                        <img src="../images/Thumbay_Lab_logo.png" style="width: 350px; height: 75px" />
                    </td>
                </tr>
                <tr>
                    <td style="padding-bottom: 15px">
                        <table class="text" style="width: 100%">
                            <tr>
                                <td style="text-align: left; font-weight: bold">Patient Name
                                </td>
                                <td>:</td>
                                <td style="text-align: left" colspan="5">
                                    <asp:Label ID="lblPname" runat="server" Font-Bold="False" Width="300px" />
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 15%; text-align: left; font-weight: bold">Hosp No.
                                </td>
                                <td style="width: 1%">:</td>
                                <td style="width: 46%; text-align: left">
                                    <asp:Label ID="lblHospNo" runat="server" />
                                </td>
                                <td style="width: 2%"></td>
                                <td style="width: 15%; text-align: left; font-weight: bold">Age
                                </td>
                                <td style="width: 1%">:</td>
                                <td style="width: 20%; text-align: left">
                                    <asp:Label ID="lblAge" runat="server" />
                                </td>
                            </tr>
                            <tr>
                                <td style="text-align: left; font-weight: bold">
                                    <asp:Label ID="lblVisitIDName" runat="server" Text="Visit ID" />
                                </td>
                                <td>:</td>
                                <td style="text-align: left">
                                    <asp:Label ID="lblVisitID" runat="server" />
                                </td>
                                <td></td>
                                <td style="text-align: left; font-weight: bold">
                                    <asp:Label ID="lblVdateName" runat="server" Text="Visit Date" />
                                </td>
                                <td>:</td>
                                <td style="text-align: left">
                                    <asp:Label ID="lblVdate" runat="server" />
                                </td>
                            </tr>
                            <tr>
                                <td style="text-align: left; font-weight: bold">DOB
                                </td>
                                <td>:</td>
                                <td style="text-align: left">
                                    <asp:Label ID="lbldob" runat="server" />
                                </td>
                                <td></td>
                                <td style="text-align: left; font-weight: bold">Barcode
                                </td>
                                <td>:</td>
                                <td style="text-align: left; vertical-align: top" rowspan="2">
                                    <asp:Label ID="lblBarcode" Font-Names="IDAutomationHC39M" runat="server" />
                                </td>
                            </tr>
                            <tr>
                                <td style="text-align: left; font-weight: bold">Req. By
                                </td>
                                <td>:</td>
                                <td style="text-align: left">
                                    <asp:Label ID="LblDr" runat="server" />
                                </td>
                                <td></td>
                                <td></td>
                                <td></td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td style="text-align: center">
                        <asp:Label ID="lblHeading" runat="server" Font-Bold="True" ForeColor="#FF3300"
                            Text="LABORTORY SERVICE REQUEST FORM" />
                    </td>
                </tr>
                <tr>
                    <td style="height: 250px; text-align: center; vertical-align: top; padding-bottom: 20px">
                        <asp:Label ID="lblMsg" runat="server" Font-Bold="True" ForeColor="#FF3300" />
                        <asp:GridView ID="gvSelected" runat="server" AutoGenerateColumns="False" BackColor="White"
                            GridLines="Both" Width="100%">
                            <Columns>
                                <asp:TemplateField HeaderText="No">
                                    <ItemTemplate>
                                        <%# Container.DataItemIndex + 1 %>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="5%" />
                                </asp:TemplateField>
                                <asp:BoundField DataField="pvrid" HeaderText="PVR ID">
                                    <ItemStyle HorizontalAlign="Center" Width="10%" />
                                </asp:BoundField>
                                <asp:BoundField HeaderText="Service ID" DataField="serviceid">
                                    <ItemStyle HorizontalAlign="Center" Width="10%" />
                                </asp:BoundField>
                                <asp:BoundField HeaderText="CPT" DataField="Code">
                                    <ItemStyle HorizontalAlign="Center" Width="10%" />
                                </asp:BoundField>
                                <asp:BoundField HeaderText="Service Name" DataField="servicename">
                                    <ItemStyle HorizontalAlign="Left" Width="30%" />
                                </asp:BoundField>
                                <asp:BoundField HeaderText="CPT Description" DataField="FullDescription">
                                    <ItemStyle HorizontalAlign="Left" Width="35%" />
                                </asp:BoundField>
                            </Columns>
                            <HeaderStyle HorizontalAlign="Center" BackColor="Silver" />
                            <RowStyle Font-Size="8pt" Height="20px" />
                        </asp:GridView>
                    </td>
                </tr>
                <tr>
                    <td style="text-align: left; padding-top: 10px; padding-bottom: 10px">
                        <b>Chief Complaints: </b>
                        <br />
                        <asp:Label ID="lblChiefComp" runat="server" />
                    </td>
                </tr>
                <tr>
                    <td style="text-align: center; font-weight: bold; color: #FF0000">
                        <asp:Label ID="lblSubhead" runat="server" Font-Bold="True" ForeColor="#FF3300"
                            Text="CODE ATTACHED BY DOCTORS" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:GridView ID="gvCodeByDoctors" runat="server" AutoGenerateColumns="False"
                            Caption="<b><font size=1px color=#990000></font></b>" CaptionAlign="Left" ShowFooter="false">
                            <Columns>
                                <asp:TemplateField HeaderText="No">
                                    <ItemTemplate>
                                        <%# Container.DataItemIndex + 1 %>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="5%" />
                                </asp:TemplateField>
                                <asp:BoundField DataField="icdcode" HeaderText="ICD Code">
                                    <ItemStyle Width="10%" />
                                </asp:BoundField>
                                <asp:BoundField DataField="icdname" HeaderText="ICD Name" HtmlEncode="False">
                                    <ItemStyle HorizontalAlign="Left" Width="40%" />
                                </asp:BoundField>
                                <asp:BoundField DataField="icddescription" HeaderText="Description">
                                    <ItemStyle HorizontalAlign="Left" Width="45%" />
                                </asp:BoundField>
                            </Columns>
                            <HeaderStyle HorizontalAlign="Center" />
                            <RowStyle Font-Size="8pt" Height="20px" />
                        </asp:GridView>
                    </td>
                </tr>
                <tr>
                    <td style="height: 50px; text-align: right; vertical-align: top">
                        <asp:Label ID="lblDrSign" runat="server" Font-Bold="True" />
                    </td>
                </tr>
                <tr>
                    <td style="text-align: center; vertical-align: top">______________________________________________________________________________
                    </td>
                </tr>
                <tr>
                    <td class="bottomlink" style="text-align: center">P.O.Box :48450 , DUBAI , UAE, Tel. : +97146030555, Fax : +97142988804<br />
                        Email : info@thumbayhospital.ae, Website : www.thumbayhospital.com
                    </td>
                </tr>
            </table>
        </center>
    </form>
</body>
</html>
