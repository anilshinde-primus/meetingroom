using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using MySql.Data.MySqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DocDigiSign.WebForms
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string st;
            if (!IsPostBack)
            {
                FillDocType();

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
                DropDownDocType_SelectedIndexChanged(sender, e);
                //Session["pfxExist"] = false;

            }
            st = "width:" + UpDownWidth.Text + "px; height:" + UpDownHeight.Text + "px; left:" +
                 UpDownLeft.Text + "px; top:" + UpDownTop.Text + "px; background-color:yellow;";
            Visual.Attributes["style"] = String.Format(st);
        }
        private MySqlConnection GetConnection()
        {
            string cs = ConfigurationManager.ConnectionStrings["cs"].ConnectionString;
            MySqlConnection connection = new MySqlConnection(cs);
            connection.Open();
            return connection;
        }
        private void FillDocType()
        {
            MySqlConnection con = GetConnection();
            string sql = "SELECT DocID, DocumentType FROM DOCUMENT where CompanyCode = '" + Session["CCode"].ToString() + "'";
            MySqlCommand cmd = new MySqlCommand(sql, con);
            cmd.CommandType = CommandType.Text;
            MySqlDataReader rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                DropDownDocType.Items.Add(rdr["DocID"].ToString() + "-" + rdr["DocumentType"].ToString());
            }
            if (DropDownDocType.Items.Count > 0)
                DropDownDocType.SelectedIndex = 0;
            con.Close();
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

        protected void DropDownPageSign_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void CmdSave_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;
            SignParameter sigPara = new SignParameter();
            if (DropDownDocType.Text == "")
            {
                Response.Write("<script>alert('Please select Document type or create document type first')</script>");
                return;
            }
            sigPara.DocumentType = DropDownDocType.Text;
            sigPara.Reason = txtReason.Text;
            sigPara.Contact = txtContact.Text;
            sigPara.Location = txtLocation.Text;
            sigPara.MultiSign = ChkMultiSignature.Checked;
            if (chkTimeStamp.Checked)
            {
                sigPara.CreateTimestampedSignature = true;
                sigPara.TSAUrl = txtTsaUrl.Text;
                sigPara.TSAUser = txtTsaUserID.Text;
                sigPara.TSAPassword = txtTSAPassword.Text;
            }
            else
                sigPara.CreateTimestampedSignature = false;
            if (chkEncryption.Checked)
            {
                sigPara.EnableEncryption = true;
                sigPara.OpenPassword = txtOpenPassword.Text;
                sigPara.PermissionsPassword = txtPermissionPassword.Text;
            }
            else
                sigPara.EnableEncryption = false;
            sigPara.Printing = chkPrinting.Checked;
            sigPara.ChagingDocument = chkChangingDocument.Checked;
            sigPara.DocumentReadByAcrobat = chkDocumentReadByAcrobat.Checked;
            sigPara.FormFieldFill = chkFieldFill.Checked;
            sigPara.DocumentAssembly = chkDocumentAssembly.Checked;
            sigPara.ContentCopying = chkContentCopying.Checked;
            sigPara.ModifyAnnotations = chkMmodifyAnnotations.Checked;
            sigPara.PrintRasterImage = chkPrintRasterImage.Checked;
            sigPara.VisibleSignature = chkVisibleSignature.Checked;
            sigPara.PageNumber = DropDownPage.SelectedIndex;
            sigPara.SignWidth = Convert.ToInt32(UpDownWidth.Text);
            sigPara.SignHeight = Convert.ToInt32(UpDownHeight.Text);
            sigPara.SignLeftPos = Convert.ToInt32(UpDownLeft.Text);
            sigPara.SignBottomPos = Convert.ToInt32(UpDownTop.Text);
            sigPara.CustomeText = txtCustomeText.Text;
            if (FileUploadImg.HasFile)
            {
                HttpPostedFile postedfile = FileUploadImg.PostedFile;
                Stream stream = postedfile.InputStream;
                BinaryReader binaryReader = new BinaryReader(stream);
                sigPara.SignImage = binaryReader.ReadBytes((int)stream.Length);
            }
            else
                sigPara.SignImage = null;
            sigPara.PageInd = DropDownPageSign.SelectedIndex;
            sigPara.PortraitLandscape = RadioPortrait.Checked;

            string json = new JavaScriptSerializer().Serialize(sigPara);
            string[] temp = DropDownDocType.Text.Split('-');
            int docid = Convert.ToInt32(temp.First());
            MySqlCommand cmd = null;
            string sql = "";
            MySqlConnection con = GetConnection();
            try
            {
                sql = "Delete FROM SETTINGS where DocID = " + docid ;
                cmd = new MySqlCommand(sql, con);
                cmd.CommandType = CommandType.Text;
                cmd.ExecuteScalar();

                sql = "INSERT INTO SETTINGS VALUES(@DocID,@Json)";
                cmd = new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@DocID", docid);
                cmd.Parameters.AddWithValue("@Json", json);
                cmd.CommandType = CommandType.Text;
                cmd.ExecuteScalar();
                con.Close();
                //Response.Write("<script>alert('Settings are saved')</script>");
                Page.ClientScript.RegisterClientScriptBlock(this.Page.GetType(), "Assuntos", "<script language='javascript'>window.alert('Settings are saved');</script>", false);
                string appPath = HttpContext.Current.Server.MapPath("~/App_Data");
                File.AppendAllText(appPath + "/app.log", DateTime.Now + " " + Session["Email"].ToString() + " Change the setting for Document ID " + docid.ToString() + Environment.NewLine); 
            }
            catch (Exception ex)
            {
                //Response.Write("<script>alert('" + ex.Message + "')</script>");
                Page.ClientScript.RegisterClientScriptBlock(this.Page.GetType(), "Assuntos", "<script language='javascript'>window.alert('"+ ex.Message + " d');</script>", false);
            }
        }

        protected void DropDownDocType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(DropDownDocType.Text))
                return;
            string[] temp = DropDownDocType.Text.Split('-');
            int docid = Convert.ToInt32(temp.First());
            MySqlConnection con = GetConnection();
            string sql = "Select Json FROM SETTINGS where DocID = " + docid ;
            MySqlCommand cmd = new MySqlCommand(sql, con);
            cmd.CommandType = CommandType.Text;
            MySqlDataReader rdr = cmd.ExecuteReader();
            string json;
            if (rdr.Read())
            {
                json = rdr["json"].ToString();
                SignParameter sigPara = new JavaScriptSerializer().Deserialize<SignParameter>(json);
                txtReason.Text = sigPara.Reason;
                txtContact.Text = sigPara.Contact;
                txtLocation.Text = sigPara.Location;
                ChkMultiSignature.Checked = sigPara.MultiSign;
                chkTimeStamp.Checked = sigPara.CreateTimestampedSignature;
                txtTsaUrl.Text = sigPara.TSAUrl;
                txtTsaUserID.Text = sigPara.TSAUser;
                txtTSAPassword.Text = sigPara.TSAPassword;
                chkEncryption.Checked = sigPara.EnableEncryption;
                txtOpenPassword.Text = sigPara.OpenPassword;
                txtPermissionPassword.Text = sigPara.PermissionsPassword;
                chkPrinting.Checked = sigPara.Printing;
                chkChangingDocument.Checked = sigPara.ChagingDocument;
                chkDocumentReadByAcrobat.Checked = sigPara.DocumentReadByAcrobat;
                chkFieldFill.Checked = sigPara.FormFieldFill;
                chkDocumentAssembly.Checked = sigPara.DocumentAssembly;
                chkContentCopying.Checked = sigPara.ContentCopying;
                chkMmodifyAnnotations.Checked = sigPara.ModifyAnnotations;
                chkPrintRasterImage.Checked = sigPara.PrintRasterImage;
                chkVisibleSignature.Checked = sigPara.VisibleSignature;
                DropDownPage.SelectedIndex = sigPara.PageNumber;
                UpDownWidth.Text = sigPara.SignWidth.ToString();
                UpDownHeight.Text = sigPara.SignHeight.ToString();
                UpDownLeft.Text = sigPara.SignLeftPos.ToString();
                UpDownTop.Text = sigPara.SignBottomPos.ToString();
                txtCustomeText.Text = sigPara.CustomeText;
                DropDownPageSign.SelectedIndex = sigPara.PageInd;
                RadioPortrait.Checked = sigPara.PortraitLandscape;
                if (sigPara.SignImage != null)
                {
                    string strbase64 = Convert.ToBase64String(sigPara.SignImage);
                    imgBK.ImageUrl = "data:Image/png;base64," + strbase64;
                }
            }
            con.Close();
        }

        protected void LinkButton1_Click(object sender, EventArgs e)
        {
            FileUploadImg.Dispose();
        }

        protected void DropDownPage_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}