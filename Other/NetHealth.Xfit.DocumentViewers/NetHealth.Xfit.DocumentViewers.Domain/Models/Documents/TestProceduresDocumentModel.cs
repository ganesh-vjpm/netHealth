using System.Collections.Generic;



namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class TestProceduresDocumentModel : BaseDocumentModel
    {
        public int TestProcedureInstanceId { get; set; }
        public List<TestProceduresServiceModel> TestProcedureServices { get; set; }

    }

    public class TestProceduresServiceModel
    {
        public int? TestProcedureServiceCodesId { get; set; }
        public int? TestProcedureInstanceId { get; set; }
        public int? FacilityAncillaryServiceId { get; set; }
        public string ServiceDescription { get; set; }
        public int? CollectionMethodId { get; set; }
        public string CollectionMethodName { get; set; }
        public int? CollectionLocationId { get; set; }
        public string CollectionLocationName { get; set; }
        public string CatheterCollectionLocationName { get; set; }
        public int? HomeostasisAchievedId { get; set; }
        public string HomeostasisAchievedName { get; set; }

        public List<TestProceduresServiceCodeModel> TestProcedureServiceCodes { get; set; }
    }

    public class TestProceduresServiceCodeModel
    {
        public int? TestProcedureServiceCodesId { get; set; }
        public int? TestProcedureServiceInstanceId { get; set; }
        public int? TestProcedureInstanceId { get; set; }
        public int? FacilityProcedureId { get; set; }
        public string CptCode { get; set; }
        public string CptDescription { get; set; }
        public bool Selected { get; set; }
    }
}
