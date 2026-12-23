<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Approvetest.aspx.cs"  MasterPageFile="~/MasterPage.master" Inherits="Approvetest" %>

<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>

         .dot {
    display: inline-block;
    width: 12px;
    height: 12px;
    border-radius: 50%;
    margin-right: 8px;
    vertical-align: middle;
}

.pending {
    background: #f1c40f;   
}

.escalated {
    background: #e74c3c;  
}

.rejected {
    background: #c8e6c8;   
}
.status-legend li {
    display: flex;
    align-items: center;
    margin-bottom: 6px;
}

       
        .status-pending { color: cornflowerblue; font-weight: bold; }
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

        .gridhead th {
    background-color: #d9d9d9;
    border: 1px solid #999;
     white-space: nowrap;
}



      
    </style>
    <script type="text/javascript">

       <%-- function AutoRefreshGrid() {
            var prm = Sys.WebForms.PageRequestManager.getInstance();

            if (!prm.get_isInAsyncPostBack()) {
                document.getElementById('<%= btnAutoRefresh.ClientID %>').click();
            }
        }--%>

        setInterval(AutoRefreshGrid, 300000);


        
    </script>

</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
   <div style="width: 100%;">
    <table cellpadding="0" cellspacing="0" style="width: 100%;">
        <tr>
            <td class="heading lifted">
                    <h2 class="heading lifted">Test WorkList</h2>

               <%-- <asp:Label 
                    ID="Label1" 
                    runat="server" 
                    Font-Bold="True" 
                    Font-Names="Times New Roman" 
                    Text="Test Approval Screen">
                </asp:Label>--%>
            </td>
        </tr>
    </table>
</div>
<div style="width:95%; margin:auto;">
     
  

 <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
<asp:UpdatePanel ID="updPanel" runat="server">
<ContentTemplate>

<%--<div class="filter-box">--%>
<div>

<table>

<tr>
    <td>Status</td>
    <td>
        <asp:DropDownList ID="ddlStatus" runat="server" Width="120px" CssClass="ddl">
            <asp:ListItem Text="--Select--" Value="0"/>
            <asp:ListItem Text="Pending" Value="1"/>
            <asp:ListItem Text="Escalated" Value="2"/>
             <%--<asp:ListItem Text="Pending – Rejected" Value="Pending – Rejected"/>--%>
            <%--<asp:ListItem Text="Pending – Partially Approved" Value="Pending – Partially Approved"/>--%>
        </asp:DropDownList>
    </td>

    <td>Patient Type</td>
    <td>
        <asp:DropDownList ID="ddlPatientType" runat="server" Width="120px" CssClass="ddl" >
            <%--<asp:ListItem Text="--Select--" Value="1"/>--%>
            <asp:ListItem Text="ALL" Value="0"/>
            <asp:ListItem Text="OP" Value="2"/>
            <asp:ListItem Text="Direct" Value="3"/>
        </asp:DropDownList>
    </td>
</tr>

<%--<tr>--%>
    <%--<td>Location ID</td>
    <td><asp:TextBox ID="txtLocation" runat="server"/></td>--%>

    <%--<td>Doctor</td>
    <td>
        <asp:DropDownList ID="ddlDoctor" runat="server" Width="120px" CssClass="ddl"></asp:DropDownList>
    </td>
</tr>--%>

<tr>
 <%--   <td>Insurance Status</td>
    <td>
        <asp:DropDownList ID="ddlInsurance" runat="server" Width="120px" CssClass="ddl">
            <asp:ListItem Text="--Select--" Value="0"/>
            <asp:ListItem Text="Approved/Covered" Value="1"/>
            <asp:ListItem Text="Rejected/Not Covered" Value="2"/>
            <asp:ListItem Text="Pending" Value="3"/>
            <asp:ListItem Text="Pending for approval" Value="4"/>
            <asp:ListItem Text="Self-Pay" Value="5" />
        </asp:DropDownList>
    </td>--%>

    <%--<td>Billed</td>
    <td>
        <asp:DropDownList ID="ddlBilled" runat="server" Width="120px" CssClass="ddl">
            <asp:ListItem Text="--Select--" Value="0"/>
            <asp:ListItem Text="Billed" Value="1"/>
            <asp:ListItem Text="Partially Billed" Value="2"/>
            <asp:ListItem Text="Not billed" Value="3"/>
        </asp:DropDownList>
    </td>--%>
