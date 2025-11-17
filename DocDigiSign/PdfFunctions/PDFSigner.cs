using System.IO;
using iTextSharp.text.xml.xmp;
using Org.BouncyCastle.Security;
using iTextSharp.text.pdf;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.X509;
using iTextSharp.text.pdf.security;
using System.Security;
using System.Security.Cryptography;
using System;

namespace DocDigiSign
{
    public class PDFSigner
    {
        private string inputPDF = null;
        PdfReader reader = null;
        private string outputPDF = "";
        private DigitalCertificate myCert;
        private PdfMetaData metadata;

        public PDFSigner(string input, string output)
        {
            this.inputPDF = input;
            this.outputPDF = output;
        }

        public PDFSigner(string input, string output, DigitalCertificate cert)
        {
            this.inputPDF= input;
            this.outputPDF = output;
            this.myCert = cert;
        }
        public PDFSigner(string input, string output, PdfMetaData md)
        {
            this.inputPDF = input;
            this.outputPDF = output;
            this.metadata = md;
        }
        public PDFSigner(PdfReader pr, string output, DigitalCertificate cert, PdfMetaData md)
        {
            //this.inputPDF = input;
            this.reader = pr;
            this.outputPDF = output;
            this.myCert = cert;
            this.metadata = md;
        }

        public void Verify()
        {
        }


        public byte[] Sign(PDFSignatureAP sigAP, bool encrypt, PdfEncryption Enc)
        {
            PdfReader reader = this.reader; //new PdfReader(this.inputPDF);
            reader.RemoveUsageRights();
            //FileStream fs = new FileStream(this.outputPDF, FileMode.Create, FileAccess.Write);
            MemoryStream ms = new MemoryStream();

            PdfStamper st = null;
            if (this.myCert == null) //No signature just write meta-data and quit
            {
                st = new PdfStamper(reader, ms);
            }
            else
            {
                try
                {
                    st = PdfStamper.CreateSignature(reader, ms, '\0', null, sigAP.Multi);
                }
                catch (Exception ex) { }
            }
            if (encrypt && Enc != null) Enc.Encrypt(st);
            //st.SetEncryption(PdfWriter.STRENGTH128BITS, "user", "owner", PdfWriter.ALLOW_COPY);

            st.MoreInfo = this.metadata.getMetaData();
            st.XmpMetadata = this.metadata.getStreamedMetaData();

            if (this.myCert == null) //No signature just write meta-data and quit
            {
                st.Close();
                return ms.GetBuffer(); ;
            }

            var pass = new SecureString();
            char[] array = myCert.Password.ToCharArray();
            foreach (char ch in array)
            {
                pass.AppendChar(ch);
            }
            var privateKey = myCert.SCertificate.PrivateKey as RSACryptoServiceProvider;

            CspParameters cspParameters = new CspParameters(privateKey.CspKeyContainerInfo.ProviderType,
            privateKey.CspKeyContainerInfo.ProviderName,
            privateKey.CspKeyContainerInfo.KeyContainerName,
              new System.Security.AccessControl.CryptoKeySecurity(),
            pass);
            RSACryptoServiceProvider rsaCsp;
            if (myCert.Path==null)
                rsaCsp = new RSACryptoServiceProvider(cspParameters);


            PdfSignatureAppearance sap = st.SignatureAppearance;
            //sap.Reason = sigAP.SigReason;
            //sap.Contact = sigAP.SigContact;
            //sap.Location = sigAP.SigLocation;

            if (sigAP.Visible)
            {
                iTextSharp.text.Rectangle rect = st.Reader.GetPageSize(sigAP.Page);
                sap.Image = sigAP.RawData == null ? null : iTextSharp.text.Image.GetInstance(sigAP.RawData);
                if (!string.IsNullOrEmpty(sigAP.CustomText))
                {
                    
                    iTextSharp.text.pdf.BaseFont bf = iTextSharp.text.pdf.BaseFont.CreateFont(System.Web.HttpContext.Current.Server.MapPath("~/Content/Fonts/TIMESBD.ttf"), iTextSharp.text.pdf.BaseFont.IDENTITY_H, iTextSharp.text.pdf.BaseFont.EMBEDDED);
                    iTextSharp.text.Font font = new iTextSharp.text.Font(bf, 6);
                    //sap.Layer2Font.Size = 6.0f;
                    sap.Layer2Font = font;
                    sap.Layer2Text = sigAP.CustomText;  // + Environment.NewLine + "Date :" + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
                }
                sap.Acro6Layers = false;
                sap.Layer4Text = PdfSignatureAppearance.questionMark;
                
                sap.SignatureRenderingMode = PdfSignatureAppearance.RenderingMode.DESCRIPTION;
                sap.CertificationLevel = PdfSignatureAppearance.CERTIFIED_FORM_FILLING_AND_ANNOTATIONS;
                sap.SetVisibleSignature(new iTextSharp.text.Rectangle(sigAP.SigX, sigAP.SigY, sigAP.SigX + sigAP.SigW, sigAP.SigY + sigAP.SigH), sigAP.Page, "Signature");
            }
            IExternalSignature externalSignature = new X509Certificate2Signature(myCert.SCertificate, "SHA1");
            MakeSignature.SignDetached(sap, externalSignature, myCert.Chain, null, null, myCert.Tsc, 0, CryptoStandard.CMS);
            reader.Close();
            //fs.Close();
            return ms.GetBuffer(); ;
        }

    }
}