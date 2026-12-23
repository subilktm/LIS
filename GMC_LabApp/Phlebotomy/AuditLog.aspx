<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AuditLog.aspx.cs"
    Inherits="AuditLog" MasterPageFile="~/MasterPage.master" %>
<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

 
    <style>

        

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

      /*  .grid-fixed {
    table-layout: fixed;
    width: 1200px;
}

.grid-fixed td, 
.grid-fixed th {
    overflow: hidden;
    text-overflow: ellipsis;
    white-space: nowrap;
}*/

      
    </style>
    

       <script language ="javascript" type ="text/javascript" >
           function isValidDateFormat(dateStr) {
               // Strict MM/dd/yyyy
               var regex = /^(0[1-9]|1[0-2])\/(0[1-9]|[12][0-9]|3[01])\/\d{4}$/;
               return regex.test(dateStr);
           }

           function Validate() {
               var fromDate = document.getElementById('<%=txtFromDate.ClientID %>');
            var toDate = document.getElementById('<%=txtToDate.ClientID %>');
               var status = document.getElementById('<%=ddlAuditStatus.ClientID %>');

              
               if (status.value == "-1") {
                   alert("Please select Status");
                   hideAllGrids();   
                   return false;
               }
            var currentDate = new Date();

            if (fromDate.value == "" || toDate.value == "") {
                alert("Select FromDate and ToDate");
                hideAllGrids();
                return false;
            }

            if (Date.parse(fromDate.value) > currentDate) {
                alert("FromDate should be less than or equal to Current Date");
                hideAllGrids();
                return false;
            }

            if (Date.parse(toDate.value) > currentDate) {
                alert("ToDate should be less than or equal to Current Date");
                hideAllGrids();
                return false;
            }

            if (Date.parse(fromDate.value) > Date.parse(toDate.value)) {
                alert("FromDate should be less than or equal to ToDate");
                hideAllGrids();
                return false;
            }

            return true;
        }





           function allowDateInput(e) {
               var char = String.fromCharCode(e.which);


               if (!/[0-9\/]/.test(char) && e.which !== 8) {
                   return false;
               }
               return true;
           }

           function hideAllGrids() {
               var container = document.getElementById("allGridsContainer");
               if (container) {
                   container.style.display = "none";
               }
           }
       </script>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

 

<div style="width:95%; margin:auto;">

<h2>Audit Log Screen</h2>
 <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
<asp:UpdatePanel ID="updPanel" runat="server">
<ContentTemplate>

<div>
<table>

                   




    <table style="margin: 0 auto; border-collapse: collapse;">
    
    <tr>
        <td align="right" style="padding:8px;">Status:</td>
        <td align="left" style="padding:8px;">
            <asp:DropDownList ID="ddlAuditStatus" runat="server">
                <asp:ListItem Text="--Select--" Value="-1"/>
                <asp:ListItem Text="Acknowledge" Value="1"/>
                <asp:ListItem Text="Sent To Batch" Value="2"/>
                <asp:ListItem Text="Batchcreation" Value="3"/>
                <asp:ListItem Text="Approved" Value="4"/>
                <asp:ListItem Text="Escalation" Value="5"/>
            </asp:DropDownList>
        </td>
    </tr>

    <tr>
        <td align="right" style="padding:8px;">From Date:</td>
        <td align="left" style="padding:8px;">
            <asp:TextBox ID="txtFromDate" runat="server" Width="150px" CssClass="textboxstyle"     onkeypress="return allowDateInput(event)"></asp:TextBox>
            <asp:Image ID="Image1" runat="server" ImageUrl="~/images/ew_calendar.gif" style="vertical-align:middle;" />
            <asp:CalendarExtender CssClass="MyCalendar" ID="cal1" runat="server"
                TargetControlID="txtFromDate"
                PopupButtonID="Image1"
                Format="MM/dd/yyyy">
            </asp:CalendarExtender>
        </td>
    </tr>

    <tr>
        <td align="right" style="padding:8px;">To Date:</td>
        <td align="left" style="padding:8px;">
            <asp:TextBox ID="txtToDate" runat="server" Width="150px" CssClass="textboxstyle"    onkeypress="return allowDateInput(event)"></asp:TextBox>
            <asp:Image ID="Image2" runat="server" ImageUrl="~/images/ew_calendar.gif" style="vertical-align:middle;" />
            <asp:CalendarExtender CssClass="MyCalendar" ID="cal2" runat="server"
                TargetControlID="txtToDate"
                PopupButtonID="Image2"
                Format="MM/dd/yyyy">
            </asp:CalendarExtender>
        </td>
    </tr>

    <tr>
        <td colspan="2" align="center" style="padding-top:15px;">
            <asp:Button ID="btnFilter" runat="server"
                Text="Filter"
                CssClass="btn"
                OnClick="btnFilter_Click" 
                OnClientClick="return Validate();"/>
          &nbsp;&nbsp;

        <asp:Button ID="Button1" runat="server"
            Text="Reset"
            CssClass="btn"
            OnClick="btnClear_Click" />
          

           &nbsp;&nbsp;
          <asp:Button ID="btnExcel" runat="server" Text="Excel Export"
             CssClass="btn"  Width="83px"
            OnClick="btnExcel_Click" />

            </td>
    </tr>
      
         

