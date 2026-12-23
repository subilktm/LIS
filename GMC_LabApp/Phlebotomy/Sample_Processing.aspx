<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Sample_Processing.aspx.cs" Inherits="Phlebotomy_Sample_Processing" MasterPageFile="~/MasterPage.master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
 
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script type="text/javascript">
    function SelectAll(source) {
        var grid = document.getElementById('<%= gvBatchDetails.ClientID %>');
        var checkboxes = grid.getElementsByTagName("input");

        for (var i = 0; i < checkboxes.length; i++) {
            if (checkboxes[i].type == "checkbox" && checkboxes[i] != source) {
                checkboxes[i].checked = source.checked;
            }
        }
    }
    </script>
     <div  style="padding-left:550px; margin-bottom:10px;">
    <asp:Label 
        ID="Label1" 
        runat="server" 
        Font-Bold="True" 
        Font-Names="Times New Roman"
        Text="Receive Sample Batches">
    </asp:Label>
        </div>
    <center>
    <div>
    <table cellpadding="0" cellspacing="0">
    <%-- <tr>
      <td class="heading lifted" style="margin-left:100px;"><asp:Label ID="Label5" runat="server" Font-Bold="True" Font-Names="Times New Roman" Text="Receive Sample Batches"></asp:Label>
      </td>
      
     </tr>--%>
      <tr>
      <td class="page-content-area lifted padding-left-right">
      
    <table style="width: 2000px;">
        <tr>
            <td><asp:Label ID="lblBatch" runat="server" Font-Bold="True" Font-Names="Times New Roman" Visible="false" ></asp:Label>
                <asp:Textbox ID="txtBatchno" runat="server" Font-Bold="True" Font-Names="Times New Roman" Visible="false" disabled="true"></asp:Textbox>
                &nbsp;&nbsp;

<asp:DropDownList ID="ddlSearchType"
    runat="server"
    AutoPostBack="true"
    OnSelectedIndexChanged="ddlSearchType_SelectedIndexChanged">

    <asp:ListItem Text="--Select--" Value="0"></asp:ListItem>
    <asp:ListItem Text="Hospital No" Value="1"></asp:ListItem>
    <asp:ListItem Text="Accession No" Value="2"></asp:ListItem>

</asp:DropDownList>

&nbsp;&nbsp;

<asp:TextBox ID="txtSearch"
    runat="server"
    Enabled="false"
    Width="180px"
    placeholder="Enter value"
    oninput="this.value=this.value.replace(/[^0-9]/g,'');">
</asp:TextBox>

&nbsp;&nbsp;

<asp:Button ID="btnSearch"
    runat="server"
    Text="Search"
    CssClass="btn"
    Enabled="false"
    OnClick="btnSearch_Click" />
                <span style="margin-left: 600px; font-weight: bold"">
            <span style="border: 1px solid; background-color: LightPink; display:inline-block; width:15px; height:12px;"></span>
                    <span style="margin-left:6px;">- Merge Services</span>
            </span>

                                <span style="margin-left: 1300px; font-weight: bold"">

                    <span style="border: 1px solid; background-color: lightyellow; display:inline-block; width:15px; height:12px;"></span>
            <span style="margin-left:6px;">- Canceled Services</span>
