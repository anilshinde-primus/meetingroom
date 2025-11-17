using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Org.BouncyCastle.Crypto;
using iTextSharp.text.pdf;
using Org.BouncyCastle.Pkcs;
using System.IO;
using System.Security.Cryptography.X509Certificates;
using X509Certificate = Org.BouncyCastle.X509.X509Certificate;
using Org.BouncyCastle.Security;
using iTextSharp.text.pdf.security;

namespace DocDigiSign
{
    public class DigitalCertificate
    {
        #region Attributes

        private byte[] path = null;
        //private byte[] rawData = null;
        private string password = "";
        private X509Certificate2 certClient;
        //private Org.BouncyCastle.Crypto.AsymmetricKeyParameter akp;
        private IList<X509Certificate> chain = new List<X509Certificate>();

        private ITSAClient tsc;

        public ITSAClient Tsc
        {
            get { return tsc; }
            set { tsc = value; }
        }
        #endregion

        #region Accessors
        public IList<X509Certificate> Chain
        {
            get { return chain; }
        }
        public byte[] Path
        {
            get { return path; }
        }

        public string Password
        {
            get { return password; }
            set { password = value; }
        }
        public X509Certificate2 SCertificate
        {
            get { return certClient; }
            set { certClient = value; }
        }
        #endregion

        #region Helpers

        private void processCert()
        {
            X509Chain x509Chain = new X509Chain();
            x509Chain.Build(certClient);
            foreach (X509ChainElement x509ChainElement in x509Chain.ChainElements)
            {
                chain.Add(Org.BouncyCastle.Security.DotNetUtilities.FromX509Certificate(x509ChainElement.Certificate));
            }
        }
        #endregion

        #region Constructors
        public DigitalCertificate()
        { }
        public DigitalCertificate(byte[] cpath)
        {
            this.path = cpath;
            this.processCert();
        }
        public DigitalCertificate(X509Certificate2 cert)
        {
            certClient = cert;
            this.processCert();
        }
        public DigitalCertificate(X509Certificate2 cert, string pass, string tsaURL, string tsaLogin, string tsaPwd)
        {
            certClient = cert;
            password = pass;
            this.processCert();
            if (tsaURL == null) this.tsc = null;
            else this.tsc = new TSAClientBouncyCastle(tsaURL, tsaLogin, tsaPwd, 4096, "SHA1");
        }
        public DigitalCertificate(byte[] cpath, string cpassword, string tsaURL, string tsaLogin, string tsaPwd)
        {
            this.path = cpath;
            this.Password = cpassword;
            //certClient = new X509Certificate2(cpath, cpassword, X509KeyStorageFlags.PersistKeySet| X509KeyStorageFlags.Exportable);
            certClient = new X509Certificate2(cpath, cpassword, X509KeyStorageFlags.Exportable | X509KeyStorageFlags.MachineKeySet | X509KeyStorageFlags.PersistKeySet);
            this.processCert();

            if (tsaURL == null) this.tsc = null;
            else this.tsc = new TSAClientBouncyCastle(tsaURL, tsaLogin, tsaPwd, 4096, "SHA1");

           

        }
        #endregion
    }
}
