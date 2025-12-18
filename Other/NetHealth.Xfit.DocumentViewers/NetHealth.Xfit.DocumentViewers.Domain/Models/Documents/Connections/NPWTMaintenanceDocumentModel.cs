using System;
using System.Collections.Generic;




namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class NPWTMaintenanceDocumentModel : ProcedureDocumentModel
    {
        public int? NPWTProcedureMaintenancePatientInstanceID { get; set; }
        public int? NPWTProcedureApplicationPatientInstanceDocumentID { get; set; }
        public int? CanisterChangedCode { get; set; }
        public string CanisterChanged { get; set; }
        public float? CanisterExudateVolume { get; set; }
        public DateTime? DateResumed { get; set; }
        public DateTime? DateSuspended { get; set; }
        public int? DressingChangeCode { get; set; }
        public string DressingChange { get; set; }
        public int? SetClockCode { get; set; }
        public string SetClock { get; set; }
        public int? TypeCode { get; set; }
        public string Type { get; set; }
        public float? CoverageSize { get; set; }
        //public int? _cPT4ID { get; set; }
        public int? DailyTherapyHours { get; set; }
        public DateTime? DateApplicationInitiated { get; set; }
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
        public string PrimaryContact { get; set; }
        public int? PrimaryContactCode { get; set; }
        public string PrimaryContactOther { get; set; }
        public string SpongeTypeCombination { get; set; }
        public int? QtySpongeGauzeRemoved { get; set; }
        public int? DressingReappliedCode { get; set; }
        public string DressingReapplied { get; set; }
        public int? QtySpongesGauzeInserted { get; set; }
        public string ResponseToTreatment { get; set; }      

        #region Constructor

        public NPWTMaintenanceDocumentModel()
        {
            AdditionalInjuries = new List<AdditionalInjuryModel>();
            CanisterChanged = string.Empty;
            CoversAdditionalWounds = string.Empty;
            DrainType = string.Empty;
            DressingChange = string.Empty;
            PressureSetting = string.Empty;
            PressureType = string.Empty;
            SetClock = string.Empty;
            SpongeSize = string.Empty;
            SpongeType = string.Empty;
            Type = string.Empty;
        }

        #endregion

    }
}