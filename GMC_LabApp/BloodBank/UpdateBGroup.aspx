<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="UpdateBGroup.aspx.cs" Inherits="BloodBank_UpdateBGroup" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script type="text/javascript">
    function Val() {
        var BloodGroups = document.getElementById('<%= DrpBloodGroups.ClientID %>');
        if (BloodGroups.options[BloodGroups.selectedIndex].value == "0") {
            alert("Please select blood group");
            BloodGroups.focus();
            return false;
        }
        return true;
    }
    function ShowDiv() {

        var divBBank = document.getElementById('<%= DivBBank.ClientID %>');
        var posTop = 200;
        var posLeft = 200;
        divBBank.style.display = "inline";
        divBBank.style.position = "absolute";
        divBBank.style.left = posLeft + 'px';
        divBBank.style.top = posTop + 'px';     
        return false;
    }
    function CloseDiv() {       
        var divBBank = document.getElementById('<%= DivBBank.ClientID %>');
        divBBank.style.display = 'none';
        return false;
    }
</script>
<asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
      <div align="center">
        <table style="width: 90%;">
            <tr>
                <td class="heading">
                    UPDATE BLOOD GROUP</td>
            </tr>
            <tr>
                <td class="msg">
                    <asp:Label ID="lblMessage" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td align="center">
                    &nbsp;</td>
            </tr>
            <tr>
                <td align="center">
                    <div style="max-height: 400px; overflow: auto;">
                       
                                <asp:GridView ID="gvRequests" runat="server" CssClass="grid-view" BorderColor="#222222" BorderStyle="Solid" BorderWidth="1px" AutoGenerateColumns="False" >
                                    <Columns>
                                        <asp:BoundField ItemStyle-Width="100px" ItemStyle-HorizontalAlign="Center"  
                                            DataField="HospNo" HeaderText="Hospital No." >
<ItemStyle HorizontalAlign="Center" Width="100px"></ItemStyle>
                                        </asp:BoundField>
                                        <asp:BoundField DataField="InpatientId" ItemStyle-HorizontalAlign="Center" 
                                            HeaderText="Inpatient No." ItemStyle-Width="100px" >
<ItemStyle HorizontalAlign="Center" Width="100px"></ItemStyle>
                                        </asp:BoundField>
                                       <%-- <asp:BoundField ItemStyle-Width="85px" ItemStyle-HorizontalAlign="Center" DataField="visitdate" HeaderText="Visit Date"
                                            DataFormatString="{0:dd-MM-yyyy}" />--%>
                                        <asp:BoundField DataField="PName" HeaderText="Patient Name" 
                                            ItemStyle-HorizontalAlign="Left" ItemStyle-Width="200px" >
<ItemStyle HorizontalAlign="Left" Width="200px"></ItemStyle>
                                        </asp:BoundField>
                                       <%-- <asp:BoundField DataField="Room" HeaderText="Room" ItemStyle-HorizontalAlign="Left"
                                            ItemStyle-Width="100px" />--%>
                                             <asp:BoundField DataField="servicename" HeaderText="Service Name" 
                                            ItemStyle-HorizontalAlign="Left" >
<ItemStyle HorizontalAlign="Left"></ItemStyle>
                                        </asp:BoundField>
                                        <asp:TemplateField ItemStyle-Width="70px">
                                            <ItemTemplate>   
                                                      <asp:HiddenField ID="HdnReqDtlId" Value='<%#Eval("ReqDtlId") %>' runat="server" />                                  
                                                <asp:LinkButton ID="lnkEdit" runat="server" 
                                                     onclick="lnkEdit_Click">Edit</asp:LinkButton>
                                            </ItemTemplate>

