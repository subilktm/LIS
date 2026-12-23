<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true"
    CodeFile="ConfirmedSampleReport.aspx.cs" Inherits="ConfirmedSampleReport" %>
<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Head" runat="Server">

     <style>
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
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    
   
   <script language ="javascript" type ="text/javascript" src ="JavaScript/popcalendar.js"></script>


<script language ="javascript" type ="text/javascript" >

    function Validate() {
        var fromDate = document.getElementById('<%=txtFromDate.ClientID %>');
    var toDate = document.getElementById('<%=txtToDate.ClientID %>');
   
    var ClosingDate = document.getElementById('<%=hdnClosingdate.ClientID %>')

        var datenew = new Date(ClosingDate.value);
        var currentDate = new Date();
        var cdate = new Date(toDate.value)
        var ddate = new Date(fromDate.value)
        var one_day = 1000 * 60 * 60 * 24
      


        if (fromDate.value == "" || toDate.value == "") {
            alert("Select FromDate and ToDate");
            return false;
        }

        if (Date.parse(fromDate.value) > Date.parse(currentDate.getMonth() + 1 + "/" + currentDate.getDate() + "/" + currentDate.getFullYear())) {
            alert("FromDate should be \nless  than or equal to Current Date");
           
            return false;
        }
        if (Date.parse(toDate.value) > Date.parse(currentDate.getMonth() + 1 + "/" + currentDate.getDate() + "/" + currentDate.getFullYear())) {

            alert("ToDate should be \nless  than or equal to Current Date");
           
            return false;
        }
        if (Date.parse(fromDate.value) > Date.parse(toDate.value)) {

            alert("FromDate  should be \nless  than or equal to ToDate");
           
            return false;
        }
        
     
            if (Date.parse(fromDate.value) > Date.parse(toDate.value)) {

                alert("FromDate  should be \nless  than or equal to ToDate");
                
                return false;
            }
          
        

    }

    function isNumberKey(input) {
        input.value = input.value.replace(/[^0-9]/g, '');

        if (input.value.length > 10) {
            input.value = input.value.substring(0, 10);
        }
    }

</script>

   <center>
   <div >   
        <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
        <table style="width: 700px;" class="text" cellpadding="0" cellspacing="0">
            <tr>
                <td style="width: 700px" align="center" class="heading lifted">
                Confirmed Sample Report
                </td>
            </tr>
           
            <tr>
                <td align="center" style="width: 700px" class="page-content-area lifted padding-left-right">
                <center>
                    <table style="width: 400px">
                       
                        <tr>
                            <td align="left" style="width: 100px">
                                From Date</td>
                            <td align="left" style="width: 4px">
                                :</td>
                            <td style="width: 100px">
                                <asp:TextBox ID="txtFromDate" runat="server" Width="150px" CssClass="textboxstyle"></asp:TextBox></td>
                            <td style="width: 25px">
                                <asp:Image ID="Image1" runat="server" ImageUrl="~/images/ew_calendar.gif" />
                                  <asp:CalendarExtender   CssClass="MyCalendar" ID="cal1" runat="server" TargetControlID="txtFromDate" PopupButtonID="Image1" Format="MM/dd/yyyy"
                                      ></asp:CalendarExtender>
                                </td>
                            <td style="width: 100px">
                            </td>
                        </tr>
                        <tr>
                            <td align="left" style="width: 100px">
                                To Date</td>
                            <td align="left" style="width: 4px">
                                :</td>
                            <td style="width: 100px">
                                <asp:TextBox ID="txtToDate" runat="server" Width="150px" CssClass="textboxstyle"></asp:TextBox></td>
                            <td style="width: 25px">
                                <asp:Image ID="Image2" runat="server" ImageUrl="~/images/ew_calendar.gif" />
                                 <asp:CalendarExtender   CssClass="MyCalendar" ID="cal2" runat="server" TargetControlID="txtToDate"
         PopupButtonID="Image2" Format="MM/dd/yyyy"
                                     ></asp:CalendarExtender> 
                                </td>
                            <td style="width: 100px">
                            </td>
                        </tr>
                      
                      
                       
                        <tr>
                            <td align="left" style="width: 100px">
                            </td>
                            <td align="left" style="width: 4px">
                            </td>
                            <td align="left" style="width: 100px">
                            </td>
                            <td style="width: 25px">
                            </td>
                            <td style="width: 100px">
                            </td>
                        </tr>
                   
                        <tr>
    <td></td>
    <td></td>
    <td align="center" colspan="3" style="white-space:nowrap;">
        <asp:Button ID="btnView" runat="server" Text="Search"
            CssClass="btn"
            OnClick="btnView_Click" />

        &nbsp;&nbsp;
          <asp:Button ID="btnExcel" runat="server" Text="Excel Export"
            Width="83px" CssClass="btn"
            OnClick="btnExcel_Click" />
         &nbsp;&nbsp;

        <asp:Button ID="btnClear" runat="server" Text="Reset"
            Width="83px" CssClass="btn"
            OnClick="btnClear_Click" />

        <asp:HiddenField ID="hdnClosingdate" runat="server" />
    </td>
