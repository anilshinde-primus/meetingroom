using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using MySql.Data.MySqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DocDigiSign.WebForms
{
    public partial class MailConfig : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                MySqlConnection con = GetConnection();
                string sql = "SELECT *  FROM EMAILSETTINGS";
                MySqlCommand cmd = new MySqlCommand(sql, con);
                cmd.CommandType = CommandType.Text;
                MySqlDataReader rdr = cmd.ExecuteReader();
                if (rdr.Read())
                {
                    txtFromMail.Text = rdr["FromMailAddress"].ToString();
                    txtSmtpHost.Text = rdr["SmtpHost"].ToString();
                    txtPort.Text = rdr["Port"].ToString();
                    txtPassword.Text = rdr["Password"].ToString();
                }
                con.Close();
            }
        }

        protected void cmdSave_Click(object sender, EventArgs e)
        {
            MySqlConnection con = GetConnection();
            string sql = "Delete  FROM EMAILSETTINGS";
            MySqlCommand cmd = new MySqlCommand(sql, con);
            cmd.CommandType = CommandType.Text;
            cmd.ExecuteNonQuery();
            sql = "INSERT INTO EMAILSETTINGS (FromMailAddress, SmtpHost, Port, Password) VALUES(@FromMailAddress, @SmtpHost, @Port, @Password)";
            cmd = new MySqlCommand(sql, con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.Add(new MySqlParameter("@FromMailAddress", MySqlDbType.VarChar)).Value = txtFromMail.Text;
            cmd.Parameters.Add(new MySqlParameter("@SmtpHost", MySqlDbType.VarChar)).Value = txtSmtpHost.Text;
            cmd.Parameters.Add(new MySqlParameter("@Port", MySqlDbType.Int32)).Value = Convert.ToInt32(txtPort.Text);
            cmd.Parameters.Add(new MySqlParameter("@Password", MySqlDbType.VarChar)).Value = txtPassword.Text;
            cmd.ExecuteNonQuery();
        }
        private MySqlConnection GetConnection()
        {
            string cs = ConfigurationManager.ConnectionStrings["cs"].ConnectionString;
            MySqlConnection connection = new MySqlConnection(cs);
            connection.Open();
            return connection;
        }
    }
}