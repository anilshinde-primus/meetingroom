using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DocDigiSign.WebForms
{
    public partial class AdminCreation : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

            //cmdSetPass.Attributes.Add("onclick", "window.open('AdminPassword.aspx','_parent','height=300,width=300');return false");
            if (!IsPostBack)
            {
                FillCombo();
                GetEmployeeDetail();


            }
        }

        private void FillCombo()
        {
            MySqlConnection con = GetConnection();
            DataTable dt = new DataTable();
            string sql = "SELECT CompanyCode FROM Company";
            MySqlCommand cmd = new MySqlCommand(sql, con);
            cmd.CommandType = CommandType.Text;
            MySqlDataReader rdr = cmd.ExecuteReader();
            while(rdr.Read())
            {
                DropDownListCompanyCode.Items.Add(rdr["CompanyCode"].ToString());
            }
            if (DropDownListCompanyCode.Items.Count > 0)
                DropDownListCompanyCode.SelectedIndex = 0;
            con.Close();
        }

        protected void lnkInsert_Click(object sender, EventArgs e)
        {
            //Insert record
            if (!Page.IsValid)
                return;
            var footerRow = gvEmployee.FooterRow;
            if (footerRow != null)
            {
                //get your textbox instances
                var txtFname = (TextBox)footerRow.FindControl("txtfname");
                var txtLname = (TextBox)footerRow.FindControl("txtlname");
                var txtEmail = (TextBox)footerRow.FindControl("txtemail");
                var txtMobile = (TextBox)footerRow.FindControl("txtmobile");
                var txtPassword = (TextBox)footerRow.FindControl("txtpassword");
                var dlRoll = (DropDownList)footerRow.FindControl("DropDownListRoll");
                var txtSapUserID = (TextBox)footerRow.FindControl("txtSapUserID");
                var txtDesignation = (TextBox)footerRow.FindControl("txtDesig");
                string token = txtEmail.Text + txtPassword.Text;
                SHA256 sha256Hash = SHA256.Create();
                //token = Encryption.GetHash(sha256Hash, token);
                // Check for null
                if (txtFname != null && txtLname != null && txtEmail != null && txtPassword != null && dlRoll != null)
                {
                    try
                    {
                        MySqlConnection con = GetConnection();
                        string sql = "INSERT INTO USERS (FName, LName, Email, Mobile, Password, Roll, SAPSuerID, CompanyCode,Designation) VALUES (@FName,@LName,@Email,@Mobile,@Password,@Roll,@SAPSuerID,@CompanyCode,@Designation)";
                        MySqlCommand cmd = new MySqlCommand(sql, con);
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.Add(new MySqlParameter("@FName", MySqlDbType.VarChar)).Value = txtFname.Text;
                        cmd.Parameters.Add(new MySqlParameter("@LName", MySqlDbType.VarChar)).Value = txtLname.Text;
                        cmd.Parameters.Add(new MySqlParameter("@Email", MySqlDbType.VarChar)).Value = txtEmail.Text;
                        cmd.Parameters.Add(new MySqlParameter("@Mobile", MySqlDbType.VarChar)).Value = txtMobile.Text;
                        cmd.Parameters.Add(new MySqlParameter("@Password", MySqlDbType.VarChar)).Value = Encryption.Encrypt(txtPassword.Text);
                        cmd.Parameters.Add(new MySqlParameter("@Roll", MySqlDbType.VarChar)).Value = dlRoll.SelectedValue;
                        cmd.Parameters.Add(new MySqlParameter("@SAPSuerID", MySqlDbType.VarChar)).Value = txtSapUserID.Text;
                        cmd.Parameters.Add(new MySqlParameter("@CompanyCode", MySqlDbType.VarChar)).Value = DropDownListCompanyCode.SelectedValue;
                        cmd.Parameters.Add(new MySqlParameter("@Designation", MySqlDbType.VarChar)).Value = txtDesignation.Text;
                        cmd.ExecuteNonQuery();
                        con.Close();
                        GetEmployeeDetail();
                        Email em = new Email();
                        string htmlstr = "Dear " + txtFname.Text + ", <br> Welcom to DigiSign. Below is token for signing PDF file API <br>" + token;
                        em.SendEmail(txtEmail.Text, htmlstr);
                    }
                    catch (Exception ex ) { }
                }

            }
        }

        protected void gvEmployee_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        protected void gvEmployee_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            if (!Page.IsValid)
                return;
            int id = Convert.ToInt32(((Label)gvEmployee.Rows[e.RowIndex].FindControl("lblUSERID")).Text);
            string fname = ((TextBox)gvEmployee.Rows[e.RowIndex].FindControl("txtempfname")).Text;
            string lname = ((TextBox)gvEmployee.Rows[e.RowIndex].FindControl("txtemplname")).Text;
            string mail = ((TextBox)gvEmployee.Rows[e.RowIndex].FindControl("txtempemail")).Text;
            string mobile = ((TextBox)gvEmployee.Rows[e.RowIndex].FindControl("txtempmobile")).Text;
            string roll = ((DropDownList)gvEmployee.Rows[e.RowIndex].FindControl("DropDownListempRoll")).Text;
            string SapUserID = ((TextBox)gvEmployee.Rows[e.RowIndex].FindControl("txtempSapUserID")).Text;
            string Designation = ((TextBox)gvEmployee.Rows[e.RowIndex].FindControl("txtDesignation")).Text;
            MySqlConnection con = GetConnection();
            string sql = "UPDATE USERS SET FName = @fname, LName = @lname, Email = @mail, Mobile= @Mobile, roll = @roll, SAPSuerID = @SapUserID,Designation = @Designation WHERE UserID =" + id;
            MySqlCommand cmd = new MySqlCommand(sql, con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.Add(new MySqlParameter("@fname", MySqlDbType.VarChar)).Value = fname;
            cmd.Parameters.Add(new MySqlParameter("@lname", MySqlDbType.VarChar)).Value = lname;
            cmd.Parameters.Add(new MySqlParameter("@mail", MySqlDbType.VarChar)).Value = mail;
            cmd.Parameters.Add(new MySqlParameter("@Mobile", MySqlDbType.VarChar)).Value = mobile;
            cmd.Parameters.Add(new MySqlParameter("@roll", MySqlDbType.VarChar)).Value = roll;
            cmd.Parameters.Add(new MySqlParameter("@SapUserID", MySqlDbType.VarChar)).Value = SapUserID;
            cmd.Parameters.Add(new MySqlParameter("@Designation", MySqlDbType.VarChar)).Value = Designation;
            cmd.ExecuteNonQuery();
            con.Close();
            gvEmployee.EditIndex = -1;// no row in edit mode  
            GetEmployeeDetail();
        }
        protected void gvEmployee_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int id = Convert.ToInt32(((Label)gvEmployee.Rows[e.RowIndex].FindControl("lblUSERID")).Text);
            MySqlConnection con = GetConnection();
            string sql = "DELETE FROM USERS WHERE UserID =" + id;
            MySqlCommand cmd = new MySqlCommand(sql, con);
            cmd.ExecuteNonQuery();
            GetEmployeeDetail();
        }
        protected void gvEmployee_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvEmployee.EditIndex = e.NewEditIndex;
            GetEmployeeDetail();
        }
        protected void gvEmployee_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvEmployee.EditIndex = -1;
            GetEmployeeDetail();
        }
        private void GetEmployeeDetail()
        {
            MySqlConnection con = GetConnection();
            DataTable dt = new DataTable();
            string sql = "SELECT * FROM USERS where CompanyCode ='" + DropDownListCompanyCode.SelectedValue + "'";

            //OleDbDataAdapter dataAdapter = new OleDbDataAdapter(sql, con);
            DataTable dataTable = new DataTable();
            MySqlCommand cmd = new MySqlCommand(sql, con);
            IDataReader dr = cmd.ExecuteReader();
            dt.Load(dr);
            if (dt.Rows.Count > 0)
                gvEmployee.DataSource = dt;
            else
                gvEmployee.DataSource = GetEmptyEmployee();
            gvEmployee.DataBind();
            con.Close();
        }

        private object GetEmptyEmployee()
        {
            DataTable dtEmpty = new DataTable();
            //Here ensure that you have added all the column available in your gridview
            dtEmpty.Columns.Add("UserID", typeof(string));
            dtEmpty.Columns.Add("SAPSuerID", typeof(string));
            dtEmpty.Columns.Add("FName", typeof(string));
            dtEmpty.Columns.Add("LName", typeof(string));
            dtEmpty.Columns.Add("Email", typeof(string));
            dtEmpty.Columns.Add("Mobile", typeof(string));
            dtEmpty.Columns.Add("Password", typeof(string));
            dtEmpty.Columns.Add("Roll", typeof(string));
            dtEmpty.Columns.Add("Designation", typeof(string));
            DataRow datatRow = dtEmpty.NewRow();

            //Inserting a new row,datatable .newrow creates a blank row
            dtEmpty.Rows.Add(datatRow);//adding row to the datatable
            return dtEmpty; ;
        }
        private MySqlConnection GetConnection()
        {
            string cs = ConfigurationManager.ConnectionStrings["cs"].ConnectionString;
            MySqlConnection connection = new MySqlConnection(cs);
            connection.Open();
            return connection;
        }

        protected void gvEmployee_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvEmployee.PageIndex = e.NewPageIndex;
            GetEmployeeDetail();
        }

        protected void DropDownListCompanyCode_SelectedIndexChanged(object sender, EventArgs e)
        {
            GetEmployeeDetail();
        }
    }
}