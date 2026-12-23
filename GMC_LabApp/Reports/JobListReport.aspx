<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true"
    CodeFile="JobListReport.aspx.cs" Inherits="Reports_JobListReport" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script src="../Scripts/jquery-1.11.1.min.js" type="text/javascript"></script>
    <script src="../Scripts/jquery-ui.min.js" type="text/javascript"></script>
    <script src="../Scripts/jquery-ui-timepicker-addon.js" type="text/javascript"></script>
    <link href="../Style/jquery-ui.css" rel="stylesheet" type="text/css" />
    <link href="../Style/jquery-ui-timerpicker-addon.css" rel="stylesheet" type="text/css" />
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <style type="text/css">
        .ui-datepicker
        {
            width: 220px;
            font-size: 11px;
        }
    </style>
    <script type="text/javascript">
        $(document).ready(function () {

            var txt = $("[id*='txtFromDate']");
            txt.datetimepicker({
                dateFormat: "mm/dd/yy",
                timeFormat: "hh:mm:ss TT",
                changeMonth: true,
                changeYear: true

            });

            txt = $("[id*='txtToDate']");
            txt.datetimepicker({
                dateFormat: "mm/dd/yy",
                timeFormat: "hh:mm:ss TT",
                changeMonth: true,
                changeYear: true

            });
        });
        function PrintPage(e) {
            e.preventDefault();
            var divToPrint = document.getElementById('divJobList');
            var popupWin = window.open('', '_blank', 'width=1000,height=1000,location=no,left=10,top=20');
            popupWin.document.open();
            popupWin.document.write('<html><head></head>');
            popupWin.document.write('<body onload="window.print()" style="background:none !important">');
            //            popupWin.document.write('<table><tr><td align="center"><div class="divHeader"><img src ="../images/thumbay_labs.jpg" /><br/><br/></div></td></tr>');
            popupWin.document.write('<table><tr><td align="center"><img src ="../images/thumbay_labs.jpg" /><br/><br/></td></tr>');
            popupWin.document.write('<tr><td>' + divToPrint.outerHTML + '</td></tr>');
            popupWin.document.write('<tr><td><div style="margin-left:40px;font-weight:bold;"><div>Despatch Date: ' + '<%= DateTime.Now.ToString("dd MMMM yyyy hh:mm tt") %>' + '</div><div>Printed By: ' + '<%= HttpContext.Current.Session["UserId"].ToString() %>' + '</div></div></td></tr></table>');
            popupWin.document.write('</body></html>');
            popupWin.document.close();
        }
    </script>
    <div align="center" style="width: 100%">
        <table class="content-table" cellspacing="0">
            <tr>
                <td class="heading">
                    Job List&nbsp;
                </td>
            </tr>
            <tr>
                <td class="msg">
                    <asp:Label ID="lblMessage" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td align="center">
                    <table style="padding:20px 50px;">
                        <tr>
                            <td style="width:120px;">
                                From Date
                            </td>
                            <td>
                                <asp:TextBox ID="txtFromDate" runat="server" Text="" CssClass="txtBox"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtFromDate"
                                    ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                            </td>
                            <td>
                            </td>
                        </tr>
                        <tr>
                            <td style="vertical-align: top;">
                                To Date
                            </td>
                            <td>
                                <asp:TextBox ID="txtToDate" runat="server" Text="" CssClass="txtBox"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtToDate"
                                    ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                            </td>
                            <td>
                            </td>
                        </tr>
                        <tr>
                            <td style="vertical-align: top;">
                                Sample Status
                            </td>
                            <td>
                                <asp:DropDownList ID="ddlSampleStatus" runat="server" 
                                    CssClass="txtBox ddl">
                                    <asp:ListItem>Approved</asp:ListItem>
                                    <asp:ListItem>Received</asp:ListItem>
                                    <asp:ListItem Selected="True">All</asp:ListItem>
                                </asp:DropDownList>
                            </td>
                        </tr>
                        <tr>
                            <td>
                            </td>
                            <td colspan="2">
                                <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn" OnClick="btnSearch_Click" />
                                <asp:Button ID="btnExport" runat="server" Text="Export" CssClass="btn" OnClick="btnExport_Click" />
                                <asp:Button ID="btnPrint" Text="Print" runat="server" Visible="false" OnClientClick="javascript:PrintPage(event);"
                                    CssClass="btn" />
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td>
                </td>
            </tr>
            <tr>
                <td align="center">
                    <div style="max-height: 100%;padding-bottom:50px;">
                        <div id="divJobList">
                            <table>
                                <tr>
                                    <td>
                                        <table style="margin-bottom: 20px;">
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblLocation" runat="server" Style="margin-left: 40px;"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblFromDate" runat="server" Style="margin-left: 40px"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblToDate" runat="server" Style="margin-left: 40px"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="center">
                                        <asp:GridView ID="gvJobList" runat="server" AutoGenerateColumns="False" CssClass="grid-view"
                                            BorderColor="#cccccc" BorderStyle="Solid" BorderWidth="1px" Width="90%">
                                            <AlternatingRowStyle BackColor="white" />
                                            <Columns>
                                                <asp:TemplateField HeaderText="S No">
                                                    <ItemTemplate>
                                                        <%#Container.DataItemIndex + 1%>
                                                    </ItemTemplate>
                                                    <ItemStyle Width="40px" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                </asp:TemplateField>
                                                <asp:BoundField HeaderText="Patient No" DataField="PatientNo">
                                                    <ItemStyle Width="80px" />
                                                </asp:BoundField>
                                                <asp:BoundField HeaderText="Accession No" DataField="Accession_No">
                                                    <ItemStyle Width="100px" />
                                                </asp:BoundField>
                                                <asp:BoundField HeaderText="Patient Name" DataField="PatientName" />
                                                <asp:BoundField HeaderText="Age" DataField="Age">
                                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                                </asp:BoundField>
                                                <asp:BoundField HeaderText="Gender" DataField="Gender" />
                                                <asp:BoundField HeaderText="Test Name" DataField="TestName" />
                                                <asp:BoundField HeaderText="Sample Status" DataField="Sample_Status">
                                                    <ItemStyle Width="150px" />
                                                </asp:BoundField>
                                                <asp:BoundField HeaderText="Approved Date" DataField="app_date">
                                                    <ItemStyle Width="150px" />
                                                </asp:BoundField>
                                            </Columns>
                                        </asp:GridView>
                                    </td>
                                </tr>
                                <tr>
                                <td style="height:15px" ></td>
                                </tr>
                            </table>
                        </div>
                    </div>
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
