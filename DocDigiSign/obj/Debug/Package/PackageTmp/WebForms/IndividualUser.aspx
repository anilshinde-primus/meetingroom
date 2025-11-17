<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="IndividualUser.aspx.cs" Inherits="DocDigiSign.WebForms.IndividualUser" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container-fluid">
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
        <div class="form-header">
            <h3>Change my info</h3>
        </div>
        <div class="Outer">
            <table style="margin: 0 auto; padding: 10px; border: 1px black solid;"">
                <tr style="padding: 5px">
                    <td style="padding: 10px">
                        <asp:Label ID="Label1" runat="server" Text="First Name" ></asp:Label>
                    </td>
                    <td style="padding: 10px">
                        <asp:TextBox ID="FName" runat="server" Width="370px" Height="27px"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td style="padding: 10px">
                        <asp:Label ID="Label2" runat="server" Text="Last Name"></asp:Label>
                    </td>
                    <td style="padding: 10px">
                        <asp:TextBox ID="LName" runat="server" Width="370px" Height="27px"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td style="padding: 10px">
                        <asp:Label ID="Label3" runat="server" Text="Emai" ></asp:Label>
                    </td>
                    <td style="padding: 10px">
                        <asp:TextBox ID="Email" runat="server" Width="370px" Height="27px"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td style="padding: 10px">
                        <asp:Label ID="Label4" runat="server" Text="Password"></asp:Label>
                    </td>
                    <td style="padding: 10px">
                        <asp:TextBox ID="Password" runat="server" Width="370px" Height="27px" TextMode="Password"></asp:TextBox>
                        <asp:RegularExpressionValidator ID="RegularExpressionValidatorPassword" runat="server" ErrorMessage="Password" ControlToValidate="Password" ValidationExpression="^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\da-zA-Z]).{8,15}$">*</asp:RegularExpressionValidator>
                    </td>
                </tr>
                <tr>
                    <td style="padding: 10px">
                        <asp:Label ID="Label5" runat="server" Text="Designation"></asp:Label>
                    </td>
                    <td style="padding: 10px">
                        <asp:TextBox ID="txtDesignation" runat="server" Width="370px" Height="27px" ></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td style="padding: 10px"></td>
                    <td style="padding: 10px">
                        <div class="pull-right">
                        <asp:Button ID="Save" runat="server" Text="Save" OnClick="Save_Click" Height="32px" Width="86px" />
                        </div>
                    </td>
                </tr>
            </table>
        </div>
    </div>
</asp:Content>
