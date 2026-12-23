<%@ Page Language="C#" AutoEventWireup="true" CodeFile="CustomerCare.aspx.cs"    MasterPageFile="~/MasterPage.master"
 Inherits="CustomerCare" %>
<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>

<%--<!DOCTYPE html>
<html>
<head runat="server">
    <title>Customer Care Query Management</title>
<meta http-equiv="X-UA-Compatible" content="IE=EmulateIE7" />
      <link href="images/fav_icon.png" rel="shortcut icon" type="image/x-icon" />
    <link href="~/css/master.css" rel="stylesheet" type="text/css" />
    <link href="~/css/MyStyle.css" rel="stylesheet" type="text/css" />
    <link href="css/PopUp.css" rel="Stylesheet" type="text/css" />
    <link href="~/css/validationEngine.jquery.css" rel="stylesheet" type="text/css" />--%>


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
         .gridhead th {
    background-color: #d9d9d9;
    border: 1px solid #999;
     white-space: nowrap;
}
    </style>
    </asp:Content>
<%--</head>

<body>
<form id="form1" runat="server">

<asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>--%>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<div style="width:95%; margin:auto;">

<h2 class="heading lifted">Customer Care Query Management</h2>
     <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
<asp:UpdatePanel ID="updPanel" runat="server">
<ContentTemplate>

    <div>
        <table>
<tr>
    <td>From Date</td>
    <td>:</td>
    <td>
        <asp:TextBox ID="txtFromDate" runat="server" Width="150px"></asp:TextBox>
    </td>
    <td>
        <asp:Image ID="Image1" runat="server" ImageUrl="~/images/ew_calendar.gif" />

        <asp:CalendarExtender ID="cal1" runat="server"
            TargetControlID="txtFromDate"
            PopupButtonID="Image1"
            Format="yyyy-MM-dd"  CssClass="MyCalendar">
        </asp:CalendarExtender>
    </td>
    
   <%-- <td>
        <asp:Button ID="btnFilter" runat="server"
            Text="Filter"
            CssClass="buttonstyle"
            OnClick="btnFilter_Click" />
    </td>--%>
</tr>
            <tr>
                <td>
        <asp:Button ID="btnFilter" runat="server"
            Text="Filter"
            CssClass="btn"
            OnClick="btnFilter_Click" />
    </td>
            </tr>
</table>



<br />


<asp:GridView ID="gvData" runat="server"
    AutoGenerateColumns="false"
     BorderStyle="Ridge" BorderWidth="0px" CellPadding="3" CellSpacing="1" 
                 GridLines="Both"  Width="100%"
    OnRowDataBound="gvData_RowDataBound"
    DataKeyNames="IsServicesConvertedtoIP,visitid,hospno,Ptype,labid,Pvrid"
       EmptyDataText="No records found"
    EmptyDataRowStyle-HorizontalAlign="Center"
    EmptyDataRowStyle-ForeColor="Red"
    EmptyDataRowStyle-Font-Bold="true"
   >

    <Columns>
         <asp:TemplateField HeaderText="Sl.No.">
    <ItemTemplate>
         <%# Container.DataItemIndex+1 %>
    </ItemTemplate>
