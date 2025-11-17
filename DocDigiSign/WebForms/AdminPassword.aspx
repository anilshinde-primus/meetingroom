<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AdminPassword.aspx.cs" Inherits="DocDigiSign.WebForms.AdminPassword" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script src="../JQuery/jquery-ui.js"></script>
    <link href="../JQuery/jquery-ui.css" rel="stylesheet" />
    <link href="../JQuery/jquery-ui.structure.css" rel="stylesheet" />
    <link href="../JQuery/jquery-ui.theme.css" rel="stylesheet" />
    <script>
        $(document).on("click", "#cmdSetPassword", function () {
            var pass = $("#<%=txtPassword.ClientID%>").val();
            var ID = '<%=Session["UserID"]%>'
            $.ajax({
                type: "POST",
                dataType: "json",
                contentType: "application/json",
                url: "http://localhost:1076/api/SavePassword",
                data: JSON.stringify({ ID:ID,Pass:pass }),
                success: function (data) {
                    //debugger;
                    alert("Password saved");
                },
                error: function (e, ts, et) {
                    alert(ts);
                }
            }); //ajax func end
        });
    </script>
</head>
<body>
    <form id="form1" runat="server">
    <div style="font-size: small">
        <table>
            <tr>
                <td>
                    <asp:Label ID="Label1" runat="server" Text="My Pasword"></asp:Label>
                </td>
                <td>
                    <asp:TextBox ID="txtPassword" runat="server"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td>
                   
                </td>
                <td>
                    <input type="button" id="cmdSetPassword"  value="Save"  />
                </td>
            </tr>
        </table>
    </div>
    </form>
</body>
</html>
