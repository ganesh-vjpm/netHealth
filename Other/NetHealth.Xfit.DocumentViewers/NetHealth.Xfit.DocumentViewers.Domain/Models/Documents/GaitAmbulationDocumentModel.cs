
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class GaitAmbulationDocumentModel : BaseDocumentModel
    {
        [Display(Name = "Gait Ambulation ID")]
        public int? GaitAmbulationId { get; set; }

        // Device properties - individual devices
        [Display(Name = "Device Cane")]
        public bool DeviceCane { get; set; }
        [Display(Name = "Device Walking Pole")]
        public bool DeviceWalkingPole { get; set; }
        [Display(Name = "Device Small Based Quad Cane")]
        public bool DeviceSmallBasedQuadCane { get; set; }
        [Display(Name = "Device Wide Based Quad Cane")]
        public bool DeviceWideBasedQuadCane { get; set; }
        [Display(Name = "Device Axillary Crutches")]
        public bool DeviceAxillaryCrutches { get; set; }
        [Display(Name = "Device Forearm Crutches")]
        public bool DeviceForearmCrutches { get; set; }
        [Display(Name = "Device Standard Walker")]
        public bool DeviceStandardWalker { get; set; }
        [Display(Name = "Device Rolling Walker")]
        public bool DeviceRollingWalker { get; set; }
        [Display(Name = "Device Rollator")]
        public bool DeviceRollator { get; set; }
        [Display(Name = "Device Hemi Walker")]
        public bool DeviceHemiWalker { get; set; }
        [Display(Name = "Device Pediatric Posterior Walker")]
        public bool DevicePediatricPosteriorWalker { get; set; }
        [Display(Name = "Device Other")]
        public bool DeviceOther { get; set; }
        [Display(Name = "Device Other Text")]
        public string DeviceOtherText { get; set; }
        [Display(Name = "Device Pediatric Anterior Walker")]
        public bool DevicePediatricAnteriorWalker { get; set; }
        [Display(Name = "Device Gait Trainer")]
        public bool DeviceGaitTrainer { get; set; }
        [Display(Name = "Device Tripod Cane")]
        public bool DeviceTripodCane { get; set; }
        [Display(Name = "Device Parallel Bars")]
        public bool DeviceParallelBars { get; set; }
        [Display(Name = "Device Wall Railing")]
        public bool DeviceWallRailing { get; set; }
        [Display(Name = "Device Knee Scooter")]
        public bool DeviceKneeScooter { get; set; }

        // Platform walker options
        [Display(Name = "Use Platform")]
        public bool UsePlatform { get; set; }
        [Display(Name = "Use Platform Side")]
        public int? UsePlatformSide { get; set; }
        [Display(Name = "Use Platform Side Text")]
        public string UsePlatformSideText { get; set; }
        [Display(Name = "Use Platform Rolling Walker")]
        public bool UsePlatformRollingWalker { get; set; }
        [Display(Name = "Use Platform Rolling Walker Side")]
        public int? UsePlatformRollingWalkerSide { get; set; }
        [Display(Name = "Use Platform Rolling Walker Side Text")]
        public string UsePlatformRollingWalkerSideText { get; set; }

        // Ambulatory level of function
        [Display(Name = "Level Surfaces")]
        public string LevelSurfaces { get; set; }
        [Display(Name = "Level Surfaces Distance")]
        public string LevelSurfacesDistance { get; set; }
        [Display(Name = "Uneven Surfaces")]
        public string UnevenSurfaces { get; set; }
        [Display(Name = "Uneven Surfaces Distance")]
        public string UnevenSurfacesDistance { get; set; }
        [Display(Name = "Curb")]
        public string Curb { get; set; }
        [Display(Name = "Curb Distance")]
        public string CurbDistance { get; set; }
        [Display(Name = "Stairs Without Railing")]
        public string StairsWithoutRailing { get; set; }
        [Display(Name = "Stairs Without Railing Distance")]
        public string StairsWithoutRailingDistance { get; set; }
        [Display(Name = "Stairs With Railing")]
        public string StairsWithRailing { get; set; }
        [Display(Name = "Stairs With Railing Distance")]
        public string StairsWithRailingDistance { get; set; }
        [Display(Name = "Inclines")]
        public string Inclines { get; set; }
        [Display(Name = "Inclines Distance")]
        public string InclinesDistance { get; set; }

        // Comments and analysis
        [Display(Name = "Ambulation Comments")]
        public string AmbulationComments { get; set; }
        [Display(Name = "Gait Analysis")]
        public string GaitAnalysis { get; set; }

        // Gait speed
        [Display(Name = "Gait Speed")]
        public string GaitSpeed { get; set; }
        [Display(Name = "Age Referenced Norms")]
        public int? AgeReferencedNorms { get; set; }
        [Display(Name = "Above Age Referenced Norms Text")]
        public string AboveAgeReferencedNormsText { get; set; }
        [Display(Name = "Gait Speed Comments")]
        public string GaitSpeedComments { get; set; }

        // Treatment code groups
        [Display(Name = "Ambulation Treatment CPT4 Code Group Assistant")]
        public TreatmentCpt4CodeGroupModel AmbulationTreatmentCpt4CodeGroupAssistant { get; set; }
        [Display(Name = "Ambulation Treatment CPT4 Code Group")]
        public TreatmentCpt4CodeGroupModel AmbulationTreatmentCpt4CodeGroup { get; set; }

        // Computed properties for complex string concatenation
        [Display(Name = "Device used during ambulation")]
        public string DevicesUsedText
        {
            get
            {
                var devices = new List<string>();
                
                if (DeviceCane) devices.Add("Cane");
                if (DeviceStandardWalker) devices.Add("Standard Walker");
                if (UsePlatform) 
                {
                    var platformText = "Platform Walker";
                    if (!string.IsNullOrWhiteSpace(UsePlatformSideText))
                        platformText += $": {UsePlatformSideText}";
                    devices.Add(platformText);
                }
                if (DeviceTripodCane) devices.Add("Tripod Cane");
                if (DeviceRollingWalker) devices.Add("Rolling Walker");
                if (UsePlatformRollingWalker)
                {
                    var platformRollingText = "Platform Rolling Walker";
                    if (!string.IsNullOrWhiteSpace(UsePlatformRollingWalkerSideText))
                        platformRollingText += $": {UsePlatformRollingWalkerSideText}";
                    devices.Add(platformRollingText);
                }
                if (DeviceSmallBasedQuadCane) devices.Add("Small based Quad Cane");
                if (DeviceRollator) devices.Add("Rollator");
                if (DeviceGaitTrainer) devices.Add("Gait Trainer");
                if (DeviceWideBasedQuadCane) devices.Add("Wide based Quad Cane");
                if (DeviceHemiWalker) devices.Add("Hemi-Walker");
                if (DeviceKneeScooter) devices.Add("Knee Scooter");
                if (DeviceParallelBars) devices.Add("Parallel Bars");
                if (DeviceWalkingPole) devices.Add("Walking Pole");
                if (DevicePediatricPosteriorWalker) devices.Add("Pediatric Posterior Walker");
                if (DeviceWallRailing) devices.Add("Wall Railing");
                if (DeviceAxillaryCrutches) devices.Add("Axillary Crutches");
                if (DevicePediatricAnteriorWalker) devices.Add("Pediatric Anterior Walker");
                if (DeviceForearmCrutches) devices.Add("Forearm Crutches");
                if (DeviceOther && !string.IsNullOrWhiteSpace(DeviceOtherText)) devices.Add(DeviceOtherText);

                return string.Join(", ", devices);
            }
        }

        [Display(Name = "Gait Speed (20' distance)")]
        public string GaitSpeedWithUnit => !string.IsNullOrWhiteSpace(GaitSpeed) ? $"{GaitSpeed} ft/sec" : string.Empty;
        
        // Computed properties for visibility logic
        public bool ShouldShowAmbulationFunction =>
            !string.IsNullOrWhiteSpace(LevelSurfaces) || !string.IsNullOrWhiteSpace(LevelSurfacesDistance) ||
            !string.IsNullOrWhiteSpace(UnevenSurfaces) || !string.IsNullOrWhiteSpace(UnevenSurfacesDistance) ||
            !string.IsNullOrWhiteSpace(Curb) || !string.IsNullOrWhiteSpace(CurbDistance) ||
            !string.IsNullOrWhiteSpace(StairsWithoutRailing) || !string.IsNullOrWhiteSpace(StairsWithoutRailingDistance) ||
            !string.IsNullOrWhiteSpace(StairsWithRailing) || !string.IsNullOrWhiteSpace(StairsWithRailingDistance) ||
            !string.IsNullOrWhiteSpace(Inclines) || !string.IsNullOrWhiteSpace(InclinesDistance);

        public bool ShouldShowDistanceColumn =>
            !string.IsNullOrWhiteSpace(LevelSurfacesDistance) ||
            !string.IsNullOrWhiteSpace(UnevenSurfacesDistance) ||
            !string.IsNullOrWhiteSpace(CurbDistance) ||
            !string.IsNullOrWhiteSpace(StairsWithoutRailingDistance) ||
            !string.IsNullOrWhiteSpace(StairsWithRailingDistance) ||
            !string.IsNullOrWhiteSpace(InclinesDistance);

        public bool ShouldShowLevelSurfaces => 
            !string.IsNullOrWhiteSpace(LevelSurfaces) || !string.IsNullOrWhiteSpace(LevelSurfacesDistance);

        public bool ShouldShowUnevenSurfaces => 
            !string.IsNullOrWhiteSpace(UnevenSurfaces) || !string.IsNullOrWhiteSpace(UnevenSurfacesDistance);

        public bool ShouldShowCurb => 
            !string.IsNullOrWhiteSpace(Curb) || !string.IsNullOrWhiteSpace(CurbDistance);

        public bool ShouldShowStairsWithoutRailing => 
            !string.IsNullOrWhiteSpace(StairsWithoutRailing) || !string.IsNullOrWhiteSpace(StairsWithoutRailingDistance);

        public bool ShouldShowStairsWithRailing => 
            !string.IsNullOrWhiteSpace(StairsWithRailing) || !string.IsNullOrWhiteSpace(StairsWithRailingDistance);

        public bool ShouldShowInclines => 
            !string.IsNullOrWhiteSpace(Inclines) || !string.IsNullOrWhiteSpace(InclinesDistance);

        public GaitAmbulationDocumentModel()
        {
            AmbulationTreatmentCpt4CodeGroup = new TreatmentCpt4CodeGroupModel();
            AmbulationTreatmentCpt4CodeGroupAssistant = new TreatmentCpt4CodeGroupModel();
        }
    }
}
