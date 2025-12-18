using System;
using System.Collections.Generic;
using System.Linq;
using ProblemVerificationStatus = NetHealth.Xfit.DocumentViewers.Domain.Enums.ProblemVerificationStatus;
using System.ComponentModel.DataAnnotations;



namespace NetHealth.Xfit.DocumentViewers.Domain
{

    /// <summary>
    /// Represents a problem the patient has.
    /// </summary>

    public abstract class ProblemModel
    {
        /// <summary>
        /// Whether the problem is active or not
        /// </summary>
        [Display(Name = "Status")]
        public ProblemStatus Status { get; set; }
        
        /// <summary>
        /// The order of the problem in respect to the other problems the patient has.
        /// </summary>
        [Display(Name = "Sort Order")]
        public int? SortOrder { get; set; }
        
        /// <summary>
        /// Gets or sets the facility ID.
        /// </summary>
        [Display(Name = "Facility ID")]
        public int? FacilityID { get; set; }
        
        /// <summary>
        /// Gets or sets the SyncUserID.
        /// </summary>
        [Display(Name = "Sync User ID")]
        public int? SyncUserID { get; set; }
        
        /// <summary>
        /// Active Date of the Problem.
        /// </summary>
        [Display(Name = "Active Date")]
        public DateTime? ActiveDate { get; set; }
        
        /// <summary>
        /// Inactive Date of the Problem.
        /// </summary>
        [Display(Name = "Inactive Date")]
        public DateTime? InactiveDate { get; set; }
        
        /// <summary>
        /// Resolved Date of the Problem.
        /// </summary>
        [Display(Name = "Resolved Date")]
        public DateTime? ResolvedDate { get; set; }

