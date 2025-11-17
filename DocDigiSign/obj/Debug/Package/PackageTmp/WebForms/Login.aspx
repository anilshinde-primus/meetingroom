<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="DocDigiSign.WebForms.Login" %>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style>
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

        .login-form {
            width: 350px;
            margin: 0 auto;
            border: 1px solid #ddd;
            padding: 2rem;
            background: #ffffff;
        }

        .form-input {
            background: #fafafa;
            border: 1px solid #eeeeee;
            padding: 12px;
            width: 100%;
        }

        .form-group {
            margin-bottom: 1rem;
        }

        .form-button {
            background: #69d2e7;
            border: 1px solid #ddd;
            color: #ffffff;
            padding: 10px;
            width: 100%;
            text-transform: uppercase;
        }

        button:hover {
            background: #69c8e7;
        }

        .form-header {
            text-align: center;
            margin-bottom: 2rem;
        }

        .form-footer {
            text-align: center;
        }
    </style>
</head>
<body>
    <div class="wrap">
        <form id="form1" runat="server" class="login-form">
            <div id="divlogin" runat="server">
                <div class="form-header">
                    <h3>Login DigiSign</h3>
                    <p>Login to access your dashboard</p>
                </div>
                <!--Email Input-->
                <div class="form-group">
                    <asp:TextBox ID="txtUsername" runat="server" class="form-input" placeholder="emil@example.com"></asp:TextBox>
                </div>
                <!--Password Input-->
                <div class="form-group">
                    <asp:TextBox ID="txtPassword" runat="server" class="form-input" placeholder="Password" TextMode="Password"></asp:TextBox>
                </div>
                <div class="form-group">
                    <asp:Label ID="Label1" runat="server" Text="Login as Super User"></asp:Label>
                    <asp:CheckBox ID="chkLoginAsSsuer" runat="server" OnCheckedChanged="chkLoginAsSsuer_CheckedChanged" AutoPostBack="True" />
                </div>
                <div class="form-group">
                    <asp:Label ID="Label2" runat="server" Text="Select Company"></asp:Label>
                    <asp:DropDownList ID="DropDownListCompany" runat="server"></asp:DropDownList>
                </div>
                <!--Login Button-->
                <div class="form-group">
                    <asp:Button ID="cmdSubmit" class="form-button" Text="Login" runat="server" OnClick="cmdSubmit_Click" />
                </div>
                <div>
                    <asp:Label ID="lblMsg" runat="server" ForeColor="Red"></asp:Label>
                </div>
                <div class="form-footer">
                    <%--Don't have an account? <a href="#">Sign Up</a>--%>
                </div>
            </div>
            <%--******************************************************************--%>
            <div class="popup" runat="server" style="display: none" id="divPop">
                <div class="form-group">
                    <asp:TextBox ID="TextOTP" runat="server" class="form-input" placeholder="OTP" TextMode="Password"></asp:TextBox>
                </div>
                <div class="form-group">
                    <asp:Button ID="cmdVerify" class="form-button" Text="Verify" runat="server" OnClick ="cmdVerify_Click" />
                </div>
                <div>
                    <asp:Label ID="lblotp" runat="server" ForeColor="Red"></asp:Label>
                </div>
                <div class="form-footer">
                    <asp:Label ID="Label3" runat="server" ForeColor="Blue" Text="Don't recived opt?"></asp:Label>
                    <asp:LinkButton ID="Resend" runat="server" OnClick="resend_Click">Resend</asp:LinkButton>
                </div>
            </div>
            <%--******************************************************************--%>
        </form>
    </div>
    <!--/.wrap-->
</body>
</html>
