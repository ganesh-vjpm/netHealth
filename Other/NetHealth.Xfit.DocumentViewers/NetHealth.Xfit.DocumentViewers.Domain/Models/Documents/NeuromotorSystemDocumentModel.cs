using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;



namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class NeuromotorSystemDocumentModel : BaseDocumentModel
    {
        public int? NeuromotorSystemId { get; set; }

        public List<MyotomeModel> Myotomes { get; set; }
        public List<MuscleToneModel> MuscleTones { get; set; }
        public List<DeepTendonReflexModel> DeepTendonReflexes { get; set; }
        
        public int? BabinskiReflexAbsentCode { get; set; }
        public int? BabinskiReflexPresentCode { get; set; }
        
        public bool Ataxia { get; set; }
        public string AtaxiaComments { get; set; }
        public bool Apraxia { get; set; }
        public string ApraxiaComments { get; set; }
        public bool Athetosis { get; set; }
        public string AthetosisComments { get; set; }
        public bool Chorea { get; set; }
        public string ChoreaComments { get; set; }
        public bool Tremors { get; set; }
        public string TremorsComments { get; set; }
        public bool Dystonia { get; set; }
        public string DystoniaComments { get; set; }
        public bool Rigidity { get; set; }
        public string RigidityComments { get; set; }
        public bool CogwheelingRigidity { get; set; }
        public string CogwheelingRigidityComments { get; set; }
        public bool Tics { get; set; }
        public string TicsComments { get; set; }
        public bool Other { get; set; }
        public string OtherComments { get; set; }
        
        public int? EyeDominance { get; set; }
        
        [Display(Name = "Neuromotor Comments")]
        public string NeuromotorComments { get; set; }

        // Computed properties for conditional display
        public bool HasMyotomes => Myotomes?.Any() == true;
        public bool HasDeepTendonReflexes => DeepTendonReflexes?.Any() == true;
        public bool HasMuscleTones => MuscleTones?.Any() == true;
        public bool HasBabinskiReflex => BabinskiReflexAbsentCode.HasValue || BabinskiReflexPresentCode.HasValue;
        
        public bool HasMotorDisturbance => Ataxia || Apraxia || Athetosis || Chorea || Tremors || 
                                          Dystonia || Rigidity || CogwheelingRigidity || Tics || Other;

        public string BabinskiReflexAbsentFormatted => FormatBabinskiCode(BabinskiReflexAbsentCode);
        public string BabinskiReflexPresentFormatted => FormatBabinskiCode(BabinskiReflexPresentCode);
        
        [Display(Name = "Eye Dominance")]
        public string EyeDominanceFormatted => FormatEyeDominance(EyeDominance);
        
        public string MotorDisturbanceFormatted => FormatMotorDisturbance();

        public bool HasAnyData =>
            HasMyotomes ||
            HasDeepTendonReflexes ||
            HasMuscleTones ||
            HasBabinskiReflex ||
            HasMotorDisturbance ||
            EyeDominance.HasValue ||
            !string.IsNullOrWhiteSpace(NeuromotorComments);

        public NeuromotorSystemDocumentModel()
        {
            Myotomes = new List<MyotomeModel>();
            MuscleTones = new List<MuscleToneModel>();
            DeepTendonReflexes = new List<DeepTendonReflexModel>();
        }

        private string FormatBabinskiCode(int? code)
        {
            if (!code.HasValue) return "";
            
            return code.Value switch
            {
                1 => "Right",
                2 => "Left", 
                3 => "Bilateral",
                _ => ""
            };
        }

        private string FormatEyeDominance(int? eyeDominance)
        {
            if (!eyeDominance.HasValue) return "";
            
            return eyeDominance.Value switch
            {
                1 => "Right",
                2 => "Left",
                3 => "Not established",
                _ => ""
            };
        }

        private string FormatMotorDisturbance()
        {
            var disturbances = new List<string>();

            if (Ataxia)
            {
                var text = "Ataxia";
                if (!string.IsNullOrWhiteSpace(AtaxiaComments))
                    text += $" - {AtaxiaComments}";
                disturbances.Add(text);
            }

            if (Apraxia)
            {
                var text = "Apraxia";
                if (!string.IsNullOrWhiteSpace(ApraxiaComments))
                    text += $" - {ApraxiaComments}";
                disturbances.Add(text);
            }

            if (Athetosis)
            {
                var text = "Athetosis";
                if (!string.IsNullOrWhiteSpace(AthetosisComments))
                    text += $" - {AthetosisComments}";
                disturbances.Add(text);
            }

            if (Chorea)
            {
                var text = "Chorea";
                if (!string.IsNullOrWhiteSpace(ChoreaComments))
                    text += $" - {ChoreaComments}";
                disturbances.Add(text);
            }

            if (Tremors)
            {
                var text = "Tremors";
                if (!string.IsNullOrWhiteSpace(TremorsComments))
                    text += $" - {TremorsComments}";
                disturbances.Add(text);
            }

            if (Dystonia)
            {
                var text = "Dystonia";
                if (!string.IsNullOrWhiteSpace(DystoniaComments))
                    text += $" - {DystoniaComments}";
                disturbances.Add(text);
            }

            if (Rigidity)
            {
                var text = "Rigidity";
                if (!string.IsNullOrWhiteSpace(RigidityComments))
                    text += $" - {RigidityComments}";
                disturbances.Add(text);
            }

            if (CogwheelingRigidity)
            {
                var text = "Cogwheeling Rigidity";
                if (!string.IsNullOrWhiteSpace(CogwheelingRigidityComments))
                    text += $" - {CogwheelingRigidityComments}";
                disturbances.Add(text);
            }

            if (Tics)
            {
                var text = "Tics";
                if (!string.IsNullOrWhiteSpace(TicsComments))
                    text += $" - {TicsComments}";
                disturbances.Add(text);
            }

            if (Other)
            {
                var text = "Other";
                if (!string.IsNullOrWhiteSpace(OtherComments))
                    text += $" - {OtherComments}";
                disturbances.Add(text);
            }

            return string.Join("<br />", disturbances);
        }
    }

    public class MuscleToneModel
    {
        public int? MuscleToneId { get; set; }
        public int? ParentInstanceId { get; set; }
        public int? SpinalLevelCode { get; set; }
        public string SpinalLevelText { get; set; }
        public int? ResponseCode { get; set; }
        public string ResponseText { get; set; }
    }
}