</span>
                <%--<span style="border: 1px solid; background-color: LightPink">&nbsp;&nbsp;&nbsp;&nbsp;</span> - Merge Services&nbsp;&nbsp;&nbsp;--%>
            </td>
        </tr>
        <tr>
            <td><asp:Label ID="lblMessage" runat="server" Visible="false"></asp:Label></td>
        </tr>
         <tr>
                            <td align="center" colspan="5">
                                <asp:Label ID="lblmsg" runat="server" CssClass="linkbold" EnableViewState="False"
                                    ForeColor="Red" Visible="False"></asp:Label></td>
         </tr>
        <tr>
            <td class="text">
             <asp:Button ID="btnBack" runat="server" CssClass="btn"
                            Text="Back"  style="margin-top:10px; margin-left: 550px" OnClick="btnBack_click" />
               <asp:Button ID="btnReceive" runat="server" CssClass="btn"
                            Text="Receive"   style="margin-top:10px;" OnClick="btnConfirm_Click" />
            <asp:GridView ID="gvBatchDetails" runat="server" 
                            AllowPaging="true"
                            PageSize="50"
                            OnPageIndexChanging="gvBatchDetails_PageIndexChanging"
                            AutoGenerateColumns="False"
                            Font-Names="Verdana,Arial,Helvetica,sans-serif" Font-Size="10pt"
                            BorderColor="White" BorderStyle="Ridge" BorderWidth="2px"
                             DataKeyNames="barcode,hospitalno,lid,ActivityId"  ShowFooter="True" OnRowDataBound="gvBatchDetails_RowDataBound" OnRowCommand="gvBatchDetails_RowCommand">

                            <Columns>
                                <asp:TemplateField HeaderText="Sl.No.">
                                    <ItemTemplate>
                                        <%# Container.DataItemIndex + 1 %>
                                    </ItemTemplate>
                                     <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>

                                <asp:BoundField DataField="sampledate" HeaderText="Sample Date">
                                    <ItemStyle HorizontalAlign="Center" Width="75px" />
                                </asp:BoundField>

                                <asp:BoundField DataField="patientname" HeaderText="Patient Name">
                                    <ItemStyle HorizontalAlign="Center" Width="100px" />
                                </asp:BoundField>

                                <asp:BoundField DataField="hospitalno" HeaderText="Hospital No.">
                                    <ItemStyle HorizontalAlign="Center" Width="50px" />
                                </asp:BoundField>

                                 <asp:BoundField DataField="doctorname" HeaderText="Doctor Name">
                                    <ItemStyle HorizontalAlign="Center" Width="75px" />
                                </asp:BoundField>

                                 <asp:BoundField DataField="ActivityId" HeaderText="Activity Id" Visible="false">
                                    <ItemStyle HorizontalAlign="Center" Width="10px" />
                                </asp:BoundField>

                                 <asp:BoundField DataField="LocationName" HeaderText="Location ID">
                                    <ItemStyle HorizontalAlign="Center" Width="75px" />
                                </asp:BoundField>

                                 <asp:BoundField DataField="Serviceid" HeaderText="Test Details">
                                    <ItemStyle HorizontalAlign="Center" Width="150px" />
                                </asp:BoundField>

                                 <asp:BoundField DataField="sampletype" HeaderText="Sample Type">
                                    <ItemStyle HorizontalAlign="Center" Width="100px" />
                                </asp:BoundField>

                                 <asp:BoundField DataField="barcode" HeaderText="Barcode">
                                    <ItemStyle HorizontalAlign="Center" Width="100px" />
                                </asp:BoundField>

                                <asp:BoundField DataField="lid" HeaderText="Labid" Visible="false">
                                    <ItemStyle HorizontalAlign="Center" Width="100px" />
                                </asp:BoundField>

                                 <asp:BoundField DataField="timesent" HeaderText="Time Sent">
                                    <ItemStyle HorizontalAlign="Center" Width="100px" />
                                </asp:BoundField>

                                 <asp:BoundField DataField="sentby" HeaderText="Sent By">
                                    <ItemStyle HorizontalAlign="Center" Width="100px" />
                                </asp:BoundField>

                                <asp:BoundField DataField="IsTransferedfromOP" HeaderText="IsTransferedfromOP" Visible="false">
                                    <ItemStyle HorizontalAlign="Center" Width="100px" />
                                </asp:BoundField>

                                  <asp:BoundField DataField="isdeleted" HeaderText="isdeleted" Visible="false">
                                    <ItemStyle HorizontalAlign="Center" Width="100px" />
                                </asp:BoundField>

                               <%--  <asp:BoundField DataField="timerecieved" HeaderText="Time Received">
                                    <ItemStyle HorizontalAlign="Center" Width="100px" />
                                </asp:BoundField>

                                 <asp:BoundField DataField="receivedby" HeaderText="Received By">
                                    <ItemStyle HorizontalAlign="Center" Width="100px" />
                                </asp:BoundField>--%>

                                
                                <asp:TemplateField>
                                    <HeaderTemplate>
                                        Receive <br />
                                        <asp:CheckBox ID="chkSelectAll" runat="server" onclick="SelectAll(this)" />
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chkSelect" runat="server" />
                                    </ItemTemplate>
                                     <ItemStyle HorizontalAlign="Center" />
                                     <HeaderStyle HorizontalAlign="Center" />
                                </asp:TemplateField>

                                 <asp:TemplateField HeaderText="Reject">
                                 <ItemTemplate>
                                
                                <asp:DropDownList ID="ddlRejectReasons" runat="server" OnSelectedIndexChanged="ddlRejectReasons_SelectedIndexChanged" AutoPostBack="true">
                                    <asp:ListItem Text="Select" Value="0" />
                               <%--     <asp:ListItem Text="Select" Value="3"></asp:ListItem>
                                    <asp:ListItem Text="Insufficient Sample" Value="0"></asp:ListItem>
                                    <asp:ListItem Text="Broken Sample" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="Others" Value="2"></asp:ListItem>--%>
                                </asp:DropDownList>

                               &nbsp;
                               <asp:Textbox ID="txtRemarks" runat="server" Width="120px" placeholder="Enter remarks" Visible="false" TextMode="MultiLine" Rows="5" Columns="40"></asp:Textbox>
                                &nbsp;
                            <asp:Button ID="btnReject" 
                            runat="server" 
                            Text="Reject"
                            CommandName="Reject"
                            CommandArgument='<%# Eval("Activityid") %>' CssClass="btn"  Enabled='<%# Eval("IsAcknowleged").ToString() == "0" %>' />
            
            </ItemTemplate>
        </asp:TemplateField>
                            </Columns>
                 <RowStyle CssClass="gridrow" ForeColor="Black" />
                            <HeaderStyle CssClass="gridhead" Font-Bold="True" ForeColor="Black" HorizontalAlign="Center" />
                            <AlternatingRowStyle CssClass="altrgridrow" />
                            <FooterStyle CssClass="gridFooter" Font-Bold="True" ForeColor="Black" />
                        </asp:GridView>
           
            <%-- <asp:Button ID="btnBack" runat="server" CssClass="btn"
                            Text="Back"  style="margin-top:10px; margin-left: 550px" OnClick="btnBack_click" />
               <asp:Button ID="btnReceive" runat="server" CssClass="btn"
                            Text="Receive"   style="margin-top:10px;" OnClick="btnConfirm_Click" />--%>
                </td>
        </tr>
    </table>
    </td>
     </tr>
     </table>
    </div>
</center>
</asp:Content>

