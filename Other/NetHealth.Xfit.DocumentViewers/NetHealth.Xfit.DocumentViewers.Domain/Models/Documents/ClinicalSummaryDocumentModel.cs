using NetHealth.Xfit.DocumentViewers.Domain.ClinicalSummaryClasses;
using System;
using System.Collections.Generic;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class ClinicalSummaryDocumentModel : BaseDocumentModel
    {
        #region Properties

        public int? ClinicalSummaryDocumentID { get; set; }

        public string ApplicationISOCode { get; set; }

        public string FacilityISOCode { get; set; }

       // public DocumentObjectID ID { get { return new DocumentObjectID() { Root = ApplicationISOCode, Extension = this.DocumentID.Value.ToString() }; } }

        public Title Title { get; set; }

        public ClinicalSummaryDateTime CreateDate { get; set; }

        public From From { get; set; }

        public PatientModel Patient { get; set; }

        public Purpose Purpose { get; set; }

        public Problems Problems { get; set; }

        public Medications Medications { get; set; }

        public Alerts Alerts { get; set; }

        public Results Results { get; set; }

        public List<Actor> Actors { get; set; }

        #endregion

        #region Constructors

        public ClinicalSummaryDocumentModel()
        {
            CreateDate = new ClinicalSummaryDateTime(System.DateTime.Now);
        }

        //public ClinicalSummaryDocument(DocumentProperties properties, string applicationISOCode, FacilityInfo facilityInfo, System.DateTime VisitDate, PatientDocument patientDocument, ProblemListDocument problemListDocument, List<Medication> activeMedications, List<Allergy> allergies, List<PendingOrderTO> testResults)
        //  : this()
        //{
        //    Properties = properties;
        //    ApplicationISOCode = applicationISOCode;
        //    FacilityISOCode = facilityInfo.ISOCode;

        //    //Create Actor for we      
        //    var WoundExpert = new InformationSystem()
        //    {
        //        ID = new ActorObjectID() { Root = applicationISOCode, Extension = "1" },
        //        Name = "WoundExpert",
        //        Source = new InformationSystem() { ID = new ActorObjectID() { Root = applicationISOCode, Extension = "1" } }
        //    };

        //    Patient = new Patient()
        //    {
        //        ID = new ActorObjectID() { Root = ApplicationISOCode, Extension = patientDocument.PatientID.Value.ToString() },
        //        Name = new Name() { Given = patientDocument.FirstName, Family = patientDocument.LastName },
        //        BirthDate = patientDocument.DateOfBirth.HasValue ? new BirthDate(patientDocument.DateOfBirth.Value) : null,
        //        Gender = !patientDocument.Gender.HasValue() ? null : (patientDocument.Gender == "M" ? new Gender(Genders.Male) : new Gender(Genders.Female)),
        //        Addresses = new List<NetHealth.WoundExpert.Documents.ClinicalSummaryClasses.Address>()
        //{
        //  new NetHealth.WoundExpert.Documents.ClinicalSummaryClasses.Address()
        //  {
        //     Line1 = patientDocument.Address.AddressLine1,
        //     Line2 = patientDocument.Address.AddressLine2,
        //     City = patientDocument.Address.City,
        //     State = patientDocument.Address.State,
        //     PostalCode = patientDocument.Address.ZipCode
        //  }
        //},
        //        Comunications = new List<Communication>()
        //{
        //  new Communication()
        //  {
        //    Type = "Telephone",
        //    Value = patientDocument.PhoneNumber.FormattedNumber
        //  }
        //},
        //        IDs = new List<IDNumber>() { new IDNumber() { Value = patientDocument.PatientNumber } },
        //        Source = WoundExpert
        //    };

        //    From = new From()
        //    {
        //        Value = new Organization()
        //        {
        //            ID = new ActorObjectID() { Root = ApplicationISOCode, Extension = facilityInfo.FacilityID.ToString() },
        //            Name = facilityInfo.Alias,
        //            Source = WoundExpert
        //        }
        //    };

        //    Purpose = new Purpose()
        //    {
        //        DateTime = new ExactDateTime(VisitDate),
        //        Description = new CodedDescription() { Text = "Transfer of care", Code = "308292007", System = "SNOMED CT" }
        //    };

        //    Actors = new List<Actor>() { WoundExpert };

        //    Person Physician = null;
        //    if (Properties.Physician.ID.HasValue)
        //    {
        //        Physician = new Person()
        //        {
        //            ID = new ActorObjectID() { Root = ApplicationISOCode, Extension = Properties.Physician.ID.Value.ToString() },
        //            Name = new Name() { Given = properties.Physician.FirstName, Family = properties.Physician.LastName },
        //            Source = WoundExpert
        //        };
        //        Actors.Add(Physician);
        //    }

        //    Problems = new Problems(ApplicationISOCode, problemListDocument, Physician);
        //    Alerts = new Alerts(ApplicationISOCode, allergies, Physician);
        //    Medications = new Medications(ApplicationISOCode, activeMedications, Physician);
        //    Results = new Results(ApplicationISOCode, testResults, Physician);
        //}

        #endregion
    }
}