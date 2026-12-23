<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Worklist_Report.aspx.cs" Inherits="MIS_Phlebotomy_Worklist_Report" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">

     <meta http-equiv="X-UA-Compatible" content="IE=EmulateIE7" />
    <link href="images/fav_icon.png" rel="shortcut icon" type="image/x-icon" />
    <link href="~/css/master.css" rel="stylesheet" type="text/css" />
    <link href="~/css/MyStyle.css" rel="stylesheet" type="text/css" />
    <link href="css/PopUp.css" rel="Stylesheet" type="text/css" />
    <link href="~/css/validationEngine.jquery.css" rel="stylesheet" type="text/css" />
    <title>Worklist Report</title>

    <style type="text/css">
       td {
    font-size: 16px;
    font-family: "Times New Roman", serif;
}
       .gridrow td {
    word-wrap: break-word;
    word-break: break-word;
    white-space: normal;
}
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <center>
            <table>
                <tr >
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
                    <td align="center">
                        <table class="style1">
                            <tr>
                                <td align="left" style="width: 95px">
                                    PatientName
                                </td>
                                <td align="left" style="width: 2px">
                                    :
                                </td>
                                <td align="left" colspan="4">
                                    <asp:Label ID="lblpname" runat="server"></asp:Label>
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
                                    <asp:Label ID="lblHospNo" runat="server"></asp:Label>
                                </td>
                                <td align="left" style="width: 50px">
                                    Date
                                </td>
                                <td align="left" style="width: 2px">
                                    :
                                </td>
                                <td align="left">
                                    <asp:Label ID="lblvisitdate" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td align="left" style="width: 95px">
                                    Company
                                </td>
                                <td align="left" style="width: 2px">
                                    :
                                </td>
                                <td align="left">
                                    <asp:Label ID="lblcompany" runat="server"></asp:Label>
                                </td>
                                <td align="left" style="width: 50px">
                                    Gender
                                </td>
                                <td align="left" style="width: 2px">
                                    :
                                </td>
                                <td align="left">
                                    <asp:Label ID="lblGender" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td align="left" style="width: 95px">
                                    DOB/Age
                                </td>
                                <td align="left" style="width: 2px">
                                    :
                                </td>
                                <td align="left">
                                     <asp:Label ID="lblDOB" runat="server"></asp:Label>
                                    /<asp:Label ID="lblAge" runat="server"></asp:Label>                      

                                </td>
                                <td align="left" style="width: 50px">
                                    Doctor
                                </td>
                                <td align="left" style="width: 2px">
                                    :
                                </td>
                                <td align="left">
                                    <asp:Label ID="lbldoctor" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td align="left" style="width: 95px">
                                   Location ID
                                </td>
                                <td align="left" style="width: 2px">
                                    :
                                </td>
                                <td align="left">
                                     <asp:Label ID="lblLocationid" runat="server"></asp:Label>
                                                         

                                </td>
                                <td align="left" style="width: 50px">
                                    Phone No
                                </td>
                                <td align="left" style="width: 2px">
                                    :
                                </td>
                                <td align="left">
                                    <asp:Label ID="lblMobile" runat="server"></asp:Label>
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
                                    <asp:TemplateField HeaderText="Sl.No." ItemStyle-Width="10px" ItemStyle-VerticalAlign="Middle">
                                        <ItemTemplate>
                                            <%#Container.DataItemIndex + 1%>
                                            <asp:HiddenField ID="hdnServiceID" runat="server" Value='<%#Eval("Serviceid") %>' />
                                            <asp:HiddenField ID="hdnOutside" runat="server" Value='<%#Eval("outside") %>' />
                                            <br />
                                            <asp:HiddenField ID="hdnPvrID" runat="server" Value='<%#Eval("pvrid") %>' />
                                            <br />
                                            <asp:HiddenField ID="hdVisitDate" runat="server" Value='<%#Eval("visitdate") %>' />
                                            <br />
                                            <asp:HiddenField ID="hdIsManual" runat="server" Value='<%#Eval("ismanualtest") %>' />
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
                                    <asp:BoundField DataField="apprstatus" HeaderText="Approval Status">
                                        <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                    </asp:BoundField>
                                    <asp:BoundField DataField="IsUrgent" HeaderText="Urgent">
                                        <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                    </asp:BoundField>
                                    <asp:BoundField DataField="SampleType" HeaderText="SampleType">
                                        <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                    </asp:BoundField>
                  <asp:BoundField DataField="Location" HeaderText="Location ID" HeaderStyle-Wrap="true">
                                        <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                    </asp:BoundField>
                                     <asp:BoundField DataField="Barcode" HeaderText="Barcode">
                                        <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                    </asp:BoundField>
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
                                <asp:BoundField DataField="doctor_desc" HeaderText="Doctor'sDescription">
                                        <ItemStyle HorizontalAlign="Center"></ItemStyle>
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