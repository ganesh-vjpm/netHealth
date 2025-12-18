using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class ExtremityFunctionModel
    {
        public bool? AllLeftUpperExtremityFunctionWithinFunctionalLimits { get; set; }
        [Display(Name = "Left Shoulder")]
        public List<ExtremityOptionModel> LeftShoulder { get; set; }
        public List<ExtremityOptionModel> LeftElbow { get; set; }
        public List<ExtremityOptionModel> LeftWrist { get; set; }
        public string LeftGrossGrasp { get; set; }
        [Display(Name = "Left Fine Motor Coordination")]
        public string LeftFineMotorGrasp { get; set; }
        public string LeftFineMotorGraspOther { get; set; }
        public bool? AllRightUpperExtremityFunctionWithinFunctionalLimits { get; set; }
        public List<ExtremityOptionModel> RightShoulder { get; set; }
        public List<ExtremityOptionModel> RightElbow { get; set; }
        public List<ExtremityOptionModel> RightWrist { get; set; }
        public string RightGrossGrasp { get; set; }
        [Display(Name = "Right Fine Motor Coordination")]
        public string RightFineMotorGrasp { get; set; }
        public string RightFineMotorGraspOther { get; set; }
        public string UpperExtremityComments { get; set; }
        public bool? SeeEval { get; set; }
     
        // Lower Extremity Properties
        public bool? AllLeftLowerExtremityFunctionWithinFunctionalLimits { get; set; }
        [Display(Name = "Left Hip")]
        public List<ExtremityOptionModel> LeftHip { get; set; }
        [Display(Name = "Left Knee")]
        public List<ExtremityOptionModel> LeftKnee { get; set; }
        [Display(Name = "Left Ankle")]
        public List<ExtremityOptionModel> LeftAnkle { get; set; }
        [Display(Name = "Left Straight Leg Raise")]
        public bool? LeftStraightLegRaise { get; set; }
        public bool? AllRightLowerExtremityFunctionWithinFunctionalLimits { get; set; }
        [Display(Name = "Right Hip")]
        public List<ExtremityOptionModel> RightHip { get; set; }
        [Display(Name = "Right Knee")]
        public List<ExtremityOptionModel> RightKnee { get; set; }
        [Display(Name = "Right Ankle")]
        public List<ExtremityOptionModel> RightAnkle { get; set; }
        [Display(Name = "Right Straight Leg Raise")]
        public bool? RightStraightLegRaise { get; set; }

        [Display(Name = "Lower Extremity Comments")]
        public string LowerExtremityComments { get; set; }

        //@PT Neuro Lower Extremity properties needs to be added@

        public bool SectionExists
        {
            get
            {
                return !string.IsNullOrEmpty(UpperExtremityComments) || !string.IsNullOrEmpty(LowerExtremityComments) || AllLeftUpperExtremityFunctionWithinFunctionalLimits.HasValue || AllRightUpperExtremityFunctionWithinFunctionalLimits.HasValue || SeeEval.HasValue || LeftShoulder.Any() || LeftElbow.Any() || LeftWrist.Any() || !string.IsNullOrEmpty(LeftGrossGrasp) || !string.IsNullOrEmpty(LeftFineMotorGrasp) || !string.IsNullOrEmpty(LeftFineMotorGraspOther)
                 || RightShoulder.Any() || RightElbow.Any()|| RightWrist.Any() || !string.IsNullOrEmpty(RightGrossGrasp) || !string.IsNullOrEmpty(RightFineMotorGrasp) || !string.IsNullOrEmpty(RightFineMotorGraspOther)
                 || AllLeftLowerExtremityFunctionWithinFunctionalLimits.HasValue || AllRightLowerExtremityFunctionWithinFunctionalLimits.HasValue || LeftHip.Any() || LeftKnee.Any() || LeftAnkle.Any() || LeftStraightLegRaise.HasValue
                 || RightHip.Any() || RightKnee.Any() || RightAnkle.Any() || RightStraightLegRaise.HasValue;
            }
        }

        public ExtremityFunctionModel()
        {
            LeftShoulder = new List<ExtremityOptionModel>();
            LeftElbow = new List<ExtremityOptionModel>();
            LeftWrist = new List<ExtremityOptionModel>();
            RightShoulder = new List<ExtremityOptionModel>();
            RightElbow = new List<ExtremityOptionModel>();
            RightWrist = new List<ExtremityOptionModel>();
            LeftHip = new List<ExtremityOptionModel>();
            LeftKnee = new List<ExtremityOptionModel>();
            LeftAnkle = new List<ExtremityOptionModel>();
            RightHip = new List<ExtremityOptionModel>();
            RightKnee = new List<ExtremityOptionModel>();
            RightAnkle = new List<ExtremityOptionModel>();
        }

    }
}

