<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ReportReprintServices.aspx.cs" Inherits="Reports_ReportReprintServices" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="X-UA-Compatible" content="IE=EmulateIE7" />
    <link href="../Style/MyStyle.css" rel="stylesheet" type="text/css" />
    <link href="../Style/lab_master.css" rel="stylesheet" type="text/css" />
        <link href="~/style/style.css" rel="stylesheet" type="text/css" />
    <link href="~/images/favicon.png" rel="shortcut icon" type="image/x-icon" />
    <script type="text/javascript" src="../Scripts/Ajax.js"></script>
    <title>Thumbay Lab</title>
   <script type="text/javascript">
       function verify() {
           return confirm('Do You want to verify this service?');
       }
       var parentId;
       function showServices(xmlhttp, id) {
           if (xmlhttp) {
               var obj = null;
               obj = document.getElementById("dvPopup");
               obj.innerHTML = "";
               obj.innerHTML = xmlhttp.responseText;
               var scrobj = document.getElementById(parentId);
               var parent = scrobj.offsetParent;
               var posTop = scrobj.offsetTop + scrobj.offsetHeight;
               var posLeft = scrobj.offsetLeft - 500;
               while (parent != null) {
                   posTop += parent.offsetTop;
                   posLeft += parent.offsetLeft;
                   parent = parent.offsetParent;
               }
               obj.style.top = posTop;
               obj.style.left = posLeft;
               obj.style.display = "";
           }
           else {
               parentId = id;
               var subid = document.getElementById(id.replace('lnkDetails', 'hdSubDeptId'));
               var ptype = document.getElementById('<%= hdPType.ClientID %>');
               var lid = document.getElementById(id.replace('lnkDetails', 'hdRequestId')).value;
               var visitid = document.getElementById('<%= hdVisitNo.ClientID %>');
               var d = new Date();
               var url = "ReportReprintServices.aspx?ajaxfn=1&lid=" + lid + "&PType=" + ptype.value + "&Vid=" + visitid.value + "&subid=" + subid.value + "&un=" + d.getMilliseconds();
               doAjax(url, 'showServices');
           }
       }
       function print(id) {
           var grp = document.getElementById(id.replace('lnkPrint', 'hdGroupId')).value;
           var ver = document.getElementById(id.replace('lnkPrint', 'hdVerified')).value;
           var subdept = document.getElementById(id.replace('lnkPrint', 'hdSubDeptId')).value;
           var serv = document.getElementById(id.replace('lnkPrint', 'hdServiceCode')).value;
           var ptype = document.getElementById('<%= hdPType.ClientID %>').value;
           var vid = document.getElementById('<%= hdVisitNo.ClientID %>').value;
           var uid =  document.getElementById('<%= hdUserId.ClientID %>').value;
           var lid = document.getElementById(id.replace('lnkPrint', 'hdRequestId')).value;

           if (grp == 0) {
               window.open("../Reports/DescriptiveResultPrint.aspx?lid=" + lid + "&ver=" + ver + "&Vid=" + vid + "&PType=" + ptype + "&isprint=1" + "&subid=" + subdept + "&uid=" + uid, "report");
           }
           else if (grp == 2) {
               window.open("../Reports/NonDescriptiveResultPrint.aspx?lid=" + lid + "&ver=" + ver + "&Vid=" + vid + "&PType=" + ptype + "&isprint=1" + "&subid=" + subdept + "&servid=" + serv + "&uid=" + uid, "report");
           }
           else if (grp == 4) {
               window.open("../Reports/CultureResultPrint.aspx?lid=" + lid + "&ver=" + ver + "&Vid=" + vid + "&PType=" + ptype + "&isprint=1" + "&subid=" + subdept + "&servid=" + serv + "&uid=" + uid, "report");
           }
           else if (grp == 5) {

           if(subdept==28)
               window.open("../Reports/HistopathologyReportPrint.aspx?lid=" + lid + "&ver=" + ver + "&Vid=" + vid + "&PType=" + ptype + "&isprint=1" + "&subid=" + subdept + "&servid=" + serv + "&uid=" + uid, "report");
           if(subdept==55)
               window.open("../Reports/CytopathologyReportPrint.aspx?lid=" + lid + "&ver=" + ver + "&Vid=" + vid + "&PType=" + ptype + "&isprint=1" + "&subid=" + subdept + "&servid=" + serv + "&uid=" + uid, "report");
       
           }
           
       }
      
       function hidepopup() {
           var obj = document.getElementById("dvPopup");
           obj.style.display = 'none';
       }
   </script>
