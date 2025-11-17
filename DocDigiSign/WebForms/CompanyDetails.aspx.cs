using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DocDigiSign.WebForms
{
    public partial class CompanyDetails : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void cmdRegister_Click(object sender, EventArgs e)
        {
            //if (!Page.IsValid) return;
            //string p = Encryption.Encrypt(txtAdminPass.Text);
            //byte[] cert = null;
            //string json = string.Empty;
            //if (FileUploadCertificate.HasFile)
            //{
            //    HttpPostedFile postedfile = FileUploadCertificate.PostedFile;
            //    Stream stream = postedfile.InputStream;
            //    BinaryReader binaryReader = new BinaryReader(stream);
            //    cert = binaryReader.ReadBytes((int)stream.Length);
            //}
            //try
            //{
            //    OleDbConnection con = GetConnection();
            //    string sql = "INSERT INTO [COMPANY] ([CompanyCode],[CompanyName],[Certificate],[Password]) VALUES (@CompanyCode,@CompanyName,@Certificate,@Password)";
            //    OleDbCommand cmd = new OleDbCommand(sql, con);
            //    cmd.CommandType = CommandType.Text;
            //    cmd.Parameters.Add(new OleDbParameter("@CompanyCode", OleDbType.VarChar)).Value = txtCCode.Text;
            //    cmd.Parameters.Add(new OleDbParameter("@CompanyName", OleDbType.VarChar)).Value = txtCName.Text;
            //    cmd.Parameters.Add(new OleDbParameter("@Certificate", OleDbType.Binary)).Value = cert;
            //    cmd.Parameters.Add(new OleDbParameter("@Password", OleDbType.VarChar)).Value = txtCPassword.Text;
            //    cmd.ExecuteNonQuery();
            //    //*************************************************************************************************
            //    sql = "INSERT INTO [USERS] ([FName],[LName],[Email],[Password],[Roll],[SAPSuerID],[CompanyCode]) VALUES (@FName,@LName,@Email,@Password,@Roll,@SAPSuerID,@CompanyCode)";
            //    cmd = new OleDbCommand(sql, con);
            //    cmd.CommandType = CommandType.Text;
            //    cmd.Parameters.Add(new OleDbParameter("@FName", OleDbType.VarChar)).Value = txtAFname.Text;
            //    cmd.Parameters.Add(new OleDbParameter("@LName", OleDbType.VarChar)).Value = txtALname.Text;
            //    cmd.Parameters.Add(new OleDbParameter("@Email", OleDbType.VarChar)).Value = txtAdminemail.Text;
            //    cmd.Parameters.Add(new OleDbParameter("@Password", OleDbType.VarChar)).Value = Encryption.Encrypt(txtAdminPass.Text);
            //    cmd.Parameters.Add(new OleDbParameter("@Roll", OleDbType.VarChar)).Value = "Admin";
            //    cmd.Parameters.Add(new OleDbParameter("@SAPSuerID", OleDbType.VarChar)).Value = txtSapUser.Text;
            //    cmd.Parameters.Add(new OleDbParameter("@CompanyCode", OleDbType.VarChar)).Value = txtCCode.Text;
            //    cmd.ExecuteNonQuery();
            //    con.Close();
            //    Response.Write("<script>alert(Company Registered)</script>");
            //}
            //catch(Exception ex) {
            //    Response.Write("<script>alert(" + ex.Message + ")</script>");
            //}
            
        }
        private OleDbConnection GetConnection()
        {
            string cs = ConfigurationManager.ConnectionStrings["cs"].ConnectionString;
            OleDbConnection connection = new OleDbConnection(cs);
            connection.Open();
            return connection;
        }

        protected void cmdLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("~/WebForms/Login.aspx");
        }
    }
}