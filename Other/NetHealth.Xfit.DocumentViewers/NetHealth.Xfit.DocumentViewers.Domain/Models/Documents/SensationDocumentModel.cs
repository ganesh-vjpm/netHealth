
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class SpinalLevelData
    {
        public string Level { get; set; }
        public string LightTouchRight { get; set; }
        public string LightTouchLeft { get; set; }
        public string DeepPressureRight { get; set; }
        public string DeepPressureLeft { get; set; }
        public string PinPrickRight { get; set; }
        public string PinPrickLeft { get; set; }
        public string TemperatureRight { get; set; }
        public string TemperatureLeft { get; set; }
    }
   
    public class SensationDocumentModel : BaseDocumentModel
    {

        [Display(Name = "Sensation ID")]
        public int? SensationId { get; set; }
        
        [Display(Name = "No Report Sensory Alteration")]
        public bool NoReportSensoryAlteration { get; set; }
        
        [Display(Name = "Stocking Distribution")]
        public bool StockingDistribution { get; set; }
        
        [Display(Name = "Stocking Right Lower Extremity")]
        public int? StockingRightLowerExtremity { get; set; }
        
        [Display(Name = "Stocking Left Lower Extremity")]
        public int? StockingLeftLowerExtremity { get; set; }
        
        [Display(Name = "Glove Distribution")]
        public bool GloveDistribution { get; set; }
        
        [Display(Name = "Glove Right Upper Extremity")]
        public int? GloveRightUpperExtremity { get; set; }
        
        [Display(Name = "Glove Left Upper Extremity")]
        public int? GloveLeftUpperExtremity { get; set; }

        [Display(Name = "Complex Regional Pain Syndrome")]
        public bool ComplexRegionalPainSyndrome { get; set; }

        // C2 Spinal Level Properties
        public string SpinalLevelC2LightTouchRight { get; set; }
        public string SpinalLevelC2LightTouchLeft { get; set; }
        public string SpinalLevelC2DeepPressureRight { get; set; }
        public string SpinalLevelC2DeepPressureLeft { get; set; }
        public string SpinalLevelC2PinPrickRight { get; set; }
        public string SpinalLevelC2PinPrickLeft { get; set; }
        public string SpinalLevelC2TemperatureRight { get; set; }
        public string SpinalLevelC2TemperatureLeft { get; set; }

        // C3 Spinal Level Properties
        public string SpinalLevelC3LightTouchRight { get; set; }
        public string SpinalLevelC3LightTouchLeft { get; set; }
        public string SpinalLevelC3DeepPressureRight { get; set; }
        public string SpinalLevelC3DeepPressureLeft { get; set; }
        public string SpinalLevelC3PinPrickRight { get; set; }
        public string SpinalLevelC3PinPrickLeft { get; set; }
        public string SpinalLevelC3TemperatureRight { get; set; }
        public string SpinalLevelC3TemperatureLeft { get; set; }

        // C4 Spinal Level Properties
        public string SpinalLevelC4LightTouchRight { get; set; }
        public string SpinalLevelC4LightTouchLeft { get; set; }
        public string SpinalLevelC4DeepPressureRight { get; set; }
        public string SpinalLevelC4DeepPressureLeft { get; set; }
        public string SpinalLevelC4PinPrickRight { get; set; }
        public string SpinalLevelC4PinPrickLeft { get; set; }
        public string SpinalLevelC4TemperatureRight { get; set; }
        public string SpinalLevelC4TemperatureLeft { get; set; }

        // C5 Spinal Level Properties
        public string SpinalLevelC5LightTouchRight { get; set; }
        public string SpinalLevelC5LightTouchLeft { get; set; }
        public string SpinalLevelC5DeepPressureRight { get; set; }
        public string SpinalLevelC5DeepPressureLeft { get; set; }
        public string SpinalLevelC5PinPrickRight { get; set; }
        public string SpinalLevelC5PinPrickLeft { get; set; }
        public string SpinalLevelC5TemperatureRight { get; set; }
        public string SpinalLevelC5TemperatureLeft { get; set; }

        public string SpinalLevelC6LightTouchRight { get; set; }
        public string SpinalLevelC6LightTouchLeft { get; set; }
        public string SpinalLevelC6DeepPressureRight { get; set; }
        public string SpinalLevelC6DeepPressureLeft { get; set; }
        public string SpinalLevelC6PinPrickRight { get; set; }
        public string SpinalLevelC6PinPrickLeft { get; set; }
        public string SpinalLevelC6TemperatureRight { get; set; }
        public string SpinalLevelC6TemperatureLeft { get; set; }

        public string SpinalLevelC7LightTouchRight { get; set; }
        public string SpinalLevelC7LightTouchLeft { get; set; }
        public string SpinalLevelC7DeepPressureRight { get; set; }
        public string SpinalLevelC7DeepPressureLeft { get; set; }
        public string SpinalLevelC7PinPrickRight { get; set; }
        public string SpinalLevelC7PinPrickLeft { get; set; }
        public string SpinalLevelC7TemperatureRight { get; set; }
        public string SpinalLevelC7TemperatureLeft { get; set; }

        public string SpinalLevelC8LightTouchRight { get; set; }
        public string SpinalLevelC8LightTouchLeft { get; set; }
        public string SpinalLevelC8DeepPressureRight { get; set; }
        public string SpinalLevelC8DeepPressureLeft { get; set; }
        public string SpinalLevelC8PinPrickRight { get; set; }
        public string SpinalLevelC8PinPrickLeft { get; set; }
        public string SpinalLevelC8TemperatureRight { get; set; }
        public string SpinalLevelC8TemperatureLeft { get; set; }

        public string SpinalLevelT1LightTouchRight { get; set; }
        public string SpinalLevelT1LightTouchLeft { get; set; }
        public string SpinalLevelT1DeepPressureRight { get; set; }
        public string SpinalLevelT1DeepPressureLeft { get; set; }
        public string SpinalLevelT1PinPrickRight { get; set; }
        public string SpinalLevelT1PinPrickLeft { get; set; }
        public string SpinalLevelT1TemperatureRight { get; set; }
        public string SpinalLevelT1TemperatureLeft { get; set; }

        public string SpinalLevelT2LightTouchRight { get; set; }
        public string SpinalLevelT2LightTouchLeft { get; set; }
        public string SpinalLevelT2DeepPressureRight { get; set; }
        public string SpinalLevelT2DeepPressureLeft { get; set; }
        public string SpinalLevelT2PinPrickRight { get; set; }
        public string SpinalLevelT2PinPrickLeft { get; set; }
        public string SpinalLevelT2TemperatureRight { get; set; }
        public string SpinalLevelT2TemperatureLeft { get; set; }

        public string SpinalLevelT3LightTouchRight { get; set; }
        public string SpinalLevelT3LightTouchLeft { get; set; }
        public string SpinalLevelT3DeepPressureRight { get; set; }
        public string SpinalLevelT3DeepPressureLeft { get; set; }
        public string SpinalLevelT3PinPrickRight { get; set; }
        public string SpinalLevelT3PinPrickLeft { get; set; }
        public string SpinalLevelT3TemperatureRight { get; set; }
        public string SpinalLevelT3TemperatureLeft { get; set; }

        public string SpinalLevelT4LightTouchRight { get; set; }
        public string SpinalLevelT4LightTouchLeft { get; set; }
        public string SpinalLevelT4DeepPressureRight { get; set; }
        public string SpinalLevelT4DeepPressureLeft { get; set; }
        public string SpinalLevelT4PinPrickRight { get; set; }
        public string SpinalLevelT4PinPrickLeft { get; set; }
        public string SpinalLevelT4TemperatureRight { get; set; }
        public string SpinalLevelT4TemperatureLeft { get; set; }

        public string SpinalLevelT5LightTouchRight { get; set; }
        public string SpinalLevelT5LightTouchLeft { get; set; }
        public string SpinalLevelT5DeepPressureRight { get; set; }
        public string SpinalLevelT5DeepPressureLeft { get; set; }
        public string SpinalLevelT5PinPrickRight { get; set; }
        public string SpinalLevelT5PinPrickLeft { get; set; }
        public string SpinalLevelT5TemperatureRight { get; set; }
        public string SpinalLevelT5TemperatureLeft { get; set; }

        public string SpinalLevelT6LightTouchRight { get; set; }
        public string SpinalLevelT6LightTouchLeft { get; set; }
        public string SpinalLevelT6DeepPressureRight { get; set; }
        public string SpinalLevelT6DeepPressureLeft { get; set; }
        public string SpinalLevelT6PinPrickRight { get; set; }
        public string SpinalLevelT6PinPrickLeft { get; set; }
        public string SpinalLevelT6TemperatureRight { get; set; }
        public string SpinalLevelT6TemperatureLeft { get; set; }

        public string SpinalLevelT7LightTouchRight { get; set; }
        public string SpinalLevelT7LightTouchLeft { get; set; }
        public string SpinalLevelT7DeepPressureRight { get; set; }
        public string SpinalLevelT7DeepPressureLeft { get; set; }
        public string SpinalLevelT7PinPrickRight { get; set; }
        public string SpinalLevelT7PinPrickLeft { get; set; }
        public string SpinalLevelT7TemperatureRight { get; set; }
        public string SpinalLevelT7TemperatureLeft { get; set; }

        public string SpinalLevelT8LightTouchRight { get; set; }
        public string SpinalLevelT8LightTouchLeft { get; set; }
        public string SpinalLevelT8DeepPressureRight { get; set; }
        public string SpinalLevelT8DeepPressureLeft { get; set; }
        public string SpinalLevelT8PinPrickRight { get; set; }
        public string SpinalLevelT8PinPrickLeft { get; set; }
        public string SpinalLevelT8TemperatureRight { get; set; }
        public string SpinalLevelT8TemperatureLeft { get; set; }

        public string SpinalLevelT9LightTouchRight { get; set; }
        public string SpinalLevelT9LightTouchLeft { get; set; }
        public string SpinalLevelT9DeepPressureRight { get; set; }
        public string SpinalLevelT9DeepPressureLeft { get; set; }
        public string SpinalLevelT9PinPrickRight { get; set; }
        public string SpinalLevelT9PinPrickLeft { get; set; }
        public string SpinalLevelT9TemperatureRight { get; set; }
        public string SpinalLevelT9TemperatureLeft { get; set; }

        public string SpinalLevelT10LightTouchRight { get; set; }
        public string SpinalLevelT10LightTouchLeft { get; set; }
        public string SpinalLevelT10DeepPressureRight { get; set; }
        public string SpinalLevelT10DeepPressureLeft { get; set; }
        public string SpinalLevelT10PinPrickRight { get; set; }
        public string SpinalLevelT10PinPrickLeft { get; set; }
        public string SpinalLevelT10TemperatureRight { get; set; }
        public string SpinalLevelT10TemperatureLeft { get; set; }

        public string SpinalLevelT11LightTouchRight { get; set; }
        public string SpinalLevelT11LightTouchLeft { get; set; }
        public string SpinalLevelT11DeepPressureRight { get; set; }
        public string SpinalLevelT11DeepPressureLeft { get; set; }
        public string SpinalLevelT11PinPrickRight { get; set; }
        public string SpinalLevelT11PinPrickLeft { get; set; }
        public string SpinalLevelT11TemperatureRight { get; set; }
        public string SpinalLevelT11TemperatureLeft { get; set; }

        public string SpinalLevelT12LightTouchRight { get; set; }
        public string SpinalLevelT12LightTouchLeft { get; set; }
        public string SpinalLevelT12DeepPressureRight { get; set; }
        public string SpinalLevelT12DeepPressureLeft { get; set; }
        public string SpinalLevelT12PinPrickRight { get; set; }
        public string SpinalLevelT12PinPrickLeft { get; set; }
        public string SpinalLevelT12TemperatureRight { get; set; }
        public string SpinalLevelT12TemperatureLeft { get; set; }

        public string SpinalLevelL1LightTouchRight { get; set; }
        public string SpinalLevelL1LightTouchLeft { get; set; }
        public string SpinalLevelL1DeepPressureRight { get; set; }
        public string SpinalLevelL1DeepPressureLeft { get; set; }
        public string SpinalLevelL1PinPrickRight { get; set; }
        public string SpinalLevelL1PinPrickLeft { get; set; }
        public string SpinalLevelL1TemperatureRight { get; set; }
        public string SpinalLevelL1TemperatureLeft { get; set; }

        public string SpinalLevelL2LightTouchRight { get; set; }
        public string SpinalLevelL2LightTouchLeft { get; set; }
        public string SpinalLevelL2DeepPressureRight { get; set; }
        public string SpinalLevelL2DeepPressureLeft { get; set; }
        public string SpinalLevelL2PinPrickRight { get; set; }
        public string SpinalLevelL2PinPrickLeft { get; set; }
        public string SpinalLevelL2TemperatureRight { get; set; }
        public string SpinalLevelL2TemperatureLeft { get; set; }

        public string SpinalLevelL3LightTouchRight { get; set; }
        public string SpinalLevelL3LightTouchLeft { get; set; }
        public string SpinalLevelL3DeepPressureRight { get; set; }
        public string SpinalLevelL3DeepPressureLeft { get; set; }
        public string SpinalLevelL3PinPrickRight { get; set; }
        public string SpinalLevelL3PinPrickLeft { get; set; }
        public string SpinalLevelL3TemperatureRight { get; set; }
        public string SpinalLevelL3TemperatureLeft { get; set; }

        public string SpinalLevelL4LightTouchRight { get; set; }
        public string SpinalLevelL4LightTouchLeft { get; set; }
        public string SpinalLevelL4DeepPressureRight { get; set; }
        public string SpinalLevelL4DeepPressureLeft { get; set; }
        public string SpinalLevelL4PinPrickRight { get; set; }
        public string SpinalLevelL4PinPrickLeft { get; set; }
        public string SpinalLevelL4TemperatureRight { get; set; }
        public string SpinalLevelL4TemperatureLeft { get; set; }

        public string SpinalLevelL5LightTouchRight { get; set; }
        public string SpinalLevelL5LightTouchLeft { get; set; }
        public string SpinalLevelL5DeepPressureRight { get; set; }
        public string SpinalLevelL5DeepPressureLeft { get; set; }
        public string SpinalLevelL5PinPrickRight { get; set; }
        public string SpinalLevelL5PinPrickLeft { get; set; }
        public string SpinalLevelL5TemperatureRight { get; set; }
        public string SpinalLevelL5TemperatureLeft { get; set; }

        public string SpinalLevelS1LightTouchRight { get; set; }
        public string SpinalLevelS1LightTouchLeft { get; set; }
        public string SpinalLevelS1DeepPressureRight { get; set; }
        public string SpinalLevelS1DeepPressureLeft { get; set; }
        public string SpinalLevelS1PinPrickRight { get; set; }
        public string SpinalLevelS1PinPrickLeft { get; set; }
        public string SpinalLevelS1TemperatureRight { get; set; }
        public string SpinalLevelS1TemperatureLeft { get; set; }

        public string SpinalLevelS2LightTouchRight { get; set; }
        public string SpinalLevelS2LightTouchLeft { get; set; }
        public string SpinalLevelS2DeepPressureRight { get; set; }
        public string SpinalLevelS2DeepPressureLeft { get; set; }
        public string SpinalLevelS2PinPrickRight { get; set; }
        public string SpinalLevelS2PinPrickLeft { get; set; }
        public string SpinalLevelS2TemperatureRight { get; set; }
        public string SpinalLevelS2TemperatureLeft { get; set; }

        [Display(Name = "Stereognosis Right Hand")]
        public int? StereognosisRightHand { get; set; }
        
        [Display(Name = "Right Hand")]
        public string StereognosisRightHandText { get; set; }
        
        [Display(Name = "Stereognosis Left Hand")]
        public int? StereognosisLeftHand { get; set; }
        
        [Display(Name = "Left Hand")]
        public string StereognosisLeftHandText { get; set; }

        [Display(Name = "Joint Position Right Upper Extremity")]
        public int? JointPositionRightUpperExtremity { get; set; }
        
        [Display(Name = "Right Upper Extremity")]
        public string JointPositionRightUpperExtremityText { get; set; }
        
        [Display(Name = "Joint Position Left Upper Extremity")]
        public int? JointPositionLeftUpperExtremity { get; set; }
        
        [Display(Name = "Left Upper Extremity")]
        public string JointPositionLeftUpperExtremityText { get; set; }
        
        [Display(Name = "Joint Position Right Lower Extremity")]
        public int? JointPositionRightLowerExtremity { get; set; }
        
        [Display(Name = "Right Lower Extremity")]
        public string JointPositionRightLowerExtremityText { get; set; }
        
        [Display(Name = "Joint Position Left Lower Extremity")]
        public int? JointPositionLeftLowerExtremity { get; set; }
        
        [Display(Name = "Left Lower Extremity")]
        public string JointPositionLeftLowerExtremityText { get; set; }

        [Display(Name = "Kinesthesia Right Upper Extremity")]
        public int? KinesthesiaRightUpperExtremity { get; set; }
        
        [Display(Name = "Right Upper Extremity")]
        public string KinesthesiaRightUpperExtremityText { get; set; }
        
        [Display(Name = "Kinesthesia Left Upper Extremity")]
        public int? KinesthesiaLeftUpperExtremity { get; set; }
        
        [Display(Name = "Left Upper Extremity")]
        public string KinesthesiaLeftUpperExtremityText { get; set; }

        [Display(Name = "Sensory Comments")]
        public string SensoryComments { get; set; }

        public SensationDocumentModel()
        {
        }

        /// <summary>
        /// Converts spinal level abbreviations to full text
        /// </summary>
        public string ConvertSpinalLevel(string value)
        {
            var retVal = "";

            if (!string.IsNullOrWhiteSpace(value))
            {
                switch (value.ToUpper())
                {
                    case "I":
                        retVal = "Intact";
                        break;
                    case "D":
                        retVal = "Diminished";
                        break;
                    case "A":
                        retVal = "Absent";
                        break;
                }
            }

            return retVal;
        }

        /// <summary>
        /// Formats spinal level values for display with proper alignment logic
        /// </summary>
        public string FormatSpinalLevelValue(string rightValue, string leftValue)
        {
            var rightConverted = ConvertSpinalLevel(rightValue);
            var leftConverted = ConvertSpinalLevel(leftValue);

            if (!string.IsNullOrWhiteSpace(rightConverted) && !string.IsNullOrWhiteSpace(leftConverted))
            {
                return $"{rightConverted} / {leftConverted}";
            }
            else if (!string.IsNullOrWhiteSpace(rightConverted))
            {
                return rightConverted;
            }
            else if (!string.IsNullOrWhiteSpace(leftConverted))
            {
                return leftConverted;
            }

            return "";
        }

        /// <summary>
        /// Determines if the sensation description section should be shown
        /// </summary>
        public bool ShouldShowSensationDescription()
        {
            return !string.IsNullOrWhiteSpace(GetSensationDescriptionText());
        }

        /// <summary>
        /// Determines if the entire spinal level testing section should be shown
        /// </summary>
        public bool ShouldShowSpinalLevelTesting()
        {
            return ShouldShowLightTouchColumn() || ShouldShowDeepPressureColumn() || 
                   ShouldShowPinPrickColumn() || ShouldShowTemperatureColumn();
        }

        /// <summary>
        /// Determines if a specific spinal level row should be shown
        /// </summary>
        public bool ShouldShowSpinalLevelRow(string level)
        {
            return level switch
            {
                "C2" => HasValue(SpinalLevelC2LightTouchRight) || HasValue(SpinalLevelC2LightTouchLeft) ||
                        HasValue(SpinalLevelC2DeepPressureRight) || HasValue(SpinalLevelC2DeepPressureLeft) ||
                        HasValue(SpinalLevelC2PinPrickRight) || HasValue(SpinalLevelC2PinPrickLeft) ||
                        HasValue(SpinalLevelC2TemperatureRight) || HasValue(SpinalLevelC2TemperatureLeft),
                "C3" => HasValue(SpinalLevelC3LightTouchRight) || HasValue(SpinalLevelC3LightTouchLeft) ||
                        HasValue(SpinalLevelC3DeepPressureRight) || HasValue(SpinalLevelC3DeepPressureLeft) ||
                        HasValue(SpinalLevelC3PinPrickRight) || HasValue(SpinalLevelC3PinPrickLeft) ||
                        HasValue(SpinalLevelC3TemperatureRight) || HasValue(SpinalLevelC3TemperatureLeft),
                "C4" => HasValue(SpinalLevelC4LightTouchRight) || HasValue(SpinalLevelC4LightTouchLeft) ||
                        HasValue(SpinalLevelC4DeepPressureRight) || HasValue(SpinalLevelC4DeepPressureLeft) ||
                        HasValue(SpinalLevelC4PinPrickRight) || HasValue(SpinalLevelC4PinPrickLeft) ||
                        HasValue(SpinalLevelC4TemperatureRight) || HasValue(SpinalLevelC4TemperatureLeft),
                "C5" => HasValue(SpinalLevelC5LightTouchRight) || HasValue(SpinalLevelC5LightTouchLeft) ||
                        HasValue(SpinalLevelC5DeepPressureRight) || HasValue(SpinalLevelC5DeepPressureLeft) ||
                        HasValue(SpinalLevelC5PinPrickRight) || HasValue(SpinalLevelC5PinPrickLeft) ||
                        HasValue(SpinalLevelC5TemperatureRight) || HasValue(SpinalLevelC5TemperatureLeft),
                "C6" => HasValue(SpinalLevelC6LightTouchRight) || HasValue(SpinalLevelC6LightTouchLeft) ||
                        HasValue(SpinalLevelC6DeepPressureRight) || HasValue(SpinalLevelC6DeepPressureLeft) ||
                        HasValue(SpinalLevelC6PinPrickRight) || HasValue(SpinalLevelC6PinPrickLeft) ||
                        HasValue(SpinalLevelC6TemperatureRight) || HasValue(SpinalLevelC6TemperatureLeft),
                "C7" => HasValue(SpinalLevelC7LightTouchRight) || HasValue(SpinalLevelC7LightTouchLeft) ||
                        HasValue(SpinalLevelC7DeepPressureRight) || HasValue(SpinalLevelC7DeepPressureLeft) ||
                        HasValue(SpinalLevelC7PinPrickRight) || HasValue(SpinalLevelC7PinPrickLeft) ||
                        HasValue(SpinalLevelC7TemperatureRight) || HasValue(SpinalLevelC7TemperatureLeft),
                "C8" => HasValue(SpinalLevelC8LightTouchRight) || HasValue(SpinalLevelC8LightTouchLeft) ||
                        HasValue(SpinalLevelC8DeepPressureRight) || HasValue(SpinalLevelC8DeepPressureLeft) ||
                        HasValue(SpinalLevelC8PinPrickRight) || HasValue(SpinalLevelC8PinPrickLeft) ||
                        HasValue(SpinalLevelC8TemperatureRight) || HasValue(SpinalLevelC8TemperatureLeft),
                "T1" => HasValue(SpinalLevelT1LightTouchRight) || HasValue(SpinalLevelT1LightTouchLeft) ||
                        HasValue(SpinalLevelT1DeepPressureRight) || HasValue(SpinalLevelT1DeepPressureLeft) ||
                        HasValue(SpinalLevelT1PinPrickRight) || HasValue(SpinalLevelT1PinPrickLeft) ||
                        HasValue(SpinalLevelT1TemperatureRight) || HasValue(SpinalLevelT1TemperatureLeft),
                "T2" => HasValue(SpinalLevelT2LightTouchRight) || HasValue(SpinalLevelT2LightTouchLeft) ||
                        HasValue(SpinalLevelT2DeepPressureRight) || HasValue(SpinalLevelT2DeepPressureLeft) ||
                        HasValue(SpinalLevelT2PinPrickRight) || HasValue(SpinalLevelT2PinPrickLeft) ||
                        HasValue(SpinalLevelT2TemperatureRight) || HasValue(SpinalLevelT2TemperatureLeft),
                "T3" => HasValue(SpinalLevelT3LightTouchRight) || HasValue(SpinalLevelT3LightTouchLeft) ||
                        HasValue(SpinalLevelT3DeepPressureRight) || HasValue(SpinalLevelT3DeepPressureLeft) ||
                        HasValue(SpinalLevelT3PinPrickRight) || HasValue(SpinalLevelT3PinPrickLeft) ||
                        HasValue(SpinalLevelT3TemperatureRight) || HasValue(SpinalLevelT3TemperatureLeft),
                "T4" => HasValue(SpinalLevelT4LightTouchRight) || HasValue(SpinalLevelT4LightTouchLeft) ||
                        HasValue(SpinalLevelT4DeepPressureRight) || HasValue(SpinalLevelT4DeepPressureLeft) ||
                        HasValue(SpinalLevelT4PinPrickRight) || HasValue(SpinalLevelT4PinPrickLeft) ||
                        HasValue(SpinalLevelT4TemperatureRight) || HasValue(SpinalLevelT4TemperatureLeft),
                "T5" => HasValue(SpinalLevelT5LightTouchRight) || HasValue(SpinalLevelT5LightTouchLeft) ||
                        HasValue(SpinalLevelT5DeepPressureRight) || HasValue(SpinalLevelT5DeepPressureLeft) ||
                        HasValue(SpinalLevelT5PinPrickRight) || HasValue(SpinalLevelT5PinPrickLeft) ||
                        HasValue(SpinalLevelT5TemperatureRight) || HasValue(SpinalLevelT5TemperatureLeft),
                "T6" => HasValue(SpinalLevelT6LightTouchRight) || HasValue(SpinalLevelT6LightTouchLeft) ||
                        HasValue(SpinalLevelT6DeepPressureRight) || HasValue(SpinalLevelT6DeepPressureLeft) ||
                        HasValue(SpinalLevelT6PinPrickRight) || HasValue(SpinalLevelT6PinPrickLeft) ||
                        HasValue(SpinalLevelT6TemperatureRight) || HasValue(SpinalLevelT6TemperatureLeft),
                "T7" => HasValue(SpinalLevelT7LightTouchRight) || HasValue(SpinalLevelT7LightTouchLeft) ||
                        HasValue(SpinalLevelT7DeepPressureRight) || HasValue(SpinalLevelT7DeepPressureLeft) ||
                        HasValue(SpinalLevelT7PinPrickRight) || HasValue(SpinalLevelT7PinPrickLeft) ||
                        HasValue(SpinalLevelT7TemperatureRight) || HasValue(SpinalLevelT7TemperatureLeft),
                "T8" => HasValue(SpinalLevelT8LightTouchRight) || HasValue(SpinalLevelT8LightTouchLeft) ||
                        HasValue(SpinalLevelT8DeepPressureRight) || HasValue(SpinalLevelT8DeepPressureLeft) ||
                        HasValue(SpinalLevelT8PinPrickRight) || HasValue(SpinalLevelT8PinPrickLeft) ||
                        HasValue(SpinalLevelT8TemperatureRight) || HasValue(SpinalLevelT8TemperatureLeft),
                "T9" => HasValue(SpinalLevelT9LightTouchRight) || HasValue(SpinalLevelT9LightTouchLeft) ||
                        HasValue(SpinalLevelT9DeepPressureRight) || HasValue(SpinalLevelT9DeepPressureLeft) ||
                        HasValue(SpinalLevelT9PinPrickRight) || HasValue(SpinalLevelT9PinPrickLeft) ||
                        HasValue(SpinalLevelT9TemperatureRight) || HasValue(SpinalLevelT9TemperatureLeft),
                "T10" => HasValue(SpinalLevelT10LightTouchRight) || HasValue(SpinalLevelT10LightTouchLeft) ||
                         HasValue(SpinalLevelT10DeepPressureRight) || HasValue(SpinalLevelT10DeepPressureLeft) ||
                         HasValue(SpinalLevelT10PinPrickRight) || HasValue(SpinalLevelT10PinPrickLeft) ||
                         HasValue(SpinalLevelT10TemperatureRight) || HasValue(SpinalLevelT10TemperatureLeft),
                "T11" => HasValue(SpinalLevelT11LightTouchRight) || HasValue(SpinalLevelT11LightTouchLeft) ||
                         HasValue(SpinalLevelT11DeepPressureRight) || HasValue(SpinalLevelT11DeepPressureLeft) ||
                         HasValue(SpinalLevelT11PinPrickRight) || HasValue(SpinalLevelT11PinPrickLeft) ||
                         HasValue(SpinalLevelT11TemperatureRight) || HasValue(SpinalLevelT11TemperatureLeft),
                "T12" => HasValue(SpinalLevelT12LightTouchRight) || HasValue(SpinalLevelT12LightTouchLeft) ||
                         HasValue(SpinalLevelT12DeepPressureRight) || HasValue(SpinalLevelT12DeepPressureLeft) ||
                         HasValue(SpinalLevelT12PinPrickRight) || HasValue(SpinalLevelT12PinPrickLeft) ||
                         HasValue(SpinalLevelT12TemperatureRight) || HasValue(SpinalLevelT12TemperatureLeft),
                "L1" => HasValue(SpinalLevelL1LightTouchRight) || HasValue(SpinalLevelL1LightTouchLeft) ||
                        HasValue(SpinalLevelL1DeepPressureRight) || HasValue(SpinalLevelL1DeepPressureLeft) ||
                        HasValue(SpinalLevelL1PinPrickRight) || HasValue(SpinalLevelL1PinPrickLeft) ||
                        HasValue(SpinalLevelL1TemperatureRight) || HasValue(SpinalLevelL1TemperatureLeft),
                "L2" => HasValue(SpinalLevelL2LightTouchRight) || HasValue(SpinalLevelL2LightTouchLeft) ||
                        HasValue(SpinalLevelL2DeepPressureRight) || HasValue(SpinalLevelL2DeepPressureLeft) ||
                        HasValue(SpinalLevelL2PinPrickRight) || HasValue(SpinalLevelL2PinPrickLeft) ||
                        HasValue(SpinalLevelL2TemperatureRight) || HasValue(SpinalLevelL2TemperatureLeft),
                "L3" => HasValue(SpinalLevelL3LightTouchRight) || HasValue(SpinalLevelL3LightTouchLeft) ||
                        HasValue(SpinalLevelL3DeepPressureRight) || HasValue(SpinalLevelL3DeepPressureLeft) ||
                        HasValue(SpinalLevelL3PinPrickRight) || HasValue(SpinalLevelL3PinPrickLeft) ||
                        HasValue(SpinalLevelL3TemperatureRight) || HasValue(SpinalLevelL3TemperatureLeft),
                "L4" => HasValue(SpinalLevelL4LightTouchRight) || HasValue(SpinalLevelL4LightTouchLeft) ||
                        HasValue(SpinalLevelL4DeepPressureRight) || HasValue(SpinalLevelL4DeepPressureLeft) ||
                        HasValue(SpinalLevelL4PinPrickRight) || HasValue(SpinalLevelL4PinPrickLeft) ||
                        HasValue(SpinalLevelL4TemperatureRight) || HasValue(SpinalLevelL4TemperatureLeft),
                "L5" => HasValue(SpinalLevelL5LightTouchRight) || HasValue(SpinalLevelL5LightTouchLeft) ||
                        HasValue(SpinalLevelL5DeepPressureRight) || HasValue(SpinalLevelL5DeepPressureLeft) ||
                        HasValue(SpinalLevelL5PinPrickRight) || HasValue(SpinalLevelL5PinPrickLeft) ||
                        HasValue(SpinalLevelL5TemperatureRight) || HasValue(SpinalLevelL5TemperatureLeft),
                "S1" => HasValue(SpinalLevelS1LightTouchRight) || HasValue(SpinalLevelS1LightTouchLeft) ||
                        HasValue(SpinalLevelS1DeepPressureRight) || HasValue(SpinalLevelS1DeepPressureLeft) ||
                        HasValue(SpinalLevelS1PinPrickRight) || HasValue(SpinalLevelS1PinPrickLeft) ||
                        HasValue(SpinalLevelS1TemperatureRight) || HasValue(SpinalLevelS1TemperatureLeft),
                "S2" => HasValue(SpinalLevelS2LightTouchRight) || HasValue(SpinalLevelS2LightTouchLeft) ||
                        HasValue(SpinalLevelS2DeepPressureRight) || HasValue(SpinalLevelS2DeepPressureLeft) ||
                        HasValue(SpinalLevelS2PinPrickRight) || HasValue(SpinalLevelS2PinPrickLeft) ||
                        HasValue(SpinalLevelS2TemperatureRight) || HasValue(SpinalLevelS2TemperatureLeft),
                _ => false
            };
        }

        /// <summary>
        /// Determines if the Light Touch column should be shown
        /// </summary>
        public bool ShouldShowLightTouchColumn()
        {
            return HasValue(SpinalLevelC2LightTouchRight) || HasValue(SpinalLevelC2LightTouchLeft) ||
                   HasValue(SpinalLevelC3LightTouchRight) || HasValue(SpinalLevelC3LightTouchLeft) ||
                   HasValue(SpinalLevelC4LightTouchRight) || HasValue(SpinalLevelC4LightTouchLeft) ||
                   HasValue(SpinalLevelC5LightTouchRight) || HasValue(SpinalLevelC5LightTouchLeft) ||
                   HasValue(SpinalLevelC6LightTouchRight) || HasValue(SpinalLevelC6LightTouchLeft) ||
                   HasValue(SpinalLevelC7LightTouchRight) || HasValue(SpinalLevelC7LightTouchLeft) ||
                   HasValue(SpinalLevelC8LightTouchRight) || HasValue(SpinalLevelC8LightTouchLeft) ||
                   HasValue(SpinalLevelT1LightTouchRight) || HasValue(SpinalLevelT1LightTouchLeft) ||
                   HasValue(SpinalLevelT2LightTouchRight) || HasValue(SpinalLevelT2LightTouchLeft) ||
                   HasValue(SpinalLevelT3LightTouchRight) || HasValue(SpinalLevelT3LightTouchLeft) ||
                   HasValue(SpinalLevelT4LightTouchRight) || HasValue(SpinalLevelT4LightTouchLeft) ||
                   HasValue(SpinalLevelT5LightTouchRight) || HasValue(SpinalLevelT5LightTouchLeft) ||
                   HasValue(SpinalLevelT6LightTouchRight) || HasValue(SpinalLevelT6LightTouchLeft) ||
                   HasValue(SpinalLevelT7LightTouchRight) || HasValue(SpinalLevelT7LightTouchLeft) ||
                   HasValue(SpinalLevelT8LightTouchRight) || HasValue(SpinalLevelT8LightTouchLeft) ||
                   HasValue(SpinalLevelT9LightTouchRight) || HasValue(SpinalLevelT9LightTouchLeft) ||
                   HasValue(SpinalLevelT10LightTouchRight) || HasValue(SpinalLevelT10LightTouchLeft) ||
                   HasValue(SpinalLevelT11LightTouchRight) || HasValue(SpinalLevelT11LightTouchLeft) ||
                   HasValue(SpinalLevelT12LightTouchRight) || HasValue(SpinalLevelT12LightTouchLeft) ||
                   HasValue(SpinalLevelL1LightTouchRight) || HasValue(SpinalLevelL1LightTouchLeft) ||
                   HasValue(SpinalLevelL2LightTouchRight) || HasValue(SpinalLevelL2LightTouchLeft) ||
                   HasValue(SpinalLevelL3LightTouchRight) || HasValue(SpinalLevelL3LightTouchLeft) ||
                   HasValue(SpinalLevelL4LightTouchRight) || HasValue(SpinalLevelL4LightTouchLeft) ||
                   HasValue(SpinalLevelL5LightTouchRight) || HasValue(SpinalLevelL5LightTouchLeft) ||
                   HasValue(SpinalLevelS1LightTouchRight) || HasValue(SpinalLevelS1LightTouchLeft) ||
                   HasValue(SpinalLevelS2LightTouchRight) || HasValue(SpinalLevelS2LightTouchLeft);
        }

        /// <summary>
        /// Determines if the Deep Pressure column should be shown
        /// </summary>
        public bool ShouldShowDeepPressureColumn()
        {
            return HasValue(SpinalLevelC2DeepPressureRight) || HasValue(SpinalLevelC2DeepPressureLeft) ||
                   HasValue(SpinalLevelC3DeepPressureRight) || HasValue(SpinalLevelC3DeepPressureLeft) ||
                   HasValue(SpinalLevelC4DeepPressureRight) || HasValue(SpinalLevelC4DeepPressureLeft) ||
                   HasValue(SpinalLevelC5DeepPressureRight) || HasValue(SpinalLevelC5DeepPressureLeft) ||
                   HasValue(SpinalLevelC6DeepPressureRight) || HasValue(SpinalLevelC6DeepPressureLeft) ||
                   HasValue(SpinalLevelC7DeepPressureRight) || HasValue(SpinalLevelC7DeepPressureLeft) ||
                   HasValue(SpinalLevelC8DeepPressureRight) || HasValue(SpinalLevelC8DeepPressureLeft) ||
                   HasValue(SpinalLevelT1DeepPressureRight) || HasValue(SpinalLevelT1DeepPressureLeft) ||
                   HasValue(SpinalLevelT2DeepPressureRight) || HasValue(SpinalLevelT2DeepPressureLeft) ||
                   HasValue(SpinalLevelT3DeepPressureRight) || HasValue(SpinalLevelT3DeepPressureLeft) ||
                   HasValue(SpinalLevelT4DeepPressureRight) || HasValue(SpinalLevelT4DeepPressureLeft) ||
                   HasValue(SpinalLevelT5DeepPressureRight) || HasValue(SpinalLevelT5DeepPressureLeft) ||
                   HasValue(SpinalLevelT6DeepPressureRight) || HasValue(SpinalLevelT6DeepPressureLeft) ||
                   HasValue(SpinalLevelT7DeepPressureRight) || HasValue(SpinalLevelT7DeepPressureLeft) ||
                   HasValue(SpinalLevelT8DeepPressureRight) || HasValue(SpinalLevelT8DeepPressureLeft) ||
                   HasValue(SpinalLevelT9DeepPressureRight) || HasValue(SpinalLevelT9DeepPressureLeft) ||
                   HasValue(SpinalLevelT10DeepPressureRight) || HasValue(SpinalLevelT10DeepPressureLeft) ||
                   HasValue(SpinalLevelT11DeepPressureRight) || HasValue(SpinalLevelT11DeepPressureLeft) ||
                   HasValue(SpinalLevelT12DeepPressureRight) || HasValue(SpinalLevelT12DeepPressureLeft) ||
                   HasValue(SpinalLevelL1DeepPressureRight) || HasValue(SpinalLevelL1DeepPressureLeft) ||
                   HasValue(SpinalLevelL2DeepPressureRight) || HasValue(SpinalLevelL2DeepPressureLeft) ||
                   HasValue(SpinalLevelL3DeepPressureRight) || HasValue(SpinalLevelL3DeepPressureLeft) ||
                   HasValue(SpinalLevelL4DeepPressureRight) || HasValue(SpinalLevelL4DeepPressureLeft) ||
                   HasValue(SpinalLevelL5DeepPressureRight) || HasValue(SpinalLevelL5DeepPressureLeft) ||
                   HasValue(SpinalLevelS1DeepPressureRight) || HasValue(SpinalLevelS1DeepPressureLeft) ||
                   HasValue(SpinalLevelS2DeepPressureRight) || HasValue(SpinalLevelS2DeepPressureLeft);
        }

        /// <summary>
        /// Determines if the Pin Prick column should be shown
        /// </summary>
        public bool ShouldShowPinPrickColumn()
        {
            return HasValue(SpinalLevelC2PinPrickRight) || HasValue(SpinalLevelC2PinPrickLeft) ||
                   HasValue(SpinalLevelC3PinPrickRight) || HasValue(SpinalLevelC3PinPrickLeft) ||
                   HasValue(SpinalLevelC4PinPrickRight) || HasValue(SpinalLevelC4PinPrickLeft) ||
                   HasValue(SpinalLevelC5PinPrickRight) || HasValue(SpinalLevelC5PinPrickLeft) ||
                   HasValue(SpinalLevelC6PinPrickRight) || HasValue(SpinalLevelC6PinPrickLeft) ||
                   HasValue(SpinalLevelC7PinPrickRight) || HasValue(SpinalLevelC7PinPrickLeft) ||
                   HasValue(SpinalLevelC8PinPrickRight) || HasValue(SpinalLevelC8PinPrickLeft) ||
                   HasValue(SpinalLevelT1PinPrickRight) || HasValue(SpinalLevelT1PinPrickLeft) ||
                   HasValue(SpinalLevelT2PinPrickRight) || HasValue(SpinalLevelT2PinPrickLeft) ||
                   HasValue(SpinalLevelT3PinPrickRight) || HasValue(SpinalLevelT3PinPrickLeft) ||
                   HasValue(SpinalLevelT4PinPrickRight) || HasValue(SpinalLevelT4PinPrickLeft) ||
                   HasValue(SpinalLevelT5PinPrickRight) || HasValue(SpinalLevelT5PinPrickLeft) ||
                   HasValue(SpinalLevelT6PinPrickRight) || HasValue(SpinalLevelT6PinPrickLeft) ||
                   HasValue(SpinalLevelT7PinPrickRight) || HasValue(SpinalLevelT7PinPrickLeft) ||
                   HasValue(SpinalLevelT8PinPrickRight) || HasValue(SpinalLevelT8PinPrickLeft) ||
                   HasValue(SpinalLevelT9PinPrickRight) || HasValue(SpinalLevelT9PinPrickLeft) ||
                   HasValue(SpinalLevelT10PinPrickRight) || HasValue(SpinalLevelT10PinPrickLeft) ||
                   HasValue(SpinalLevelT11PinPrickRight) || HasValue(SpinalLevelT11PinPrickLeft) ||
                   HasValue(SpinalLevelT12PinPrickRight) || HasValue(SpinalLevelT12PinPrickLeft) ||
                   HasValue(SpinalLevelL1PinPrickRight) || HasValue(SpinalLevelL1PinPrickLeft) ||
                   HasValue(SpinalLevelL2PinPrickRight) || HasValue(SpinalLevelL2PinPrickLeft) ||
                   HasValue(SpinalLevelL3PinPrickRight) || HasValue(SpinalLevelL3PinPrickLeft) ||
                   HasValue(SpinalLevelL4PinPrickRight) || HasValue(SpinalLevelL4PinPrickLeft) ||
                   HasValue(SpinalLevelL5PinPrickRight) || HasValue(SpinalLevelL5PinPrickLeft) ||
                   HasValue(SpinalLevelS1PinPrickRight) || HasValue(SpinalLevelS1PinPrickLeft) ||
                   HasValue(SpinalLevelS2PinPrickRight) || HasValue(SpinalLevelS2PinPrickLeft);
        }

        /// <summary>
        /// Determines if the Temperature column should be shown
        /// </summary>
        public bool ShouldShowTemperatureColumn()
        {
            return HasValue(SpinalLevelC2TemperatureRight) || HasValue(SpinalLevelC2TemperatureLeft) ||
                   HasValue(SpinalLevelC3TemperatureRight) || HasValue(SpinalLevelC3TemperatureLeft) ||
                   HasValue(SpinalLevelC4TemperatureRight) || HasValue(SpinalLevelC4TemperatureLeft) ||
                   HasValue(SpinalLevelC5TemperatureRight) || HasValue(SpinalLevelC5TemperatureLeft) ||
                   HasValue(SpinalLevelC6TemperatureRight) || HasValue(SpinalLevelC6TemperatureLeft) ||
                   HasValue(SpinalLevelC7TemperatureRight) || HasValue(SpinalLevelC7TemperatureLeft) ||
                   HasValue(SpinalLevelC8TemperatureRight) || HasValue(SpinalLevelC8TemperatureLeft) ||
                   HasValue(SpinalLevelT1TemperatureRight) || HasValue(SpinalLevelT1TemperatureLeft) ||
                   HasValue(SpinalLevelT2TemperatureRight) || HasValue(SpinalLevelT2TemperatureLeft) ||
                   HasValue(SpinalLevelT3TemperatureRight) || HasValue(SpinalLevelT3TemperatureLeft) ||
                   HasValue(SpinalLevelT4TemperatureRight) || HasValue(SpinalLevelT4TemperatureLeft) ||
                   HasValue(SpinalLevelT5TemperatureRight) || HasValue(SpinalLevelT5TemperatureLeft) ||
                   HasValue(SpinalLevelT6TemperatureRight) || HasValue(SpinalLevelT6TemperatureLeft) ||
                   HasValue(SpinalLevelT7TemperatureRight) || HasValue(SpinalLevelT7TemperatureLeft) ||
                   HasValue(SpinalLevelT8TemperatureRight) || HasValue(SpinalLevelT8TemperatureLeft) ||
                   HasValue(SpinalLevelT9TemperatureRight) || HasValue(SpinalLevelT9TemperatureLeft) ||
                   HasValue(SpinalLevelT10TemperatureRight) || HasValue(SpinalLevelT10TemperatureLeft) ||
                   HasValue(SpinalLevelT11TemperatureRight) || HasValue(SpinalLevelT11TemperatureLeft) ||
                   HasValue(SpinalLevelT12TemperatureRight) || HasValue(SpinalLevelT12TemperatureLeft) ||
                   HasValue(SpinalLevelL1TemperatureRight) || HasValue(SpinalLevelL1TemperatureLeft) ||
                   HasValue(SpinalLevelL2TemperatureRight) || HasValue(SpinalLevelL2TemperatureLeft) ||
                   HasValue(SpinalLevelL3TemperatureRight) || HasValue(SpinalLevelL3TemperatureLeft) ||
                   HasValue(SpinalLevelL4TemperatureRight) || HasValue(SpinalLevelL4TemperatureLeft) ||
                   HasValue(SpinalLevelL5TemperatureRight) || HasValue(SpinalLevelL5TemperatureLeft) ||
                   HasValue(SpinalLevelS1TemperatureRight) || HasValue(SpinalLevelS1TemperatureLeft) ||
                   HasValue(SpinalLevelS2TemperatureRight) || HasValue(SpinalLevelS2TemperatureLeft);
        }

        /// <summary>
        /// Determines if the Stereognosis section should be shown
        /// </summary>
        public bool ShouldShowStereognosis()
        {
            return ShouldShowStereognosisRight() || ShouldShowStereognosisLeft();
        }

        /// <summary>
        /// Determines if the right stereognosis test should be shown
        /// </summary>
        public bool ShouldShowStereognosisRight()
        {
            return StereognosisRightHand.HasValue || !string.IsNullOrWhiteSpace(StereognosisRightHandText);
        }

        /// <summary>
        /// Determines if the left stereognosis test should be shown
        /// </summary>
        public bool ShouldShowStereognosisLeft()
        {
            return StereognosisLeftHand.HasValue || !string.IsNullOrWhiteSpace(StereognosisLeftHandText);
        }

        /// <summary>
        /// Determines if the Joint Position section should be shown
        /// </summary>
        public bool ShouldShowJointPosition()
        {
            return ShouldShowJointPositionRightUpperExtremity() || ShouldShowJointPositionLeftUpperExtremity() ||
                   ShouldShowJointPositionRightLowerExtremity() || ShouldShowJointPositionLeftLowerExtremity();
        }

        /// <summary>
        /// Determines if the right upper extremity joint position test should be shown
        /// </summary>
        public bool ShouldShowJointPositionRightUpperExtremity()
        {
            return JointPositionRightUpperExtremity.HasValue || !string.IsNullOrWhiteSpace(JointPositionRightUpperExtremityText);
        }

        /// <summary>
        /// Determines if the left upper extremity joint position test should be shown
        /// </summary>
        public bool ShouldShowJointPositionLeftUpperExtremity()
        {
            return JointPositionLeftUpperExtremity.HasValue || !string.IsNullOrWhiteSpace(JointPositionLeftUpperExtremityText);
        }

        /// <summary>
        /// Determines if the right lower extremity joint position test should be shown
        /// </summary>
        public bool ShouldShowJointPositionRightLowerExtremity()
        {
            return JointPositionRightLowerExtremity.HasValue || !string.IsNullOrWhiteSpace(JointPositionRightLowerExtremityText);
        }

        /// <summary>
        /// Determines if the left lower extremity joint position test should be shown
        /// </summary>
        public bool ShouldShowJointPositionLeftLowerExtremity()
        {
            return JointPositionLeftLowerExtremity.HasValue || !string.IsNullOrWhiteSpace(JointPositionLeftLowerExtremityText);
        }

        /// <summary>
        /// Determines if the Kinesthesia section should be shown
        /// </summary>
        public bool ShouldShowKinesthesia()
        {
            return ShouldShowKinesthesiaRightUpperExtremity() || ShouldShowKinesthesiaLeftUpperExtremity();
        }

        /// <summary>
        /// Determines if the right upper extremity kinesthesia test should be shown
        /// </summary>
        public bool ShouldShowKinesthesiaRightUpperExtremity()
        {
            return KinesthesiaRightUpperExtremity.HasValue || !string.IsNullOrWhiteSpace(KinesthesiaRightUpperExtremityText);
        }

        /// <summary>
        /// Determines if the left upper extremity kinesthesia test should be shown
        /// </summary>
        public bool ShouldShowKinesthesiaLeftUpperExtremity()
        {
            return KinesthesiaLeftUpperExtremity.HasValue || !string.IsNullOrWhiteSpace(KinesthesiaLeftUpperExtremityText);
        }

        /// <summary>
        /// Determines if the additional sensory tests section should be shown
        /// </summary>
        public bool ShouldShowAdditionalSensoryTests()
        {
            return ShouldShowStereognosis() || ShouldShowJointPosition() || ShouldShowKinesthesia();
        }

        /// <summary>
        /// Determines if the sensory comments section should be shown
        /// </summary>
        public bool ShouldShowSensoryComments()
        {
            return !string.IsNullOrWhiteSpace(SensoryComments);
        }

        /// <summary>
        /// Gets all spinal level data for C2-S2
        /// </summary>
        public IEnumerable<SpinalLevelData> GetSpinalLevels()
        {
            return new List<SpinalLevelData>
            {
                new SpinalLevelData { Level = "C2", LightTouchRight = SpinalLevelC2LightTouchRight, LightTouchLeft = SpinalLevelC2LightTouchLeft, DeepPressureRight = SpinalLevelC2DeepPressureRight, DeepPressureLeft = SpinalLevelC2DeepPressureLeft, PinPrickRight = SpinalLevelC2PinPrickRight, PinPrickLeft = SpinalLevelC2PinPrickLeft, TemperatureRight = SpinalLevelC2TemperatureRight, TemperatureLeft = SpinalLevelC2TemperatureLeft },
                new SpinalLevelData { Level = "C3", LightTouchRight = SpinalLevelC3LightTouchRight, LightTouchLeft = SpinalLevelC3LightTouchLeft, DeepPressureRight = SpinalLevelC3DeepPressureRight, DeepPressureLeft = SpinalLevelC3DeepPressureLeft, PinPrickRight = SpinalLevelC3PinPrickRight, PinPrickLeft = SpinalLevelC3PinPrickLeft, TemperatureRight = SpinalLevelC3TemperatureRight, TemperatureLeft = SpinalLevelC3TemperatureLeft },
                new SpinalLevelData { Level = "C4", LightTouchRight = SpinalLevelC4LightTouchRight, LightTouchLeft = SpinalLevelC4LightTouchLeft, DeepPressureRight = SpinalLevelC4DeepPressureRight, DeepPressureLeft = SpinalLevelC4DeepPressureLeft, PinPrickRight = SpinalLevelC4PinPrickRight, PinPrickLeft = SpinalLevelC4PinPrickLeft, TemperatureRight = SpinalLevelC4TemperatureRight, TemperatureLeft = SpinalLevelC4TemperatureLeft },
                new SpinalLevelData { Level = "C5", LightTouchRight = SpinalLevelC5LightTouchRight, LightTouchLeft = SpinalLevelC5LightTouchLeft, DeepPressureRight = SpinalLevelC5DeepPressureRight, DeepPressureLeft = SpinalLevelC5DeepPressureLeft, PinPrickRight = SpinalLevelC5PinPrickRight, PinPrickLeft = SpinalLevelC5PinPrickLeft, TemperatureRight = SpinalLevelC5TemperatureRight, TemperatureLeft = SpinalLevelC5TemperatureLeft },
                new SpinalLevelData { Level = "C6", LightTouchRight = SpinalLevelC6LightTouchRight, LightTouchLeft = SpinalLevelC6LightTouchLeft, DeepPressureRight = SpinalLevelC6DeepPressureRight, DeepPressureLeft = SpinalLevelC6DeepPressureLeft, PinPrickRight = SpinalLevelC6PinPrickRight, PinPrickLeft = SpinalLevelC6PinPrickLeft, TemperatureRight = SpinalLevelC6TemperatureRight, TemperatureLeft = SpinalLevelC6TemperatureLeft },
                new SpinalLevelData { Level = "C7", LightTouchRight = SpinalLevelC7LightTouchRight, LightTouchLeft = SpinalLevelC7LightTouchLeft, DeepPressureRight = SpinalLevelC7DeepPressureRight, DeepPressureLeft = SpinalLevelC7DeepPressureLeft, PinPrickRight = SpinalLevelC7PinPrickRight, PinPrickLeft = SpinalLevelC7PinPrickLeft, TemperatureRight = SpinalLevelC7TemperatureRight, TemperatureLeft = SpinalLevelC7TemperatureLeft },
                new SpinalLevelData { Level = "C8", LightTouchRight = SpinalLevelC8LightTouchRight, LightTouchLeft = SpinalLevelC8LightTouchLeft, DeepPressureRight = SpinalLevelC8DeepPressureRight, DeepPressureLeft = SpinalLevelC8DeepPressureLeft, PinPrickRight = SpinalLevelC8PinPrickRight, PinPrickLeft = SpinalLevelC8PinPrickLeft, TemperatureRight = SpinalLevelC8TemperatureRight, TemperatureLeft = SpinalLevelC8TemperatureLeft },
                new SpinalLevelData { Level = "T1", LightTouchRight = SpinalLevelT1LightTouchRight, LightTouchLeft = SpinalLevelT1LightTouchLeft, DeepPressureRight = SpinalLevelT1DeepPressureRight, DeepPressureLeft = SpinalLevelT1DeepPressureLeft, PinPrickRight = SpinalLevelT1PinPrickRight, PinPrickLeft = SpinalLevelT1PinPrickLeft, TemperatureRight = SpinalLevelT1TemperatureRight, TemperatureLeft = SpinalLevelT1TemperatureLeft },
                new SpinalLevelData { Level = "T2", LightTouchRight = SpinalLevelT2LightTouchRight, LightTouchLeft = SpinalLevelT2LightTouchLeft, DeepPressureRight = SpinalLevelT2DeepPressureRight, DeepPressureLeft = SpinalLevelT2DeepPressureLeft, PinPrickRight = SpinalLevelT2PinPrickRight, PinPrickLeft = SpinalLevelT2PinPrickLeft, TemperatureRight = SpinalLevelT2TemperatureRight, TemperatureLeft = SpinalLevelT2TemperatureLeft },
                new SpinalLevelData { Level = "T3", LightTouchRight = SpinalLevelT3LightTouchRight, LightTouchLeft = SpinalLevelT3LightTouchLeft, DeepPressureRight = SpinalLevelT3DeepPressureRight, DeepPressureLeft = SpinalLevelT3DeepPressureLeft, PinPrickRight = SpinalLevelT3PinPrickRight, PinPrickLeft = SpinalLevelT3PinPrickLeft, TemperatureRight = SpinalLevelT3TemperatureRight, TemperatureLeft = SpinalLevelT3TemperatureLeft },
                new SpinalLevelData { Level = "T4", LightTouchRight = SpinalLevelT4LightTouchRight, LightTouchLeft = SpinalLevelT4LightTouchLeft, DeepPressureRight = SpinalLevelT4DeepPressureRight, DeepPressureLeft = SpinalLevelT4DeepPressureLeft, PinPrickRight = SpinalLevelT4PinPrickRight, PinPrickLeft = SpinalLevelT4PinPrickLeft, TemperatureRight = SpinalLevelT4TemperatureRight, TemperatureLeft = SpinalLevelT4TemperatureLeft },
                new SpinalLevelData { Level = "T5", LightTouchRight = SpinalLevelT5LightTouchRight, LightTouchLeft = SpinalLevelT5LightTouchLeft, DeepPressureRight = SpinalLevelT5DeepPressureRight, DeepPressureLeft = SpinalLevelT5DeepPressureLeft, PinPrickRight = SpinalLevelT5PinPrickRight, PinPrickLeft = SpinalLevelT5PinPrickLeft, TemperatureRight = SpinalLevelT5TemperatureRight, TemperatureLeft = SpinalLevelT5TemperatureLeft },
                new SpinalLevelData { Level = "T6", LightTouchRight = SpinalLevelT6LightTouchRight, LightTouchLeft = SpinalLevelT6LightTouchLeft, DeepPressureRight = SpinalLevelT6DeepPressureRight, DeepPressureLeft = SpinalLevelT6DeepPressureLeft, PinPrickRight = SpinalLevelT6PinPrickRight, PinPrickLeft = SpinalLevelT6PinPrickLeft, TemperatureRight = SpinalLevelT6TemperatureRight, TemperatureLeft = SpinalLevelT6TemperatureLeft },
                new SpinalLevelData { Level = "T7", LightTouchRight = SpinalLevelT7LightTouchRight, LightTouchLeft = SpinalLevelT7LightTouchLeft, DeepPressureRight = SpinalLevelT7DeepPressureRight, DeepPressureLeft = SpinalLevelT7DeepPressureLeft, PinPrickRight = SpinalLevelT7PinPrickRight, PinPrickLeft = SpinalLevelT7PinPrickLeft, TemperatureRight = SpinalLevelT7TemperatureRight, TemperatureLeft = SpinalLevelT7TemperatureLeft },
                new SpinalLevelData { Level = "T8", LightTouchRight = SpinalLevelT8LightTouchRight, LightTouchLeft = SpinalLevelT8LightTouchLeft, DeepPressureRight = SpinalLevelT8DeepPressureRight, DeepPressureLeft = SpinalLevelT8DeepPressureLeft, PinPrickRight = SpinalLevelT8PinPrickRight, PinPrickLeft = SpinalLevelT8PinPrickLeft, TemperatureRight = SpinalLevelT8TemperatureRight, TemperatureLeft = SpinalLevelT8TemperatureLeft },
                new SpinalLevelData { Level = "T9", LightTouchRight = SpinalLevelT9LightTouchRight, LightTouchLeft = SpinalLevelT9LightTouchLeft, DeepPressureRight = SpinalLevelT9DeepPressureRight, DeepPressureLeft = SpinalLevelT9DeepPressureLeft, PinPrickRight = SpinalLevelT9PinPrickRight, PinPrickLeft = SpinalLevelT9PinPrickLeft, TemperatureRight = SpinalLevelT9TemperatureRight, TemperatureLeft = SpinalLevelT9TemperatureLeft },
                new SpinalLevelData { Level = "T10", LightTouchRight = SpinalLevelT10LightTouchRight, LightTouchLeft = SpinalLevelT10LightTouchLeft, DeepPressureRight = SpinalLevelT10DeepPressureRight, DeepPressureLeft = SpinalLevelT10DeepPressureLeft, PinPrickRight = SpinalLevelT10PinPrickRight, PinPrickLeft = SpinalLevelT10PinPrickLeft, TemperatureRight = SpinalLevelT10TemperatureRight, TemperatureLeft = SpinalLevelT10TemperatureLeft },
                new SpinalLevelData { Level = "T11", LightTouchRight = SpinalLevelT11LightTouchRight, LightTouchLeft = SpinalLevelT11LightTouchLeft, DeepPressureRight = SpinalLevelT11DeepPressureRight, DeepPressureLeft = SpinalLevelT11DeepPressureLeft, PinPrickRight = SpinalLevelT11PinPrickRight, PinPrickLeft = SpinalLevelT11PinPrickLeft, TemperatureRight = SpinalLevelT11TemperatureRight, TemperatureLeft = SpinalLevelT11TemperatureLeft },
                new SpinalLevelData { Level = "T12", LightTouchRight = SpinalLevelT12LightTouchRight, LightTouchLeft = SpinalLevelT12LightTouchLeft, DeepPressureRight = SpinalLevelT12DeepPressureRight, DeepPressureLeft = SpinalLevelT12DeepPressureLeft, PinPrickRight = SpinalLevelT12PinPrickRight, PinPrickLeft = SpinalLevelT12PinPrickLeft, TemperatureRight = SpinalLevelT12TemperatureRight, TemperatureLeft = SpinalLevelT12TemperatureLeft },
                new SpinalLevelData { Level = "L1", LightTouchRight = SpinalLevelL1LightTouchRight, LightTouchLeft = SpinalLevelL1LightTouchLeft, DeepPressureRight = SpinalLevelL1DeepPressureRight, DeepPressureLeft = SpinalLevelL1DeepPressureLeft, PinPrickRight = SpinalLevelL1PinPrickRight, PinPrickLeft = SpinalLevelL1PinPrickLeft, TemperatureRight = SpinalLevelL1TemperatureRight, TemperatureLeft = SpinalLevelL1TemperatureLeft },
                new SpinalLevelData { Level = "L2", LightTouchRight = SpinalLevelL2LightTouchRight, LightTouchLeft = SpinalLevelL2LightTouchLeft, DeepPressureRight = SpinalLevelL2DeepPressureRight, DeepPressureLeft = SpinalLevelL2DeepPressureLeft, PinPrickRight = SpinalLevelL2PinPrickRight, PinPrickLeft = SpinalLevelL2PinPrickLeft, TemperatureRight = SpinalLevelL2TemperatureRight, TemperatureLeft = SpinalLevelL2TemperatureLeft },
                new SpinalLevelData { Level = "L3", LightTouchRight = SpinalLevelL3LightTouchRight, LightTouchLeft = SpinalLevelL3LightTouchLeft, DeepPressureRight = SpinalLevelL3DeepPressureRight, DeepPressureLeft = SpinalLevelL3DeepPressureLeft, PinPrickRight = SpinalLevelL3PinPrickRight, PinPrickLeft = SpinalLevelL3PinPrickLeft, TemperatureRight = SpinalLevelL3TemperatureRight, TemperatureLeft = SpinalLevelL3TemperatureLeft },
                new SpinalLevelData { Level = "L4", LightTouchRight = SpinalLevelL4LightTouchRight, LightTouchLeft = SpinalLevelL4LightTouchLeft, DeepPressureRight = SpinalLevelL4DeepPressureRight, DeepPressureLeft = SpinalLevelL4DeepPressureLeft, PinPrickRight = SpinalLevelL4PinPrickRight, PinPrickLeft = SpinalLevelL4PinPrickLeft, TemperatureRight = SpinalLevelL4TemperatureRight, TemperatureLeft = SpinalLevelL4TemperatureLeft },
                new SpinalLevelData { Level = "L5", LightTouchRight = SpinalLevelL5LightTouchRight, LightTouchLeft = SpinalLevelL5LightTouchLeft, DeepPressureRight = SpinalLevelL5DeepPressureRight, DeepPressureLeft = SpinalLevelL5DeepPressureLeft, PinPrickRight = SpinalLevelL5PinPrickRight, PinPrickLeft = SpinalLevelL5PinPrickLeft, TemperatureRight = SpinalLevelL5TemperatureRight, TemperatureLeft = SpinalLevelL5TemperatureLeft },
                new SpinalLevelData { Level = "S1", LightTouchRight = SpinalLevelS1LightTouchRight, LightTouchLeft = SpinalLevelS1LightTouchLeft, DeepPressureRight = SpinalLevelS1DeepPressureRight, DeepPressureLeft = SpinalLevelS1DeepPressureLeft, PinPrickRight = SpinalLevelS1PinPrickRight, PinPrickLeft = SpinalLevelS1PinPrickLeft, TemperatureRight = SpinalLevelS1TemperatureRight, TemperatureLeft = SpinalLevelS1TemperatureLeft },
                new SpinalLevelData { Level = "S2", LightTouchRight = SpinalLevelS2LightTouchRight, LightTouchLeft = SpinalLevelS2LightTouchLeft, DeepPressureRight = SpinalLevelS2DeepPressureRight, DeepPressureLeft = SpinalLevelS2DeepPressureLeft, PinPrickRight = SpinalLevelS2PinPrickRight, PinPrickLeft = SpinalLevelS2PinPrickLeft, TemperatureRight = SpinalLevelS2TemperatureRight, TemperatureLeft = SpinalLevelS2TemperatureLeft }
            };
        }

        /// <summary>
        /// Helper method to check if a string value has meaningful content
        /// </summary>
        private bool HasValue(string value)
        {
            return !string.IsNullOrWhiteSpace(value);
        }

        /// <summary>
        /// Displays formatted spinal level values for a specific test and spinal level
        /// </summary>
        public string DisplaySpinalLevelValue(string rightValue, string leftValue)
        {
            var formattedValue = FormatSpinalLevelValue(rightValue, leftValue);
            return string.IsNullOrWhiteSpace(formattedValue) ? "&nbsp;" : formattedValue;
        }

        /// <summary>
        /// Gets the formatted sensation description text based on the legacy viewer logic
        /// </summary>
        public string GetSensationDescriptionText()
        {
            var sensationLabel = string.Empty;

            if (NoReportSensoryAlteration)
            {
                sensationLabel = "No report of sensory alteration.";
            }
            else if (StockingDistribution || GloveDistribution)
            {
                if (StockingDistribution)
                {
                    if (StockingRightLowerExtremity.HasValue && StockingLeftLowerExtremity.HasValue)
                    {
                        if (StockingRightLowerExtremity.Value == 1 && StockingLeftLowerExtremity.Value == 1)
                            sensationLabel += "Diminished sensation for both lower extremities in stocking distribution.<br />";
                        else if (StockingRightLowerExtremity.Value == 2 && StockingLeftLowerExtremity.Value == 2)
                            sensationLabel += "Absent sensation for both lower extremities in stocking distribution.<br />";
                        else
                        {
                            if (StockingRightLowerExtremity.HasValue)
                                sensationLabel += (StockingRightLowerExtremity.Value == 1 ? "Diminished" : "Absent") + " sensation for right lower extremity in stocking distribution.<br />";
                            if (StockingLeftLowerExtremity.HasValue)
                                sensationLabel += (StockingLeftLowerExtremity.Value == 1 ? "Diminished" : "Absent") + " sensation for left lower extremity in stocking distribution.<br />";
                        }
                    }
                    else
                    {
                        if (StockingRightLowerExtremity.HasValue)
                            sensationLabel += (StockingRightLowerExtremity.Value == 1 ? "Diminished" : "Absent") + " sensation for right lower extremity in stocking distribution.<br />";
                        if (StockingLeftLowerExtremity.HasValue)
                            sensationLabel += (StockingLeftLowerExtremity.Value == 1 ? "Diminished" : "Absent") + " sensation for left lower extremity in stocking distribution.<br />";
                    }
                }

                if (GloveDistribution)
                {
                    if (GloveRightUpperExtremity.HasValue && GloveLeftUpperExtremity.HasValue)
                    {
                        if (GloveRightUpperExtremity.Value == 1 && GloveLeftUpperExtremity.Value == 1)
                            sensationLabel += "Diminished sensation for both upper extremities in glove distribution.<br />";
                        else if (GloveRightUpperExtremity.Value == 2 && GloveLeftUpperExtremity.Value == 2)
                            sensationLabel += "Absent sensation for both upper extremities in glove distribution.<br />";
                        else
                        {
                            if (GloveRightUpperExtremity.HasValue)
                                sensationLabel += (GloveRightUpperExtremity.Value == 1 ? "Diminished" : "Absent") + " sensation for right upper extremity in glove distribution.<br />";
                            if (GloveLeftUpperExtremity.HasValue)
                                sensationLabel += (GloveLeftUpperExtremity.Value == 1 ? "Diminished" : "Absent") + " sensation for left upper extremity in glove distribution.<br />";
                        }
                    }
                    else
                    {
                        if (GloveRightUpperExtremity.HasValue)
                            sensationLabel += (GloveRightUpperExtremity.Value == 1 ? "Diminished" : "Absent") + " sensation for right upper extremity in glove distribution.<br />";
                        if (GloveLeftUpperExtremity.HasValue)
                            sensationLabel += (GloveLeftUpperExtremity.Value == 1 ? "Diminished" : "Absent") + " sensation for left upper extremity in glove distribution.<br />";
                    }
                }
            }

            if (ComplexRegionalPainSyndrome)
                sensationLabel += "Signs and symptoms suggestive of Complex Regional Pain Syndrome.";

            return sensationLabel;
        }
    }
}