</asp:TemplateField>
         <asp:BoundField DataField="Date" HeaderText="  Date" />
        <asp:BoundField DataField="PatientName" HeaderText="Patient Name" />
        <asp:BoundField DataField="hospno" HeaderText="Hospital No" />
        <asp:BoundField DataField="doctorname" HeaderText="Doctor Name" />
        <asp:BoundField DataField="Location" HeaderText="Location ID" />
        <asp:BoundField DataField="TestDetails" HeaderText="Test Detials" />
        <asp:BoundField DataField="Sample type" HeaderText="Sample types" />
        <asp:BoundField DataField="Barcode" HeaderText="Barcode" />
        <asp:BoundField DataField="Phone No" HeaderText="Phone" />
        <asp:TemplateField HeaderText="RejectedReason">
            <ItemTemplate>
                <asp:Label
                    ID="lblRejectedReason"
                    runat="server"
                    Text='<%# Eval("RejectedReason") %>'>
                </asp:Label>
            </ItemTemplate>
        </asp:TemplateField>    
        <asp:TemplateField HeaderText="Reminder1">
            <ItemTemplate>
                <asp:Label ID="lblR1" runat="server"></asp:Label>
            </ItemTemplate>
        </asp:TemplateField>

    
        <asp:TemplateField HeaderText="Reminder2">
            <ItemTemplate>
                <asp:Label ID="lblR2" runat="server"></asp:Label>
            </ItemTemplate>
        </asp:TemplateField>

 
        <asp:TemplateField HeaderText="Reminder3">
            <ItemTemplate>
                <asp:Label ID="lblR3" runat="server"></asp:Label>
            </ItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Select">
            <ItemTemplate>
                <asp:CheckBox ID="chkSelect" runat="server"
                    AutoPostBack="true"
                    OnCheckedChanged="chkSelect_CheckedChanged" />
            </ItemTemplate>
        </asp:TemplateField>

    </Columns>
      <RowStyle CssClass="gridrow" />        
                <AlternatingRowStyle CssClass="gridrow" />       
                <SelectedRowStyle BackColor="LightSkyBlue" Font-Bold="True" ForeColor="White" />
                 <HeaderStyle CssClass="gridhead" />
                <HeaderStyle  />
</asp:GridView>



<br />
        <asp:Panel ID="pnlRemarks" runat="server" Visible="false">
    <table>
        <tr>
            <td>FollowUp Reason</td>
            <td>
                <asp:DropDownList ID="ddlReason" runat="server"
                    AutoPostBack="true"
                    OnSelectedIndexChanged="ddlReason_SelectedIndexChanged">
                    
                    <asp:ListItem Text="--Select--" Value="0"></asp:ListItem>
                    <asp:ListItem Text="Patient Refused" Value="1"></asp:ListItem>
                    <asp:ListItem Text="Repeat Sample Test" Value="2"></asp:ListItem>
                    <asp:ListItem Text="Other" Value="3"></asp:ListItem>
                </asp:DropDownList>
            </td>
        </tr>

        <tr id="trOther" runat="server" visible="false">
            <td>Other Remark</td>
            <td>
                <asp:TextBox ID="txtOtherRemark" runat="server" Width="300px"></asp:TextBox>
            </td>
        </tr>

       <%-- <tr>
            <td>Remarks</td>
            <td>
                <asp:TextBox ID="txtRemarks" TextMode="MultiLine" runat="server" Width="300px"></asp:TextBox>
            </td>
        </tr>--%>

        <tr>
            <td colspan="2">
                <asp:Button ID="btnSave" runat="server"
                    Text="Save"
                    CssClass="btn"
                    OnClick="btnSave_Click" />

                <asp:Button ID="btnCancel" runat="server"
                    Text="Clear"
                    CssClass="btn"
                    OnClick="btnCancel_Click" />
            </td>
        </tr>
    </table>
</asp:Panel>
<%--<asp:Panel ID="pnlRemarks" runat="server" Visible="false">
    <table>
        <tr>
            <td>Remarks</td>
            <td>
                <asp:TextBox ID="txtRemarks" TextMode="MultiLine"  runat="server" Width="300px"></asp:TextBox>
            </td>
            <td>
                <asp:Button ID="btnSave" runat="server"
                    Text="Save"
                    CssClass="buttonstyle"
                    OnClick="btnSave_Click" />
            </td>
            <td>
                <asp:Button ID="btnCancel" runat="server"
                    Text="Clear"
                    CssClass="buttonstyle"
                    OnClick="btnCancel_Click" />
            </td>
        </tr>
    </table>
</asp:Panel>--%>
    </div>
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