</table>
          

<%--</tr>
</table>--%>

</div>


<br />

    <div  id="allGridsContainer">

<asp:GridView ID="gvAcknowledge" runat="server"
    AutoGenerateColumns="false"
    AllowPaging="true"
    orderStyle="Ridge" BorderWidth="0px" CellPadding="3" CellSpacing="1" 
                 GridLines="Both" 
  Width="100%" 
    PageSize="50"
    OnPageIndexChanging="gv_PageIndexChanging"
     EmptyDataText="No records found"
    EmptyDataRowStyle-HorizontalAlign="Center"
    EmptyDataRowStyle-ForeColor="Red"
    EmptyDataRowStyle-Font-Bold="true">

    <Columns>

       <asp:TemplateField HeaderText="Sl.No.">
    <ItemTemplate>
         <%# Container.DataItemIndex+1 %>
    </ItemTemplate>
</asp:TemplateField>
        <%-- <asp:BoundField DataField="Date" HeaderText="Requested Date" />--%>
        <asp:BoundField DataField="PatientName" HeaderText="Patient Name" />
        <asp:BoundField DataField="hospno" HeaderText="Hospital No" />
        <asp:BoundField DataField="doctorname" HeaderText="Doctor Name" />
        <asp:BoundField DataField="Location" HeaderText="Location ID" />
        <asp:BoundField DataField="TestDetails" HeaderText="Test Detials" />
        <asp:BoundField DataField="Sample type" HeaderText="Sample types" />
        <asp:BoundField DataField="Batchno" HeaderText="Batch No" />
        <asp:BoundField DataField="Barcode" HeaderText="Barcode" />
        <asp:BoundField DataField="Phone No" HeaderText="Phone" />
        <asp:BoundField DataField="AcknowledgedBy" HeaderText="Acknowledged By" />
        <asp:BoundField DataField="AcknowledgedOn" HeaderText="Acknowledged On " />
                <asp:BoundField DataField="Reason1" HeaderText="Reminder1" />
         <asp:BoundField DataField="Reason1SavedBy" HeaderText="Reminder1 SavedBy" />
         <asp:BoundField DataField="Reason1Savedon" HeaderText="Reminder1 SavedOn" />

                <asp:BoundField DataField="Reason2" HeaderText="Reminder2" />
                 <asp:BoundField DataField="Reason2SavedBy" HeaderText="Reminder2 SavedBy" />
                 <asp:BoundField DataField="Reason2Savedon" HeaderText="Reminder2 SavedOn" />

                <asp:BoundField DataField="Reason3" HeaderText="Reminder3" />
              <asp:BoundField DataField="Reason3SavedBy" HeaderText="Reminder3 SavedBy" />
                 <asp:BoundField DataField="Reason3Savedon" HeaderText="Reminder3 SavedOn" />

        

    </Columns>
    <RowStyle CssClass="gridrow" />        
                <AlternatingRowStyle CssClass="gridrow" />       
                <SelectedRowStyle BackColor="LightSkyBlue" Font-Bold="True" ForeColor="White" />
                 <HeaderStyle CssClass="gridhead" />
                <HeaderStyle  />

    </asp:GridView>

      

<asp:GridView ID="gvSentToBatch" runat="server"
    AutoGenerateColumns="false"
    AllowPaging="true"
    orderStyle="Ridge" BorderWidth="0px" CellPadding="3" CellSpacing="1" 
                 GridLines="Both"  Width="100%" 
    PageSize="50"
    OnPageIndexChanging="gv_PageIndexChanging"
     EmptyDataText="No records found"
    EmptyDataRowStyle-HorizontalAlign="Center"
    EmptyDataRowStyle-ForeColor="Red"
    EmptyDataRowStyle-Font-Bold="true">
     <Columns>

       <asp:TemplateField HeaderText="Sl.No.">
    <ItemTemplate>
         <%# Container.DataItemIndex+1 %>
    </ItemTemplate>
