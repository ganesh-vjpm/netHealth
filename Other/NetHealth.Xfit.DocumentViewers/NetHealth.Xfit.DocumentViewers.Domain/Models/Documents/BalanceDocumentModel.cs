using System;
using System.Collections.Generic;
using System.Linq;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class BalanceDocumentModel : BaseDocumentModel
    {
        public int? BalanceId { get; set; }

        public bool SittingFunctionalBalance { get; set; }
        public bool SittingUnsupportedMidline { get; set; }
        public bool SittingUnsupportedMinimalPerturbations { get; set; }
        public bool SittingUpperExtremitiesBalance { get; set; }
        public bool SittingExternalBalance { get; set; }

        public bool StandingFunctionalBalance { get; set; }
        public bool StandingUnsupportedMidline { get; set; }
        public bool StandingUnsupportedMinimalPerturbations { get; set; }
        public bool StandingUpperExtremitiesBalance { get; set; }
        public bool StandingExternalBalance { get; set; }

        public string BalanceComments { get; set; }

        public float? SingleLimbStanceLeft { get; set; }
        public float? SingleLimbStanceRight { get; set; }
        public string SingleLimbStanceComments { get; set; }

        public float? RombergEyesOpen { get; set; }
        public float? RombergEyesClosed { get; set; }
        public string RombergComments { get; set; }

        public float? SharpenedRombergEyesOpenRight { get; set; }
        public float? SharpenedRombergEyesClosedRight { get; set; }
        public float? SharpenedRombergEyesOpenLeft { get; set; }
        public float? SharpenedRombergEyesClosedLeft { get; set; }
        public string SharpenedRombergComments { get; set; }

        public string ReactiveBalanceStrategyComments { get; set; }

        public float? TimedUpAndGo { get; set; }
        public string TimedUpAndGoAssistiveDeviceUsed { get; set; }
        public string TimedUpAndGoComments { get; set; }

        public float? ModifiedCTSIBEyesOpenFirmSurface { get; set; }
        public float? ModifiedCTSIBEyesOpenFoamSurface { get; set; }
        public float? ModifiedCTSIBEyesClosedFirmSurface { get; set; }
        public float? ModifiedCTSIBEyesClosedFoamSurface { get; set; }

        public string ComputerPlatformPosturographyComments { get; set; }

        public TreatmentCpt4CodeGroupModel BalanceCpt4CodeGroupAssistant { get; set; }
        public TreatmentCpt4CodeGroupModel BalanceCpt4CodeGroup { get; set; }

        public BalanceDocumentModel()
        {
            BalanceCpt4CodeGroup = new TreatmentCpt4CodeGroupModel();
            BalanceCpt4CodeGroupAssistant = new TreatmentCpt4CodeGroupModel();
        }

        // Visibility Properties
        public bool ShowSittingBalanceSection => SittingFunctionalBalance || SittingUnsupportedMidline || 
            SittingUnsupportedMinimalPerturbations || SittingUpperExtremitiesBalance || SittingExternalBalance;

        public bool ShowStandingBalanceSection => StandingFunctionalBalance || StandingUnsupportedMidline || 
            StandingUnsupportedMinimalPerturbations || StandingUpperExtremitiesBalance || StandingExternalBalance;

        public bool ShowBalanceTable => ShowSittingBalanceSection || ShowStandingBalanceSection;

        public bool ShowBalanceComments => !string.IsNullOrWhiteSpace(BalanceComments);

        public bool ShowSingleLimbStanceTable => SingleLimbStanceLeft.HasValue || SingleLimbStanceRight.HasValue;

        public bool ShowSingleLimbStanceComments => !string.IsNullOrWhiteSpace(SingleLimbStanceComments);

        public bool ShowSingleLimbStanceSection => ShowSingleLimbStanceTable || ShowSingleLimbStanceComments;

        public bool ShowRombergTable => RombergEyesOpen.HasValue || RombergEyesClosed.HasValue;

        public bool ShowRombergComments => !string.IsNullOrWhiteSpace(RombergComments);

        public bool ShowRombergSection => ShowRombergTable || ShowRombergComments;

        public bool ShowSharpenedRombergRightRow => SharpenedRombergEyesOpenRight.HasValue || SharpenedRombergEyesClosedRight.HasValue;

        public bool ShowSharpenedRombergLeftRow => SharpenedRombergEyesOpenLeft.HasValue || SharpenedRombergEyesClosedLeft.HasValue;

        public bool ShowSharpenedRombergTable => ShowSharpenedRombergRightRow || ShowSharpenedRombergLeftRow;

        public bool ShowSharpenedRombergComments => !string.IsNullOrWhiteSpace(SharpenedRombergComments);

        public bool ShowSharpenedRombergSection => ShowSharpenedRombergTable || ShowSharpenedRombergComments;

        public bool ShowReactiveBalanceStrategyComments => !string.IsNullOrWhiteSpace(ReactiveBalanceStrategyComments);

        public bool ShowTimedUpAndGoTable => TimedUpAndGo.HasValue || !string.IsNullOrWhiteSpace(TimedUpAndGoAssistiveDeviceUsed);

        public bool ShowTimedUpAndGoComments => !string.IsNullOrWhiteSpace(TimedUpAndGoComments);

        public bool ShowModifiedCTSIBEyesOpenRow => ModifiedCTSIBEyesOpenFirmSurface.HasValue || ModifiedCTSIBEyesOpenFoamSurface.HasValue;

        public bool ShowModifiedCTSIBEyesClosedRow => ModifiedCTSIBEyesClosedFirmSurface.HasValue || ModifiedCTSIBEyesClosedFoamSurface.HasValue;

        public bool ShowModifiedCTSIBTable => ShowModifiedCTSIBEyesOpenRow || ShowModifiedCTSIBEyesClosedRow;

        public bool ShowComputerPlatformPosturographyComments => !string.IsNullOrWhiteSpace(ComputerPlatformPosturographyComments);

        public bool ShowModifiedCTSIBSection => ShowModifiedCTSIBTable || ShowComputerPlatformPosturographyComments;

        public bool ShowAssistantSection => BalanceCpt4CodeGroupAssistant?.Cpt4CodeModels?.Count > 0;

        public bool ShowPTAOTASection => BalanceCpt4CodeGroup?.Cpt4CodeModels?.Count > 0;
    }
}