</tr>

<tr>
    <%--<td>Elapsed Time</td>
    <td>
        <asp:DropDownList ID="ddlTime" runat="server" Width="120px" CssClass="ddl">
            <asp:ListItem Text="--Select--" Value="0"/>
            <asp:ListItem Text="<=15 mins" Value="15"/>
            <asp:ListItem Text=">15 mins" Value="30"/>
        </asp:DropDownList>
    </td>--%>

    <td>Hospital ID</td>
    <td><asp:TextBox ID="txtHospitalID" runat="server"/></td>
     <td>Phone No</td>
    <td>
        <asp:TextBox ID="txtPhoneNo"
            runat="server"
            Width="150px"
            CssClass="textboxstyle" />
    </td>
</tr>

<tr>
    <td>Patient Name</td>
    <td><asp:TextBox ID="txtPatientName" runat="server"/></td>

    <td>PVR No</td>
    <td>
        <asp:TextBox ID="txtPvrNo"
            runat="server"
            Width="150px"
            CssClass="textboxstyle" />
    </td>

    
</tr>

    <tr>
    <td class="customText">From Date:</td>
    <td>
        <asp:TextBox ID="txtFromDate"
            runat="server"
            Width="150px"
            CssClass="textboxstyle"></asp:TextBox>

        <asp:Image ID="imgFromDate"
            runat="server"
            ImageUrl="~/images/ew_calendar.gif" />

        <asp:CalendarExtender
            CssClass="MyCalendar"
            ID="calFromDate"
            runat="server"
            TargetControlID="txtFromDate"
            PopupButtonID="imgFromDate"
            Format="MM/dd/yyyy"
            EndDate="<%# DateTime.Today %>">
        </asp:CalendarExtender>
    </td>

    <td class="customText">To Date:</td>
    <td>
        <asp:TextBox ID="txtToDate"
            runat="server"
            Width="150px"
            CssClass="textboxstyle"></asp:TextBox>

        <asp:Image ID="imgToDate"
            runat="server"
            ImageUrl="~/images/ew_calendar.gif" />

        <asp:CalendarExtender
            CssClass="MyCalendar"
            ID="calToDate"
            runat="server"
            TargetControlID="txtToDate"
            PopupButtonID="imgToDate"
            Format="MM/dd/yyyy"
            EndDate="<%# DateTime.Today %>">
        </asp:CalendarExtender>
    </td>

        <td colspan="2">
        <asp:Button ID="btnFilter" runat="server" Text="Filter"
            CssClass="btn"
            OnClick="btnFilter_Click"/>

         <asp:Button ID="btnClear" runat="server" Text="Clear"
        CssClass="btn"
        OnClick="btnClear_Click"/>

    </td>
</tr>

</table>
</div>
    <div >
<div class="status-legend">
    <b>Status Logic</b>
    <ul>
        <li>
            <span class="dot pending"></span>
            Pending → "Test requested – sample not yet collected"
        </li>
        <li>
            <span class="dot escalated"></span>
            Escalated → &gt;15 minutes
        </li>
        <li>
            <span class="dot rejected"></span>
            Repeat Test → Repeat Sample test"
        </li>
        <li>
            <img src="<%= ResolveUrl("~/images/NHII.png") %>"
                 style="width:20px; height:20px; object-fit:contain; vertical-align:middle;"
                 title="NHI"
                 alt="NHI" />
            NHI
        </li>

        <li>
            <img src="<%= ResolveUrl("~/images/HospVIP.png") %>"
                 style="width:20px; height:20px; object-fit:contain; vertical-align:middle;"
                 title="HospVIP"
                 alt="HospVIP" />
            HospVIP
        </li>
    </ul>
