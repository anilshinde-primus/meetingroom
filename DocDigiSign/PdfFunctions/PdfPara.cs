using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Security.Cryptography.X509Certificates;
namespace DocDigiSign
{
    public class PdfPara
    {
        public bool isUSB { get; set; }
        public X509Certificate2 Certificate { get; set; }
        public string CertificatePath { get; set; }
        public string CertificatePassword { get; set; }
        public string Reason { get; set; }
        public string Contact { get; set; }
        public string Location { get; set; }
        public bool VisibleSignature { get; set; }
        public bool MultiSign { get; set; }
        public bool CreateTimestampedSignature { get; set; }
        public bool EnableEncryption { get; set; }
        public int PageNumber { get; set; }
        public float SignLeftPos { get; set; }
        public float SignBottomPos { get; set; }
        public float SignWidth { get; set; }
        public float SignHeight { get; set; }
        public string CustomeText { get; set; }
        public byte[] SignImage { get; set; }
        public string TSAUrl { get; set; }
        public string TSAUser { get; set; }
        public string TSAPassword { get; set; }
        public string OpenPassword { get; set; }
        public string PermissionsPassword { get; set; }
        public bool Printing { get; set;}
        public bool ChagingDocument { get; set; }
        public bool DocumentReadByAcrobat { get; set; }
        public bool FormFieldFill { get; set; }
        public bool DocumentAssembly { get; set; }
        public bool ContentCopying { get; set; }
        public bool ModifyAnnotations { get; set; }
        public bool PrintRasterImage { get; set; }
    }
}