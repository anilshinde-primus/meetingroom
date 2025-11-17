using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using MySql.Data.MySqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DocDigiSign.WebForms
{
    public partial class WebForm3 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void cmdRegister_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;
            string p = Encryption.Encrypt(txtAdminPass.Text);
            byte[] cert = null;
            string json = string.Empty;
            string FileName = string.Empty;
            if (FileUploadCertificate.HasFile)
            {
                HttpPostedFile postedfile = FileUploadCertificate.PostedFile;
                Stream stream = postedfile.InputStream;
                BinaryReader binaryReader = new BinaryReader(stream);
                cert = binaryReader.ReadBytes((int)stream.Length);
                FileName = Path.GetFileName(FileUploadCertificate.FileName);
            }
            try
            {
                MySqlConnection con = GetConnection();
                string sql = "INSERT INTO COMPANY (CompanyCode, CompanyName, CertificateFile, Certificate, Password,signpdf, StoreAtServer, FolderLocation) VALUES (@CompanyCode,@CompanyName,@CertificateFile,@Certificate,@Password,@signpdf,@StoreAtServer, @FolderLocation)";
                MySqlCommand cmd = new MySqlCommand(sql, con);
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.Add(new MySqlParameter("@CompanyCode", MySqlDbType.VarChar)).Value = txtCCode.Text;
                cmd.Parameters.Add(new MySqlParameter("@CompanyName", MySqlDbType.VarChar)).Value = txtCName.Text;
                cmd.Parameters.Add(new MySqlParameter("@CertificateFile", MySqlDbType.VarChar)).Value = FileName;
                cmd.Parameters.Add(new MySqlParameter("@Certificate", MySqlDbType.Blob)).Value = cert;
                cmd.Parameters.Add(new MySqlParameter("@Password", MySqlDbType.VarChar)).Value = txtCPassword.Text;
                cmd.Parameters.Add(new MySqlParameter("@signpdf", MySqlDbType.Int16)).Value = chkSignPdf.Checked;
                cmd.Parameters.Add(new MySqlParameter("@StoreAtServer", MySqlDbType.Int16)).Value = chkSaveAtServer.Checked;
                cmd.Parameters.Add(new MySqlParameter("@FolderLocation", MySqlDbType.VarChar)).Value = txtFolderLocation.Text;
                cmd.ExecuteNonQuery();
                //*************************************************************************************************
                sql = "INSERT INTO USERS (FName, LName, Email, Password, Roll, SAPSuerID, CompanyCode) VALUES (@FName,@LName,@Email,@Password,@Roll,@SAPSuerID,@CompanyCode)";
                cmd = new MySqlCommand(sql, con);
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.Add(new MySqlParameter("@FName", MySqlDbType.VarChar)).Value = txtAFname.Text;
                cmd.Parameters.Add(new MySqlParameter("@LName", MySqlDbType.VarChar)).Value = txtALname.Text;
                cmd.Parameters.Add(new MySqlParameter("@Email", MySqlDbType.VarChar)).Value = txtAdminemail.Text;
                cmd.Parameters.Add(new MySqlParameter("@Password", MySqlDbType.VarChar)).Value = Encryption.Encrypt(txtAdminPass.Text);
                cmd.Parameters.Add(new MySqlParameter("@Roll", MySqlDbType.VarChar)).Value = "Admin";
                cmd.Parameters.Add(new MySqlParameter("@SAPSuerID", MySqlDbType.VarChar)).Value = txtSapUser.Text;
                cmd.Parameters.Add(new MySqlParameter("@CompanyCode", MySqlDbType.VarChar)).Value = txtCCode.Text;
                cmd.ExecuteNonQuery();
                con.Close();
                //Response.Write("<script>alert(Company Registered)</script>");
                Page.ClientScript.RegisterClientScriptBlock(this.Page.GetType(), "Assuntos", "<script language='javascript'>window.alert('Company Registered');</script>", false);
                string appPath = HttpContext.Current.Server.MapPath("~/App_Data");
                File.AppendAllText(appPath + "/app.log", DateTime.Now + " " + Session["Email"].ToString() + " Create the new company " + txtCName.Text + Environment.NewLine);
            }
            catch (Exception ex)
            {
                //Response.Write("<script>alert(" + ex.Message + ")</script>");
                Page.ClientScript.RegisterClientScriptBlock(this.Page.GetType(), "Assuntos", "<script language='javascript'>window.alert("+ ex.Message+");</script>", false);
            }

        }
        private MySqlConnection GetConnection()
        {
            string cs = ConfigurationManager.ConnectionStrings["cs"].ConnectionString;
            MySqlConnection connection = new MySqlConnection(cs);
            connection.Open();
            return connection;
        }

        protected void chkSaveAtServer_CheckedChanged(object sender, EventArgs e)
        {
            if (chkSaveAtServer.Checked)
                txtFolderLocation.Enabled = true;
            else
                txtFolderLocation.Enabled = false;
        }
    }
}