</head>
<body>
    <form id="form1" runat="server">
    <div class="text">
    <table style="width:100%">
        <tr><td>&nbsp;</td></tr>
        <tr>
             <td style="font-weight:bold; " align="center">
               PRINT REPORT
            </td>
        </tr>
        <tr><td class="msg" align="center"><asp:Label ID="lblMessage" runat="server"></asp:Label></td></tr>
        <tr>
            <td align="center">
             <table style="text-align:left; width:90%; border:1px solid gray;">
            <tr><td style="width:22.5%"><b>Patient Name</b></td><td style="width:22.5%"><b>
             <asp:Label ID="lblVisitNoHeader" runat="server" Text="Visit No"></asp:Label>
            </b></td><td style="width:22.5%"><b>Doctor</b></td><td style="width:22.5%"><b>
            <asp:Label ID="lblVisitDateHeader" runat="server" Text="Visit Date"></asp:Label></b></td></tr>
            <tr><td><asp:Label ID="lblpname" runat="server"></asp:Label></td>
            <td><asp:Label ID="lblvisitid" runat="server"></asp:Label></td>
            <td><asp:Label ID="lbldoctor" runat="server"></asp:Label></td>
            <td> <asp:Label ID="lblvisitdate" runat="server"></asp:Label></td></tr>
            <tr><td><b>Hospital No</b></td><td><b>Lab Id</b></td><td><b>Company</b></td><td></td></tr>
            <tr><td><asp:Label ID="lblHospitalNo" runat="server"></asp:Label></td>
            <td> <asp:Label ID="lblRequestNo" runat="server"></asp:Label></td>
            <td><asp:Label ID="lblcompany" runat="server"></asp:Label></td>
            <td></td></tr>
            </table>
            </td>
        </tr>
            <tr>
            <td align="center">
            <div>
             
            <asp:GridView ID="gvApproved" runat="server" AutoGenerateColumns="False" Width="90%" 
                    onrowdatabound="gvApproved_RowDataBound">
            <Columns>
            <asp:BoundField DataField="lid" HeaderText="Lab Id" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="100px" />
            <asp:BoundField DataField="subdeptname" HeaderText="Sub Department" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="350px" />
            <asp:TemplateField HeaderText="Service Name">
            <ItemTemplate>
            <table style="width:100%"><tr>
            <td style="text-align:left"> <asp:Label ID="lblServiceName" runat="server" Text='<%# Eval("servicename") %>'></asp:Label></td>
            <td style="text-align:right">
            <asp:LinkButton ID="lnkDetails" runat="server" onmouseover="showServices(null,this.id);" onmouseout="hidepopup();" OnClientClick="return false;"></asp:LinkButton>
            </td></tr></table>
            </ItemTemplate>
            </asp:TemplateField>
           <asp:TemplateField ItemStyle-Width="50px">
            <ItemTemplate>
             <asp:HiddenField ID="hdRequestId" Value='<%#Eval("lid") %>'  runat="server" />
                <asp:HiddenField ID="hdServiceCode" Value='<%#Eval("serviceid") %>'  runat="server" />
                <asp:HiddenField ID="hdSubDeptId" Value='<%#Eval("subdeptid") %>'  runat="server" />
                <asp:HiddenField ID="hdGroupId" Value='<%#Eval("groupid") %>'  runat="server" />
                 <asp:HiddenField ID="hdVerified" Value='<%#Eval("Verified") %>'  runat="server" />
                 <asp:LinkButton ID="lnkPrint" runat="server" OnClientClick="print(this.id);return false;">Print</asp:LinkButton>
            </ItemTemplate>
            </asp:TemplateField>
        </Columns>
        <HeaderStyle Height="25px" />
       </asp:GridView>
       <br />
       <br />
       <br />
            </div>
            </td>
        </tr>
        <tr>
            
            <td align="center">
                &nbsp;
                </td>
        </tr>
        </table>
    </div>
   <div id="dvPopup" style=" border:2px solid black; font-family:Arial; font-size:small; position:absolute; padding:10px 5px 10px 5px;  left:0; top:0;width:500px;z-index:1000; display:none; background-color:#EFF2A4; text-align:left; vertical-align:middle">
 </div>
    <asp:HiddenField ID="hdLocation" runat="server" />
    <asp:HiddenField ID="hdVisitNo" runat="server" />
    <asp:HiddenField ID="hdPType" runat="server" />
    <asp:HiddenField ID="hdUserId" runat="server" />
    </form>
  
</body>

</html>
