<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="DoctorIntimation.aspx.cs" Inherits="BloodBank_DoctorIntimation" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript">
        function ShowBBank(id) {

            var hdnservid = document.getElementById(id.replace('LnkIntimate', 'hdnServiceID')).value;
            var hdnvisitid = document.getElementById(id.replace('LnkIntimate', 'hdnVisitId')).value;
            var hdnpvrid = document.getElementById(id.replace('LnkIntimate', 'hdnPvrID')).value;
            var hdnReqDtlid = document.getElementById(id.replace('LnkIntimate', 'hdnReqDtlId')).value;
            var divBBank = document.getElementById('<%= divBBank.ClientID %>');           
            document.getElementById('<%= hdnservid.ClientID %>').value = hdnservid;
            document.getElementById('<%= hdnvisitid.ClientID %>').value = hdnvisitid;
            document.getElementById('<%=hdnPVRId.ClientID %>').value = hdnpvrid;
            document.getElementById('<%=hdnReqDtlId.ClientID %>').value =hdnReqDtlid;
            var parentId = document.getElementById(id);
            var parent = parentId.offsetParent;
            var posTop = parent.offsetTop;
            if (posTop < 100)
                posTop = 200;
            var posLeft = parent.offsetLeft - 120;
            divBBank.style.display = "inline";
            divBBank.style.position = "absolute";
            divBBank.style.left = posLeft + 'px';
            divBBank.style.top = posTop + 'px';
            return false;           
        }
        function CloseBBankDiv() {
            document.getElementById('<%= TxtLabRemarks.ClientID %>').value = "";
            var divBBank = document.getElementById('<%= divBBank.ClientID %>');
            divBBank.style.display = 'none';
            document.getElementById('<%=hdnservid.ClientID %>').value = "0";
            document.getElementById('<%=hdnvisitid.ClientID %>').value = "0";
            return false;
        }
    </script>
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <div align="center">
        <table style="width: 100%;">
            <tr>
                <td class="heading">
                   Doctor Intimation
                </td>
            </tr>
            <tr>
                <td class="msg">
                    
                </td>
            </tr>
            <tr>
                <td align="center">
                 
                          <table style="text-align: left">
                        <tr>
                            <td>
                                <b>Hospital No</b>
                            </td>
                            <td>
                                <b>
                                    <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                                        <ContentTemplate>
                                            <asp:Label ID="lblVisitNo" Text="Visit No" runat="server"></asp:Label>
                                        </ContentTemplate>
                                        <Triggers>
                                            <asp:AsyncPostBackTrigger ControlID="ddlPatientType" EventName="SelectedIndexChanged" />
                                        </Triggers>
                                    </asp:UpdatePanel>
                                </b>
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
                                <asp:DropDownList ID="ddlPatientType" runat="server" CssClass="txtBox" OnSelectedIndexChanged="ddlPatientType_SelectedIndexChanged"
                                    AutoPostBack="true">
                                    <asp:ListItem Text="Select" Value="0"></asp:ListItem>
                                     <asp:ListItem Text="Inpatient" Value="1" ></asp:ListItem>  
                                    <asp:ListItem Text="Outpatient" Value="2" Selected="True"></asp:ListItem> 
                                                                   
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
                        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                            <ContentTemplate>

                            <asp:Label ID="lblMessage" runat="server" ForeColor="Red" Font-Bold="true"  ></asp:Label>
                                <asp:GridView ID="gvRequests" runat="server" CssClass="grid-view" BorderColor="#222222" BorderStyle="Solid" BorderWidth="1px" AutoGenerateColumns="False" Width="70%"
                                    >
                                    <Columns>
                                        <asp:BoundField ItemStyle-Width="100px" ItemStyle-HorizontalAlign="Center"  
                                            DataField="hospno" HeaderText="Hospital No" >
                                        <ItemStyle HorizontalAlign="Center" Width="100px" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="visitid" ItemStyle-HorizontalAlign="Center" 
                                            HeaderText="PVR No" ItemStyle-Width="75px" >
                                        <ItemStyle HorizontalAlign="Center" Width="75px" />
                                        </asp:BoundField>
                                        <asp:BoundField ItemStyle-Width="85px" ItemStyle-HorizontalAlign="Center" 
                                            DataField="visitdate" HeaderText="Visit Date"
                                            DataFormatString="{0:dd-MM-yyyy}" >
                                        <ItemStyle HorizontalAlign="Center" Width="85px" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="PatientName" HeaderText="Patient Name" 
                                            ItemStyle-HorizontalAlign="Left" >
                                        <ItemStyle HorizontalAlign="Left" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="Room" HeaderText="Room" ItemStyle-HorizontalAlign="Left"
                                            ItemStyle-Width="100px" >
                                        <ItemStyle HorizontalAlign="Left" Width="100px" />
                                        </asp:BoundField>
                                        <asp:BoundField ItemStyle-Width="250px" DataField="Company" HeaderText="Company"
                                            ItemStyle-ForeColor="Green" ItemStyle-Font-Bold="true" 
                                            ItemStyle-HorizontalAlign="Left" >
                                        <ItemStyle Font-Bold="True" ForeColor="Green" HorizontalAlign="Left" 
                                            Width="250px" />
                                        </asp:BoundField>
                                        <asp:TemplateField ItemStyle-Width="30px">
                                            <ItemTemplate>
                                                <asp:HiddenField ID="hdVisitType" Value='<%#Eval("ptype") %>' runat="server" />
                                                <asp:HiddenField ID="hdVisitId" Value='<%#Eval("visitid") %>' runat="server" />
                                                <asp:LinkButton ID="lnkView" runat="server" onclick="lnkView_Click" >View</asp:LinkButton>
                                            </ItemTemplate>
                                            <ItemStyle Width="30px" />
                                        </asp:TemplateField>
                                    </Columns>
                                    
                                </asp:GridView>
                             <br />
                              <br />
                                  <div>
                            <asp:GridView ID="gvservices" runat="server" AutoGenerateColumns="False" DataKeyNames="pvrid"
                                ShowFooter="false" Width="75%" onrowdatabound="gvservices_RowDataBound">
                                <Columns>
                                    <asp:TemplateField HeaderText="Sno." ItemStyle-Width="10px" >
                                        <ItemTemplate>
                                            <%#Container.DataItemIndex + 1%>
                                            <asp:HiddenField ID="hdnServiceID" runat="server" Value='<%#Eval("Serviceid") %>' />
                                            <asp:HiddenField ID="hdnOutside" runat="server" Value='<%#Eval("outside") %>' />
                                            <asp:HiddenField ID="hdnVisitId" runat="server" Value='<%#Eval("visitid") %>' />
                                           
                                            <asp:HiddenField ID="hdnPvrID" runat="server" Value='<%#Eval("pvrid") %>' />
                                          
                                            <asp:HiddenField ID="hdVisitDate" runat="server" Value='<%#Eval("visitdate") %>' />
                                        
                                            <asp:HiddenField ID="hdIsManual" runat="server" Value='<%#Eval("ismanualtest") %>' />
                                            <asp:HiddenField ID="hdnReqDtlId" runat="server" Value='<%#Eval("ReqDtlId") %>' />
                                            <asp:HiddenField ID="HdnBgroupId" runat="server" Value='<%#Eval("BloodGroupId") %>' />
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
                                         <ItemStyle Width="100" HorizontalAlign="Left"></ItemStyle>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="Requester" HeaderText="Requested By">
                                        <ItemStyle Width="100" HorizontalAlign="Left"></ItemStyle>
                                    </asp:BoundField>
                                    <asp:BoundField DataField="RequiredOn" HeaderText="Required on"  dataformatstring="{0:dd/MM/yyyy hh.mm.ss tt}" >
                                        <ItemStyle Width="170" HorizontalAlign="Left"></ItemStyle>
                                    </asp:BoundField>
                                   <%-- <asp:BoundField DataField="subdeptname" HeaderText="SubDepartment">
                                        <ItemStyle Width="200px" HorizontalAlign="Left"></ItemStyle>
                                    </asp:BoundField>--%>
                                    <asp:BoundField DataField="Servicename" HeaderText="Service Name">
                                        <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                    </asp:BoundField>
                                    <asp:TemplateField HeaderText="">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="LnkIntimate" OnClientClick="return ShowBBank(this.id);"  runat="server"> Select </asp:LinkButton>   
                                            <asp:Label ID="LblInvalidBGrp" runat="server" Text=""></asp:Label>                                        
                                        </ItemTemplate>                                        
                                        <ItemStyle HorizontalAlign="Center" />
                                        <FooterStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                </Columns>
                                <HeaderStyle Height="20px" HorizontalAlign="Center" />
                              
                                <EmptyDataTemplate>
                                                <asp:Label ID="Lbl_GridMessage" runat="server" ForeColor="Red" 
                                                    Text="No records found /already intimated ">
                                            </asp:Label>
                                            </EmptyDataTemplate>
                            </asp:GridView>
                        </div>

                         <div id="divBBank" style="display:none;width:400px;background-color:White;border:1px solid;" runat="server"  >
                         <table style="width:400px;">
                        <tr >
                         <td colspan="2" style="text-align:right;font-weight:bold">
                         <asp:Label ID="Label1" Font-Underline="true" Text="Intimate Doctor" runat="server" Width="150px"></asp:Label>
                          </td>
                          <td style="width:350px;text-align:right"><asp:ImageButton runat="server" ID="btnClsBBankdDiv" ImageUrl="~/images/cancel.gif" AlternateText="Cancel" 
                     OnClientClick="return CloseBBankDiv();"  Height="19px" Width="18px" />
                          </td>
                         </tr> 
                <tr><td style="width:120px;text-align:left;font-size:12px;font-weight:bold"> Blood Status</td><td style="width:1px">
                    :</td>
                <td style="width:350px;text-align:left"> 
                    <asp:RadioButtonList ID="radBtnStatus" runat="server" 
                        RepeatDirection="Horizontal">
                        <asp:ListItem Selected="True" Value="1">Available</asp:ListItem>
                        <asp:ListItem Value="2">Unavailable</asp:ListItem>
                    </asp:RadioButtonList>
                       </td>
                       
                </tr>
                             <tr>
                                 <td style="width:120px;text-align:left;font-size:12px;font-weight:bold">
                                     Remarks</td>
                                 <td style="width:1px">
                                     :</td>
                                 <td style="width:350px;text-align:left">
                                     <asp:TextBox ID="TxtLabRemarks" MaxLength="200" TextMode="MultiLine" runat="server"></asp:TextBox>
                                 </td>
                             </tr>
                             <tr>
                                 <td>
                                     &nbsp;</td>
                                 <td>
                                     &nbsp;</td>
                                 <td>
                                     
                                     <asp:Button ID="BtnIntimate" runat="server" class="btn" 
                                         onclick="BtnIntimate_Click"  
                                         Text="Intimate" />
                                     <asp:HiddenField id="hdnservid" runat="server" Value="0" />
                                     <asp:HiddenField id="hdnvisitid" runat="server" Value="0" />
                                     <asp:HiddenField id="hdnPVRId" runat="server" Value="0" />
                                     <asp:HiddenField id="hdnReqDtlId" runat="server" Value="0" />
                                 </td>
                             </tr>
                </table>
                        </div>
                            </ContentTemplate>
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="btnSearch" EventName="Click" />  
                                <asp:AsyncPostBackTrigger ControlID="BtnIntimate" EventName="Click" />                              
                            </Triggers>
                        </asp:UpdatePanel>
                    </div>
                </td>
            </tr>
            <tr>
                <td align="center">

              
                    </td>
            </tr>
        </table>
    </div>
</asp:Content>

