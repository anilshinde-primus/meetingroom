using DocDigiSign.WebForms;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using MySql.Data.MySqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using System.Web.Script.Serialization;
using System.Threading;

namespace DocDigiSign.Controllers
{
    public class SignPdfController : ApiController
    {
        
        private void GetCertificateAndFolder(string ccode, ref byte[] cerificate, ref string passord)
        {
            MySqlConnection con = GetConnection();
            string sql = "Select Certificate,Password from Company where CompanyCode  = '" + ccode + "'";
            MySqlCommand cmd = new MySqlCommand(sql, con);
            cmd.CommandType = CommandType.Text;
            MySqlDataReader rdr = cmd.ExecuteReader();
            if (rdr.Read())
            {
                cerificate = (byte[])rdr["Certificate"];
                passord = rdr["Password"].ToString();
            }
            con.Close();
        }

        private int GetDocByDocType(string documentType, string Ccode)
        {
            MySqlConnection con = GetConnection();
            int id = 0;
            try
            {
                string sql = "Select DocID FROM DOCUMENT where DocumentType = '" + documentType + "' and CompanyCode = '" + Ccode + "'";
                MySqlCommand cmd = new MySqlCommand(sql, con);
                cmd.CommandType = CommandType.Text;
                MySqlDataReader rdr = cmd.ExecuteReader();
                if (rdr.Read())
                {
                   id = Convert.ToInt32(rdr["DocID"]);
                }
            }
            catch(Exception ) { throw; }
            con.Close();
            return id;
        }

        private int GetDocByPrefix(string prifix)
        {
            MySqlConnection con = GetConnection();
            string sql = "Select DocID FROM DOCUMENT where Prefix = '" + prifix + "'";
            MySqlCommand cmd = new MySqlCommand(sql, con);
            cmd.CommandType = CommandType.Text;
            MySqlDataReader rdr = cmd.ExecuteReader();
            int id = 0;
            if(rdr.Read())
            {
                id = Convert.ToInt32(rdr["DocID"]);
            }
            con.Close();
            return id;
        }
        private string getUserID(string SapUserID, string ccode)
        {
            MySqlConnection con = GetConnection();
            string sql = "Select * FROM USERS where SAPSuerID = '" + SapUserID + "' and CompanyCode = '" + ccode + "'";
            MySqlCommand cmd = new MySqlCommand(sql, con);
            cmd.CommandType = CommandType.Text;
            MySqlDataReader rdr = cmd.ExecuteReader();
            string id = string.Empty;
            if (rdr.Read())
            {
                id = rdr["FName"].ToString() + " " + rdr["LName"].ToString() + Environment.NewLine + rdr["Designation"].ToString();
            }
            con.Close();
            return id;
        }

