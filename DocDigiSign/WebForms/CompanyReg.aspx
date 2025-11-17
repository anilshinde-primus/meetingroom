<%@ Page Title="" Language="C#" MasterPageFile="~/CompanySetting.Master" AutoEventWireup="true" CodeBehind="CompanyReg.aspx.cs" Inherits="DocDigiSign.WebForms.WebForm3" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
     <div class="container-fluid">
                <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
                <div class="form-header">
                    <h3>Register Company</h3>
                </div>
                <div class="Outer">
                    <table style="margin: 0 auto; padding: 10px;border:1px black solid;">
                        <tr style ="padding:5px">
                            <td style ="padding:10px">
                                <asp:Label ID="Label1" runat="server" Text="Company Code"></asp:Label>
                            </td>
                            <td style ="padding:10px" >
                                <asp:TextBox ID="txtCCode" runat="server" Width="370px" Height="27px"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvCCode" ControlToValidate="txtCCode" runat="server" ErrorMessage="">*</asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td style ="padding:10px">
                                <asp:Label ID="Label2" runat="server" Text="Company Name"></asp:Label>
                            </td>
                            <td style ="padding:10px">
                                <asp:TextBox ID="txtCName" runat="server" Width="370px" Height="27px"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvCName" ControlToValidate="txtCName" runat="server" ErrorMessage="">*</asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td style ="padding:10px">
                                <asp:Label ID="Label3" runat="server" Text="Browse Certificate File"></asp:Label>
                            </td>
                            <td style ="padding:10px">
                                <asp:FileUpload ID="FileUploadCertificate" runat="server" Width="370px" />
                                <asp:RequiredFieldValidator ID="rfvCertificate" ControlToValidate="FileUploadCertificate" runat="server" ErrorMessage="">*</asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td style ="padding:10px">
                                <asp:Label ID="Label4" runat="server" Text="Certificate Password"></asp:Label>
                            </td>
                            <td style ="padding:10px">
                                <asp:TextBox ID="txtCPassword" runat="server" Width="370px" Height="27px"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvCPassword" ControlToValidate="txtCPassword" runat="server" ErrorMessage="">*</asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td style ="padding:10px">
                                <asp:Label ID="Label5" runat="server" Text="Admin SAP User ID"></asp:Label>
                            </td>
                            <td style ="padding:10px">
                                <asp:TextBox ID="txtSapUser" runat="server" Width="370px" Height="27px"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvSapUser" ControlToValidate="txtAFname" runat="server" ErrorMessage="">*</asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td style ="padding:10px">
                                <asp:Label ID="Label8" runat="server" Text="Admin First Name"></asp:Label>
                            </td>
                            <td style ="padding:10px">
                                <asp:TextBox ID="txtAFname" runat="server" Width="370px" Height="27px"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvAFname" ControlToValidate="txtAFname" runat="server" ErrorMessage="">*</asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td style ="padding:10px">
                                <asp:Label ID="Label9" runat="server" Text="Admin Last Name"></asp:Label>
                            </td>
                            <td style ="padding:10px">
                                <asp:TextBox ID="txtALname" runat="server" Width="370px" Height="27px"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvALname" ControlToValidate="txtALname" runat="server" ErrorMessage="">*</asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td style ="padding:10px">
                                <asp:Label ID="Label6" runat="server" Text="Admin email"></asp:Label>
                            </td>
                            <td style ="padding:10px">
                                <asp:TextBox ID="txtAdminemail" runat="server" Width="370px" Height="27px"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvtxtAdminEmail" ControlToValidate="txtAdminemail" runat="server" ErrorMessage="">*</asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td style ="padding:10px">
                                <asp:Label ID="Label7" runat="server" Text="Admin Password"></asp:Label>
                            </td>
                            <td style ="padding:10px">
                                <asp:TextBox ID="txtAdminPass" runat="server" Width="370px" Height="27px" ></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvtxtAdminPass" ControlToValidate="txtAdminPass" runat="server" ErrorMessage="">*</asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="RegularExpressionValidatorPassword" runat="server" ErrorMessage="" ControlToValidate="txtAdminPass" ValidationExpression="^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\da-zA-Z]).{8,15}$">*</asp:RegularExpressionValidator>
                            </td>
                        </tr>
                        <tr>
                            <td style ="padding:10px">
                                <asp:Label ID="Label10" runat="server" Text="Enable Sign PDF"></asp:Label>
                            </td>
                            <td style ="padding:10px">
                                <asp:CheckBox ID="chkSignPdf" runat="server" />
                            </td>
                        </tr>
                        <tr>
                            <td style ="padding:10px">
                                <asp:Label ID="Label11" runat="server" Text="Enable Save at Server"></asp:Label>
                            </td>
                            <td style ="padding:10px">
                                <asp:CheckBox ID="chkSaveAtServer" runat="server" OnCheckedChanged="chkSaveAtServer_CheckedChanged" />
                            </td>
                        </tr>
                        <tr>
                            <td style ="padding:10px">
                                <asp:Label ID="Label12" runat="server" Text="Location"></asp:Label>
                            </td>
                            <td style ="padding:10px">
                                <asp:TextBox ID="txtFolderLocation" runat="server" Width="370px" Height="27px"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ControlToValidate="txtAFname" runat="server" ErrorMessage="">*</asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td style ="padding:10px"> </td>
                            <td style ="padding:10px">
                                <asp:Button ID="cmdRegister" style ="float: right;" runat="server" Text="Register"  Width="90px" OnClick="cmdRegister_Click" />
                            </td>
                        </tr>
                    </table>
                
                
                    
               
            </div>
    </div>
</asp:Content>