</tr>
                         <tr>
                <td align="center" style="width: 100px" colspan="5">
                    </td>
            </tr>
                    </table>
                    </center>
                </td>
            </tr>
           
        </table>
        
       </div>
             <div id="divGrid" runat="server" >
             <table  >
                                <tr>
                                    <td align="center">
                                    <asp:GridView ID="gvConfirmedRpt" runat="server"  AutoGenerateColumns="False" width="100%" 
    Style="table-layout:fixed;" >
                                            
                                     <Columns >
                                    <asp:TemplateField HeaderText ="Sl.No." >
                                            <ItemTemplate >
                                            <%# Container.DataItemIndex+1 %>
                                            </ItemTemplate>
                                            <ItemStyle Width="40px" />
                                         <HeaderStyle Width="40px" />
                                    </asp:TemplateField> 
                                    
                                    <asp:BoundField HeaderText="Patient Name" DataField="Patient Name" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="50px"  HeaderStyle-Width ="100px" HeaderStyle-Wrap="true"/>
                                    <asp:BoundField HeaderText="Hospital Number (MRN)" DataField="Hospital Number (MRN)" ItemStyle-HorizontalAlign="Left"  HeaderStyle-Width ="100px" HeaderStyle-Wrap="true" />                                    
                                    <asp:BoundField HeaderText="Doctor Name" DataField="Doctor Name" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="100px" HeaderStyle-Wrap="true" />                                    
                                    <asp:BoundField HeaderText="Location ID" DataField="Location ID" HtmlEncode="false" DataFormatString="{0:dd/MMM/yyyy}"  ItemStyle-HorizontalAlign="Left" ItemStyle-Width="50px" HeaderStyle-Wrap="true" />
                   
                                    <asp:BoundField HeaderText="Test Details" DataField="Test Details" ItemStyle-HorizontalAlign="Left" HeaderStyle-Wrap="true" ItemStyle-Width="100px" ItemStyle-Wrap="true" HeaderStyle-Width="100px"  />
                                    <asp:BoundField HeaderText="Sample Type" DataField="Sample Type" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="70px" HeaderStyle-Wrap="true" />
                                    <asp:BoundField HeaderText="Barcode" DataField="Barcode" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="80px" HeaderStyle-Wrap="true" />
                                    <asp:BoundField HeaderText="Acknowledgment Status" DataField="Acknowledgment Status" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="100px" HeaderStyle-Wrap="true" HeaderStyle-Width="150px" />
                                    <asp:BoundField HeaderText="Sent Time" DataField="Sent Time" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="100px" HeaderStyle-Wrap="True" />
                                    <asp:BoundField HeaderText="Sent By" DataField="Sent By" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="100px" HeaderStyle-Wrap="True" />
                                    <asp:BoundField HeaderText="Received Time" DataField="Received Time" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="70px" HeaderStyle-Wrap="True" />
                                    <asp:BoundField HeaderText="Received By" DataField="Received By" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="70px" HeaderStyle-Wrap="True" />
                                   
                                   
                                                                                                  
                                   </Columns>
                                         <RowStyle CssClass="gridrow" />        
                <AlternatingRowStyle CssClass="gridrow" />       
                <SelectedRowStyle BackColor="LightSkyBlue" Font-Bold="True" ForeColor="White" />
                 <HeaderStyle CssClass="gridhead" />
                <HeaderStyle  />
                                </asp:GridView>
                                    </td>                                    
                                </tr>
                            </table>
       </div>
</center>
</asp:Content>
