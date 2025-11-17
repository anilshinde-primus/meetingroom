using System;
using System.Collections.Generic;
using System.Configuration;
using MySql.Data.MySqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Net.Mail;
using System.Text;
using System.Net;

namespace DocDigiSign.WebForms
{
    public partial class Login : System.Web.UI.Page
    {
        int user;
        string email;
        string Password;
        string Roll;
        string CCode;
        string Name;
        string SendedOtp;
        string mobileNo;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                FillListComany();

            }
        }
        protected void cmdSubmit_Click(object sender, EventArgs e)
        {
            //string AppPath = "c:/Database/";


            string cs = ConfigurationManager.ConnectionStrings["cs"].ConnectionString;
            try
            {
                MySqlConnection connection = new MySqlConnection(cs);

                connection.Open();
                try
                {
                    string sql;
                    if (chkLoginAsSsuer.Checked)
                        sql = "SELECT * FROM Users WHERE Email = '" + txtUsername.Text + "' and Roll = 'Suser'";
                    else
                        sql = "SELECT * FROM Users WHERE Email = '" + txtUsername.Text + "' and CompanyCode = '" + DropDownListCompany.SelectedItem.Text + "'";
                    MySqlCommand cmd = new MySqlCommand(sql, connection);
                    MySqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        user = Convert.ToInt32(reader["UserID"]);
                        email = reader["Email"] as string;
                        Password = reader["Password"] as string;
                        Roll = reader["Roll"].ToString();
                        CCode = reader["CompanyCode"].ToString();
                        Name = reader["FName"] as string + " " + reader["LName"] as string;
                        //mobileNo = reader["Mobile"].ToString();
                        Session["Email"] = email;
                        Session["Mobile"] = mobileNo;
                        Session["AUTHNTICATE"] = true;
                        Session["UserID"] = user;
                        Session["Roll"] = Roll;
                        Session["Name"] = Name;
                        Session["CCode"] = CCode;
                    }
                    else
                    {
                        lblMsg.Text = "Invalid User name";
                        return;

                    }
                    reader.Close();
                    if (Encryption.Decrypt(Password) != txtPassword.Text)
                    {
                        lblMsg.Text = "Invalid Password";
                        string appPath = HttpContext.Current.Server.MapPath("~/App_Data");
                        File.AppendAllText(appPath + "/app.log", DateTime.Now + " Failed " + txtUsername.Text + "try login with wromg password" + Environment.NewLine);
                    }
                    else
                    {
                        //divlogin.Visible = false;
                        //divPop.Attributes.Add("style", "display:block");
                        //divPop.Visible = true;
                        //SendedOtp = GenerateOtp();
                        //Session["SendedOtp"] = SendedOtp;
                        //SendOtp(SendedOtp,Session["Email"].ToString(), Session["Mobile"].ToString());
                        string appPath = HttpContext.Current.Server.MapPath("~/App_Data");
                        File.AppendAllText(appPath + "/app.log", DateTime.Now + " " + txtUsername.Text + " login as " + Session["Roll"].ToString() + Environment.NewLine);
                        if (Session["Roll"].ToString() == "Suser")
                            Response.Redirect("~/WebForms/CompanyReg.aspx");
                        else
                            Response.Redirect("~/Default.aspx");
                    }
                }
                catch (Exception) { }
                finally { connection.Close(); }

            }
            catch (Exception ex)
            {
                lblMsg.Text = "Connection problem" + ex.Message;
                string appPath = HttpContext.Current.Server.MapPath("~/App_Data");
                File.AppendAllText(appPath + "/app.log", DateTime.Now + " Failed " + ex.Message + Environment.NewLine);
            }
        }

        private void SendOtp(string sendedOtp, string RecipientEmail, string RecipientMobile)
        {
            string SenderEmail = string.Empty;
            string Password = string.Empty;
            string SntpHostt = string.Empty;
            string Port = string.Empty;
            string strSubject = string.Empty;
            string strMsg = string.Empty;
            string cs = ConfigurationManager.ConnectionStrings["cs"].ConnectionString;
            MySqlConnection connection = new MySqlConnection(cs);
            connection.Open();
            try
            {
                string sql = "Select * from emailsettings";
                MySqlCommand cmd = new MySqlCommand(sql, connection);
                MySqlDataReader rdr = cmd.ExecuteReader();
                if (rdr.Read())
                {
                    SenderEmail = rdr["SenderEmail"].ToString();
                    Password = rdr["Password"].ToString();
                    SntpHostt = rdr["SntpHost"].ToString();
                    Port = rdr["Port"].ToString();
                    rdr.Close();
                    MailMessage objMailMsg = new MailMessage();
                    objMailMsg.From = new MailAddress(SenderEmail);
                    objMailMsg.To.Add(new MailAddress(RecipientEmail));

                    objMailMsg.BodyEncoding = Encoding.UTF8;
                    objMailMsg.Subject = "OTP for DocDigiSign";
                    objMailMsg.Body = "Your one time password for DocDigiSign is " + sendedOtp;
                    // prepare to send mail via SMTP transport
                    SmtpClient smtp = new SmtpClient();
                    smtp.Host = SntpHostt;
                    smtp.Port = Convert.ToInt32(Port);
                    smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                    System.Net.NetworkCredential credential = new System.Net.NetworkCredential();
                    credential.UserName = SenderEmail;
                    credential.Password = Password;
                    smtp.UseDefaultCredentials = false;
                    smtp.Credentials = credential;
                    smtp.EnableSsl = true;
                    smtp.Send(objMailMsg);
                }
                else
                {
                    rdr.Close();
                    lblotp.Text = "Unable to send Otp on Email ";
                }
            }
            catch(Exception ex)
            {
                //lblotp.Text = "Unable to send Otp on Email ";
                lblotp.Text = ex.Message + Environment.NewLine;
            }
            try
            {
                string sql = "Select * from mobilesettings";
                MySqlCommand cmd = new MySqlCommand(sql, connection);
                MySqlDataReader rdr = cmd.ExecuteReader();
                if (rdr.Read())
                {
                    string AccountSID = rdr["AccountSID"].ToString();
                    string AuthToken = rdr["AuthToken"].ToString();
                    string MobileNumber = rdr["MobileNumber"].ToString();
                    string URL = rdr["URL"].ToString();
                    rdr.Close();
                    string encoded = System.Convert.ToBase64String(System.Text.Encoding.GetEncoding("ISO-8859-1").GetBytes(AccountSID + ":" + AuthToken));
                    ServicePointManager.Expect100Continue = true;
                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                    HttpWebRequest endpointRequest = (HttpWebRequest)HttpWebRequest.Create(URL);
                    endpointRequest.Method = "POST";
                    endpointRequest.ContentType = "application/x-www-form-urlencoded";
                    endpointRequest.Headers.Add("Authorization", "Basic " + encoded);
                    List<KeyValuePair<string, string>> formField = new List<KeyValuePair<string, string>>
                    {
                        new KeyValuePair<string, string>("To", RecipientMobile),
                        new KeyValuePair<string, string>("From", MobileNumber),
                        new KeyValuePair<string, string>("Body", "Your one time password for DocDigiSign is " + sendedOtp)
                    };
                    string body = string.Join("&", formField.Select(kvp => $"{kvp.Key}={kvp.Value}"));
                    ASCIIEncoding ascii = new ASCIIEncoding();
                    byte[] postBytes = ascii.GetBytes(body);
                    endpointRequest.ContentLength = postBytes.Length;
                    using (System.IO.Stream requestStream = endpointRequest.GetRequestStream())
                    {
                        requestStream.Write(postBytes, 0, postBytes.Length);
                    }
                    WebResponse webResp = endpointRequest.GetResponse();
                    var responseString = new StreamReader(webResp.GetResponseStream()).ReadToEnd();
                }
                else
                {
                    lblotp.Text += "Unable to send Otp on Mobile ";
                }
            }
            catch(Exception ex)
            {
                //lblotp.Text += "Unable to send Otp on Mobile " + ex.Message;
                lblotp.Text +=  ex.Message;
            }
        }

        private string GenerateOtp()
        {
            var chars1 = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz1234567890";
            var stringChars1 = new char[6];
            var random1 = new Random();

            for (int i = 0; i < stringChars1.Length; i++)
            {
                stringChars1[i] = chars1[random1.Next(chars1.Length)];
            }
            return new String(stringChars1);
        }

        protected void chkLoginAsSsuer_CheckedChanged(object sender, EventArgs e)
        {
            if (chkLoginAsSsuer.Checked)
            {
                DropDownListCompany.Enabled = false;
                Label2.Enabled = false;
            }
            else
            {
                DropDownListCompany.Enabled = true;
                Label2.Enabled = true;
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
                DropDownListCompany.Items.Add(rdr["CompanyCode"].ToString());
            }
            con.Close();
            if (DropDownListCompany.Items.Count > 0)
            {
                DropDownListCompany.SelectedIndex = 0;

            }

        }
        private MySqlConnection GetConnection()
        {
            string cs = ConfigurationManager.ConnectionStrings["cs"].ConnectionString;
            MySqlConnection connection = new MySqlConnection(cs);
            connection.Open();
            return connection;
        }
        protected void cmdVerify_Click(object sender, EventArgs e)
        {
            string reciveopt = TextOTP.Text;
            if (Session["SendedOtp"].ToString() == reciveopt)
            {
                
                if (Session["Roll"].ToString() == "Suser")
                    Response.Redirect("~/WebForms/CompanyReg.aspx");
                else
                    Response.Redirect("~/Default.aspx");
            }
            else
            {
                lblotp.Text = "Pleae enter correct OTP.";
            }
        }
        protected void resend_Click(object sender, EventArgs e)
        {
            SendedOtp = GenerateOtp();
            Session["SendedOtp"] = SendedOtp;
            SendOtp(SendedOtp, Session["Email"].ToString(), Session["Mobile"].ToString()); ;
        }
    }
}