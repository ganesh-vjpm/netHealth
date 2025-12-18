
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using NetHealth.Xfit.DocumentViewers.Domain.Models.Documents.Shared;


using System.Text;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class FamilyHistoryDocumentModel : BaseDocumentModel, IInformationObtained
    {
        public int? FamilyHistoryPatientInstanceID { get; set; }

        public List<FamilyHistoryItemModel> Items { get; set; }
        public string InformationObtainedFrom { get; set; }
        public string UnableToObtainDetail { get; set; }
        public bool InformationObtainedFromPatient { get; set; }
        public bool InformationObtainedFromCareGiver { get; set; }
        public bool InformationObtainedFromChart { get; set; }
        public bool UnableToObtainInformation { get; set; }


        public FamilyHistoryDocumentModel()
        {
            Items = new List<FamilyHistoryItemModel>();
            InformationObtainedFrom = string.Empty;
            UnableToObtainDetail = string.Empty;
            InformationObtainedFromPatient = false;
            InformationObtainedFromCareGiver = false;
            InformationObtainedFromChart = false;
            UnableToObtainInformation = false;
        }
    }

    public class FamilyHistoryItemModel
    {
        public int? FamilyHistoryPatientItemID { get; set; }
        public int? FamilyHistoryPatientInstanceID { get; set; }
        public int? FacilityFamilySocialHistoryItemID { get; set; }
        public int? MasterFamilySocialHistoryItemID { get; set; }

        //Condition Name
        public string Name { get; set; }

        public bool Mother { get; set; }
        public bool Father { get; set; }
        public bool MaternalGrandparents { get; set; }
        public bool PaternalGrandparents { get; set; }
        public bool Sibling { get; set; }
        public bool Child { get; set; }
        public bool NoHistory { get; set; }

        public string MotherNotes { get; set; }
        public string FatherNotes { get; set; }
        public string MaternalGrandparentsNotes { get; set; }
        public string PaternalGrandparentsNotes { get; set; }
        public string SiblingNotes { get; set; }
        public string ChildNotes { get; set; }
        public string NoHistoryNotes { get; set; }

        public FamilyHistoryItemModel()
        {
            Name = string.Empty;
            MotherNotes = string.Empty;
            FatherNotes = string.Empty;
            MaternalGrandparentsNotes = string.Empty;
            PaternalGrandparentsNotes = string.Empty;
            SiblingNotes = string.Empty;
            ChildNotes = string.Empty;
            NoHistoryNotes = string.Empty;
        }
    }

}
