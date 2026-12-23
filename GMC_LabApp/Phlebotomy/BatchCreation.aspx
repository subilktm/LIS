<%@ Page Language="C#" AutoEventWireup="true" 
    CodeFile="BatchCreation.aspx.cs" 
    MasterPageFile="~/MasterPage.master"
    Inherits="BatchCreation" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
      <style type="text/css">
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
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<div style="width:95%; margin:auto;">
     <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <h2 class="heading lifted">Batch Creation</h2>
     <span style="margin-left: 800px; font-weight: bold"">
      <span style="border: 1px solid; background-color: LightPink; display:inline-block; width:15px; height:12px;"></span>
      <span style="margin-left:6px;">- Merge Services</span>
          <img src="<%= ResolveUrl("~/images/NHII.png") %>"
         style="width:20px;
                height:20px;
                object-fit:contain;
                vertical-align:middle;
                margin-left:15px;"
         title="NHI"
         alt="NHI" />
    <span style="margin-left:4px;">- NHI</span>

    <!-- HospVIP -->
    <img src="<%= ResolveUrl("~/images/HospVIP.png") %>"
         style="width:20px;
                height:20px;
                object-fit:contain;
                vertical-align:middle;
                margin-left:15px;"
         title="HospVIP"
         alt="HospVIP" />
    <span style="margin-left:4px;">- HospVIP</span>
     </span>

    <asp:UpdatePanel ID="updPanel" runat="server">
    <ContentTemplate>
         <div>
        <asp:GridView ID="gvBatch" runat="server"
    Font-Names="Verdana,Arial,Helvetica,sans-serif" Font-Size="10pt"
                            BorderColor="White" BorderStyle="Ridge" BorderWidth="2px"
                            RowStyle-CssClass="gridalterrow" 
             AutoGenerateColumns="false"
            AllowPaging="true"
            PageSize="50"
            DataKeyNames="Pvrid,Locationid,Barcode,Labcode"
            OnPageIndexChanging="gvBatch_PageIndexChanging" OnRowDataBound="gvBatch_RowDataBound" >

            <Columns>
                <asp:TemplateField HeaderText="Sl.No.">
    <ItemTemplate>
         <%# Container.DataItemIndex+1 %>
    </ItemTemplate>
</asp:TemplateField>

                <asp:BoundField DataField="Sample Date" HeaderText="Sample Date">
                       <ItemStyle Width="100px" HorizontalAlign="Center" />
                </asp:BoundField>
                <asp:BoundField DataField="Locationid" HeaderText="Location ID" >
                       <ItemStyle Width="100px" HorizontalAlign="Center" />
        </asp:BoundField>
                <asp:BoundField DataField="Hosid" HeaderText="Hospital ID" >
                       <ItemStyle Width="100px" HorizontalAlign="Center" />
        </asp:BoundField>
                <asp:BoundField DataField="Barcode" HeaderText="Barcode ID" >
                       <ItemStyle Width="100px" HorizontalAlign="Center" />
        </asp:BoundField>
               <%-- <asp:BoundField DataField="PatientName" HeaderText="Patient Name" >
                       <ItemStyle Width="140px" HorizontalAlign="Center" />
        </asp:BoundField>--%>
                <asp:TemplateField HeaderText="Patient Name">
    <ItemTemplate>

        <div style="display:flex; align-items:center; justify-content:center; gap:5px;">

            <span>
                <%# Eval("PatientName") %>
            </span>

            <img id="imgnhiview"
                runat="server"
                style="width:20px;
                       height:20px;
                       object-fit:contain;"
                title="NHI"
                alt="NHI" />

            <img id="imgishospvipview"
                runat="server"
                style="width:20px;
                       height:20px;
                       object-fit:contain;"
                title="HospVIP"
                alt="HospVIP" />

        </div>

    </ItemTemplate>

    <ItemStyle Width="140px" HorizontalAlign="Center" />
