

using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class VestibularDocumentModel : BaseDocumentModel
    {
        [Display(Name = "Version")]
        [UIHint("Int")]
        public int? Version { get; set; }

        //************************
        // Vestibular Positional Tests
        [Display(Name = "Vestibular ID")]
        [UIHint("Int")]
        public int? VestibularId { get; set; }
        [Display(Name = "Orthostatic Hypotension")]
        [UIHint("Int")]
        public int? OrthostaticHypotension { get; set; }
        [Display(Name = "Supine Five Minutes")]
        public string SupineFiveMinutes { get; set; }
        [Display(Name = "Supine To Standing")]
        public string SupineToStanding { get; set; }
        [Display(Name = "Vertebral Artery Screen")]
        [UIHint("Int")]
        public int? VertebralArteryScreen { get; set; }
        [Display(Name = "Sharp Purser Test")]
        [UIHint("Int")]
        public int? SharpPurserTest { get; set; }
        [Display(Name = "Dix Hallpike Left")]
        [UIHint("Int")]
        public int? DixHallpikeLeft { get; set; }
        [Display(Name = "Left Latency")]
        public string LeftLatency { get; set; }
        [Display(Name = "Left Duration")]
        public string LeftDuration { get; set; }
        [Display(Name = "Left Rebound")]
        public string LeftRebound { get; set; }
        [Display(Name = "Nystagmus Torsional Left")]
        public bool NystagmusTorsionalLeft { get; set; }
        [Display(Name = "Nystagmus Torsional Left Side")]
        [UIHint("Int")]
        public int? NystagmusTorsionalLeftSide { get; set; }
        [Display(Name = "Nystagmus Upbeating Left")]
        public bool NystagmusUpbeatingLeft { get; set; }
        [Display(Name = "Nystagmus Upbeating Left Side")]
        [UIHint("Int")]
        public int? NystagmusUpbeatingLeftSide { get; set; }
        [Display(Name = "Nystagmus Down Beating Left")]
        public bool NystagmusDownBeatingLeft { get; set; }
        [Display(Name = "Nystagmus Downbeating Left Side")]
        [UIHint("Int")]
        public int? NystagmusDownbeatingLeftSide { get; set; }
        [Display(Name = "Dix Hallpike Right")]
        [UIHint("Int")]
        public int? DixHallpikeRight { get; set; }
        [Display(Name = "Right Latency")]
        public string RightLatency { get; set; }
        [Display(Name = "Right Duration")]
        public string RightDuration { get; set; }
        [Display(Name = "Right Rebound")]
        public string RightRebound { get; set; }
        [Display(Name = "Nystagmus Torsional Right")]
        public bool NystagmusTorsionalRight { get; set; }
        [Display(Name = "Nystagmus Torsional Right Side")]
        [UIHint("Int")]
        public int? NystagmusTorsionalRightSide { get; set; }
        [Display(Name = "Nystagmus Upbeating Right")]
        public bool NystagmusUpbeatingRight { get; set; }
        [Display(Name = "Nystagmus Upbeating Right Side")]
        [UIHint("Int")]
        public int? NystagmusUpbeatingRightSide { get; set; }
        [Display(Name = "Nystagmus Down Beating Right")]
        public bool NystagmusDownBeatingRight { get; set; }
        [Display(Name = "Nystagmus Downbeating Right Side")]
        [UIHint("Int")]
        public int? NystagmusDownbeatingRightSide { get; set; }
        [Display(Name = "Roll Test Left")]
        [UIHint("Int")]
        public int? RollTestLeft { get; set; }
        [Display(Name = "Roll Test Left Geotropic")]
        [UIHint("Int")]
        public int? RollTestLeftGeotropic { get; set; }
        [Display(Name = "Roll Test Left Duration")]
        public string RollTestLeftDuration { get; set; }
        [Display(Name = "Roll Test Right")]
        [UIHint("Int")]
        public int? RollTestRight { get; set; }
        [Display(Name = "Roll Test Right Geotropic")]
        [UIHint("Int")]
        public int? RollTestRightGeotropic { get; set; }
        [Display(Name = "Roll Test Right Duration")]
        public string RollTestRightDuration { get; set; }
        [Display(Name = "Affected Side Treatment")]
        [UIHint("Int")]
        public int? AffectedSideTreatment { get; set; }
        [Display(Name = "Positional Testing Comments")]
        [UIHint("Multiline")]
        public string PositionalTestingComments { get; set; }

        //************************



        //***********************
        // Vestibular Symptoms

        [Display(Name = "Dysequilibrium")]
        public bool Dysequilibrium { get; set; }
        [Display(Name = "Vertigo")]
        public bool Vertigo { get; set; }
        [Display(Name = "Oscillopsia")]
        public bool Oscillopsia { get; set; }
        [Display(Name = "Motion Sickness")]
        public bool MotionSickness { get; set; }
        [Display(Name = "Lightheadedness")]
        public bool Lightheadedness { get; set; }
        [Display(Name = "Rocking Or Swaying")]
        public bool RockingOrSwaying { get; set; }
        [Display(Name = "Diplopia")]
        public bool Diplopia { get; set; }
        [Display(Name = "Floating Swimming Disconnected")]
        public bool FloatingSwimmingDisconnected { get; set; }

        [Display(Name = "Nature Of Onset")]
        [UIHint("Multiline")]
        public string NatureOfOnset { get; set; }

        [Display(Name = "Bending Over")]
        public bool BendingOver { get; set; }
        [Display(Name = "Rolling In Bed")]
        public bool RollingInBed { get; set; }
        [Display(Name = "Looking Up")]
        public bool LookingUp { get; set; }
        [Display(Name = "Optokinetic Movement")]
        public bool OptokineticMovement { get; set; }
        [Display(Name = "Turning Head")]
        public bool TurningHead { get; set; }
        [Display(Name = "Walking")]
        public bool Walking { get; set; }
        [Display(Name = "Supine To From Sitting")]
        public bool SupineToFromSitting { get; set; }
        [Display(Name = "Walking In Busy Environment")]
        public bool WalkingInBusyEnvironment { get; set; }
        [Display(Name = "Duration")]
        public string Duration { get; set; }
        [Display(Name = "Duration Unit")]
        public string DurationUnit { get; set; }
        [Display(Name = "Frequency")]
        public string Frequency { get; set; }
        [Display(Name = "Frequency Constant")]
        public bool FrequencyConstant { get; set; }

        [Display(Name = "Exacerbating Factor Comments")]
        [UIHint("Multiline")]
        public string ExacerbatingFactorComments { get; set; }

        [Display(Name = "Medication")]
        public bool Medication { get; set; }
        [Display(Name = "Sitting Still")]
        public bool SittingStill { get; set; }
        [Display(Name = "Lying Down")]
        public bool LyingDown { get; set; }
        [Display(Name = "Closing Eyes")]
        public bool ClosingEyes { get; set; }

        [Display(Name = "Relieving Factor Comments")]
        [UIHint("Multiline")]
        public string RelievingFactorComments { get; set; }

        [Display(Name = "Hearing Loss")]
        public bool HearingLoss { get; set; }
        [Display(Name = "Aural Fullness")]
        public bool AuralFullness { get; set; }
        [Display(Name = "Tinnitus")]
        public bool Tinnitus { get; set; }
        [Display(Name = "Nausea Vomiting")]
        public bool NauseaVomiting { get; set; }
        [Display(Name = "Burning")]
        public bool Burning { get; set; }
        [Display(Name = "Electrical")]
        public bool Electrical { get; set; }
        [Display(Name = "Peripheral Neuropathy")]
        public bool PeripheralNeuropathy { get; set; }
        [Display(Name = "Cervical Pain")]
        public bool CervicalPain { get; set; }
        [Display(Name = "Headache")]
        public bool Headache { get; set; }
        [Display(Name = "Falls Or Near Falls")]
        public bool FallsOrNearFalls { get; set; }
        [Display(Name = "Concurrent Complaint Orthostatic Hypotension")]
        public bool ConcurrentComplaintOrthostaticHypotension { get; set; }
        [Display(Name = "Memory Loss")]
        public bool MemoryLoss { get; set; }

        [Display(Name = "Hearing Loss RLB")]
        public string HearingLossRLB { get; set; }
        [Display(Name = "Aural Fullness RLB")]
        public string AuralFullnessRLB { get; set; }
        [Display(Name = "Tinnitus RLB")]
        public string TinnitusRLB { get; set; }

        [Display(Name = "Concurrent Complaint Comments")]
        [UIHint("Multiline")]
        public string ConcurrentComplaintComments { get; set; }

        [Display(Name = "Vertigo")]
        public string SymptomRatingVertigo { get; set; }
        [Display(Name = "Dysequilibrium")]
        public string SymptomRatingDysequilibrium { get; set; }
        [Display(Name = "Oscillopsia")]
        public string SymptomRatingOscillopsia { get; set; }
        //***********************



        //**********************
        // Vestibular Oculormotor Function
        [Display(Name = "Spontaneous Nystagmus Room Light")]
        [UIHint("Int")]
        public int? SpontaneousNystagmusRoomLight { get; set; }
        [Display(Name = "Spontaneous Nystagmus Vision Suppressed")]
        [UIHint("Int")]
        public int? SpontaneousNystagmusVisionSuppressed { get; set; }
        [Display(Name = "Gaze Holding Nystagmus Room Light")]
        [UIHint("Int")]
        public int? GazeHoldingNystgmusRoomLight { get; set; }
        [Display(Name = "Gaze Holding Nystagmus Vision Suppressed")]
        [UIHint("Int")]
        public int? GazeHoldingNystagmusVisionSuppressed { get; set; }
        [Display(Name = "Skew Deviation Room Light")]
        [UIHint("Int")]
        public int? SkewDeviationRoomLight { get; set; }
        [Display(Name = "Smooth Pursuit")]
        [UIHint("Int")]
        public int? SmoothPursuit { get; set; }
        [Display(Name = "Saccades Room Light")]
        [UIHint("Int")]
        public int? SaccadesRoomLight { get; set; }
        [Display(Name = "Horizontal Head Impulse Test")]
        [UIHint("Int")]
        public int? HorizontalHeadImpulseTest { get; set; }
        [Display(Name = "Vertical Head Impulse Test")]
        [UIHint("Int")]
        public int? VerticalHeadImpulseTest { get; set; }
        [Display(Name = "Snellen Chart")]
        [UIHint("Int")]
        public int? SnellenChart { get; set; }
        [Display(Name = "Head Shaking Nystagmus")]
        [UIHint("Int")]
        public int? HeadShakingNystagmus { get; set; }
        [Display(Name = "VOR Cancellation")]
        [UIHint("Int")]
        public int? VorCancellation { get; set; }
        [Display(Name = "Static Visual Acuity")]
        public string StaticVisualAcuity { get; set; }
        [Display(Name = "Dynamic Visual Acuity Horizontal")]
        public string DynamicVisualAcuityHorizontal { get; set; }
        [Display(Name = "Dynamic Visual Acuity Horizontal Activity")]
        [UIHint("Int")]
        public int? DynamicVisualAcuityHorizontalActivity { get; set; }
        [Display(Name = "Dynamic Visual Acuity Vertical")]
        public string DynamicVisualAcuityVertical { get; set; }
        [Display(Name = "Dynamic Visual Acuity Vertical Activity")]
        [UIHint("Int")]
        public int? DynamicVisualAcuityVerticalActivity { get; set; }
        [Display(Name = "Pressure Test in Room Light")]
        [UIHint("Int")]
        public int? PressureTestinRoomLight { get; set; }
        [Display(Name = "Pressure Test with Vision Suppressed")]
        [UIHint("Int")]
        public int? PressureTestwithVisionSuppressed { get; set; }
        [Display(Name = "Hyperventilation in Room Light")]
        [UIHint("Int")]
        public int? HyperVentilationinRoomLight { get; set; }
        [Display(Name = "Hyperventilation Test with Vision Suppressed")]
        [UIHint("Int")]
        public int? HyperVentilationTestwithVisionSuppressed { get; set; }
        [Display(Name = "Ocular Comments")]
        [UIHint("Multiline")]
        public string OcularComments { get; set; }
        [Display(Name = "Cervicogenic Assessment Comments")]
        [UIHint("Multiline")]
        public string CervicogenicAssessmentComments { get; set; }

        //**********************

        [Display(Name = "Vestibular CPT4 Code Group Assistant")]
        public TreatmentCpt4CodeGroupModel VestibularCpt4CodeGroupAssistant { get; set; }
        [Display(Name = "Vestibular CPT4 Code Group")]
        public TreatmentCpt4CodeGroupModel VestibularCpt4CodeGroup { get; set; }

        // Computed properties for discipline-based labeling
        public string AssistantDisciplineLabelText
        {
            get
            {
                if (string.IsNullOrWhiteSpace(Discipline))
                    return string.Empty;
                
                return $"{Discipline}A provided treatment independent of {Discipline}";
            }
        }

        public string DisciplineLabelText
        {
            get
            {
                if (string.IsNullOrWhiteSpace(Discipline))
                    return string.Empty;
                
                return $"{Discipline} treatment";
            }
        }

        // Computed properties for formatted display
        [Display(Name = "Duration Details")]
        public string DurationText
        {
            get
            {
                if (string.IsNullOrWhiteSpace(Duration) && string.IsNullOrWhiteSpace(DurationUnit))
                    return string.Empty;
                
                return $"Duration: {Duration?.Trim()} {DurationUnit?.Trim()}".Trim();
            }
        }

        [Display(Name = "Frequency Details")]
        public string FrequencyText
        {
            get
            {
                var parts = new List<string>();
                
                if (!string.IsNullOrWhiteSpace(Frequency))
                    parts.Add(Frequency.Trim());
                
                if (FrequencyConstant)
                    parts.Add("Constant");
                
                if (parts.Count == 0)
                    return string.Empty;
                
                return $"Frequency: {string.Join(" ", parts)}";
            }
        }

        // Translation methods for various field values
        private string TranslateRLB(string value)
        {
            return value switch
            {
                "R" => " (Right)",
                "L" => " (Left)",
                "B" => " (Both)",
                _ => string.Empty
            };
        }

        private string TranslateLeftRight(int? value)
        {
            return value switch
            {
                1 => "Left",
                2 => "Right",
                _ => string.Empty
            };
        }

        private string TranslatePositiveNegative(int? value)
        {
            return value switch
            {
                1 => "Positive",
                2 => "Negative",
                _ => string.Empty
            };
        }

        private string TranslateSkewDeviationRoomLight(int? value)
        {
            return value switch
            {
                1 => "Positive Right (Eye Up)",
                2 => "Positive Left (Eye Up)",
                3 => "Negative",
                _ => string.Empty
            };
        }

        private string TranslateSmoothPursuit(int? value)
        {
            return value switch
            {
                1 => "Normal",
                2 => "Asymmetrical",
                3 => "Saccadic",
                4 => "Direction Changing Nystagmus",
                _ => string.Empty
            };
        }

        private string TranslateSaccadesAndVOR(int? value)
        {
            return value switch
            {
                1 => "Normal",
                2 => "Abnormal (central sign)",
                _ => string.Empty
            };
        }

        private string TranslateAssessmentMethods(int? value)
        {
            return value switch
            {
                1 => "Normal",
                2 => "Abnormal Left",
                3 => "Abnormal Right",
                4 => "Abnormal Bilaterally",
                _ => string.Empty
            };
        }

        private string TranslateVisualAcuityActivity(int? value)
        {
            return value switch
            {
                1 => "Adequate for Normal Functional Activity",
                2 => "Inadequate for Normal Functional Activity",
                _ => string.Empty
            };
        }

        private string TranslateRollTest(int? value)
        {
            return value switch
            {
                1 => Version.HasValue && Version.Value == 2 ? "Geotropic (Canalithiasis)" : "Geotropic (Canaliathiasis)",
                2 => "Apogeotropic (Cupulolithiasis)",
                _ => string.Empty
            };
        }

        // Computed properties using translation methods
        [Display(Name = "Hearing Loss")]
        public string HearingLossText => HearingLoss ? $"Hearing Loss{TranslateRLB(HearingLossRLB)}" : string.Empty;

        [Display(Name = "Aural Fullness")]
        public string AuralFullnessText => AuralFullness ? $"Aural Fullness{TranslateRLB(AuralFullnessRLB)}" : string.Empty;

        [Display(Name = "Tinnitus")]
        public string TinnitusText => Tinnitus ? $"Tinnitus{TranslateRLB(TinnitusRLB)}" : string.Empty;

        [Display(Name = "Orthostatic Hypotension")]
        public string OrthostaticHypotensionText => OrthostaticHypotension == 1 ? "Yes" : "No";

        [Display(Name = "Vertebral Artery Screen")]
        public string VertebralArteryScreenText => TranslatePositiveNegative(VertebralArteryScreen);

        [Display(Name = "Sharp Purser Test")]
        public string SharpPurserTestText => TranslatePositiveNegative(SharpPurserTest);

        [Display(Name = "Dix Hallpike Left")]
        public string DixHallpikeLeftText => TranslatePositiveNegative(DixHallpikeLeft);

        [Display(Name = "Dix Hallpike Right")]
        public string DixHallpikeRightText => TranslatePositiveNegative(DixHallpikeRight);

        [Display(Name = "Nystagmus Torsional Left Side")]
        public string NystagmusTorsionalLeftSideText => TranslateLeftRight(NystagmusTorsionalLeftSide);

        [Display(Name = "Nystagmus Upbeating Left Side")]
        public string NystagmusUpbeatingLeftSideText => TranslateLeftRight(NystagmusUpbeatingLeftSide);

        [Display(Name = "Nystagmus Downbeating Left Side")]
        public string NystagmusDownbeatingLeftSideText => TranslateLeftRight(NystagmusDownbeatingLeftSide);

        [Display(Name = "Nystagmus Torsional Right Side")]
        public string NystagmusTorsionalRightSideText => TranslateLeftRight(NystagmusTorsionalRightSide);

        [Display(Name = "Nystagmus Upbeating Right Side")]
        public string NystagmusUpbeatingRightSideText => TranslateLeftRight(NystagmusUpbeatingRightSide);

        [Display(Name = "Nystagmus Downbeating Right Side")]
        public string NystagmusDownbeatingRightSideText => TranslateLeftRight(NystagmusDownbeatingRightSide);

        [Display(Name = "Roll Test Left")]
        public string RollTestLeftText => TranslatePositiveNegative(RollTestLeft);

        [Display(Name = "Roll Test Right")]
        public string RollTestRightText => TranslatePositiveNegative(RollTestRight);

        [Display(Name = "Roll Test Left Geotropic")]
        public string RollTestLeftGeotropicText => TranslateRollTest(RollTestLeftGeotropic);

        [Display(Name = "Roll Test Right Geotropic")]
        public string RollTestRightGeotropicText => TranslateRollTest(RollTestRightGeotropic);

        [Display(Name = "Affected Side Treatment")]
        public string AffectedSideTreatmentText => TranslateLeftRight(AffectedSideTreatment);

        [Display(Name = "Spontaneous Nystagmus Room Light")]
        public string SpontaneousNystagmusRoomLightText => TranslatePositiveNegative(SpontaneousNystagmusRoomLight);

        [Display(Name = "Spontaneous Nystagmus Vision Suppressed")]
        public string SpontaneousNystagmusVisionSuppressedText => TranslatePositiveNegative(SpontaneousNystagmusVisionSuppressed);

        [Display(Name = "Gaze Holding Nystagmus Room Light")]
        public string GazeHoldingNystgmusRoomLightText => TranslatePositiveNegative(GazeHoldingNystgmusRoomLight);

        [Display(Name = "Gaze Holding Nystagmus Vision Suppressed")]
        public string GazeHoldingNystagmusVisionSuppressedText => TranslatePositiveNegative(GazeHoldingNystagmusVisionSuppressed);

        [Display(Name = "Skew Deviation Room Light")]
        public string SkewDeviationRoomLightText => TranslateSkewDeviationRoomLight(SkewDeviationRoomLight);

        [Display(Name = "Smooth Pursuit")]
        public string SmoothPursuitText => TranslateSmoothPursuit(SmoothPursuit);

        [Display(Name = "Saccades Room Light")]
        public string SaccadesRoomLightText => TranslateSaccadesAndVOR(SaccadesRoomLight);

        [Display(Name = "Horizontal Head Impulse Test")]
        public string HorizontalHeadImpulseTestText => TranslateAssessmentMethods(HorizontalHeadImpulseTest);

        [Display(Name = "Vertical Head Impulse Test")]
        public string VerticalHeadImpulseTestText => TranslateAssessmentMethods(VerticalHeadImpulseTest);

        [Display(Name = "Snellen Chart")]
        public string SnellenChartText => TranslateAssessmentMethods(SnellenChart);

        [Display(Name = "Head Shaking Nystagmus")]
        public string HeadShakingNystagmusText => TranslateAssessmentMethods(HeadShakingNystagmus);

        [Display(Name = "VOR Cancellation")]
        public string VorCancellationText => TranslateSaccadesAndVOR(VorCancellation);

        [Display(Name = "Dynamic Visual Acuity Horizontal Activity")]
        public string DynamicVisualAcuityHorizontalActivityText => TranslateVisualAcuityActivity(DynamicVisualAcuityHorizontalActivity);

        [Display(Name = "Dynamic Visual Acuity Vertical Activity")]
        public string DynamicVisualAcuityVerticalActivityText => TranslateVisualAcuityActivity(DynamicVisualAcuityVerticalActivity);

        [Display(Name = "Pressure Test in Room Light")]
        public string PressureTestinRoomLightText => TranslatePositiveNegative(PressureTestinRoomLight);

        [Display(Name = "Pressure Test with Vision Suppressed")]
        public string PressureTestwithVisionSuppressedText => TranslatePositiveNegative(PressureTestwithVisionSuppressed);

        [Display(Name = "Hyperventilation in Room Light")]
        public string HyperVentilationinRoomLightText => TranslatePositiveNegative(HyperVentilationinRoomLight);

        [Display(Name = "Hyperventilation Test with Vision Suppressed")]
        public string HyperVentilationTestwithVisionSuppressedText => TranslatePositiveNegative(HyperVentilationTestwithVisionSuppressed);

        #region Visibility Properties

        // Oculomotor Section Visibility
        public bool ShowOculomotorSection => ShowOculomotorSection1 || ShowOculomotorSection2 || ShowOculomotorSection3 || 
                                           ShowOculomotorSection4 || ShowOculomotorSection5 || ShowOculomotorSection6 ||
                                           !string.IsNullOrEmpty(OcularComments) || !string.IsNullOrEmpty(CervicogenicAssessmentComments);

        public bool ShowOculomotorSection1 => SpontaneousNystagmusRoomLight.HasValue || SpontaneousNystagmusVisionSuppressed.HasValue ||
                                            GazeHoldingNystgmusRoomLight.HasValue || GazeHoldingNystagmusVisionSuppressed.HasValue;

        public bool ShowOculomotorSection2 => SkewDeviationRoomLight.HasValue || SmoothPursuit.HasValue || SaccadesRoomLight.HasValue;

        public bool ShowOculomotorSection3 => HorizontalHeadImpulseTest.HasValue || VerticalHeadImpulseTest.HasValue || 
                                            SnellenChart.HasValue || HeadShakingNystagmus.HasValue;

        public bool ShowOculomotorSection4 => VorCancellation.HasValue;

        public bool ShowOculomotorSection5 => !string.IsNullOrEmpty(StaticVisualAcuity) || !string.IsNullOrEmpty(DynamicVisualAcuityHorizontal) || 
                                            !string.IsNullOrEmpty(DynamicVisualAcuityVertical);

        public bool ShowOculomotorSection6 => PressureTestinRoomLight.HasValue || PressureTestwithVisionSuppressed.HasValue ||
                                            HyperVentilationinRoomLight.HasValue || HyperVentilationTestwithVisionSuppressed.HasValue;

        public bool ShowDynamicVisualAcuityActivity => DynamicVisualAcuityHorizontalActivity.HasValue || DynamicVisualAcuityVerticalActivity.HasValue;

        // Individual Oculomotor Field Visibility
        public bool ShowSpontaneousNystagmusRoomLight => SpontaneousNystagmusRoomLight.HasValue;
        public bool ShowSpontaneousNystagmusVisionSuppressed => SpontaneousNystagmusVisionSuppressed.HasValue;
        public bool ShowGazeHoldingNystgmusRoomLight => GazeHoldingNystgmusRoomLight.HasValue;
        public bool ShowGazeHoldingNystagmusVisionSuppressed => GazeHoldingNystagmusVisionSuppressed.HasValue;
        public bool ShowSkewDeviationRoomLight => SkewDeviationRoomLight.HasValue;
        public bool ShowSmoothPursuit => SmoothPursuit.HasValue;
        public bool ShowSaccadesRoomLight => SaccadesRoomLight.HasValue;
        public bool ShowHorizontalHeadImpulseTest => HorizontalHeadImpulseTest.HasValue;
        public bool ShowVerticalHeadImpulseTest => VerticalHeadImpulseTest.HasValue;
        public bool ShowSnellenChart => SnellenChart.HasValue;
        public bool ShowHeadShakingNystagmus => HeadShakingNystagmus.HasValue;
        public bool ShowVorCancellation => VorCancellation.HasValue;
        public bool ShowStaticVisualAcuity => !string.IsNullOrEmpty(StaticVisualAcuity);
        public bool ShowDynamicVisualAcuityHorizontal => !string.IsNullOrEmpty(DynamicVisualAcuityHorizontal);
        public bool ShowDynamicVisualAcuityVertical => !string.IsNullOrEmpty(DynamicVisualAcuityVertical);
        public bool ShowPressureTestinRoomLight => PressureTestinRoomLight.HasValue;
        public bool ShowPressureTestwithVisionSuppressed => PressureTestwithVisionSuppressed.HasValue;
        public bool ShowHyperVentilationinRoomLight => HyperVentilationinRoomLight.HasValue;
        public bool ShowHyperVentilationTestwithVisionSuppressed => HyperVentilationTestwithVisionSuppressed.HasValue;
        public bool ShowOcularComments => !string.IsNullOrEmpty(OcularComments);
        public bool ShowCervicogenicAssessmentComments => !string.IsNullOrEmpty(CervicogenicAssessmentComments);
        public bool ShowSymptomRatingAnalogScale => !string.IsNullOrEmpty(SymptomRatingVertigo) || !string.IsNullOrEmpty(SymptomRatingDysequilibrium) ||
                                                    !string.IsNullOrEmpty(SymptomRatingOscillopsia);

        // Vestibular Symptoms Section Visibility
        public bool ShowVestibularSymptomsSection => ShowPrimaryComplaints || ShowNatureOfOnset || ShowExacerbatingFactors || 
                                                    ShowDurationFrequency || ShowDuration || ShowFrequency ||
                                                    ShowExacerbatingFactorComments || ShowRelievingFactors || ShowRelievingFactorComments ||
                                                    ShowConcurrentComplaints || ShowConcurrentComplaintComments || ShowSymptomRatingVisualAnalogScales ||
                                                    ShowSymptomRatingVertigo || ShowSymptomRatingDysequilibrium || ShowSymptomRatingOscillopsia;

        // Individual Vestibular Symptoms Field Visibility
        public bool ShowPrimaryComplaints => !string.IsNullOrEmpty(PrimaryComplaintsText);
        public bool ShowNatureOfOnset => !string.IsNullOrEmpty(NatureOfOnset);
        public bool ShowExacerbatingFactors => !string.IsNullOrEmpty(ExacerbatingFactorsText);
        public bool ShowDurationFrequency => ShowDuration || ShowFrequency;
        public bool ShowDuration => !string.IsNullOrEmpty(DurationText);
        public bool ShowFrequency => !string.IsNullOrEmpty(FrequencyText);
        public bool ShowExacerbatingFactorComments => !string.IsNullOrEmpty(ExacerbatingFactorComments);
        public bool ShowRelievingFactors => !string.IsNullOrEmpty(RelievingFactorsText);
        public bool ShowRelievingFactorComments => !string.IsNullOrEmpty(RelievingFactorComments);
        public bool ShowConcurrentComplaints => !string.IsNullOrEmpty(ConcurrentComplaintsText);
        public bool ShowConcurrentComplaintComments => !string.IsNullOrEmpty(ConcurrentComplaintComments);
        public bool ShowSymptomRatingVisualAnalogScales => ShowSymptomRatingAnalogScale;
        public bool ShowSymptomRatingVertigo => !string.IsNullOrEmpty(SymptomRatingVertigo);
        public bool ShowSymptomRatingDysequilibrium => !string.IsNullOrEmpty(SymptomRatingDysequilibrium);
        public bool ShowSymptomRatingOscillopsia => !string.IsNullOrEmpty(SymptomRatingOscillopsia);

		// Vestibular Positional Tests Section Visibility
		public bool ShowVestibularPositionalTestsSection => ShowOrthostaticHypotension || ShowBloodPressureMeasurements || 
                                                          ShowVertebralArteryScreen || ShowDixHallpikeTests || 
                                                          ShowRollTests || ShowAffectedSideTreatment || 
                                                          !string.IsNullOrEmpty(PositionalTestingComments);

        public bool ShowOrthostaticHypotension => OrthostaticHypotension.HasValue;

        public bool ShowBloodPressureMeasurements => !string.IsNullOrEmpty(SupineFiveMinutes) || !string.IsNullOrEmpty(SupineToStanding);

        public bool ShowSupineFiveMinutes => !string.IsNullOrEmpty(SupineFiveMinutes);
        public bool ShowSupineToStanding => !string.IsNullOrEmpty(SupineToStanding);

        public bool ShowVertebralArteryScreen => VertebralArteryScreen.HasValue || SharpPurserTest.HasValue;
        public bool ShowVertebralArteryScreenField => VertebralArteryScreen.HasValue;
        public bool ShowSharpPurserTest => SharpPurserTest.HasValue;

        public bool ShowDixHallpikeTests => ShowDixHallpikeLeft || ShowDixHallpikeRight;

        public bool ShowDixHallpikeLeft => DixHallpikeLeft.HasValue;
        public bool ShowDixHallpikeLeftDetails => DixHallpikeLeft.HasValue && DixHallpikeLeft.Value != 2;
        public bool ShowLeftLatency => !string.IsNullOrEmpty(LeftLatency) && ShowDixHallpikeLeftDetails;
        public bool ShowLeftDuration => !string.IsNullOrEmpty(LeftDuration) && ShowDixHallpikeLeftDetails;
        public bool ShowLeftRebound => !string.IsNullOrEmpty(LeftRebound) && ShowDixHallpikeLeftDetails;
        public bool ShowLeftNystagmus => ShowDixHallpikeLeftDetails && (NystagmusTorsionalLeft || NystagmusUpbeatingLeft || NystagmusDownBeatingLeft);
        public bool ShowLeftTorsional => NystagmusTorsionalLeft && ShowDixHallpikeLeftDetails;
        public bool ShowLeftUpbeating => NystagmusUpbeatingLeft && ShowDixHallpikeLeftDetails;
        public bool ShowLeftDownbeating => NystagmusDownBeatingLeft && ShowDixHallpikeLeftDetails;

        public bool ShowDixHallpikeRight => DixHallpikeRight.HasValue;
        public bool ShowDixHallpikeRightDetails => DixHallpikeRight.HasValue && DixHallpikeRight.Value != 2;
        public bool ShowRightLatency => !string.IsNullOrEmpty(RightLatency) && ShowDixHallpikeRightDetails;
        public bool ShowRightDuration => !string.IsNullOrEmpty(RightDuration) && ShowDixHallpikeRightDetails;
        public bool ShowRightRebound => !string.IsNullOrEmpty(RightRebound) && ShowDixHallpikeRightDetails;
        public bool ShowRightNystagmus => ShowDixHallpikeRightDetails && (NystagmusTorsionalRight || NystagmusUpbeatingRight || NystagmusDownBeatingRight);
        public bool ShowRightTorsional => NystagmusTorsionalRight && ShowDixHallpikeRightDetails;
        public bool ShowRightUpbeating => NystagmusUpbeatingRight && ShowDixHallpikeRightDetails;
        public bool ShowRightDownbeating => NystagmusDownBeatingRight && ShowDixHallpikeRightDetails;

        public bool ShowRollTests => ShowRollTestLeft || ShowRollTestRight;
        public bool ShowRollTestLeft => RollTestLeft.HasValue;
        public bool ShowRollTestLeftGeotropic => RollTestLeft.HasValue && RollTestLeft.Value == 1;
        public bool ShowRollTestLeftDuration => !string.IsNullOrEmpty(RollTestLeftDuration);
        public bool ShowRollTestRight => RollTestRight.HasValue;
        public bool ShowRollTestRightGeotropic => RollTestRight.HasValue && RollTestRight.Value == 1;
        public bool ShowRollTestRightDuration => !string.IsNullOrEmpty(RollTestRightDuration);

        public bool ShowAffectedSideTreatment => AffectedSideTreatment.HasValue;
        public bool ShowPositionalTestingComments => !string.IsNullOrEmpty(PositionalTestingComments);

        // Nystagmus combined text properties for cleaner view rendering
        public string LeftNystagmusText
        {
            get
            {
                var nystagmusTypes = new List<string>();
                if (NystagmusTorsionalLeft) nystagmusTypes.Add("Torsional");
                if (NystagmusUpbeatingLeft) nystagmusTypes.Add("Upbeating");
                if (NystagmusDownBeatingLeft) nystagmusTypes.Add("Down Beating");
                return string.Join("<br />", nystagmusTypes);
            }
        }

        public string RightNystagmusText
        {
            get
            {
                var nystagmusTypes = new List<string>();
                if (NystagmusTorsionalRight) nystagmusTypes.Add("Torsional");
                if (NystagmusUpbeatingRight) nystagmusTypes.Add("Upbeating");
                if (NystagmusDownBeatingRight) nystagmusTypes.Add("Down Beating");
                return string.Join("<br />", nystagmusTypes);
            }
        }

        #endregion

        // Checkbox answers for grouped fields
        [Display(Name = "Primary Complaints")]
        public string PrimaryComplaintsText
        {
            get
            {
                var complaints = new List<string>();
                if (Dysequilibrium) complaints.Add("Dysequilibrium");
                if (Vertigo) complaints.Add("Vertigo");
                if (Oscillopsia) complaints.Add("Oscillopsia");
                if (MotionSickness) complaints.Add("Motion Sickness");
                if (Lightheadedness) complaints.Add("Lightheadedness");
                if (RockingOrSwaying) complaints.Add("Rocking or Swaying");
                if (Diplopia) complaints.Add("Diplopia");
                if (FloatingSwimmingDisconnected) complaints.Add("Floating, Swimming, Disconnected");
                
                return string.Join(", ", complaints);
            }
        }

        [Display(Name = "Exacerbating Factors")]
        public string ExacerbatingFactorsText
        {
            get
            {
                var factors = new List<string>();
                if (BendingOver) factors.Add("Bending over");
                if (RollingInBed) factors.Add("Rolling in bed");
                if (LookingUp) factors.Add("Looking up");
                if (OptokineticMovement) factors.Add("Optokinetic movement");
                if (TurningHead) factors.Add("Turning head");
                if (Walking) factors.Add("Walking");
                if (SupineToFromSitting) factors.Add("Supine to/from sitting");
                if (WalkingInBusyEnvironment) factors.Add("Walking in busy environment");
                
                return string.Join(", ", factors);
            }
        }

        [Display(Name = "Relieving Factors")]
        public string RelievingFactorsText
        {
            get
            {
                var factors = new List<string>();
                if (Medication) factors.Add("Medication");
                if (SittingStill) factors.Add("Sitting still");
                if (LyingDown) factors.Add("Lying down");
                if (ClosingEyes) factors.Add("Closing eyes");
                
                return string.Join(", ", factors);
            }
        }

        [Display(Name = "Concurrent Complaints")]
        public string ConcurrentComplaintsText
        {
            get
            {
                var complaints = new List<string>();
                if (HearingLoss) complaints.Add(HearingLossText);
                if (AuralFullness) complaints.Add(AuralFullnessText);
                if (Tinnitus) complaints.Add(TinnitusText);
                if (NauseaVomiting) complaints.Add("Nausea Vomiting");
                if (Burning) complaints.Add("Burning");
                if (Electrical) complaints.Add("Electrical");
                if (PeripheralNeuropathy) complaints.Add("Peripheral Neuropathy");
                if (CervicalPain) complaints.Add("Cervical Pain");
                if (Headache) complaints.Add("Headache");
                if (FallsOrNearFalls) complaints.Add("Falls Or Near Falls");
                if (ConcurrentComplaintOrthostaticHypotension) complaints.Add("Orthostatic Hypotension");
                if (MemoryLoss) complaints.Add("Memory Loss");
                
                return string.Join(", ", complaints);
            }
        }

        public VestibularDocumentModel()
        {
            //************************
            // Vestibular Positional Tests
            SupineFiveMinutes = string.Empty;
            SupineToStanding = string.Empty;
            LeftLatency = string.Empty;
            LeftDuration = string.Empty;
            LeftRebound = string.Empty;
            RightDuration = string.Empty;
            RightLatency = string.Empty;
            RightRebound = string.Empty;
            RollTestLeftDuration = string.Empty;
            RollTestRightDuration = string.Empty;
            PositionalTestingComments = string.Empty;

            //************************



            //***********************
            // Vestibular Symptoms

            //***********************



            //**********************
            // Vestibular Oculormotor Function
            StaticVisualAcuity = string.Empty;
            DynamicVisualAcuityHorizontal = string.Empty;
            DynamicVisualAcuityVertical = string.Empty;
            OcularComments = string.Empty;
            CervicogenicAssessmentComments = string.Empty;

            //**********************

            VestibularCpt4CodeGroup = new TreatmentCpt4CodeGroupModel();
            VestibularCpt4CodeGroupAssistant = new TreatmentCpt4CodeGroupModel();
        }
    }
}
