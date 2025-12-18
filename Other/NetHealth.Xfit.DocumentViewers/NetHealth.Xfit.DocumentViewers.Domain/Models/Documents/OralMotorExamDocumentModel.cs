using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;



namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class OralMotorExamDocumentModel : BaseDocumentModel
    {
        public int? OralMotorExamDocumentId { get; set; }
        public bool CursoryEvaluationAdequate { get; set; }

        #region Articulation

        public bool FacialUnremarkable { get; set; }
        [Display(Name = "Symmetry At Rest")]
        public List<OralMotorExamOptionModel> FacialSymmetryAtRest { get; set; }
        [Display(Name = "Strength")]
        public List<OralMotorExamOptionModel> FacialStrength { get; set; }
        [Display(Name = "Range Of Motion")]
        public List<OralMotorExamOptionModel> FacialRangeOfMotion { get; set; }
        [Display(Name = "Voluntary Movements")]
        public List<OralMotorExamOptionModel> FacialVoluntaryMovements { get; set; }
        [Display(Name = "Rapid Alternating Movements")]
        public List<OralMotorExamOptionModel> FacialRapidAlternatingMovements { get; set; }
        [Display(Name = "Sensitivity")]
        public List<OralMotorExamOptionModel> FacialSensitivity { get; set; }
        [Display(Name = "Oral Praxis")]
        public List<OralMotorExamOptionModel> FacialOralPraxis { get; set; }
        [Display(Name = "Facial Comments")]
        public string FacialComments { get; set; }

        public bool LabialUnremarkable { get; set; }
        [Display(Name = "Symmetry At Rest")]
        public List<OralMotorExamOptionModel> LabialSymmetryAtRest { get; set; }
        [Display(Name = "Strength")]
        public List<OralMotorExamOptionModel> LabialStrength { get; set; }
        [Display(Name = "Range Of Motion")]
        public List<OralMotorExamOptionModel> LabialRangeOfMotion { get; set; }
        [Display(Name = "Voluntary Movements")]
        public List<OralMotorExamOptionModel> LabialVoluntaryMovements { get; set; }
        [Display(Name = "Rapid Alternating Movements")]
        public List<OralMotorExamOptionModel> LabialRapidAlternatingMovements { get; set; }
        [Display(Name = "Sensitivity")]
        public List<OralMotorExamOptionModel> LabialSensitivity { get; set; }
        [Display(Name = "Oral Praxis")]
        public List<OralMotorExamOptionModel> LabialOralPraxis { get; set; }
        [Display(Name = "Labial Comments")]
        public string LabialComments { get; set; }

        public bool MandibularUnremarkable { get; set; }
        [Display(Name = "Symmetry At Rest")]
        public List<OralMotorExamOptionModel> MandibularSymmetryAtRest { get; set; }
        [Display(Name = "Strength")]
        public List<OralMotorExamOptionModel> MandibularStrength { get; set; }
        [Display(Name = "Range Of Motion")]
        public List<OralMotorExamOptionModel> MandibularRangeOfMotion { get; set; }
        [Display(Name = "Voluntary Movements")]
        public List<OralMotorExamOptionModel> MandibularVoluntaryMovements { get; set; }
        [Display(Name = "Rapid Alternating Movements")]
        public List<OralMotorExamOptionModel> MandibularRapidAlternatingMovements { get; set; }
        [Display(Name = "Sensitivity")]
        public List<OralMotorExamOptionModel> MandibularSensitivity { get; set; }
        [Display(Name = "Oral Praxis")]
        public List<OralMotorExamOptionModel> MandibularOralPraxis { get; set; }
        [Display(Name = "Mandibular Comments")]
        public string MandibularComments { get; set; }

        public bool LingualUnremarkable { get; set; }
        [Display(Name = "Symmetry At Rest")]
        public List<OralMotorExamOptionModel> LingualSymmetryAtRest { get; set; }
        [Display(Name = "Strength")]
        public List<OralMotorExamOptionModel> LingualStrength { get; set; }
        [Display(Name = "Range Of Motion")]
        public List<OralMotorExamOptionModel> LingualRangeOfMotion { get; set; }
        [Display(Name = "Voluntary Movements")]
        public List<OralMotorExamOptionModel> LingualVoluntaryMovements { get; set; }
        [Display(Name = "Rapid Alternating Movements")]
        public List<OralMotorExamOptionModel> LingualRapidAlternatingMovements { get; set; }
        [Display(Name = "Sensitivity")]
        public List<OralMotorExamOptionModel> LingualSensitivity { get; set; }
        [Display(Name = "Oral Praxis")]
        public List<OralMotorExamOptionModel> LingualOralPraxis { get; set; }
        [Display(Name = "Lingual Comments")]
        public string LingualComments { get; set; }

        #endregion

        #region Dentition

        public bool DentitionUnremarkable { get; set; }
        [Display(Name = "Dentition")]
        public List<OralMotorExamOptionModel> Dentition { get; set; }
        [Display(Name = "Dentition Comments")]
        public string DentitionComments { get; set; }

        #endregion

        #region Resonance

        public bool ResonanceUnremarkable { get; set; }
        [Display(Name = "Observations")]
        public List<OralMotorExamOptionModel> ResonanceObservations { get; set; }
        [Display(Name = "Strength")]
        public List<OralMotorExamOptionModel> ResonanceStrength { get; set; }
        [Display(Name = "Range Of Motion")]
        public List<OralMotorExamOptionModel> ResonanceRangeOfMotion { get; set; }
        [Display(Name = "Agility")]
        public List<OralMotorExamOptionModel> ResonanceAgility { get; set; }
        [Display(Name = "Resonance Comments")]
        public string ResonanceComments { get; set; }

        #endregion

        #region Phonation

        public bool PhonationUnremarkable { get; set; }
        [Display(Name = "Observations")]
        public List<OralMotorExamOptionModel> PhonationObservations { get; set; }
        [Display(Name = "Strength")]
        public List<OralMotorExamOptionModel> PhonationStrength { get; set; }
        [Display(Name = "Range Of Motion")]
        public List<OralMotorExamOptionModel> PhonationRangeOfMotion { get; set; }
        [Display(Name = "Agility")]
        public List<OralMotorExamOptionModel> PhonationAgility { get; set; }
        [Display(Name = "Phonation Comments")]
        public string PhonationComments { get; set; }

        #endregion

        #region Respiration

        public bool RespirationUnremarkable { get; set; }
        [Display(Name = "History of Respiration Problems")]
        public string HistoryOfRespirationProblems { get; set; }
        public int? Cough { get; set; }
        public int? VentilatorySupport { get; set; }
        public int? Trach { get; set; }
        public int? SupplementalOxygen { get; set; }
        public int? SufficientToSupportAudibleSpeech { get; set; }

        public bool AbdominalAtRest { get; set; }
        public bool AbdominalSustainedPhonation { get; set; }
        public bool AbdominalConversation { get; set; }
        public string AbdominalComment { get; set; }
        public bool ThoracicAtRest { get; set; }
        public bool ThoracicSustainedPhonation { get; set; }
        public bool ThoracicConversation { get; set; }
        [Display(Name = "Thoracic")]
        public string ThoracicComment { get; set; }
        public bool ClavicularAtRest { get; set; }
        public bool ClavicularSustainedPhonation { get; set; }
        public bool ClavicularConversation { get; set; }
        [Display(Name = "Clavicular")]
        public string ClavicularComment { get; set; }
        public string RespirationOtherText { get; set; }
        public bool RespirationOtherAtRest { get; set; }
        public bool RespirationOtherSustainedPhonation { get; set; }
        public bool RespirationOtherConversation { get; set; }
        public string RespirationOtherComment { get; set; }

        // Computed property for display with dynamic label
        [Display(Name = "Other Respiration")]
        public string RespirationOtherCommentFormatted => RespirationOtherComment;

        public bool AtRestBreathesThroughNose { get; set; }
        public bool AtRestBreathesThroughMouth { get; set; }
        public int? SpeaksOnResidualAir { get; set; }
        public int? InspiratoryStridor { get; set; }
        public int? ExpiratoryStridor { get; set; }
        public int? ShortPhrasing { get; set; }

        #endregion

        [Display(Name = "Oral Motor Exam Comments")]
        public string OralMotorExamComments { get; set; }

        // Computed properties for conditional display
        public bool HasAnyData => CursoryEvaluationAdequate || (!CursoryEvaluationAdequate && (HasArticulationData || HasDentitionData || HasResonanceData || HasPhonationData || HasRespirationData || !string.IsNullOrWhiteSpace(OralMotorExamComments)));

        public string UnremarkableAreasFormatted => FormatUnremarkableAreas();

        // Section visibility
        public bool HasArticulationData => HasFacialData || HasLabialData || HasMandibularData || HasLingualData;
        public bool HasDentitionData => HasDentition || !string.IsNullOrWhiteSpace(DentitionComments);
        public bool HasResonanceData => HasResonanceObservations || HasResonanceStrength || HasResonanceRangeOfMotion || HasResonanceAgility || !string.IsNullOrWhiteSpace(ResonanceComments);
        public bool HasPhonationData => HasPhonationObservations || HasPhonationStrength || HasPhonationRangeOfMotion || HasPhonationAgility || !string.IsNullOrWhiteSpace(PhonationComments);
        public bool HasRespirationData => !string.IsNullOrWhiteSpace(HistoryOfRespirationProblems) || Cough.HasValue || VentilatorySupport.HasValue || Trach.HasValue || SupplementalOxygen.HasValue || SufficientToSupportAudibleSpeech.HasValue || HasObservedBreathingData || HasBreathingPatternsData;

        // Subsection visibility
        public bool HasFacialData => HasFacialSymmetryAtRest || HasFacialStrength || HasFacialRangeOfMotion || HasFacialVoluntaryMovements || HasFacialRapidAlternatingMovements || HasFacialSensitivity || HasFacialOralPraxis || !string.IsNullOrWhiteSpace(FacialComments);
        public bool HasLabialData => HasLabialSymmetryAtRest || HasLabialStrength || HasLabialRangeOfMotion || HasLabialVoluntaryMovements || HasLabialRapidAlternatingMovements || HasLabialSensitivity || HasLabialOralPraxis || !string.IsNullOrWhiteSpace(LabialComments);
        public bool HasMandibularData => HasMandibularSymmetryAtRest || HasMandibularStrength || HasMandibularRangeOfMotion || HasMandibularVoluntaryMovements || HasMandibularRapidAlternatingMovements || HasMandibularSensitivity || HasMandibularOralPraxis || !string.IsNullOrWhiteSpace(MandibularComments);
        public bool HasLingualData => HasLingualSymmetryAtRest || HasLingualStrength || HasLingualRangeOfMotion || HasLingualVoluntaryMovements || HasLingualRapidAlternatingMovements || HasLingualSensitivity || HasLingualOralPraxis || !string.IsNullOrWhiteSpace(LingualComments);

        // Individual property visibility - Facial
        public bool HasFacialSymmetryAtRest => FacialSymmetryAtRest?.Any() == true;
        public bool HasFacialStrength => FacialStrength?.Any() == true;
        public bool HasFacialRangeOfMotion => FacialRangeOfMotion?.Any() == true;
        public bool HasFacialVoluntaryMovements => FacialVoluntaryMovements?.Any() == true;
        public bool HasFacialRapidAlternatingMovements => FacialRapidAlternatingMovements?.Any() == true;
        public bool HasFacialSensitivity => FacialSensitivity?.Any() == true;
        public bool HasFacialOralPraxis => FacialOralPraxis?.Any() == true;

        // Individual property visibility - Labial
        public bool HasLabialSymmetryAtRest => LabialSymmetryAtRest?.Any() == true;
        public bool HasLabialStrength => LabialStrength?.Any() == true;
        public bool HasLabialRangeOfMotion => LabialRangeOfMotion?.Any() == true;
        public bool HasLabialVoluntaryMovements => LabialVoluntaryMovements?.Any() == true;
        public bool HasLabialRapidAlternatingMovements => LabialRapidAlternatingMovements?.Any() == true;
        public bool HasLabialSensitivity => LabialSensitivity?.Any() == true;
        public bool HasLabialOralPraxis => LabialOralPraxis?.Any() == true;

        // Individual property visibility - Mandibular
        public bool HasMandibularSymmetryAtRest => MandibularSymmetryAtRest?.Any() == true;
        public bool HasMandibularStrength => MandibularStrength?.Any() == true;
        public bool HasMandibularRangeOfMotion => MandibularRangeOfMotion?.Any() == true;
        public bool HasMandibularVoluntaryMovements => MandibularVoluntaryMovements?.Any() == true;
        public bool HasMandibularRapidAlternatingMovements => MandibularRapidAlternatingMovements?.Any() == true;
        public bool HasMandibularSensitivity => MandibularSensitivity?.Any() == true;
        public bool HasMandibularOralPraxis => MandibularOralPraxis?.Any() == true;

        // Individual property visibility - Lingual
        public bool HasLingualSymmetryAtRest => LingualSymmetryAtRest?.Any() == true;
        public bool HasLingualStrength => LingualStrength?.Any() == true;
        public bool HasLingualRangeOfMotion => LingualRangeOfMotion?.Any() == true;
        public bool HasLingualVoluntaryMovements => LingualVoluntaryMovements?.Any() == true;
        public bool HasLingualRapidAlternatingMovements => LingualRapidAlternatingMovements?.Any() == true;
        public bool HasLingualSensitivity => LingualSensitivity?.Any() == true;
        public bool HasLingualOralPraxis => LingualOralPraxis?.Any() == true;

        // Individual property visibility - Dentition
        public bool HasDentition => Dentition?.Any() == true;

        // Individual property visibility - Resonance
        public bool HasResonanceObservations => ResonanceObservations?.Any() == true;
        public bool HasResonanceStrength => ResonanceStrength?.Any() == true;
        public bool HasResonanceRangeOfMotion => ResonanceRangeOfMotion?.Any() == true;
        public bool HasResonanceAgility => ResonanceAgility?.Any() == true;

        // Individual property visibility - Phonation
        public bool HasPhonationObservations => PhonationObservations?.Any() == true;
        public bool HasPhonationStrength => PhonationStrength?.Any() == true;
        public bool HasPhonationRangeOfMotion => PhonationRangeOfMotion?.Any() == true;
        public bool HasPhonationAgility => PhonationAgility?.Any() == true;

        // Individual property visibility - Respiration
        public bool HasObservedBreathingData => HasAbdominalData || HasThoracicData || HasClavicularData || HasRespirationOtherData;
        public bool HasBreathingPatternsData => AtRestBreathesThroughNose || AtRestBreathesThroughMouth || SpeaksOnResidualAir.HasValue || InspiratoryStridor.HasValue || ExpiratoryStridor.HasValue || ShortPhrasing.HasValue;

        public bool HasAbdominalData => AbdominalAtRest || AbdominalSustainedPhonation || AbdominalConversation || !string.IsNullOrWhiteSpace(AbdominalComment);
        public bool HasThoracicData => ThoracicAtRest || ThoracicSustainedPhonation || ThoracicConversation || !string.IsNullOrWhiteSpace(ThoracicComment);
        public bool HasClavicularData => ClavicularAtRest || ClavicularSustainedPhonation || ClavicularConversation || !string.IsNullOrWhiteSpace(ClavicularComment);
        public bool HasRespirationOtherData => (!string.IsNullOrWhiteSpace(RespirationOtherText) && (RespirationOtherAtRest || RespirationOtherSustainedPhonation || RespirationOtherConversation)) || !string.IsNullOrWhiteSpace(RespirationOtherComment);

        // Formatted property values
        [Display(Name = "Cough")]
        public string CoughFormatted => FormatCough(Cough);

        [Display(Name = "Ventilatory Support")]
        public string VentilatorySupportFormatted => FormatYesNo(VentilatorySupport);

        [Display(Name = "Trach")]
        public string TrachFormatted => FormatYesNo(Trach);

        [Display(Name = "Supplemental Oxygen")]
        public string SupplementalOxygenFormatted => FormatYesNo(SupplementalOxygen);

        [Display(Name = "Sufficient to Support Audible Speech")]
        public string SufficientToSupportAudibleSpeechFormatted => FormatYesNo(SufficientToSupportAudibleSpeech);

        [Display(Name = "Abdominal")]
        public string AbdominalFormatted => FormatObservedBreathing(AbdominalAtRest, AbdominalSustainedPhonation, AbdominalConversation);

        [Display(Name = "Thoracic")]
        public string ThoracicFormatted => FormatObservedBreathing(ThoracicAtRest, ThoracicSustainedPhonation, ThoracicConversation);

        [Display(Name = "Clavicular")]
        public string ClavicularFormatted => FormatObservedBreathing(ClavicularAtRest, ClavicularSustainedPhonation, ClavicularConversation);

        public string RespirationOtherTextFormatted => !string.IsNullOrWhiteSpace(RespirationOtherText) ? RespirationOtherText : "Other";

        public string RespirationOtherFormatted => FormatObservedBreathing(RespirationOtherAtRest, RespirationOtherSustainedPhonation, RespirationOtherConversation);

        [Display(Name = "At Rest Breathes Through")]
        public string AtRestBreathesFormatted => FormatAtRestBreathes();

        [Display(Name = "Speaks on Residual Air")]
        public string SpeaksOnResidualAirFormatted => FormatYesNo(SpeaksOnResidualAir);

        [Display(Name = "Inspiratory Stridor")]
        public string InspiratoryStridorFormatted => FormatYesNo(InspiratoryStridor);

        [Display(Name = "Expiratory Stridor")]
        public string ExpiratoryStridorFormatted => FormatYesNo(ExpiratoryStridor);

        [Display(Name = "Short Phrasing")]
        public string ShortPhrasingFormatted => FormatYesNo(ShortPhrasing);

        private string FormatUnremarkableAreas()
        {
            var areas = new List<string>();

            if (FacialUnremarkable) areas.Add("Facial");
            if (LabialUnremarkable) areas.Add("Labial");
            if (MandibularUnremarkable) areas.Add("Mandibular");
            if (LingualUnremarkable) areas.Add("Lingual");
            if (DentitionUnremarkable) areas.Add("Dentition");
            if (ResonanceUnremarkable) areas.Add("Velopharyngeal");
            if (PhonationUnremarkable) areas.Add("Laryngeal");
            if (RespirationUnremarkable) areas.Add("Respiration");

            if (!areas.Any()) return "";

            return $"The following areas {string.Join(", ", areas)} were found to be unremarkable.";
        }

        private string FormatCough(int? value)
        {
            return value switch
            {
                1 => "Strong",
                2 => "Weak",
                _ => ""
            };
        }

        private string FormatYesNo(int? value)
        {
            return value switch
            {
                1 => "Yes",
                0 => "No",
                _ => ""
            };
        }

        private string FormatObservedBreathing(bool atRest, bool sustainedPhonation, bool conversation)
        {
            var contexts = new List<string>();
            if (atRest) contexts.Add("At Rest");
            if (sustainedPhonation) contexts.Add("Sustained Phonation");
            if (conversation) contexts.Add("Conversation");

            return contexts.Any() ? string.Join(", ", contexts) : "";
        }

        private string FormatAtRestBreathes()
        {
            var methods = new List<string>();
            if (AtRestBreathesThroughNose) methods.Add("Nose");
            if (AtRestBreathesThroughMouth) methods.Add("Mouth");

            return methods.Any() ? string.Join(", ", methods) : "";
        }

        public OralMotorExamDocumentModel()
        {
            FacialSymmetryAtRest = new List<OralMotorExamOptionModel>();
            FacialStrength = new List<OralMotorExamOptionModel>();
            FacialRangeOfMotion = new List<OralMotorExamOptionModel>();
            FacialVoluntaryMovements = new List<OralMotorExamOptionModel>();
            FacialRapidAlternatingMovements = new List<OralMotorExamOptionModel>();
            FacialSensitivity = new List<OralMotorExamOptionModel>();
            FacialOralPraxis = new List<OralMotorExamOptionModel>();

            LabialSymmetryAtRest = new List<OralMotorExamOptionModel>();
            LabialStrength = new List<OralMotorExamOptionModel>();
            LabialRangeOfMotion = new List<OralMotorExamOptionModel>();
            LabialVoluntaryMovements = new List<OralMotorExamOptionModel>();
            LabialRapidAlternatingMovements = new List<OralMotorExamOptionModel>();
            LabialSensitivity = new List<OralMotorExamOptionModel>();
            LabialOralPraxis = new List<OralMotorExamOptionModel>();

            MandibularSymmetryAtRest = new List<OralMotorExamOptionModel>();
            MandibularStrength = new List<OralMotorExamOptionModel>();
            MandibularRangeOfMotion = new List<OralMotorExamOptionModel>();
            MandibularVoluntaryMovements = new List<OralMotorExamOptionModel>();
            MandibularRapidAlternatingMovements = new List<OralMotorExamOptionModel>();
            MandibularSensitivity = new List<OralMotorExamOptionModel>();
            MandibularOralPraxis = new List<OralMotorExamOptionModel>();

            LingualSymmetryAtRest = new List<OralMotorExamOptionModel>();
            LingualStrength = new List<OralMotorExamOptionModel>();
            LingualRangeOfMotion = new List<OralMotorExamOptionModel>();
            LingualVoluntaryMovements = new List<OralMotorExamOptionModel>();
            LingualRapidAlternatingMovements = new List<OralMotorExamOptionModel>();
            LingualSensitivity = new List<OralMotorExamOptionModel>();
            LingualOralPraxis = new List<OralMotorExamOptionModel>();

            Dentition = new List<OralMotorExamOptionModel>();

            ResonanceObservations = new List<OralMotorExamOptionModel>();
            ResonanceStrength = new List<OralMotorExamOptionModel>();
            ResonanceRangeOfMotion = new List<OralMotorExamOptionModel>();
            ResonanceAgility = new List<OralMotorExamOptionModel>();

            PhonationObservations = new List<OralMotorExamOptionModel>();
            PhonationStrength = new List<OralMotorExamOptionModel>();
            PhonationRangeOfMotion = new List<OralMotorExamOptionModel>();
            PhonationAgility = new List<OralMotorExamOptionModel>();
        }
    }

    public class OralMotorExamOptionModel
    {
        public int? OptionId { get; set; }
        public int? ParentInstanceId { get; set; }
        public int? Code { get; set; }
        public string Text { get; set; }
    }

}