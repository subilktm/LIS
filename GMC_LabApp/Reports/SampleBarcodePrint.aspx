<%@ Page Language="C#" AutoEventWireup="true" CodeFile="SampleBarcodePrint.aspx.cs" Inherits="Reports_SampleBarcodePrint" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
     
    <script src="../Scripts/jquery-1.11.1.min.js" type="text/javascript"></script>
    <script type="text/javascript">

        function Reprint() {

            setTimeout(200);
           // $.delay(800);
            var printContent = document.getElementById('BarcodePrint');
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
           // window.parent.close();
        }
        $(document).ready(function () {
            setTimeout(20);
            window.print();
            window.close();
            // Reprint();
            //var printContent = document.getElementById('BarcodePrint');
            // printContent.print();
        });
      </script>
</head>
<body  >
    <form id="form1" runat="server">



     <div id="BarcodePrint" style="padding-left: 0px;">
                            <asp:Label ID="lblHospNo"  style="display:block !important;" runat="server"  Font-Size="7" Height="3px"
                                Text=""></asp:Label>
                            <br />
                            <asp:Label ID="lblMobNo" style="display:block !important;" runat="server"  Font-Size="7" Height="3px"
                                Text=""></asp:Label>
                            <br />
                             <asp:Image id="myBarCode"     runat="server"></asp:Image>
                                            
                                
                                </div>
                  

    <%--<asp:HiddenField ID="hdnrowcount" Value="1" runat="server" />
    <div id="DvPrint" style="width:40%;" >
    <asp:DataList ID="dlBarcode" runat="server">
                        <ItemTemplate>
<div id="BarcodePrint" style="padding-left:5px;  width:100%;height:92px; ">
<asp:Label ID="lblPatData"   runat="server"  CssClass="largetext"  Font-Size="10px"
                                            Text='<%#DataBinder.Eval(Container.DataItem, "PatName") +"-" +DataBinder.Eval(Container.DataItem, "Gender") +"-"+ DataBinder.Eval(Container.DataItem, "PatAge")
                                            
                                            +"-"+ DataBinder.Eval(Container.DataItem, "ReqBarcode")  %>'></asp:Label> <br />
                                              <asp:Label ID="lblAppDate"   runat="server"  CssClass="largetext"  Font-Size="10px"
                                            Text='<%# DataBinder.Eval(Container.DataItem, "AppDate") %>'></asp:Label> <br />
                            <asp:Label ID="Label1"   runat="server"  CssClass="largetext"  Font-Size="10px"
                                            Text='<%#DataBinder.Eval(Container.DataItem, "SampleType") %>'></asp:Label> <br />
                                            <asp:Label ID="lblBarcode" Font-Names="IDAutomationHC39M"  runat="server" CssClass="largetext1"  
                                            Text='<%#DataBinder.Eval(Container.DataItem, "barcode") %>'></asp:Label>
                                           
                                            
                                            
       </div>
                          
                        </ItemTemplate>
                    </asp:DataList>
        
    </div>--%>

    </form>
</body>
</html>
