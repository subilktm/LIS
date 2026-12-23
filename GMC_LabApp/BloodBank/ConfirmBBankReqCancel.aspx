<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="ConfirmBBankReqCancel.aspx.cs" Inherits="BloodBank_ConfirmBBankReqCancel" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <script type="text/javascript" language="javascript">
        function ToggleType(id) {
            var CType = document.getElementById(id);
            var DivCancel = document.getElementById('<%= DivCancel.ClientID %>');
            DivCancel.style.display = "inline";
            DivCancel.style.position = "absolute";
        }
        function CloseDiv() {
            var DivCancel = document.getElementById('<%= DivCancel.ClientID %>');
            DivCancel.style.display = 'none';
            return false;
        }
        function ShowDiv(id) {
            var DivCancel = document.getElementById('<%= DivCancel.ClientID %>');
            var parent = 400;
           
            var posLeft = 300;
            DivCancel.style.display = "inline";
            DivCancel.style.position = "absolute";
            DivCancel.style.left = posLeft + 'px';
            DivCancel.style.top = posTop + 'px';
            return false;
        }
        function ConfirmCancel() {
            var rslt = confirm("Are you sure to cancel this request ? ");
            if (rslt == true) {
                return true;
            }
            else {
                return false;
            }
            return false;
        } 
    
    </script>
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
     <div align="center">
     
      <table style="width: 70%;">
            <tr>
                <td class="heading">
                   Blood Bank Service Cancel Confirm
                </td>
            </tr>
            <tr>
                <td class="msg">
                    <asp:Label ID="lblMessage" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td align="center">
                 
                          <table>
                <tr>
                <td style="font-weight:bold">Select</td><td>:</td><td>
                    <asp:DropDownList ID="DrpSrchBy" runat="server">
                        <asp:ListItem Value="0">Select</asp:ListItem>
                        <asp:ListItem Value="1">IP No.</asp:ListItem>
                        <asp:ListItem Value="2">Hosp No.</asp:ListItem>
                    </asp:DropDownList>
                    </td>
                    <td><asp:TextBox ID="TxtSrch" runat="server" ></asp:TextBox></td>
                    <td>
                        
                        <asp:Button ID="btnSrch" runat="server" CssClass="btn" 
                            onclick="btnSrch_Click" Text="Search" />
                        
                    </td>
                </tr>
                </table>    
                </td>
            </tr>
            <tr>
                <td align="center">
                   <asp:GridView runat="server" ID="GvBBank" AutoGenerateColumns="False" Width="100%"
                                        BackColor="White" >
                                        <Columns>
                                            <asp:TemplateField>
                                                <HeaderTemplate>
                                                    SNo.
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <asp:Label runat="server"   ID="lbl_SerialNo" Text='<%#Container.DataItemIndex + 1 %>'></asp:Label>                                                   
                                                </ItemTemplate>
                                                <ItemStyle Width="30px" />
                                            </asp:TemplateField>
                                            <asp:TemplateField>
                                                <HeaderTemplate>
                                                    HospNo.                                                    
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lbl_HospNo" Text='<%#Eval("HospNo")%>'></asp:Label>
                                                </ItemTemplate>
                                                <ItemStyle Width="70px" />
                                            </asp:TemplateField>
                                            <asp:TemplateField>
                                                <HeaderTemplate>
                                                    Inpatient ID                                                   
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                <asp:Label runat="server" ID="lbl_IpNo" Text='<%#Eval("InpatientId")%>'></asp:Label>
                                                    
                                                </ItemTemplate>
                                                <ItemStyle Width="70px" />
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="ipname" HeaderText="IP Name" 
                                                ControlStyle-Width="200px" >
