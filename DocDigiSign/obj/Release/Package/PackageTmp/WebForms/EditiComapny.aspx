<%@ Page Title="" Language="C#" MasterPageFile="~/CompanySetting.Master" AutoEventWireup="true" CodeBehind="EditiComapny.aspx.cs" Inherits="DocDigiSign.WebForms.EditiComapny" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        .buttondiv {
            margin: 20px auto;
            padding: 10px;
            display: flex;
            justify-content: space-between;
            width: 572px;
            background-color: #f8f9fa;
        }

            .buttondiv; {
                height: 65px;
            }

            .buttondiv; {
                height: 72px;
            }
    </style>
    <div class="form-header">
        <h3>Modify or Remove Company</h3>
    </div>
    <div class="Outer" style="overflow: auto;">
        


        <div style="border: 1px black solid; padding: 10px; width: 75%; height: 45%">
        <%--<div class="container" style="border: 1px black solid;">--%>
            <%--<div style="float: left; width: 24%">
                <asp:ListBox ID="lstComanyCode" runat="server" Height="280px" Width="233px" AutoPostBack="True" OnSelectedIndexChanged="lstComanyCode_SelectedIndexChanged"></asp:ListBox>
            </div>--%>
            <div style="float: right; height:350px">
                <table style="margin: 0 auto 0 0px; padding: 10px;">
                    <tr style="padding: 6px">
                        <td rowspan="6" >
                            <asp:ListBox ID="lstComanyCode" runat="server" Width="233px" AutoPostBack="True" OnSelectedIndexChanged="lstComanyCode_SelectedIndexChanged" Height="212px"></asp:ListBox>
                        </td>
                        <td style="padding: 10px">
                            <asp:Label ID="Label1" runat="server" Text="Company Code"></asp:Label>
                        </td>
                        <td style="padding: 10px">
                            <asp:TextBox ID="txtCompanyCode" runat="server" Width="370px" Height="27px" Enabled="False"></asp:TextBox>
                        </td>

                    </tr>
                    <tr>
                        <td style="padding: 10px">
                            <asp:Label ID="Label2" runat="server" Text="Company Name"></asp:Label>
                        </td>
                        <td style="padding: 10px">
                            <asp:TextBox ID="txtComanyName" runat="server" Width="370px" Height="27px"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td style="padding: 10px">
                            <asp:Label ID="Label3" runat="server" Text="Browse Certificate File"></asp:Label>
                        </td>
                        <td style="padding: 10px">
                            <asp:FileUpload ID="FileUpload1" runat="server" Width="370px" Height="27px" />
                            <br />
                            <asp:TextBox ID="txtCertificateFile" runat="server" Width="370px" Height="27px" Enabled="False"></asp:TextBox>
                        </td>

                    </tr>
                    <tr>
                        <td style="padding: 10px">
                            <asp:Label ID="Label4" runat="server" Text="Certificate Password"></asp:Label>
                        </td>

                        <td style="padding: 10px">
                            <div class="form-inline">
                                <div class="form-group">
                                    <asp:TextBox ID="txtPassword" runat="server" Width="370px" Height="27px" TextMode="Password"></asp:TextBox>
                                    <asp:CheckBox ID="ChkShowPassword" runat="server" AutoPostBack="True" OnCheckedChanged="ChkShowPassword_CheckedChanged" />
                                </div>
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td style="padding: 10px">
                            <asp:Label ID="Label5" runat="server" Text="Enable Sign Pdf"></asp:Label>
                        </td>
                        <td style="padding: 10px">
                            <asp:CheckBox ID="chkSignPdf" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td style="padding: 10px"></td>
                        <td style="padding: 10px">
                            <div class="pull-left">
                                <asp:Button ID="cmdSave" runat="server" Text="Update" Width="90px" OnClick="cmdSave_Click" />
                            </div>
                            <div class="pull-right">
                                <asp:Button ID="cmdDelete" runat="server" Text="Delete" Width="90px" OnClick="cmdDelete_Click" />
                            </div>
                        </td>

                    </tr>

                </table>

            </div>

        </div>
    </div>


</asp:Content>
