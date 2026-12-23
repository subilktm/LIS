<%@ Page Language="C#" AutoEventWireup="true"  MasterPageFile="~/MasterPage.master"  CodeFile="ServiceScreen.aspx.cs" Inherits="ServiceScreen" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="head"
    runat="server">

    <style>

        .customText {
            font-family: Verdana, Arial, Helvetica, sans-serif;
            font-size: 13px;
            font-weight: bold;
            color: #333333;
        }

        .selected-row {
    background-color: lightskyblue !important;
}

        select,
        input[type=text] {
            padding: 5px;
            border-radius: 4px;
            border: 1px solid #ccc;
            width: 200px;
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
            padding: 5px 6px;
            line-height: 1.2;
            height: 25px;
            background: #f2f2f2;
            box-shadow: none;
            background-image: none;
        }

        .gridrow td {
            word-wrap: break-word;
            word-break: break-word;
            white-space: normal;
        }

        .buttonstyle:hover {
            background-color: #2980b9;
        }

        .loader-overlay {
            position: fixed;
            top: 0;
            left: 0;
            width: 100%;
            height: 100%;
            background: rgba(0,0,0,0.4);
            z-index: 9999;
        }

        .loader-box {
            position: absolute;
            top: 50%;
            left: 50%;
            transform: translate(-50%, -50%);
            background: white;
            padding: 20px;
            border-radius: 10px;
            text-align: center;
        }

    </style>

    <script type="text/javascript">

        function validateSearch() {

            var serviceId = document.getElementById('<%= txtServiceId.ClientID %>');
            var serviceName = document.getElementById('<%= txtServiceName.ClientID %>');

            if (serviceId.value.trim() === "" &&
                serviceName.value.trim() === "") {

                alert("Please enter Service ID or Service Name.");
                return false;
            }

            return true;
        }

    </script>

</asp:Content>


<asp:Content ID="Content2"
    ContentPlaceHolderID="ContentPlaceHolder1"
    runat="server">

    <div class="header-wrapper">

        <div class="heading lifted">

            <h2 style="
                font-weight: bold;
                font-family: 'Times New Roman';
                text-align: center;">

                Sample Update

            </h2>

        </div>

    </div>


    <div style="width:95%; margin:auto;">

        <asp:ScriptManager
            ID="ScriptManager1"
            runat="server">
        </asp:ScriptManager>


        <asp:UpdatePanel
            ID="updPanel"
            runat="server">

            <ContentTemplate>


           

                <div style="margin-bottom:20px;">

                    <table>

                        <tr>

                            <td class="customText">
                                Service ID:
                            </td>

                            <td>

                                <asp:TextBox
                                    ID="txtServiceId"
                                    runat="server"
                                    Width="180px"
                                    oninput="this.value=this.value.replace(/[^0-9]/g,'');">
                                </asp:TextBox>

                            </td>


                            <td style="width:30px;">
                            </td>


                            <td class="customText">
                                Service Name:
                            </td>

                            <td>

                                <asp:TextBox
                                    ID="txtServiceName"
                                    runat="server"
                                    Width="250px">
                                </asp:TextBox>

                            </td>


                            <td style="width:20px;">
                            </td>


                            <td>

                                <asp:Button
                                    ID="btnFilter"
                                    runat="server"
                                    Text="Search"
                                    CssClass="btn"
                                    Width="83px"
                                    OnClientClick="return validateSearch();"
                                    OnClick="btnFilter_Click" />

                                &nbsp;&nbsp;

                                <asp:Button
                                    ID="btnReset"
                                    runat="server"
                                    Text="Reset"
                                    CssClass="btn"
                                    Width="83px"
                                    OnClick="btnClear_Click" />

                            </td>

                        </tr>

                    </table>

                </div>




                <div>

                    <asp:GridView
                        ID="gvData"
                        runat="server"
                        BorderStyle="Solid"
                        BorderWidth="0px"
                        CellPadding="3"
                        Width="100%"
                        AutoGenerateColumns="false"
                        AllowPaging="true"
                        PageSize="20"
                        DataKeyNames="ServiceId,ServiceName,SampleType"
                        OnPageIndexChanging="gvData_PageIndexChanging"
                        EmptyDataText="No records found"
                        EmptyDataRowStyle-HorizontalAlign="Center"
                        EmptyDataRowStyle-ForeColor="Red"
                        EmptyDataRowStyle-Font-Bold="true"
                        Style="
                            font-family: Verdana, Arial, Helvetica, sans-serif;
                            font-size: 13px;">

                        <Columns>

                            <asp:TemplateField HeaderText="Sl.No.">

                                <ItemTemplate>

                                    <%# Container.DataItemIndex + 1 %>

                                </ItemTemplate>

                                <HeaderStyle Width="50px" />

                            </asp:TemplateField>


                            <asp:BoundField
                                DataField="ServiceId"
                                HeaderText="Service ID"
                                HeaderStyle-Wrap="false" />


                            <asp:BoundField
                                DataField="ServiceName"
                                HeaderText="Service Name"
                                HeaderStyle-Wrap="true" />


                             <asp:BoundField
                                DataField="SampleType"
                                HeaderText="SampleType"
                                HeaderStyle-Wrap="false" />

                            <asp:TemplateField HeaderText="Action">

    <ItemTemplate>

        <asp:LinkButton
            ID="lnkSelect"
            runat="server"
            Text="Select"
            CommandArgument='<%# Eval("ServiceId") %>'
            OnClick="lnkSelect_Click" />

    </ItemTemplate>

</asp:TemplateField>
                

                        </Columns>


                        <RowStyle CssClass="gridrow" />        
                <AlternatingRowStyle CssClass="gridrow" />       
                <SelectedRowStyle BackColor="LightSkyBlue" Font-Bold="True" ForeColor="White" />
                 <HeaderStyle CssClass="gridhead" Width="45px"  />

                    </asp:GridView>

                    <asp:Panel ID="pnlUpdate" runat="server" Visible="false">

    <asp:HiddenField ID="hfServiceId" runat="server" />

    <div style="margin-top:20px;">

        <table>

            <tr>

                <td class="customText">
                    Service ID:
                </td>

                <td>

                    <asp:Label
                        ID="lblServiceId"
                        runat="server">
                    </asp:Label>

                </td>

            </tr>

            <tr>

                <td class="customText">
                    Service Name:
                </td>

                <td>

                    <asp:Label
                        ID="lblServiceName"
                        runat="server">
                    </asp:Label>

                </td>

            </tr>

            <tr>

                <td class="customText">
                    Sample Type:
                </td>

                <td>

                    <asp:TextBox
                        ID="txtSampleType"
                        runat="server"
                        Width="250px"
                        MaxLength="200">
                    </asp:TextBox>

                </td>

            </tr>

            <tr>

                <td></td>

                <td style="padding-top:10px;">

                    <asp:Button
                        ID="btnUpdate"
                        runat="server"
                        Text="Update"
                        CssClass="btn"
                        Width="83px"
                        OnClick="btnUpdate_Click" />

                    &nbsp;&nbsp;

                    <asp:Button
                        ID="btnCancelUpdate"
                        runat="server"
                        Text="Cancel"
                        CssClass="btn"
                        Width="83px"
                        OnClick="btnCancelUpdate_Click" />

                </td>

            </tr>

        </table>

    </div>

</asp:Panel>

                </div>


            </ContentTemplate>

        </asp:UpdatePanel>


        <asp:UpdateProgress
            ID="UpdateProgress1"
            runat="server"
            AssociatedUpdatePanelID="updPanel">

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