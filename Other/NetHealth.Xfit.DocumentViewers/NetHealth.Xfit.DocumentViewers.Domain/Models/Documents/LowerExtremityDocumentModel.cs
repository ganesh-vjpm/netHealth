using System;
using System.ComponentModel.DataAnnotations;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class LowerExtremityDocumentModel : BaseDocumentModel
    {
        [Display(Name = "Instance ID")]
        public int? LowerExtremityInstanceID { get; set; }

        [Display(Name = "Right Dorsalis Pedis Code")]
        public int? RightDorsalisPedisCode { get; set; }
        [Display(Name = "Right Dorsalis Pedis")]
        public string RightDorsalisPedis { get; set; }
        [Display(Name = "Left Dorsalis Pedis Code")]
        public int? LeftDorsalisPedisCode { get; set; }
        [Display(Name = "Left Dorsalis Pedis")]
        public string LeftDorsalisPedis { get; set; }
        [Display(Name = "Right Posterior Tibial Code")]
        public int? RightPosteriorTibialCode { get; set; }
        [Display(Name = "Right Posterior Tibial")]
        public string RightPosteriorTibial { get; set; }
        [Display(Name = "Left Posterior Tibial Code")]
        public int? LeftPosteriorTibialCode { get; set; }
        [Display(Name = "Left Posterior Tibial")]
        public string LeftPosteriorTibial { get; set; }
        [Display(Name = "Right ABI")]
        public string RightABI { get; set; }
        [Display(Name = "Left ABI")]
        public string LeftABI { get; set; }
        [Display(Name = "Right Extremity Color Code")]
        public int? RightExtremityColorCode { get; set; }
        [Display(Name = "Right Extremity Color")]
        public string RightExtremityColor { get; set; }
        [Display(Name = "Left Extremity Color Code")]
        public int? LeftExtremityColorCode { get; set; }
        [Display(Name = "Left Extremity Color")]
        public string LeftExtremityColor { get; set; }
        [Display(Name = "Right Hair Growth Code")]
        public int? RightHairGrowthExtremityCode { get; set; }
        [Display(Name = "Right Hair Growth")]
        public string RightHairGrowthExtremity { get; set; }
        [Display(Name = "Left Hair Growth Code")]
        public int? LeftHairGrowthExtremityCode { get; set; }
        [Display(Name = "Left Hair Growth")]
        public string LeftHairGrowthExtremity { get; set; }
        [Display(Name = "Right Temperature Code")]
        public int? RightTemperatureExtremityCode { get; set; }
        [Display(Name = "Right Temperature")]
        public string RightTemperatureExtremity { get; set; }
        [Display(Name = "Left Temperature Code")]
        public int? LeftTemperatureExtremityCode { get; set; }
        [Display(Name = "Left Temperature")]
        public string LeftTemperatureExtremity { get; set; }
        [Display(Name = "Right Sensation Code")]
        public int? RightSensationCode { get; set; }
        [Display(Name = "Right Sensation")]
        public string RightSensation { get; set; }
        [Display(Name = "Left Sensation Code")]
        public int? LeftSensationCode { get; set; }
        [Display(Name = "Left Sensation")]
        public string LeftSensation { get; set; }
        [Display(Name = "Right CT Edema Code")]
        public int? RightCTEdemaCode { get; set; }
        [Display(Name = "Right CT Edema")]
        public string RightCTEdema { get; set; }
        [Display(Name = "Left CT Edema Code")]
        public int? LeftCTEdemaCode { get; set; }
        [Display(Name = "Left CT Edema")]
        public string LeftCTEdema { get; set; }
        [Display(Name = "Right Calf Measurement")]
        public float? RightCalfMeasurement { get; set; }
        [Display(Name = "Left Calf Measurement")]
        public float? LeftCalfMeasurement { get; set; }
        [Display(Name = "Right Ankle Measurement")]
        public float? RightAnkleMeasurement { get; set; }
        [Display(Name = "Left Ankle Measurement")]
        public float? LeftAnkleMeasurement { get; set; }
        [Display(Name = "Right Foot Measurement")]
        public float? RightFootMeasurement { get; set; }
        [Display(Name = "Left Foot Measurement")]
        public float? LeftFootMeasurement { get; set; }
        [Display(Name = "Left Skin Integrity")]
        public int? LeftSkinIntegrity { get; set; }
        [Display(Name = "Right Skin Integrity")]
        public int? RightSkinIntegrity { get; set; }
        [Display(Name = "Left Device In Use Code")]
        public int? LeftDeviceInUseCode { get; set; }
        [Display(Name = "Left Device In Use")]
        public string LeftDeviceInUse { get; set; }
        [Display(Name = "Right Device In Use Code")]
        public int? RightDeviceInUseCode { get; set; }
        [Display(Name = "Right Device In Use")]
        public string RightDeviceInUse { get; set; }
        [Display(Name = "Left Used Correctly Code")]
        public int? LeftUsedCorrectlyCode { get; set; }
        [Display(Name = "Left Used Correctly")]
        public string LeftUsedCorrectly { get; set; }
        [Display(Name = "Right Used Correctly Code")]
        public int? RightUsedCorrectlyCode { get; set; }
        [Display(Name = "Right Used Correctly")]
        public string RightUsedCorrectly { get; set; }
        [Display(Name = "Left Device Used Code")]
        public int? LeftDeviceUsedCode { get; set; }
        [Display(Name = "Left Device Used")]
        public string LeftDeviceUsed { get; set; }
        [Display(Name = "Right Device Used Code")]
        public int? RightDeviceUsedCode { get; set; }
        [Display(Name = "Right Device Used")]
        public string RightDeviceUsed { get; set; }
        [Display(Name = "Calf Point Of Measurement")]
        public float? CalfPointOfMeasurement { get; set; }
        [Display(Name = "Ankle Point Of Measurement")]
        public float? AnklePointOfMeasurement { get; set; }
        [Display(Name = "Foot Point Of Measurement")]
        public float? FootPointOfMeasurement { get; set; }
        [Display(Name = "Calf Measurement From")]
        public string CalfMeasurementFrom { get; set; }
        [Display(Name = "Ankle Measurement From")]
        public string AnkleMeasurementFrom { get; set; }
        [Display(Name = "Foot Measurement From")]
        public string FootMeasurementFrom { get; set; }
        [Display(Name = "Compression Left Device In Use Code")]
        public int? CompressionLeftDeviceInUseCode { get; set; }
        [Display(Name = "Compression Left Device In Use")]
        public string CompressionLeftDeviceInUse { get; set; }
        [Display(Name = "Compression Right Device In Use Code")]
        public int? CompressionRightDeviceInUseCode { get; set; }
        [Display(Name = "Compression Right Device In Use")]
        public string CompressionRightDeviceInUse { get; set; }
        [Display(Name = "Compression Left Used Correctly Code")]
        public int? CompressionLeftUsedCorrectlyCode { get; set; }
        [Display(Name = "Compression Left Used Correctly")]
        public string CompressionLeftUsedCorrectly { get; set; }
        [Display(Name = "Compression Right Used Correctly Code")]
        public int? CompressionRightUsedCorrectlyCode { get; set; }
        [Display(Name = "Compression Right Used Correctly")]
        public string CompressionRightUsedCorrectly { get; set; }
        [Display(Name = "Compression Left Device Used Code")]
        public int? CompressionLeftDeviceUsedCode { get; set; }
        [Display(Name = "Compression Left Device Used")]
        public string CompressionLeftDeviceUsed { get; set; }
        [Display(Name = "Compression Right Device Used Code")]
        public int? CompressionRightDeviceUsedCode { get; set; }
        [Display(Name = "Compression Right Device Used")]
        public string CompressionRightDeviceUsed { get; set; }
        [Display(Name = "Left Popliteal Code")]
        public int? LeftPoplitealCode { get; set; }
        [Display(Name = "Left Popliteal")]
        public string LeftPopliteal { get; set; }
        [Display(Name = "Right Popliteal Code")]
        public int? RightPoplitealCode { get; set; }
        [Display(Name = "Right Popliteal")]
        public string RightPopliteal { get; set; }
        [Display(Name = "Left Ankle Pressure")]
        public int? LeftAnklePressure { get; set; }

        [Display(Name = "Right Ankle Pressure")]
        public int? RightAnklePressure { get; set; }

        [Display(Name = "Left Brachial Pressure")]
        public int? LeftBrachialPressure { get; set; }

        [Display(Name = "Right Brachial Pressure")]
        public int? RightBrachialPressure { get; set; }

        [Display(Name = "Left Capillary Refill Code")]
        public int? LeftCapillaryRefillCode { get; set; }
        [Display(Name = "Left Capillary Refill")]
        public string LeftCapillaryRefill { get; set; }
        [Display(Name = "Right Capillary Refill Code")]
        public int? RightCapillaryRefillCode { get; set; }
        [Display(Name = "Right Capillary Refill")]
        public string RightCapillaryRefill { get; set; }
        [Display(Name = "Left Erythema Code")]
        public int? LeftErythemaCode { get; set; }
        [Display(Name = "Left Erythema")]
        public string LeftErythema { get; set; }
        [Display(Name = "Right Erythema Code")]
        public int? RightErythemaCode { get; set; }
        [Display(Name = "Right Erythema")]
        public string RightErythema { get; set; }
        [Display(Name = "Left Dependent Rubor Code")]
        public int? LeftDependentRuborCode { get; set; }
        [Display(Name = "Left Dependent Rubor")]
        public string LeftDependentRubor { get; set; }
        [Display(Name = "Right Dependent Rubor Code")]
        public int? RightDependentRuborCode { get; set; }
        [Display(Name = "Right Dependent Rubor")]
        public string RightDependentRubor { get; set; }
        [Display(Name = "Left Hyperpigmentation Code")]
        public int? LeftHyperpigmentationCode { get; set; }
        [Display(Name = "Left Hyperpigmentation")]
        public string LeftHyperpigmentation { get; set; }
        [Display(Name = "Right Hyperpigmentation Code")]
        public int? RightHyperpigmentationCode { get; set; }
        [Display(Name = "Right Hyperpigmentation")]
        public string RightHyperpigmentation { get; set; }
        [Display(Name = "Left Lipodermatosclerosis Code")]
        public int? LeftLipodermatosclerosisCode { get; set; }
        [Display(Name = "Left Lipodermatosclerosis")]
        public string LeftLipodermatosclerosis { get; set; }
        [Display(Name = "Right Lipodermatosclerosis Code")]
        public int? RightLipodermatosclerosisCode { get; set; }
        [Display(Name = "Right Lipodermatosclerosis")]
        public string RightLipodermatosclerosis { get; set; }
        [Display(Name = "Right TBI")]
        public string RightTBI { get; set; }
        [Display(Name = "Left TBI")]
        public string LeftTBI { get; set; }
        [Display(Name = "Left Toe Pressure")]
        public int? LeftToePressure { get; set; }

        [Display(Name = "Right Toe Pressure")]
        public int? RightToePressure { get; set; }

        [Display(Name = "Use Centimeters")]
        public bool UseCentimeters { get; set; }

        //Accelecare Properties
        [Display(Name = "Right Doppler Dorsalis Pedis Code")]
        public int? RightDopplerDorsalisPedisCode { get; set; }
        [Display(Name = "Right Doppler Dorsalis Pedis")]
        public string RightDopplerDorsalisPedis { get; set; }
        [Display(Name = "Left Doppler Dorsalis Pedis Code")]
        public int? LeftDopplerDorsalisPedisCode { get; set; }
        [Display(Name = "Left Doppler Dorsalis Pedis")]
        public string LeftDopplerDorsalisPedis { get; set; }
        [Display(Name = "Right Doppler Posterior Tibial Code")]
        public int? RightDopplerPosteriorTibialCode { get; set; }
        [Display(Name = "Right Doppler Posterior Tibial")]
        public string RightDopplerPosteriorTibial { get; set; }
        [Display(Name = "Left Doppler Posterior Tibial Code")]
        public int? LeftDopplerPosteriorTibialCode { get; set; }
        [Display(Name = "Left Doppler Posterior Tibial")]
        public string LeftDopplerPosteriorTibial { get; set; }

        //National Healing Properties
        [Display(Name = "Right Amputation")]
        public bool RightAmputation { get; set; }
        [Display(Name = "Left Amputation")]
        public bool LeftAmputation { get; set; }
        [Display(Name = "Claudication Mental Status")]
        public bool ClaudicationMentalStatus { get; set; }
        [Display(Name = "Claudication Assessment Left Text")]
        public string ClaudicationAssessmentLeftText { get; set; }
        [Display(Name = "Claudication Assessment Left Code")]
        public int? ClaudicationAssessmentLeftCode { get; set; }
        [Display(Name = "Claudication Assessment Right Text")]
        public string ClaudicationAssessmentRightText { get; set; }
        [Display(Name = "Claudication Assessment Right Code")]
        public int? ClaudicationAssessmentRightCode { get; set; }

        [Display(Name = "Popliteal Palpable Left Code")]
        public int? PoplitealPalpableLeftCode { get; set; }
        [Display(Name = "Popliteal Palpable Left Text")]
        public string PoplitealPalpableLeftText { get; set; }
        [Display(Name = "Popliteal Palpable Right Code")]
        public int? PoplitealPalpableRightCode { get; set; }
        [Display(Name = "Popliteal Palpable Right Text")]
        public string PoplitealPalpableRightText { get; set; }

        [Display(Name = "Popliteal Doppler Left Code")]
        public int? PoplitealDopplerLeftCode { get; set; }
        [Display(Name = "Popliteal Doppler Left Text")]
        public string PoplitealDopplerLeftText { get; set; }
        [Display(Name = "Popliteal Doppler Right Code")]
        public int? PoplitealDopplerRightCode { get; set; }
        [Display(Name = "Popliteal Doppler Right Text")]
        public string PoplitealDopplerRightText { get; set; }

        [Display(Name = "Tibial Palpable Left Code")]
        public int? TibialPalpableLeftCode { get; set; }
        [Display(Name = "Tibial Palpable Left Text")]
        public string TibialPalpableLeftText { get; set; }
        [Display(Name = "Tibial Palpable Right Code")]
        public int? TibialPalpableRightCode { get; set; }
        [Display(Name = "Tibial Palpable Right Text")]
        public string TibialPalpableRightText { get; set; }

        [Display(Name = "Tibial Doppler Left Code")]
        public int? TibialDopplerLeftCode { get; set; }
        [Display(Name = "Tibial Doppler Left Text")]
        public string TibialDopplerLeftText { get; set; }
        [Display(Name = "Tibial Doppler Right Code")]
        public int? TibialDopplerRightCode { get; set; }
        [Display(Name = "Tibial Doppler Right Text")]
        public string TibialDopplerRightText { get; set; }

        [Display(Name = "Dorsalis Palpable Left Code")]
        public int? DorsalisPalpableLeftCode { get; set; }
        [Display(Name = "Dorsalis Palpable Left Text")]
        public string DorsalisPalpableLeftText { get; set; }
        [Display(Name = "Dorsalis Palpable Right Code")]
        public int? DorsalisPalpableRightCode { get; set; }
        [Display(Name = "Dorsalis Palpable Right Text")]
        public string DorsalisPalpableRightText { get; set; }

        [Display(Name = "Dorsalis Doppler Left Code")]
        public int? DorsalisDopplerLeftCode { get; set; }
        [Display(Name = "Dorsalis Doppler Left Text")]
        public string DorsalisDopplerLeftText { get; set; }
        [Display(Name = "Dorsalis Doppler Right Code")]
        public int? DorsalisDopplerRightCode { get; set; }
        [Display(Name = "Dorsalis Doppler Right Text")]
        public string DorsalisDopplerRightText { get; set; }

        [Display(Name = "Blanched Elevated Left Code")]
        public int? BlanchedElevatedLeftCode { get; set; }
        [Display(Name = "Blanched Elevated Left Text")]
        public string BlanchedElevatedLeftText { get; set; }
        [Display(Name = "Blanched Elevated Right Code")]
        public int? BlanchedElevatedRightCode { get; set; }
        [Display(Name = "Blanched Elevated Right Text")]
        public string BlanchedElevatedRightText { get; set; }

        [Display(Name = "Toe Nail Thick Left Code")]
        public int? ToeNailThickLeftCode { get; set; }
        [Display(Name = "Toe Nail Thick Left Text")]
        public string ToeNailThickLeftText { get; set; }
        [Display(Name = "Toe Nail Thick Right Code")]
        public int? ToeNailThickRightCode { get; set; }
        [Display(Name = "Toe Nail Thick Right Text")]
        public string ToeNailThickRightText { get; set; }

        [Display(Name = "Toe Nail Discolored Left Code")]
        public int? ToeNailDiscoloredLeftCode { get; set; }
        [Display(Name = "Toe Nail Discolored Left Text")]
        public string ToeNailDiscoloredLeftText { get; set; }
        [Display(Name = "Toe Nail Discolored Right Code")]
        public int? ToeNailDiscoloredRightCode { get; set; }
        [Display(Name = "Toe Nail Discolored Right Text")]
        public string ToeNailDiscoloredRightText { get; set; }

        [Display(Name = "Toe Nail Deformed Left Code")]
        public int? ToeNailDeformedLeftCode { get; set; }
        [Display(Name = "Toe Nail Deformed Left Text")]
        public string ToeNailDeformedLeftText { get; set; }
        [Display(Name = "Toe Nail Deformed Right Code")]
        public int? ToeNailDeformedRightCode { get; set; }
        [Display(Name = "Toe Nail Deformed Right Text")]
        public string ToeNailDeformedRightText { get; set; }

        [Display(Name = "Toe Nail Improper Left Code")]
        public int? ToeNailImpropLHLeftCode { get; set; }
        [Display(Name = "Toe Nail Improper Left Text")]
        public string ToeNailImpropLHLeftText { get; set; }
        [Display(Name = "Toe Nail Improper Right Code")]
        public int? ToeNailImpropLHRightCode { get; set; }
        [Display(Name = "Toe Nail Improper Right Text")]
        public string ToeNailImpropLHRightText { get; set; }
        public DateTime? LastVascularStudy { get; set; }
        [Display(Name = "Last Vascular Study")]
        public string LastVascularStudyFormatted => LastVascularStudy.HasValue ? 
            LastVascularStudy.Value.ToShortDateString() : string.Empty;

        [Display(Name = "Surgical Candidate Code")]
        public int? SurgicalCandidateCode { get; set; }
        [Display(Name = "Surgical Candidate")]
        public string SurgicalCandidate { get; set; }

        [Display(Name = "Assessment not performed")]
        public bool? AssessmentNotPerformed { get; set; }


        public LowerExtremityDocumentModel()
        {
            RightABI = string.Empty;
            LeftABI = string.Empty;
            CalfMeasurementFrom = string.Empty;
            AnkleMeasurementFrom = string.Empty;
            FootMeasurementFrom = string.Empty;
            RightTBI = string.Empty;
            LeftTBI = string.Empty;

            LeftCTEdema = string.Empty;
            RightCTEdema = string.Empty;
            CompressionLeftDeviceInUse = string.Empty;
            CompressionRightDeviceInUse = string.Empty;
            CompressionLeftUsedCorrectly = string.Empty;
            CompressionRightUsedCorrectly = string.Empty;
            CompressionLeftDeviceUsed = string.Empty;
            CompressionRightDeviceUsed = string.Empty;
            LeftSensation = string.Empty;
            RightSensation = string.Empty;
            LeftPopliteal = string.Empty;
            RightPopliteal = string.Empty;
            LeftPosteriorTibial = string.Empty;
            RightPosteriorTibial = string.Empty;
            LeftDorsalisPedis = string.Empty;
            RightDorsalisPedis = string.Empty;
            LeftExtremityColor = string.Empty;
            RightExtremityColor = string.Empty;
            LeftHairGrowthExtremity = string.Empty;
            RightHairGrowthExtremity = string.Empty;
            LeftTemperatureExtremity = string.Empty;
            RightTemperatureExtremity = string.Empty;
            LeftCapillaryRefill = string.Empty;
            RightCapillaryRefill = string.Empty;
            LeftErythema = string.Empty;
            RightErythema = string.Empty;
            LeftDependentRubor = string.Empty;
            RightDependentRubor = string.Empty;
            LeftHyperpigmentation = string.Empty;
            RightHyperpigmentation = string.Empty;
            LeftLipodermatosclerosis = string.Empty;
            RightLipodermatosclerosis = string.Empty;
            LeftDeviceInUse = string.Empty;
            RightDeviceInUse = string.Empty;
            LeftDeviceUsed = string.Empty;
            RightDeviceUsed = string.Empty;
            LeftUsedCorrectly = string.Empty;
            RightUsedCorrectly = string.Empty;

            //Accelecare Properties
            RightDopplerDorsalisPedis = string.Empty;
            LeftDopplerDorsalisPedis = string.Empty;
            RightDopplerPosteriorTibial = string.Empty;
            LeftDopplerPosteriorTibial = string.Empty;

            //National Healing Property
            ClaudicationAssessmentLeftText = string.Empty;
            ClaudicationAssessmentRightText = string.Empty;

            PoplitealPalpableLeftText = string.Empty;
            PoplitealPalpableRightText = string.Empty;
            PoplitealDopplerLeftText = string.Empty;
            PoplitealDopplerRightText = string.Empty;

            TibialPalpableLeftText = string.Empty;
            TibialPalpableRightText = string.Empty;
            TibialDopplerLeftText = string.Empty;
            TibialDopplerRightText = string.Empty;

            DorsalisPalpableLeftText = string.Empty;
            DorsalisPalpableRightText = string.Empty;
            DorsalisDopplerLeftText = string.Empty;
            DorsalisDopplerRightText = string.Empty;

            SurgicalCandidate = string.Empty;
        }
    }
}
