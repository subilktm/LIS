<%@ Page Language="C#" AutoEventWireup="true" CodeFile="BarcodeServices.aspx.cs" Inherits="Reports_BarcodeServices" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="X-UA-Compatible" content="IE=EmulateIE7" />
    <link href="../Style/MyStyle.css" rel="stylesheet" type="text/css" />
    <link href="../Style/lab_master.css" rel="stylesheet" type="text/css" />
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
               var posLeft = scrobj.offsetLeft - 400;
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
               var url = "BarcodeServices.aspx?ajaxfn=1&lid=" + lid + "&PType=" + ptype.value + "&Vid=" + visitid.value + "&subid=" + subid.value + "&un=" + d.getMilliseconds();
               doAjax(url, 'showServices');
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
    <center>
        <table width="100%">
        <tr><td>&nbsp;</td></tr>
        <tr>
             <td style="font-weight:bold; " align="center">
                HOD VERIFICATION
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
             <asp:HiddenField ID="hdRequestId" Value='<%#Eval("lid") %>'  runat="server" />
                <asp:HiddenField ID="hdServiceCode" Value='<%#Eval("serviceid") %>'  runat="server" />
                <asp:HiddenField ID="hdSubDeptId" Value='<%#Eval("subdeptid") %>'  runat="server" />
                <asp:HiddenField ID="hdGroupId" Value='<%#Eval("groupid") %>'  runat="server" />
                 <asp:HiddenField ID="hdVerified" Value='<%#Eval("Verified") %>'  runat="server" />
            </td></tr></table>
            </ItemTemplate>
            </asp:TemplateField>
         
        </Columns>
        <HeaderStyle Height="25px" />
       </asp:GridView>

            </div>
            </td>
        </tr>
        <tr>
            
            <td align="center">
                &nbsp;
                </td>
        </tr>
        </table>
    </center>
    </div>
    <div id="dvPopup" style="position:absolute; left:0; top:0;height:auto;width:400px;z-index:1000; display:none; background-color:#EFF2A4" align="left">
    </div>
    <asp:HiddenField ID="hdLocation" runat="server" />
    <asp:HiddenField ID="hdVisitNo" runat="server" />
    <asp:HiddenField ID="hdPType" runat="server" />
    <asp:HiddenField ID="hdUserId" runat="server" />
    </form>
</body>
</html>
