<%@ Page Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="ReceiveBBank.aspx.cs" Inherits="BloodBank_ReceiveBBank" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script type="text/javascript">
        
        function validate() {
            var barcode = document.getElementById('<%= txtBarcode.ClientID %>');

            if (barcode.value == '') {
                alert('Please scan the sample or enter the barcode');
                barcode.focus();
                return false;
            }

            return true;
        }
       

            function customOpen(url) {
                var w = window.open(url, '', 'width=1000,height=600,toolbar=0,status=0,location=0,menubar=0,directories=0,resizable=1,scrollbars=1');
                w.focus();
            }


</script>
    <div align="center">
<table style="width:100%;">
<tr><td class="heading">RECEIVE SAMPLE</td></tr>
<tr><td class="msg">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <asp:UpdatePanel ID="up4" runat="server">
<ContentTemplate>
    <asp:Label ID="lblMessage" runat="server"></asp:Label>
    </ContentTemplate>
    <Triggers>
     <asp:AsyncPostBackTrigger ControlID="txtBarcode" EventName="TextChanged" />

    </Triggers>
   
    </asp:UpdatePanel>
    </td></tr>
<tr><td align="center">

<table>
<tr><td colspan="2"></td></tr>
<tr><td colspan="2">
<table>
<tr><td>Barcode</td><td></td><td>
    <asp:UpdatePanel ID="up5" runat="server">
<ContentTemplate>
<asp:TextBox ID="txtBarcode" Text="" AutoPostBack="true" runat="server" Width="200px" ontextchanged="txtBarcode_TextChanged"></asp:TextBox>
</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="txtBarcode" EventName="TextChanged" />
</Triggers>
</asp:UpdatePanel>
</td></tr>
</table>
</td></tr>

<tr><td align="left" style="vertical-align:top">
<asp:UpdatePanel ID="up2" runat="server">
<ContentTemplate>
<table style="width:100%">
<tr><td colspan="3" style="text-align:center" class=" heading"><b>PATIENT DETAILS</b></td>
    <td class=" heading" style="text-align:center">
        &nbsp;</td>
    <td class=" heading" style="text-align:center">
        &nbsp;</td>
    <td class=" heading" style="text-align:center">
        &nbsp;</td>
    <td class=" heading" style="text-align:center">
        &nbsp;</td>
    </tr>
<tr><td style="width:150px"><b>Patient Name</b></td>
    <td style="width:1px">
        :</td>
    <td>
<asp:Label ID="lblPatientName" runat="server"></asp:Label>
</td>
    <td style="width:100px">
        &nbsp;</td>
    <td style="width:120px">
        <b>Doctor</b></td>
    <td style="width:1px">
        :</td>
    <td>
        <asp:Label ID="lblDoctor" runat="server"></asp:Label>
    </td>
    </tr>
<tr><td><b>Hospital No</b></td>
    <td>
       :</td>
    <td>
  <asp:Label ID="lblHospNo" runat="server"></asp:Label></td>
    <td style="width:150px">
        &nbsp;</td>
    <td style="width:120px">
        <b>Company</b></td>
    <td style="width:1px">
        :</td>
    <td style="width:300px">
        <asp:Label ID="lblCompany"  runat="server"></asp:Label>
    </td>
    </tr>
  <tr><td><b>
   <asp:Label ID="lblVisitNoHeader" Text="Visit No" runat="server"></asp:Label>
  </b></td>
      <td>
          :</td>
      <td>
  <asp:Label ID="lblVisitNo" runat="server"></asp:Label></td>
      <td>
          &nbsp;</td>
      <td>
          &nbsp;</td>
      <td>
          &nbsp;</td>
      <td>
          &nbsp;</td>
    </tr>
  <tr><td><b>
  <asp:Label ID="lblVisitDateHeader" Text="Visit Date" runat="server"></asp:Label>
  </b></td>
      <td>
          :</td>
      <td>
  <asp:Label ID="lblVisitDt" runat="server"></asp:Label></td>
      <td>
          &nbsp;</td>
      <td>
          &nbsp;</td>
      <td>
          &nbsp;</td>
      <td>
          &nbsp;</td>
    </tr>
</table>
</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="txtBarcode" EventName="TextChanged" />
</Triggers>
</asp:UpdatePanel>




</td>