<ControlStyle Width="200px"></ControlStyle>
                                            </asp:BoundField>
                                            <asp:TemplateField>
                                                <HeaderTemplate>
                                                    Service
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lbl_Srvc" Text='<%#Eval("servicename")%>'></asp:Label>
                                                </ItemTemplate>
                                                <ItemStyle Width="300px" />
                                            </asp:TemplateField>
                                            <asp:TemplateField>
                                                <HeaderTemplate>
                                                    
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                <asp:LinkButton ID="LnkSelect" runat="server" 
                                                        Text="Select" 
                                                         onclick="LnkSelect_Click" ></asp:LinkButton>
                                                         <asp:HiddenField ID="hdnPvrId" runat="server" Value='<%#Eval("PvrId")%>' />
                                                         <asp:HiddenField ID="hdnHospNo" runat="server" Value='<%#Eval("HospNo")%>' /> 
                                                         <asp:HiddenField ID="hdnServId" runat="server" Value='<%#Eval("ServiceId")%>' />
                                                         <asp:HiddenField ID="hdnInpatientId" runat="server" Value='<%#Eval("InpatientId")%>' />
                                                         <asp:HiddenField ID="hdnBgrp" runat="server" Value='<%#Eval("Bgrp")%>' />
                                                         <asp:HiddenField ID="hdnQty" runat="server" Value='<%#Eval("Qty")%>' />
                                                         <asp:HiddenField ID="hdnIpName" runat="server" Value='<%#Eval("ipname")%>' />
                                                         <asp:HiddenField ID="hdnRType" runat="server" Value='<%#Eval("ReqType")%>' />
                                                         <asp:HiddenField ID="hdnFlag" runat="server" Value='<%#Eval("ConfirmFlag")%>' />
                                                         <asp:HiddenField ID="hdnReqDtlId" runat="server" Value='<%#Eval("ReqDtlId")%>' />
                                                       <%--  <asp:HiddenField ID="hdnCancelType" runat="server" Value='<%#Eval("CancelType")%>' />--%>
                                                         
                                                </ItemTemplate>
                                                </asp:TemplateField>
                                        </Columns>
                                        <HeaderStyle CssClass="gridheadcss" HorizontalAlign="Center" />
                                        <RowStyle CssClass="gridrowcss" />
                                        <EmptyDataTemplate>
                                                <asp:Label ID="Lbl_GridMessage" runat="server" ForeColor="Red" 
                                                    Text="No records found/already confirmed ">
                                            </asp:Label>
                                            </EmptyDataTemplate>
                                    </asp:GridView>
                </td>
            </tr>
            <tr>
                <td align="center">

              
                    </td>
            </tr>
        </table>

        <div id="DivCancel" runat="server" style="display:none;width:650px;background-color:White;border:1px solid;">
                <table style="width:100%">
                <tr>
                <td style="font-weight:bold;text-align:center;text-decoration:underline" colspan="3">Request Cancel Confirm</td><td style="text-align:right">
                  <asp:ImageButton runat="server" ID="imgcls" ImageUrl="~/images/cancel.gif" AlternateText="Cancel" 
                     OnClientClick="return CloseDiv();"  Height="19px" Width="18px" /></td>
                </tr>
                <tr>
                <td  colspan="3">
                <table>
                
                <tr>
                <td style="font-weight:bold;width:120px;font-size:11px;text-align:left">IP No.</td><td>:</td><td colspan="2" style="text-align:left">
                    <asp:Label ID="LblIpNo" runat="server"></asp:Label> </td>
                <td style="font-weight:bold;width:100px;font-size:11px;text-align:left">Hosp No.</td>
                <td>:</td>
                <td colspan="2" style="text-align:left"><asp:Label ID="LblHospNo" runat="server"></asp:Label> </td>
                </tr>
                
                <tr>
                <td style="font-weight:bold;width:120px;font-size:11px;text-align:left">Visit No.</td><td>
                    :</td><td colspan="2" style="text-align:left">
                        <asp:Label ID="LblPVRId" runat="server"></asp:Label>
                    </td>
                <td style="font-weight:bold;width:100px;font-size:11px;text-align:left">Invoice No.</td>
                <td>:</td>
                <td colspan="2" style="text-align:left">
                    <asp:Label ID="LblInvno" runat="server"></asp:Label>
                    </td>
                </tr>
                
                <tr>
                <td style="font-weight:bold;width:120px;font-size:11px;text-align:left">Patient Name</td><td>:</td>
                    <td colspan="6" style="text-align:left">
                    <asp:Label ID="LblPName" runat="server" ></asp:Label> </td>
                </tr>
                
                <tr>
                <td style="font-weight:bold;width:120px;font-size:11px;text-align:left">Service</td><td>
                    :</td>
                    <td colspan="6" style="text-align:left">
                        <asp:Label ID="LblSrvc" runat="server" ></asp:Label>
                    </td>
                </tr>
                
                <tr>
                <td style="font-weight:bold;width:120px;font-size:11px;text-align:left">Req.Type</td><td>:</td><td colspan="2" style="text-align:left">
                     <asp:Label ID="LblRType" runat="server"></asp:Label> 
                     </td>
                <td style="font-weight:bold;width:100px;font-size:11px;text-align:left">Component</td>
                <td>:</td>
                <td colspan="2" style="width:250px;text-align:left">
                    <asp:Label ID="LblComponent" runat="server"></asp:Label>
                    </td>
                </tr>
                
                <tr>
                <td style="font-weight:bold;width:120px;font-size:11px;text-align:left">Blood Group</td><td>:</td><td style="width:140px;text-align:left"><asp:Label ID="LblBgrp" runat="server"></asp:Label> </td>
                <td style="width:100px"></td>
                <td style="font-weight:bold;width:100px;font-size:11px;text-align:left">Quantity</td>
                <td>:</td>
                <td style="text-align:left"><asp:Label ID="LblQty" runat="server"></asp:Label> </td>
                <td>&nbsp;</td>
                </tr>
                </table>
                </td><td>&nbsp;</td>
                </tr>
                 <%--<tr>
                <td style="font-weight:bold;width:120px;font-size:11px;text-align:left">Type of Cancel  </td><td>:</td><td style="text-align:left">
                    <asp:RadioButtonList ID="RadCancelType" runat="server" Font-Bold="true" 
                        Font-Size="10px" 
                        RepeatDirection="Horizontal">
                        <asp:ListItem Value="1">Include Crossmatch</asp:ListItem>
                        <asp:ListItem Selected="True" Value="2">Exclude Crossmatch</asp:ListItem>
                    </asp:RadioButtonList>
                    
                    
                    
                    </td><td>&nbsp;</td>
                </tr>--%>
                <tr>
                <td style="font-weight:bold;width:120px;font-size:11px;text-align:left">Nurse Remarks</td><td>:</td><td style="text-align:left">
                <asp:Label ID="LblNurseRemarks" runat="server" ></asp:Label>
                    
                    
                    
                    </td><td>&nbsp;</td>
                </tr>
                <tr>
                <td style="font-weight:bold;width:120px;font-size:11px;text-align:left">Reason</td><td>:</td><td style="text-align:left">
                    <asp:TextBox ID="TxtReason" Width="400px" TextMode="MultiLine" runat="server"></asp:TextBox>
                    </td><td>&nbsp;</td>
                </tr>
                <tr>
                <td style="font-weight:bold">&nbsp;</td><td>&nbsp;</td><td>
                    <asp:Label ID="LblDesc" runat="server" Font-Size="9px" ForeColor="Blue"></asp:Label>
                    </td><td>&nbsp;</td>
                </tr>
                <tr>
                <td>&nbsp;</td><td>&nbsp;</td><td style="text-align:center">
                <div  class="l_btn">
                </div>
                    <asp:Button ID="btnReject" runat="server" CssClass="btn" 
                        OnClick="btnReject_Click" Text="Reject"  />
                         <div  class="r_btn">
                </div>
                <div  class="l_btn">
                </div>
                    <asp:Button ID="btnApprove" runat="server" CssClass="btn" 
                        OnClick="btnApprove_Click" Text="Approve"  />
                         <div  class="r_btn">
                </div>
                    </td><td>&nbsp;</td>
                </tr>
                <tr>
                <td>&nbsp;</td><td>&nbsp;</td><td style="text-align:center">
                    <asp:HiddenField ID="HdnReqDtlId" runat="server" Value="0" />
                     <asp:HiddenField ID="HdnPVRId" runat="server" Value="0" />
                     <asp:HiddenField ID="HdnServId" runat="server" Value="0" />
                    </td><td>&nbsp;</td>
                </tr>
                </table>
                </div>
     </div>
</asp:Content>

