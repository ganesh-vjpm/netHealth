
using System;
using System.Collections.Generic;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class NPWTApplicationDocumentModel : ProcedureDocumentModel
    {
        public int? NPWTProcedureApplicationPatientInstanceID { get; set; }
        public int? SetClockCode { get; set; }
        public string SetClock { get; set; }
        public int? TypeCode { get; set; }
        public string Type { get; set; }
        public float? CoverageSize { get; set; }
        //public int? _cPT4ID { get; set; }
        public int? DailyTherapyHours { get; set; }
        public DateTime? DateInitiated { get; set; }
        public DateTime? DateDiscontinued { get; set; }
        public int? DrainTypeCode { get; set; }
        public string DrainType { get; set; }
        public int? PressureSettingCode { get; set; }
        public string PressureSetting { get; set; }
        public int? PressureTypeCode { get; set; }
        public string PressureType { get; set; }
        public int? SpongeSizeCode { get; set; }
        public string SpongeSize { get; set; }
        public int? SpongeTypeCode { get; set; }
        public string SpongeType { get; set; }
        public int? SpongeUsedPrior { get; set; }
        public int? SpongeUsed { get; set; }
        public int? CoversAdditionalWoundsCode { get; set; }
        public string CoversAdditionalWounds { get; set; }
        public List<AdditionalInjuryModel> AdditionalInjuries { get; set; }

        // NHS Feature Requests
        public string PrimaryContact { get; set; }
        public int? PrimaryContactCode { get; set; }
        public string PrimaryContactOther { get; set; }
        public string SpongeTypeOther { get; set; }
        public int? SpongeQty { get; set; }
        public string TreatmentResponse { get; set; }

        #region Constructor

        public NPWTApplicationDocumentModel()
        {
            AdditionalInjuries = new List<AdditionalInjuryModel>();
            CoversAdditionalWounds = string.Empty;
            DrainType = string.Empty;
            PressureSetting = string.Empty;
            PressureType = string.Empty;
            SetClock = string.Empty;
            SpongeSize = string.Empty;
            SpongeType = string.Empty;
            Type = string.Empty;

            // NHS Feature Requests  
            PrimaryContact = string.Empty;
            PrimaryContactOther = string.Empty;
            SpongeTypeOther = string.Empty;
            TreatmentResponse = string.Empty;
        }

        #endregion

      
    }

    public class AdditionalInjuryModel
    {
        public int InjuryDocumentID { get; set; }
        public string InjuryType { get; set; }
        public string InjuryNumber { get; set; }
        public string InjuryLocation { get; set; }

    }
}