</asp:TemplateField>
                <asp:BoundField DataField="Servicename" HeaderText="Test Details" >
                       <ItemStyle Width="700px" HorizontalAlign="Center" />
        </asp:BoundField>
                <asp:BoundField DataField="Sampletype" HeaderText="Sample Type" >
                       <ItemStyle Width="100px" HorizontalAlign="Center" />
        </asp:BoundField>
                <asp:BoundField DataField="IsTransferedfromOP" HeaderText="IsTransferedfromOP" Visible="false">
                       <ItemStyle Width="100px" HorizontalAlign="Center" />
        </asp:BoundField>

                <asp:TemplateField HeaderText="Confirm">
                    <ItemTemplate>
                        <asp:CheckBox ID="chkConfirm" runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>

            </Columns>
             <RowStyle CssClass="gridrow" />        
                <AlternatingRowStyle CssClass="gridrow" />       
                <SelectedRowStyle BackColor="LightSkyBlue" Font-Bold="True" ForeColor="White" />
                 <HeaderStyle CssClass="gridhead" />
                <HeaderStyle  />
        </asp:GridView>
</div>

        <br />

        <asp:Button ID="btnCreateBatch"  CssClass="btn" runat="server"
            Text="Create Batch"
            OnClick="btnCreateBatch_Click" />

        <asp:Button ID="btnRefresh" runat="server"
    Text="Refresh"
    CssClass="btn"
    OnClick="btnRefresh_Click" />
        <br /><br />

        <h3 class="heading lifted">Batch List</h3>
        <br /> 
        <div>


<asp:GridView ID="gvBatchList" runat="server"
     Font-Names="Verdana,Arial,Helvetica,sans-serif" Font-Size="10pt"
                            BorderColor="White" BorderStyle="Ridge" BorderWidth="2px"
                            RowStyle-CssClass="gridalterrow"
     Width="100%"
    AutoGenerateColumns="false"
   >

    <Columns>
         <asp:TemplateField HeaderText="Sl.No.">
    <ItemTemplate>
         <%# Container.DataItemIndex+1 %>
    </ItemTemplate>
</asp:TemplateField>
        <%--<asp:BoundField DataField="Batchno" HeaderText="Batch No" />--%>
<asp:TemplateField HeaderText="Batch No">
    <ItemTemplate>
        <asp:HyperLink 
            ID="lnkBatch" 
            runat="server" 
            Text='<%# Eval("Batchno") %>' 
            NavigateUrl='<%# ResolveUrl("~/Phlebotomy/BatchDetails.aspx?batchno=" + Eval("Batchno") + "&flag=2") %>'>
        </asp:HyperLink>
    </ItemTemplate>
</asp:TemplateField>
        <asp:TemplateField HeaderText="Print">
    <ItemTemplate>
        <asp:LinkButton ID="lnkPrint" runat="server"
    Text="Print"
    CommandArgument='<%# Eval("Batchno") %>'
    OnClick="lnkPrint_Click">
</asp:LinkButton>
    </ItemTemplate>
</asp:TemplateField>
        <asp:TemplateField HeaderText="Send To Lab">
    <ItemTemplate>
        <asp:LinkButton ID="lnkSendToLab" runat="server"
            Text="Send batch to lab"
            CommandArgument='<%# Eval("Batchno") %>'
            OnClick="lnkSendToLab_Click">
        </asp:LinkButton>
    </ItemTemplate>
</asp:TemplateField>
    </Columns>
    <RowStyle CssClass="gridrow" />        
                <AlternatingRowStyle CssClass="gridrow" />       
                <SelectedRowStyle BackColor="LightSkyBlue" Font-Bold="True" ForeColor="White" />
                 <HeaderStyle CssClass="gridhead" />
                <HeaderStyle  />
</asp:GridView>

</div>
<br />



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









    </ContentTemplate>
    </asp:UpdatePanel>

    <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="updPanel">
        <ProgressTemplate>
            <div class="loader-overlay">
                <div class="loader-box">
                    Loading data, please wait...
                </div>
            </div>
        </ProgressTemplate>
    </asp:UpdateProgress>

</div>
  </asp:Content>
<%--</form>
    
</body>
</html>--%>