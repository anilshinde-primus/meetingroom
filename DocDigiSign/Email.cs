using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Net;
using System.Net.Mail;
using System.Data.OleDb;
using System.Configuration;

namespace DocDigiSign
{
    public class Email
    {
        public void SendEmail(string ToMailAddress, string htmlString)
        {
            OleDbConnection con = GetConnection();
            string sql = "SELECT * FROM [EMAILSETINGS]";
            OleDbCommand cmd = new OleDbCommand(sql, con);
            OleDbDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                string FromMailAddress = reader["FromMailAddress"].ToString();
                string Password = reader["Password"].ToString();
                string SmtpHost = reader["SmtpHost"].ToString();
                int Port = Convert.ToInt32(reader["Port"]);
                try
                {
                    MailMessage message = new MailMessage();
                    SmtpClient smtp = new SmtpClient();
                    message.From = new MailAddress(FromMailAddress);
                    message.To.Add(new MailAddress(ToMailAddress));
                    message.Subject = "API Token";
                    message.IsBodyHtml = true; //to make message body as html  
                    message.Body = htmlString;
                    smtp.Port = Port;
                    smtp.Host = SmtpHost; //for gmail host  
                    smtp.EnableSsl = true;
                    smtp.UseDefaultCredentials = false;
                    smtp.Credentials = new NetworkCredential(FromMailAddress, Password);
                    smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                    smtp.Send(message);
                }
                catch (Exception) { }
            }
            con.Close();
        }
        private OleDbConnection GetConnection()
        {
            string cs = ConfigurationManager.ConnectionStrings["cs"].ConnectionString;
            OleDbConnection connection = new OleDbConnection(cs);
            connection.Open();
            return connection;
        }
    }
}