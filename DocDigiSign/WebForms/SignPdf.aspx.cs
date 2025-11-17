using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DocDigiSign.WebForms
{
    public partial class WebForm2 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string st;
            if (!IsPostBack)
            {
                RadioButtonPbx.Checked = true;
                FileUploadPbx.Enabled = true;
                txtCertificateName.Enabled = false;

                chkTimeStamp.Checked = false;
                txtTsaUrl.Enabled = false;
                txtTsaUserID.Enabled = false;
                txtTSAPassword.Enabled = false;

                chkEncryption.Checked = false;
                txtOpenPassword.Enabled = false;
                txtPermissionPassword.Enabled = false;
                chkPrinting.Enabled = false;
                chkChangingDocument.Enabled = false;
                chkDocumentReadByAcrobat.Enabled = false;
                chkFieldFill.Enabled = false;
                chkDocumentAssembly.Enabled = false;
                chkContentCopying.Enabled = false;
                chkMmodifyAnnotations.Enabled = false;
                chkPrintRasterImage.Enabled = false;

                chkVisibleSignature.Checked = true;
                DropDownPage.Enabled = true;
                UpDownLeft.Enabled = true;
                UpDownTop.Enabled = true;
                UpDownWidth.Enabled = true;
                UpDownHeight.Enabled = true;
                txtCustomeText.Enabled = true;
                FileUploadImg.Enabled = true;
                UpDownLeft.Text = "0";
                UpDownTop.Text = "0";
                UpDownHeight.Text = "20";
                UpDownWidth.Text = "30";


                //Filling Dropdownlist of paper size
                PaperSize printDoc = new PaperSize();
                for (int i = 0; i < printDoc.Length(); i++)
                {
                    DropDownPageSign.Items.Add(printDoc.Text(i));
                }
                DropDownPageSign.SelectedIndex = 4;
                RadioPortrait.Checked = true;
                PdfPage.Attributes["style"] = String.Format("width:210px; height:297px;");
                

            }
            st = "width:" + UpDownWidth.Text + "px; height:" + UpDownHeight.Text + "px; left:" +
                 UpDownLeft.Text + "px; top:" + UpDownTop.Text + "px; background-color:yellow;";
            Visual.Attributes["style"] = String.Format(st);
        }
        protected void RadioButtonPbx_CheckedChanged(object sender, EventArgs e)
        {
            if (RadioButtonPbx.Checked)
            {
                FileUploadPbx.Enabled = true;
                txtCertificateName.Enabled = false;
                rvPfxFileUpload.Enabled = true;
                rvCertName.Enabled = false;
            }
            else
            {
                //txtPbxFile.Enabled = false;
                //cmdBrowsePbx.Enabled = false;
                FileUploadPbx.Enabled = false;
                txtCertificateName.Enabled = true;
                rvPfxFileUpload.Enabled = false;
                rvCertName.Enabled = true;
            }
        }

        protected void RadioButtonDongle_CheckedChanged(object sender, EventArgs e)
        {
            if (!RadioButtonDongle.Checked)
            {
                FileUploadPbx.Enabled = true;
                txtCertificateName.Enabled = false;
                rvPfxFileUpload.Enabled = true;
                rvCertName.Enabled = false;
            }
            else
            {
                FileUploadPbx.Enabled = false;
                txtCertificateName.Enabled = true;
                rvPfxFileUpload.Enabled = false;
                rvCertName.Enabled = true;
            }
        }
        protected void chkTimeStamp_CheckedChanged(object sender, EventArgs e)
        {
            if (chkTimeStamp.Checked)
            {
                txtTsaUrl.Enabled = true;
                txtTsaUserID.Enabled = true;
                txtTSAPassword.Enabled = true;
                rvTSAUrl.Enabled = true;
                rvTSAUser.Enabled = true;
                rvTSAPassword.Enabled = true;
            }
            else
            {
                txtTsaUrl.Enabled = false;
                txtTsaUserID.Enabled = false;
                txtTSAPassword.Enabled = false;
                rvTSAUrl.Enabled = false;
                rvTSAUser.Enabled = false;
                rvTSAPassword.Enabled = false;
            }
        }

        protected void chkEncryption_CheckedChanged(object sender, EventArgs e)
        {
            if (chkEncryption.Checked)
            {
                txtOpenPassword.Enabled = true;
                txtPermissionPassword.Enabled = true;
                chkPrinting.Enabled = true;
                chkChangingDocument.Enabled = true;
                chkDocumentReadByAcrobat.Enabled = true;
                chkFieldFill.Enabled = true;
                chkDocumentAssembly.Enabled = true;
                chkContentCopying.Enabled = true;
                chkMmodifyAnnotations.Enabled = true;
                chkPrintRasterImage.Enabled = true;
                rvOpenPassword.Enabled = true;
                rvPermissionPass.Enabled = true;
            }
            else
            {
                txtOpenPassword.Enabled = false;
                txtPermissionPassword.Enabled = false;
                chkPrinting.Enabled = false;
                chkChangingDocument.Enabled = false;
                chkDocumentReadByAcrobat.Enabled = false;
                chkFieldFill.Enabled = false;
                chkDocumentAssembly.Enabled = false;
                chkContentCopying.Enabled = false;
                chkMmodifyAnnotations.Enabled = false;
                chkPrintRasterImage.Enabled = false;
                rvOpenPassword.Enabled = false;
                rvPermissionPass.Enabled = false;
            }
        }

        protected void chkVisibleSignature_CheckedChanged(object sender, EventArgs e)
        {
            if (chkVisibleSignature.Checked)
            {
                DropDownPage.Enabled = true;
                UpDownLeft.Enabled = true;
                UpDownTop.Enabled = true;
                UpDownWidth.Enabled = true;
                UpDownHeight.Enabled = true;
                txtCustomeText.Enabled = true;
                FileUploadImg.Enabled = true;
            }
            else
            {
                DropDownPage.Enabled = false;
                UpDownLeft.Enabled = false;
                UpDownTop.Enabled = false;
                UpDownWidth.Enabled = false;
                UpDownHeight.Enabled = false;
                txtCustomeText.Enabled = false;
                FileUploadImg.Enabled = false;
            }
        }
        protected void RadioPortrait_CheckedChanged(object sender, EventArgs e)
        {
            if (RadioPortrait.Checked)
                PdfPage.Attributes["style"] = String.Format("width:210px; height:297px;");
            else
                PdfPage.Attributes["style"] = String.Format("width:297px; height:210px;");
        }

        protected void RadioLandscape_CheckedChanged(object sender, EventArgs e)
        {
            if (!RadioLandscape.Checked)
                PdfPage.Attributes["style"] = String.Format("width:210px; height:297px;");
            else
                PdfPage.Attributes["style"] = String.Format("width:297px; height:210px;");
        }
        protected void LinkButton1_Click(object sender, EventArgs e)
        {
            FileUploadImg.Dispose();
        }
        [WebMethod]
        public static string SignPdfServer()
        {
            return "Server side";
        }
    }
}