        private SignParameter getParameters(int docid)
        {
            SignParameter sigPara = null;
            MySqlConnection con = GetConnection();
            string sql = "Select Json FROM SETTINGS where DocID = " + docid ;
            MySqlCommand cmd = new MySqlCommand(sql, con);
            cmd.CommandType = CommandType.Text;
            MySqlDataReader rdr = cmd.ExecuteReader();
            string json;
            if (rdr.Read())
            {
                json = rdr["json"].ToString();
                sigPara = new JavaScriptSerializer().Deserialize<SignParameter>(json);
            }
            con.Close();
            return sigPara;
        }
        private int GetStoreAtServer(string Ccode, ref string Fpath)
        {
            MySqlConnection con = GetConnection();
            int id = 0;
            try
            {
                string sql = "Select StoreAtServer, FolderLocation FROM company where CompanyCode = '" + Ccode + "'";
                MySqlCommand cmd = new MySqlCommand(sql, con);
                cmd.CommandType = CommandType.Text;
                MySqlDataReader rdr = cmd.ExecuteReader();
                if (rdr.Read())
                {
                    id = Convert.ToInt32(rdr["StoreAtServer"]);
                    Fpath = rdr["FolderLocation"].ToString();
                }
            }
            catch (Exception) { throw; }
            con.Close();
            return id;
        }
        private MySqlConnection GetConnection()
        {
            string cs = ConfigurationManager.ConnectionStrings["cs"].ConnectionString;
            MySqlConnection connection = new MySqlConnection(cs);
            connection.Open();
            return connection;
        }
        public HttpResponseMessage Post([FromUri] string PREFIX = "", string NAME = "", string ODN = "")
        {
            string appPath = HttpContext.Current.Server.MapPath("~/App_Data");
            File.AppendAllText(appPath + "/app.log", DateTime.Now + " Sign Pdf API Called" + Environment.NewLine);
            var httpRequest = HttpContext.Current.Request;
            string documentType = "";
            if (string.IsNullOrEmpty(PREFIX))
                documentType = httpRequest.Headers["documentType"].ToString();
            string SapUserID = httpRequest.Headers["sapuserid"].ToString();
            string ccode = httpRequest.Headers["companycode"].ToString();
            if (string.IsNullOrEmpty(ccode))
            {
                File.AppendAllText(appPath + "/app.log", DateTime.Now + " Failed Invalid company code" + Environment.NewLine);
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Invalid company code");
            }
            string userid = getUserID(SapUserID, ccode);
            if (string.IsNullOrEmpty(userid))
            {
                File.AppendAllText(appPath + "/app.log", DateTime.Now + " Failed Invalid SAP user id" + Environment.NewLine);
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Invalid SAP user id");
            }
            int docid = -1;
            if (!string.IsNullOrEmpty(PREFIX))
                docid = GetDocByPrefix(PREFIX);
            else
                docid = GetDocByDocType(documentType, ccode);
            if (docid <= 0)
            {
                File.AppendAllText(appPath + "/app.log", DateTime.Now + " Failed Invalid header or query parameter" + Environment.NewLine);
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Invalid header or query parameter");
            }
            byte[] Cerificate = null;
            string Password = string.Empty;
            string GoogleDriveCredentials = string.Empty;
            string fname = string.Empty;
            GetCertificateAndFolder(ccode, ref Cerificate, ref Password);
            try
            {
                HttpPostedFile Inputfile = null;
                Stream FileStream = null;

                Inputfile = httpRequest.Files[0];
                FileStream = Inputfile.InputStream;

                if (Inputfile != null && FileStream != null)
                {
                    if (Inputfile.FileName.EndsWith(".pdf"))
                    {
                        fname = Path.GetFileName(Inputfile.FileName);
                        PdfReader PdfFile = new PdfReader(FileStream);

                        PdfEncryption PDFEnc = new PdfEncryption();
                        PdfMetaData PdfMD = new PdfMetaData();
                        PdfMD.Info = PdfFile.Info;
                        DigitalCertificate Cert = null;
                        SignParameter PP = getParameters(docid);
                        try
                        {
                            string tsaUrl = PP.TSAUrl == "" ? null : PP.TSAUrl;
                            //string temp = PP.CertificatePath.ToString();
                            Cert = new DigitalCertificate(Cerificate, Password, tsaUrl, PP.TSAUser, PP.TSAPassword);
                        }
                        catch (Exception ex)
                        {
                            File.AppendAllText(appPath + "/app.log", DateTime.Now + " Failed " + ex.Message + Environment.NewLine);
                            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, ex.Message);

                        }
                        PDFEnc.UserPwd = PP.OpenPassword;
                        PDFEnc.OwnerPwd = PP.PermissionsPassword;
                        if (PP.DocumentAssembly) PDFEnc.Permissions.Add(permissionType.Assembly); //Assembly
                        else PDFEnc.Permissions.Remove(permissionType.Assembly);
                        if (PP.ContentCopying) PDFEnc.Permissions.Add(permissionType.Copy); //Copy
                        else PDFEnc.Permissions.Remove(permissionType.Copy);
                        if (PP.Printing) PDFEnc.Permissions.Add(permissionType.Printing); //Printing
                        else PDFEnc.Permissions.Remove(permissionType.Printing);
                        if (PP.FormFieldFill) PDFEnc.Permissions.Add(permissionType.FillIn); //FillIn
                        else PDFEnc.Permissions.Remove(permissionType.FillIn);
                        if (PP.ChagingDocument) PDFEnc.Permissions.Add(permissionType.ModifyContent); //ModifyContent
                        else PDFEnc.Permissions.Remove(permissionType.ModifyContent);
                        if (PP.ModifyAnnotations) PDFEnc.Permissions.Add(permissionType.ModifyAnnotation); //ModifyAnnotation
                        else PDFEnc.Permissions.Remove(permissionType.ModifyAnnotation);
                        if (PP.PrintRasterImage) PDFEnc.Permissions.Add(permissionType.DegradedPrinting); //DegradedPrinting
                        else PDFEnc.Permissions.Remove(permissionType.DegradedPrinting);
                        if (PP.DocumentReadByAcrobat) PDFEnc.Permissions.Add(permissionType.ScreenReaders); //ScreenReaders
                        else PDFEnc.Permissions.Remove(permissionType.ScreenReaders);

                        PDFSigner pdfs = new PDFSigner(PdfFile, null, Cert, PdfMD);
                        PDFSignatureAP sigAp = new PDFSignatureAP();

                        sigAp.SigReason = PP.Reason;
                        sigAp.SigContact = PP.Contact;
                        sigAp.SigLocation = PP.Location;
                        sigAp.Visible = PP.VisibleSignature;
                        sigAp.Multi = PP.MultiSign;
                        if (PP.PageNumber == 0)
                            sigAp.Page = 1;
                        else if (PP.PageNumber == 1)
                            sigAp.Page = PdfFile.NumberOfPages == 1 ? 1 : PdfFile.NumberOfPages - 1;
                        else
                            sigAp.Page = PdfFile.NumberOfPages;
                        sigAp.CustomText = PP.CustomeText;
                        if (String.IsNullOrEmpty(NAME))
                            sigAp.CustomText = userid + Environment.NewLine + DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss") + PP.CustomeText;
                        else
                            sigAp.CustomText = NAME + Environment.NewLine + DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss") + PP.CustomeText;

                        if (PP.SignImage != null)
                            sigAp.RawData = PP.SignImage;
                        //calculating accutal position
                        PaperSize rect = new PaperSize();
                        float H, W;
                        float h, w;
                        if (PP.PortraitLandscape)
                        {
                            H = rect.PHeight(PP.PageInd) * 2.83465f;
                            W = rect.PWidth(PP.PageInd) * 2.83465f;
                            h = 297;
                            w = 210;
                        }
                        else
                        {
                            H = rect.PWidth(PP.PageInd) * 2.83465f;
                            W = rect.PHeight(PP.PageInd) * 2.83465f;
                            h = 210;
                            w = 297;
                        }
                        sigAp.SigX = PP.SignLeftPos * (W / w);
                        sigAp.SigY = (h - (PP.SignBottomPos + PP.SignHeight)) * (H / h);
                        sigAp.SigW = PP.SignWidth * 2.83465f;
                        sigAp.SigH = PP.SignHeight * 2.83465f;
                        MemoryStream ms = new MemoryStream(pdfs.Sign(sigAp, PP.EnableEncryption, PDFEnc));
                        PdfFile.Close();
                        //*************************Return Sign PDF********************************************
                        ms.Seek(0, SeekOrigin.Begin);
                        string Fpath = string.Empty;
                        if (GetStoreAtServer(ccode, ref Fpath) == 1)
                        {
                            using (FileStream file = new FileStream(Fpath + "\\" + ODN + ".pdf", FileMode.Create, System.IO.FileAccess.Write))
                                ms.CopyTo(file);
                        }
                        ms.Seek(0, SeekOrigin.Begin);
                        HttpResponseMessage response = new HttpResponseMessage(HttpStatusCode.OK);
                        //rresponse.Content = new StreamContent(new FileStream(abPath, FileMode.Open, FileAccess.Read));
                        response.Content = new StreamContent(ms);
                        response.Content.Headers.ContentDisposition = new System.Net.Http.Headers.ContentDispositionHeaderValue("attachment");
                        response.Content.Headers.ContentDisposition.FileName = fname;
                        response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
                        //Task.Factory.StartNew();
                        File.AppendAllText(appPath + "/app.log", DateTime.Now + " Scccess " + "File Digitaly Signed" + Environment.NewLine);
                        return response;

                        //return Request.CreateResponse(HttpStatusCode.OK, Convert.ToBase64String(ms.ToArray()));
                    }
                    else
                    {
                        File.AppendAllText(appPath + "/app.log", DateTime.Now + " Failed The file format is not supported." + Environment.NewLine);
                        return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "The file format is not supported.");
                    }
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(appPath + "/app.log", DateTime.Now + " Failed " + ex.Message + Environment.NewLine);
                return Request.CreateErrorResponse(HttpStatusCode.NotImplemented, ex.Message);
            }
            File.AppendAllText(appPath + "/app.log", DateTime.Now + " Scccess " + "File Digitaly Signed" + Environment.NewLine);
            return Request.CreateErrorResponse(HttpStatusCode.OK, "Successfully");
        }
        public HttpResponseMessage Get([FromUri] string ODN)
        {
            var httpRequest = HttpContext.Current.Request;
            string ccode = httpRequest.Headers["companycode"].ToString();
            if (string.IsNullOrEmpty(ccode))
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Invalid company code");
            try
            {

                string Fpath = string.Empty;
                if (GetStoreAtServer(ccode, ref Fpath) == 1)
                {
                    string path = Fpath + "\\" + ODN + ".pdf";
                    if (File.Exists(path))
                    {
                        MemoryStream ms = new MemoryStream();
                        using (FileStream file = new FileStream(path, FileMode.Open, FileAccess.Read))
                            file.CopyTo(ms);
                        ms.Seek(0, SeekOrigin.Begin);
                        HttpResponseMessage response = new HttpResponseMessage(HttpStatusCode.OK);
                        //response.Content = new StreamContent(new FileStream(abPath, FileMode.Open, FileAccess.Read));
                        response.Content = new StreamContent(ms);
                        response.Content.Headers.ContentDisposition = new System.Net.Http.Headers.ContentDispositionHeaderValue("attachment");
                        response.Content.Headers.ContentDisposition.FileName = ODN + ".pdf";
                        response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
                        return response;
                    }
                    else
                        return Request.CreateErrorResponse(HttpStatusCode.NotFound, "File Not found");
                }
                else
                    return Request.CreateErrorResponse(HttpStatusCode.NotFound, "This Functionality not configure ");

            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.NotImplemented, ex.Message);
            }
        }
    }
}
