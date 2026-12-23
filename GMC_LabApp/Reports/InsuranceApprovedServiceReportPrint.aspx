<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="InsuranceApprovedServiceReportPrint.aspx.cs" Inherits="Reports_InsuranceApprovedServiceReportPrint" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <meta http-equiv="X-UA-Compatible" content="IE=EmulateIE8" />
    <link href="../Style/MyStyle.css" rel="stylesheet" type="text/css" />
    <link href="../Style/lab_master.css" rel="stylesheet" type="text/css" />
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div style="width: 100%; text-align: center" class="text">
        <table style="width: 100%">
            <tr>
                <td>
                    <h2>
                        Thumbay Lab</h2>
                </td>
            </tr>
            <tr>
                <td>
                </td>
            </tr>
            <tr>
                <td class="heading">
                    Lab Test -Insurance Approved Services Report
                </td>
            </tr>
            <tr>
                <td>
                    <table style="width: 100%;" cellspacing="0" class="tblrpt">
                        <tr>
                            <th style="width: 50px">
                                SL No
                            </th>
                            <th style="width: 70px">
                                Visit Date
                            </th>
                            <th style="width: 70px">
                                Number of Services raised by Clinicians
                            </th>
                            <th style="width: 70px">
                                Total Sample Collected
                            </th>
                            <th style="width: 100px">
                               Billed Services availed
                            </th>
                            <th style="width: 70px">
                                Approved but not availed services
                            </th>
                            <th style="width: 70px">
                                Pending Approvals
                            </th>
                        </tr>
                        <asp:Repeater ID="rptRequest" runat="server">
                            <ItemTemplate>
                                <tr>
                                    <td>
                                        <%# Container.ItemIndex + 1 %>
                                    </td>
                                    <td>
                                        <%# Eval("VisitDate")%>
                                    </td>
                                    <td>
                                        <%# Eval("TotalCount")%>
                                    </td>
                                    <td>
                                        <%# Eval("SampleCollected")%>
                                    </td>
                                    <td>
                                        <%# Eval("ApprovedBilledServices")%>
                                    </td>
                                    <td>
                                        <%# Eval("ApprovedNotBilledServices")%>
                                    </td>
                                    <td>
                                        <%# Eval("PendingApprServices")%>
                                    </td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </table>
                </td>
            </tr>
        </table>
    </div>
    </form>
</body>
</html>
