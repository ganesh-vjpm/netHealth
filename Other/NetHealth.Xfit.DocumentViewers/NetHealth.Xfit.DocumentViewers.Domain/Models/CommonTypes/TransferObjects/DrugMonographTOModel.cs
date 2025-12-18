namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class DrugMonographTOModel : TransferObjectModel
    {
        public int? MonographID { get; set; }
        public int? SeverityLevel { get; set; }
        public string SeverityDescription { get; set; }
        public string Monograph { get; set; }

        public DrugMonographTOModel()
        {
            SeverityDescription = "";
            Monograph = "";
        }


    }
}