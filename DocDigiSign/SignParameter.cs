namespace DocDigiSign
{
    internal class SignParameter
    {
        public string DocumentType = "";
        public string Reason = "";
        public string Contact = "";
        public string Location = "";
        public bool MultiSign = false;
        public bool CreateTimestampedSignature = false;
        public string TSAUrl = "";
        public string TSAUser = "";
        public string TSAPassword = "";
        public bool EnableEncryption = false;
        public string OpenPassword = "";
        public string PermissionsPassword = "";
        public bool Printing = false;
        public bool ChagingDocument = false;
        public bool DocumentReadByAcrobat = false;
        public bool FormFieldFill = false;
        public bool DocumentAssembly = false;
        public bool ContentCopying = false;
        public bool ModifyAnnotations = false;
        public bool PrintRasterImage = false;
        public bool VisibleSignature = false;
        public int PageNumber = 1;
        public int SignWidth = 30;
        public int SignHeight = 20;
        public int SignLeftPos = 0;
        public int SignBottomPos = 0;
        public string CustomeText = "";
        public byte[] SignImage = null;
        public int PageInd = 4;
        public bool PortraitLandscape = true;

    }
}