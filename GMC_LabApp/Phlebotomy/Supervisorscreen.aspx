<%@ Page Language="C#"  AutoEventWireup="true" MasterPageFile="~/MasterPage.master" CodeFile="Supervisorscreen.aspx.cs" Inherits="Supervisorscreen" %>

<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>



<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
     <style>

    
.selected-row {
    background-color: lightskyblue !important;
}

.customText {
        font-family: Verdana, Arial, Helvetica, sans-serif;
        font-size: 13px;
        font-weight: bold;
        color: #333333;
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

            .heading {
        background: white;
        font-family: Verdana, Arial, Helvetica, sans-serif;
        font-size: 13px;
        font-weight: bold;
        color: #333333;
        padding: 7px 15px;
        border-bottom: 1px dotted #2590de;
        text-align: left;
    }

     .header-wrapper {
    width: 100%;
    text-align: center;
    margin: 10px 0;
}

.heading {
    display: inline-block;
    width: 100%;
    margin: 0 auto;
    padding: 12px 0;
    font-weight: bold;
    font-size: 15px;
    letter-spacing: 1px;
    color: #2c2c2c;
    background: #f5f5f5;
    border-top: 3px solid #cfcfcf;
    border-bottom: 3px solid #cfcfcf;
}

.lifted {
    box-shadow: 0 2px 3px rgba(0,0,0,0.15);
    background: linear-gradient(to bottom, #f9f9f9, #e6e6e6);
} 

.gridhead th {

    padding: 2px 6px;
    line-height: 1.2;
    height: 8px; 
    background: #f2f2f2;
    box-shadow: none;
    background-image: none;

}

.gridrow td {
    word-wrap: break-word;
    word-break: break-word;
    white-space: normal;
}
    </style>

    <script language ="javascript" type ="text/javascript" >
        function toggleRemarks() {
            var ddl = document.getElementById('<%= ddlCloseReason.ClientID %>');
            var pnl = document.getElementById('<%= pnlRemarks.ClientID %>');

            if (ddl.value !== "") {
                pnl.style.display = "block";
            } else {
                pnl.style.display = "none";
            }
        }




        //setInterval(AutoRefreshGrid, 10000);



        function Validate() {
            var txtReqDate = document.getElementById('<%=txtReqDate.ClientID %>');

            var datenew = new Date(ClosingDate.value);
            var currentDate = new Date();

            var ddate = new Date(txtReqDate.value)
            var one_day = 1000 * 60 * 60 * 24




            if (Date.parse(txtReqDate.value) > Date.parse(currentDate.getMonth() + 1 + "/" + currentDate.getDate() + "/" + currentDate.getFullYear())) {
                alert("Date should be less  than or equal to Current Date");

                return false;
            }


        }


        function clearCloseFields() {
            var ddl = document.getElementById('<%= ddlCloseReason.ClientID %>');
        var txt = document.getElementById('<%= txtRemarks.ClientID %>');
        var pnl = document.getElementById('<%= pnlRemarks.ClientID %>');

            ddl.selectedIndex = 0;
            txt.value = "";
            pnl.style.display = "none";
        }
       


       
    </script>

 </asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server" >
   <div class="header-wrapper">
    <div class="heading lifted">
      <h2 style="font-weight: bold; font-family: 'Times New Roman'; text-align: center;">
            Supervisor Escalation – Monitoring and Prioritization
        </h2>


    </div>
</div>


   
<div style="width:95%; margin:auto;">
     

     <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
<asp:UpdatePanel ID="updPanel" runat="server">
<ContentTemplate>
   

<div>
<table>

<tr>
    <td  class="customText">Patient Type:</td>
    <td>
        
        <asp:DropDownList ID="ddlPatientType" runat="server">
              <asp:ListItem Text="--select--" Value=""/>
            <asp:ListItem Text="ALL" Value="0"/>
          <%--  <asp:ListItem Text="IP" Value="1"/>--%>
            <asp:ListItem Text="OP" Value="2"/>
            <asp:ListItem Text="Direct" Value="3"/>
        </asp:DropDownList>
          &nbsp;&nbsp;
          <td  class="customText">Requested Date:</td>
     <td>
        <asp:TextBox ID="txtReqDate" runat="server" Width="150px"   CssClass="textboxstyle"></asp:TextBox>
 
        <asp:Image ID="Image1" runat="server" ImageUrl="~/images/ew_calendar.gif" />
   
       <asp:CalendarExtender 
    CssClass="MyCalendar"
    ID="cal1" 
    runat="server"
    TargetControlID="txtReqDate"
    PopupButtonID="Image1"
    Format="MM/dd/yyyy"
    EndDate="<%# DateTime.Today %>">
</asp:CalendarExtender>
          &nbsp;&nbsp;

         <td class="customText">Search By:</td>
<td>
    <asp:DropDownList ID="ddlSearchType"
        runat="server"
        AutoPostBack="true"
        OnSelectedIndexChanged="ddlSearchType_SelectedIndexChanged">
        <asp:ListItem Text="--Select--" Value=""></asp:ListItem>
        <asp:ListItem Text="Hospital No" Value="1"></asp:ListItem>
        <asp:ListItem Text="Phone No" Value="2"></asp:ListItem>
    </asp:DropDownList>

    &nbsp;

    <asp:TextBox ID="txtSearch"
        runat="server"
        Enabled="false"
        Width="150px"
        oninput="this.value=this.value.replace(/[^0-9]/g,'');">
    </asp:TextBox>
    &nbsp;&nbsp;
    <asp:Button ID="btnFilter" runat="server" Text="Filter"
            CssClass="btn" Width="83px"
            OnClick="btnFilter_Click"/>
           &nbsp;&nbsp;
        <asp:Button ID="btnReset" runat="server" Text="Reset"
            CssClass="btn" Width="83px"
            OnClick="btnClear_Click"/>
</td>



        
    </td>
</tr>
<tr>
    <td></td>
</tr>
</table>
</div>
  <td  colspan="5" align="center">
<div >
<asp:GridView ID="gvData" runat="server"
BorderStyle="Solid" BorderWidth="0px" CellPadding="3" 
                  Width="100%"   AutoGenerateColumns="false"
    AllowPaging="true"
    PageSize="20"
    OnPageIndexChanging="gvData_PageIndexChanging"
    OnRowDataBound="gvData_RowDataBound"
     DataKeyNames="Pvrno,ptype,visitid"
    Style="font-family: Verdana, Arial, Helvetica, sans-serif; font-size: 13px; "
    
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
      <HeaderStyle Width="40px" />
</asp:TemplateField>

        <asp:BoundField DataField="PatientName" HeaderText="Patient Name" HeaderStyle-Wrap="false"  />
        <asp:BoundField DataField="hospno" HeaderText="Hospital No" HeaderStyle-Wrap="false"/>
        <asp:BoundField DataField="doctorname" HeaderText="Doctor"  HeaderStyle-Wrap="true"/>
<%--                <asp:BoundField DataField="Location" HeaderText="Location ID"  HeaderStyle-Wrap="false"/>--%>

        <asp:BoundField DataField="ServiceName" HeaderText="Test Requested" HeaderStyle-Wrap="true" />
        <asp:BoundField DataField="Test Request Time" HeaderText="Test Request Time"  HeaderStyle-Wrap="true"> <ItemStyle Width="80px" Wrap="true" /> </asp:BoundField>
        <asp:BoundField DataField="Elapsed Time (Minutes)" HeaderText="Elapsed Time (mins)"  HeaderStyle-Wrap="false"/>
        <asp:BoundField DataField="PaymentStatus" HeaderText="Insurance/Payment Status" HeaderStyle-Wrap="true"/>
        <asp:BoundField DataField="BilledStatus" HeaderText="Billed Status" HeaderStyle-Wrap="false"/>
           <asp:BoundField DataField="mobile" HeaderText="Phone No." HeaderStyle-Wrap="true"/>                  
           <asp:BoundField DataField="CloseReason" HeaderText="Close With Reason" HeaderStyle-Wrap="true"/> 
           <asp:BoundField DataField="Remarks" HeaderText="Remarks" HeaderStyle-Wrap="true">
        <ItemStyle Width="50px" Wrap="true" /></asp:BoundField>
         <asp:TemplateField HeaderText="Select">
            <ItemTemplate>
                <asp:LinkButton ID="lnkSelect" runat="server"
                    Text="Select"
                    CommandArgument='<%# Eval("hospno") %>'
                    OnClientClick="clearCloseFields();"
                    OnClick="lnkSelect_Click" />
            </ItemTemplate>
        </asp:TemplateField>

    </Columns>
    <RowStyle CssClass="gridrow" />        
                <AlternatingRowStyle CssClass="gridrow" />       
                <SelectedRowStyle BackColor="LightSkyBlue" Font-Bold="True" ForeColor="White" />
                 <HeaderStyle CssClass="gridhead" Width="45px"  />

                
</asp:GridView>

</div>

      </td>
    <asp:Panel ID="pnlClose" runat="server" Visible="false"

   >

    <asp:HiddenField ID="hfHospNo" runat="server" />
        <asp:HiddenField ID="hfPvrno" runat="server" />
                <asp:HiddenField ID="hfPType" runat="server" />
        <asp:HiddenField ID="hfVisit" runat="server" />

        <h3 id="lblHistory" runat="server" visible="false" class="heading lifted" style="margin-top:20px; margin-bottom:10px;font-weight: bold; font-family: 'Times New Roman'; text-align: center;">HISTORY</h3>

     


    <asp:GridView ID="gvhistoryList" runat="server"
 BorderStyle="Solid" BorderWidth="0px" CellPadding="3" CellSpacing="1" 
                  Width="100%"         AutoGenerateColumns="false">

        <Columns>
            <asp:TemplateField HeaderText="Sl.No.">
    <ItemTemplate>
         <%# Container.DataItemIndex+1 %>
    </ItemTemplate>
</asp:TemplateField>
        
             <asp:BoundField DataField="Escale_Reason" HeaderText="Escalated Reason" HeaderStyle-Wrap="true"  />
             <asp:BoundField DataField="Remarks" HeaderText="Remarks" ItemStyle-Width="300px" HeaderStyle-Wrap="true"/>
             <asp:BoundField DataField="savedby" HeaderText="Saved By" HeaderStyle-Wrap="true" />
             <asp:BoundField DataField="savedon" HeaderText="Saved On" HeaderStyle-Wrap="true" />
            
            
        </Columns>
        <RowStyle CssClass="gridrow" />        
                <AlternatingRowStyle CssClass="gridrow" />       
                <SelectedRowStyle BackColor="LightSkyBlue" Font-Bold="True" ForeColor="White" />
                 <HeaderStyle CssClass="gridhead" />
                <HeaderStyle  />
                
    </asp:GridView>


<div>
    <table>
     <tr style="margin-top:20px; margin-bottom:10px;">
           <td  class="customText">Close With Reason:</td>
    <td>
      
       <asp:DropDownList ID="ddlCloseReason" runat="server"
    AppendDataBoundItems="true">
    <asp:ListItem Text="--Select--" Value="0"></asp:ListItem>
</asp:DropDownList>
    </td>
</tr>

        <tr style="margin-top:20px; margin-bottom:10px;">
            <td class="customText">Remarks:</td>
            <td>
                <asp:Panel ID="pnlRemarks" runat="server">
                    <asp:TextBox ID="txtRemarks" runat="server" MaxLength="200" Rows="4" style="width:500px; resize:vertical;" TextMode="MultiLine">
</asp:TextBox>
                </asp:Panel>
            </td>

        <tr>
            <td colspan="2" style="padding-top:10px; padding-left:150px;">
                <asp:Button ID="btnSave" runat="server" Text="Save"
                    CssClass="btn" Width="83px"
                    OnClick="btnSave_Click"
                    />

                <asp:Button ID="btnCancel" runat="server" Text="Cancel"
                    CssClass="btn" Width="83px"
                    OnClick="btnCancel_Click" />
            </td>
        </tr>
    </table>
</div>
</asp:Panel>

  <%--  <asp:Timer ID="tmrAutoRefresh" runat="server"
    Interval="300000" 
    OnTick="tmrAutoRefresh_Tick">
</asp:Timer>--%>
</ContentTemplate>
    <Triggers>
    <%--<asp:AsyncPostBackTrigger ControlID="tmrAutoRefresh" EventName="Tick" />--%>
</Triggers>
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
