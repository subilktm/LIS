<%@ Page Language="C#" AutoEventWireup="true" CodeFile="BatchDetails.aspx.cs" Inherits="Phlebotomy_BatchDetails" MasterPageFile="~/MasterPage.master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
 
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
      <div  style="padding-left:550px; margin-bottom:10px;">
    <asp:Label 
        ID="Label1" 
        runat="server" 
        Font-Bold="True" 
        Font-Names="Times New Roman"
        Text="Batch Details">
    </asp:Label>
        </div>
    <center>
    <div>
    <table cellpadding="0" cellspacing="0">
  <%--   <tr>
      <td class="heading lifted"><asp:Label ID="Label5" runat="server" Font-Bold="True" Font-Names="Times New Roman" Text="Batch Details"></asp:Label>
      </td>
      
     </tr>--%>
      <tr>
      <td class="page-content-area lifted padding-left-right">
      
    <table style="width: 2000px;">
          <tr>
            <td><asp:Label ID="lblBatch" runat="server" Font-Bold="True" Font-Names="Times New Roman" Visible="false" ></asp:Label>
            <asp:Textbox ID="txtBatchno" runat="server" Font-Bold="True" Font-Names="Times New Roman" Visible="false" disabled="true"></asp:Textbox>
            <span style="margin-left: 800px; font-weight: bold"">
            <span style="border: 1px solid; background-color: LightPink; display:inline-block; width:15px; height:12px;"></span>
            <span style="margin-left:6px;">- Merge Services</span>
            </span>
            </td>
        </tr>
        <tr>
            <td><asp:Label ID="lblMessage" runat="server" Visible="false"></asp:Label></td>
        </tr>
        <tr>
            <td class="text">
            <asp:GridView ID="gvBatchDetails" runat="server" 
                            AllowPaging="true"
                            PageSize="50"
                            OnPageIndexChanging="gvBatchDetails_PageIndexChanging"
                            AutoGenerateColumns="False"
                            Font-Names="Verdana,Arial,Helvetica,sans-serif" Font-Size="10pt"
                            BorderColor="White" BorderStyle="Ridge" BorderWidth="2px"
                            RowStyle-CssClass="gridalterrow"  DataKeyNames="barcode"  ShowFooter="True"  OnRowDataBound="gvBatchDetails_RowDataBound">

                            <Columns>
                                <asp:TemplateField HeaderText="Sl.No.">
                                    <ItemTemplate>
                                        <%# Container.DataItemIndex + 1 %>
                                    </ItemTemplate>
                                     <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>

                                <asp:BoundField DataField="sampledate" HeaderText="Sample Date">
                                    <ItemStyle HorizontalAlign="Center" Width="100px" />
                                </asp:BoundField>

                                <asp:BoundField DataField="patientname" HeaderText="Patient Name">
                                    <ItemStyle HorizontalAlign="Center" Width="100px" />
                                </asp:BoundField>

                                <asp:BoundField DataField="hospitalno" HeaderText="Hospital No.">
                                    <ItemStyle HorizontalAlign="Center" Width="100px" />
                                </asp:BoundField>

                                 <asp:BoundField DataField="doctorname" HeaderText="Doctor Name">
                                    <ItemStyle HorizontalAlign="Center" Width="100px" />
                                </asp:BoundField>

                                 <asp:BoundField DataField="LocationName" HeaderText="Location ID">
                                    <ItemStyle HorizontalAlign="Center" Width="100px" />
                                </asp:BoundField>

                                 <asp:BoundField DataField="Serviceid" HeaderText="Test Details">
                                    <ItemStyle HorizontalAlign="Center" Width="100px" />
                                </asp:BoundField>

                                 <asp:BoundField DataField="sampletype" HeaderText="Sample Type">
                                    <ItemStyle HorizontalAlign="Center" Width="100px" />
                                </asp:BoundField>

                                 <asp:BoundField DataField="barcode" HeaderText="Barcode">
                                    <ItemStyle HorizontalAlign="Center" Width="100px" />
                                </asp:BoundField>

                                 <asp:BoundField DataField="timesent" HeaderText="Time Sent">
                                    <ItemStyle HorizontalAlign="Center" Width="100px" />
                                </asp:BoundField>

                                 <asp:BoundField DataField="sentby" HeaderText="Sent By">
                                    <ItemStyle HorizontalAlign="Center" Width="100px" />
                                </asp:BoundField>

                                 <asp:BoundField DataField="timerecieved" HeaderText="Time Received">
                                    <ItemStyle HorizontalAlign="Center" Width="100px" />
                                </asp:BoundField>

                                 <asp:BoundField DataField="receivedby" HeaderText="Received By">
                                    <ItemStyle HorizontalAlign="Center" Width="100px" />
                                </asp:BoundField>

                                 <asp:BoundField DataField="IsTransferedfromOP" HeaderText="IsTransferedfromOP" Visible="false">
                                    <ItemStyle HorizontalAlign="Center" Width="100px" />
                                </asp:BoundField>
                                
                                <asp:TemplateField HeaderText="Receive">
                                    <ItemTemplate>
                                    <asp:CheckBox ID="chkSelect" runat="server" disabled="true"/>
                                        </ItemTemplate>
                                </asp:TemplateField>

                                 <asp:BoundField DataField="Remarks" HeaderText="Remarks">
                                    <ItemStyle HorizontalAlign="Center" Width="100px" />
                                </asp:BoundField>

                            </Columns>
                 <RowStyle CssClass="gridrow" ForeColor="Black" />
                            <HeaderStyle CssClass="gridhead" Font-Bold="True" ForeColor="Black" HorizontalAlign="Center" />
                            <AlternatingRowStyle CssClass="altrgridrow" />
                            <FooterStyle CssClass="gridFooter" Font-Bold="True" ForeColor="Black" />
                        </asp:GridView>
           
             <asp:Button ID="btnBack" runat="server" CssClass="btn"
                            Text="Back"  style="margin-top:10px; margin-left: 700px" OnClick="btnBack_click" />
                </td>
        </tr>
    </table>
    </td>
     </tr>
     </table>
    </div>
</center>
</asp:Content>