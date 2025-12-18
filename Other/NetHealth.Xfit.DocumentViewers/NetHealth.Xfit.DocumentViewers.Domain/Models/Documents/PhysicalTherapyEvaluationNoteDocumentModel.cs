using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;




namespace NetHealth.Xfit.DocumentViewers.Domain
{
    /// <summary>
    /// Class used to store Gait Assistive Devices for the document.  Properties reference the CODE table
    /// </summary>
    public class GaitAssistiveDeviceModel
    {
        public int? AssistiveDevice { get; set; }       //Code
        public string Name { get; set; }                // CodeValue

        public GaitAssistiveDeviceModel()
        {
            Name = string.Empty;
        }
    }

    /// <summary>
    /// Class used to store Home Structure Elements for the document.  Properties reference the CODE table
    /// </summary>
    public class HomeStructureElementModel
    {
        public int? HomeStructureElementCode { get; set; }  // Code
        public string Name { get; set; }                // CodeValue
        public int? ElementUsed { get; set; }           // Records Yes/No value from drop down list in Editor
        public int? NumberOfElement { get; set; }       // Only used for Stairs, but needed here for all rows due to using a child table to store data

        public HomeStructureElementModel()
        {
            Name = string.Empty;
        }
    }

    /// <summary>
    /// Class used to store Independence Levels for the document.  Properties reference the CODE table
    /// </summary>
    public class IndependenceLevelModel
    {
        public int? IndependenceLevelCode { get; set; }     //Code
        public string Name { get; set; }                //CodeValue

        public IndependenceLevelModel()
        {
            Name = string.Empty;
        }
    }

   
    public class PhysicalTherapyEvaluationNoteDocumentModel : BaseDocumentModel
    {
        public int? PhysicalTherapyEvaluationNotePatientInstanceID { get; set; }
        
        public int? EvaluationTypeCode { get; set; }
        [Display(Name = "Evaluation Type")]
        public string EvaluationType { get; set; }
        
        public int? LivingArrangementCode { get; set; }
        [Display(Name = "Living Arrangement")]
        public string LivingArrangement { get; set; }
        [Display(Name = "Living Arrangement Notes")]
        public string LivingArrangementNote { get; set; }
        
        public List<HomeStructureElementModel> HomeStructrureElements { get; set; }
        [Display(Name = "Home Structure Elements Notes")]
        public string HomeStructureElementsNote { get; set; }
        
        public List<IndependenceLevelModel> IndependenceLevels { get; set; }
        [Display(Name = "Level of Independence Notes")]
        public string IndependenceLevelNote { get; set; }
        
        public int? SleepingArrangementCode { get; set; }
        [Display(Name = "Sleeping Arrangement")]
        public string SleepingArrangement { get; set; }
        [Display(Name = "Sleeping Arrangement Notes")]
        public string SleepingArrangementNote { get; set; }
        public int? UpperRightExtremityStrengthCode { get; set; }
        [Display(Name = "Strength")]
        public string UpperRightExtremityStrength { get; set; }
        public int? UpperRightExtremityROMCode { get; set; }
        [Display(Name = "ROM")]
        public string UpperRightExtremityROM { get; set; }
        [Display(Name = "Notes")]
        public string UpperRightExtremityNote { get; set; }
        
        public int? LowerRightExtremityStrengthCode { get; set; }
        [Display(Name = "Strength")]
        public string LowerRightExtremityStrength { get; set; }
        public int? LowerRightExtremityROMCode { get; set; }
        [Display(Name = "ROM")]
        public string LowerRightExtremityROM { get; set; }
        [Display(Name = "Notes")]
        public string LowerRightExtremityNote { get; set; }
        
        public int? UpperLeftExtremityStrengthCode { get; set; }
        [Display(Name = "Strength")]
        public string UpperLeftExtremityStrength { get; set; }
        public int? UpperLeftExtremityROMCode { get; set; }
        [Display(Name = "ROM")]
        public string UpperLeftExtremityROM { get; set; }
        [Display(Name = "Notes")]
        public string UpperLeftExtremityNote { get; set; }
        
        public int? LowerLeftExtremityStrengthCode { get; set; }
        [Display(Name = "Strength")]
        public string LowerLeftExtremityStrength { get; set; }
        public int? LowerLeftExtremityROMCode { get; set; }
        [Display(Name = "ROM")]
        public string LowerLeftExtremityROM { get; set; }
        [Display(Name = "Notes")]
        public string LowerLeftExtremityNote { get; set; }
        public int? PostureCode { get; set; }
        [Display(Name = "Posture")]
        public string Posture { get; set; }
        [Display(Name = "Posture Notes")]
        public string PostureNote { get; set; }
        
        public int? TransferSupineToSitCode { get; set; }
        [Display(Name = "Supine to Sit")]
        public string TransferSupineToSit { get; set; }
        public int? TransferSitToStandCode { get; set; }
        [Display(Name = "Sit to Stand")]
        public string TransferSitToStand { get; set; }
        public int? TransferSitToSupineCode { get; set; }
        [Display(Name = "Sit to Supine")]
        public string TransferSitToSupine { get; set; }
        [Display(Name = "Transfer Notes")]
        public string TransferNote { get; set; }
        
