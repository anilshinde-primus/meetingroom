<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CompanyDetails.aspx.cs" Inherits="DocDigiSign.WebForms.CompanyDetails" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
        * {
            margin: 0;
            padding: 0;
            box-sizing: border-box;
        }

        html {
            height: 100%;
        }

        body {
            font-family: 'Segoe UI', sans-serif;
            font-size: 1rem;
            line-height: 1.6;
            height: 100%;
        }

        .wrap {
            width: 100%;
            height: 100%;
            display: flex;
            justify-content: center;
            align-items: center;
            background: #fafafa;
        }

        .Reg-form {
            width: 54%;
            margin: 0 auto;
            border: 1px solid #ddd;
            background: #ffffff;
            height: 75%;
        }

        .form-group {
            margin-bottom: 1rem;
        }

        .form-header {
            text-align: center;
            margin-bottom: 2rem;
        }

        .center_div {
            margin: 0 auto;
            width: 80%;
        }

        .auto-style1 {
            padding: 5px;
        }

        .buttondiv {
            margin: 0 auto;
            padding: 10px;
            display: flex;
            justify-content: space-between;
            width: 572px;
            background-color: #f8f9fa;
        }

        .button {
            background: #69d2e7;
            border: 1px solid #ddd;
            color: #ffffff;
            padding: 10px;
            width: 100%;
            text-transform: uppercase;
        }
    </style>
    <link href="../AppCss/StyleSheetSetting.css" rel="stylesheet" />

</head>
<body>
    <div class="wrap">
        <form id="form1" runat="server" class="Reg-form">
            <div>
                <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
                <div class="form-header">
                    <h3>Register Company</h3>
                </div>
                <div class="center_div">
                    <table style="margin: 0 auto; background-color: #f8f9fa; padding: 10px">
                        <tr>
                            <td>
                                <asp:Label ID="Label1" runat="server" Text="Company Code"></asp:Label>
                            </td>
                            <td class="auto-style1">
                                <asp:TextBox ID="txtCCode" runat="server" Width="370px" Height="27px"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvCCode" ControlToValidate="txtCCode" runat="server" ErrorMessage="">*</asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label2" runat="server" Text="Company Name"></asp:Label>
                            </td>
                            <td class="auto-style1">
                                <asp:TextBox ID="txtCName" runat="server" Width="367px" Height="27px"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvCName" ControlToValidate="txtCName" runat="server" ErrorMessage="">*</asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label3" runat="server" Text="Browse Certificate File"></asp:Label>
                            </td>
                            <td class="auto-style1">
                                <asp:FileUpload ID="FileUploadCertificate" runat="server" Width="370px" />
                                <asp:RequiredFieldValidator ID="rfvCertificate" ControlToValidate="FileUploadCertificate" runat="server" ErrorMessage="">*</asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label4" runat="server" Text="Certificate Password"></asp:Label>
                            </td>
                            <td class="auto-style1">
                                <asp:TextBox ID="txtCPassword" runat="server" Width="370px" Height="27px"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvCPassword" ControlToValidate="txtCPassword" runat="server" ErrorMessage="">*</asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label5" runat="server" Text="Admin SAP User ID"></asp:Label>
                            </td>
                            <td class="auto-style1">
                                <asp:TextBox ID="txtSapUser" runat="server" Width="370px" Height="27px"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvSapUser" ControlToValidate="txtAFname" runat="server" ErrorMessage="">*</asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label8" runat="server" Text="Admin First Name"></asp:Label>
                            </td>
                            <td class="auto-style1">
                                <asp:TextBox ID="txtAFname" runat="server" Width="370px" Height="27px"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvAFname" ControlToValidate="txtAFname" runat="server" ErrorMessage="">*</asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label9" runat="server" Text="Admin Last Name"></asp:Label>
                            </td>
                            <td class="auto-style1">
                                <asp:TextBox ID="txtALname" runat="server" Width="370px" Height="27px"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvALname" ControlToValidate="txtALname" runat="server" ErrorMessage="">*</asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label6" runat="server" Text="Admin email"></asp:Label>
                            </td>
                            <td class="auto-style1">
                                <asp:TextBox ID="txtAdminemail" runat="server" Width="370px" Height="27px"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvtxtAdminEmail" ControlToValidate="txtAdminemail" runat="server" ErrorMessage="">*</asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label7" runat="server" Text="Admin Password"></asp:Label>
                            </td>
                            <td class="auto-style1">
                                <asp:TextBox ID="txtAdminPass" runat="server" Width="370px" Height="27px"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvtxtAdminPass" ControlToValidate="txtAdminPass" runat="server" ErrorMessage="">*</asp:RequiredFieldValidator>
                            </td>
                        </tr>
                    </table>
                </div>
                <div class="buttondiv">
                    <asp:Button ID="cmdRegister" class="button" runat="server" Text="Register" OnClick="cmdRegister_Click" Width="90px" />
                    <asp:Button ID="cmdLogout" class="button" runat="server" Text="Log out" OnClick="cmdLogout_Click" Width="90px" />
                </div>
            </div>
        </form>
    </div>
</body>
</html>
