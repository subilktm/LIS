<%@ Page Title="" Language="C#"  AutoEventWireup="true"
    CodeFile="Worlist_ServiceApprove.aspx.cs" MasterPageFile="~/MasterPage.master" Inherits="Worlist_ServiceApprove" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
     
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
      <script type="text/javascript">

          function printform() {
              var printContent = document.getElementById('BarcodePrintContainer');
              var objWindow = window.open("", "Print");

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
          function printform1() {
              var printContent = document.getElementById('BarcodePrintContainer1');

              var objWindow = window.open("", "Print1");
              var w = 600;
              var h = 400;
              var l = (window.screen.availWidth - w) / 2 + 50;
              var t = (window.screen.availHeight - h) / 2;
              sOption = "toolbar=no,location=no,directories=no,menubar=no,scrollbars=yes,width=" + w + ",height=" + h + ",left=" + l + ",top=" + t;
              var sDivText = printContent.innerHTML;
              var objWindow = window.open("", "Print1", sOption);
              objWindow.document.write("<html><head></head><body leftmargin='10'><div>" + sDivText + "</div></body></html>");
              objWindow.document.close();
              objWindow.print();
              objWindow.close();

              //var w = 600;
              //var h = 400;
              //var l = (window.screen.availWidth - w) / 2 + 50;
              //var t = (window.screen.availHeight - h) / 2;

              //var sOption =
              //    "toolbar=no,location=no,directories=no,menubar=no,scrollbars=yes," +
              //    "width=" + w + ",height=" + h + ",left=" + l + ",top=" + t;

              //var objWindow = window.open("", "Print1", sOption);

              //var sDivText = printContent.innerHTML;

              //objWindow.document.write(
              //    "<html><head>" +
              //    "<style>" +
              //    "body { margin:10px; }" +
              //    ".barcode-item { width:45%; float:left; margin:10px; text-align:center; }" +
              //    ".clearfix { clear:both; }" +
              //    "</style>" +
              //    "</head><body>" +
              //    sDivText +
              //    "</body></html>"
              //);

              //objWindow.document.close();
              //objWindow.focus();
              //objWindow.print();
              //objWindow.close();
              
          }
          function selectCheckboxChanged(current) {

              var grid = document.getElementById('<%= gvservices.ClientID %>');

    var selectCheckboxes = grid.querySelectorAll('input[id*="chkcheck"]');
    var collectCheckboxes = grid.querySelectorAll('input[id*="chkCollect"]');

    var approveButton = grid.querySelector('input[id*="btnApprove"]');
    var collectButton = grid.querySelector('input[id*="btnCollect"]');

    var anySelected = false;

    selectCheckboxes.forEach(function (checkbox) {
        if (checkbox.checked) {
            anySelected = true;
        }
    });

    if (anySelected) {

        // Disable Collect checkboxes
        collectCheckboxes.forEach(function (checkbox) {
            checkbox.disabled = true;
        });

        // Show APPROVE
        if (approveButton) {
            approveButton.style.display = '';
        }

        // Hide COLLECT
        if (collectButton) {
            collectButton.style.display = 'none';
        }

    } else {

        // Enable Collect checkboxes
        collectCheckboxes.forEach(function (checkbox) {
            if (checkbox.getAttribute("data-collect-allowed") === "true") {
                checkbox.disabled = false;
            }
        });

        // Hide both
        if (approveButton) {
            approveButton.style.display = 'none';
        }

        if (collectButton) {
            collectButton.style.display = 'none';
        }
    }
}

          function collectCheckboxChanged(current) {

              var grid = document.getElementById('<%= gvservices.ClientID %>');

    var selectCheckboxes = grid.querySelectorAll('input[id*="chkcheck"]');
    var collectCheckboxes = grid.querySelectorAll('input[id*="chkCollect"]');

    var approveButton = grid.querySelector('input[id*="btnApprove"]');
    var collectButton = grid.querySelector('input[id*="btnCollect"]');

    var anyCollected = false;

    collectCheckboxes.forEach(function (checkbox) {
        if (checkbox.checked) {
            anyCollected = true;
        }
    });

    if (anyCollected) {

        // Disable Select checkboxes
        selectCheckboxes.forEach(function (checkbox) {
            checkbox.disabled = true;
        });

        // Hide APPROVE
        if (approveButton) {
            approveButton.style.display = 'none';
        }

        // Show COLLECT
        if (collectButton) {
            collectButton.style.display = '';
        }

    } else {

        // Enable Select checkboxes
        selectCheckboxes.forEach(function (checkbox) {
            checkbox.disabled = false;
        });

        // Hide both
        if (approveButton) {
            approveButton.style.display = 'none';
        }

        if (collectButton) {
            collectButton.style.display = 'none';
        }
    }
}


        <%--  function AutoRefreshGrid() {
              var prm = Sys.WebForms.PageRequestManager.getInstance();

              if (!prm.get_isInAsyncPostBack()) {
                  document.getElementById('<%= btnAutoRefresh.ClientID %>').click();
              }
          }--%>

          //setInterval(AutoRefreshGrid, 300000);

      </script>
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
            background-color: #e0e0e0;
            height: 30px;
            color:  #000000;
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


.barcode-item {
    width: 45%;
    float: left;
    margin: 10px;
    text-align: center;
}

.clearfix {
    clear: both;Barcode
}



    .filter-box {
        background: white;
        padding: 15px;
        border-radius: 8px;
        box-shadow: 0 2px 8px rgba(0,0,0,0.1);
        margin-bottom: 15px;
    }

    table {
        width: 100%;
    }

    td {
        padding: 6px;
    }

    select, input[type=text] {
        padding: 5px;
        border-radius: 4px;
        border: 1px solid #ccc;
        width: 160px;
    }


    .buttonstyle:hover {
        background-color: #2980b9;
    }


    .status-pending { color: goldenrod; font-weight: bold; }
    .status-escalated { color: red; font-weight: bold; }
    .status-approved { color: green; font-weight: bold; }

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
    .alert-success-box {
    display: block;
    background-color: #d4edda;
    color: #155724;
    border: 1px solid #c3e6cb;
    padding: 10px 15px;
    border-radius: 5px;
    margin-bottom: 10px;
    font-weight: bold;
    text-align: center;
}

    .back-btn {
    display: inline-flex;
    align-items: center;
    gap: 6px;
    background: #2c3e50;
    color: white;
    padding: 6px 12px;
    border-radius: 20px;
    text-decoration: none;
    font-size: 14px;
}

.back-btn:hover {
    background: #1a252f;
}

.arrow {
    font-size: 16px;
}


table {
    border-collapse: collapse;
}

.gridhead th {
    background-color: #d9d9d9;
    border: 1px solid #999;
     white-space: nowrap;
}


.gridrow td {
    word-wrap: break-word;
    word-break: break-word;
    white-space: normal;
}
    </style>
    </asp:Content>

 <asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
   
           <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
     <asp:UpdatePanel ID="updPanel" runat="server">
         <ContentTemplate>
    <div style="width: 95%; margin: 0 auto;" >
        <center>
            <table style="width: 100%">
                 <tr>
            <td class="heading lifted" align="center">APPROVE LAB TEST REQUEST</td>
        </tr>
                
                <tr>
                    <td class="msg">
                
                        <asp:Label ID="lblSuccess" runat="server"
    Text="Lab Services Saved Successfully..."
    CssClass="alert-success-box" Visible="false" />
                        <asp:Label ID="lblMessage" runat="server"></asp:Label>
                        <asp:Literal ID="Literal1" runat="server"></asp:Literal>
                   
                    </td>
                </tr>
                <tr>

               
                     <td valign="top" align="center" class="page-content-area lifted padding-left-right">
                <table cellpadding="0" cellspacing="0" height="100%" width="98%">

                            <tr>
                                <td>
                                    <b>Patient Name</b>
                                </td>
                                <td style="font-weight: normal;">
                                    <b>
                                        <asp:Label ID="lblVisitNoHeader" runat="server" Text="Visit No"></asp:Label>
                                    </b>
                                </td>
                                <td style="font-weight: normal;">
                                    <b>
                                        <asp:Label ID="lblVisitDateHeader" runat="server" Text="Visit Date"></asp:Label>
                                    </b>
                                </td>
                                <td>
                                    <b>Hospital No</b>
                                </td>
                                <td>
                                    <b>Doctor</b>
                                </td>
                                <td>
                                    <b>Company</b>
                                </td>
                            </tr>
                            <tr>
                                <td style="font-weight: normal;">
                                    <asp:Label ID="lblpname" runat="server"></asp:Label>
                                </td>
                                <td style="font-weight: normal;">
                                    <asp:Label ID="lblvisitid" runat="server"></asp:Label>
                                </td>
                                <td style="font-weight: normal;">
                                    <asp:Label ID="lblvisitdate" runat="server"></asp:Label>
                                </td>
                                <td style="font-weight: normal;">
                                    <asp:Label ID="lblHospNo" runat="server"></asp:Label>
                                </td>
                                <td style="font-weight: normal;">
                                    <asp:Label ID="lbldoctor" runat="server"></asp:Label>
                                </td>
                                <td style="font-weight: normal;">
                                    <asp:Label ID="lblcompany" runat="server"></asp:Label>
                                </td>
                            </tr>
               
                       
                    <tr>
    <td><b>DOB/Age</b></td>
    <td>
        <b>Gender</b>
    </td>
    <td>
        <b>Location ID</b>
    </td>
    <td>
        <b>Phone No</b>
    </td>
</tr>
<tr>
    <td style="font-weight: normal;">
        <asp:Label ID="lblDOB" runat="server"></asp:Label>
        /<asp:Label ID="lblAge" runat="server"></asp:Label>
    </td>
    <td style="font-weight: normal;">
        <asp:Label ID="lblGender" runat="server"></asp:Label>
    </td>
    <td style="font-weight: normal;">
        <asp:Label ID="lblLocationid" runat="server"></asp:Label>
    </td>
    <td style="font-weight: normal;">
        <asp:Label ID="lblMobile" runat="server"></asp:Label>
    </td>
</tr>
     
                </table>


                    </td>
                </tr>
               <tr>
    <td colspan="6">
        <hr style="border:0; border-top:2px solid #ccc; margin:10px 0;" />
    </td>
</tr>
            <tr>
    <td align="right" style="padding-right: 2%; margin-top: 0;">

        <div style="display:flex; align-items:center; gap:20px; white-space:nowrap;">

            <span>
                <b>Total Services</b> :
                <asp:Label ID="lbltotal" runat="server"></asp:Label>
            </span>

            <span>
                <b>Approved</b> :
                <asp:Label ID="lblapproved" runat="server"></asp:Label>
            </span>

            <span>
               
                <b>Not Approved</b> :
                <asp:Label ID="lblnotapproved" runat="server"></asp:Label>
                
       
                (
                <b>Escalation Close</b> :
                <asp:Label ID="lblIsclosed" runat="server"></asp:Label>
                )
            </span>
             <span>
                <b>Customer Care Close</b> :
                <asp:Label ID="lblCustomerIsClosed" runat="server"></asp:Label>
            </span>

            <span style="display:flex; align-items:center;">
                <span style="width:15px; height:15px; background-color:#f8d7da; margin-right:5px;"></span>
                Sample Type Missing
            </span>

            <span style="display:flex; align-items:center;">
                <span style="width:15px; height:15px; background-color:#fff3cd; margin-right:5px;"></span>
                Billing Pending
            </span>
           <span style="display:flex; align-items:center;">
    <span style="width:15px; height:15px; background-color:#c8e6c8; margin-right:5px;"></span>
    Repeat Test Sample
</span>


         <%--   <asp:LinkButton ID="lnkServicePrint" runat="server" OnCommand="lnkServicePrint_Command" Visible="false">
                view services
            </asp:LinkButton>--%>

        </div>

    </td>
</tr>




                <tr>
                 
                     <td  colspan="5" align="center">

                        <div >
                            <asp:GridView ID="gvservices" runat="server" AutoGenerateColumns="False" DataKeyNames="pvrid,Barcode,RejectedBarcode"
                                ShowFooter="true" 
                              
                 BorderStyle="Solid" BorderWidth="0px" CellPadding="3" 
                  Width="1430px"
                                OnRowDataBound="gvservices_RowDataBound"

                                >
                                <Columns>
                                    <asp:TemplateField HeaderText="Sl.No." ItemStyle-Width="10px" ItemStyle-VerticalAlign="Middle">
                                        <ItemTemplate>
                                            <%#Container.DataItemIndex + 1%>
                                            <asp:HiddenField ID="hdnServiceID" runat="server" Value='<%#Eval("Serviceid") %>' />
                                            <asp:HiddenField ID="hdnOutside" runat="server" Value='<%#Eval("outside") %>' />
                                            <br />
                                            <asp:HiddenField ID="hdnPvrID" runat="server" Value='<%#Eval("pvrid") %>' />
                                            <br />
                                            <asp:HiddenField ID="hdVisitDate" runat="server" Value='<%#Eval("visitdate") %>' />
                                            <br />
                                            <asp:HiddenField ID="hdIsManual" runat="server" Value='<%#Eval("ismanualtest") %>' />
                                            <br />
                                            <asp:HiddenField ID="hdrepeattest" runat="server" Value='<%#Eval("IsRepeatTest") %>' />

                                             <br />
                                            <asp:HiddenField ID="hdRejectedBarcode" runat="server" Value='<%#Eval("RejectedBarcode") %>' />
                                            <br />
                                            <asp:HiddenField ID="hdSampletype" runat="server" Value='<%#Eval("SampleType") %>' />
                                        </ItemTemplate>
                                        <ItemStyle Width="10px"></ItemStyle>
                                    </asp:TemplateField>
                                    <asp:BoundField ItemStyle-Width="70px" DataField="pvrid" HeaderText="PVR No" Visible="false" HeaderStyle-Wrap="true">
                                        <ItemStyle Width="70px" HorizontalAlign="Left"></ItemStyle>
                                    </asp:BoundField>
                                    <asp:TemplateField HeaderText="Request Date" HeaderStyle-Wrap="false" >
                                        <ItemTemplate>
                                            <asp:Label ID="lblVisitDate" runat="server" Text='<%# String.Format("{0:dd-MM-yyyy}", Eval("visitdate")) %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="subdeptname" HeaderText="SubDepartment" HeaderStyle-Wrap="true">
                                        <ItemStyle Width="170px" HorizontalAlign="Left"></ItemStyle>
                                    </asp:BoundField>
                                    <asp:BoundField DataField="Servicename" HeaderText="Service Name"  HeaderStyle-Wrap="true">
                                        <ItemStyle HorizontalAlign="Left" Width="200px"></ItemStyle>
                                    </asp:BoundField>
                                    <asp:BoundField DataField="apprstatus" HeaderText="Payment Status" HeaderStyle-Wrap="false">
                                        <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                    </asp:BoundField>
                                    <asp:BoundField DataField="IsUrgent" HeaderText="Urgent" HeaderStyle-Wrap="true">
                                        <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                    </asp:BoundField>
                                    <asp:BoundField DataField="BilledStatus" HeaderText="BilledStatus" HeaderStyle-Wrap="true">
                                        <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                    </asp:BoundField>
                                    <asp:BoundField DataField="SampleType" HeaderText="SampleType" HeaderStyle-Wrap="true">
                                        <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                    </asp:BoundField>
                                     <asp:BoundField DataField="Location" HeaderText="Location ID" HeaderStyle-Wrap="true">
                                        <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                    </asp:BoundField>

                                    <asp:TemplateField HeaderText="Billed">
    <ItemTemplate>
        <asp:CheckBox ID="chkcheck"
            runat="server"
            Visible='<%# string.IsNullOrEmpty(Eval("Barcode").ToString()) %>'
            onclick="selectCheckboxChanged(this);" />
    </ItemTemplate>

    <FooterTemplate>
 <%--       <asp:Button ID="btnApprove"
    CssClass="btn"
    Width="84px"
    runat="server"
    Text="APPROVE"
    OnClick="btnApprove_Click"
    style="display:none;" />--%>
        <asp:Button ID="btnApprove"
    CssClass="btn"
    Width="84px"
    runat="server"
    Text="APPROVE"
    OnClientClick="if (this.disabled) return false; setTimeout(function(btn){ btn.disabled = true; }, 10, this); return true;"
    OnClick="btnApprove_Click"
    style="display:none;" />
    </FooterTemplate>
   

    <ItemStyle HorizontalAlign="Center" />
    <FooterStyle HorizontalAlign="Center" />
</asp:TemplateField>


<asp:TemplateField HeaderText="NotBilled">
    <ItemTemplate>
        <asp:CheckBox ID="chkCollect"
            runat="server"
            onclick="collectCheckboxChanged(this);" />
    </ItemTemplate>

    <FooterTemplate>
        <asp:Button ID="btnCollect"
    CssClass="btn"
    Width="84px"
    runat="server"
    Text="COLLECT"
    OnClientClick='<%# string.IsNullOrEmpty(Convert.ToString(Eval("Barcode"))) ? "return confirm(\"Are you sure you want to collect this sample?\");" : "return true;" %>'
   OnClick="btnCollect_Click"
    style="display:none;" />
    </FooterTemplate>

    <ItemStyle HorizontalAlign="Center" />
    <FooterStyle HorizontalAlign="Center" />
</asp:TemplateField>



                                  
                               
                          

                                     <asp:BoundField DataField="Barcode" HeaderText="Barcode">
                                        <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                    </asp:BoundField>

                                   <asp:TemplateField HeaderText="Print">
    <ItemTemplate>
           <asp:LinkButton
    ID="LinkButton1"
    runat="server"
    Text="Print"
    CommandArgument='<%# Eval("pvrid") + "|" + Eval("Barcode") %>'
    OnClick="barcodePrintRow_Click">
</asp:LinkButton>
    </ItemTemplate>
    <ItemStyle HorizontalAlign="Center" />
</asp:TemplateField>

                                         
                                </Columns>
                                 <RowStyle CssClass="gridrow" />        
                <AlternatingRowStyle CssClass="gridrow" />       
                <SelectedRowStyle BackColor="LightSkyBlue" Font-Bold="True" ForeColor="White" />
            
                                <HeaderStyle Height="25px" HorizontalAlign="Center" CssClass="gridhead"  />
                            </asp:GridView>
                        </div>
                    </td>
                </tr>
                <tr>
                    <td colspan="3" style="width:100%;">
        <div style="display:flex; justify-content:space-between; align-items:center; width:100%;">

            
            <asp:LinkButton ID="barcodePrintlbl" runat="server" OnClick="barcodePrintlbl_Click">
                Click here to print barcodes again
            </asp:LinkButton>

          
           <asp:LinkButton ID="btnBack" runat="server" CssClass="back-clean" OnClick="btnBack_click">
    &#8592; Back
</asp:LinkButton>

        </div>
    </td>
                </tr>
            </table>
        </center>
     
       <asp:ModalPopupExtender ID="ModalPopupExtender1"
    runat="server"
    TargetControlID="HiddenForModal"
    PopupControlID="pnlPopup"
    CancelControlID="btnClose"
    BackgroundCssClass="modalBackground">
</asp:ModalPopupExtender>


    <asp:ModalPopupExtender ID="ModalPopupExtender2"
    runat="server"
    TargetControlID="HiddenForModal1"
    PopupControlID="pnlPopup1"
    CancelControlID="Button1"
    BackgroundCssClass="modalBackground">
</asp:ModalPopupExtender>
    </div>

             <asp:Button runat="server"
    ID="HiddenForModal"
    Style="display:none" />

<asp:Button runat="server"
    ID="HiddenForModal1"
    Style="display:none" />

  <asp:Panel ID="pnlPopup" runat="server"
    CssClass="modalPopup"
    Style="display:none; width:90%; max-width:900px; max-height:500px; overflow:auto;">

    <div class="header1">
        All Barcodes
    </div>

   
    <div class="body1">

     
        <div id="BarcodePrintContainer">

            <asp:DataList ID="dlBarcode" runat="server" RepeatLayout="Flow">

                <ItemTemplate>

                    <div class="barcode-item">

                        <asp:Label ID="Label1" runat="server"  Font-Size="7"  Height="7px"  CssClass="largetext"
                           
                            Text='<%# Eval("hospno") %>' />
                      -

                        <asp:Label ID="lblInitial" runat="server"  Font-Size="7"  Height="7px"  CssClass="largetext"
                           
                            Text='<%# Eval("Initial") %>' />
                       

                        <br />

                        <asp:Label ID="lblBarcode" runat="server"
                            Font-Names="IDAutomationHC39M"
                           CssClass="largetext1" 
                            Font-Size="10"
                            Text='<%# Eval("barcode") %>' 
                            />
                        

                    </div>

                </ItemTemplate>

            </asp:DataList>

            <div class="clearfix"></div>

        </div>

    </div>

    <div class="footer1" align="right">

        <input id="Print" type="button"
            value="Print"
            class="no"
            onclick="printform()" />

        <asp:Button ID="btnClose" runat="server"
            Text="Close"
            CssClass="no" />

    </div>

</asp:Panel>


  <asp:Panel ID="pnlPopup1" runat="server"
    CssClass="modalPopup"
    Style="display:none; width:90%; max-width:900px; max-height:500px; overflow:auto;">

    <div class="header1">
        All Barcodes
    </div>

   
    <div class="body1">

     
        <div id="BarcodePrintContainer1">

            <asp:DataList ID="DataList1" runat="server" RepeatLayout="Flow">

                 <ItemTemplate>

                    <div class="barcode-item">

                      <%--  <asp:Label ID="Label1" runat="server"  Font-Size="7"  Height="7px"  CssClass="largetext"
                           
                            Text='<%# Eval("FullInitial") %>' />
                      -
                        <br />--%>

                        <asp:Label ID="lblInitial" runat="server"  Font-Size="7"  Height="7px"  CssClass="largetext"
                           
                            Text='<%# Eval("hospno") %>' />
                        -
                        <br />
                       
                        <asp:Label ID="Label2" runat="server"  Font-Size="7"  Height="7px"  CssClass="largetext"
                           
                            Text='<%# Eval("FullInitial") %>' />

                      <%--  <br />

                        <asp:Label ID="lblBarcode" runat="server"
                            Font-Names="IDAutomationHC39M"
                           CssClass="largetext1" 
                            Font-Size="10"
                            Text='<%# Eval("barcode") %>' 
                            />--%>
                        

                    </div>

                </ItemTemplate>


               <%-- <ItemTemplate>

                    <div class="barcode-item">
                         <asp:Label ID="lblInitial" runat="server"  Font-Size="7"  Height="7px"  CssClass="largetext"
                            Text='<%# Eval("FullInitial") %>' />

                          <br />

                        <asp:Label ID="Label1" runat="server"  Font-Size="7"  Height="7px"  CssClass="largetext"
                           
                            Text='<%# Eval("hospno") %>' />--%>
                      <%-----%>

                       
                       

                      <%--  <br />--%>

                      <%--  <asp:Label ID="lblBarcode" runat="server"
                            Font-Names="IDAutomationHC39M"
                           CssClass="largetext1" 
                            Font-Size="10"
                            Text='<%# Eval("barcode") %>' 
                            />--%>
                        

                    <%--</div>

                </ItemTemplate>--%>

            </asp:DataList>

            <div class="clearfix"></div>

        </div>

    </div>

    <div class="footer1" align="right">

        <input id="Print1" type="button"
            value="Print"
            class="no"
            onclick="printform1()" />

        <asp:Button ID="Button1" runat="server"
            Text="Close"
            CssClass="no" />

    </div>

</asp:Panel>

            <%-- <asp:Button ID="btnAutoRefresh" runat="server"
            OnClick="btnAutoRefresh_Click"
            Style="display:none;" />--%>
</ContentTemplate>
          <Triggers>
      <%--  <asp:AsyncPostBackTrigger ControlID="btnAutoRefresh" EventName="Click" />--%>
    </Triggers>
         </asp:UpdatePanel>

      <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="updPanel">
<ProgressTemplate>
<div class="loader-overlay">
    <div class="loader-box">Loading data...</div>
</div>
</ProgressTemplate>
</asp:UpdateProgress>
    

   

    
    <asp:HiddenField ID="hdnGroupid" Value="0" runat="server" />
    <asp:HiddenField ID="hdnVisitdate" Value="" runat="server" />
    <asp:HiddenField ID="hdnHospno" Value="0" runat="server" />
    <asp:HiddenField ID="hdnVoucherType" Value="0" runat="server" />
    <asp:HiddenField ID="hdnVoucherNo" Value="0" runat="server" />
    <asp:HiddenField ID="HdnBGender" Value="0" runat="server" />
    <asp:HiddenField ID="HdnInitial" Value="0" runat="server" />
    <asp:HiddenField ID="HiddenFullname" Value="0" runat="server" />
    <asp:HiddenField ID="HdnBDOB" Value="0" runat="server" />

          

                      </asp:Content>

