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
    public partial class IndividualUser : System.Web.UI.Page
    {
        void Page_PreInit(Object sender, EventArgs e)
        {
            if(Session["Roll"].ToString() == "Suser")
                this.MasterPageFile = "~/CompanySetting.Master";
            else
                this.MasterPageFile = "~/Site.Master";
        }
        protected void Page_Load(object sender, EventArgs e)
        {

            if (!IsPostBack)
            {
                Email.Enabled = false;
                LoadData();
            }
        }

        private void LoadData()
        {
            MySqlConnection con = GetConnection();
            string sql = "SELECT * FROM USERS WHERE UserID = " + Session["UserID"];
            MySqlCommand cmd = new MySqlCommand(sql, con);
            MySqlDataReader rdr = cmd.ExecuteReader();
            if(rdr.Read())
            {
                FName.Text = rdr["FName"].ToString();
                LName.Text = rdr["LName"].ToString();
                Email.Text = rdr["Email"].ToString();
                txtDesignation.Text = rdr["Designation"].ToString();
                //Password.Text = Encryption.Decrypt(rdr["Password"].ToString());
                Password.Attributes.Add("value", Encryption.Decrypt(rdr["Password"].ToString()));
            }
            con.Close();
        }

        protected void Save_Click(object sender, EventArgs e)
        {
            MySqlConnection con = GetConnection();
            string sql = "UPDATE USERS SET FName = @fname, LName = @lname, Password = @password, Designation = @Designation WHERE UserID =" + Session["UserID"];
            MySqlCommand cmd = new MySqlCommand(sql, con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.Add(new MySqlParameter("@fname", MySqlDbType.VarChar)).Value = FName.Text;
            cmd.Parameters.Add(new MySqlParameter("@lname", MySqlDbType.VarChar)).Value = LName.Text;
            string pass = Encryption.Encrypt(Password.Text);
            cmd.Parameters.Add(new MySqlParameter("@password", MySqlDbType.VarChar)).Value = pass;
            cmd.Parameters.Add(new MySqlParameter("@Designation", MySqlDbType.VarChar)).Value = txtDesignation.Text;
            cmd.ExecuteNonQuery();
            Session["Name"] = FName.Text + " " + LName.Text;
            Label lblMasterStatus = (Label)Master.FindControl("lblLoginPerson");
            lblMasterStatus.Text = Session["Name"].ToString();
            con.Close();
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