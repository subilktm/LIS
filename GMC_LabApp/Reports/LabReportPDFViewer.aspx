<%@ Page Language="C#" AutoEventWireup="true" CodeFile="LabReportPDFViewer.aspx.cs" Inherits="Reports_LabReportPDFViewer" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
      <title></title>
     <style type="text/css">
        .bg
        {
        	background-color:#ffffff;
            background: -moz-linear-gradient(#ffffff, #EDEDE8);
            background: -webkit-linear-gradient(#ffffff, #EDEDE8);
            background: -o-linear-gradient(#ffffff, #EDEDE8);
            background: -ms-linear-gradient(#ffffff, #EDEDE8);/*For IE10*/
            background: linear-gradient(#ffffff, #EDEDE8);
            filter: progid:DXImageTransform.Microsoft.gradient(GradientType=0,startColorstr='#ffffff', endColorstr='#EDEDE8');/*For IE7-8-9*/ 
            height: 1%;/*For IE7*/ 
        }
        .style1
        {
            width: 91px;
        }
    </style>
     <script type="text/javascript">
         function $(id) {
             return document.getElementById(id);
         }
         function showHideTree() {
             if ($('hdPnlFlag').value == '0') {
                 $('tdSidePanel').style.display = "none";
                 $('hdPnlVis').value = '0';
                 $('hdPnlFlag').value = '1';
             }
             else {
                 $('tdSidePanel').style.display = "";
                 $('hdPnlVis').value = '1';
                 $('hdPnlFlag').value = '0';
             }
         }
         function CallPrint(divID) {
            
             document.getElementById("iFramePdf").contentWindow.print();
         }
    </script>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <div style=" margin-left:50px; margin-right:50px">
    <table id="tblMain" style="width:100%; height:100%; border:thin solid black">
    <tr>
    <td>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
    <table style="width:100%;height:100%; background-color:Silver">
    <tr>

          <td id="tdSidePanel" runat="server" class="bg" style="width:300px; border:thin solid gray" align="center" valign="top">

    <table style="width:100%">
    <tr><td>
     <div  id="dvNodes" style="overflow:hidden;background-color:transparent; vertical-align:top; height:700px; overflow:auto" align="left">
          <asp:TreeView ID="tvFiles" runat="server"     onselectednodechanged="tvFiles_SelectedNodeChanged"
              NodeWrap="true">
              <NodeStyle Font-Bold="True" NodeSpacing="1px"  />
              <SelectedNodeStyle ForeColor="#669900" />
            </asp:TreeView>
   
    </div>
    </td></tr>
    </table>
    </td>

     
  
    <td style="width:5px; background-color:White" onclick="showHideTree();">
    <img style="" src="images/slide.png" alt="" />
    </td>
    <td style="vertical-align:top;  border:thin solid gray">
    <table style="width:100%">
    <tr><td align="center">
        <asp:Panel ID="pnlTools" runat="server">
         <table style=" vertical-align:top">
    <tr>
    <td>
     <asp:Label ID="PageLabel" runat="server" Text=""></asp:Label>&nbsp;&nbsp;&nbsp;
    </td>
    <td><asp:ImageButton id="btnPrev" runat="server" ImageUrl="images/Previous_24x24.png" ToolTip="Previous Page" onclick="btnPrev_Click"/></td>
     <td><asp:ImageButton ID="btnNext" runat="server" ImageUrl="images/Next_24x24.png" ToolTip="Next Page" onclick="btnNext_Click"/></td>
      <td>
          <asp:Label ID="GoToLabel" runat="server" Text="Go to page"></asp:Label>
      </td>
       <td> 
           <asp:TextBox ID="txtPageNo" runat="server" MaxLength="2" Width="60px" AutoPostBack="True" onkeypress="return allowNumbers(event);" ontextchanged="txtPageNo_TextChanged"></asp:TextBox>
        </td>
       <td>
       <asp:DropDownList ID="ddlSize" runat="server" onselectedindexchanged="ddlSize_SelectedIndexChanged" AutoPostBack="true">
       <asp:ListItem Text="25%" Value="25"></asp:ListItem>
       <asp:ListItem Text="50%" Value="50"></asp:ListItem>
       <asp:ListItem Text="75%" Value="75"></asp:ListItem>
       <asp:ListItem Text="100%" Value="100"></asp:ListItem>
       <asp:ListItem Text="125%" Value="125"></asp:ListItem>
       <asp:ListItem Text="150%" Value="150"></asp:ListItem>
       <asp:ListItem Text="175%" Value="175"></asp:ListItem>
       <asp:ListItem Text="200%" Value="200"></asp:ListItem>
       </asp:DropDownList>
       </td>
       <td><asp:ImageButton ID="btnZoomOut" runat="server" ImageUrl="images/Zoom Out_24x24.png" ToolTip="Zoom Out" onclick="btnZoomOut_Click"/></td>
       <td><asp:ImageButton ID="btnZoomIn" runat="server" ImageUrl="images/Zoom In_24x24.png" ToolTip="Zoom In" onclick="btnZoomIn_Click"/></td>
       <td><asp:ImageButton ID="btnRotateLeft" runat="server" ImageUrl="images/Undo_24x24.png" ToolTip="Rotate counter-clockwise"   Visible="false" /></td>
       <td><asp:ImageButton ID="btnRotateRight" runat="server" ImageUrl="images/Redo_24x24.png" ToolTip="Rotate clockwise"  Visible="false"/></td>
       <td><asp:ImageButton ID="btnFitToScreen" runat="server" ImageUrl="images/FitToScreen.png" ToolTip="Fit to Window" onclick="btnFitToScreen_Click" Visible="false"/></td>
       <td><asp:ImageButton ID="btnFitToWidth" runat="server" ImageUrl="images/FitToWidth.png" ToolTip="Fit to Width" onclick="btnFitToWidth_Click"  /></td>
        <td><asp:ImageButton ID="ImagePrint" runat="server" ImageUrl="images/FitToWidth.png" ToolTip="Print"  OnClientClick="CallPrint('iFramePdf')" /></td>
         <td><asp:ImageButton ID="ImageFullPrint" runat="server" 
                 ImageUrl="images/FullReport.png" ToolTip="Full Print" 
                 onclick="ImageFullPrint_Click"   /></td>
    </tr></table>

        </asp:Panel>
    </td></tr>
    <tr><td style="width:100%" align="left" valign="top">
         <div id="dvPdf" runat="server" style="height:700px; width:98%; cursor:none; background-color:white; margin-right:1%; margin-left:1%;">
         </div>
          <asp:HiddenField ID="hdFilePath" runat="server" />
         <asp:HiddenField ID="hdTempFilePath" runat="server" />
         <asp:HiddenField ID="hdZoomLevel" runat="server" />
          <asp:HiddenField ID="hdTotalPage" runat="server" />
           <asp:HiddenField ID="hdCurrentPage" runat="server" />
           <asp:HiddenField ID="hdKeyCode" runat="server" />
          <asp:HiddenField ID="hdPnlVis" runat="server" Value="1" />
           <asp:HiddenField ID="hdPnlFlag" runat="server" Value="1" />
     </td></tr>
    </table>
    </td>
    </tr>
    </table>
    </ContentTemplate>
    </asp:UpdatePanel>
    </td>
    </tr>
    </table>
    </div>
    </div>
    </form>
</body>
</html>
