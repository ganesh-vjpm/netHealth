

using System;
using System.Collections.Generic;





namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class TCOMDocumentModel : BaseDocumentModel
    {
        #region Properties

        public int? TcomID { get; set; }
        public int? Diagnosis { get; set; }
        public string DiagnosisCode { get; set; }
        public float? ReferenceSiteValue { get; set; }
        public float? PulseOximetry { get; set; }
        public string PhysicianNotes { get; set; }
        public string ReferenceSiteDescription { get; set; }
        public int? NumberofPictures { get; set; }
        public string PhotoFileExtension { get; set; }
        public List<TCOMSiteModel> TcomSites { get; set; }
        public int? NumberOfSites { get; set; }

        #endregion

        #region Constructor

        public TCOMDocumentModel()
        {
            DiagnosisCode = string.Empty;
            PhotoFileExtension = string.Empty;
            ReferenceSiteDescription = string.Empty;
            PhysicianNotes = string.Empty;
            TcomSites = new List<TCOMSiteModel>();
            PhotoUser = new PersonModel();
        }

        #endregion


        #region IPhotoDocument Members

        public List<PhotoMeasurementDataModel> PhotoMeasurementData { get; set; }

        public PersonModel PhotoUser { get; set; }

        public DateTime PhotoDate { get; set; }

      
        #endregion

    }

    public class TCOMSiteModel
    {
        public int? TCOMSiteID { get; set; }
        public int? TCOMID { get; set; }
        public int? SiteNumber { get; set; }
        public int? TCOMType { get; set; }
        public int? LocationX { get; set; }
        public int? LocationY { get; set; }
        public string Description { get; set; }
        public int? Edema { get; set; }
        public int? Erythema { get; set; }
        public int? DependentRubor { get; set; }
        public int? Cyanosis { get; set; }
        public float? Baseline { get; set; }
        public float? OneMinute { get; set; }
        public float? TwoMinute { get; set; }
        public float? ThreeMinute { get; set; }
        public float? FourMinute { get; set; }
        public float? FiveMinute { get; set; }
        public float? TenMinute { get; set; }
        public float? ExtremityElevated { get; set; }
        public int? ChamberMinutes1 { get; set; }
        public int? ChamberMinutes2 { get; set; }
        public int? ChamberMinutes3 { get; set; }
        public float? ChamberValue1 { get; set; }
        public float? ChamberValue2 { get; set; }
        public float? ChamberValue3 { get; set; }
        public float? RPI { get; set; }
        //NationalHealing properties
        public float? ExtremityElevated5 { get; set; }
        public float? ExtremityLowered5 { get; set; }
        public float? Oxygen10 { get; set; }
        public float? ChamberValue15 { get; set; }
        public float? ChamberValue30 { get; set; }
        public float? ChamberValue45 { get; set; }
        public float? ChamberValue60 { get; set; }
        public float? ChamberValue75 { get; set; }
        public float? ChamberValue90 { get; set; }
        public float? ChamberValueFinalReading { get; set; }


        public TCOMSiteModel()
        {
            Description = string.Empty;
        }
    }
}