        /// <summary>
        /// Problem that is an ICD9 Code.
        /// </summary>
        [Display(Name = "ICD-9")]
        public ICD9Model ICD9 { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether to Send Problem to the Superbill.
        /// </summary>
        [Display(Name = "Send to Superbill")]
        public bool SendToSuperbill { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether to Send Problem to the Medical History
        /// </summary>
        [Display(Name = "Send to Medical History")]
        public bool SendToMedicalHistory { get; set; }

        /// <summary>
        /// Text describing the patient's problem
        /// </summary>
        [Display(Name = "Problem Text")]
        public string ProblemText { get; set; }

        /// <summary>
        /// The document date for Medical History Document if that's where the problem came from.
        /// Added for MU Measure 170.31.4(b)(4) - CR 3515
        /// </summary>
        [Display(Name = "Last Modified")]
        public DateTime? LastModified { get; set; }

        [Display(Name = "Encounter Diagnosis")]
        public bool EncounterDiagnosis { get; set; }

        [Display(Name = "Description")]
        public abstract string Description { get; }

        public ProblemVerificationStatus VerificationStatus { get; set; }

        public ProblemModel()
        {
            VerificationStatus = ProblemVerificationStatus.Confirmed;
            Status = ProblemStatus.Active;
            ICD9 = null;
            SendToSuperbill = false;
            EncounterDiagnosis = false;
        }
    }

    public class ICD9ProblemModel : ProblemModel
    {

        public override string Description
        {
            get
            {
                return ICD9.ICD9Code + " - " + ICD9.Description;
            }
        }

   
        public ICD9ProblemModel()
        {
            ICD9 = new ICD9Model();
            SendToSuperbill = false;
            SendToMedicalHistory = false;
        }
    }

    public class CustomProblemModel : ProblemModel
    {
        /// <summary>
        /// The id of the facility admin problem list item.
        /// </summary>
        [Display(Name = "Problem List Facility Item ID")]
        public int? ProblemListFacilityItemID { get; set; }
        
        /// <summary>
        /// Date the Problem was added.
        /// </summary>
        [Display(Name = "Date Added")]
        public DateTime? DateAdded { get; set; }
        
        /// <summary>
        /// Gets or sets the user ID.
        /// </summary>
        [Display(Name = "User ID")]
        public int? UserID { get; set; }


        public override string Description
        {
            get
            {
                return ProblemText;
            }
        }

        public CustomProblemModel()
        {
            ProblemText = string.Empty;
        }

      
    }

    public class SNOMEDProblemModel : ProblemModel
    {
        /// <summary>
        /// Problem that is an SNOMED Code.
        /// </summary>
        [Display(Name = "SNOMED")]
        public SNOMEDModel SNOMED { get; set; }

        public override string Description
        {
            get
            {
                return SNOMED.SNOMEDCode + " - " + SNOMED.Description;
            }
        }

  

        public SNOMEDProblemModel()
        {
            SNOMED = new SNOMEDModel();
        }
    }


    public class ICD10ProblemModel : ProblemModel
    {
        /// <summary>
        /// Problem that is an ICD-10 Code.
        /// </summary>
        [Display(Name = "ICD-10")]
        public ICD10Model ICD10 { get; set; }

        public override string Description
        {
            get
            {
                return ICD10.ICD10Code + " - " + ICD10.Description;
            }
        }

   

        public ICD10ProblemModel()
        {
            ICD10 = new ICD10Model();
            SendToMedicalHistory = false;
        }
    }


   
    public class ProblemListDocumentModel : BaseDocumentModel
    {
        /// <summary>
        /// The id of the ProblemListPatientInstance record.
        /// </summary>
        [Display(Name = "Problem List Patient Instance ID")]
        public int? ProblemListPatientInstanceID { get; set; }
        
        /// <summary>
        /// Decides whether Patient does not have any problems currently known
        /// </summary>    
        [Display(Name = "No Known Problems")]
        public bool? NoKnownProblems { get; set; }
        
        /// <summary>
        /// The Patient's Problems
        /// </summary>
        [Display(Name = "Problems")]
        public List<ProblemModel> Problems { get; set; }

        
        public List<ICD9Model> ActiveICD9s
        {
            get
            {
                List<ICD9Model> icd9s = new List<ICD9Model>();
                foreach (var icd9 in Problems)
                {
                    if (icd9.ICD9 != null && icd9.Status == ProblemStatus.Active)
                    {
                        icd9s.Add(icd9.ICD9);
                    }
                }
                return icd9s;
            }
        }

        
        public List<ICD10Model> ActiveICD10s
        {
            get
            {
                List<ICD10Model> icd10s = new List<ICD10Model>();
                foreach (var icd10 in Problems)
                {
                    var ICD10ProblemModel = icd10 as ICD10ProblemModel;
                    if (ICD10ProblemModel != null && ICD10ProblemModel.Status == ProblemStatus.Active)
                    {
                        icd10s.Add(ICD10ProblemModel.ICD10);
                    }
                }
                return icd10s;
            }
        }

       

        
        public List<ICD9Model> ICD9s
        {
            get
            {
                List<ICD9Model> icd9s = new List<ICD9Model>();
                foreach (var icd9 in Problems)
                {
                    if (icd9.ICD9 != null)
                    {
                        icd9s.Add(icd9.ICD9);
                    }
                }
                return icd9s;
            }
        }

        
        public List<ICD9Model> ICD9CodesForSuperbill
        {
            get
            {
                //var icd9Codes = Problems.Where(icd9 => icd9.SendToSuperbill == true).Select(icd9 => icd9.ICD9).ToList<ICD9>();
                var icd9Codes = new List<ICD9Model>();

                foreach (var problem in Problems)
                {
                    var icd9 = problem as ICD9ProblemModel;

                    if (icd9 != null && icd9.SendToSuperbill)
                    {
                        icd9Codes.Add(icd9.ICD9);
                    }
                }
                return icd9Codes;
            }
        }

        
        public List<object> ICDCodesForSuperbill
        {
            get
            {
                var icdCodes = new List<object>();

                foreach (var problem in Problems)
                {
                    var icd10 = problem as ICD10ProblemModel;
                    if (icd10 != null && icd10.SendToSuperbill)
                    {
                        icdCodes.Add(icd10.ICD10);
                    }
                    var icd9 = problem as ICD9ProblemModel;
                    if (icd9 != null && icd9.SendToSuperbill)
                    {
                        icdCodes.Add(icd9.ICD9);
                    }

                }
                return icdCodes;
            }
        }

        
        public List<object> ICDCodesForMedicalHistory
        {
            get
            {
                var icdCodes = new List<object>();

                foreach (var problem in Problems)
                {
                    var icd10 = problem as ICD10ProblemModel;
                    if (icd10 != null && icd10.SendToMedicalHistory)
                    {
                        icd10.ICD10.ActiveDate = problem.ActiveDate;
                        icdCodes.Add(icd10.ICD10);
                    }
                    var icd9 = problem as ICD9ProblemModel;
                    if (icd9 != null && icd9.SendToMedicalHistory)
                    {
                        icd9.ICD9.ActiveDate = problem.ActiveDate;
                        icdCodes.Add(icd9.ICD9);
                    }

                }
                return icdCodes;
            }
        }

        #region Computed Section Visibility Properties

        /// <summary>
        /// Gets the problem provider setting (ICD, SNOMED, or Custom).
        /// </summary>
        public string ProblemProvider
        {
            get
            {
                return Properties?.Settings?.ContainsKey("ProblemProvider") == true ? 
                       Properties.Settings["ProblemProvider"] : "ICD";
            }
        }

        /// <summary>
        /// Gets active problems filtered by status.
        /// </summary>
        public List<ProblemModel> ActiveProblems
        {
            get
            {
                return Problems?.Where(p => p.Status == ProblemStatus.Active).ToList() ?? new List<ProblemModel>();
            }
        }

        /// <summary>
        /// Gets inactive problems filtered by status.
        /// </summary>
        public List<ProblemModel> InactiveProblems
        {
            get
            {
                return Problems?.Where(p => p.Status == ProblemStatus.Inactive).ToList() ?? new List<ProblemModel>();
            }
        }

        /// <summary>
        /// Gets resolved problems filtered by status.
        /// </summary>
        public List<ProblemModel> ResolvedProblems
        {
            get
            {
                return Problems?.Where(p => p.Status == ProblemStatus.Resolved).ToList() ?? new List<ProblemModel>();
            }
        }

        /// <summary>
        /// Gets active ICD-9 problems when provider is ICD.
        /// </summary>
        public List<ICD9ProblemModel> ActiveICD9Problems
        {
            get
            {
                return ProblemProvider.Equals("ICD", StringComparison.OrdinalIgnoreCase) ? 
                       ActiveProblems.OfType<ICD9ProblemModel>().ToList() : new List<ICD9ProblemModel>();
            }
        }

        /// <summary>
        /// Gets active ICD-10 problems when provider is ICD.
        /// </summary>
        public List<ICD10ProblemModel> ActiveICD10Problems
        {
            get
            {
                return ProblemProvider.Equals("ICD", StringComparison.OrdinalIgnoreCase) ? 
                       ActiveProblems.OfType<ICD10ProblemModel>().ToList() : new List<ICD10ProblemModel>();
            }
        }

        /// <summary>
        /// Gets active SNOMED problems when provider is SNOMED.
        /// </summary>
        public List<SNOMEDProblemModel> ActiveSNOMEDProblems
        {
            get
            {
                return ProblemProvider.Equals("SNOMED", StringComparison.OrdinalIgnoreCase) ? 
                       ActiveProblems.OfType<SNOMEDProblemModel>().ToList() : new List<SNOMEDProblemModel>();
            }
        }

        /// <summary>
        /// Gets active custom problems when provider is Custom.
        /// </summary>
        public List<CustomProblemModel> ActiveCustomProblems
        {
            get
            {
                return !ProblemProvider.Equals("ICD", StringComparison.OrdinalIgnoreCase) && 
                       !ProblemProvider.Equals("SNOMED", StringComparison.OrdinalIgnoreCase) ? 
                       ActiveProblems.OfType<CustomProblemModel>().ToList() : new List<CustomProblemModel>();
            }
        }

        /// <summary>
        /// Gets inactive ICD-9 problems when provider is ICD.
        /// </summary>
        public List<ICD9ProblemModel> InactiveICD9Problems
        {
            get
            {
                return ProblemProvider.Equals("ICD", StringComparison.OrdinalIgnoreCase) ? 
                       InactiveProblems.OfType<ICD9ProblemModel>().ToList() : new List<ICD9ProblemModel>();
            }
        }

        /// <summary>
        /// Gets inactive ICD-10 problems when provider is ICD.
        /// </summary>
        public List<ICD10ProblemModel> InactiveICD10Problems
        {
            get
            {
                return ProblemProvider.Equals("ICD", StringComparison.OrdinalIgnoreCase) ? 
                       InactiveProblems.OfType<ICD10ProblemModel>().ToList() : new List<ICD10ProblemModel>();
            }
        }

        /// <summary>
        /// Gets inactive SNOMED problems when provider is SNOMED.
        /// </summary>
        public List<SNOMEDProblemModel> InactiveSNOMEDProblems
        {
            get
            {
                return ProblemProvider.Equals("SNOMED", StringComparison.OrdinalIgnoreCase) ? 
                       InactiveProblems.OfType<SNOMEDProblemModel>().ToList() : new List<SNOMEDProblemModel>();
            }
        }

        /// <summary>
        /// Gets inactive custom problems when provider is Custom.
        /// </summary>
        public List<CustomProblemModel> InactiveCustomProblems
        {
            get
            {
                return !ProblemProvider.Equals("ICD", StringComparison.OrdinalIgnoreCase) && 
                       !ProblemProvider.Equals("SNOMED", StringComparison.OrdinalIgnoreCase) ? 
                       InactiveProblems.OfType<CustomProblemModel>().ToList() : new List<CustomProblemModel>();
            }
        }

        /// <summary>
        /// Gets resolved ICD-9 problems when provider is ICD.
        /// </summary>
        public List<ICD9ProblemModel> ResolvedICD9Problems
        {
            get
            {
                return ProblemProvider.Equals("ICD", StringComparison.OrdinalIgnoreCase) ? 
                       ResolvedProblems.OfType<ICD9ProblemModel>().ToList() : new List<ICD9ProblemModel>();
            }
        }

        /// <summary>
        /// Gets resolved ICD-10 problems when provider is ICD.
        /// </summary>
        public List<ICD10ProblemModel> ResolvedICD10Problems
        {
            get
            {
                return ProblemProvider.Equals("ICD", StringComparison.OrdinalIgnoreCase) ? 
                       ResolvedProblems.OfType<ICD10ProblemModel>().ToList() : new List<ICD10ProblemModel>();
            }
        }

        /// <summary>
        /// Gets resolved SNOMED problems when provider is SNOMED.
        /// </summary>
        public List<SNOMEDProblemModel> ResolvedSNOMEDProblems
        {
            get
            {
                return ProblemProvider.Equals("SNOMED", StringComparison.OrdinalIgnoreCase) ? 
                       ResolvedProblems.OfType<SNOMEDProblemModel>().ToList() : new List<SNOMEDProblemModel>();
            }
        }

        /// <summary>
        /// Gets resolved custom problems when provider is Custom.
        /// </summary>
        public List<CustomProblemModel> ResolvedCustomProblems
        {
            get
            {
                return !ProblemProvider.Equals("ICD", StringComparison.OrdinalIgnoreCase) && 
                       !ProblemProvider.Equals("SNOMED", StringComparison.OrdinalIgnoreCase) ? 
                       ResolvedProblems.OfType<CustomProblemModel>().ToList() : new List<CustomProblemModel>();
            }
        }

        /// <summary>
        /// Indicates whether the active problems section should be displayed.
        /// </summary>
        public bool HasActiveProblems => ActiveProblems?.Count > 0;

        /// <summary>
        /// Indicates whether the inactive problems section should be displayed.
        /// </summary>
        public bool HasInactiveProblems => InactiveProblems?.Count > 0;

        /// <summary>
        /// Indicates whether the resolved problems section should be displayed.
        /// </summary>
        public bool HasResolvedProblems => ResolvedProblems?.Count > 0;

        /// <summary>
        /// Indicates whether ICD-9 problems should be displayed for active problems.
        /// </summary>
        public bool HasActiveICD9Problems => ActiveICD9Problems?.Count > 0;

        /// <summary>
        /// Indicates whether ICD-10 problems should be displayed for active problems.
        /// </summary>
        public bool HasActiveICD10Problems => ActiveICD10Problems?.Count > 0;

        /// <summary>
        /// Indicates whether SNOMED problems should be displayed for active problems.
        /// </summary>
        public bool HasActiveSNOMEDProblems => ActiveSNOMEDProblems?.Count > 0;

        /// <summary>
        /// Indicates whether custom problems should be displayed for active problems.
        /// </summary>
        public bool HasActiveCustomProblems => ActiveCustomProblems?.Count > 0;

        /// <summary>
        /// Indicates whether ICD-9 problems should be displayed for inactive problems.
        /// </summary>
        public bool HasInactiveICD9Problems => InactiveICD9Problems?.Count > 0;

        /// <summary>
        /// Indicates whether ICD-10 problems should be displayed for inactive problems.
        /// </summary>
        public bool HasInactiveICD10Problems => InactiveICD10Problems?.Count > 0;

        /// <summary>
        /// Indicates whether SNOMED problems should be displayed for inactive problems.
        /// </summary>
        public bool HasInactiveSNOMEDProblems => InactiveSNOMEDProblems?.Count > 0;

        /// <summary>
        /// Indicates whether custom problems should be displayed for inactive problems.
        /// </summary>
        public bool HasInactiveCustomProblems => InactiveCustomProblems?.Count > 0;

        /// <summary>
        /// Indicates whether ICD-9 problems should be displayed for resolved problems.
        /// </summary>
        public bool HasResolvedICD9Problems => ResolvedICD9Problems?.Count > 0;

        /// <summary>
        /// Indicates whether ICD-10 problems should be displayed for resolved problems.
        /// </summary>
        public bool HasResolvedICD10Problems => ResolvedICD10Problems?.Count > 0;

        /// <summary>
        /// Indicates whether SNOMED problems should be displayed for resolved problems.
        /// </summary>
        public bool HasResolvedSNOMEDProblems => ResolvedSNOMEDProblems?.Count > 0;

        /// <summary>
        /// Indicates whether custom problems should be displayed for resolved problems.
        /// </summary>
        public bool HasResolvedCustomProblems => ResolvedCustomProblems?.Count > 0;

        #endregion

        #region Constructors

        public ProblemListDocumentModel()
        {
            NoKnownProblems = false;
            Problems = new List<ProblemModel>();
        }

        #endregion

    }

    public class SNOMEDModel
    {
        [Display(Name = "SNOMED ID")]
        public string SNOMEDID { get; set; }
        
        [Display(Name = "Priority")]
        public int? Priority { get; set; }
        
        [Display(Name = "SNOMED Code")]
        public string SNOMEDCode { get; set; }
        
        [Display(Name = "Description")]
        public string Description { get; set; }

        public SNOMEDModel()
        {
            SNOMEDID = string.Empty;
            SNOMEDCode = string.Empty;
            Description = string.Empty;
        }
    }

    public class ICD10Model : ICDModel
    {
        [Display(Name = "ICD-10 ID")]
        public int? ICD10ID { get; set; }
        
        [Display(Name = "ICD-10 Code")]
        public string ICD10Code { get; set; }
        
        [Display(Name = "Description")]
        public string Description { get; set; }
        
        [Display(Name = "Modifier")]
        public string Modifier { get; set; }
        
        [Display(Name = "Active Date")]
        public DateTime? ActiveDate { get; set; }
        
        [Display(Name = "ICD-10 Code and Modifier")]
        public string ICD10CodeAndModifier
        {
            get
            {
                if (!string.IsNullOrEmpty(Modifier))
                    return ICD10Code + " " + Modifier;
                else
                    return ICD10Code;
            }
        }

        [Display(Name = "Related ICD-9 Code")]
        public string RelatedICD9Code { get; set; }
        
        [Display(Name = "Related ICD-9 Description")]
        public string RelatedICD9Desc { get; set; }
        
        [Display(Name = "Related ICD-9 ID")]
        public string RelatedICD9ID { get; set; }

        public ICD10Model()
        {
            ICD10Code = string.Empty;
            Description = string.Empty;
            Modifier = string.Empty;
            RelatedICD9Code = string.Empty;
            RelatedICD9Desc = string.Empty;
            RelatedICD9ID = string.Empty;
        }
    }

    public enum ProblemStatus
    {
        Inactive = 0,
        Active = 1,
        Resolved = 2
    }
}

