using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class CoordinationTestDocumentModel : BaseDocumentModel
    {
        [Display(Name = "Coordination Test ID")]
        public int? CoordinationTestId { get; set; }

        [Display(Name = "Finger to Nose Pointing - Right - Smooth Movement")]
        public bool? FingerToNosePointingRightSmoothMovement { get; set; }
        [Display(Name = "Finger to Nose Pointing - Right - Dysmetria")]
        public bool? FingerToNosePointingRightDysmetria { get; set; }
        [Display(Name = "Finger to Nose Pointing - Right - Action Tremor")]
        public bool? FingerToNosePointingRightActionTremor { get; set; }
        [Display(Name = "Finger to Nose Pointing - Right - Intention Tremor")]
        public bool? FingerToNosePointingRightIntensionTremor { get; set; }
        [Display(Name = "Finger to Nose Pointing - Left - Smooth Movement")]
        public bool? FingerToNosePointingLeftSmoothMovement { get; set; }
        [Display(Name = "Finger to Nose Pointing - Left - Dysmetria")]
        public bool? FingerToNosePointingLeftDysmetria { get; set; }
        [Display(Name = "Finger to Nose Pointing - Left - Action Tremor")]
        public bool? FingerToNosePointingLeftActionTremor { get; set; }
        [Display(Name = "Finger to Nose Pointing - Left - Intention Tremor")]
        public bool? FingerToNosePointingLeftIntensionTremor { get; set; }
        [Display(Name = "Reach Overhead - Right")]
        public int? ReachOverheadRight { get; set; }
        [Display(Name = "Reach Overhead - Left")]
        public int? ReachOverheadLeft { get; set; }
        [Display(Name = "Rapid Alternating Movement - Right Forearm")]
        public int? RapidAlternatingMovementRightForearm { get; set; }
        [Display(Name = "Rapid Alternating Movement - Left Forearm")]
        public int? RapidAlternatingMovementLeftForearm { get; set; }
        [Display(Name = "Rapid Alternating Movement - Right Index")]
        public int? RapidAlternatingMovementRightIndex { get; set; }
        [Display(Name = "Rapid Alternating Movement - Left Index")]
        public int? RapidAlternatingMovementLeftIndex { get; set; }
        [Display(Name = "Rapid Alternating Movement - Right Toe")]
        public int? RapidAlternatingMovementRightToe { get; set; }
        [Display(Name = "Rapid Alternating Movement - Left Toe")]
        public int? RapidAlternatingMovementLeftToe { get; set; }
        [Display(Name = "Figure 8 Tracing Supine - Right Leg")]
        public int? Figure8TracingSupineRightLeg { get; set; }
        [Display(Name = "Figure 8 Tracing Supine - Left Leg")]
        public int? Figure8TracingSupineLeftLeg { get; set; }
        [Display(Name = "Heel Shin Sliding - Right Leg")]
        public int? HeelShinSlidingRightLeg { get; set; }
        [Display(Name = "Heel Shin Sliding - Left Leg")]
        public int? HeelShinSlidingLeftLeg { get; set; }
        [Display(Name = "Coordination Comments")]
        public string CoordinationComments { get; set; }
        [Display(Name = "Within Functional Limits")]
        public bool? WithinFunctionalLimit { get; set; }
        [Display(Name = "Coordination CPT4 Code Group Assistant")]
        public TreatmentCpt4CodeGroupModel CoordinationCpt4CodeGroupAssistant { get; set; }
        [Display(Name = "Coordination CPT4 Code Group")]
        public TreatmentCpt4CodeGroupModel CoordinationCpt4CodeGroup { get; set; }

        // Computed properties for complex string formatting
        [Display(Name = "Right upper extremity movement")]
        public string FingerToNoseRightText
        {
            get
            {
                var answers = new List<string>();
                if (FingerToNosePointingRightSmoothMovement.HasValue && FingerToNosePointingRightSmoothMovement.Value)
                    answers.Add("smooth movement");
                if (FingerToNosePointingRightDysmetria.HasValue && FingerToNosePointingRightDysmetria.Value)
                    answers.Add("dysmetria");
                if (FingerToNosePointingRightActionTremor.HasValue && FingerToNosePointingRightActionTremor.Value)
                    answers.Add("action tremor");
                if (FingerToNosePointingRightIntensionTremor.HasValue && FingerToNosePointingRightIntensionTremor.Value)
                    answers.Add("intention tremor");
                return FormatCheckboxAnswers("Right upper extremity movement characterized by", answers);
            }
        }

        [Display(Name = "Left upper extremity movement")]
        public string FingerToNoseLeftText
        {
            get
            {
                var answers = new List<string>();
                if (FingerToNosePointingLeftSmoothMovement.HasValue && FingerToNosePointingLeftSmoothMovement.Value)
                    answers.Add("smooth movement");
                if (FingerToNosePointingLeftDysmetria.HasValue && FingerToNosePointingLeftDysmetria.Value)
                    answers.Add("dysmetria");
                if (FingerToNosePointingLeftActionTremor.HasValue && FingerToNosePointingLeftActionTremor.Value)
                    answers.Add("action tremor");
                if (FingerToNosePointingLeftIntensionTremor.HasValue && FingerToNosePointingLeftIntensionTremor.Value)
                    answers.Add("intention tremor");
                return FormatCheckboxAnswers("Left upper extremity movement characterized by", answers);
            }
        }

        [Display(Name = "Right upper extremity reach overhead")]
        public string ReachOverheadRightText
        {
            get
            {
                if (!ReachOverheadRight.HasValue) return string.Empty;
                
                return ReachOverheadRight.Value switch
                {
                    1 => "Right upper extremity movement characterized by ability to move rapidly and stop abruptly.",
                    2 => "Right upper extremity movement characterized by mild rebound.",
                    3 => "Right upper extremity movement characterized by significant rebound.",
                    _ => string.Empty
                };
            }
        }

        [Display(Name = "Left upper extremity reach overhead")]
        public string ReachOverheadLeftText
        {
            get
            {
                if (!ReachOverheadLeft.HasValue) return string.Empty;
                
                return ReachOverheadLeft.Value switch
                {
                    1 => "Left upper extremity movement characterized by ability to move rapidly and stop abruptly.",
                    2 => "Left upper extremity movement characterized by mild rebound.",
                    3 => "Left upper extremity movement characterized by significant rebound.",
                    _ => string.Empty
                };
            }
        }

        [Display(Name = "Right forearm pronation/supination")]
        public string RapidAlternatingRightForearmText
        {
            get
            {
                if (!RapidAlternatingMovementRightForearm.HasValue) return string.Empty;
                
                return RapidAlternatingMovementRightForearm.Value switch
                {
                    1 => "Right forearm pronation/supination characterized by smooth rapid movement.",
                    2 => "Right forearm pronation/supination characterized by mild dysdiadochokinesia.",
                    3 => "Right forearm pronation/supination characterized by significant dysdiadochokinesia.",
                    _ => string.Empty
                };
            }
        }

        [Display(Name = "Left forearm pronation/supination")]
        public string RapidAlternatingLeftForearmText
        {
            get
            {
                if (!RapidAlternatingMovementLeftForearm.HasValue) return string.Empty;
                
                return RapidAlternatingMovementLeftForearm.Value switch
                {
                    1 => "Left forearm pronation/supination characterized by smooth rapid movement.",
                    2 => "Left forearm pronation/supination characterized by mild dysdiadochokinesia.",
                    3 => "Left forearm pronation/supination characterized by significant dysdiadochokinesia.",
                    _ => string.Empty
                };
            }
        }

        [Display(Name = "Right index to thumb movement")]
        public string RapidAlternatingRightIndexText
        {
            get
            {
                if (!RapidAlternatingMovementRightIndex.HasValue) return string.Empty;
                
                return RapidAlternatingMovementRightIndex.Value switch
                {
                    1 => "Right index to thumb movement characterized by smooth rapid movement.",
                    2 => "Right index to thumb movement characterized by mild dysdiadochokinesia.",
                    3 => "Right index to thumb movement characterized by significant dysdiadochokinesia.",
                    _ => string.Empty
                };
            }
        }

        [Display(Name = "Left index to thumb movement")]
        public string RapidAlternatingLeftIndexText
        {
            get
            {
                if (!RapidAlternatingMovementLeftIndex.HasValue) return string.Empty;
                
                return RapidAlternatingMovementLeftIndex.Value switch
                {
                    1 => "Left index to thumb movement characterized by smooth rapid movement.",
                    2 => "Left index to thumb movement characterized by mild dysdiadochokinesia.",
                    3 => "Left index to thumb movement characterized by significant dysdiadochokinesia.",
                    _ => string.Empty
                };
            }
        }

        [Display(Name = "Right toe tapping")]
        public string RapidAlternatingRightToeText
        {
            get
            {
                if (!RapidAlternatingMovementRightToe.HasValue) return string.Empty;
                
                return RapidAlternatingMovementRightToe.Value switch
                {
                    1 => "Right toe tapping characterized by smooth rapid movement.",
                    2 => "Right toe tapping characterized by mild dysdiadochokinesia.",
                    3 => "Right toe tapping characterized by significant dysdiadochokinesia.",
                    _ => string.Empty
                };
            }
        }

        [Display(Name = "Left toe tapping")]
        public string RapidAlternatingLeftToeText
        {
            get
            {
                if (!RapidAlternatingMovementLeftToe.HasValue) return string.Empty;
                
                return RapidAlternatingMovementLeftToe.Value switch
                {
                    1 => "Left toe tapping characterized by smooth rapid movement.",
                    2 => "Left toe tapping characterized by mild dysdiadochokinesia.",
                    3 => "Left toe tapping characterized by significant dysdiadochokinesia.",
                    _ => string.Empty
                };
            }
        }

        [Display(Name = "Right leg Figure 8 tracing")]
        public string Figure8TracingRightLegText
        {
            get
            {
                if (!Figure8TracingSupineRightLeg.HasValue) return string.Empty;
                
                return Figure8TracingSupineRightLeg.Value switch
                {
                    1 => "Right leg movement characterized by smooth movement.",
                    2 => "Right leg movement characterized by slow ataxic movement.",
                    3 => "Right leg movement characterized by inability to perform movement.",
                    _ => string.Empty
                };
            }
        }

        [Display(Name = "Left leg Figure 8 tracing")]
        public string Figure8TracingLeftLegText
        {
            get
            {
                if (!Figure8TracingSupineLeftLeg.HasValue) return string.Empty;
                
                return Figure8TracingSupineLeftLeg.Value switch
                {
                    1 => "Left leg movement characterized by smooth movement.",
                    2 => "Left leg movement characterized by slow ataxic movement.",
                    3 => "Left leg movement characterized by inability to perform movement.",
                    _ => string.Empty
                };
            }
        }

        [Display(Name = "Right leg heel shin sliding")]
        public string HeelShinSlidingRightLegText
        {
            get
            {
                if (!HeelShinSlidingRightLeg.HasValue) return string.Empty;
                
                return HeelShinSlidingRightLeg.Value switch
                {
                    1 => "Right leg movement characterized by smooth straight movement.",
                    2 => "Right leg movement characterized by mild dysmetria.",
                    3 => "Right leg movement characterized by significant dysmetria.",
                    _ => string.Empty
                };
            }
        }

        [Display(Name = "Left leg heel shin sliding")]
        public string HeelShinSlidingLeftLegText
        {
            get
            {
                if (!HeelShinSlidingLeftLeg.HasValue) return string.Empty;
                
                return HeelShinSlidingLeftLeg.Value switch
                {
                    1 => "Left leg movement characterized by smooth straight movement.",
                    2 => "Left leg movement characterized by mild dysmetria.",
                    3 => "Left leg movement characterized by significant dysmetria.",
                    _ => string.Empty
                };
            }
        }

        public CoordinationTestDocumentModel()
        {
            CoordinationComments = string.Empty;
            CoordinationCpt4CodeGroup = new TreatmentCpt4CodeGroupModel();
            CoordinationCpt4CodeGroupAssistant = new TreatmentCpt4CodeGroupModel();
        }

        // Helper method for formatting multiple checkbox answers
        private string FormatCheckboxAnswers(string question, List<string> answers)
        {
            if (answers.Count == 0) return string.Empty;
            
            string result = $"{question} {answers[0]}";

            for (int i = 1; i < answers.Count - 1; i++)
                result += $", {answers[i]}";

            if (answers.Count > 1)
                result += $" and {answers[answers.Count - 1]}";

            return result + ".";
        }
    }
}
