<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true"
    CodeFile="ReportReprint.aspx.cs" Inherits="Reports_ReportReprint" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript" src="../Scripts/Ajax.js"></script>
    <script type="text/javascript">
        function openwindow(id) {
            var hdVisitType = document.getElementById(id.replace('lnkView', 'hdVisitType'));
            var hdVisitId = document.getElementById(id.replace('lnkView', 'hdVisitId'));
            var LabIdForPDF = document.getElementById('<%= hdnLabIdForPDFLabResult.ClientID %>');
            var hdReqId = document.getElementById(id.replace('lnkView', 'hdRequestId'));
            var width = screen.width - 200;
            var height = screen.height - 200;
            if (hdReqId.value > LabIdForPDF.value)
                window.open('LabReportPDFViewer.aspx?PType=' + hdVisitType.value + '&Vid=' + hdVisitId.value + '&lid=' + hdReqId.value, 'MyHandle', 'left=100,top=100,width=' + width + ',height=' + height + ',scrollbars=1,resizable=1');
            else
                window.open('ReportReprintServices.aspx?PType=' + hdVisitType.value + '&Vid=' + hdVisitId.value + '&lid=' + hdReqId.value, 'MyHandle', 'left=100,top=100,width=' + width + ',height=' + height + ',scrollbars=1,resizable=1');
            return false;
        }
        var parentId;
        function showServices(xmlhttp, id) {
            if (xmlhttp) {
                var obj = null;
                obj = document.getElementById("dvPopup");
                obj.innerHTML = "";
                obj.innerHTML = xmlhttp.responseText;
                var scrobj = document.getElementById(parentId);
                var parent = scrobj.offsetParent;
                var posTop = scrobj.offsetTop + scrobj.offsetHeight;
                var posLeft = scrobj.offsetLeft - 500;
                while (parent != null) {
                    posTop += parent.offsetTop;
                    posLeft += parent.offsetLeft;
                    parent = parent.offsetParent;
                }
                obj.style.top = posTop + 'px';
                obj.style.left = posLeft + 'px';
                obj.style.display = "";
            }
            else {
                parentId = id;
                var ptype = document.getElementById('<%= ddlPatientType.ClientID %>');
                var visitid = document.getElementById(id.replace('lnkView', 'hdVisitId'))
                var lid = document.getElementById(id.replace('lnkView', 'hdRequestId'))
                var d = new Date();
                var url = "ReportReprint.aspx?ajaxfn=1&pty=" + ptype.value + "&lid=" + lid.value + "&vid=" + visitid.value + "&un=" + d.getMilliseconds();
                doAjax(url, 'showServices');
            }
        }
        function hidepopup() {
            var obj = document.getElementById("dvPopup");
            obj.style.display = 'none';
        }
    </script>
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <div align="center" style="width: 100%">
        <asp:HiddenField ID="hdnLabIdForPDFLabResult" Value="0" runat="server" />
        <table class="content-table" cellspacing="0">
            <tr>
                <td class="heading">
                    REPORT PRINT&nbsp;
                </td>
            </tr>
            <tr>
                <td class="msg">
                    <asp:Label ID="lblMessage" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td align="center">
                    <table style="padding: 20px; text-align: left">
                        <tr>
                            <td>
                                <b>Hospital No</b>
                            </td>
                            <td>
                                <b>Patient Name</b>
                            </td>
                            <td>
                                <b>Mobile No</b>
                            </td>
                            <td>
                                <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                                    <ContentTemplate>
                                        <asp:Label ID="lblVisitNo" Text="Visit No" runat="server" Font-Bold="True"></asp:Label>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="ddlPatientType" EventName="SelectedIndexChanged" />
                                    </Triggers>
                                </asp:UpdatePanel>
                            </td>
                            <td>
                                <b>
                                    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                        <ContentTemplate>
                                            <asp:Label ID="lblVisitDt" Text="Visit Date" runat="server"></asp:Label>
                                        </ContentTemplate>
                                        <Triggers>
                                            <asp:AsyncPostBackTrigger ControlID="ddlPatientType" EventName="SelectedIndexChanged" />
                                        </Triggers>
                                    </asp:UpdatePanel>
                                </b>
                            </td>
                            <td>
                                <b>Bar Code</b>
                            </td>
                            <td>
                                <b>Patient Type</b>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:TextBox ID="txtHospNo" runat="server" CssClass="txtBox"></asp:TextBox>
                                <cc1:FilteredTextBoxExtender ID="flHospNo" runat="server" FilterType="Numbers" TargetControlID="txtHospNo">
                                </cc1:FilteredTextBoxExtender>
                            </td>
                            <td>
                                <asp:TextBox ID="txtPatientName" runat="server" CssClass="txtBox"></asp:TextBox>
                            </td>
                            <td>
                                <asp:TextBox ID="txtMobileNo" runat="server" CssClass="txtBox"></asp:TextBox>
                                <td>
                                    <asp:TextBox ID="txtVisitNo" runat="server" CssClass="txtBox"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="flVisitNo" runat="server" FilterType="Numbers" TargetControlID="txtVisitNo">
                                    </cc1:FilteredTextBoxExtender>
                                </td>
                                <td>
                                    <asp:TextBox ID="txtVisitDt" runat="server" CssClass="txtBox"></asp:TextBox>
                                    <cc1:CalendarExtender ID="calVisitDt" runat="server" TargetControlID="txtVisitDt"
                                        CssClass="MyCalendar">
                                    </cc1:CalendarExtender>
                                </td>
                                <td>
                                    <asp:TextBox ID="txtBarcode" runat="server" CssClass="txtBox"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" FilterType="Numbers"
                                        TargetControlID="txtBarcode">
                                    </cc1:FilteredTextBoxExtender>
                                </td>
                                <td>
                                    <asp:DropDownList ID="ddlPatientType" runat="server" CssClass="txtBox" OnSelectedIndexChanged="ddlPatientType_SelectedIndexChanged"
                                        AutoPostBack="true">
                                        <asp:ListItem Text="Inpatient" Value="1"></asp:ListItem>
                                        <asp:ListItem Text="Outpatient" Value="2" Selected="True"></asp:ListItem>
                                        <asp:ListItem Text="Direct Patient" Value="3"></asp:ListItem>
                                    </asp:DropDownList>
                                </td>
                                <td>
                                </td>
                                <td>
                                    <asp:Button ID="btnSearch" runat="server" Text="Search" class="btn" OnClick="btnSearch_Click" />
                                </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td align="center">
                    <div>
                        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                            <ContentTemplate>
                                <asp:GridView ID="gvRequests" runat="server" CssClass="grid-view" BorderColor="#cccccc"
                                    BorderStyle="Solid" BorderWidth="1px" AutoGenerateColumns="False" Width="90%"
                                    OnRowDataBound="gvRequests_RowDataBound">
                                    <AlternatingRowStyle BackColor="white" />
                                    <Columns>
                                        <asp:BoundField ItemStyle-Width="100px" DataField="PatientNo" ItemStyle-HorizontalAlign="Center"
                                            HeaderText="Hospital No" />
                                        <asp:BoundField DataField="VisitNo" HeaderText="PVR No" ItemStyle-HorizontalAlign="Center"
                                            ItemStyle-Width="100px" />
                                        <asp:BoundField ItemStyle-Width="100px" DataField="VisitDate" ItemStyle-HorizontalAlign="Center"
                                            HeaderText="Appr. Date" DataFormatString="{0:dd-MM-yyyy}" />
                                        <asp:BoundField DataField="lid" HeaderText="Lab Id" ItemStyle-HorizontalAlign="Center"
                                            ItemStyle-Width="100px" />
                                        <asp:BoundField DataField="PatientName" HeaderText="Patient Name" ItemStyle-HorizontalAlign="Left" />
                                        <asp:BoundField ItemStyle-Width="100px" DataField="mobile" ItemStyle-HorizontalAlign="Center"
                                            HeaderText="Phone No" />
                                        <asp:TemplateField ItemStyle-Width="50px">
                                            <ItemTemplate>
                                                <asp:HiddenField ID="hdVisitId" Value='<%#Eval("VisitNo") %>' runat="server" />
                                                <asp:HiddenField ID="hdVisitType" Value='<%#Eval("VisitType") %>' runat="server" />
                                                <asp:HiddenField ID="hdRequestId" Value='<%#Eval("lid") %>' runat="server" />
                                                <asp:LinkButton ID="lnkView" runat="server" onmouseover="showServices(null,this.id);"
                                                    CssClass="lnkbtn" onmouseout="hidepopup();" CommandArgument='<%# Eval("VisitType") %>'
                                                    OnClientClick="openwindow(this.id); return false;">Print</asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                                <asp:UpdateProgress ID="UpdateProgress1" runat="server">
                                    <ProgressTemplate>
                                        <br />
                                        <br />
                                        <br />
                                        <asp:Image ID="Image1" ImageUrl="~/Image/Loading.gif" runat="server" ToolTip="loading... Please wait...." />
                                    </ProgressTemplate>
                                </asp:UpdateProgress>
                            </ContentTemplate>
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="btnSearch" EventName="Click" />
                                <asp:AsyncPostBackTrigger ControlID="ddlPatientType" EventName="SelectedIndexChanged" />
                            </Triggers>
                        </asp:UpdatePanel>
                        <br />
                        <br />
                        <br />
                    </div>
                </td>
            </tr>
        </table>
    </div>
    <div id="dvPopup" style="border: 2px solid black; font-family: Arial; font-size: small;
        position: absolute; padding: 10px 5px 10px 5px; left: 0; top: 0; width: 500px;
        z-index: 1000; display: none; background-color: #EFF2A4; text-align: left; vertical-align: middle">
    </div>
</asp:Content>
