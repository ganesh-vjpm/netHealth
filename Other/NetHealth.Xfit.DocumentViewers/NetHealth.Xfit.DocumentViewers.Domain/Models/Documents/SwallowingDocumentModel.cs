using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class SwallowingDocumentModel : BaseDocumentModel
    {
        [Display(Name = "Swallowing ID")]
        public int? SwallowingId { get; set; }
        
        [Display(Name = "Clinical Dysphagia Evaluation")]
        public bool? ClinicialDysphagiaEvaluation { get; set; }
        
        [Display(Name = "Position During Exam")]
        public List<SwallowingOptionModel> PositionExam { get; set; }
        
        [Display(Name = "Videofluoroscopic/Flexible Endoscopic")]
        public int? VideofluoroscopicFlexibleEndoscopic { get; set; }
        
        [Display(Name = "Position During Study")]
        public List<SwallowingOptionModel> PositionStudy { get; set; }
        
        [Display(Name = "Scope Left")]
        public bool? ScopeLeft { get; set; }
        
        [Display(Name = "Scope Right")]
        public bool? ScopeRight { get; set; }
        
        [Display(Name = "Anesthesia")]
        public bool? Anesthesia { get; set; }
        
        [Display(Name = "Type")]
        public string AnesthesiaType { get; set; }
        
        [Display(Name = "Anesthesia Administered")]
        public int? AnesthesiaAdministered { get; set; }
        
        [Display(Name = "Anesthesia Nasal Left")]
        public bool? AnesthesiaNasalLeft { get; set; }
        
        [Display(Name = "Anesthesia Nasal Right")]
        public bool? AnesthesiaNasalRight { get; set; }
        
        [Display(Name = "Was a time-out for an invasive procedure completed prior to the procedure?")]
        public bool? TimeOut { get; set; }
        
        [Display(Name = "Procedural Pain")]
        public int? ProceduralPain { get; set; }
        
        [Display(Name = "Post Procedural Pain")]
        public int? PostProceduralPain { get; set; }
        
        [Display(Name = "Tolerated")]
        public int? Tolerated { get; set; }
        
        [Display(Name = "Time-out Comments")]
        [UIHint("Multiline")]
        public string TimeOutComments { get; set; }

        [Display(Name = "Liquid Cup Thin")]
        public bool LiquidCupThin { get; set; }
        
        [Display(Name = "Liquid Cup Nectar")]
        public bool LiquidCupNectar { get; set; }
        
        [Display(Name = "Liquid Cup Honey")]
        public bool LiquidCupHoney { get; set; }
        
        [Display(Name = "Liquid Cup Pudding")]
        public bool LiquidCupPudding { get; set; }
        
        [Display(Name = "Liquid Cup Other")]
        public bool LiquidCupOther { get; set; }
        
        [Display(Name = "Liquid Cup Other Text")]
        public string LiquidCupOtherText { get; set; }
        
        [Display(Name = "Liquid Spoon Thin")]
        public bool LiquidSpoonThin { get; set; }
        public bool LiquidSpoonNectar { get; set; }
        public bool LiquidSpoonHoney { get; set; }
        public bool LiquidSpoonPudding { get; set; }
        public bool LiquidSpoonOther { get; set; }
        public string LiquidSpoonOtherText { get; set; }
        public bool LiquidStrawThin { get; set; }
        public bool LiquidStrawNectar { get; set; }
        public bool LiquidStrawHoney { get; set; }
        public bool LiquidStrawPudding { get; set; }
        public bool LiquidStrawOther { get; set; }
        public string LiquidStrawOtherText { get; set; }
        public bool LiquidSelfFedThin { get; set; }
        public bool LiquidSelfFedNectar { get; set; }
        public bool LiquidSelfFedHoney { get; set; }
        public bool LiquidSelfFedPudding { get; set; }
        public bool LiquidSelfFedOther { get; set; }
        public string LiquidSelfFedOtherText { get; set; }
        public bool LiquidFedByExaminerThin { get; set; }
        public bool LiquidFedByExaminerNectar { get; set; }
        public bool LiquidFedByExaminerHoney { get; set; }
        public bool LiquidFedByExaminerPudding { get; set; }
        public bool LiquidFedByExaminerOther { get; set; }
        public string LiquidFedByExaminerOtherText { get; set; }
        public bool LiquidOtherThin { get; set; }
        public bool LiquidOtherNectar { get; set; }
        public bool LiquidOtherHoney { get; set; }
        public bool LiquidOtherPudding { get; set; }
        public bool LiquidOtherOther { get; set; }
        public string LiquidOtherThinText { get; set; }
        public string LiquidOtherNectarText { get; set; }
        public string LiquidOtherHoneyText { get; set; }
        public string LiquidOtherPuddingText { get; set; }
        public string LiquidOtherConsistencyText { get; set; }
        public string LiquidOtherOtherText { get; set; }
        public List<SwallowingOptionModel> LiquidThinAmount { get; set; }
        public List<SwallowingOptionModel> LiquidNectarAmount { get; set; }
        public List<SwallowingOptionModel> LiquidHoneyAmount { get; set; }
        public List<SwallowingOptionModel> LiquidPuddingAmount { get; set; }
        public List<SwallowingOptionModel> LiquidOtherAmount { get; set; }
        public int? LiquidThinEightPointScore { get; set; }
        public int? LiquidNectarEightPointScore { get; set; }
        public int? LiquidHoneyEightPointScore { get; set; }
        public int? LiquidPuddingEightPointScore { get; set; }
        public int? LiquidOtherEightPointScore { get; set; }
        public bool? LiquidThinLaryngealPenetration { get; set; }
        public bool? LiquidNectarLaryngealPenetration { get; set; }
        public bool? LiquidHoneyLaryngealPenetration { get; set; }
        public bool? LiquidPuddingLaryngealPenetration { get; set; }
        public bool? LiquidOtherLaryngealPenetration { get; set; }

        public List<SwallowingOptionModel> LiquidThinLaryngealPenetrationResponse { get; set; }
        public List<SwallowingOptionModel> LiquidNectarLaryngealPenetrationResponse { get; set; }
        public List<SwallowingOptionModel> LiquidHoneyLaryngealPenetrationResponse { get; set; }
        public List<SwallowingOptionModel> LiquidPuddingLaryngealPenetrationResponse { get; set; }
        public List<SwallowingOptionModel> LiquidOtherLaryngealPenetrationResponse { get; set; }
        public List<SwallowingOptionModel> LiquidThinLaryngealPenetrationTiming { get; set; }
        public List<SwallowingOptionModel> LiquidNectarLaryngealPenetrationTiming { get; set; }
        public List<SwallowingOptionModel> LiquidHoneyLaryngealPenetrationTiming { get; set; }
        public List<SwallowingOptionModel> LiquidPuddingLaryngealPenetrationTiming { get; set; }
        public List<SwallowingOptionModel> LiquidOtherLaryngealPenetrationTiming { get; set; }

        public bool? LiquidThinAspiration { get; set; }
        public bool? LiquidNectarAspiration { get; set; }
        public bool? LiquidHoneyAspiration { get; set; }
        public bool? LiquidPuddingAspiration { get; set; }
        public bool? LiquidOtherAspiration { get; set; }

        public List<SwallowingOptionModel> LiquidThinAspirationResponse { get; set; }
        public List<SwallowingOptionModel> LiquidNectarAspirationResponse { get; set; }
        public List<SwallowingOptionModel> LiquidHoneyAspirationResponse { get; set; }
        public List<SwallowingOptionModel> LiquidPuddingAspirationResponse { get; set; }
        public List<SwallowingOptionModel> LiquidOtherAspirationResponse { get; set; }
        public List<SwallowingOptionModel> LiquidThinAspirationTiming { get; set; }
        public List<SwallowingOptionModel> LiquidNectarAspirationTiming { get; set; }
        public List<SwallowingOptionModel> LiquidHoneyAspirationTiming { get; set; }
        public List<SwallowingOptionModel> LiquidPuddingAspirationTiming { get; set; }
        public List<SwallowingOptionModel> LiquidOtherAspirationTiming { get; set; }

        [Display(Name = "Behavioral Response Comments")]
        [UIHint("Multiline")]
        public string LiquidBehavioralReponseComments { get; set; }

        public bool? LiquidStrategiesAttemptedNone { get; set; }
        public bool? LiquidStrategiesAttemptedUnableToFollowStrategies { get; set; }
        public List<SwallowingOptionModel> LiquidStrategiesAttempted { get; set; }
        
        [Display(Name = "Strategies Attempted Comments")]
        [UIHint("Multiline")]
        public string LiquidStrategiesAttemptedComments { get; set; }

        public List<SwallowingOptionModel> LiquidImpairmentsNoted { get; set; }
        public List<SwallowingOptionModel> LiquidObservations { get; set; }
        
        [Display(Name = "Oral Phase Comments")]
        [UIHint("Multiline")]
        public string LiquidOralPhaseComments { get; set; }

        public List<SwallowingOptionModel> LiquidInitiationOfSwallow { get; set; }
        
        [Display(Name = "Laryngeal Excursion")]
        public string LiquidLaryngealExcursion { get; set; }
        
        [Display(Name = "Velopharyngeal Closure/Coordination")]
        public string LiquidVelopharyngealClosureCoordination { get; set; }
        public bool? LiquidVallecularPooling { get; set; }
        public bool? LiquidVallecularStasis { get; set; }
        public bool? LiquidPyriformSinusPooling { get; set; }
        public bool? LiquidPyriformSinusStasis { get; set; }
        
        [Display(Name = "Cricopharyngeal Opening")]
        public string LiquidCricopharyngealOpening { get; set; }
        
        [Display(Name = "Pharyngeal Squeeze")]
        public string LiquidPharyngealSqueeze { get; set; }
        
        [Display(Name = "Pharyngeal Phase Comments")]
        [UIHint("Multiline")]
        public string LiquidPharyngealPhaseComments { get; set; }

        public bool? LiquidResidue { get; set; }
        public bool? LiquidRetrogradeFlow { get; set; }
        public bool? LiquidNotScreened { get; set; }
        public int? LiquidReflux { get; set; }
        public bool? LiquidRefluxPresentDuringFeeding { get; set; }
        public bool? LiquidRefluxPresentAfterFeeding { get; set; }
        
        [Display(Name = "Upper Esophageal Phase Comments")]
        [UIHint("Multiline")]
        public string LiquidUpperEsophagealPhaseComments { get; set; }
        
        [Display(Name = "Swallowing Liquids Comments")]
        [UIHint("Multiline")]
        public string SwallowingLiquidComments { get; set; }

        public bool SolidForkSpoonRegular { get; set; }
        public bool SolidForkSpoonMechanical { get; set; }
        public bool SolidForkSpoonMechanicalSoft { get; set; }
        public bool SolidForkSpoonChopped { get; set; }
        public bool SolidForkSpoonMinced { get; set; }
        public bool SolidForkSpoonPureed { get; set; }
        public bool SolidForkSpoonOther { get; set; }
        public string SolidForkSpoonOtherText { get; set; }
        public bool SolidStrawRegular { get; set; }
        public bool SolidStrawMechanical { get; set; }
        public bool SolidStrawMechanicalSoft { get; set; }
        public bool SolidStrawChopped { get; set; }
        public bool SolidStrawMinced { get; set; }
        public bool SolidStrawPureed { get; set; }
        public bool SolidStrawOther { get; set; }
        public string SolidStrawOtherText { get; set; }
        public bool SolidSelfFedRegular { get; set; }
        public bool SolidSelfFedMechanical { get; set; }
        public bool SolidSelfFedMechanicalSoft { get; set; }
        public bool SolidSelfFedChopped { get; set; }
        public bool SolidSelfFedMinced { get; set; }
        public bool SolidSelfFedPureed { get; set; }
        public bool SolidSelfFedOther { get; set; }
        public string SolidSelfFedOtherText { get; set; }
        public bool SolidFedByExaminerRegular { get; set; }
        public bool SolidFedByExaminerMechanical { get; set; }
        public bool SolidFedByExaminerMechanicalSoft { get; set; }
        public bool SolidFedByExaminerChopped { get; set; }
        public bool SolidFedByExaminerMinced { get; set; }
        public bool SolidFedByExaminerPureed { get; set; }
        public bool SolidFedByExaminerOther { get; set; }
        public string SolidFedByExaminerOtherText { get; set; }
        public bool SolidOtherRegular { get; set; }
        public bool SolidOtherMechanical { get; set; }
        public bool SolidOtherMechanicalSoft { get; set; }
        public bool SolidOtherChopped { get; set; }
        public bool SolidOtherMinced { get; set; }
        public bool SolidOtherPureed { get; set; }
        public bool SolidOtherOther { get; set; }
        public string SolidOtherRegularText { get; set; }
        public string SolidOtherMechanicalText { get; set; }
        public string SolidOtherMechanicalSoftText { get; set; }
        public string SolidOtherChoppedText { get; set; }
        public string SolidOtherMincedText { get; set; }
        public string SolidOtherPureedText { get; set; }
        public string SolidOtherConsistencyText { get; set; }
        public string SolidOtherOtherText { get; set; }
        public List<SwallowingOptionModel> SolidRegularAmount { get; set; }
        public List<SwallowingOptionModel> SolidMechanicalAmount { get; set; }
        public List<SwallowingOptionModel> SolidMechanicalSoftAmount { get; set; }
        public List<SwallowingOptionModel> SolidChoppedAmount { get; set; }
        public List<SwallowingOptionModel> SolidMincedAmount { get; set; }
        public List<SwallowingOptionModel> SolidPureedAmount { get; set; }
        public List<SwallowingOptionModel> SolidOtherAmount { get; set; }
        public int? SolidRegularEightPointScore { get; set; }
        public int? SolidMechanicalEightPointScore { get; set; }
        public int? SolidMechanicalSoftEightPointScore { get; set; }
        public int? SolidChoppedEightPointScore { get; set; }
        public int? SolidMincedEightPointScore { get; set; }
        public int? SolidPureedEightPointScore { get; set; }
        public int? SolidOtherEightPointScore { get; set; }
        public bool? SolidRegularLaryngealPenetration { get; set; }
        public bool? SolidMechanicalLaryngealPenetration { get; set; }
        public bool? SolidMechanicalSoftLaryngealPenetration { get; set; }
        public bool? SolidChoppedLaryngealPenetration { get; set; }
        public bool? SolidMincedLaryngealPenetration { get; set; }
        public bool? SolidPureedLaryngealPenetration { get; set; }
        public bool? SolidOtherLaryngealPenetration { get; set; }
        public List<SwallowingOptionModel> SolidRegularLaryngealPenetrationResponse { get; set; }
        public List<SwallowingOptionModel> SolidMechanicalLaryngealPenetrationResponse { get; set; }
        public List<SwallowingOptionModel> SolidMechanicalSoftLaryngealPenetrationResponse { get; set; }
        public List<SwallowingOptionModel> SolidChoppedLaryngealPenetrationResponse { get; set; }
        public List<SwallowingOptionModel> SolidMincedLaryngealPenetrationResponse { get; set; }
        public List<SwallowingOptionModel> SolidPureedLaryngealPenetrationResponse { get; set; }
        public List<SwallowingOptionModel> SolidOtherLaryngealPenetrationResponse { get; set; }
        public List<SwallowingOptionModel> SolidRegularLaryngealPenetrationTiming { get; set; }
        public List<SwallowingOptionModel> SolidMechanicalLaryngealPenetrationTiming { get; set; }
        public List<SwallowingOptionModel> SolidMechanicalSoftLaryngealPenetrationTiming { get; set; }
        public List<SwallowingOptionModel> SolidChoppedLaryngealPenetrationTiming { get; set; }
        public List<SwallowingOptionModel> SolidMincedLaryngealPenetrationTiming { get; set; }
        public List<SwallowingOptionModel> SolidPureedLaryngealPenetrationTiming { get; set; }
        public List<SwallowingOptionModel> SolidOtherLaryngealPenetrationTiming { get; set; }
        public bool? SolidRegularAspiration { get; set; }
        public bool? SolidMechanicalAspiration { get; set; }
        public bool? SolidMechanicalSoftAspiration { get; set; }
        public bool? SolidChoppedAspiration { get; set; }
        public bool? SolidMincedAspiration { get; set; }
        public bool? SolidPureedAspiration { get; set; }
        public bool? SolidOtherAspiration { get; set; }
        public List<SwallowingOptionModel> SolidRegularAspirationResponse { get; set; }
        public List<SwallowingOptionModel> SolidMechanicalAspirationResponse { get; set; }
        public List<SwallowingOptionModel> SolidMechanicalSoftAspirationResponse { get; set; }
        public List<SwallowingOptionModel> SolidChoppedAspirationResponse { get; set; }
        public List<SwallowingOptionModel> SolidMincedAspirationResponse { get; set; }
        public List<SwallowingOptionModel> SolidPureedAspirationResponse { get; set; }
        public List<SwallowingOptionModel> SolidOtherAspirationResponse { get; set; }
        public List<SwallowingOptionModel> SolidRegularAspirationTiming { get; set; }
        public List<SwallowingOptionModel> SolidMechanicalAspirationTiming { get; set; }
        public List<SwallowingOptionModel> SolidMechanicalSoftAspirationTiming { get; set; }
        public List<SwallowingOptionModel> SolidChoppedAspirationTiming { get; set; }
        public List<SwallowingOptionModel> SolidMincedAspirationTiming { get; set; }
        public List<SwallowingOptionModel> SolidPureedAspirationTiming { get; set; }
        public List<SwallowingOptionModel> SolidOtherAspirationTiming { get; set; }
        
        [Display(Name = "Behavioral Response Comments")]
        [UIHint("Multiline")]
        public string SolidBehavioralReponseComments { get; set; }

        public bool? SolidStrategiesAttemptedNone { get; set; }
        public bool? SolidStrategiesAttemptedUnableToFollowStrategies { get; set; }
        public List<SwallowingOptionModel> SolidStrategiesAttempted { get; set; }
        
        [Display(Name = "Strategies Attempted Comments")]
        [UIHint("Multiline")]
        public string SolidStrategiesAttemptedComments { get; set; }

        public List<SwallowingOptionModel> SolidImpairmentsNoted { get; set; }
        public List<SwallowingOptionModel> SolidObservations { get; set; }
        
        [Display(Name = "Oral Phase Comments")]
        [UIHint("Multiline")]
        public string SolidOralPhaseComments { get; set; }
        
        public List<SwallowingOptionModel> SolidInitiationOfSwallow { get; set; }
        
        [Display(Name = "Laryngeal Excursion")]
        public string SolidLaryngealExcursion { get; set; }
        
        [Display(Name = "Velopharyngeal Closure/Coordination")]
        public string SolidVelopharyngealClosureCoordination { get; set; }
        public bool? SolidVallecularPooling { get; set; }
        public bool? SolidVallecularStasis { get; set; }
        public bool? SolidPyriformSinusPooling { get; set; }
        public bool? SolidPyriformSinusStasis { get; set; }
        
        [Display(Name = "Cricopharyngeal Opening")]
        public string SolidCricopharyngealOpening { get; set; }
        
        [Display(Name = "Pharyngeal Squeeze")]
        public string SolidPharyngealSqueeze { get; set; }
        
        [Display(Name = "Pharyngeal Phase Comments")]
        [UIHint("Multiline")]
        public string SolidPharyngealPhaseComments { get; set; }

        public bool? SolidResidue { get; set; }
        public bool? SolidRetrogradeFlow { get; set; }
        public bool? SolidNotScreened { get; set; }
        public int? SolidReflux { get; set; }
        public bool? SolidRefluxPresentDuringFeeding { get; set; }
        public bool? SolidRefluxPresentAfterFeeding { get; set; }
        
        [Display(Name = "Upper Esophageal Phase Comments")]
        [UIHint("Multiline")]
        public string SolidUpperEsophagealPhaseComments { get; set; }
        
        [Display(Name = "Swallowing Solids Comments")]
        [UIHint("Multiline")]
        public string SwallowingSolidComments { get; set; }

        // Helper methods for display
        public string GetScopePassageText()
        {
            var passage = string.Empty;
            if (ScopeLeft.HasValue && ScopeLeft.Value)
            {
                passage = "left nasal passage";
            }
            if (ScopeRight.HasValue && ScopeRight.Value)
            {
                passage = string.IsNullOrEmpty(passage) ? "right nasal passage" : passage + " and right nasal passage";
            }
            return passage;
        }

        public string GetAnesthesiaNasalPassageText()
        {
            var passage = string.Empty;
            if (AnesthesiaNasalLeft.HasValue && AnesthesiaNasalLeft.Value)
            {
                passage = "left";
            }
            if (AnesthesiaNasalRight.HasValue && AnesthesiaNasalRight.Value)
            {
                passage = string.IsNullOrEmpty(passage) ? "right" : passage + " and right";
            }
            return passage;
        }

        public string GetPositionExamText()
        {
            if (PositionExam != null && PositionExam.Any())
            {
                return PositionExam.Aggregate("Position during exam: ",
                    (current, pos) => current + pos.Text + ", ").Trim().TrimEnd(',');
            }
            return string.Empty;
        }

        public string GetPositionStudyText()
        {
            if (PositionStudy != null && PositionStudy.Any())
            {
                return PositionStudy.Aggregate("Position during study: ",
                    (current, pos) => current + pos.Text + ", ").Trim().TrimEnd(',');
            }
            return string.Empty;
        }

        public string GetLiquidRefluxText()
        {
            if (!LiquidReflux.HasValue) return string.Empty;
            
            return LiquidReflux.Value switch
            {
                1 => "Reflux: None observed",
                2 => "Reflux: Present but not to the level of the vocal cords",
                3 => "Reflux: Present to the level of the vocal cords",
                _ => ""
            };
        }

        public string GetSolidRefluxText()
        {
            if (!SolidReflux.HasValue) return string.Empty;
            
            return SolidReflux.Value switch
            {
                1 => "Reflux: None observed",
                2 => "Reflux: Present but not to the level of the vocal cords",
                3 => "Reflux: Present to the level of the vocal cords",
                _ => ""
            };
        }

        public string GetLiquidVallecularText()
        {
            var items = new List<string>();
            if (LiquidVallecularPooling.HasValue && LiquidVallecularPooling.Value) items.Add("Pooling");
            if (LiquidVallecularStasis.HasValue && LiquidVallecularStasis.Value) items.Add("Stasis");
            return string.Join(", ", items);
        }

        public string GetLiquidPyriformSinusText()
        {
            var items = new List<string>();
            if (LiquidPyriformSinusPooling.HasValue && LiquidPyriformSinusPooling.Value) items.Add("Pooling");
            if (LiquidPyriformSinusStasis.HasValue && LiquidPyriformSinusStasis.Value) items.Add("Stasis");
            return string.Join(", ", items);
        }

        public string GetSolidVallecularText()
        {
            var items = new List<string>();
            if (SolidVallecularPooling.HasValue && SolidVallecularPooling.Value) items.Add("Pooling");
            if (SolidVallecularStasis.HasValue && SolidVallecularStasis.Value) items.Add("Stasis");
            return string.Join(", ", items);
        }

        public string GetSolidPyriformSinusText()
        {
            var items = new List<string>();
            if (SolidPyriformSinusPooling.HasValue && SolidPyriformSinusPooling.Value) items.Add("Pooling");
            if (SolidPyriformSinusStasis.HasValue && SolidPyriformSinusStasis.Value) items.Add("Stasis");
            return string.Join(", ", items);
        }

        // Liquid testing boolean checks
        public bool HasLiquidThinTesting => LiquidCupThin || LiquidSpoonThin || LiquidSelfFedThin || LiquidFedByExaminerThin || LiquidOtherThin || 
            LiquidThinEightPointScore.HasValue || 
            (LiquidThinLaryngealPenetrationResponse != null && LiquidThinLaryngealPenetrationResponse.Any()) ||
            (LiquidThinLaryngealPenetrationTiming != null && LiquidThinLaryngealPenetrationTiming.Any()) ||
            (LiquidThinAspirationResponse != null && LiquidThinAspirationResponse.Any()) ||
            (LiquidThinAspirationTiming != null && LiquidThinAspirationTiming.Any()) ||
            (LiquidThinAmount != null && LiquidThinAmount.Any());

        public bool HasLiquidNectarTesting => LiquidCupNectar || LiquidSpoonNectar || LiquidSelfFedNectar || LiquidFedByExaminerNectar || LiquidOtherNectar ||
            LiquidNectarEightPointScore.HasValue ||
            (LiquidNectarLaryngealPenetrationResponse != null && LiquidNectarLaryngealPenetrationResponse.Any()) ||
            (LiquidNectarLaryngealPenetrationTiming != null && LiquidNectarLaryngealPenetrationTiming.Any()) ||
            (LiquidNectarAspirationResponse != null && LiquidNectarAspirationResponse.Any()) ||
            (LiquidNectarAspirationTiming != null && LiquidNectarAspirationTiming.Any()) ||
            (LiquidNectarAmount != null && LiquidNectarAmount.Any());

        public bool HasLiquidHoneyTesting => LiquidCupHoney || LiquidSpoonHoney || LiquidSelfFedHoney || LiquidFedByExaminerHoney || LiquidOtherHoney ||
            LiquidHoneyEightPointScore.HasValue ||
            (LiquidHoneyLaryngealPenetrationResponse != null && LiquidHoneyLaryngealPenetrationResponse.Any()) ||
            (LiquidHoneyLaryngealPenetrationTiming != null && LiquidHoneyLaryngealPenetrationTiming.Any()) ||
            (LiquidHoneyAspirationResponse != null && LiquidHoneyAspirationResponse.Any()) ||
            (LiquidHoneyAspirationTiming != null && LiquidHoneyAspirationTiming.Any()) ||
            (LiquidHoneyAmount != null && LiquidHoneyAmount.Any());

        public bool HasLiquidPuddingTesting => LiquidCupPudding || LiquidSpoonPudding || LiquidSelfFedPudding || LiquidFedByExaminerPudding || LiquidOtherPudding ||
            LiquidPuddingEightPointScore.HasValue ||
            (LiquidPuddingLaryngealPenetrationResponse != null && LiquidPuddingLaryngealPenetrationResponse.Any()) ||
            (LiquidPuddingLaryngealPenetrationTiming != null && LiquidPuddingLaryngealPenetrationTiming.Any()) ||
            (LiquidPuddingAspirationResponse != null && LiquidPuddingAspirationResponse.Any()) ||
            (LiquidPuddingAspirationTiming != null && LiquidPuddingAspirationTiming.Any()) ||
            (LiquidPuddingAmount != null && LiquidPuddingAmount.Any());

        public bool HasLiquidOtherTesting => LiquidOtherOther ||
            LiquidOtherEightPointScore.HasValue ||
            (LiquidOtherLaryngealPenetrationResponse != null && LiquidOtherLaryngealPenetrationResponse.Any()) ||
            (LiquidOtherLaryngealPenetrationTiming != null && LiquidOtherLaryngealPenetrationTiming.Any()) ||
            (LiquidOtherAspirationResponse != null && LiquidOtherAspirationResponse.Any()) ||
            (LiquidOtherAspirationTiming != null && LiquidOtherAspirationTiming.Any()) ||
            (LiquidOtherAmount != null && LiquidOtherAmount.Any());

        // Solid testing boolean checks
        public bool HasSolidRegularTesting => SolidForkSpoonRegular || SolidStrawRegular || SolidSelfFedRegular || SolidFedByExaminerRegular || SolidOtherRegular ||
            SolidRegularEightPointScore.HasValue ||
            (SolidRegularLaryngealPenetrationResponse != null && SolidRegularLaryngealPenetrationResponse.Any()) ||
            (SolidRegularLaryngealPenetrationTiming != null && SolidRegularLaryngealPenetrationTiming.Any()) ||
            (SolidRegularAspirationResponse != null && SolidRegularAspirationResponse.Any()) ||
            (SolidRegularAspirationTiming != null && SolidRegularAspirationTiming.Any()) ||
            (SolidRegularAmount != null && SolidRegularAmount.Any());

        public bool HasSolidMechanicalTesting => SolidForkSpoonMechanical || SolidStrawMechanical || SolidSelfFedMechanical || SolidFedByExaminerMechanical || SolidOtherMechanical ||
            SolidMechanicalEightPointScore.HasValue ||
            (SolidMechanicalLaryngealPenetrationResponse != null && SolidMechanicalLaryngealPenetrationResponse.Any()) ||
            (SolidMechanicalLaryngealPenetrationTiming != null && SolidMechanicalLaryngealPenetrationTiming.Any()) ||
            (SolidMechanicalAspirationResponse != null && SolidMechanicalAspirationResponse.Any()) ||
            (SolidMechanicalAspirationTiming != null && SolidMechanicalAspirationTiming.Any()) ||
            (SolidMechanicalAmount != null && SolidMechanicalAmount.Any());

        public bool HasSolidMechanicalSoftTesting => SolidForkSpoonMechanicalSoft || SolidStrawMechanicalSoft || SolidSelfFedMechanicalSoft || SolidFedByExaminerMechanicalSoft || SolidOtherMechanicalSoft ||
            SolidMechanicalSoftEightPointScore.HasValue ||
            (SolidMechanicalSoftLaryngealPenetrationResponse != null && SolidMechanicalSoftLaryngealPenetrationResponse.Any()) ||
            (SolidMechanicalSoftLaryngealPenetrationTiming != null && SolidMechanicalSoftLaryngealPenetrationTiming.Any()) ||
            (SolidMechanicalSoftAspirationResponse != null && SolidMechanicalSoftAspirationResponse.Any()) ||
            (SolidMechanicalSoftAspirationTiming != null && SolidMechanicalSoftAspirationTiming.Any()) ||
            (SolidMechanicalSoftAmount != null && SolidMechanicalSoftAmount.Any());

        public bool HasSolidChoppedTesting => SolidForkSpoonChopped || SolidStrawChopped || SolidSelfFedChopped || SolidFedByExaminerChopped || SolidOtherChopped ||
            SolidChoppedEightPointScore.HasValue ||
            (SolidChoppedLaryngealPenetrationResponse != null && SolidChoppedLaryngealPenetrationResponse.Any()) ||
            (SolidChoppedLaryngealPenetrationTiming != null && SolidChoppedLaryngealPenetrationTiming.Any()) ||
            (SolidChoppedAspirationResponse != null && SolidChoppedAspirationResponse.Any()) ||
            (SolidChoppedAspirationTiming != null && SolidChoppedAspirationTiming.Any()) ||
            (SolidChoppedAmount != null && SolidChoppedAmount.Any());

        public bool HasSolidMincedTesting => SolidForkSpoonMinced || SolidStrawMinced || SolidSelfFedMinced || SolidFedByExaminerMinced || SolidOtherMinced ||
            SolidMincedEightPointScore.HasValue ||
            (SolidMincedLaryngealPenetrationResponse != null && SolidMincedLaryngealPenetrationResponse.Any()) ||
            (SolidMincedLaryngealPenetrationTiming != null && SolidMincedLaryngealPenetrationTiming.Any()) ||
            (SolidMincedAspirationResponse != null && SolidMincedAspirationResponse.Any()) ||
            (SolidMincedAspirationTiming != null && SolidMincedAspirationTiming.Any()) ||
            (SolidMincedAmount != null && SolidMincedAmount.Any());

        public bool HasSolidPureedTesting => SolidForkSpoonPureed || SolidStrawPureed || SolidSelfFedPureed || SolidFedByExaminerPureed || SolidOtherPureed ||
            SolidPureedEightPointScore.HasValue ||
            (SolidPureedLaryngealPenetrationResponse != null && SolidPureedLaryngealPenetrationResponse.Any()) ||
            (SolidPureedLaryngealPenetrationTiming != null && SolidPureedLaryngealPenetrationTiming.Any()) ||
            (SolidPureedAspirationResponse != null && SolidPureedAspirationResponse.Any()) ||
            (SolidPureedAspirationTiming != null && SolidPureedAspirationTiming.Any()) ||
            (SolidPureedAmount != null && SolidPureedAmount.Any());

        public bool HasSolidOtherTesting => SolidOtherOther ||
            SolidOtherEightPointScore.HasValue ||
            (SolidOtherLaryngealPenetrationResponse != null && SolidOtherLaryngealPenetrationResponse.Any()) ||
            (SolidOtherLaryngealPenetrationTiming != null && SolidOtherLaryngealPenetrationTiming.Any()) ||
            (SolidOtherAspirationResponse != null && SolidOtherAspirationResponse.Any()) ||
            (SolidOtherAspirationTiming != null && SolidOtherAspirationTiming.Any()) ||
            (SolidOtherAmount != null && SolidOtherAmount.Any());

        // Liquid method text generators
        public string GetLiquidThinMethodsText()
        {
            var methods = new List<string>();
            if (LiquidCupThin) methods.Add("Cup");
            if (LiquidSpoonThin) methods.Add("Spoon");
            if (LiquidSelfFedThin) methods.Add("Self-fed");
            if (LiquidFedByExaminerThin) methods.Add("Fed by Examiner");
            if (LiquidOtherThin) methods.Add(LiquidOtherThinText);
            return string.Join(", ", methods);
        }

        public string GetLiquidNectarMethodsText()
        {
            var methods = new List<string>();
            if (LiquidCupNectar) methods.Add("Cup");
            if (LiquidSpoonNectar) methods.Add("Spoon");
            if (LiquidSelfFedNectar) methods.Add("Self-fed");
            if (LiquidFedByExaminerNectar) methods.Add("Fed by Examiner");
            if (LiquidOtherNectar) methods.Add(LiquidOtherNectarText);
            return string.Join(", ", methods);
        }

        public string GetLiquidHoneyMethodsText()
        {
            var methods = new List<string>();
            if (LiquidCupHoney) methods.Add("Cup");
            if (LiquidSpoonHoney) methods.Add("Spoon");
            if (LiquidSelfFedHoney) methods.Add("Self-fed");
            if (LiquidFedByExaminerHoney) methods.Add("Fed by Examiner");
            if (LiquidOtherHoney) methods.Add(LiquidOtherHoneyText);
            return string.Join(", ", methods);
        }

        public string GetLiquidPuddingMethodsText()
        {
            var methods = new List<string>();
            if (LiquidCupPudding) methods.Add("Cup");
            if (LiquidSpoonPudding) methods.Add("Spoon");
            if (LiquidSelfFedPudding) methods.Add("Self-fed");
            if (LiquidFedByExaminerPudding) methods.Add("Fed by Examiner");
            if (LiquidOtherPudding) methods.Add(LiquidOtherPuddingText);
            return string.Join(", ", methods);
        }

        public string GetLiquidOtherMethodsText()
        {
            var methods = new List<string>();
            if (LiquidCupOther && !string.IsNullOrWhiteSpace(LiquidCupOtherText)) methods.Add(LiquidCupOtherText);
            if (LiquidSpoonOther && !string.IsNullOrWhiteSpace(LiquidSpoonOtherText)) methods.Add(LiquidSpoonOtherText);
            if (LiquidStrawOther && !string.IsNullOrWhiteSpace(LiquidStrawOtherText)) methods.Add(LiquidStrawOtherText);
            if (LiquidSelfFedOther && !string.IsNullOrWhiteSpace(LiquidSelfFedOtherText)) methods.Add(LiquidSelfFedOtherText);
            if (LiquidFedByExaminerOther && !string.IsNullOrWhiteSpace(LiquidFedByExaminerOtherText)) methods.Add(LiquidFedByExaminerOtherText);
            if (LiquidOtherOther && !string.IsNullOrWhiteSpace(LiquidOtherOtherText)) methods.Add(LiquidOtherOtherText);
            if (LiquidOtherOther && !string.IsNullOrWhiteSpace(LiquidOtherConsistencyText)) methods.Add(LiquidOtherConsistencyText);
            return string.Join(", ", methods);
        }

        // Solid method text generators
        public string GetSolidRegularMethodsText()
        {
            var methods = new List<string>();
            if (SolidForkSpoonRegular) methods.Add("Fork/Spoon");
            if (SolidStrawRegular) methods.Add("Straw");
            if (SolidSelfFedRegular) methods.Add("Self-fed");
            if (SolidFedByExaminerRegular) methods.Add("Fed by Examiner");
            if (SolidOtherRegular) methods.Add(SolidOtherRegularText);
            return string.Join(", ", methods);
        }

        public string GetSolidMechanicalMethodsText()
        {
            var methods = new List<string>();
            if (SolidForkSpoonMechanical) methods.Add("Fork/Spoon");
            if (SolidStrawMechanical) methods.Add("Straw");
            if (SolidSelfFedMechanical) methods.Add("Self-fed");
            if (SolidFedByExaminerMechanical) methods.Add("Fed by Examiner");
            if (SolidOtherMechanical) methods.Add(SolidOtherMechanicalText);
            return string.Join(", ", methods);
        }

        public string GetSolidMechanicalSoftMethodsText()
        {
            var methods = new List<string>();
            if (SolidForkSpoonMechanicalSoft) methods.Add("Fork/Spoon");
            if (SolidStrawMechanicalSoft) methods.Add("Straw");
            if (SolidSelfFedMechanicalSoft) methods.Add("Self-fed");
            if (SolidFedByExaminerMechanicalSoft) methods.Add("Fed by Examiner");
            if (SolidOtherMechanicalSoft) methods.Add(SolidOtherMechanicalSoftText);
            return string.Join(", ", methods);
        }

        public string GetSolidChoppedMethodsText()
        {
            var methods = new List<string>();
            if (SolidForkSpoonChopped) methods.Add("Fork/Spoon");
            if (SolidStrawChopped) methods.Add("Straw");
            if (SolidSelfFedChopped) methods.Add("Self-fed");
            if (SolidFedByExaminerChopped) methods.Add("Fed by Examiner");
            if (SolidOtherChopped) methods.Add(SolidOtherChoppedText);
            return string.Join(", ", methods);
        }

        public string GetSolidMincedMethodsText()
        {
            var methods = new List<string>();
            if (SolidForkSpoonMinced) methods.Add("Fork/Spoon");
            if (SolidStrawMinced) methods.Add("Straw");
            if (SolidSelfFedMinced) methods.Add("Self-fed");
            if (SolidFedByExaminerMinced) methods.Add("Fed by Examiner");
            if (SolidOtherMinced) methods.Add(SolidOtherMincedText);
            return string.Join(", ", methods);
        }

        public string GetSolidPureedMethodsText()
        {
            var methods = new List<string>();
            if (SolidForkSpoonPureed) methods.Add("Fork/Spoon");
            if (SolidStrawPureed) methods.Add("Straw");
            if (SolidSelfFedPureed) methods.Add("Self-fed");
            if (SolidFedByExaminerPureed) methods.Add("Fed by Examiner");
            if (SolidOtherPureed) methods.Add(SolidOtherPureedText);
            return string.Join(", ", methods);
        }

        public string GetSolidOtherMethodsText()
        {
            var methods = new List<string>();
            if (SolidForkSpoonOther && !string.IsNullOrWhiteSpace(SolidForkSpoonOtherText)) methods.Add(SolidForkSpoonOtherText);
            if (SolidStrawOther && !string.IsNullOrWhiteSpace(SolidStrawOtherText)) methods.Add(SolidStrawOtherText);
            if (SolidSelfFedOther && !string.IsNullOrWhiteSpace(SolidSelfFedOtherText)) methods.Add(SolidSelfFedOtherText);
            if (SolidFedByExaminerOther && !string.IsNullOrWhiteSpace(SolidFedByExaminerOtherText)) methods.Add(SolidFedByExaminerOtherText);
            if (SolidOtherOther && !string.IsNullOrWhiteSpace(SolidOtherOtherText)) methods.Add(SolidOtherOtherText);
            return string.Join(", ", methods);
        }

        public string FormatPenetrationAspriationScale(int? scale)
        {
            switch (scale)
            {
                case 1:
                    return "1. Material does not enter the airway";
                case 2:
                    return "2. Material enters the airway; remains above vocal folds; is ejected from the airway";
                case 3:
                    return "3. Material enters the airway; remains above vocal folds; is not ejected from the airway";
                case 4:
                    return "4. Material enters the airway; contacts the vocal folds; is ejected from the airway";
                case 5:
                    return "5. Material enters the airway; contacts the vocal folds; is not ejected from the airway";
                case 6:
                    return "6. Material enters airway; passes below vocal folds; is ejected into larynx or out airway";
                case 7:
                    return "7. Material enters the airway; passes below vocal folds; is not ejected from airway despite effort";
                case 8:
                    return "8. Material enters the airway; passes below vocal folds; no effort to eject";
            }
            return "";
        }

        public string FormatSwallowingOption(List<SwallowingOptionModel> response, List<SwallowingOptionModel> timing)
        {
            var result = string.Empty;

            if (response != null && response.Any())
            {
                result = Formatting.Sanitize(string.Join(", ", response.Select(f => f.Text?.Trim()).Where(t => !string.IsNullOrWhiteSpace(t))));
                if (!string.IsNullOrWhiteSpace(result))
                    result = "<strong>Response:</strong> " + result;
            }

            if (timing != null && timing.Any())
            {
                var timingText = Formatting.Sanitize(string.Join(", ", timing.Select(f => f.Text?.Trim()).Where(t => !string.IsNullOrWhiteSpace(t))));

                if (!string.IsNullOrWhiteSpace(timingText))
                {
                    result = !string.IsNullOrWhiteSpace(result)
                        ? $"{result}<br /><strong>Timing:</strong> {timingText}"
                        : $"<strong>Timing:</strong> {timingText}";
                }
            }

            return result;
        }

        public string FormatSwallowingOptionList(List<SwallowingOptionModel> options, bool showOtherText = true)
        {
            if (options == null || !options.Any())
                return string.Empty;

            var formattedOptions = new List<string>();
            foreach (var option in options)
            {
                if (!string.IsNullOrWhiteSpace(option.Text))
                {
                    // If this is an "Other" option and showOtherText is false, just show the other text
                    if (!showOtherText && option.Text.StartsWith("Other:", StringComparison.OrdinalIgnoreCase))
                    {
                        var otherText = option.Text.Substring(6).Trim(); // Remove "Other:" prefix
                        if (!string.IsNullOrWhiteSpace(otherText))
                        {
                            formattedOptions.Add(otherText);
                        }
                    }
                    else
                    {
                        formattedOptions.Add(option.Text.Trim());
                    }
                }
            }

            return string.Join(", ", formattedOptions);
        }

        // Visibility Properties
        public bool ShowEvaluationTypeSection => ShowClinicalDysphagiaEvaluation || ShowVideofluoroscopicSection || ShowFlexibleEndoscopicSection;

        public bool ShowClinicalDysphagiaEvaluation => ClinicialDysphagiaEvaluation == true;

        public bool ShowVideofluoroscopicSection => VideofluoroscopicFlexibleEndoscopic == 1;

        public bool ShowFlexibleEndoscopicSection => VideofluoroscopicFlexibleEndoscopic == 2;

        public bool ShowLiquidsTable => 
            LiquidCupThin || LiquidCupNectar || LiquidCupHoney || LiquidCupPudding || LiquidCupOther ||
            LiquidSpoonThin || LiquidSpoonNectar || LiquidSpoonHoney || LiquidSpoonPudding || LiquidSpoonOther ||
            LiquidStrawThin || LiquidStrawNectar || LiquidStrawHoney || LiquidStrawPudding || LiquidStrawOther ||
            LiquidSelfFedThin || LiquidSelfFedNectar || LiquidSelfFedHoney || LiquidSelfFedPudding || LiquidSelfFedOther ||
            LiquidFedByExaminerThin || LiquidFedByExaminerNectar || LiquidFedByExaminerHoney || LiquidFedByExaminerPudding || LiquidFedByExaminerOther ||
            LiquidOtherThin || LiquidOtherNectar || LiquidOtherHoney || LiquidOtherPudding || LiquidOtherOther ||
            (LiquidThinAmount?.Any() ?? false) || (LiquidNectarAmount?.Any() ?? false) || (LiquidHoneyAmount?.Any() ?? false) || (LiquidPuddingAmount?.Any() ?? false) || (LiquidOtherAmount?.Any() ?? false) ||
            LiquidThinEightPointScore.HasValue || LiquidHoneyEightPointScore.HasValue || LiquidNectarEightPointScore.HasValue ||
            LiquidPuddingEightPointScore.HasValue || LiquidOtherEightPointScore.HasValue ||
            LiquidThinLaryngealPenetration.HasValue || LiquidNectarLaryngealPenetration.HasValue || LiquidHoneyLaryngealPenetration.HasValue ||
            LiquidPuddingLaryngealPenetration.HasValue || LiquidOtherLaryngealPenetration.HasValue ||
            LiquidThinAspiration.HasValue || LiquidNectarAspiration.HasValue || LiquidHoneyAspiration.HasValue ||
            LiquidPuddingAspiration.HasValue || LiquidOtherAspiration.HasValue || !string.IsNullOrWhiteSpace(LiquidBehavioralReponseComments);

        public bool ShowLiquidStrategiesAttempted => 
            (LiquidStrategiesAttemptedNone.HasValue && LiquidStrategiesAttemptedNone.Value) ||
            (LiquidStrategiesAttemptedUnableToFollowStrategies.HasValue && LiquidStrategiesAttemptedUnableToFollowStrategies.Value) ||
            (LiquidStrategiesAttempted?.Any() ?? false);

        public bool ShowLiquidStrategiesSection => 
            ShowLiquidStrategiesAttempted || !string.IsNullOrWhiteSpace(LiquidStrategiesAttemptedComments);

        public bool ShowLiquidOralPhase => 
            (LiquidImpairmentsNoted?.Any() ?? false) || (LiquidObservations?.Any() ?? false) || !string.IsNullOrWhiteSpace(LiquidOralPhaseComments);

        public bool ShowLiquidPharyngealPhase => 
            (LiquidInitiationOfSwallow?.Any() ?? false) || !string.IsNullOrWhiteSpace(LiquidLaryngealExcursion) ||
            !string.IsNullOrWhiteSpace(LiquidVelopharyngealClosureCoordination) || LiquidVallecularPooling.HasValue || LiquidVallecularStasis.HasValue ||
            LiquidPyriformSinusPooling.HasValue || LiquidPyriformSinusStasis.HasValue || !string.IsNullOrWhiteSpace(LiquidCricopharyngealOpening) ||
            !string.IsNullOrWhiteSpace(LiquidPharyngealSqueeze) || !string.IsNullOrWhiteSpace(LiquidPharyngealPhaseComments);

        public bool ShowLiquidUpperEsophagealPhase =>
            LiquidResidue.HasValue || LiquidRetrogradeFlow.HasValue || LiquidNotScreened.HasValue || LiquidReflux.HasValue ||
            !string.IsNullOrWhiteSpace(LiquidUpperEsophagealPhaseComments);

        public bool ShowLiquidClinicalFindings => 
            ShowLiquidOralPhase || ShowLiquidPharyngealPhase || ShowLiquidUpperEsophagealPhase;

        public bool ShowLiquidsSection => 
            ShowLiquidsTable || ShowLiquidStrategiesSection || ShowLiquidClinicalFindings || !string.IsNullOrWhiteSpace(SwallowingLiquidComments);

        public bool ShowSolidsTable => 
            SolidForkSpoonRegular || SolidForkSpoonMechanical || SolidForkSpoonMechanicalSoft || SolidForkSpoonChopped || SolidForkSpoonMinced || SolidForkSpoonPureed || SolidForkSpoonOther ||
            SolidStrawRegular || SolidStrawMechanical || SolidStrawMechanicalSoft || SolidStrawChopped || SolidStrawOther || SolidStrawPureed || SolidStrawMinced ||
            SolidSelfFedRegular || SolidSelfFedMechanical || SolidSelfFedMechanicalSoft || SolidSelfFedChopped || SolidSelfFedOther || SolidSelfFedMinced || SolidSelfFedPureed ||
            SolidFedByExaminerRegular || SolidFedByExaminerMechanical || SolidFedByExaminerMechanicalSoft || SolidFedByExaminerChopped || SolidFedByExaminerOther || SolidFedByExaminerMinced || SolidFedByExaminerPureed ||
            SolidOtherRegular || SolidOtherMechanical || SolidOtherMechanicalSoft || SolidOtherChopped || SolidOtherOther || SolidOtherMinced || SolidOtherPureed ||
            (SolidRegularAmount?.Any() ?? false) || (SolidMechanicalAmount?.Any() ?? false) || (SolidMechanicalSoftAmount?.Any() ?? false) || (SolidChoppedAmount?.Any() ?? false) || (SolidOtherAmount?.Any() ?? false) || (SolidMincedAmount?.Any() ?? false) || (SolidPureedAmount?.Any() ?? false) ||
            SolidRegularEightPointScore.HasValue || SolidMechanicalSoftEightPointScore.HasValue || SolidMechanicalEightPointScore.HasValue ||
            SolidChoppedEightPointScore.HasValue || SolidOtherEightPointScore.HasValue || SolidMincedEightPointScore.HasValue || SolidPureedEightPointScore.HasValue ||
            SolidRegularLaryngealPenetration.HasValue || SolidMechanicalLaryngealPenetration.HasValue || SolidMechanicalSoftLaryngealPenetration.HasValue ||
            SolidChoppedLaryngealPenetration.HasValue || SolidOtherLaryngealPenetration.HasValue ||
            SolidMincedLaryngealPenetration.HasValue || SolidPureedLaryngealPenetration.HasValue ||
            SolidRegularAspiration.HasValue || SolidMechanicalAspiration.HasValue || SolidMechanicalSoftAspiration.HasValue ||
            SolidMincedAspiration.HasValue || SolidPureedAspiration.HasValue || 
            SolidChoppedAspiration.HasValue || SolidOtherAspiration.HasValue || !string.IsNullOrWhiteSpace(SolidBehavioralReponseComments);

        public bool ShowSolidStrategiesAttempted => 
            (SolidStrategiesAttemptedNone.HasValue && SolidStrategiesAttemptedNone.Value) ||
            (SolidStrategiesAttemptedUnableToFollowStrategies.HasValue && SolidStrategiesAttemptedUnableToFollowStrategies.Value) ||
            (SolidStrategiesAttempted?.Any() ?? false);

        public bool ShowSolidStrategiesSection => 
            ShowSolidStrategiesAttempted || !string.IsNullOrWhiteSpace(SolidStrategiesAttemptedComments);

        public bool ShowSolidOralPhase => 
            (SolidImpairmentsNoted?.Any() ?? false) || (SolidObservations?.Any() ?? false) || !string.IsNullOrWhiteSpace(SolidOralPhaseComments);

        public bool ShowSolidPharyngealPhase => 
            (SolidInitiationOfSwallow?.Any() ?? false) || !string.IsNullOrWhiteSpace(SolidLaryngealExcursion) ||
            !string.IsNullOrWhiteSpace(SolidVelopharyngealClosureCoordination) || SolidVallecularPooling.HasValue || SolidVallecularStasis.HasValue ||
            SolidPyriformSinusPooling.HasValue || SolidPyriformSinusStasis.HasValue || !string.IsNullOrWhiteSpace(SolidCricopharyngealOpening) ||
            !string.IsNullOrWhiteSpace(SolidPharyngealSqueeze) || !string.IsNullOrWhiteSpace(SolidPharyngealPhaseComments);

        public bool ShowSolidUpperEsophagealPhase =>
            SolidResidue.HasValue || SolidRetrogradeFlow.HasValue || SolidNotScreened.HasValue || SolidReflux.HasValue ||
            !string.IsNullOrWhiteSpace(SolidUpperEsophagealPhaseComments);

        public bool ShowSolidClinicalFindings => 
            ShowSolidOralPhase || ShowSolidPharyngealPhase || ShowSolidUpperEsophagealPhase;

        public bool ShowSolidsSection => 
            ShowSolidsTable || ShowSolidStrategiesSection || ShowSolidClinicalFindings || !string.IsNullOrWhiteSpace(SwallowingSolidComments);

        public SwallowingDocumentModel()
        {
            PositionExam = new List<SwallowingOptionModel>();
            PositionStudy = new List<SwallowingOptionModel>();
            LiquidThinAmount = new List<SwallowingOptionModel>();
            LiquidNectarAmount = new List<SwallowingOptionModel>();
            LiquidHoneyAmount = new List<SwallowingOptionModel>();
            LiquidPuddingAmount = new List<SwallowingOptionModel>();
            LiquidOtherAmount = new List<SwallowingOptionModel>();
            LiquidStrategiesAttempted = new List<SwallowingOptionModel>();
            LiquidImpairmentsNoted = new List<SwallowingOptionModel>();
            LiquidObservations = new List<SwallowingOptionModel>();
            LiquidInitiationOfSwallow = new List<SwallowingOptionModel>();
            LiquidThinLaryngealPenetrationResponse = new List<SwallowingOptionModel>();
            LiquidNectarLaryngealPenetrationResponse = new List<SwallowingOptionModel>();
            LiquidHoneyLaryngealPenetrationResponse = new List<SwallowingOptionModel>();
            LiquidPuddingLaryngealPenetrationResponse = new List<SwallowingOptionModel>();
            LiquidOtherLaryngealPenetrationResponse = new List<SwallowingOptionModel>();
            LiquidThinLaryngealPenetrationTiming = new List<SwallowingOptionModel>();
            LiquidNectarLaryngealPenetrationTiming = new List<SwallowingOptionModel>();
            LiquidHoneyLaryngealPenetrationTiming = new List<SwallowingOptionModel>();
            LiquidPuddingLaryngealPenetrationTiming = new List<SwallowingOptionModel>();
            LiquidOtherLaryngealPenetrationTiming = new List<SwallowingOptionModel>();
            LiquidThinAspirationResponse = new List<SwallowingOptionModel>();
            LiquidNectarAspirationResponse = new List<SwallowingOptionModel>();
            LiquidHoneyAspirationResponse = new List<SwallowingOptionModel>();
            LiquidPuddingAspirationResponse = new List<SwallowingOptionModel>();
            LiquidOtherAspirationResponse = new List<SwallowingOptionModel>();
            LiquidThinAspirationTiming = new List<SwallowingOptionModel>();
            LiquidNectarAspirationTiming = new List<SwallowingOptionModel>();
            LiquidHoneyAspirationTiming = new List<SwallowingOptionModel>();
            LiquidPuddingAspirationTiming = new List<SwallowingOptionModel>();
            LiquidOtherAspirationTiming = new List<SwallowingOptionModel>();

            SolidRegularAmount = new List<SwallowingOptionModel>();
            SolidMechanicalAmount = new List<SwallowingOptionModel>();
            SolidMechanicalSoftAmount = new List<SwallowingOptionModel>();
            SolidChoppedAmount = new List<SwallowingOptionModel>();
            SolidMincedAmount = new List<SwallowingOptionModel>();
            SolidPureedAmount = new List<SwallowingOptionModel>();
            SolidOtherAmount = new List<SwallowingOptionModel>();
            SolidRegularLaryngealPenetrationResponse = new List<SwallowingOptionModel>();
            SolidMechanicalLaryngealPenetrationResponse = new List<SwallowingOptionModel>();
            SolidMechanicalSoftLaryngealPenetrationResponse = new List<SwallowingOptionModel>();
            SolidChoppedLaryngealPenetrationResponse = new List<SwallowingOptionModel>();
            SolidMincedLaryngealPenetrationResponse = new List<SwallowingOptionModel>();
            SolidPureedLaryngealPenetrationResponse = new List<SwallowingOptionModel>();
            SolidOtherLaryngealPenetrationResponse = new List<SwallowingOptionModel>();
            SolidRegularLaryngealPenetrationTiming = new List<SwallowingOptionModel>();
            SolidMechanicalLaryngealPenetrationTiming = new List<SwallowingOptionModel>();
            SolidMechanicalSoftLaryngealPenetrationTiming = new List<SwallowingOptionModel>();
            SolidChoppedLaryngealPenetrationTiming = new List<SwallowingOptionModel>();
            SolidMincedLaryngealPenetrationTiming = new List<SwallowingOptionModel>();
            SolidPureedLaryngealPenetrationTiming = new List<SwallowingOptionModel>();
            SolidOtherLaryngealPenetrationTiming = new List<SwallowingOptionModel>();
            SolidRegularAspirationResponse = new List<SwallowingOptionModel>();
            SolidMechanicalAspirationResponse = new List<SwallowingOptionModel>();
            SolidMechanicalSoftAspirationResponse = new List<SwallowingOptionModel>();
            SolidChoppedAspirationResponse = new List<SwallowingOptionModel>();
            SolidMincedAspirationResponse = new List<SwallowingOptionModel>();
            SolidPureedAspirationResponse = new List<SwallowingOptionModel>();
            SolidOtherAspirationResponse = new List<SwallowingOptionModel>();
            SolidRegularAspirationTiming = new List<SwallowingOptionModel>();
            SolidMechanicalAspirationTiming = new List<SwallowingOptionModel>();
            SolidMechanicalSoftAspirationTiming = new List<SwallowingOptionModel>();
            SolidChoppedAspirationTiming = new List<SwallowingOptionModel>();
            SolidMincedAspirationTiming = new List<SwallowingOptionModel>();
            SolidPureedAspirationTiming = new List<SwallowingOptionModel>();
            SolidOtherAspirationTiming = new List<SwallowingOptionModel>();
            SolidStrategiesAttempted = new List<SwallowingOptionModel>();
            SolidImpairmentsNoted = new List<SwallowingOptionModel>();
            SolidObservations = new List<SwallowingOptionModel>();
            SolidInitiationOfSwallow = new List<SwallowingOptionModel>();
        }
    }

    public class SwallowingOptionModel
    {
        public int? OptionId { get; set; }
        public int? ParentInstanceId { get; set; }
        public int? Code { get; set; }
        public string Text { get; set; }
    }
}