<ItemStyle Width="200px"></ItemStyle>
                                        </asp:TemplateField>
                                    </Columns>
                                     <EmptyDataTemplate>
                                                <asp:Label ID="Lbl_GridMessage" runat="server" ForeColor="Red" 
                                                    Text="No records found">
                                            </asp:Label>
                                            </EmptyDataTemplate>
                                </asp:GridView>
                            
                    </div>
                </td>
            </tr>
        </table>
    </div>

    <div id="DivBBank" runat="server" style="display:none;width:650px;background-color:White;border:1px solid;font-size:12px">
                <table style="width:100%">
                <tr>
                <td style="font-weight:bold;text-align:center;text-decoration:underline" 
                        colspan="2">Update Blood Group</td><td style="text-align:right">
                  <asp:ImageButton runat="server" ID="imgcls" ImageUrl="~/images/cancel.gif" AlternateText="Cancel" 
                     OnClientClick="return CloseDiv();"  Height="19px" Width="18px" /></td>
                </tr>
                <tr>
                <td>
                <table>
                
                <tr>
                <td style="font-weight:bold;width:100px;font-size:11px;text-align:left">IP No.</td><td>:</td><td colspan="2" style="text-align:left">
                    <asp:Label ID="LblIpNo" runat="server"></asp:Label> </td>
                <td style="font-weight:bold;width:100px;font-size:11px;text-align:left">Hosp No.</td>
                <td>:</td>
                <td colspan="2" style="text-align:left;width:450px"><asp:Label ID="LblHospNo" runat="server"></asp:Label> </td>
                </tr>
                
                <tr>
                <td style="font-weight:bold;width:100px;font-size:11px;text-align:left">Patient Name</td><td>:</td>
                    <td colspan="6" style="text-align:left">
                    <asp:Label ID="LblPName" runat="server" ></asp:Label> </td>
                </tr>
                
                <tr>
                <td style="font-weight:bold;width:100px;font-size:11px;text-align:left">Service</td><td>
                    :</td>
                    <td colspan="6" style="text-align:left">
                        <asp:Label ID="LblSrvc" runat="server" ></asp:Label>
                    </td>
                </tr>
                
                <tr>
                <td style="font-weight:bold;width:100px;font-size:11px;text-align:left">Req.Type</td><td>:</td><td colspan="2" style="text-align:left">
                     <asp:Label ID="LblRType" runat="server"></asp:Label> 
                     </td>
                <td style="font-weight:bold;width:100px;font-size:11px;text-align:left"</td>
                    Visit No.<td>:</td>
                <td colspan="2" style="width:450px;text-align:left">
                    
                    <asp:Label ID="LblPVRId" runat="server"></asp:Label>
                    
                    </td>
                </tr>
                
                <tr>
                <td style="font-weight:bold;width:100px;font-size:11px;text-align:left">Quantity</td><td>:</td><td style="width:140px;text-align:left"><asp:Label ID="LblQty" runat="server"></asp:Label> </td>
                <td style="width:70px"></td>
                <td style="font-weight:bold;width:100px;font-size:11px;text-align:left">Component</td>
                <td>:</td>
                <td style="text-align:left;width:450px;" colspan="2">
                    <asp:Label ID="LblComponent" runat="server"></asp:Label>
                    </td>
                
                </tr>
                
                <tr>
                <td style="font-weight:bold;width:100px;font-size:11px;text-align:left">Blood Group</td><td>
                    :</td><td style="width:140px;text-align:left">
                        <asp:DropDownList ID="DrpBloodGroups" runat="server">
                        </asp:DropDownList>
                    </td>
                <td style="width:70px">&nbsp;</td>
                <td style="font-weight:bold;width:100px;font-size:11px;text-align:left">Required On</td>
                <td>:</td>
                <td style="text-align:left"><asp:Label ID="LblReqOn" Font-Size="12px" runat="server"></asp:Label> </td>
                <td>&nbsp;</td>
                </tr>
                </table>
                </td><td>&nbsp;</td>
                </tr>
                
                <tr>
                <td style="text-align:center">
                
                    <asp:Button ID="btnUpdate" runat="server" CssClass="btn" OnClientClick="return Val();"
                        OnClick="btnUpdate_Click" Text="Update"  />
                         
                
                    </td><td>&nbsp;</td>
                </tr>
                <tr>
                <td>
                    <asp:HiddenField ID="HdnReqDtlId" runat="server" Value="0" />
                    </td><td>&nbsp;</td>
                </tr>
                </table>
                </div>
</asp:Content>

