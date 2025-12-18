
using System;
using System.Collections.Generic;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class BurnGraftAssessmentModel
    {
        public int? BurnGraftAssessmentID { get; set; }
        public int? BurnAssessmentID { get; set; }
        public int? BurnGraftID { get; set; }
        public string DetailsTypeText { get; set; }
        public string DetailsDescriptionText { get; set; }
        public string DetailsLastAssessmentDate { get; set; }
        public int? ProgressCode { get; set; }
        public string Progress { get; set; }
        public int? ExudateAmmountCode { get; set; }
        public string ExudateAmmount { get; set; }
        public int? ExudateTypeCode { get; set; }
        public string ExudateType { get; set; }


        public BurnGraftAssessmentModel()
        {
            DetailsDescriptionText = string.Empty;
            DetailsTypeText = string.Empty;
            DetailsLastAssessmentDate = string.Empty;
            Progress = string.Empty;
            ExudateAmmount = string.Empty;
            ExudateType = string.Empty;
        }

    }

    public class BurnFlapAssessmentModel
    {
        public int? BurnFlapAssessmentID { get; set; }
        public int? BurnAssessmentID { get; set; }
        public int? BurnFlapID { get; set; }
        public string DetailsTypeText { get; set; }
        public string DetailsDescriptionText { get; set; }
        public string DetailsLastAssessmentDate { get; set; }
        public int? ProgressCode { get; set; }
        public string Progress { get; set; }
        public int? ExudateAmmountCode { get; set; }
        public string ExudateAmmount { get; set; }
        public int? ExudateTypeCode { get; set; }
        public string ExudateType { get; set; }


        public BurnFlapAssessmentModel()
        {
            DetailsDescriptionText = string.Empty;
            DetailsTypeText = string.Empty;
            DetailsLastAssessmentDate = string.Empty;
            Progress = string.Empty;
            ExudateAmmount = string.Empty;
            ExudateType = string.Empty;
        }

    }
    // This document is no longer editable, kept for viewing historical documents"
   
    public class BurnAssessmentDocumentModel : BaseDocumentModel
    {
        public int? BurnAssessmentID { get; set; }
        public int? BurnID { get; set; }
        public int? ImageFileCount { get; set; }
        public float? OverallBurnSize { get; set; }
        public int? DepthCode { get; set; }
        public string Depth { get; set; }
        public int? BurnProgressCode { get; set; }
        public string BurnProgress { get; set; }
        public int? ExudateAmountCode { get; set; }
        public string ExudateAmount { get; set; }
        public int? ExudateTypeCode { get; set; }
        public string ExudateType { get; set; }
        public int? OdorCode { get; set; }
        public string Odor { get; set; }
        public int? CultureSentCode { get; set; }
        public string CultureSent { get; set; }
        public DateTime? CultureDateSent { get; set; }
        public int? PainCode { get; set; }
        public string Pain { get; set; }
        public int? PeriBurnSkinCode { get; set; }
        public string PeriBurnSkin { get; set; }
        public int? EscharCode { get; set; }
        public string Eschar { get; set; }
        public int? BlisterCode { get; set; }
        public string Blister { get; set; }
        public int? SloughCode { get; set; }
        public string Slough { get; set; }
        public int? GranulationCode { get; set; }
        public string Granulation { get; set; }
        public int? GranulationTextureCode { get; set; }
        public string GranulationTexture { get; set; }
        public int? EpithelializationCode { get; set; }
        public string Epithelialization { get; set; }
        public int? PeripheralNeuropathyCode { get; set; }
        public string PeripheralNeuropathy { get; set; }
        public string PeripheralNeuropathyComment { get; set; }
        public int? ScarContractureCode { get; set; }
        public string ScarContracture { get; set; }
        public string ScarContractureComment { get; set; }
        public int? JointContractureCode { get; set; }
        public string JointContracture { get; set; }
        public string JointContractureComment { get; set; }
        public int? HeterotopicOssificationCode { get; set; }
        public string HeterotopicOssification { get; set; }
        public string HeterotopicOssificationComment { get; set; }
        public int? HyperTrophicScarCode { get; set; }
        public string HyperTrophicScar { get; set; }
        public string HyperTrophicScarComment { get; set; }
        public int? KeloidCode { get; set; }
        public string Keloid { get; set; }
        public string KeloidComment { get; set; }
        public int? EdemaCode { get; set; }
        public string Edema { get; set; }
        public string EdemaComment { get; set; }
        public int? ExposedTendonCode { get; set; }
        public string ExposedTendon { get; set; }
        public int? ExposedLigamentCode { get; set; }
        public string ExposedLigament { get; set; }
        public int? ExposedMuscleCode { get; set; }
        public string ExposedMuscle { get; set; }
        public int? ExposedJointCode { get; set; }
        public string ExposedJoint { get; set; }
        public int? ExposedBoneCode { get; set; }
        public string ExposedBone { get; set; }
        public List<BurnFlapAssessmentModel> FlapAssessments { get; set; }
        public List<BurnGraftAssessmentModel> GraftAssessments { get; set; }

        public string BurnType { get; set; }
        public string BurnLocationDescription { get; set; }
        public string BurnNumber { get; set; }
        public DateTime? DateAcquired { get; set; }
        public string BurnStatus { get; set; }
        public string BurnBodyPart { get; set; }
        public string BurnBodyPartOther { get; set; }


        public BurnAssessmentDocumentModel()
        {
            BurnProgress = string.Empty;
            Depth = string.Empty;
            ExudateAmount = string.Empty;
            ExudateType = string.Empty;
            Odor = string.Empty;
            CultureSent = string.Empty;
            Pain = string.Empty;
            PeriBurnSkin = string.Empty;
            Eschar = string.Empty;
            Blister = string.Empty;
            Slough = string.Empty;
            Granulation = string.Empty;
            GranulationTexture = string.Empty;
            Epithelialization = string.Empty;
            PeripheralNeuropathy = string.Empty;
            PeripheralNeuropathyComment = string.Empty;
            ScarContracture = string.Empty;
            ScarContractureComment = string.Empty;
            JointContracture = string.Empty;
            JointContractureComment = string.Empty;
            HeterotopicOssification = string.Empty;
            HeterotopicOssificationComment = string.Empty;
            HyperTrophicScar = string.Empty;
            HyperTrophicScarComment = string.Empty;
            Keloid = string.Empty;
            KeloidComment = string.Empty;
            Edema = string.Empty;
            EdemaComment = string.Empty;
            ExposedTendon = string.Empty;
            ExposedBone = string.Empty;
            ExposedJoint = string.Empty;
            ExposedLigament = string.Empty;
            ExposedMuscle = string.Empty;
            FlapAssessments = new List<BurnFlapAssessmentModel>();
            GraftAssessments = new List<BurnGraftAssessmentModel>();
            BurnType = string.Empty;
            BurnLocationDescription = string.Empty;
            BurnNumber = string.Empty;
            BurnStatus = string.Empty;
            BurnBodyPart = string.Empty;
            BurnBodyPartOther = string.Empty;
            PhotoUser = new PersonModel();
        }


        #region IPhotoDocument Members
        // Methods implemented to use photos on Burn Assessments

        public List<PhotoMeasurementDataModel> PhotoMeasurementData { get; set; }


        public PersonModel PhotoUser { get; set; }
        public DateTime PhotoDate { get; set; }


        #endregion

    }
}
