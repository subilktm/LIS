<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="InsuranceRejectedServiceReportPrint.aspx.cs" Inherits="Reports_InsuranceRejectedServiceReportPrint" %>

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
                    Lab Test -Insurance Rejected Services Report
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
                                Hosp No
                            </th>
                            <th style="width: 70px">
                                PVR No:
                            </th>
                            <th style="width: 100px">
                               PVR Date
                            </th>
                            <th style="width: 70px">
                                Contact No
                            </th>
                            <th style="width: 70px">
                                Service ID
                            </th>
                            <th style="width: 170px">
                                Service Name
                            </th>
                            <th style="width: 70px">
                                Copay
                            </th>
                            <th style="width: 70px">
                                Self-Pay Price
                            </th>
                            <th style="width: 70px">
                                Balance Amount
                            </th>
                            <th style="width: 70px">
                                Status(SelfPay/ Discarded Sample)
                            </th>
                            <th style="width: 50px">
                                Remarks
                            </th>
                        </tr>
                        <asp:Repeater ID="rptRequest" runat="server">
                            <ItemTemplate>
                                <tr>
                                    <td>
                                        <%# Container.ItemIndex + 1 %>
                                    </td>
                                    <td>
                                        <%# Eval("HospNo")%>
                                    </td>
                                    <td>
                                        <%# Eval("VisitId")%>
                                    </td>
                                    <td style="text-align: left">
                                        <%# Eval("VisitDate")%>
                                    </td>
                                    <td>
                                        <%# Eval("ContactNo")%>
                                    </td>
                                    <td>
                                        <%# Eval("ServiceId")%>
                                    </td>
                                    <td>
                                        <%# Eval("ServiceName")%>
                                    </td>
                                    <td>
                                        <%# Eval("Copay")%>
                                    </td>
                                    <td>
                                        <%# Eval("ServiceAmount")%>
                                    </td>
                                    <td>
                                        <%# Eval("BalanceAmount")%>
                                    </td>
                                    <td>
                                        <%# Eval("Status")%>
                                    </td>
                                    <td>
                                        <%# Eval("Remarks")%>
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
