<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">

<head runat="server">
    <title></title>
    <style type="text/css">
        body {
            font-family: 'Segoe UI', sans-serif;
            ;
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
            width: 50%;
            margin: 0 auto;
            border: 1px solid #ddd;
            padding: 2rem;
            background: #ffffff;
        }
    </style>
    <link href="../AppCss/StyleSheetSetting.css" rel="stylesheet" />
    <link href="../Bootstrap/css/bootstrap.min.css" rel="stylesheet" />

</head>

<body>
    <div class="wrap">
        <form id="form1" runat="server" class="Reg-form">
            <div style="font-size: small">
                <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
                <div>
                    <h4>Register Company</h4>
                </div>
                <div class="row">
                    <div class="col-md-6">

                        <asp:Label ID="Label1" runat="server" Text="Company Code"></asp:Label>
                        <asp:TextBox ID="txtCCode" runat="server" Width="214px"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvCCode" ControlToValidate="txtCCode" runat="server"
                            ErrorMessage="">*</asp:RequiredFieldValidator>
                    </div>

                    <div class="col-md-6">

                        <asp:Label ID="Label2" runat="server" Text="Company Name"></asp:Label>

                        <asp:TextBox ID="txtCName" runat="server" Width="211px"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvCName" ControlToValidate="txtCName" runat="server"
                            ErrorMessage="">*</asp:RequiredFieldValidator>

                    </div>

                </div>

                <div class="row">
                    <div class="col-md-6">

                        <asp:Label ID="Label3" runat="server" Text="Browse Certificate File"></asp:Label>


                        <asp:FileUpload ID="FileUploadCertificate" runat="server" Width="326px" />
                        <asp:RequiredFieldValidator ID="rfvCertificate" ControlToValidate="FileUploadCertificate"
                            runat="server" ErrorMessage="">*</asp:RequiredFieldValidator>

                    </div>

                    <div class="col-md-6">

                        <asp:Label ID="Label4" runat="server" Text="Certificate Password"></asp:Label>


                        <asp:TextBox ID="txtCPassword" runat="server" Width="207px"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvCPassword" ControlToValidate="txtCPassword" runat="server"
                            ErrorMessage="">*</asp:RequiredFieldValidator>

                    </div>
                </div>

                <div class="row">
                    <div class="col-md-6">

                        <asp:Label ID="Label5" runat="server" Text="Browse Google Drive Credentials"></asp:Label>


                        <asp:FileUpload ID="FileUploadGoogle" runat="server" Width="327px" />
                        <asp:RequiredFieldValidator ID="rfvGoogleDrive" ControlToValidate="FileUploadGoogle"
                            runat="server" ErrorMessage="">*</asp:RequiredFieldValidator>

                    </div>

                    <div class="col-md-6">

                        <asp:Label ID="Label8" runat="server" Text="Admin First Name"></asp:Label>


                        <asp:TextBox ID="txtAFname" runat="server" Width="207px"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvAFname" ControlToValidate="txtAFname" runat="server"
                            ErrorMessage="">*</asp:RequiredFieldValidator>


                    </div>
                </div>


                <div class="row">
                    <div class="col-md-6">

                        <asp:Label ID="Label9" runat="server" Text="Admin Last Name"></asp:Label>


                        <asp:TextBox ID="txtALname" runat="server" Width="207px"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvALname" ControlToValidate="txtALname" runat="server"
                            ErrorMessage="">*</asp:RequiredFieldValidator>

                    </div>

                    <div class="col-md-6">

                        <asp:Label ID="Label6" runat="server" Text="Admin email"></asp:Label>


                        <asp:TextBox ID="txtAdminemail" runat="server" Width="208px"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvtxtAdminEmail" ControlToValidate="txtAdminemail"
                            runat="server" ErrorMessage="">*</asp:RequiredFieldValidator>

                    </div>
                </div>

                <div class="row">
                    <div class="col-md-6">

                        <asp:Label ID="Label7" runat="server" Text="Admin Password"></asp:Label>


                        <asp:TextBox ID="txtAdminPass" runat="server" Width="207px"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvtxtAdminPass" ControlToValidate="txtAdminPass" runat="server"
                            ErrorMessage="">*</asp:RequiredFieldValidator>

                    </div>
                </div>

                <div class="row">
                    <div class="col-md-3">
                        <asp:Button ID="cmdRegister" runat="server" Text="Register" />
                    </div>

                    <div class="col-md-3">
                        <asp:Button ID="cmdLogout" runat="server" Text="Log out"  />
                    </div>
                </div>

            </div>
            <div>
            </div>
    </form>
    </div>
</body>

</html>
