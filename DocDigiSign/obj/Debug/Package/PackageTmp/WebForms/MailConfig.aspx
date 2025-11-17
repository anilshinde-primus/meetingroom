<%@ Page Title="" Language="C#" MasterPageFile="~/CompanySetting.Master" AutoEventWireup="true" CodeBehind="MailConfig.aspx.cs" Inherits="DocDigiSign.WebForms.MailConfig" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container-fluid">
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
        <div class="form-header">
            <h3>Config. Mail Server</h3>
        </div>
        <div class="Outer">
            <table style="margin: 0 auto; padding: 10px; border: 1px black solid;">
                <tr style="padding: 5px">
                    <td style="padding: 10px">
                        <asp:Label ID="Label1" runat="server" Text="Sender mail address"></asp:Label>
                    </td>
                    <td style="padding: 10px">
                        <asp:TextBox ID="txtFromMail" runat="server" Width="370px" Height="27px"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvFromMail" ControlToValidate="txtFromMail" runat="server" ErrorMessage="">*</asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td style="padding: 10px">
                        <asp:Label ID="Label2" runat="server" Text="Smtp Host"></asp:Label>
                    </td>
                    <td style="padding: 10px">
                        <asp:TextBox ID="txtSmtpHost" runat="server" Width="370px" Height="27px"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvSmtpHost" ControlToValidate="txtSmtpHost" runat="server" ErrorMessage="">*</asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td style="padding: 10px">
                        <asp:Label ID="Label4" runat="server" Text="Port number"></asp:Label>
                    </td>
                    <td style="padding: 10px">
                        <asp:TextBox ID="txtPort" runat="server" Width="370px" Height="27px"></asp:TextBox>
                        <%--<asp:RequiredFieldValidator ID="rfvPort" ControlToValidate="txtPort" runat="server" ErrorMessage="">*</asp:RequiredFieldValidator>--%>
                        <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server"
                            ControlToValidate="txtPort"
                            ErrorMessage="Only numeric allowed." ForeColor="Red"
                            ValidationExpression="^[0-9]*$" ValidationGroup="NumericValidate">*
                        </asp:RegularExpressionValidator>
                    </td>
                </tr>
                <tr>
                    <td style="padding: 10px">
                        <asp:Label ID="Label8" runat="server" Text="Sender Password"></asp:Label>
                    </td>
                    <td style="padding: 10px">
                        <asp:TextBox ID="txtPassword" runat="server" Width="370px" Height="27px"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvPassword" ControlToValidate="txtPassword" runat="server" ErrorMessage="">*</asp:RequiredFieldValidator>

                    </td>
                </tr>
                <tr>
                    <td style="padding: 10px"></td>
                    <td style="padding: 10px">
                        <div class="pull-right">
                            <asp:Button ID="cmdSave" runat="server" Text="Save" Width="84px" OnClick="cmdSave_Click" />
                        </div>
                    </td>
                </tr>
            </table>
        </div>
    </div>
</asp:Content>