</div>
</div>
<div >
<asp:GridView ID="gvData" runat="server"
    Font-Names="Verdana,Arial,Helvetica,sans-serif" Font-Size="10pt"
                            BorderColor="White" BorderStyle="Ridge" BorderWidth="2px"
                            RowStyle-CssClass="gridalterrow" 
    AutoGenerateColumns="false"
    AllowPaging="true"
    PageSize="50"
    OnPageIndexChanging="gvData_PageIndexChanging"
    OnRowDataBound="gvData_RowDataBound"
    DataKeyNames="visitid,hospno,PaymentStatus,BilledStatus,ptype"
    EmptyDataText="No records found"
    EmptyDataRowStyle-HorizontalAlign="Center"
    EmptyDataRowStyle-ForeColor="Red"
    EmptyDataRowStyle-Font-Bold="true">

    <%--<Columns>

        <asp:TemplateField HeaderText="Status">
            <ItemTemplate>
        <asp:Label ID="lblDot" runat="server"
            Width="10px" Height="10px"
            Style="display:inline-block; border-radius:50%; margin-right:6px;">
        </asp:Label>

        <asp:Label ID="lblStatus" runat="server"
            Text='<%# Eval("Status") %>'>
        </asp:Label>
    </ItemTemplate>
        </asp:TemplateField>
        <asp:BoundField DataField="visitid" HeaderText="PvrNo" >
               <ItemStyle HorizontalAlign="Center" Width="200px" />
                                </asp:BoundField>
        <asp:BoundField DataField="PatientName" HeaderText="Patient Name" > 
               <ItemStyle HorizontalAlign="Center" Width="200px" />
                                </asp:BoundField>
        <asp:BoundField DataField="hospno" HeaderText="Hospital No" >
               <ItemStyle HorizontalAlign="Center" Width="200px" />
                                </asp:BoundField>
        <asp:BoundField DataField="doctorname" HeaderText="Doctor" >
               <ItemStyle HorizontalAlign="Center" Width="200px" />
                                </asp:BoundField>
        <asp:BoundField DataField="ServiceName" HeaderText="Test" >
               <ItemStyle HorizontalAlign="Center" Width="200px" />
                                </asp:BoundField>
        <asp:BoundField DataField="Test Request Time" HeaderText="Test Request Time" >
               <ItemStyle HorizontalAlign="Center" Width="350px" Wrap="true" />
                                </asp:BoundField>
        <asp:BoundField DataField="Location" HeaderText="Location ID" >
               <ItemStyle HorizontalAlign="Center" Width="200px" />
                                </asp:BoundField>
        <asp:BoundField DataField="Elapsed Time (Minutes)" HeaderText="Elapsed Time (mins)" > 
               <ItemStyle HorizontalAlign="Center" Width="200px" />
                                </asp:BoundField>
        <asp:BoundField DataField="PaymentStatus" HeaderText="Payment" >
               <ItemStyle HorizontalAlign="Center" Width="200px" />
                                </asp:BoundField>
        <asp:BoundField DataField="BilledStatus" HeaderText="Billed" >
               <ItemStyle HorizontalAlign="Center" Width="200px" />
                                </asp:BoundField>

        <asp:TemplateField HeaderText="Action">
    <ItemTemplate>
        <asp:Button ID="btnAction" runat="server" Text="Collect"
            CssClass="btn"
            CommandArgument='<%# Eval("visitid") %>'
            OnClick="btnAction_Click"
            CommandName="Select"
            
            data-hospno='<%# Eval("hospno") %>'
            data-payment='<%# Eval("PaymentStatus") %>'
            data-billed='<%# Eval("BilledStatus") %>' 
            />

    </ItemTemplate>
