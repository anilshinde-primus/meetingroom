using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using MySql.Data.MySqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;

namespace DocDigiSign.WebForms
{
    public partial class DocumentType : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
                GetDocument();
        }

        private void GetDocument()
        {
            MySqlConnection con = GetConnection();
            DataTable dt = new DataTable();
            string sql = "SELECT * FROM DOCUMENT WHERE CompanyCode = '" + Session["CCode"].ToString() + "'";

            //OleDbDataAdapter dataAdapter = new OleDbDataAdapter(sql, con);
            DataTable dataTable = new DataTable();
            MySqlCommand cmd = new MySqlCommand(sql, con);
            IDataReader dr = cmd.ExecuteReader();
            dt.Load(dr);
            if (dt.Rows.Count > 0)
                gvDocument.DataSource = dt;
            else
                gvDocument.DataSource = GetEmptyDocDataTable();
            gvDocument.DataBind();
            con.Close();
        }

        private DataTable GetEmptyDocDataTable()
        {
            DataTable dtEmpty = new DataTable();
            //Here ensure that you have added all the column available in your gridview
            dtEmpty.Columns.Add("DocID", typeof(string));
            dtEmpty.Columns.Add("DocumentType", typeof(string));
            dtEmpty.Columns.Add("Prefix", typeof(string));
            DataRow datatRow = dtEmpty.NewRow();

            //Inserting a new row,datatable .newrow creates a blank row
            dtEmpty.Rows.Add(datatRow);//adding row to the datatable
            return dtEmpty; ;
        }

        protected void lnkInsert_Click(object sender, EventArgs e)
        {
            var footerRow = gvDocument.FooterRow;
            if (footerRow != null)
            {
                //get your textbox instances
                var txtDocType = (TextBox)footerRow.FindControl("txtEditDocType");
                var txtPrefix = (TextBox)footerRow.FindControl("txtEditPrefix");
                MySqlConnection con = null;
                // Check for null
                if (txtDocType != null && txtPrefix != null )
                {
                    try
                    {
                        con = GetConnection();
                        string sql = "INSERT INTO DOCUMENT (DocumentType, Prefix, CompanyCode) VALUES (@DocumentType,@Prefix,@CompanyCode)";
                        MySqlCommand cmd = new MySqlCommand(sql, con);
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.Add(new MySqlParameter("@DocumentType", MySqlDbType.VarChar)).Value = txtDocType.Text;
                        cmd.Parameters.Add(new MySqlParameter("@Prefix", MySqlDbType.VarChar)).Value = txtPrefix.Text;
                        cmd.Parameters.Add(new MySqlParameter("@CompanyCode", MySqlDbType.VarChar)).Value = Convert.ToString(Session["CCode"]);
                        cmd.ExecuteNonQuery();
                        string appPath = HttpContext.Current.Server.MapPath("~/App_Data");
                        File.AppendAllText(appPath + "/app.log", DateTime.Now + " " + Session["Email"].ToString() + " Added new document type " + txtDocType.Text + Environment.NewLine);
                    }
                    catch(Exception ) { }
                    finally { con.Close(); }
                    
                    GetDocument();
                }
            }
        }

        protected void gvDocument_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            int id = Convert.ToInt32(((Label)gvDocument.Rows[e.RowIndex].FindControl("Label1")).Text);
            string doctype = ((TextBox)gvDocument.Rows[e.RowIndex].FindControl("txtDocType")).Text;
            string prefix = ((TextBox)gvDocument.Rows[e.RowIndex].FindControl("txtPrefix")).Text;


            MySqlConnection con = GetConnection();
            string sql = "UPDATE DOCUMENT SET DocumentType = @DocumentType, Prefix = @Prefix WHERE DocID =" + id;
            MySqlCommand cmd = new MySqlCommand(sql, con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.Add(new MySqlParameter("@DocumentType", MySqlDbType.VarChar)).Value = doctype;
            cmd.Parameters.Add(new MySqlParameter("@Prefix", MySqlDbType.VarChar)).Value = prefix;
            cmd.ExecuteNonQuery();
            string appPath = HttpContext.Current.Server.MapPath("~/App_Data");
            File.AppendAllText(appPath + "/app.log", DateTime.Now + " " + Session["Email"].ToString() + " change the document type " + doctype + Environment.NewLine);
            con.Close();
            gvDocument.EditIndex = -1;// no row in edit mode  
            GetDocument();
        }

        protected void gvDocument_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int id = Convert.ToInt32(((Label)gvDocument.Rows[e.RowIndex].FindControl("Label1")).Text);
            MySqlConnection con = GetConnection();
            string sql = "DELETE FROM DOCUMENT WHERE DocID =" + id;
            MySqlCommand cmd = new MySqlCommand(sql, con);
            string appPath = HttpContext.Current.Server.MapPath("~/App_Data");
            File.AppendAllText(appPath + "/app.log", DateTime.Now + " " + Session["Email"].ToString() + " delete the document type " + id + Environment.NewLine);
            cmd.ExecuteNonQuery();
            GetDocument();
        }

        protected void gvDocument_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvDocument.EditIndex = -1;
            GetDocument();
        }

        protected void gvDocument_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvDocument.EditIndex = e.NewEditIndex;
            GetDocument();
        }
        private MySqlConnection GetConnection()
        {
            string cs = ConfigurationManager.ConnectionStrings["cs"].ConnectionString;
            MySqlConnection connection = new MySqlConnection(cs);
            connection.Open();
            return connection;
        }
        protected void gvDocument_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvDocument.PageIndex = e.NewPageIndex;
            GetDocument();
        }
    }
}