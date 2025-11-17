<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Settings.aspx.cs" Inherits=" DocDigiSign.WebForms.WebForm1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <%--<asp:Button ID="cmdBrowse" runat="server" Text="..." />--%>
    <script src="../JQuery/jquery-ui.js"></script>
    <link href="../JQuery/jquery-ui.css" rel="stylesheet" />
    <link href="../JQuery/jquery-ui.structure.css" rel="stylesheet" />
    <link href="../JQuery/jquery-ui.theme.css" rel="stylesheet" />
    <link href="../AppCss/StyleSheetSetting.css" rel="stylesheet" />



    <script type="text/javascript">
        //$(document).ready(function () {
        function pageLoad() {
            var H = $("#<%=PdfPage.ClientID%>").height();
            var W = $("#<%=PdfPage.ClientID%>").width();

            //Move visual in page
            $("#<%=Visual.ClientID%>").draggable({
                cursor: "move",
                containment: 'parent',
                drag: function (event, ui) {

                    var Startpos = $(this).position();
                    $("#<%=UpDownTop.ClientID%>").val(Startpos.top);
                    $("#<%=UpDownLeft.ClientID%>").val(Startpos.left);

                }
            });
            //Resize visual in page
            $("#<%=Visual.ClientID%>").resizable({
                containment: 'parent',
                stop: function (event, ui) {
                    $("#<%=UpDownHeight.ClientID%>").val($(event.target).height());
                    $("#<%=UpDownWidth.ClientID%>").val($(event.target).width());
                    $("#<%=UpDownTop.ClientID%>").attr('max', H - $(event.target).height());

                    $("#<%=UpDownLeft.ClientID%>").attr('max', W - $(event.target).width());

                }
            });
            //Update visual top using updown top control
            $("#<%=UpDownTop.ClientID%>").bind('keyup input', function () {
                var top = $(this).val();
                $("#<%=Visual.ClientID%>").css('top', top + 'px');
            });

            //Update visual left using updown left control
            $("#<%=UpDownLeft.ClientID%>").bind('keyup input', function () {
                var left = $(this).val();
                $("#<%=Visual.ClientID%>").css('left', left + 'px');
            });

            //Update visual width using updown width control
            $("#<%=UpDownWidth.ClientID%>").bind('keyup input', function () {
                var width = $(this).val();
                $("#<%=Visual.ClientID%>").css('width', width + 'px');
            });
            //Update visual height using updown height control
            $("#<%=UpDownHeight.ClientID%>").bind('keyup input', function () {
                var height = $(this).val();
                $("#<%=Visual.ClientID%>").css('height', height + 'px');

            });

        };

        function ShowImagePreview(input) {
            if (input.files && input.files[0]) {
                var reader = new FileReader();
                reader.onload = function (e) {
                    $('#<%=imgBK.ClientID%>').prop('src', e.target.result)
                        .width(120)
                        .height(75);
                };
                reader.readAsDataURL(input.files[0]);
                }
            }
    </script>

    <div>
        <h3 class="mt-4">Settings </h3>
    </div>
    <div class="Outer" style="height: 720px; font-size: small !important;">
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
        <div class="grid-container">

            <div class="row">
                <div class="col-md-6" style="margin-right: -60px">

                    <div class="col-md-12">
                        <div class="PanelPdf">
                            <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                                <ContentTemplate>
                                    <table class="mytable">
                                        <tr>
                                            <td style="width: 40%">
                                                <asp:Label ID="Label1" runat="server" Text="Document Type"></asp:Label>
                                            </td>
                                            <td style="width: 60%">
                                                <asp:DropDownList ID="DropDownDocType" runat="server" Style="width: 90%" OnSelectedIndexChanged="DropDownDocType_SelectedIndexChanged" AutoPostBack="True"></asp:DropDownList>
                                            </td>
                                        </tr>
                                         <tr>
                                            <td>
                                                <asp:Label ID="Label2" runat="server" Text="Password"></asp:Label>
                                            </td>
                                            <td>&nbsp;</td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="Label3" runat="server" Text="Reason"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtReason" runat="server" Style="width: 90%"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="Label4" runat="server" Text="Contact"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtContact" runat="server" Style="width: 90%"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="Label5" runat="server" Text="Location"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtLocation" runat="server" Style="width: 90%"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td></td>
                                            <td>
                                                <asp:CheckBox ID="ChkMultiSignature" runat="server" Style="width: 90%" Text="Enable multi-signature" />
                                            </td>
                                        </tr>
                                    </table>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                    </div>


                    <div class="col-md-12">

                        <div class="PanelIsa">
                            <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                <ContentTemplate>
                                    <table class="mytable">
                                        <tr>
                                            <td style="width: 40%"></td>
                                            <td style="width: 60%">
                                                <asp:CheckBox ID="chkTimeStamp" runat="server" Text="Create Timestamped Signature" AutoPostBack="True" OnCheckedChanged="chkTimeStamp_CheckedChanged" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="Label6" runat="server" Text="TSA Url"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtTsaUrl" runat="server" Style="width: 90%"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="rvTSAUrl" runat="server" ControlToValidate="txtTsaUrl" Enabled="False" ErrorMessage="Specify URI" ValidationGroup="vgSetting">*</asp:RequiredFieldValidator>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="Label7" runat="server" Text="TSA User ID"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtTsaUserID" runat="server" Style="width: 90%"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="rvTSAUser" runat="server" ControlToValidate="txtTsaUserID" Enabled="False" ErrorMessage="Specify URI" ValidationGroup="vgSetting">*</asp:RequiredFieldValidator>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="Label8" runat="server" Text="TSA Password"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtTSAPassword" runat="server" Style="width: 90%" TextMode="Password"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="rvTSAPassword" runat="server" ControlToValidate="txtTSAPassword" Enabled="False" ErrorMessage="Specify URI" ValidationGroup="vgSetting">*</asp:RequiredFieldValidator>
                                            </td>
                                        </tr>
                                    </table>
                                </ContentTemplate>
                            </asp:UpdatePanel>

                        </div>

                    </div>


                    <div class="col-md-12">

                        <div class="PanelEnc">
                            <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                                <ContentTemplate>
                                    <table class="mytable">
                                        <tr>
                                            <td style="width: 40%"></td>
                                            <td style="width: 60%">
                                                <asp:CheckBox ID="chkEncryption" runat="server" Text="Enable Encryption" AutoPostBack="True" OnCheckedChanged="chkEncryption_CheckedChanged" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="Label9" runat="server" Text="Open Password"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtOpenPassword" runat="server" Style="width: 90%" TextMode="Password"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="rvOpenPassword" runat="server" ControlToValidate="txtOpenPassword" Enabled="False" ErrorMessage="Specify URI" ValidationGroup="vgSetting">*</asp:RequiredFieldValidator>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="Label10" runat="server" Text="Permissions Password"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtPermissionPassword" runat="server" Style="width: 90%" TextMode="Password"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="rvPermissionPass" runat="server" ControlToValidate="txtPermissionPassword" Enabled="False" ErrorMessage="Specify URI" ValidationGroup="vgSetting">*</asp:RequiredFieldValidator>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="width: 50%">
                                                <asp:CheckBox ID="chkPrinting" runat="server" Text="Printing" />
                                            </td>
                                            <td style="width: 50%">
                                                <asp:CheckBox ID="chkChangingDocument" runat="server" Text="Chaging the document" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:CheckBox ID="chkDocumentReadByAcrobat" runat="server" Text="Read by Acrobat" />
                                            </td>
                                            <td>
                                                <asp:CheckBox ID="chkFieldFill" runat="server" Text="Form Field Fill-in or Signing" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:CheckBox ID="chkDocumentAssembly" runat="server" Text="Document Assembly" />
                                            </td>
                                            <td>
                                                <asp:CheckBox ID="chkContentCopying" runat="server" Text="Content Copying" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:CheckBox ID="chkMmodifyAnnotations" runat="server" Text="Mmodify nnotations" />
                                            </td>
                                            <td>
                                                <asp:CheckBox ID="chkPrintRasterImage" runat="server" Text="Print as a  raster image" />
                                            </td>
                                        </tr>
                                    </table>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>

                    </div>

                </div>



                <div class="col-md-6" style="margin-left: 10px">

                    <div class="col-md-12">
                        <div class="PanelVisual">
                            <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                                <ContentTemplate>
                                    <asp:CheckBox ID="chkVisibleSignature" runat="server" Text="Visible Signature" Style="display: flex; justify-content: center; align-items: center;" OnCheckedChanged="chkVisibleSignature_CheckedChanged" AutoPostBack="True" />
                                    <div class="grid-container">
                                        <div class="Item1">
                                            <table class="mytable">
                                                <tr>
                                                    <td style="width: 30%">
                                                        <asp:Label ID="Label11" runat="server" Text="Page"></asp:Label>
                                                    </td>
                                                    <td style="width: 70%">
                                                        <asp:DropDownList ID="DropDownPage" runat="server" OnSelectedIndexChanged="DropDownPage_SelectedIndexChanged">
                                                            <asp:ListItem>First</asp:ListItem>
                                                            <asp:ListItem>Second Last</asp:ListItem>
                                                            <asp:ListItem>Last</asp:ListItem>
                                                        </asp:DropDownList>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="Label12" runat="server" Text="Left"></asp:Label>
                                                    </td>
                                                    <td>
                                                        <asp:TextBox ID="UpDownLeft" TextMode="Number" runat="server" min="0" max="999" step="1" />
                                                        <%--<input ID="UpDownLeft" type="Number"  min="0" max="999" step="1" />--%>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="Label13" runat="server" Text="Top"></asp:Label>
                                                    </td>
                                                    <td>
                                                        <asp:TextBox ID="UpDownTop" TextMode="Number" runat="server" min="0" max="999" step="1" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="Label14" runat="server" Text="Width"></asp:Label>
                                                    </td>
                                                    <td>
                                                        <asp:TextBox ID="UpDownWidth" TextMode="Number" runat="server" min="0" max="999" step="1" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="Label15" runat="server" Text="Height"></asp:Label>
                                                    </td>
                                                    <td>
                                                        <asp:TextBox ID="UpDownHeight" TextMode="Number" runat="server" min="0" max="999" step="1" />
                                                    </td>
                                                </tr>
                                            </table>
                                        </div>
                                        <div class="Item2">
                                            <table class="mytable">
                                                <tr>
                                                    <td colspan="2">
                                                        <asp:Label ID="Label16" runat="server" Text="Custome Text"></asp:Label>
                                                    </td>

                                                </tr>
                                                <tr>
                                                    <td colspan="2">
                                                        <asp:TextBox ID="txtCustomeText" runat="server" TextMode="MultiLine"></asp:TextBox>
                                                    </td>

                                                </tr>
                                                <tr>
                                                    <td colspan="2">
                                                        <asp:Label ID="Label17" runat="server" Text="Background Image"></asp:Label>
                                                    </td>

                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:Image ID="imgBK" runat="server" BackColor="White" BorderStyle="Solid" BorderWidth="1px" BorderColor="Black" Height="75px" Width="120px" />
                                                    </td>
                                                    <td>
                                                        <asp:FileUpload ID="FileUploadImg" runat="server" Width="98px" onchange="ShowImagePreview(this);" />
                                                        <%--<asp:Button ID="cmdBrowse" runat="server" Text="..." />--%>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td></td>
                                                    <td>
                                                        <asp:LinkButton ID="LinkButton1" runat="server" OnClick="LinkButton1_Click">Clear Image</asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </div>
                                    </div>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                    </div>

                    <div class="col-md-12">
                        <%--***************************Fith Box***************************************************--%>

                        <div class="PanelSignSetting" style="flex-grow: 1;">
                            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                <ContentTemplate>
                                    <table class="mytable">
                                        <tr>
                                            <td style="width: 30%;">
                                                <asp:Label ID="Label18" runat="server" Text="Page Size"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="DropDownPageSign" runat="server" OnSelectedIndexChanged="DropDownPageSign_SelectedIndexChanged"></asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="Label19" runat="server" Text="Orientation"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:RadioButton ID="RadioPortrait" runat="server" Text="Portrait" Width="50%" GroupName="PageOriantation" AutoPostBack="True" OnCheckedChanged="RadioPortrait_CheckedChanged" />
                                                <asp:RadioButton ID="RadioLandscape" runat="server" Text="Landscape" GroupName="PageOriantation" AutoPostBack="True" OnCheckedChanged="RadioLandscape_CheckedChanged" />
                                            </td>
                                        </tr>
                                    </table>
                                    <div class="PaperBackGround">
                                        <div id="PdfPage" class="Page" runat="server">
                                            <div id="Visual" runat="server">Sign</div>

                                        </div>
                                    </div>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>

                    </div>
                </div>

            </div>

        </div>
        <asp:Button ID="CmdSave" runat="server" Text="Save Setting" Style="float: right; margin-right: 50px" OnClick="CmdSave_Click" ValidationGroup="vgSetting" />
    </div>

</asp:Content>
