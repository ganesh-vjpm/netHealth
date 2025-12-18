
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class CognitiveFunctioningDocumentModel : BaseDocumentModel
    {
        public int? CognitiveFunctioningId { get; set; }
        
        [Display(Name = "Oriented X4")]
        public bool? IsOriented { get; set; }
        
        [Display(Name = "Oriented X4 Comments")]
        public string IsOrientedComments { get; set; }
        
        [Display(Name = "Oriented To")]
        public List<OptionListBaseModel> OrientationMethods { get; set; }
        
        [Display(Name = "Orientation Comments")]
        public string OrientationComments { get; set; }

        [Display(Name = "Attention Skills: WFL")]
        public bool? AttentionSkillsWfl { get; set; }
        
        [Display(Name = "Attention Skills: WFL Comments")]
        public string AttentionSkillsWflComments { get; set; }
        
        [Display(Name = "Attention Deficits Noted In")]
        public List<OptionListBaseModel> AttentionDeficitAreas { get; set; }
        
        [Display(Name = "Attention Skills Comments")]
        public string AttentionDeficitComments { get; set; }

        [Display(Name = "Evidence Of Neglect")]
        public bool? HasEvidenceOfNeglect { get; set; }
        
        [Display(Name = "Evidence Of Neglect Comments")]
        public string EvidenceOfNeglectComments { get; set; }
        
        [Display(Name = "Evidence Of One-Sided Neglect Comments")]
        public string EvidenceOfOneSidedNeglectComments { get; set; }

        [Display(Name = "Memory/New Learning Skills: WFL")]
        public bool? MemorySkillsNewLearningWfl { get; set; }
        
        [Display(Name = "Memory/New Learning Skills: WFL Comments")]
        public string MemorySkillsNewLearningWflComments { get; set; }
        
        [Display(Name = "Memory Impairment Evident In")]
        public List<OptionListBaseModel> MemoryImpairmentAreas { get; set; }
        
        [Display(Name = "Memory/New Learning Skills Comments")]
        public string MemoryImpairmentComments { get; set; }
        
        [Display(Name = "Post-Traumatic Amnesia Present")]
        public bool? HasPostTraumaticAmnesia { get; set; }
        
        [Display(Name = "Post-Traumatic Amnesia Comments")]
        public string PostTraumaticAmnesiaComments { get; set; }

        [Display(Name = "Problem Solving/Reasoning Abilities: WFL")]
        public bool? ProblemSolvingReasoningWfl { get; set; }
        
        [Display(Name = "Problem Solving/Reasoning Abilities: WFL Comments")]
        public string ProblemSolvingReasoningWFLComments { get; set; }
        
        [Display(Name = "Impairments in Problem Solving/Reasoning Noted In")]
        public List<OptionListBaseModel> ProblemSolvingReasoningImpairmentAreas { get; set; }
        
        [Display(Name = "Problem Solving/Reasoning Abilities Comments")]
        public string ProblemSolvingReasoningImpairmentComments { get; set; }

        [Display(Name = "Executive Functioning: WFL")]
        public bool? ExecutiveFunctioningWfl { get; set; }
        
        [Display(Name = "Executive Functioning: WFL Comments")]
        public string ExecutiveFunctioningWflComments { get; set; }
        
        [Display(Name = "Observed Challenges in Task Execution")]
        public List<OptionListBaseModel> TaskExecutionChallenges { get; set; }
        
        [Display(Name = "Observed Challenges in Self-Knowledge and Regulation")]
        public List<OptionListBaseModel> SelfKnowledgeRegulationChallenges { get; set; }
        
        [Display(Name = "Executive Functioning Comments")]
        public string ExecutiveFunctioningComments { get; set; }

        [Display(Name = "Cognitive Evaluation Comments")]
        public string CognitiveFunctioningComments { get; set; }

        /// <summary>
        /// Determines if the Acute Cognitive Evaluation section should be displayed
        /// Returns true if any field contains data, false if all fields are empty
        /// </summary>
        public bool ShouldShowAcuteCognitiveEvaluationSection()
        {
            // Check all boolean fields
            if (IsOriented.HasValue ||
                AttentionSkillsWfl.HasValue ||
                HasEvidenceOfNeglect.HasValue ||
                MemorySkillsNewLearningWfl.HasValue ||
                HasPostTraumaticAmnesia.HasValue ||
                ProblemSolvingReasoningWfl.HasValue ||
                ExecutiveFunctioningWfl.HasValue)
            {
                return true;
            }

            // Check all string fields
            if (!string.IsNullOrWhiteSpace(IsOrientedComments) ||
                !string.IsNullOrWhiteSpace(OrientationComments) ||
                !string.IsNullOrWhiteSpace(AttentionSkillsWflComments) ||
                !string.IsNullOrWhiteSpace(AttentionDeficitComments) ||
                !string.IsNullOrWhiteSpace(EvidenceOfNeglectComments) ||
                !string.IsNullOrWhiteSpace(EvidenceOfOneSidedNeglectComments) ||
                !string.IsNullOrWhiteSpace(MemorySkillsNewLearningWflComments) ||
                !string.IsNullOrWhiteSpace(MemoryImpairmentComments) ||
                !string.IsNullOrWhiteSpace(PostTraumaticAmnesiaComments) ||
                !string.IsNullOrWhiteSpace(ProblemSolvingReasoningWFLComments) ||
                !string.IsNullOrWhiteSpace(ProblemSolvingReasoningImpairmentComments) ||
                !string.IsNullOrWhiteSpace(ExecutiveFunctioningWflComments) ||
                !string.IsNullOrWhiteSpace(ExecutiveFunctioningComments) ||
                !string.IsNullOrWhiteSpace(CognitiveFunctioningComments))
            {
                return true;
            }

            // Check all List<OptionListBaseModel> fields
            if (HasOptionListData(OrientationMethods) ||
                HasOptionListData(AttentionDeficitAreas) ||
                HasOptionListData(MemoryImpairmentAreas) ||
                HasOptionListData(ProblemSolvingReasoningImpairmentAreas) ||
                HasOptionListData(TaskExecutionChallenges) ||
                HasOptionListData(SelfKnowledgeRegulationChallenges))
            {
                return true;
            }

            return false;
        }

        /// <summary>
        /// Helper method to check if a List of OptionListBaseModel has any meaningful data
        /// </summary>
        private bool HasOptionListData(List<OptionListBaseModel> optionList)
        {
            return optionList != null && 
                   optionList.Any(option => option != null && !string.IsNullOrWhiteSpace(option.OptionText));
        }

        public CognitiveFunctioningDocumentModel()
        {
            OrientationMethods = new List<OptionListBaseModel>();
            AttentionDeficitAreas = new List<OptionListBaseModel>();
            MemoryImpairmentAreas = new List<OptionListBaseModel>();
            ProblemSolvingReasoningImpairmentAreas = new List<OptionListBaseModel>();
            TaskExecutionChallenges = new List<OptionListBaseModel>();
            SelfKnowledgeRegulationChallenges = new List<OptionListBaseModel>();
        }
    }
}