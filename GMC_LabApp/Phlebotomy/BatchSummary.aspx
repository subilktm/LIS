<%@ Page Language="C#" AutoEventWireup="true" CodeFile="BatchSummary.aspx.cs" Inherits="Phlebotomy_BatchSummary"  MasterPageFile="~/MasterPage.master" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
   <style>
         .modalBackground
        {
            background-color: Black;
            filter: alpha(opacity=60);
            opacity: 0.6;
        }
        .modalPopup
        {
            background-color: #FFFFFF;
            width: 300px;
            border: 3px solid #0DA9D0;
            border-radius: 12px;
            padding: 0;
        }
        .modalPopup .header1
        {
            background-color: #2FBDF1;
            height: 30px;
            color: White;
            line-height: 30px;
            text-align: center;
            font-weight: bold;
            border-top-left-radius: 6px;
            border-top-right-radius: 6px;
        }
        .modalPopup .body1
        {
            min-height: 50px;
            line-height: 30px;
            text-align: center;
        }
        .modalPopup .footer1
        {
            padding: 6px;
        }
        .modalPopup .yes, .modalPopup .no
        {
            height: 23px;
            color: White;
            line-height: 23px;
            text-align: center;
            font-weight: bold;
            cursor: pointer;
            border-radius: 4px;
        }
        .modalPopup .yes
        {
            background-color: #2FBDF1;
            border: 1px solid #0DA9D0;
        }
        .modalPopup .no
        {
            background-color: #9F9F9F;
            border: 1px solid #5C5C5C;
        }
        .modalPopup {
    background-color: #ffffff;
    border-radius: 10px;
    padding: 10px;
}
         
       

        .loader-overlay {
            position: fixed;
            top: 0; left: 0;
            width: 100%; height: 100%;
            background: rgba(0,0,0,0.4);
            z-index: 9999;
        }

        .loader-box {
            position: absolute;
            top: 50%; left: 50%;
            transform: translate(-50%, -50%);
            background: white;
            padding: 20px;
            border-radius: 10px;
            text-align: center;
        }
         .grid {
    background-color: white;
    border-style: ridge;
    border-width: 0px;
    border-collapse: separate; 
    border-spacing: 1px;       
    width: 100%;
}