        public int? SittingBalanceCode { get; set; }
        [Display(Name = "Sitting Balance")]
        public string SittingBalance { get; set; }
        [Display(Name = "Sitting Balance Notes")]
        public string SittingBalanceNote { get; set; }
        public int? StandingBalanceCode { get; set; }
        [Display(Name = "Standing Balance")]
        public string StandingBalance { get; set; }
        [Display(Name = "Standing Balance Notes")]
        public string StandingBalanceNote { get; set; }
        public int? AmbulatoryBalanceCode { get; set; }
        [Display(Name = "Ambulatory Balance")]
        public string AmbulatoryBalance { get; set; }
        [Display(Name = "Ambulatory Balance Notes")]
        public string AmbulatoryBalanceNote { get; set; }
        public int? WeightBearingCode { get; set; }
        [Display(Name = "Weight Bearing")]
        public string WeightBearing { get; set; }
        [Display(Name = "Weight Bearing Notes")]
        public string WeightBearingNote { get; set; }
        
        public int? GaitCode { get; set; }
        [Display(Name = "Gait")]
        public string Gait { get; set; }
        [Display(Name = "Walking Distance")]
        public string WalkingDistance { get; set; }
        public List<GaitAssistiveDeviceModel> GaitAssistiveDevices { get; set; }
        [Display(Name = "Gait Notes")]
        public string GaitNote { get; set; }
        
        public int? StairClimbingCode { get; set; }
        [Display(Name = "Stair Climbing")]
        public string StairClimbing { get; set; }
        [Display(Name = "# Stairs With Rails")]
        public string StairsWithRails { get; set; }
        [Display(Name = "# Stairs Without Rails")]
        public string StairsWithoutRails { get; set; }
        [Display(Name = "Stair Climbing Notes")]
        public string StairClimbingNote { get; set; }
        public int? FeedingCode { get; set; }
        [Display(Name = "Feeding")]
        public string Feeding { get; set; }
        public int? DressingCode { get; set; }
        [Display(Name = "Dressing")]
        public string Dressing { get; set; }
        public int? BathingCode { get; set; }
        [Display(Name = "Bathing")]
        public string Bathing { get; set; }
        public int? GroomingCode { get; set; }
        [Display(Name = "Grooming")]
        public string Grooming { get; set; }
        public int? ToiletingCode { get; set; }
        [Display(Name = "Toileting")]
        public string Toileting { get; set; }
        public int? AmbulationCode { get; set; }
        [Display(Name = "Ambulation")]
        public string Ambulation { get; set; }
        [Display(Name = "ADL Notes")]
        public string ADLNote { get; set; }
        
        public int? AbleToWorkAttendSchoolCode { get; set; }
        [Display(Name = "Able to Work/Attend School")]
        public string AbleToWorkAttendSchool { get; set; }
        [Display(Name = "Able to Work/Attend School Notes")]
        public string AbleToWorkNote { get; set; }
        
        public int? RehabPotentialCode { get; set; }
        [Display(Name = "Rehab Potential")]
        public string RehabPotential { get; set; }
        [Display(Name = "Rehab Potential Notes")]
        public string RehabPotentialNote { get; set; }

        #region Computed Properties

        [Display(Name = "Home Structure Elements")]
        public string HomeStructureElementsText
        {
            get
            {
                if (HomeStructrureElements?.Count > 0)
                {
                    var elements = new List<string>();
                    foreach (var element in HomeStructrureElements)
                    {
                        var elementText = element.Name + "(";
                        elementText += Formatting.ReturnYesNoValue(element.ElementUsed);
                        if (element.NumberOfElement.HasValue)
                            elementText += ", " + element.NumberOfElement.ToString();
                        elementText += ")";
                        elements.Add(elementText);
                    }
                    return string.Join(", ", elements);
                }
                return string.Empty;
            }
        }

        [Display(Name = "Level of Independence")]
        public string IndependenceLevelsText
        {
            get
            {
                if (IndependenceLevels?.Count > 0)
                {
                    var levels = IndependenceLevels.Select(l => l.Name).Where(n => !string.IsNullOrEmpty(n));
                    return string.Join(", ", levels);
                }
                return string.Empty;
            }
        }

        [Display(Name = "Assistive Device(s)")]
        public string GaitAssistiveDevicesText
        {
            get
            {
                if (GaitAssistiveDevices?.Count > 0)
                {
                    var devices = GaitAssistiveDevices.Select(d => d.Name).Where(n => !string.IsNullOrEmpty(n));
                    return string.Join(", ", devices);
                }
                return string.Empty;
            }
        }

        #endregion

        #region Constructors

        public PhysicalTherapyEvaluationNoteDocumentModel()
        {
            HomeStructrureElements = new List<HomeStructureElementModel>();
            IndependenceLevels = new List<IndependenceLevelModel>();
            GaitAssistiveDevices = new List<GaitAssistiveDeviceModel>();
        }

        #endregion

    }
}