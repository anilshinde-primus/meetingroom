<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="DocumentType.aspx.cs" Inherits="DocDigiSign.WebForms.DocumentType" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container-fluid">
        <h3 class="mt-4">Manage Document Type</h3>
    </div>
    <div class="Outer">
        <asp:GridView ID="gvDocument" runat="server" AutoGenerateColumns="False" CellPadding="4" DataKeyNames="DocID" ForeColor="#333333" GridLines="None" OnRowCancelingEdit="gvDocument_RowCancelingEdit" OnRowDeleting="gvDocument_RowDeleting" OnRowEditing="gvDocument_RowEditing" OnRowUpdating="gvDocument_RowUpdating" ShowFooter="True" ShowHeaderWhenEmpty="true" PageSize="10" OnPageIndexChanging="gvDocument_PageIndexChanging" AllowPaging="True">
            <AlternatingRowStyle BackColor="White" ForeColor="#284775"  />
            <Columns>
                <asp:TemplateField HeaderText="Doc. ID" SortExpression="DocID">
                    <ItemTemplate>
                        <asp:Label ID="Label1" runat="server" Text='<%# Bind("DocID") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Document Type" SortExpression="DocumentType">
                    <EditItemTemplate>
                        <asp:TextBox ID="txtDocType" runat="server" Text='<%# Bind("DocumentType") %>'></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Required" ControlToValidate="txtDocType" Text="*" Display="Dynamic" ValidationGroup="EditDoc"></asp:RequiredFieldValidator>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label2" runat="server" Text='<%# Bind("DocumentType") %>'></asp:Label>
                    </ItemTemplate>
                    <FooterTemplate>
                        <asp:TextBox ID="txtEditDocType" runat="server"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="Required" ControlToValidate="txtEditDocType" Text="*" Display="Dynamic" ValidationGroup="InsertDoc"></asp:RequiredFieldValidator>
                    </FooterTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="File Prefix with" SortExpression="Prefix">
                    <EditItemTemplate>
                        <asp:TextBox ID="txtPrefix" runat="server" Text='<%# Bind("Prefix") %>'></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Required" ControlToValidate="txtPrefix" Text="*" Display="Dynamic" ValidationGroup="EditDoc"></asp:RequiredFieldValidator>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label3" runat="server" Text='<%# Bind("Prefix") %>'></asp:Label>
                    </ItemTemplate>
                    <FooterTemplate>
                        <asp:TextBox ID="txtEditPrefix" runat="server"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ErrorMessage="Required" ControlToValidate="txtEditPrefix" Text="*" Display="Dynamic" ValidationGroup="InsertDoc"></asp:RequiredFieldValidator>
                    </FooterTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Edit">
                    <EditItemTemplate>
                        <asp:ImageButton ID="imgbtnUpdate" CommandName="Update" runat="server" ImageUrl="~/Images/accept.png" ToolTip="Update" CausesValidation="true" ValidationGroup="EditDoc"/>
                        <asp:ImageButton ID="imgbtnCancel" runat="server" CommandName="Cancel" ImageUrl="~/Images/cancel.png" ToolTip="Cancel" CausesValidation="true" ValidationGroup="EditDoc" />
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:ImageButton ID="imgbtnEdit" CommandName="Edit" runat="server" ImageUrl="~/Images/edit.png" ToolTip="Edit" CausesValidation="true" ValidationGroup="EditDoc" />
                    </ItemTemplate>
                    <FooterTemplate>
                        <asp:LinkButton ID="lnkInsert" OnClick="lnkInsert_Click" runat="server" Text="Insert" ForeColor="White" ValidationGroup="InsertDoc"></asp:LinkButton>
                    </FooterTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Delete">
                    <ItemTemplate>
                        <asp:ImageButton ID="imgbtnDelete" CommandName="Delete" runat="server" ImageUrl="~/Images/delete.png" ToolTip="Edit" CausesValidation="false" />
                    </ItemTemplate>

                </asp:TemplateField>
            </Columns>
            <EditRowStyle BackColor="#999999" />
            <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
            <HeaderStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
            <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
            <RowStyle BackColor="#F7F6F3" ForeColor="#333333" />
            <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
            <SortedAscendingCellStyle BackColor="#E9E7E2" />
            <SortedAscendingHeaderStyle BackColor="#506C8C" />
            <SortedDescendingCellStyle BackColor="#FFFDF8" />
            <SortedDescendingHeaderStyle BackColor="#6F8DAE" />
        </asp:GridView>
    </div>
</asp:Content>