</asp:TemplateField>

    </Columns>--%>
     <Columns>

        <asp:TemplateField HeaderText="Status">
            <ItemTemplate>
                <asp:Label ID="lblDot" runat="server"
                    Width="10px" Height="10px"
                    Style="display:inline-block; border-radius:50%; margin-right:6px;">
                </asp:Label>

                <asp:Label ID="lblStatus" runat="server"
                    Text='<%# Eval("Status") %>'>
                </asp:Label>
            </ItemTemplate>
            <ItemStyle Width="200px" HorizontalAlign="Center" />
        </asp:TemplateField>

        <asp:BoundField DataField="visitid" HeaderText="PvrNo">
            <ItemStyle Width="100px" HorizontalAlign="Center" />
        </asp:BoundField>

          <asp:BoundField DataField="patype" HeaderText="PatientType">
            <ItemStyle Width="100px" HorizontalAlign="Center" />
        </asp:BoundField>

       <%-- <asp:BoundField DataField="PatientName" HeaderText="Patient Name">
            <ItemStyle Width="200px" Wrap="true" />
        </asp:BoundField>--%>

         <asp:TemplateField HeaderText="Patient Name">
    <ItemTemplate>

        <div style="display:flex; align-items:center; gap:5px;">

            <span>
                <%# Eval("PatientName") %>
            </span>

            <img id="imgnhiview"
                runat="server"
                style="cursor:pointer;
                       width:20px;
                       height:20px;
                       object-fit:contain;"
                title="NHI"
                alt="NHI" />

            <img id="imgishospvipview"
                runat="server"
                style="cursor:pointer;
                       width:20px;
                       height:20px;
                       object-fit:contain;"
                title="Hospvip"
                alt="Hospvip" />

        </div>

    </ItemTemplate>

    <ItemStyle Width="200px" Wrap="true" />
</asp:TemplateField>

        <asp:BoundField DataField="hospno" HeaderText="Hospital No">
            <ItemStyle Width="120px" HorizontalAlign="Center" />
        </asp:BoundField>

           <asp:BoundField DataField="Phoneno" HeaderText="Phoneno">
            <ItemStyle Width="120px" HorizontalAlign="Center" />
        </asp:BoundField>

        <asp:BoundField DataField="doctorname" HeaderText="Doctor">
            <ItemStyle Width="150px" Wrap="true" />
        </asp:BoundField>

        <asp:BoundField DataField="ServiceName" HeaderText="Test">
            <ItemStyle Width="500px" Wrap="true" />
        </asp:BoundField>

        <asp:BoundField DataField="Test Request Time" HeaderText="Test Request Time">
            <ItemStyle Width="180px" />
        </asp:BoundField>

       <%-- <asp:BoundField DataField="Location" HeaderText="Location ID">
            <ItemStyle Width="120px" />
        </asp:BoundField>--%>

        <asp:BoundField DataField="Elapsed Time (Minutes)" HeaderText="Elapsed Time (mins)">
            <ItemStyle Width="120px" />
        </asp:BoundField>

        <asp:BoundField DataField="PaymentStatus" HeaderText="Payment">
            <ItemStyle Width="150px" Wrap="true" />
        </asp:BoundField>

        <asp:BoundField DataField="BilledStatus" HeaderText="Billed">
            <ItemStyle Width="120px" />
        </asp:BoundField>

        <asp:TemplateField HeaderText="Action">
            <ItemTemplate>
                <asp:Button ID="btnAction" runat="server" Text="Collect"
                    CssClass="btn"
                    CommandArgument='<%# Eval("visitid") %>'
                    OnClick="btnAction_Click"
                    CommandName="Select"

                    data-hospno='<%# Eval("hospno") %>'
                    data-payment='<%# Eval("PaymentStatus") %>'
                    data-billed='<%# Eval("BilledStatus") %>' />
            </ItemTemplate>
            <ItemStyle Width="120px" HorizontalAlign="Center" />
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
<%--    <asp:Button ID="btnAutoRefresh" runat="server"
            OnClick="btnAutoRefresh_Click"
            Style="display:none;" />--%>
</ContentTemplate>
   <%-- <Triggers>
        <asp:AsyncPostBackTrigger ControlID="btnAutoRefresh" EventName="Click" />
    </Triggers>--%>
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