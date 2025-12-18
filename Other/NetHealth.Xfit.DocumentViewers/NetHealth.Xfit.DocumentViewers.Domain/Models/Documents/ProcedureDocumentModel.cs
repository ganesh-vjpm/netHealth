



namespace NetHealth.Xfit.DocumentViewers.Domain
{
    /// <summary>
    /// This is a parent class for All procedure documents to inherit from.  It contains common elements for all procedures
    /// </summary>
   
    public class ProcedureDocumentModel : EntityDocumentModel
    {
        /// <summary>
        /// Type of Caregiver that performed the Procedure
        /// </summary>
        public int? PerformedByCode { get; set; }
        public string PerformedByText { get; set; }
        /// <summary>
        /// The CareGiver that performed the procedure
        /// </summary>
        public PersonModel PerformedBy { get; set; }

        /// <summary>
        /// Read Only property to return the name of the procedure
        /// </summary>
        public virtual string ProcedureName
        {
            get
            {
                return Properties.Title;
            }
        }

        public ProcedureDocumentModel()
        {
            PerformedByText = string.Empty;
            PerformedBy = new PersonModel();
        }
    }

    public class ProcedureInstrumentModel
    {
        public int? InstrumentCode { get; set; }
        public string Instrument { get; set; }

        public ProcedureInstrumentModel()
        {
            Instrument = string.Empty;
        }
    }

    public class MedicalNecessityItemModel
    {
        public int? MedicalNecessityItemCode { get; set; }
        public string ItemText { get; set; }

        public MedicalNecessityItemModel()
        {
            ItemText = string.Empty;
        }
    }

    public class DressingAdhesiveModel
    {
        public int? AdhesiveCode { get; set; }
        public string Adhesive { get; set; }

        public DressingAdhesiveModel()
        {
            Adhesive = string.Empty;
        }
    }

    public class DrainageItemModel
    {
        public int? DrainageCode { get; set; }
        public string Drainage { get; set; }

        public DrainageItemModel()
        {
            Drainage = string.Empty;
        }
    }
}