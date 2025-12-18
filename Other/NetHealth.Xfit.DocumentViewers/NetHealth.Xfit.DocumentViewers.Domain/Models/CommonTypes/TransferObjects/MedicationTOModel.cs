namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class MedicationTOModel : TransferObjectModel
    {

        public int? MedicationID { get; set; }
        public int? MedicationNameID { get; set; }
        public string BaseMedicationName { get; set; }
        public string MedicationName { get; set; }
        public string MedicationClass { get; set; }
        public string FullMedicationDescription { get; set; }
        public int? RecommendedRoute { get; set; }
        public int? RoutedMedicationID { get; set; }
        public string RouteFull { get; set; }
        public string FullMedicationStrength { get; set; }
        public string FullMedicationStrengthUOM { get; set; }
        public int? RoutedDosageFormMedicationID { get; set; }
        public string DosageFormFull { get; set; }

        public MedicationTOModel()
        {
            BaseMedicationName = "";
            MedicationName = "";
            MedicationClass = "";
            FullMedicationDescription = "";
            RouteFull = "";
            FullMedicationStrength = "";
            FullMedicationStrengthUOM = "";
            DosageFormFull = "";
        }
    }
}