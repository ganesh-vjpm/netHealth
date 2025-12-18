using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class StandardizedTestsDocumentModel : BaseDocumentModel
    {
        #region Properties

        [Display(Name = "Document ID")]
        public int? StandardizedTestsDocumentID { get; set; }
        
        [Display(Name = "Tests")]
        public List<StandardizedTestModel> Tests { get; set; }

        #endregion

        public StandardizedTestsDocumentModel()
        {
            Tests = new List<StandardizedTestModel>();
        }
    }

    public class StandardizedTestModel
    {
        // Instance Ids
        public int? StandardizedTestsDocumentTestsID { get; set; }
        public int? DocumentID { get; set; }

        // Admin Ids
        public int? FacilityTemplateID { get; set; }

        public int? MasterTemplateId { get; set; }
        
        [Display(Name = "Test Name")]
        public string Name { get; set; }
        
        [Display(Name = "Category")]
        public string Category { get; set; }
        
        [Display(Name = "Description")]
        public string Description { get; set; }
        
        [Display(Name = "Interpretation")]
        public string Interpretation { get; set; }
        
        [Display(Name = "Copyright Permission")]
        public string CopyrightPermissionStatement { get; set; }
        
        [Display(Name = "Section")]
        public string SectionName { get; set; }
        
        public bool? NoSubTestsApply { get; set; }
        
        [Display(Name = "Sub Tests")]
        public List<StandardizedTestSubTestModel> SubTests { get; set; }
        
        [Display(Name = "Test Scores")]
        public List<StandardizedTestScoreModel> TestScores { get; set; }
        
        [Display(Name = "Test Skills")]
        public List<StandardizedTestTargetSkillModel> TestSkills { get; set; }

        public StandardizedTestModel()
        {
            SubTests = new List<StandardizedTestSubTestModel>();
            TestScores = new List<StandardizedTestScoreModel>();
            TestSkills = new List<StandardizedTestTargetSkillModel>();
        }
    }

    public class StandardizedTestSubTestModel
    {
        // Instance Ids
        public int? StandardizedTestsDocumentSubTestsID { get; set; }
        public int? StandardizedTestsDocumentTestsID { get; set; }

        // Admin Ids
        public int? FacilityTemplateID { get; set; }

        [Display(Name = "Sub Test Name")]
        public string Name { get; set; }
        
        [Display(Name = "Scores")]
        public List<StandardizedTestScoreModel> Scores { get; set; }
        
        [Display(Name = "Skills")]
        public List<StandardizedTestTargetSkillModel> Skills { get; set; }

        public StandardizedTestSubTestModel()
        {
            Scores = new List<StandardizedTestScoreModel>();
            Skills = new List<StandardizedTestTargetSkillModel>();
        }
    }

    public class StandardizedTestScoreModel
    {
        // Instance Ids
        public int? StandardizedTestsDocumentScoresID { get; set; }
        public int? StandardizedTestsDocumentTestsID { get; set; }
        public int? StandardizedTestsDocumentSubTestsID { get; set; }

        // Admin Ids
        public int? FacilityTemplateID { get; set; }

        [Display(Name = "Score Name")]
        public string Name { get; set; }
        
        [Display(Name = "Score Value")]
        public string Value { get; set; }
    }

    public class StandardizedTestTargetSkillModel
    {
        // Instance Ids
        public int? StandardizedTestsDocumentSkillsID { get; set; }
        public int? StandardizedTestsDocumentTestsID { get; set; }
        public int? StandardizedTestsDocumentSubTestsID { get; set; }

        // Admin Ids
        public int? FacilityTemplateID { get; set; }

        [Display(Name = "Skill Description")]
        public string Description { get; set; }
        
        [Display(Name = "Skill Category")]
        public string Category { get; set; }
    }
}