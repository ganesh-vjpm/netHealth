using NetHealth.WoundExpert.Collections;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public struct MasterCPT4Model
    {
        public string cpt4Code;
        public string modifier;
        public CPT4AutomationCodes? codeType;
        public bool isWasteCode;
        public string description;
        public int? facilityProcedureID;
    }
}
