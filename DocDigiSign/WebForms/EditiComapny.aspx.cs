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
    public partial class EditiComapny : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                FillListComany();
                cmdDelete.Attributes.Add("onclick", "return confirm('Are you sure?');");
            }
        }

        private void FillListComany()
        {
            MySqlConnection con = GetConnection();
            string sql = "SELECT CompanyCode FROM COMPANY";
            MySqlCommand cmd = new MySqlCommand(sql, con);
            cmd.CommandType = CommandType.Text;
            MySqlDataReader rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                lstComanyCode.Items.Add(rdr["CompanyCode"].ToString());
            }
            con.Close();
            if (lstComanyCode.Items.Count > 0)
            {
                lstComanyCode.SelectedIndex = 0;
                PerformIndexChangedAction();
            }
            
        }

        protected void cmdSave_Click(object sender, EventArgs e)
        {
            string CompanyCode = txtCompanyCode.Text;
            string CompanyName = txtComanyName.Text;
            string Password = txtPassword.Text;
            bool SignPdf = chkSignPdf.Checked;
            string sql = string.Empty;
            MySqlConnection con = GetConnection();
            MySqlCommand cmd = null;
            if (FileUpload1.HasFile)
            {
                HttpPostedFile postedfile = FileUpload1.PostedFile;
                Stream stream = postedfile.InputStream;
                BinaryReader binaryReader = new BinaryReader(stream);
                byte[] cert = binaryReader.ReadBytes((int)stream.Length);
                sql = "Update COMPANY set CompanyName = @CompanyName, CertificateFile = @CertificateFile, Certificate = @Certificate, Password = @Password, SignPdf = @SignPdf where CompanyCode = '" + CompanyCode + "'";
                cmd = new MySqlCommand(sql, con);
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.Add(new MySqlParameter("@CompanyName", MySqlDbType.VarChar)).Value = CompanyName;
                cmd.Parameters.Add(new MySqlParameter("@CertificateFile", MySqlDbType.Blob)).Value = Path.GetFileName(FileUpload1.FileName);
                cmd.Parameters.Add(new MySqlParameter("@Certificate", MySqlDbType.Binary)).Value = cert;
                cmd.Parameters.Add(new MySqlParameter("@Password", MySqlDbType.VarChar)).Value = Password;
                cmd.Parameters.Add(new MySqlParameter("@SignPdf", MySqlDbType.Int16)).Value = SignPdf;
                cmd.ExecuteNonQuery();
                string appPath = HttpContext.Current.Server.MapPath("~/App_Data");
                File.AppendAllText(appPath + "/app.log", DateTime.Now + " " + Session["Email"].ToString() + " Update the  company " + CompanyName);
                con.Close();
            }
            else
            {
                sql = "Update COMPANY set CompanyName = @CompanyName, Password = @Password, SignPdf = @SignPdf where CompanyCode = '" + CompanyCode + "'";
                cmd = new MySqlCommand(sql, con);
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.Add(new MySqlParameter("@CompanyName", MySqlDbType.VarChar)).Value = CompanyName;
                cmd.Parameters.Add(new MySqlParameter("@Password", MySqlDbType.VarChar)).Value = Password;
                cmd.Parameters.Add(new MySqlParameter("@SignPdf", MySqlDbType.Int16)).Value = SignPdf;
                cmd.ExecuteNonQuery();
                con.Close();
            }
        }

        protected void cmdDelete_Click(object sender, EventArgs e)
        {
            string CompanyCode = lstComanyCode.SelectedValue;
            if (!string.IsNullOrEmpty(CompanyCode))
            {
                MySqlConnection con = GetConnection();
                string sql = "Delete FROM COMPANY where CompanyCode ='" + CompanyCode + "'";
                MySqlCommand cmd = new MySqlCommand(sql, con);
                cmd.CommandType = CommandType.Text;
                cmd.ExecuteScalar();
                lstComanyCode.Items.Remove(CompanyCode);
                if (lstComanyCode.Items.Count > 0)
                    lstComanyCode.SelectedIndex = 0;
            }
        }
        private MySqlConnection GetConnection()
        {
            string cs = ConfigurationManager.ConnectionStrings["cs"].ConnectionString;
            MySqlConnection connection = new MySqlConnection(cs);
            connection.Open();
            return connection;
        }

        protected void lstComanyCode_SelectedIndexChanged(object sender, EventArgs e)
        {
            PerformIndexChangedAction();
        }

        private void PerformIndexChangedAction()
        {
            if (lstComanyCode.Items.Count > 0)
            {
                string CompanyCode = lstComanyCode.SelectedValue;
                MySqlConnection con = GetConnection();
                string sql = "SELECT *  FROM COMPANY where CompanyCode ='" + CompanyCode + "'";
                MySqlCommand cmd = new MySqlCommand(sql, con);
                cmd.CommandType = CommandType.Text;
                MySqlDataReader rdr = cmd.ExecuteReader();
                if (rdr.Read())
                {
                    txtCompanyCode.Text = rdr["CompanyCode"].ToString();
                    txtComanyName.Text = rdr["CompanyName"].ToString();
                    txtCertificateFile.Text = rdr["CertificateFile"].ToString();
                    txtPassword.Attributes.Add("value", rdr["Password"].ToString());
                    chkSignPdf.Checked = Convert.ToBoolean(rdr["SignPdf"]);
                    //txtPassword.Text = rdr["Password"].ToString();
                }
                con.Close();
            }
        }

        protected void ChkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (ChkShowPassword.Checked)
                txtPassword.TextMode = TextBoxMode.SingleLine;
            else
                txtPassword.TextMode = TextBoxMode.Password;
        }
    }
}