</asp:TemplateField>
        <%-- <asp:BoundField DataField="Date" HeaderText="  Date" />--%>
        <asp:BoundField DataField="PatientName" HeaderText="Patient Name" />
        <asp:BoundField DataField="hospno" HeaderText="Hospital No" />
        <asp:BoundField DataField="doctorname" HeaderText="Doctor Name" />
        <asp:BoundField DataField="Location" HeaderText="Location ID" />
        <asp:BoundField DataField="TestDetails" HeaderText="Test Detials" />
        <asp:BoundField DataField="Sample type" HeaderText="Sample types" />
         <asp:BoundField DataField="Batchno" HeaderText="Batch No" />
        <asp:BoundField DataField="Barcode" HeaderText="Barcode" />
        <asp:BoundField DataField="Phone No" HeaderText="Phone" />
          <asp:BoundField DataField="SenttoLabBy" HeaderText="Sent To LabBy" />
          <asp:BoundField DataField="SenttoLabOn" HeaderText="Sent To LabOn" />
               


        

    </Columns>
    <RowStyle CssClass="gridrow" />        
                <AlternatingRowStyle CssClass="gridrow" />       
                <SelectedRowStyle BackColor="LightSkyBlue" Font-Bold="True" ForeColor="White" />
                 <HeaderStyle CssClass="gridhead" />
                <HeaderStyle  />
    </asp:GridView>

<asp:GridView ID="gvBatchCreation" runat="server"
    AutoGenerateColumns="false"
    AllowPaging="true"
    PageSize="50"
    OnPageIndexChanging="gv_PageIndexChanging"
orderStyle="Ridge"
    BorderWidth="0px" CellPadding="3" CellSpacing="1" 
                 GridLines="Both"  Width="100%"      EmptyDataText="No records found"
    EmptyDataRowStyle-HorizontalAlign="Center"
    EmptyDataRowStyle-ForeColor="Red"
    EmptyDataRowStyle-Font-Bold="true">
     <Columns>

       <asp:TemplateField HeaderText="S.No">
    <ItemTemplate>
         <%# Container.DataItemIndex+1 %>
    </ItemTemplate>
</asp:TemplateField>
        <%-- <asp:BoundField DataField="Date" HeaderText="  Date" />--%>
        <asp:BoundField DataField="PatientName" HeaderText="Patient Name" />
        <asp:BoundField DataField="hospno" HeaderText="Hospital No" />
        <asp:BoundField DataField="doctorname" HeaderText="Doctor Name" />
        <asp:BoundField DataField="Location" HeaderText="Location ID" />
        <asp:BoundField DataField="TestDetails" HeaderText="Test Detials" />
        <asp:BoundField DataField="Sample type" HeaderText="Sample types" />
         <asp:BoundField DataField="Batchno" HeaderText="Batch No" />
        <asp:BoundField DataField="Barcode" HeaderText="Barcode" />
        <asp:BoundField DataField="Phone No" HeaderText="Phone" />
         <asp:BoundField DataField="BatchcreatedBy" HeaderText="Batch Created By" />
         <asp:BoundField DataField="BatchcreatedOn" HeaderText="Batch Created On" />
               


        

    </Columns>
    <RowStyle CssClass="gridrow" />        
                <AlternatingRowStyle CssClass="gridrow" />       
                <SelectedRowStyle BackColor="LightSkyBlue" Font-Bold="True" ForeColor="White" />
                 <HeaderStyle CssClass="gridhead" />
                <HeaderStyle  />
    </asp:GridView>


        <asp:GridView ID="gvApproved" runat="server"
    AutoGenerateColumns="false"
    AllowPaging="true"
    PageSize="50"
    OnPageIndexChanging="gv_PageIndexChanging"
orderStyle="Ridge"
    BorderWidth="0px" CellPadding="3" CellSpacing="1" 
                 GridLines="Both"  Width="100%"      EmptyDataText="No records found"
    EmptyDataRowStyle-HorizontalAlign="Center"
    EmptyDataRowStyle-ForeColor="Red"
    EmptyDataRowStyle-Font-Bold="true">
     <Columns>

       <asp:TemplateField HeaderText="S.No">
    <ItemTemplate>
         <%# Container.DataItemIndex+1 %>
    </ItemTemplate>
