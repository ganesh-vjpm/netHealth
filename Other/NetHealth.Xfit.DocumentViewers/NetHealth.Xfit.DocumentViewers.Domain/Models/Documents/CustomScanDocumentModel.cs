using System;




namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class CustomScanDocumentModel : BaseDocumentModel
    {

        public int? CustomScanID { get; set; }
        public string FileAlias { get; set; }
        public string FileExtension { get; set; }
        public int? CustomScanGroupID { get; set; }
        public string ExtraInfo { get; set; }
        public string CustomScanGroupName { get; set; }
        /// <summary>
        /// GUID used to uniquely save each file, serves as file name for the saved file
        /// </summary>
        public string FileID { get; set; }
        /// <summary>
        /// Returns the complete file name of the file, with extension.  This handles older Custom Scans that did not use a GUID for the file name.
        /// </summary>

    }
}