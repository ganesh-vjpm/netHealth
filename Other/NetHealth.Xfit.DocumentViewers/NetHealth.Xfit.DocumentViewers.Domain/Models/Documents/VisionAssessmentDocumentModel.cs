
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class VisionAssessmentDocumentModel : BaseDocumentModel
    {
        [Display(Name = "Vision Assessment ID")]
        public int? VisionAssessmentId { get; set; }

        #region Vision History
        [Display(Name = "Vision History")]
        public List<OptionListBaseModel> visionHistory { get; set; }
        
        [Display(Name = "Vision History Comments")]
        public string visionHistoryComments { get; set; }
        
        [Display(Name = "Vision Complaints")]
        public List<OptionListBaseModel> visionComplaints { get; set; }

        #endregion


        #region Visual Demands
        [Display(Name = "Near Vision Demand")]
        public int? vdNearVision { get; set; }
        
        [Display(Name = "Distance Vision Demand")]
        public int? vdDistanceVision { get; set; }
        
        [Display(Name = "Night Time Vision Demand")]
        public int? vdNightTimeVision { get; set; }
        
        [Display(Name = "Visual Demands Comments")]
        public string vdComments { get; set; }

        // Computed properties for Vision Demands display
        [Display(Name = "Near Vision")]
        public string VdNearVisionText => vdNearVision switch
        {
            1 => "High Demand",
            2 => "Average Demand", 
            3 => "Low Demand",
            _ => null
        };

        [Display(Name = "Distance Vision")]
        public string VdDistanceVisionText => vdDistanceVision switch
        {
            1 => "High Demand",
            2 => "Average Demand",
            3 => "Low Demand", 
            _ => null
        };

        [Display(Name = "Night Time Vision")]
        public string VdNightTimeVisionText => vdNightTimeVision switch
        {
            1 => "High Demand",
            2 => "Average Demand",
            3 => "Low Demand",
            _ => null
        };

        #endregion

        #region Basic Visual Skills
        [Display(Name = "Reading Acuity Right Eye Corrected")]
        public string bvsReadingAcuityRightCorrected { get; set; }
        
        [Display(Name = "Reading Acuity Right Eye Not Corrected")]
        public string bvsReadingAcuityRightNotCorrected { get; set; }
        
        [Display(Name = "Reading Acuity Right Eye Not Tested")]
        public bool? bvsReadingAcuityRightNotTested { get; set; }
        
        [Display(Name = "Reading Acuity Left Eye Corrected")]
        public string bvsReadingAcuityLeftCorrected { get; set; }
        
        [Display(Name = "Reading Acuity Left Eye Not Corrected")]
        public string bvsReadingAcuityLeftNotCorrected { get; set; }
        
        [Display(Name = "Reading Acuity Left Eye Not Tested")]
        public bool? bvsReadingAcuityLeftNotTested { get; set; }
        
        [Display(Name = "Reading Acuity Both Eyes Corrected")]
        public string bvsReadingAcuityBothCorrected { get; set; }
        
        [Display(Name = "Reading Acuity Both Eyes Not Corrected")]
        public string bvsReadingAcuityBothNotCorrected { get; set; }
        
        [Display(Name = "Reading Acuity Both Eyes Not Tested")]
        public bool? bvsReadingAcuityBothNotTested { get; set; }

        // Computed properties for Reading Acuity with 20/ prefix
        [Display(Name = "Right Eye Corrected")]
        public string BvsReadingAcuityRightCorrectedFormatted => 
            !string.IsNullOrWhiteSpace(bvsReadingAcuityRightCorrected) ? $"20/{bvsReadingAcuityRightCorrected}" : null;
            
        [Display(Name = "Right Eye Not Corrected")]
        public string BvsReadingAcuityRightNotCorrectedFormatted => 
            !string.IsNullOrWhiteSpace(bvsReadingAcuityRightNotCorrected) ? $"20/{bvsReadingAcuityRightNotCorrected}" : null;
            
        [Display(Name = "Left Eye Corrected")]
        public string BvsReadingAcuityLeftCorrectedFormatted => 
            !string.IsNullOrWhiteSpace(bvsReadingAcuityLeftCorrected) ? $"20/{bvsReadingAcuityLeftCorrected}" : null;
            
        [Display(Name = "Left Eye Not Corrected")]
        public string BvsReadingAcuityLeftNotCorrectedFormatted => 
            !string.IsNullOrWhiteSpace(bvsReadingAcuityLeftNotCorrected) ? $"20/{bvsReadingAcuityLeftNotCorrected}" : null;
            
        [Display(Name = "Both Eyes Corrected")]
        public string BvsReadingAcuityBothCorrectedFormatted => 
            !string.IsNullOrWhiteSpace(bvsReadingAcuityBothCorrected) ? $"20/{bvsReadingAcuityBothCorrected}" : null;
            
        [Display(Name = "Both Eyes Not Corrected")]
        public string BvsReadingAcuityBothNotCorrectedFormatted => 
            !string.IsNullOrWhiteSpace(bvsReadingAcuityBothNotCorrected) ? $"20/{bvsReadingAcuityBothNotCorrected}" : null;

        //public string bvsReadingAcuityPreviousVisitDate { get; set; }
        //public string bvsReadingAcuityRightCorrectedPrevious { get; set; }
        //public string bvsReadingAcuityRightNotCorrectedPrevious { get; set; }
        //public string bvsReadingAcuityLeftCorrectedPrevious { get; set; }
        //public string bvsReadingAcuityLeftNotCorrectedPrevious { get; set; }
        //public string bvsReadingAcuityBothCorrectedPrevious { get; set; }
        //public string bvsReadingAcuityBothNotCorrectedPrevious { get; set; }

        [Display(Name = "Distance Acuity Right Eye Corrected")]
        public string bvsDistanceAcuityRightCorrected { get; set; }
        
        [Display(Name = "Distance Acuity Right Eye Not Corrected")]
        public string bvsDistanceAcuityRightNotCorrected { get; set; }
        
        [Display(Name = "Distance Acuity Right Eye Not Tested")]
        public bool? bvsDistanceAcuityRightNotTested { get; set; }
        
        [Display(Name = "Distance Acuity Left Eye Corrected")]
        public string bvsDistanceAcuityLeftCorrected { get; set; }
        
        [Display(Name = "Distance Acuity Left Eye Not Corrected")]
        public string bvsDistanceAcuityLeftNotCorrected { get; set; }
        
        [Display(Name = "Distance Acuity Left Eye Not Tested")]
        public bool? bvsDistanceAcuityLeftNotTested { get; set; }
        
        [Display(Name = "Distance Acuity Both Eyes Corrected")]
        public string bvsDistanceAcuityBothCorrected { get; set; }
        
        [Display(Name = "Distance Acuity Both Eyes Not Corrected")]
        public string bvsDistanceAcuityBothNotCorrected { get; set; }
        
        [Display(Name = "Distance Acuity Both Eyes Not Tested")]
        public bool? bvsDistanceAcuityBothNotTested { get; set; }

        // Computed properties for Distance Acuity with 20/ prefix
        [Display(Name = "Right Eye Corrected")]
        public string BvsDistanceAcuityRightCorrectedFormatted => 
            !string.IsNullOrWhiteSpace(bvsDistanceAcuityRightCorrected) ? $"20/{bvsDistanceAcuityRightCorrected}" : null;
            
        [Display(Name = "Right Eye Not Corrected")]
        public string BvsDistanceAcuityRightNotCorrectedFormatted => 
            !string.IsNullOrWhiteSpace(bvsDistanceAcuityRightNotCorrected) ? $"20/{bvsDistanceAcuityRightNotCorrected}" : null;
            
        [Display(Name = "Left Eye Corrected")]
        public string BvsDistanceAcuityLeftCorrectedFormatted => 
            !string.IsNullOrWhiteSpace(bvsDistanceAcuityLeftCorrected) ? $"20/{bvsDistanceAcuityLeftCorrected}" : null;
            
        [Display(Name = "Left Eye Not Corrected")]
        public string BvsDistanceAcuityLeftNotCorrectedFormatted => 
            !string.IsNullOrWhiteSpace(bvsDistanceAcuityLeftNotCorrected) ? $"20/{bvsDistanceAcuityLeftNotCorrected}" : null;
            
        [Display(Name = "Both Eyes Corrected")]
        public string BvsDistanceAcuityBothCorrectedFormatted => 
            !string.IsNullOrWhiteSpace(bvsDistanceAcuityBothCorrected) ? $"20/{bvsDistanceAcuityBothCorrected}" : null;
            
        [Display(Name = "Both Eyes Not Corrected")]
        public string BvsDistanceAcuityBothNotCorrectedFormatted => 
            !string.IsNullOrWhiteSpace(bvsDistanceAcuityBothNotCorrected) ? $"20/{bvsDistanceAcuityBothNotCorrected}" : null;

        //public string bvsDistanceAcuityPreviousVisitDate { get; set; }
        //public string bvsDistanceAcuityRightCorrectedPrevious { get; set; }
        //public string bvsDistanceAcuityRightNotCorrectedPrevious { get; set; }
        //public string bvsDistanceAcuityLeftCorrectedPrevious { get; set; }
        //public string bvsDistanceAcuityLeftNotCorrectedPrevious { get; set; }
        //public string bvsDistanceAcuityBothCorrectedPrevious { get; set; }
        //public string bvsDistanceAcuityBothNotCorrectedPrevious { get; set; }

        [Display(Name = "Night Time Acuity Right Eye Corrected")]
        public string bvsNightTimeAcuityRightCorrected { get; set; }
        
        [Display(Name = "Night Time Acuity Right Eye Not Corrected")]
        public string bvsNightTimeAcuityRightNotCorrected { get; set; }
        
        [Display(Name = "Night Time Acuity Right Eye Not Tested")]
        public bool? bvsNightTimeAcuityRightNotTested { get; set; }
        
        [Display(Name = "Night Time Acuity Left Eye Corrected")]
        public string bvsNightTimeAcuityLeftCorrected { get; set; }
        
        [Display(Name = "Night Time Acuity Left Eye Not Corrected")]
        public string bvsNightTimeAcuityLeftNotCorrected { get; set; }
        
        [Display(Name = "Night Time Acuity Left Eye Not Tested")]
        public bool? bvsNightTimeAcuityLeftNotTested { get; set; }
        
        [Display(Name = "Night Time Acuity Both Eyes Corrected")]
        public string bvsNightTimeAcuityBothCorrected { get; set; }
        
        [Display(Name = "Night Time Acuity Both Eyes Not Corrected")]
        public string bvsNightTimeAcuityBothNotCorrected { get; set; }
        
        [Display(Name = "Night Time Acuity Both Eyes Not Tested")]
        public bool? bvsNightTimeAcuityBothNotTested { get; set; }

        // Computed properties for Night Time Acuity with 20/ prefix
        [Display(Name = "Right Eye Corrected")]
        public string BvsNightTimeAcuityRightCorrectedFormatted => 
            !string.IsNullOrWhiteSpace(bvsNightTimeAcuityRightCorrected) ? $"20/{bvsNightTimeAcuityRightCorrected}" : null;
            
        [Display(Name = "Right Eye Not Corrected")]
        public string BvsNightTimeAcuityRightNotCorrectedFormatted => 
            !string.IsNullOrWhiteSpace(bvsNightTimeAcuityRightNotCorrected) ? $"20/{bvsNightTimeAcuityRightNotCorrected}" : null;
            
        [Display(Name = "Left Eye Corrected")]
        public string BvsNightTimeAcuityLeftCorrectedFormatted => 
            !string.IsNullOrWhiteSpace(bvsNightTimeAcuityLeftCorrected) ? $"20/{bvsNightTimeAcuityLeftCorrected}" : null;
            
        [Display(Name = "Left Eye Not Corrected")]
        public string BvsNightTimeAcuityLeftNotCorrectedFormatted => 
            !string.IsNullOrWhiteSpace(bvsNightTimeAcuityLeftNotCorrected) ? $"20/{bvsNightTimeAcuityLeftNotCorrected}" : null;
            
        [Display(Name = "Both Eyes Corrected")]
        public string BvsNightTimeAcuityBothCorrectedFormatted => 
            !string.IsNullOrWhiteSpace(bvsNightTimeAcuityBothCorrected) ? $"20/{bvsNightTimeAcuityBothCorrected}" : null;
            
        [Display(Name = "Both Eyes Not Corrected")]
        public string BvsNightTimeAcuityBothNotCorrectedFormatted => 
            !string.IsNullOrWhiteSpace(bvsNightTimeAcuityBothNotCorrected) ? $"20/{bvsNightTimeAcuityBothNotCorrected}" : null;

        //public string bvsNightTimeAcuityPreviousVisitDate { get; set; }
        //public string bvsNightTimeAcuityRightCorrectedPrevious { get; set; }
        //public string bvsNightTimeAcuityRightNotCorrectedPrevious { get; set; }
        //public string bvsNightTimeAcuityLeftCorrectedPrevious { get; set; }
        //public string bvsNightTimeAcuityLeftNotCorrectedPrevious { get; set; }
        //public string bvsNightTimeAcuityBothCorrectedPrevious { get; set; }
        //public string bvsNightTimeAcuityBothNotCorrectedPrevious { get; set; }

        [Display(Name = "Low Contrast")]
        public string bvsLowContrast { get; set; }
        
        [Display(Name = "Intermediate Contrast")]
        public string bvsIntermediateContrast { get; set; }
        
        [Display(Name = "High Contrast")]
        public string bvsHighContrast { get; set; }

        [Display(Name = "Glare Acuity Right Eye Corrected")]
        public string bvsGlareAcuityRightCorrected { get; set; }
        
        [Display(Name = "Glare Acuity Right Eye Not Corrected")]
        public string bvsGlareAcuityRightNotCorrected { get; set; }
        
        [Display(Name = "Glare Acuity Right Eye Not Tested")]
        public bool? bvsGlareAcuityRightNotTested { get; set; }
        
        [Display(Name = "Glare Acuity Left Eye Corrected")]
        public string bvsGlareAcuityLeftCorrected { get; set; }
        
        [Display(Name = "Glare Acuity Left Eye Not Corrected")]
        public string bvsGlareAcuityLeftNotCorrected { get; set; }
        
        [Display(Name = "Glare Acuity Left Eye Not Tested")]
        public bool? bvsGlareAcuityLeftNotTested { get; set; }
        
        [Display(Name = "Glare Acuity Both Eyes Corrected")]
        public string bvsGlareAcuityBothCorrected { get; set; }
        
        [Display(Name = "Glare Acuity Both Eyes Not Corrected")]
        public string bvsGlareAcuityBothNotCorrected { get; set; }
        
        [Display(Name = "Glare Acuity Both Eyes Not Tested")]
        public bool? bvsGlareAcuityBothNotTested { get; set; }

        // Computed properties for Glare Acuity with 20/ prefix
        [Display(Name = "Right Eye Corrected")]
        public string BvsGlareAcuityRightCorrectedFormatted => 
            !string.IsNullOrWhiteSpace(bvsGlareAcuityRightCorrected) ? $"20/{bvsGlareAcuityRightCorrected}" : null;
            
        [Display(Name = "Right Eye Not Corrected")]
        public string BvsGlareAcuityRightNotCorrectedFormatted => 
            !string.IsNullOrWhiteSpace(bvsGlareAcuityRightNotCorrected) ? $"20/{bvsGlareAcuityRightNotCorrected}" : null;
            
        [Display(Name = "Left Eye Corrected")]
        public string BvsGlareAcuityLeftCorrectedFormatted => 
            !string.IsNullOrWhiteSpace(bvsGlareAcuityLeftCorrected) ? $"20/{bvsGlareAcuityLeftCorrected}" : null;
            
        [Display(Name = "Left Eye Not Corrected")]
        public string BvsGlareAcuityLeftNotCorrectedFormatted => 
            !string.IsNullOrWhiteSpace(bvsGlareAcuityLeftNotCorrected) ? $"20/{bvsGlareAcuityLeftNotCorrected}" : null;
            
        [Display(Name = "Both Eyes Corrected")]
        public string BvsGlareAcuityBothCorrectedFormatted => 
            !string.IsNullOrWhiteSpace(bvsGlareAcuityBothCorrected) ? $"20/{bvsGlareAcuityBothCorrected}" : null;
            
        [Display(Name = "Both Eyes Not Corrected")]
        public string BvsGlareAcuityBothNotCorrectedFormatted => 
            !string.IsNullOrWhiteSpace(bvsGlareAcuityBothNotCorrected) ? $"20/{bvsGlareAcuityBothNotCorrected}" : null;

        [Display(Name = "Basic Visual Skills Comments")]
        public string bvsComments { get; set; }
        #endregion

        #region Visual Fields        
        [Display(Name = "Method of Testing")]
        public List<OptionListBaseModel> vfMethodOfTesting { get; set; }
        
        [Display(Name = "Observations")]
        public List<OptionListBaseModel> vfObservations { get; set; }
        
        [Display(Name = "Right Eye Saw Target")]
        public string vfRightEyeSawTarget { get; set; }
        
        [Display(Name = "Right Eye Did Not See Target")]
        public string vfRightDidNotSeeTarget { get; set; }
        
        [Display(Name = "Left Eye Saw Target")]
        public string vfLeftEyeSawTarget { get; set; }
        
        [Display(Name = "Left Eye Did Not See Target")]
        public string vfLeftDidNotSeeTarget { get; set; }

        //public string vfRightEyeSawTargetPrevious { get; set; }
        //public string vfRightDidNotSeeTargetPrevious { get; set; }
        //public string vfLeftEyeSawTargetPrevious { get; set; }
        //public string vfLeftDidNotSeeTargetPrevious { get; set; }
        #endregion

        #region Oculomotor Screening        
        [Display(Name = "Eye Alignment")]
        public int? osEyeAlignment { get; set; }
        
        [Display(Name = "Smooth Pursuit")]
        public bool? osSmooth { get; set; }
        
        [Display(Name = "Jerky Movement")]
        public bool? osJerky { get; set; }
        
        [Display(Name = "Nystagmus")]
        public bool? osNystagmus { get; set; }
        
        [Display(Name = "Oculomotor Screening Comments")]
        public string osComments { get; set; }
        
        [Display(Name = "Point of Convergence")]
        public int? osPointofConvergence { get; set; }
        
        //public string osPointofConvergencePrevious { get; set; }
        
        [Display(Name = "Point of Convergence Comments")]
        public string osPointofConvergenceComments { get; set; }
        
        [Display(Name = "Stereopsis Depth Perception")]
        public int? osStereopsisDepthPerception { get; set; }
        
        [Display(Name = "Range of Motion")]
        public int? osRangeofMotion { get; set; }
        
        [Display(Name = "Localization Fixation")]
        public int? osLocalizationFixation { get; set; }
        
        [Display(Name = "Lateral Phoria")]
        public int? osLateralPhoria { get; set; }
        
        [Display(Name = "Vertical Phoria")]
        public int? osVerticalPhoria { get; set; }

        // Computed properties for Oculomotor Screening values
        [Display(Name = "Eye Alignment")]
        public string OsEyeAlignmentText => osEyeAlignment switch
        {
            1 => "Normal",
            2 => "Esotropia",
            3 => "Exotropia",
            _ => null
        };

        [Display(Name = "Point of Convergence")]
        public string OsPointofConvergenceText => $"{osPointofConvergence} Inches";

        [Display(Name = "Lateral Phoria")]
        public string OsLateralPhoriaText => osLateralPhoria switch
        {
            1 => "Esophoria",
            2 => "Exophoria", 
            3 => "Functional",
            _ => null
        };

        [Display(Name = "Vertical Phoria")]
        public string OsVerticalPhoriaText => osVerticalPhoria switch
        {
            1 => "Esophoria",
            2 => "Exophoria",
            3 => "Functional",
            _ => null
        };

        [Display(Name = "Stereopsis/Depth Perception")]
        public string OsStereopsisDepthPerceptionText => osStereopsisDepthPerception switch
        {
            1 => "Normal",
            2 => "Impaired",
            _ => null
        };

        [Display(Name = "Range of Motion")]
        public string OsRangeofMotionText => osRangeofMotion switch
        {
            1 => "Full",
            2 => "Restricted",
            _ => null
        };

        [Display(Name = "Localization/Fixation")]
        public string OsLocalizationFixationText => osLocalizationFixation switch
        {
            1 => "Normal",
            2 => "Impaired",
            _ => null
        };

        #endregion

        #region Intermediate Visual Skills
        [Display(Name = "Evidence of Neglect/Hemi-Inattention")]
        public string ivsEvidenceOfNeglecthemiInattention { get; set; }
        
        [Display(Name = "Saccades")]
        public int? ivsSaccades { get; set; }
        
        [Display(Name = "Cancellations Tasks")]
        public int? ivsCancellationsTasks { get; set; }
        
        [Display(Name = "Line Bisection Tasks")]
        public int? ivsLineBisectionTasks { get; set; }
        
        [Display(Name = "Other")]
        public string ivsOther { get; set; }
        
        [Display(Name = "Visual Search Pattern")]
        public int? ivsVisualSearchPattern { get; set; }
        
        [Display(Name = "Intermediate Visual Skills Comments")]
        public string ivsComments { get; set; }

        // Computed properties for Intermediate Visual Skills
        [Display(Name = "Saccades")]
        public string IvsSaccadesText => ivsSaccades switch
        {
            1 => "Normal",
            2 => "Impaired",
            3 => "Severely Impaired",
            _ => null
        };

        [Display(Name = "Cancellations Tasks")]
        public string IvsCancellationsTasksText => ivsCancellationsTasks switch
        {
            1 => "Normal",
            2 => "Impaired",
            _ => null
        };

        [Display(Name = "Line Bisection Tasks")]
        public string IvsLineBisectionTasksText => ivsLineBisectionTasks switch
        {
            1 => "Normal",
            2 => "Impaired",
            _ => null
        };

        [Display(Name = "Visual Search Pattern")]
        public string IvsVisualSearchPatternText => ivsVisualSearchPattern switch
        {
            1 => "Normal",
            2 => "Impaired",
            _ => null
        };
        #endregion

        #region High Level Visual Skills
        [Display(Name = "Visual Memory Immediate")]
        public string hlvsVisualMemoryImmediate { get; set; }
        
        [Display(Name = "Visual Memory Storage")]
        public string hlvsVisualMemoryStorage { get; set; }
        
        [Display(Name = "Visual Memory Retrieval")]
        public string hlvsVisualMemoryRetrieval { get; set; }
        
        [Display(Name = "Figure Ground")]
        public string hlvsFigureGround { get; set; }
        
        [Display(Name = "Visual Closure")]
        public string hlvsVisualClosure { get; set; }
        
        [Display(Name = "Visuoconstructional Skills")]
        public string hlvsVisuoconstructionalSkills { get; set; }
        
        [Display(Name = "Visuospatial Analysis")]
        public string hlvsVisuospatialAnalysis { get; set; }
        
        [Display(Name = "Visual Motor Integration")]
        public string hlvsVisualMotorIntegration { get; set; }
        
        [Display(Name = "High Level Visual Skills Comments")]
        public string hlvsComments { get; set; }
        #endregion

        [Display(Name = "Vision Assessment Comments")]
        public string visionAssessmentComments { get; set; }

        #region Section Visibility Properties (matching WebForms HideAnswers logic)
        
        // Vision History Section
        public bool ShowVisionHistorySection => 
            (visionHistory?.Count > 0) || 
            !string.IsNullOrEmpty(visionHistoryComments) || 
            (visionComplaints?.Count > 0);
            
        public bool ShowVisionHistoryList => visionHistory?.Count > 0;
        public bool ShowVisionHistoryComments => !string.IsNullOrEmpty(visionHistoryComments);
        public bool ShowVisionComplaints => visionComplaints?.Count > 0;

        // Vision Demands Section
        public bool ShowVisionDemandsSection => 
            vdNearVision.HasValue || vdDistanceVision.HasValue || vdNightTimeVision.HasValue || !string.IsNullOrEmpty(vdComments);
            
        public bool ShowNearVisionDemand => vdNearVision.HasValue;
        public bool ShowDistanceVisionDemand => vdDistanceVision.HasValue;
        public bool ShowNightTimeVisionDemand => vdNightTimeVision.HasValue;
        public bool ShowVisionDemandsComments => !string.IsNullOrEmpty(vdComments);

        // Basic Visual Skills Section
        public bool ShowBasicVisualSkillsSection => ShowVisualInputSkillsSection || ShowBasicVisualSkillsComments;
        
        public bool ShowVisualInputSkillsSection =>
            ShowReadingAcuitySection || ShowDistanceAcuitySection || ShowNightTimeAcuitySection || 
            ShowContrastSensitivitySection || ShowGlareAcuitySection;

        // Reading Acuity
        public bool ShowReadingAcuitySection =>
            ShowReadingAcuityRightEye || ShowReadingAcuityLeftEye || ShowReadingAcuityBothEyes;
            
        public bool ShowReadingAcuityRightEye =>
            !string.IsNullOrEmpty(bvsReadingAcuityRightCorrected) || 
            !string.IsNullOrEmpty(bvsReadingAcuityRightNotCorrected) || 
            bvsReadingAcuityRightNotTested.HasValue;
            
        public bool ShowReadingAcuityLeftEye =>
            !string.IsNullOrEmpty(bvsReadingAcuityLeftCorrected) || 
            !string.IsNullOrEmpty(bvsReadingAcuityLeftNotCorrected) || 
            bvsReadingAcuityLeftNotTested.HasValue;
            
        public bool ShowReadingAcuityBothEyes =>
            !string.IsNullOrEmpty(bvsReadingAcuityBothCorrected) || 
            !string.IsNullOrEmpty(bvsReadingAcuityBothNotCorrected) || 
            bvsReadingAcuityBothNotTested.HasValue;

        // Distance Acuity
        public bool ShowDistanceAcuitySection =>
            ShowDistanceAcuityRightEye || ShowDistanceAcuityLeftEye || ShowDistanceAcuityBothEyes;
            
        public bool ShowDistanceAcuityRightEye =>
            !string.IsNullOrEmpty(bvsDistanceAcuityRightCorrected) || 
            !string.IsNullOrEmpty(bvsDistanceAcuityRightNotCorrected) || 
            bvsDistanceAcuityRightNotTested.HasValue;
            
        public bool ShowDistanceAcuityLeftEye =>
            !string.IsNullOrEmpty(bvsDistanceAcuityLeftCorrected) || 
            !string.IsNullOrEmpty(bvsDistanceAcuityLeftNotCorrected) || 
            bvsDistanceAcuityLeftNotTested.HasValue;
            
        public bool ShowDistanceAcuityBothEyes =>
            !string.IsNullOrEmpty(bvsDistanceAcuityBothCorrected) || 
            !string.IsNullOrEmpty(bvsDistanceAcuityBothNotCorrected) || 
            bvsDistanceAcuityBothNotTested.HasValue;

        // Night Time Acuity
        public bool ShowNightTimeAcuitySection =>
            ShowNightTimeAcuityRightEye || ShowNightTimeAcuityLeftEye || ShowNightTimeAcuityBothEyes;
            
        public bool ShowNightTimeAcuityRightEye =>
            !string.IsNullOrEmpty(bvsNightTimeAcuityRightCorrected) || 
            !string.IsNullOrEmpty(bvsNightTimeAcuityRightNotCorrected) || 
            bvsNightTimeAcuityRightNotTested.HasValue;
            
        public bool ShowNightTimeAcuityLeftEye =>
            !string.IsNullOrEmpty(bvsNightTimeAcuityLeftCorrected) || 
            !string.IsNullOrEmpty(bvsNightTimeAcuityLeftNotCorrected) || 
            bvsNightTimeAcuityLeftNotTested.HasValue;
            
        public bool ShowNightTimeAcuityBothEyes =>
            !string.IsNullOrEmpty(bvsNightTimeAcuityBothCorrected) || 
            !string.IsNullOrEmpty(bvsNightTimeAcuityBothNotCorrected) || 
            bvsNightTimeAcuityBothNotTested.HasValue;

        // Contrast Sensitivity
        public bool ShowContrastSensitivitySection =>
            !string.IsNullOrEmpty(bvsLowContrast) || 
            !string.IsNullOrEmpty(bvsIntermediateContrast) || 
            !string.IsNullOrEmpty(bvsHighContrast);

        // Glare Acuity
        public bool ShowGlareAcuitySection =>
            ShowGlareAcuityRightEye || ShowGlareAcuityLeftEye || ShowGlareAcuityBothEyes;
            
        public bool ShowGlareAcuityRightEye =>
            !string.IsNullOrEmpty(bvsGlareAcuityRightCorrected) || 
            !string.IsNullOrEmpty(bvsGlareAcuityRightNotCorrected) || 
            bvsGlareAcuityRightNotTested.HasValue;
            
        public bool ShowGlareAcuityLeftEye =>
            !string.IsNullOrEmpty(bvsGlareAcuityLeftCorrected) || 
            !string.IsNullOrEmpty(bvsGlareAcuityLeftNotCorrected) || 
            bvsGlareAcuityLeftNotTested.HasValue;
            
        public bool ShowGlareAcuityBothEyes =>
            !string.IsNullOrEmpty(bvsGlareAcuityBothCorrected) || 
            !string.IsNullOrEmpty(bvsGlareAcuityBothNotCorrected) || 
            bvsGlareAcuityBothNotTested.HasValue;

        public bool ShowBasicVisualSkillsComments => !string.IsNullOrEmpty(bvsComments);

        // Visual Fields Section
        public bool ShowVisualFieldsSection =>
            ShowMethodOfTesting || ShowObservations || ShowVisualFieldsRightEye || ShowVisualFieldsLeftEye;
            
        public bool ShowMethodOfTesting => vfMethodOfTesting?.Count > 0;
        public bool ShowObservations => vfObservations?.Count > 0;
        
        public bool ShowVisualFieldsRightEye =>
            !string.IsNullOrEmpty(vfRightEyeSawTarget) || !string.IsNullOrEmpty(vfRightDidNotSeeTarget);
            
        public bool ShowVisualFieldsLeftEye =>
            !string.IsNullOrEmpty(vfLeftEyeSawTarget) || !string.IsNullOrEmpty(vfLeftDidNotSeeTarget);

        // Oculomotor Screening Section
        public bool ShowOculomotorScreeningSection =>
            osEyeAlignment.HasValue || ShowOcularPursuits || ShowOculomotorScreeningComments || 
            ShowPointOfConvergence || ShowConvergenceComments || ShowOculomotorScreeningOptions;
            
        public bool ShowOcularPursuits => 
            (osSmooth.HasValue && osSmooth.Value) || 
            (osJerky.HasValue && osJerky.Value) || 
            (osNystagmus.HasValue && osNystagmus.Value);
            
        public bool ShowOculomotorScreeningComments => !string.IsNullOrEmpty(osComments);
        public bool ShowPointOfConvergence => osPointofConvergence.HasValue;
        public bool ShowConvergenceComments => !string.IsNullOrEmpty(osPointofConvergenceComments);
        
        public bool ShowOculomotorScreeningOptions =>
            osStereopsisDepthPerception.HasValue || osRangeofMotion.HasValue || 
            osLocalizationFixation.HasValue || osLateralPhoria.HasValue || osVerticalPhoria.HasValue;

        // Intermediate Visual Skills Section
        public bool ShowIntermediateVisualSkillsSection =>
            !string.IsNullOrEmpty(ivsEvidenceOfNeglecthemiInattention) || ivsSaccades.HasValue ||
            ShowStructuredTasks || ShowUnstructuredTasks || ShowIntermediateVisualSkillsComments;
            
        public bool ShowStructuredTasks =>
            ivsCancellationsTasks.HasValue || ivsLineBisectionTasks.HasValue || !string.IsNullOrEmpty(ivsOther);
            
        public bool ShowUnstructuredTasks => ivsVisualSearchPattern.HasValue;
        public bool ShowIntermediateVisualSkillsComments => !string.IsNullOrEmpty(ivsComments);

        // High Level Visual Skills Section
        public bool ShowHighLevelVisualSkillsSection =>
            ShowVisualMemorySection || !string.IsNullOrEmpty(hlvsFigureGround) || 
            !string.IsNullOrEmpty(hlvsVisualClosure) || !string.IsNullOrEmpty(hlvsVisuoconstructionalSkills) ||
            !string.IsNullOrEmpty(hlvsVisuospatialAnalysis) || !string.IsNullOrEmpty(hlvsVisualMotorIntegration) ||
            ShowHighLevelVisualSkillsComments;
            
        public bool ShowVisualMemorySection =>
            !string.IsNullOrEmpty(hlvsVisualMemoryImmediate) || 
            !string.IsNullOrEmpty(hlvsVisualMemoryStorage) || 
            !string.IsNullOrEmpty(hlvsVisualMemoryRetrieval);
            
        public bool ShowHighLevelVisualSkillsComments => !string.IsNullOrEmpty(hlvsComments);

        // Vision Assessment Comments Section
        public bool ShowVisionAssessmentCommentsSection => !string.IsNullOrEmpty(visionAssessmentComments);

        #endregion

        public VisionAssessmentDocumentModel()
        {
            visionHistory = new List<OptionListBaseModel>();
            visionComplaints = new List<OptionListBaseModel>();
            vfMethodOfTesting = new List<OptionListBaseModel>();
            vfObservations = new List<OptionListBaseModel>();

        }

    }
}
