using NetHealth.WoundExpert.ExtensionMethods;
using System;

using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace NetHealth.Xfit.DocumentViewers.Domain
{

    public class VitalSignsDocumentModel : BaseDocumentModel
    {
        public int? VitalSignInstanceID { get; set; }
        public int? PIVerified { get; set; } // This is a non-used property

        [Display(Name = "Blood Pressure (mmHg)")]
        public string BloodPressure { get; set; }

        public string BloodPressureSystolic
        {
            get
            {
                // add checks
                // add xml ignore
                if (!string.IsNullOrWhiteSpace(BloodPressure) && BloodPressure.Contains("/") && BloodPressure.Length >= 3)
                {
                    return BloodPressure.Substring(0, BloodPressure.IndexOf("/"));
                }
                else
                {
                    return string.Empty;
                }
            }
        }
        public string BloodPressureDiastolic
        {
            get
            {
                //xml ignore
                //index check
                if (!string.IsNullOrWhiteSpace(BloodPressure) && BloodPressure.Contains("/") && BloodPressure.Length >= 3)
                {
                    return BloodPressure.Substring(BloodPressure.IndexOf("/") + 1);
                }
                else
                {
                    return string.Empty;
                }
            }
        }

      
        [Display(Name = "Pulse (bpm)")]
        public string VSPulse { get; set; }

      
        [Display(Name = "Respiratory Rate (breaths/min)")]
        public string RespRate { get; set; }

      
        [Display(Name = "Temperature (&deg;F)")]
        public string VSTemperature { get; set; }

      
        [Display(Name = "Capillary Blood Glucose (mg/dl)")]
        public string Glucose { get; set; }
        public int? FPVPCompleted { get; set; } // This is a non-used property

        [Display(Name = "Height/Length (in)")]
        public string Height { get; set; }

        [Display(Name = "Weight (lbs)")]
        public float? Weight { get; set; }

        // Pediatric Vitals
        [Display(Name = "Pediatric Head Circumference (cm)")]
        public float? HeadCircumference { get; set; }
        [Display(Name = "Pediatric Head Circumference Percentile (%)")]
        public float? HeadCircumferencePercentile { get; set; }
        [Display(Name = "Pediatric Weight-for-Length Percentile (%)")]
        public float? WeightForHeightAgePercentile { get; set; }
        [Display(Name = "Pediatric BMI Percentile (%)")]
        public float? BMIForAgePercentile { get; set; }

        public DateTime? TimeTaken { get; set; }

        [Display(Name = "Time Taken")]
        public string TimeTakenString { get { return TimeTaken.ToShortTimeString(); } }

        private double? _BMI;

        public int? UnableToObtain { get; set; }

      
        [Display(Name = "Unable to obtain height and weight")]
        public string UnableToObtainText { get; set; }

        public int? UnableToObtainBP { get; set; }

      
        [Display(Name = "Unable to obtain blood pressure")]
        public string UnableToObtainBPText { get; set; }

        private double? _HeightMetric;
        private double? _WeightMetric;
        private double? _VSTemperatureMetric;

        
        [Display(Name = "Height/Length (cm)")]
        public double? HeightMetric
        {
            get
            {
                if (_HeightMetric.HasValue)
                    return _HeightMetric;
                try
                {
                    float? height = Formatting.ToNullableFloat(this.Height);
                    if (height.HasValue)
                    {
                        double HeightMetric = Convert.ToDouble(height * 2.54);
                        _HeightMetric = Math.Round(HeightMetric, 2);
                        return _HeightMetric;
                    }
                    else
                        return null;
                }
                catch
                {
                    return null;
                }
            }

            set { _HeightMetric = value; }
        }

        
        [Display(Name = "Weight (kgs)")]
        public double? WeightMetric
        {
            get
            {
                if (_WeightMetric.HasValue)
                    return _WeightMetric;
                try
                {
                    float? weight = Formatting.ToNullableFloat(this.Weight);
                    if (weight.HasValue)
                    {
                        double WeightMetric = Convert.ToDouble(weight / 2.2);
                        _WeightMetric = Math.Round(WeightMetric, 2);
                        return _WeightMetric;
                    }
                    else
                        return null;
                }
                catch
                {
                    return null;
                }
            }

            set { _WeightMetric = value; }
        }

        
        [Display(Name = "Temperature (&deg;C)")]
        public double? VSTemperatureMetric
        {
            get
            {
                if (_VSTemperatureMetric.HasValue)
                    return _VSTemperatureMetric;
                try
                {
                    float? fahrenheight = Formatting.ToNullableFloat(this.VSTemperature);
                    if (fahrenheight.HasValue)
                    {
                        double VSTemperatureMetric = Convert.ToDouble((fahrenheight - 32) / 1.8);
                        _VSTemperatureMetric = Math.Round(VSTemperatureMetric, 2);
                        return _VSTemperatureMetric;
                    }
                    else
                        return null;
                }
                catch
                {
                    return null;
                }
            }

            set { _VSTemperatureMetric = value; }
        }
        /// <summary>
        /// Property to caclculate the BMI on the document in one place instead of in multiple places
        /// </summary>
        
        [Display(Name = "Body Mass Index (BMI)")]
        public double? BMI
        {
            get
            {
                if (_BMI.HasValue)
                    return _BMI;
                try
                {
                    float? height = Formatting.ToNullableFloat(this.Height);
                    if (height > 0)
                    {
                        double BMI = Convert.ToDouble((this.Weight * 703) / (height * height));
                        BMI = Math.Round(BMI, 1);
                        return BMI;
                    }
                    else
                    {
                        return null;
                    }
                }
                catch // can fail because height for vitals and instance is a string.
                {
                    return null;
                }
            }
            set { _BMI = value; }

        }

        /// <summary>
        /// Pulse Oximetry (%)
        /// </summary>
        
        [Display(Name = "Pulse Oximetry (%)")]
        public float? PulseOximetry { get; set; }

        
        [Display(Name = "Inhaled Oxygen Concentration (FiO₂)")]
        public float? InhaledOxygenConcentrationFractionInspiredPercent { get; set; }


        [Display(Name = "Inhaled Oxygen Concentration (L/min)")]
        public float? InhaledOxygenConcentrationLitersPerMinute { get; set; }

        // NH-13 Start (National Healing custom)
        public bool UseCentimeters { get; set; }
        public int? HeightSourceCode { get; set; }
        public string HeightSource { get; set; }
        public int? WeightSourceCode { get; set; }
        public string WeightSource { get; set; }
        public int? LeftCTEdemaCode { get; set; }
        public string LeftCTEdema { get; set; }
        public int? RightCTEdemaCode { get; set; }
        public string RightCTEdema { get; set; }
        public float? CalfPointOfMeasurement { get; set; }
        public float? LeftCalfMeasurement { get; set; }
        public float? RightCalfMeasurement { get; set; }
        public float? AnklePointOfMeasurement { get; set; }
        public float? LeftAnkleMeasurement { get; set; }
        public float? RightAnkleMeasurement { get; set; }
        // NH-13 End

        public bool? EncounterForTestOrProcedure { get; set; } //Value should be inverted as the property is opposite of the text

        public bool? HomeCare { get; set; }

        //ReDoc fields
     
        public string StatusWhenVitalsTaken { get; set; }

      
        public string PositionWhenVitalsTaken { get; set; }

        public string OtherPositionWhenVitalsTaken { get; set; }

        //Additional Vitals
        public List<AdditionalVitalSignsModel> AdditionalVitalSigns { get; set; }
        public VitalSignsDocumentModel()
        {
            BloodPressure = string.Empty;
            VSPulse = string.Empty;
            RespRate = string.Empty;
            VSTemperature = string.Empty;
            Glucose = string.Empty;
            Height = string.Empty;
            UnableToObtainText = string.Empty;
            UnableToObtainBPText = string.Empty;

            // NH-13 Start
            UseCentimeters = false;
            HeightSource = string.Empty;
            WeightSource = string.Empty;
            LeftCTEdema = string.Empty;
            RightCTEdema = string.Empty;
            // NH-13 End

            StatusWhenVitalsTaken = string.Empty;
            PositionWhenVitalsTaken = string.Empty;
            AdditionalVitalSigns = new List<AdditionalVitalSignsModel>();
        }
    }
    #region Supporting Classes

    public class AdditionalVitalSignsModel
        {
      
        [Display(Name = "Blood Pressure (mmHg)")]
        public string BloodPressure { get; set; }

      
        [Display(Name = "Pulse (bpm)")]
        public string VSPulse { get; set; }

      
        [Display(Name = "Respiratory Rate (breaths/min)")]
        public string RespRate { get; set; }

      
        public DateTime? TimeTaken { get; set; }

        [Display(Name = "Time Taken")]
        public string TimeTakenString { get { return TimeTaken.ToShortTimeString(); } }

        public int? UnableToObtainBP { get; set; }

        public string UnableToObtainBPText { get; set; }

        
        [Display(Name = "Pulse Oximetry (%)")]
        public float? PulseOximetry { get; set; }

        public string StatusWhenVitalsTaken { get; set; }

        public string PositionWhenVitalsTaken { get; set; }

        public string OtherPositionWhenVitalsTaken { get; set; }

      
        [Display(Name = "Capillary Blood Glucose (mg/dl)")]
        public string Glucose { get; set; }

      
        [Display(Name = "Temperature (&deg;F)")]
        public string VSTemperature { get; set; }

      
        [Display(Name = "Temperature (&deg;C)")]
        public double? VSTemperatureMetric { get; set; }

    }

    #endregion
}
