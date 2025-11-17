<%@ Page Title="" Language="C#" MasterPageFile="~/CompanySetting.Master" AutoEventWireup="true" CodeBehind="AdminCreation.aspx.cs" Inherits="DocDigiSign.WebForms.AdminCreation" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
     <script src="../JQuery/jquery-ui.js"></script>
    <link href="../JQuery/jquery-ui.css" rel="stylesheet" />
    <link href="../JQuery/jquery-ui.structure.css" rel="stylesheet" />
    <link href="../JQuery/jquery-ui.theme.css" rel="stylesheet" />
    <link href="../AppCss/StyleSheetSetting.css" rel="stylesheet" />
    <div class="container-fluid">
        <h3 class="mt-4">Manage Admins </h3>
    </div>
     <div class="Outer" style="overflow-x:auto; width:100% !important; height:auto !important ">
         <div style ="padding:10px; margin:10px 10px 10px 0px; width:100%">
             <div style = "float: left;margin:10px 10px 10px 0px;">
             <asp:Label ID="Label1" runat="server" Text="Select Company"></asp:Label>
             </div>
             <div style = "float: left;margin:10px 10px 10px 10px;">
             <asp:DropDownList ID="DropDownListCompanyCode" runat="server" OnSelectedIndexChanged="DropDownListCompanyCode_SelectedIndexChanged" AutoPostBack="True" Height="22px" Width="224px"></asp:DropDownList>
             </div>
         </div>
        <asp:GridView ID="gvEmployee" runat="server"
            AutoGenerateColumns="False"
            DataKeyNames="UserId"
            OnRowCancelingEdit="gvEmployee_RowCancelingEdit"
            OnRowEditing="gvEmployee_RowEditing"
            OnRowDeleting="gvEmployee_RowDeleting"
            OnRowUpdating="gvEmployee_RowUpdating"
            AllowPaging="true"
            ShowHeaderWhenEmpty="true"
            Width="40%" OnSelectedIndexChanged="gvEmployee_SelectedIndexChanged" CellPadding="2" ForeColor="#333333" GridLines="None" ShowFooter="True" AllowSorting="True" PageSize="10" OnPageIndexChanging="gvEmployee_PageIndexChanging">
            <AlternatingRowStyle CssClass="alt" BackColor="White" ForeColor="#284775"></AlternatingRowStyle>
            <Columns>

                <asp:TemplateField HeaderText="User ID" Visible="False">
                    <ItemTemplate>
                        <asp:Label ID="lblUSERID" runat="server" Text=<%#Eval("UserID")%>></asp:Label>
                        
                    </ItemTemplate>

                </asp:TemplateField>

                <asp:TemplateField HeaderText="SAP UserID">
                    <ItemTemplate>
                        <%#Eval("SAPSuerID")%>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtempSapUserID" runat="server" Text='<%#Eval("SAPSuerID") %>'></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvSAPSuerID" runat="server" ErrorMessage="First Name required"
                            ControlToValidate="txtempSapUserID" Text="*" Display="Dynamic" ValidationGroup="EditUsers">
                        </asp:RequiredFieldValidator>
                    </EditItemTemplate>
                    <FooterTemplate>
                        <asp:TextBox ID="txtSapUserID" runat="server"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvtxtSapUserID" runat="server" ErrorMessage="First Name required"
                            ControlToValidate="txtSapUserID" Text="*" Display="Dynamic" ValidationGroup="InsrtRec">
                        </asp:RequiredFieldValidator>
                    </FooterTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="First Name">
                    <ItemTemplate>
                        <%#Eval("FName")%>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtempfname" runat="server" Text='<%#Eval("FName") %>'></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="First Name required"
                            ControlToValidate="txtempfname" Text="*" Display="Dynamic" ValidationGroup="EditUsers">
                        </asp:RequiredFieldValidator>
                    </EditItemTemplate>
                    <FooterTemplate>
                        <asp:TextBox ID="txtfname" runat="server"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="First Name required"
                            ControlToValidate="txtfname" Text="*" Display="Dynamic" ValidationGroup="InsrtRec">
                        </asp:RequiredFieldValidator>
                    </FooterTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Last Name">
                    <ItemTemplate>
                        <%#Eval("LName")%>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtemplname" runat="server" Text='<%#Eval("LName") %>'></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="Last Name required"
                            ControlToValidate="txtemplname" Text="*" Display="Dynamic" ValidationGroup="EditUsers">
                        </asp:RequiredFieldValidator>
                    </EditItemTemplate>
                    <FooterTemplate>
                        <asp:TextBox ID="txtlname" runat="server"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ErrorMessage="Last Name required"
                            ControlToValidate="txtlname" Text="*" Display="Dynamic" ValidationGroup="InsrtRec">
                        </asp:RequiredFieldValidator>
                    </FooterTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Email">
                    <ItemTemplate>
                        <%#Eval("Email")%>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtempemail" runat="server" Text='<%#Eval("Email") %>'></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ErrorMessage="Email requires"
                            ControlToValidate="txtempemail" Text="*" Display="Dynamic" ValidationGroup="EditUsers">
                        </asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ErrorMessage="Envalid email"
                            ControlToValidate="txtempemail" Text="*" Display="Dynamic" ForeColor="Red" ValidationExpression="^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$" ValidationGroup="EditUsers">
                        </asp:RegularExpressionValidator>
                    </EditItemTemplate>
                    <FooterTemplate>
                        <asp:TextBox ID="txtemail" runat="server"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ErrorMessage="Emailrequires"
                            ControlToValidate="txtemail" Text="*" Display="Dynamic" ValidationGroup="InsrtRec">
                        </asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="RegularExpressionValidator8" runat="server" ErrorMessage="Envalid email"
                            ControlToValidate="txtemail" Text="*" Display="Dynamic" ValidationExpression="^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$" ValidationGroup="InsrtRec">
                        </asp:RegularExpressionValidator>
                    </FooterTemplate>
                </asp:TemplateField>
                <%--********************************************************************************************--%>
                <asp:TemplateField HeaderText="Mobile">
                    <ItemTemplate>
                        <%#Eval("Mobile")%>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtempmobile" runat="server" Text='<%#Eval("Mobile") %>'></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidatorMobile1" runat="server" ErrorMessage="Mobile requires"
                            ControlToValidate="txtempmobile" Text="*" Display="Dynamic" ValidationGroup="EditUsers">
                        </asp:RequiredFieldValidator>
                        
                    </EditItemTemplate>
                    <FooterTemplate>
                        <asp:TextBox ID="txtmobile" runat="server"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidatorMobile2" runat="server" ErrorMessage="Mobile requires"
                            ControlToValidate="txtemail" Text="*" Display="Dynamic" ValidationGroup="InsrtRec">
                        </asp:RequiredFieldValidator>
                        
                    </FooterTemplate>
                </asp:TemplateField>
                <%--*********************************************************************************--%>

                <asp:TemplateField HeaderText="Password">
                    <ItemTemplate>
                        <asp:TextBox ID="txtPassword" runat="server" Enabled="false" Text='<%#Eval("Password")%>' TextMode="Password"></asp:TextBox>
                    </ItemTemplate>
                    <FooterTemplate>
                        <asp:TextBox ID="txtpassword" runat="server" TextMode="Password"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" ErrorMessage="Password required"
                            ControlToValidate="txtpassword" Text="*" Display="Dynamic" ValidationGroup="InsrtRec">
                        <asp:RegularExpressionValidator ID="RegularExpressionValidatorPassword" runat="server" ErrorMessage="" ControlToValidate="txtpassword" ValidationExpression="^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\da-zA-Z]).{8,15}$">*</asp:RegularExpressionValidator>
                        </asp:RequiredFieldValidator>
                    </FooterTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Roll">
                    <ItemTemplate>
                        <%#Eval("Roll")%>
                    </ItemTemplate>
                    <EditItemTemplate>
                         <asp:DropDownList ID="DropDownListempRoll" runat="server" selectedValue=' <%#Eval("Roll")%>'>
                            <asp:ListItem Text="Select Roll" Value="-1"> </asp:ListItem>
                            <asp:ListItem Text="Admin" Value="Admin"></asp:ListItem>
                            <asp:ListItem Text="User" Value="User"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator10" runat="server" ErrorMessage="First Name"
                            ControlToValidate="DropDownListempRoll" Text="*" InitialValue =" -1" Display="Dynamic"  ValidationGroup="EditUsers">
                        </asp:RequiredFieldValidator>
                    </EditItemTemplate>
                    <FooterTemplate>
                        <asp:DropDownList ID="DropDownListRoll" runat="server"  >
                            <asp:ListItem Text="Select Roll" Value="-1"> </asp:ListItem>
                            <asp:ListItem Text="Admin" Value="Admin"></asp:ListItem>
                            <asp:ListItem Text="User" Value="User"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator11" runat="server" ErrorMessage="First Name"
                            ControlToValidate="DropDownListRoll" Text="*" InitialValue =" -1" Display="Dynamic" ValidationGroup="InsrtRec">
                        </asp:RequiredFieldValidator>
                    </FooterTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Designation">
                    <ItemTemplate>
                        <%#Eval("Designation")%>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtDesignation" runat="server" Text='<%#Eval("Designation") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <FooterTemplate>
                        <asp:TextBox ID="txtDesig" runat="server"></asp:TextBox>
                    </FooterTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Edit">
                    <EditItemTemplate>
                        <asp:ImageButton ID="imgbtnUpdate" CommandName="Update" runat="server" ImageUrl="~/Images/accept.png" ToolTip="Update" CausesValidation="True" ValidationGroup="EditUsers" width=40%/>
                        <asp:ImageButton ID="imgbtnCancel" runat="server" CommandName="Cancel" ImageUrl="~/Images/cancel.png" ToolTip="Cancel" CausesValidation="True" ValidationGroup="EditUsers" width=40% />
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:ImageButton ID="imgbtnEdit" CommandName="Edit" runat="server" ImageUrl="~/Images/edit.png" ToolTip="Edit" CausesValidation="True" ValidationGroup="EditUsers" width=50%/>
                    </ItemTemplate>
                    <FooterTemplate>
                        <asp:LinkButton ID="lnkInsert" OnClick="lnkInsert_Click" runat="server" Text="Insert" ForeColor="White" ValidationGroup="InsrtRec"></asp:LinkButton>
                    </FooterTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Delete">
                    <ItemTemplate>
                        <asp:ImageButton ID="imgbtnDelete" CommandName="Delete" runat="server" ImageUrl="~/Images/delete.png" ToolTip="Delete" CausesValidation="false" width=40% />
                    </ItemTemplate>

                </asp:TemplateField>

            </Columns>
            <EditRowStyle BackColor="#999999" />
            <FooterStyle BackColor="#5D7B9D" ForeColor="White" Font-Bold="True" />
            <HeaderStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />

            <PagerStyle CssClass="pgr" ForeColor="White" HorizontalAlign="Center" BackColor="#284775"></PagerStyle>
            <RowStyle BackColor="#F7F6F3" ForeColor="#333333" />
            <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
            <SortedAscendingCellStyle BackColor="#E9E7E2" />
            <SortedAscendingHeaderStyle BackColor="#506C8C" />
            <SortedDescendingCellStyle BackColor="#FFFDF8" />
            <SortedDescendingHeaderStyle BackColor="#6F8DAE" />
        </asp:GridView>
         <div id="setPass">
         </div>
    </div>
</asp:Content>
