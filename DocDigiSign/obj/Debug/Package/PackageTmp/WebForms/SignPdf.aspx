<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="SignPdf.aspx.cs" Inherits="DocDigiSign.WebForms.WebForm2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <%--<script ~/JQuery/jquery-3.5.1.min.js"></script>--%>
    <script src="../JQuery/jquery-ui.js"></script>
    <link href="../JQuery/jquery-ui.css" rel="stylesheet" />
    <link href="../JQuery/jquery-ui.structure.css" rel="stylesheet" />
    <link href="../JQuery/jquery-ui.theme.css" rel="stylesheet" />
    <link href="../AppCss/StyleSheetSetting.css" rel="stylesheet" />


    <script type="text/javascript">
        //$(document).ready(function () {
        //Sys.Application.add_load(function(){
        function pageLoad() {
            var H = parseInt($("#<%=PdfPage.ClientID%>").height());
            var W = parseInt($("#<%=PdfPage.ClientID%>").width());

            //Move visual in page

            $("#<%=Visual.ClientID%>").draggable({
                cursor: "move",
                containment: 'parent',
                drag: function (event, ui) {

                    var Startpos = $(this).position();
                    $("#<%=UpDownTop.ClientID%>").val(parseInt(Startpos.top));
                    $("#<%=UpDownLeft.ClientID%>").val(parseInt(Startpos.left));

                }
            });

            //Resize visual in page
            $("#<%=Visual.ClientID%>").resizable({
                containment: 'parent',
                stop: function (event, ui) {
                    $("#<%=UpDownHeight.ClientID%>").val(parseInt($(event.target).height()));
                    $("#<%=UpDownWidth.ClientID%>").val(parseInt($(event.target).width()));
                    $("#<%=UpDownTop.ClientID%>").attr('max', H - parseInt($(event.target).height()));

                    $("#<%=UpDownLeft.ClientID%>").attr('max', W - parseInt($(event.target).width()));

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

        //$(document).ready(MyFunction);

        //Calling MyFunction when the page is doing postback (asp.net)
        //Sys.WebForms.PageRequestManager.getInstance().add_endRequest(MyFunction);


        let pfxBuffer = [];
        let fileByteArray = [];
        function ReadPfx(event) {
            var file = event.files[0];
            if (file != null) {
                var reader = new FileReader();
                reader.readAsArrayBuffer(file);
                reader.onloadend = (evt) => {
                    //if (evt.target.readyState == FileReader.DONE) {
                    let arrayBuffer = evt.target.result,
                        array = new Uint8Array(arrayBuffer);
                    for (byte of array) {
                        pfxBuffer.push(byte);
                    }
                    //}
                }
            }
        }
        function ShowImagePreview(input) {
            var file = input.files[0];
            if (file != null) {
                var reader = new FileReader();
                reader.readAsArrayBuffer(file);
                reader.onloadend = (evt) => {
                    //if (evt.target.readyState == FileReader.DONE) {

                    let arrayBuffer = evt.target.result,
                        array = new Uint8Array(arrayBuffer);
                    for (byte of array) {
                        fileByteArray.push(byte);
                    }
                    //}
                }
            }
            //var base64 = btoa(fileByteArray);
            $('#<%=imgBK.ClientID%>').prop('src', URL.createObjectURL(file)).width(120).height(75);
        }
        function SignPdf() {
            var fname = "";
            var choice = $("#<%=RadioButtonDongle.ClientID%>").is(":checked");

            var PageInd = $("#<%=DropDownPageSign.ClientID%>").prop('selectedIndex');
            var PageNumber = $("#<%=DropDownPage.ClientID%>").prop('selectedIndex');

            fileByteArray = null;

            var dataJSON = {
                "isPfxFile": choice,
                //"PdfFile":  pfxBuffer,
                "pfxfile": pfxBuffer,
                "CertificateName": $('#<%=txtCertificateName.ClientID%>').val(),
                "CertificatePassword": $('#<%=txtPassword.ClientID%>').val(),
                "Reason": $('#<%=txtReason.ClientID%>').val(),
                "Contact": $('#<%=txtContact.ClientID%>').val(),
                "Location": $('#<%=txtLocation.ClientID%>').val(),
                "MultiSign": $('#<%=ChkMultiSignature.ClientID%>').is(":checked"),
                "CreateTimestampedSignature": $('#<%=chkTimeStamp.ClientID%>').is(":checked"),
                "TSAUrl": $('#<%=txtTsaUrl.ClientID%>').val(),
                "TSAUser": $('#<%=txtTsaUserID.ClientID%>').val(),
                "TSAPassword": $('#<%=txtTSAPassword.ClientID%>').val(),
                "EnableEncryption": $('#<%=chkEncryption.ClientID%>').is(":checked"),
                "OpenPassword": $('#<%=txtOpenPassword.ClientID%>').val(),
                "PermissionsPassword": $('#<%=txtPermissionPassword.ClientID%>').val(),
                "Printing": $('#<%=chkPrinting.ClientID%>').is(":checked"),
                "ChagingDocument": $('#<%=chkChangingDocument.ClientID%>').is(":checked"),
                "DocumentReadByAcrobat": $('#<%=chkDocumentReadByAcrobat.ClientID%>').is(":checked"),
                "FormFieldFill": $('#<%=chkFieldFill.ClientID%>').is(":checked"),
                "DocumentAssembly": $('#<%=chkDocumentAssembly.ClientID%>').is(":checked"),
                "ContentCopying": $('#<%=chkContentCopying.ClientID%>').is(":checked"),
                "ModifyAnnotations": $('#<%=chkMmodifyAnnotations.ClientID%>').is(":checked"),
                "PrintRasterImage": $('#<%=chkPrintRasterImage.ClientID%>').is(":checked"),
                "VisibleSignature": $('#<%=chkVisibleSignature.ClientID%>').is(":checked"),
                "PageNumber": PageNumber,
                "SignWidth": $('#<%=UpDownWidth.ClientID%>').val(),
                "SignHeight": $('#<%=UpDownHeight.ClientID%>').val(),
                "SignLeftPos": $('#<%=UpDownLeft.ClientID%>').val(),
                "SignBottomPos": $('#<%=UpDownTop.ClientID%>').val(),
                "CustomeText": $('#<%=txtCustomeText.ClientID%>').val(),
                "SignImage": fileByteArray,
                "PageInd": PageInd,
                "PortraitLandscape": $('#<%=RadioPortrait.ClientID%>').is(":checked")
            }
            obj = JSON.stringify(dataJSON);
            var formData = new FormData();
            var pdfFile = $('#<%=FileUploadPdf.ClientID%>').get(0).files[0];
            var fname = pdfFile.name;
            formData.append('PdfFile', pdfFile);
            //*************************************************************************
            var request = new XMLHttpRequest();
            request.open('POST', 'http://localhost:8888/settings?File=' + fname, true);
            request.setRequestHeader('Content-Type', 'application/x-www-form-urlencoded; charset=UTF-8');
            request.setRequestHeader('SignPara', obj);
            request.responseType = 'blob';
            request.onload = function () {
                // Only handle status code 200
                if (request.status === 200) {
                    // Try to find out the filename from the content disposition `filename` value
                    var disposition = request.getResponseHeader('content-disposition');
                    var matches = /"([^"]*)"/.exec(disposition);
                    var filename = (matches != null && matches[1] ? matches[1] : 'file.pdf');
                    // The actual download
                    var blob = new Blob([request.response], { type: 'application/pdf' });
                    var link = document.createElement('a');
                    link.href = window.URL.createObjectURL(blob);
                    link.download = filename;
                    document.body.appendChild(link);
                    link.click();
                    document.body.removeChild(link);
                }
                else {
                    var blob = new Blob([request.response], { type: 'text/plain' });
                    const reader = new FileReader();
                    // This fires after the blob has been read/loaded.
                    reader.addEventListener('loadend', (e) => {
                        const text = e.srcElement.result;
                        alert(text);
                    });
                    // Start reading the blob as text.
                    reader.readAsText(blob);
                }
            };
            request.onerror = function () {
                alert("Digital Sign Utility is not running on client machine");
            };
            request.send(formData);
        }
    </script>

    <div>
        <h3 class="mt-4" >Sign PDF file 
        <a class="fdownload" href="../App_Data/DigitalSignSetup.msi" download="DigitalSignSetup.msi" runat="server" >Downloaad Digital Sign Utility</a></h3>
    <div class="Outer" style="height: 720px; font-size: small !important;">
        <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePageMethods="true"></asp:ScriptManager>
        <div class="grid-container">

            <div class="row">
                <div class="col-md-6" style="margin-right: -60px">

                    <div class="col-md-12">
                        <div class="PanelPdf">

                            <table class="mytable">
                                <tr>
                                    <td style="width: 40%">
                                        <asp:Label ID="Label1" runat="server" Text="Pdf File"></asp:Label>
                                    </td>
                                    <td style="width: 60%">
                                        <asp:FileUpload ID="FileUploadPdf" runat="server" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="Label20" runat="server" Text="Certificate from" Width="75%"></asp:Label>
                                    </td>
                                    <td>
                                        <%--<asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                            <ContentTemplate>--%>
                                        <asp:RadioButton ID="RadioButtonPbx" runat="server" Text="File" Width="50%" GroupName="CertificateType" AutoPostBack="true" OnCheckedChanged="RadioButtonPbx_CheckedChanged"></asp:RadioButton>
                                        <asp:RadioButton ID="RadioButtonDongle" runat="server" Text="Dongle" GroupName="CertificateType" AutoPostBack="true" OnCheckedChanged="RadioButtonDongle_CheckedChanged"></asp:RadioButton>
                                        <%--   </ContentTemplate>
                                        </asp:UpdatePanel>--%>
                                    </td>

                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="Label21" runat="server" Text="Pfx File"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:FileUpload ID="FileUploadPbx" runat="server" onchange="ReadPfx(this)" />
                                        <%--***************************Fith Box***************************************************--%>
                                        <asp:RequiredFieldValidator ID="rvPfxFileUpload" runat="server" ControlToValidate="FileUploadPbx" ErrorMessage="Upload file" ValidationGroup="vgSetting">*</asp:RequiredFieldValidator>
                                    </td>

                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="Label22" runat="server" Text="Certificate Name"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtCertificateName" runat="server" Style="width: 90%" TextMode="Password" CausesValidation="True"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rvCertName" runat="server" ControlToValidate="txtCertificateName" Enabled="False" ErrorMessage="Specify URI" ValidationGroup="vgSetting">*</asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="Label2" runat="server" Text="Password"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtPassword" runat="server" Style="width: 90%" TextMode="Password" CausesValidation="True"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rvCertPass" runat="server" ControlToValidate="txtPassword" Enabled="False" ErrorMessage="Specify URI" ValidationGroup="vgSetting">*</asp:RequiredFieldValidator>
                                    </td>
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
                                                <asp:TextBox ID="txtTsaUrl" runat="server" Style="width: 90%" CausesValidation="True"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="rvTSAUrl" runat="server" ControlToValidate="txtTsaUrl" Enabled="False" ErrorMessage="Specify URI" ValidationGroup="vgSetting">*</asp:RequiredFieldValidator>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="Label7" runat="server" Text="TSA User ID"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtTsaUserID" runat="server" Style="width: 90%" CausesValidation="True"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="rvTSAUser" runat="server" ControlToValidate="txtTsaUserID" Enabled="False" ErrorMessage="Specify URI" ValidationGroup="vgSetting">*</asp:RequiredFieldValidator>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="Label8" runat="server" Text="TSA Password"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtTSAPassword" runat="server" Style="width: 90%" TextMode="Password" CausesValidation="True"></asp:TextBox>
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
                                                        <asp:DropDownList ID="DropDownPage" runat="server">
                                                            <asp:ListItem>First</asp:ListItem>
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
                                    <table id="tabs" class="mytable">
                                        <tr>
                                            <td style="width: 30%;">
                                                <asp:Label ID="Label18" runat="server" Text="Page Size"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="DropDownPageSign" runat="server"></asp:DropDownList>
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
        <input id="CmdSign" type="button" value="Sign Pdf" style="float: right; margin-right: 60px; height: 30px; width: 70px" validationgroup="vgSetting" onclick="SignPdf()" />
        <%--<input id="CmdSign" type="button" value="button"  OnClick="SignPdf()"/>--%>
    </div>
&nbsp;</div>
    </asp:Content>