</asp:TemplateField>
        <%-- <asp:BoundField DataField="Date" HeaderText="  Date" />--%>
        <asp:BoundField DataField="PatientName" HeaderText="Patient Name" />
        <asp:BoundField DataField="hospno" HeaderText="Hospital No" />
        <asp:BoundField DataField="doctorname" HeaderText="Doctor Name" />
        <asp:BoundField DataField="Location" HeaderText="Location ID" />
        <asp:BoundField DataField="TestDetails" HeaderText="Test Detials" />
        <asp:BoundField DataField="Sample type" HeaderText="Sample types" />
          <asp:BoundField DataField="Batchno" HeaderText="Batch No" />
        <asp:BoundField DataField="Barcode" HeaderText="Barcode" />
        <asp:BoundField DataField="Phone No" HeaderText="Phone" />
           <asp:BoundField DataField="Approvedby" HeaderText="Approved By" />
           <asp:BoundField DataField="ApprovedOn" HeaderText="Approved On" />

               


        

    </Columns>
    <RowStyle CssClass="gridrow" />        
                <AlternatingRowStyle CssClass="gridrow" />       
                <SelectedRowStyle BackColor="LightSkyBlue" Font-Bold="True" ForeColor="White" />
                 <HeaderStyle CssClass="gridhead" />
                <HeaderStyle  />
    </asp:GridView>

        
         <asp:GridView ID="gvEscalation" runat="server"
    AutoGenerateColumns="false"
    AllowPaging="true"
    PageSize="50"
    OnPageIndexChanging="gv_PageIndexChanging"
orderStyle="Ridge"
    BorderWidth="0px" CellPadding="3" CellSpacing="1" 
                 GridLines="Both"  Width="100%"      EmptyDataText="No records found"
    EmptyDataRowStyle-HorizontalAlign="Center"
    EmptyDataRowStyle-ForeColor="Red"
    EmptyDataRowStyle-Font-Bold="true">
     <Columns>

       <asp:TemplateField HeaderText="S.No">
    <ItemTemplate>
         <%# Container.DataItemIndex+1 %>
    </ItemTemplate>
</asp:TemplateField>
        <%-- <asp:BoundField DataField="Date" HeaderText="  Date" />--%>
        <asp:BoundField DataField="PatientName" HeaderText="Patient Name" />
        <asp:BoundField DataField="hospno" HeaderText="Hospital No" />
        <asp:BoundField DataField="doctorname" HeaderText="Doctor Name" />
       <%-- <asp:BoundField DataField="Location" HeaderText="Location ID" />--%>
        <asp:BoundField DataField="TestDetails" HeaderText="Test Detials" />
        <asp:BoundField DataField="Sample type" HeaderText="Sample types" />
       <%-- <asp:BoundField DataField="Barcode" HeaderText="Barcode" />--%>
        <asp:BoundField DataField="Phone No" HeaderText="Phone" />
            <asp:BoundField DataField="Escale_Reason" HeaderText="Escalation Reason" />
            <asp:BoundField DataField="Remarks" HeaderText="Remarks" />
            <asp:BoundField DataField="SavedBy" HeaderText="Saved By" />
            <asp:BoundField DataField="SavedOn" HeaderText="Saved On" />

               


        

    </Columns>
    <RowStyle CssClass="gridrow" />        
                <AlternatingRowStyle CssClass="gridrow" />       
                <SelectedRowStyle BackColor="LightSkyBlue" Font-Bold="True" ForeColor="White" />
                 <HeaderStyle CssClass="gridhead" />
                <HeaderStyle  />
    </asp:GridView>


        </div>

</ContentTemplate>

     <Triggers>
        <asp:PostBackTrigger ControlID="btnExcel" />
    </Triggers>
</asp:UpdatePanel>

<!-- LOADER -->
<asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="updPanel">
    <ProgressTemplate>
        <div style="position:fixed; top:0; left:0; width:100%; height:100%; background:rgba(0,0,0,0.4); z-index:9999;">
            <div style="position:absolute; top:50%; left:50%; transform:translate(-50%,-50%);
                        background:white; padding:20px; border-radius:10px;">
                Loading data, please wait...
            </div>
        </div>
    </ProgressTemplate>
</asp:UpdateProgress>

</div>

</asp:Content>