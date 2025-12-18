
using System.ComponentModel.DataAnnotations;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class VideostroboscopyDocumentModel : BaseDocumentModel
    {
        [Display(Name = "Videostroboscopy ID")]
        public int? VideostroboscopyId { get; set; }

        #region Time Out
        [Display(Name = "Was a time-out for an invasive procedure completed prior to the procedure")]
        public bool? TimeOut { get; set; }

        [Display(Name = "Procedural Pain")]
        [UIHint("Int")]
        public int? ProceduralPain { get; set; }

        [Display(Name = "Post Procedural Pain")]
        [UIHint("Int")]
        public int? PostProceduralPain { get; set; }

        [Display(Name = "Procedure was")]
        public int? Tolerated { get; set; }

        [Display(Name = "Time-out Comments")]
        [UIHint("Multiline")]
        public string TimeOutComments { get; set; }

        // Computed property for Tolerated display
        [Display(Name = "Procedure was")]
        public string ToleratedText => Tolerated switch
        {
            1 => "Tolerated well",
            2 => "Not tolerated well",
            _ => ""
        };
        #endregion


        #region Vocal Fold Edge
        [Display(Name = "Right Smooth")]
        public bool? VfeRightSmooth { get; set; }

        [Display(Name = "Right Rough")]
        public bool? VfeRightRough { get; set; }

        [Display(Name = "Right Straight")]
        public bool? VfeRightStraight { get; set; }

        [Display(Name = "Right Irregular")]
        public bool? VfeRightIrregular { get; set; }

        [Display(Name = "Right Thinning")]
        public bool? VfeRightThinning { get; set; }

        [Display(Name = "Left Smooth")]
        public bool? VfeLeftSmooth { get; set; }

        [Display(Name = "Left Rough")]
        public bool? VfeLeftRough { get; set; }

        [Display(Name = "Left Straight")]
        public bool? VfeLeftStraight { get; set; }

        [Display(Name = "Left Irregular")]
        public bool? VfeLeftIrregular { get; set; }

        [Display(Name = "Left Thinning")]
        public bool? VfeLeftThinning { get; set; }

        [Display(Name = "Vocal Fold Edge Comments")]
        [UIHint("Multiline")]
        public string VfeComments { get; set; }
        #endregion

        #region Glottic Closure
        [Display(Name = "Complete")]
        public bool? GcComplete { get; set; }

        [Display(Name = "Incomplete")]
        public bool? GcIncomplete { get; set; }

        [Display(Name = "Bowing")]
        public bool? GcBowing { get; set; }

        [Display(Name = "Glottic Closure Comments")]
        [UIHint("Multiline")]
        public string GcComments { get; set; }
        #endregion

        #region Amplitude
        [Display(Name = "Right")]
        [UIHint("Int")]
        public int? AmpRight { get; set; }

        [Display(Name = "Left")]
        [UIHint("Int")]
        public int? AmpLeft { get; set; }

        [Display(Name = "Amplitude Comments")]
        [UIHint("Multiline")]
        public string AmpComments { get; set; }

        // Computed properties for Amplitude display
        [Display(Name = "Right")]
        public string AmpRightText => AmpRight switch
        {
            1 => "Normal",
            2 => "Decreased",
            _ => ""
        };

        [Display(Name = "Left")]
        public string AmpLeftText => AmpLeft switch
        {
            1 => "Normal",
            2 => "Decreased",
            _ => ""
        };
        #endregion


        #region Phase Closure
        [Display(Name = "Predominate Phase")]
        [UIHint("Int")]
        public int? PcOpenClosed { get; set; }

        [Display(Name = "Phase Closure Comments")]
        [UIHint("Multiline")]
        public string PcComments { get; set; }

        // Computed property for Phase Closure display
        [Display(Name = "Predominate Phase")]
        public string PcOpenClosedText => PcOpenClosed switch
        {
            1 => "Open",
            2 => "Closed",
            _ => ""
        };
        #endregion


        #region Mucosal Wave
        [Display(Name = "Right")]
        [UIHint("Int")]
        public int? MwRight { get; set; }

        [Display(Name = "Left")]
        [UIHint("Int")]
        public int? MwLeft { get; set; }

        [Display(Name = "Mucosal Wave Comments")]
        [UIHint("Multiline")]
        public string MwComments { get; set; }

        // Computed properties for Mucosal Wave display
        [Display(Name = "Right")]
        public string MwRightText => MwRight switch
        {
            1 => "Normal",
            2 => "Decreased", 
            3 => "Absent",
            _ => ""
        };

        [Display(Name = "Left")]
        public string MwLeftText => MwLeft switch
        {
            1 => "Normal",
            2 => "Decreased",
            3 => "Absent",
            _ => ""
        };
        #endregion

        #region Vertical Level of Approximation
        [Display(Name = "Right")]
        [UIHint("Int")]
        public int? VloaRight { get; set; }

        [Display(Name = "Left")]
        [UIHint("Int")]
        public int? VloaLeft { get; set; }

        [Display(Name = "Vertical Level of Approximation Comments")]
        [UIHint("Multiline")]
        public string VloaComments { get; set; }

        // Computed properties for Vertical Level of Approximation display
        [Display(Name = "Right")]
        public string VloaRightText => VloaRight switch
        {
            1 => "On Plane",
            2 => "Off Plane",
            _ => ""
        };

        [Display(Name = "Left")]
        public string VloaLeftText => VloaLeft switch
        {
            1 => "On Plane",
            2 => "Off Plane",
            _ => ""
        };
        #endregion

        #region Vibratory Behavior
        [Display(Name = "Right Consistent")]
        public bool? VbRightConsistent { get; set; }

        [Display(Name = "Right Inconsistent")]
        public bool? VbRightInconsistent { get; set; }

        [Display(Name = "Right Absent at times")]
        public bool? VbRightAbsentattimes { get; set; }

        [Display(Name = "Left Consistent")]
        public bool? VbLeftConsistent { get; set; }

        [Display(Name = "Left Inconsistent")]
        public bool? VbLeftInconsistent { get; set; }

        [Display(Name = "Left Absent at times")]
        public bool? VbLeftAbsentattimes { get; set; }

        [Display(Name = "Vibratory Behavior Comments")]
        [UIHint("Multiline")]
        public string VbComments { get; set; }
        #endregion

        #region Phase Symmetry
        [Display(Name = "Phase Symmetry")]
        [UIHint("Int")]
        public int? PsConsIncons { get; set; }

        [Display(Name = "Phase Symmetry Comments")]
        [UIHint("Multiline")]
        public string PsComments { get; set; }

        // Computed property for Phase Symmetry display
        [Display(Name = "Phase Symmetry Observation")]
        public string PsConsInconsText => PsConsIncons switch
        {
            1 => "Consistent",
            2 => "Inconsistent",
            _ => ""
        };
        #endregion

        #region Ventricular Folds
        [Display(Name = "Symmetry")]
        [UIHint("Int")]
        public int? VfSymmetry { get; set; }

        [Display(Name = "Movement")]
        [UIHint("Int")]
        public int? VfMovement { get; set; }

        [Display(Name = "Ventricular Folds Comments")]
        [UIHint("Multiline")]
        public string VfComments { get; set; }

        // Computed properties for Ventricular Folds display
        [Display(Name = "Symmetry")]
        public string VfSymmetryText => VfSymmetry switch
        {
            1 => "Normal",
            2 => "Right towards Midline",
            3 => "Left towards Midline",
            4 => "Both R/L towards Midline",
            _ => ""
        };

        [Display(Name = "Movement")]
        public string VfMovementText => VfMovement switch
        {
            1 => "Normal",
            2 => "Right towards Midline",
            3 => "Left towards Midline", 
            4 => "Both R/L towards Midline",
            _ => ""
        };
        #endregion


        #region Periodicity
        [Display(Name = "Periodicity")]
        [UIHint("Int")]
        public int? PerRegIrReg { get; set; }

        [Display(Name = "Periodicity Comments")]
        [UIHint("Multiline")]
        public string PerComments { get; set; }

        // Computed property for Periodicity display
        [Display(Name = "Periodicity Observation")]
        public string PerRegIrRegText => PerRegIrReg switch
        {
            1 => "Regular",
            2 => "Irregular",
            _ => ""
        };
        #endregion

        #region Arytenoids
        [Display(Name = "Appearance Normal")]
        public bool? AryAppearanceNormal { get; set; }

        [Display(Name = "Appearance Red/Irritated")]
        public bool? AryAppearanceRedIrritated { get; set; }

        [Display(Name = "Appearance Collapsed")]
        public bool? AryAppearanceCollapsed { get; set; }

        [Display(Name = "Movement Left Paralysis")]
        public bool? AryMovementLeftParalysis { get; set; }

        [Display(Name = "Movement Right Paralysis")]
        public bool? AryMovementRightParalysis { get; set; }

        [Display(Name = "Arytenoids Comments")]
        [UIHint("Multiline")]
        public string AryComments { get; set; }
        #endregion

        [Display(Name = "Videostroboscopy Comments")]
        [UIHint("Multiline")]
        public string VideostroboscopyComments { get; set; }

        #region Visibility Properties
        // Section visibility properties for conditional display
        public bool ShowTimeOutSection => 
            ProceduralPain.HasValue || PostProceduralPain.HasValue || 
            Tolerated.HasValue || !string.IsNullOrEmpty(TimeOutComments);

        public bool ShowVocalFoldEdgeSection => 
            ShowVocalFoldEdgeRight || ShowVocalFoldEdgeLeft || !string.IsNullOrEmpty(VfeComments);

        public bool ShowVocalFoldEdgeRight => 
            VfeRightSmooth == true || VfeRightRough == true || VfeRightStraight == true || 
            VfeRightIrregular == true || VfeRightThinning == true;

        public bool ShowVocalFoldEdgeLeft => 
            VfeLeftSmooth == true || VfeLeftRough == true || VfeLeftStraight == true || 
            VfeLeftIrregular == true || VfeLeftThinning == true;

        public bool ShowGlotticClosureSection => 
            ShowGlotticClosureFields || !string.IsNullOrEmpty(GcComments);

        public bool ShowGlotticClosureFields => 
            GcComplete == true || GcIncomplete == true || GcBowing == true;

        public bool ShowAmplitudeSection => 
            ShowAmplitudeFields || !string.IsNullOrEmpty(AmpComments);

        public bool ShowAmplitudeFields => 
            AmpRight.HasValue || AmpLeft.HasValue;

        public bool ShowPhaseClosureSection => 
            PcOpenClosed.HasValue || !string.IsNullOrEmpty(PcComments);

        public bool ShowMucosalWaveSection => 
            ShowMucosalWaveFields || !string.IsNullOrEmpty(MwComments);

        public bool ShowMucosalWaveFields => 
            MwRight.HasValue || MwLeft.HasValue;

        public bool ShowVerticalLevelApproximationSection => 
            ShowVerticalLevelApproximationFields || !string.IsNullOrEmpty(VloaComments);

        public bool ShowVerticalLevelApproximationFields => 
            VloaRight.HasValue || VloaLeft.HasValue;

        public bool ShowVibratoryBehaviorSection => 
            ShowVibratoryBehaviorRight || ShowVibratoryBehaviorLeft || !string.IsNullOrEmpty(VbComments);

        public bool ShowVibratoryBehaviorRight => 
            VbRightConsistent == true || VbRightInconsistent == true || VbRightAbsentattimes == true;

        public bool ShowVibratoryBehaviorLeft => 
            VbLeftConsistent == true || VbLeftInconsistent == true || VbLeftAbsentattimes == true;

        public bool ShowVibratoryBehaviorHeader => 
            ShowVibratoryBehaviorRight || ShowVibratoryBehaviorLeft;

        public bool ShowPhaseSymmetrySection => 
            PsConsIncons.HasValue || !string.IsNullOrEmpty(PsComments);

        public bool ShowVentricularFoldsSection => 
            ShowVentricularFoldsFields || !string.IsNullOrEmpty(VfComments);

        public bool ShowVentricularFoldsFields => 
            VfSymmetry.HasValue || VfMovement.HasValue;

        public bool ShowPeriodicitySection => 
            PerRegIrReg.HasValue || !string.IsNullOrEmpty(PerComments);

        public bool ShowArytenoidsSection => 
            ShowArytenoidsAppearance || ShowArytenoidsMovement || !string.IsNullOrEmpty(AryComments);

        public bool ShowArytenoidsAppearance => 
            AryAppearanceNormal == true || AryAppearanceRedIrritated == true || AryAppearanceCollapsed == true;

        public bool ShowArytenoidsMovement => 
            AryMovementLeftParalysis == true || AryMovementRightParalysis == true;

        public bool ShowVideostroboscopyCommentsSection => 
            !string.IsNullOrEmpty(VideostroboscopyComments);

        public bool ShowVideostroboscopySummarySection => 
            ShowVocalFoldEdgeSection || ShowGlotticClosureSection || ShowAmplitudeSection || 
            ShowPhaseClosureSection || ShowMucosalWaveSection || ShowVerticalLevelApproximationSection ||
            ShowVibratoryBehaviorSection || ShowPhaseSymmetrySection || ShowVentricularFoldsSection || 
            ShowPeriodicitySection || ShowArytenoidsSection || ShowVideostroboscopyCommentsSection;
        #endregion

    }
}