.grid td, 
.grid th {
    padding: 3px; 
    border: 1px solid #ccc; 
}
    </style>

  
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
     <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
   <center>
    <div>
    <table cellpadding="0" cellspacing="0">
     <tr>
      <td class="heading lifted">Batch Summary
      </td>
     </tr>
      <tr>
      <td align="center">
      
    <table>
        <tr>
     <asp:GridView ID="gvSummary" runat="server" 
                            AllowPaging="true"
                            OnPageIndexChanging="gvBatches_PageIndexChanging"
                            AutoGenerateColumns="False"
                            Font-Names="Verdana,Arial,Helvetica,sans-serif" Font-Size="10pt"
                            BorderColor="White" BorderStyle="Ridge" BorderWidth="2px"
                            RowStyle-CssClass="gridalterrow">

    <Columns>
        <asp:BoundField DataField="TotalSent" HeaderText="Total Sent" >
             <ItemStyle HorizontalAlign="Center" Width="150px" />
        </asp:BoundField>
        <asp:BoundField DataField="Acknowledged" HeaderText="Acknowledged">
             <ItemStyle HorizontalAlign="Center" Width="150px" />
        </asp:BoundField>
        <asp:BoundField DataField="Rejected" HeaderText="Rejected">
             <ItemStyle HorizontalAlign="Center" Width="150px" />
        </asp:BoundField>
        <asp:BoundField DataField="NotAcknowledged" HeaderText="Not Acknowledged">
             <ItemStyle HorizontalAlign="Center" Width="150px" />
        </asp:BoundField>
    </Columns>
          <RowStyle CssClass="gridrow" ForeColor="Black" />
                            <HeaderStyle CssClass="gridhead" Font-Bold="True" ForeColor="Black" HorizontalAlign="Center" />
    </asp:GridView>
        </tr>
        <tr>
            <asp:GridView ID="gvBatches" runat="server" 
                            AllowPaging="true"
                            PageSize="50"
                            OnPageIndexChanging="gvBatches_PageIndexChanging"
                            AutoGenerateColumns="False"
                            Font-Names="Verdana,Arial,Helvetica,sans-serif" Font-Size="10pt"
                            BorderColor="White" BorderStyle="Ridge" BorderWidth="2px"
                            RowStyle-CssClass="gridalterrow"  DataKeyNames="batchno,Lab_Status">

                            <Columns>
                                <asp:TemplateField HeaderText="Sl.No.">
                                    <ItemTemplate>
                                        <%# Container.DataItemIndex + 1 %>
                                    </ItemTemplate>
                                     <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>

                                <asp:BoundField DataField="Lab_LocationName" HeaderText="Location">
                                    <ItemStyle HorizontalAlign="Center" Width="200px" />
                                </asp:BoundField>

                                <asp:TemplateField HeaderText="BatchNo.">
                                <ItemTemplate>
                                    <asp:HyperLink 
                                     ID="lnkBatchNo" 
                                     runat="server" 
                                     Text='<%# Eval("batchno") %>'
                                     NavigateUrl='<%# "BatchDetails.aspx?batchno=" + Eval("batchno") +"&Sentdate="+Request.QueryString["SentDate"]+"&flag=1"+"&visitid="+Request.QueryString["Visitno"]+"&Hospno="+Request.QueryString["Hospno"]+"&Phoneno="+Request.QueryString["Phoneno"]%>'>
                                    </asp:HyperLink>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" Width="200px" />
                                </asp:TemplateField>
                                  <asp:BoundField DataField="BatchcreatedOn" HeaderText="BatchcreatedOn">
                                    <ItemStyle HorizontalAlign="Center" Width="200px" />
                                </asp:BoundField>
                                  <asp:TemplateField HeaderText="Print">
                                    <ItemTemplate>
                                    <asp:LinkButton ID="lnkPrint" runat="server"
                                    Text="Print"
                                    CommandArgument='<%# Eval("batchno") %>'
                                    OnClick="lnkPrint_Click">
                                    </asp:LinkButton>
                                    </ItemTemplate>
                                 </asp:TemplateField>
                              <asp:BoundField DataField="Lab_Status" HeaderText="Status">
                                    <ItemStyle HorizontalAlign="Center" Width="200px" />
                                </asp:BoundField>

                             <%--<asp:BoundField DataField="IsAcknowleged" HeaderText="IsAcknowleged" Visible="false">
                                    <ItemStyle HorizontalAlign="Center" Width="200px" />
                                </asp:BoundField>--%>

                            </Columns>

                            <RowStyle CssClass="gridrow" ForeColor="Black" />
                            <HeaderStyle CssClass="gridhead" Font-Bold="True" ForeColor="Black" HorizontalAlign="Center" />
                            <AlternatingRowStyle CssClass="altrgridrow" />
                        </asp:GridView>
                        
        </tr>
    </table>
    </td>
     </tr>
     </table>
         <asp:Button ID="btnBack" runat="server" CssClass="btn"
                            Text="Back"  style="margin-top:10px; margin-left: 550px" OnClick="btnBack_click" />
    </div>
    </center>
    
         <asp:ModalPopupExtender ID="ModalPopupExtender1" CancelControlID="btnClose" PopupControlID="pnlPopup"
            BackgroundCssClass="modalBackground" TargetControlID="HiddenForModal" runat="server">
        </asp:ModalPopupExtender>
    <%--</div>--%>
            <asp:Button runat="server" ID="HiddenForModal" Style="display: none" />

    <asp:Panel ID="pnlPopup" runat="server" CssClass="modalPopup" Style="display: none">
        <div>
            &nbsp;
        </div>
        <div class="body1">
            <p>
                 <script type="text/javascript">
                     function printform() {
                         var printContent = document.getElementById('BarcodePrint');
                         var w = 700;
                         var h = 400;
                         var l = (window.screen.availWidth - w) / 2 + 50;
                         var t = (window.screen.availHeight - h) / 2;
                         sOption = "toolbar=no,location=no,directories=no,menubar=no,scrollbars=yes,width=" + w + ",height=" + h + ",left=" + l + ",top=" + t;
                         var sDivText = printContent.innerHTML;
                         var objWindow = window.open("", "Print", sOption);
                         objWindow.document.write("<html><head></head><body leftmargin='5'><div>" + sDivText + "</div></body></html>");
                         objWindow.document.close();
                         objWindow.print();
                         objWindow.close();
                     }
                 </script>
                <asp:DataList ID="dlBarcode" runat="server">
                    <ItemTemplate>
                        <div id="BarcodePrint" style="padding-right: 10px;">
                            
                            <asp:Label ID="lblBarcode" runat="server"
                            Font-Names="IDAutomationHC39M"
                            CssClass="largetext1"
                            Font-Size="12"
                            Text='<%# Eval("batchNo") %>' />
                        </div>
                    </ItemTemplate>
                </asp:DataList></p>
        </div>
        <div class="footer1" align="right">
            <input id="Print" type="button" value="Print" class="no" onclick="printform()" />
            <asp:Button ID="btnClose" runat="server" Text="Close" CssClass="no" />
        </div>
    </asp:Panel>
</asp:Content>
