<%@ Page Title="Barcode Re-Print" Language="C#" MasterPageFile="~/MasterPage.master"
    AutoEventWireup="true" CodeFile="BarcodeReprint.aspx.cs" Inherits="Reports_BarcodeReprint" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript">
        function Reprint(id) {
            var hdBarcode = document.getElementById(id.replace('lnkView', 'hdBarcode'));
            var hdHospNo = document.getElementById(id.replace('lnkView', 'hdHospNo'));
            var hdGender = document.getElementById(id.replace('lnkView', 'hdGender'));
            var hdDOB = document.getElementById(id.replace('lnkView', 'hdDOB'));
            var hdPatInit = document.getElementById(id.replace('lnkView', 'hdPatInit'));


            var lblHospNo = document.getElementById('<%=lblHospNo.ClientID %>');
            var lblMobNo = document.getElementById('<%=lblMobNo.ClientID %>');
            var lblBarcode = document.getElementById('<%=lblBarcode.ClientID %>');
            lblMobNo.innerText = hdPatInit.value;
            lblHospNo.innerText = hdHospNo.value + '-' + hdDOB.value + '-' + hdGender.value;
            lblBarcode.innerText = '*' + hdBarcode.value + '*';
            var printContent = document.getElementById('BarcodePrint');
            var w = 600;
            var h = 400;
            var l = (window.screen.availWidth - w) / 2 + 50;
            var t = (window.screen.availHeight - h) / 2;
            sOption = "toolbar=no,location=no,directories=no,menubar=no,scrollbars=yes,width=" + w + ",height=" + h + ",left=" + l + ",top=" + t;
            var sDivText = printContent.innerHTML;
            var objWindow = window.open("", "Print", sOption);
            objWindow.document.write("<html><head></head><body leftmargin='10'><div>" + sDivText + "</div></body></html>");
            objWindow.document.close();
            objWindow.print();
            objWindow.close();
        }
        function ReprintService(id) {
            var hdVisitType = document.getElementById(id.replace('lnkViewService', 'hdVisitType'));
            var hdVisitId = document.getElementById(id.replace('lnkViewService', 'hdVisitId'));
            var LabId = document.getElementById(id.replace('lnkViewService', 'HdLabid'));
            var width = screen.width - 200;
            var height = screen.height - 200;
            window.open('BarcodeServices.aspx?PType=' + hdVisitType.value + '&Vid=' + hdVisitId.value + '&lid=' + LabId.value, 'MyHandle', 'left=100,top=100,width=' + width + ',height=' + height + ',scrollbars=1,resizable=1');
            return false;
        }
        function SampleBarcodePrint(id) {
            var hdVisitType = document.getElementById(id.replace('lnkSampleBarcode', 'hdVisitType'));
            var LabId = document.getElementById(id.replace('lnkSampleBarcode', 'HdLabid'));
            window.open('SampleBarcodePrint.aspx?PType=' + hdVisitType.value + '&lid=' + LabId.value + '&Flag=1&SBarcode=0', 'SampleBarcode', 'left=100,top=100,width=700,height=400,scrollbars=1,resizable=1');


            return false;
        }
    </script>
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <div align="center" style="width: 100%">
        <table class="content-table" cellspacing="0">
            <tr>
                <td class="heading">
                    BARCODE RE-PRINT&nbsp;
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
                                <td>
                                    <asp:TextBox ID="txtMobileNo" runat="server" CssClass="txtBox"></asp:TextBox>
                                </td>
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
                                    <asp:Button ID="btnSearch" runat="server" Text="Search" class="btn" OnClick="btnSearch_Click" />
                                </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td align="center">
                    <div style="max-height: 600px; overflow: auto;">
                        <asp:GridView ID="gvRequests" runat="server" AutoGenerateColumns="False" CssClass="grid-view"
                            BorderColor="#cccccc" BorderStyle="Solid" BorderWidth="1px" Width="90%" OnRowDataBound="gvRequests_RowDataBound">
                            <AlternatingRowStyle BackColor="white" />
                            <Columns>
                                <asp:BoundField ItemStyle-Width="100px" DataField="PatientNo" ItemStyle-HorizontalAlign="Center"
                                    HeaderText="Hospital No" />
                                <asp:BoundField DataField="VisitNo" HeaderText="PVR No" ItemStyle-HorizontalAlign="Center"
                                    ItemStyle-Width="100px" />
                                <asp:BoundField ItemStyle-Width="150px" DataField="VisitDate" ItemStyle-HorizontalAlign="Center"
                                    HeaderText="Approved Date" DataFormatString="{0:dd/MM/yyyy hh:mm:ss tt}" />
                                <asp:BoundField DataField="PatientName" HeaderText="Patient Name" ItemStyle-HorizontalAlign="Left" />
                                <asp:BoundField ItemStyle-Width="100px" DataField="mobile" HeaderText="Phone No"
                                    ItemStyle-HorizontalAlign="Center" />
                                <asp:BoundField ItemStyle-Width="100px" DataField="barcode" HeaderText="Barcode"
                                    ItemStyle-HorizontalAlign="Center" />
                                <asp:TemplateField ItemStyle-Width="50px">
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hdHospNo" Value='<%#Eval("PatientNo") %>' runat="server" />
                                        <asp:HiddenField ID="hdVisitId" Value='<%#Eval("VisitNo") %>' runat="server" />
                                        <asp:HiddenField ID="hdBarcode" Value='<%#Eval("barcode") %>' runat="server" />
                                        <asp:HiddenField ID="hdVisitType" Value='<%#Eval("VisitType") %>' runat="server" />
                                        <asp:HiddenField ID="hdPatInit" Value='<%#Eval("PatInit") %>' runat="server" />
                                        <asp:HiddenField ID="hdGender" Value='<%#Eval("Gender") %>' runat="server" />
                                        <asp:HiddenField ID="hdDOB" Value='<%#Eval("DOB") %>' runat="server" />
                                        <asp:HiddenField ID="HdLabid" Value='<%#Eval("lid") %>' runat="server" />
                                        <asp:LinkButton ID="lnkView" runat="server" CommandArgument='<%#  Eval("VisitType") %>'
                                            CssClass="lnkbtn" OnClientClick="Reprint(this.id); return false;">Print</asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-Width="50px">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkViewService" runat="server" CommandArgument='<%# Eval("VisitType") %>'
                                            CssClass="lnkbtn" OnClientClick="ReprintService(this.id); return false;">Service</asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                 <asp:TemplateField ItemStyle-Width="50px">
            <ItemTemplate>
                
                    <asp:LinkButton ID="lnkSampleBarcode"  CssClass="lnkbtn" runat="server" CommandArgument='<%# Eval("VisitType") %>' OnClientClick="SampleBarcodePrint(this.id); return false;">BarcodeNew</asp:LinkButton>
       
             </ItemTemplate>
            </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                        <div id="BarcodePrint" style="padding-left: 120px;">
                            <asp:Label ID="lblHospNo" runat="server" CssClass="largetext" Font-Size="7" Height="10px"
                                Text=""></asp:Label>
                            <br />
                            <asp:Label ID="lblMobNo" runat="server" CssClass="largetext" Font-Size="7" Height="7px"
                                Text=""></asp:Label>  
                            <br />
                            <asp:Label ID="lblBarcode" Font-Names="IDAutomationHC39M" Font-Size="10" runat="server"
                                CssClass="largetext1" Text=""></asp:Label></div>
                    </div>
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