</tr>
<tr><td style="vertical-align:top">
<asp:UpdatePanel ID="up1" runat="server">
<ContentTemplate>
<table style="width:900px; text-align:left">
<tr>
                    <td>
                        <div>
                            <asp:GridView ID="gvservicesre" runat="server" AutoGenerateColumns="False" 
                                DataKeyNames="pvrid" CssClass="grid-view" BorderColor="#222222" 
                                BorderStyle="Solid" BorderWidth="1px"
                                ShowFooter="true" Width="100%" onrowdatabound="gvservicesre_RowDataBound">
                                <Columns>
                                    <asp:TemplateField HeaderText="SNo." ItemStyle-Width="10px" ItemStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <%#Container.DataItemIndex + 1%>
                                            <asp:HiddenField ID="hdnServiceID" runat="server" Value='<%#Eval("Serviceid") %>' />
                                            <asp:HiddenField ID="hdnStkIssued" runat="server" Value='<%#Eval("IsStockIssued") %>' />
                                            <asp:HiddenField ID="hdnPvrID" runat="server" Value='<%#Eval("pvrid") %>' />                                           
                                            <asp:HiddenField ID="HdnSrvc" runat="server" Value='<%#Eval("Servicename") %>'  />
                                            <asp:HiddenField ID="HdnBgroupId" runat="server" Value='<%#Eval("BloodGroupId") %>'  />
                                            <asp:HiddenField ID="HdnReqDtlId" runat="server" Value='<%#Eval("ReqDtlId") %>'  />
                                            <asp:HiddenField ID="hdLabId" runat="server" Value='<%#Eval("lid") %>'  />
                                            <asp:HiddenField ID="hdnAmt" runat="server" Value='<%#Eval("amount") %>' />
                                            <asp:HiddenField ID="hdappdate" runat="server" Value='<%#Eval("approvaldate") %>'  />
                                            <asp:HiddenField ID="HdnIsUrgent" runat="server" Value='<%#Eval("urgent") %>'  />
                                            <asp:HiddenField ID="hdInvoice" runat="server" Value='<%#Eval("invoice") %>'  />
                                            <asp:HiddenField ID="HdReceipt" runat="server" Value='<%#Eval("receipt") %>'  />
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
                                        <ItemStyle HorizontalAlign="Left" Width="250px"></ItemStyle>
                                    </asp:BoundField>
                                     <asp:BoundField DataField="Qty" HeaderText="Quantity">
                                        <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                    </asp:BoundField> 
                                    <asp:BoundField DataField="Bgrp" HeaderText="Blood Group">
                                        <ItemStyle HorizontalAlign="left" Width="120px"></ItemStyle>
                                    </asp:BoundField> 
                                    <asp:BoundField DataField="ReqType" HeaderText="Req.Type">
                                        <ItemStyle HorizontalAlign="left" Width="180px"></ItemStyle>
                                    </asp:BoundField>
                                        <asp:TemplateField HeaderText="Receive At !!">
                                        <ItemTemplate>
                                            <asp:DropDownList ID="ddlReceive"  runat="server">
                                            <asp:ListItem Value="0" Text="Select"></asp:ListItem>
                                            <asp:ListItem Value="1" Text="CABRI"></asp:ListItem>
                                            <asp:ListItem Value="2" Text="Thumbay Hospital" Selected="True"></asp:ListItem>
                                            </asp:DropDownList>
                                            
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                </Columns>
                                <HeaderStyle Height="25px" HorizontalAlign="Center" />
                            </asp:GridView>
                        </div>
                    </td>
                </tr>
</table>
</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="txtBarcode" EventName="TextChanged" />
<asp:AsyncPostBackTrigger ControlID="btnReceive" EventName="Click" /> 
</Triggers>
</asp:UpdatePanel>
</td></tr>
<tr><td colspan="2" style="text-align:center">
<asp:UpdatePanel ID="up3" runat="server">
<ContentTemplate>
<asp:Button ID="btnReceive" runat="server" Text="Confirm" 
        CssClass="btn" OnClientClick="return validate();" onclick="btnReceive_Click" />
    <asp:HiddenField ID="hdVisitType" runat="server" />
    
    <asp:HiddenField ID="hdLocation" runat="server" />
    

   
</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="txtBarcode" EventName="TextChanged" />
</Triggers>
</asp:UpdatePanel>
</td></tr>
</table>
</td>
</tr>
</table>
</div>


</asp:Content>
