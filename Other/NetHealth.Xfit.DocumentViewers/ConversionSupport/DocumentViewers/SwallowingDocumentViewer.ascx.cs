using System;
using System.Collections.Generic;
using System.Linq;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;
using WebUtils = NetHealth.WoundExpert.DocumentUtilities.Web.Utilities;

public partial class DocumentViewers_SwallowingDocumentViewer : DocumentViewer<SwallowingDocument>
{
    public override void RenderViewer()
    {
        BindLabels();
        HideAnswers();
    }

    private void BindLabels()
    {
        #region Evaluation Type

        if (Document.ClinicialDysphagiaEvaluation == true)
        {
            if (Document.PositionExam.Any())
            {
                spnPositionExam.Text = Document.PositionExam.Aggregate("Position during exam: ",
                    (current, pos) => current + pos.Text + ", ").Trim().TrimEnd(',');
            }
        }

        if (Document.VideofluoroscopicFlexibleEndoscopic == 1)
        {
            if (Document.TimeOut.HasValue)
            {
                lblVideofluoroscopicTimeOut.Text = Formatting.NullableBoolToYesNo(Document.TimeOut);
            }

            if (Document.ProceduralPain.HasValue)
            {
                lblVideofluoroscopicProceduralPain.Text = WebUtils.GetPainValue(Document.ProceduralPain, false, false);
            }

            if (Document.PostProceduralPain.HasValue)
            {
                lblVideofluoroscopicPostProceduralPain.Text = WebUtils.GetPainValue(Document.PostProceduralPain, false, false);
            }

            if (Document.Tolerated.HasValue)
            {
                lblVideofluoroscopicTolerated.Text = Document.Tolerated.Value == 1 ? "tolerated well" : "not tolerated well";
            }

            if (Document.TimeOutComments.HasValue())
            {
                lblVideofluoroscopicTimeOutComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.TimeOutComments).Sanitize();
            }


            if (Document.PositionStudy.Any())
            {
                spnPositionStudy.Text = Document.PositionStudy.Aggregate("Position during study: ",
                    (current, pos) => current + pos.Text + ", ").Trim().TrimEnd(',');
            }

        }

        if (Document.VideofluoroscopicFlexibleEndoscopic == 2)
        {
            if (Document.TimeOut.HasValue)
            {
                lblFlexibleEndoscopicTimeOut.Text = Formatting.NullableBoolToYesNo(Document.TimeOut);
            }

            if (Document.ProceduralPain.HasValue)
            {
                lblFlexibleEndoscopicProceduralPain.Text = WebUtils.GetPainValue(Document.ProceduralPain, false, false);
            }

            if (Document.PostProceduralPain.HasValue)
            {
                lblFlexibleEndoscopicPostProceduralPain.Text = WebUtils.GetPainValue(Document.PostProceduralPain, false, false);
            }

            if (Document.Tolerated.HasValue)
            {
                lblFlexibleEndoscopicTolerated.Text = Document.Tolerated.Value == 1 ? "tolerated well" : "not tolerated well";
            }

            if (Document.TimeOutComments.HasValue())
            {
                lblFlexibleEndoscopicTimeOutComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.TimeOutComments).Sanitize();
            }

            
            if (Document.ScopeLeft.HasValue || Document.ScopeRight.HasValue)
            {
                var scope = string.Empty;
                if (Document.ScopeLeft.HasValue)
                {
                    scope = "left nasal passage";
                }
                if (Document.ScopeRight.HasValue)
                {
                    scope = scope.HasValue() ? scope + " and right nasal passage" : "right nasal passage";
                }

                lblScope.Text = scope;
            }

            if (Document.Anesthesia.HasValue)
            {
                lblAnesthesia.Text = Formatting.NullableBoolToYesNo(Document.Anesthesia);
            }

            if (Document.AnesthesiaType.HasValue())
            {
                lblAnesthesiaType.Text = Document.AnesthesiaType.Sanitize();
            }

            if (Document.AnesthesiaAdministered.HasValue)
            {
                lblAnesthesiaAdministered.Text = Document.AnesthesiaAdministered.Value == 1 ? "Topical" : "Spray";
            }

            if (Document.AnesthesiaNasalLeft.HasValue || Document.AnesthesiaNasalRight.HasValue)
            {
                var passage = string.Empty;
                if (Document.AnesthesiaNasalLeft.HasValue)
                {
                    passage = "left";
                }
                if (Document.AnesthesiaNasalRight.HasValue)
                {
                    passage = passage.HasValue() ? passage + " and right" : "right";
                }

                lblAnesthesiaNasalPassage.Text = passage;
            }

        }

        #endregion

        #region Liquids

        lblLiquidThinMethod.Text = Formatting.CheckboxAnswers(
            Document.LiquidCupThin,"Cup",
            Document.LiquidSpoonThin,"Spoon",
            Document.LiquidStrawThin,"Straw",
            Document.LiquidSelfFedThin,"Self-fed",
            Document.LiquidFedByExaminerThin, "Fed by Examiner",
            Document.LiquidOtherThin, Formatting.ReplaceLineBreaksForHTML(Document.LiquidOtherThinText).Sanitize()
        );

        lblLiquidNectarMethod.Text = Formatting.CheckboxAnswers(
            Document.LiquidCupNectar, "Cup",
            Document.LiquidSpoonNectar, "Spoon",
            Document.LiquidStrawNectar, "Straw",
            Document.LiquidSelfFedNectar, "Self-fed",
            Document.LiquidFedByExaminerNectar, "Fed by Examiner",
            Document.LiquidOtherNectar, Formatting.ReplaceLineBreaksForHTML(Document.LiquidOtherNectarText).Sanitize()
        );

        lblLiquidHoneyMethod.Text = Formatting.CheckboxAnswers(
            Document.LiquidCupHoney, "Cup",
            Document.LiquidSpoonHoney, "Spoon",
            Document.LiquidStrawHoney, "Straw",
            Document.LiquidSelfFedHoney, "Self-fed",
            Document.LiquidFedByExaminerHoney, "Fed by Examiner",
            Document.LiquidOtherHoney, Formatting.ReplaceLineBreaksForHTML(Document.LiquidOtherHoneyText).Sanitize()
        );

        lblLiquidPuddingMethod.Text = Formatting.CheckboxAnswers(
            Document.LiquidCupPudding, "Cup",
            Document.LiquidSpoonPudding, "Spoon",
            Document.LiquidStrawPudding, "Straw",
            Document.LiquidSelfFedPudding, "Self-fed",
            Document.LiquidFedByExaminerPudding, "Fed by Examiner",
            Document.LiquidOtherPudding, Formatting.ReplaceLineBreaksForHTML(Document.LiquidOtherPuddingText).Sanitize()
        );

        lblLiquidOtherMethod.Text = Formatting.CheckboxAnswers(
            Document.LiquidCupOther, Formatting.ReplaceLineBreaksForHTML(Document.LiquidCupOtherText).Sanitize(),
            Document.LiquidSpoonOther, Formatting.ReplaceLineBreaksForHTML(Document.LiquidSpoonOtherText).Sanitize(),
            Document.LiquidStrawOther, Formatting.ReplaceLineBreaksForHTML(Document.LiquidStrawOtherText).Sanitize(),
            Document.LiquidSelfFedOther, Formatting.ReplaceLineBreaksForHTML(Document.LiquidSelfFedOtherText).Sanitize(),
            Document.LiquidFedByExaminerOther, Formatting.ReplaceLineBreaksForHTML(Document.LiquidFedByExaminerOtherText).Sanitize(),
            Document.LiquidOtherOther, Formatting.ReplaceLineBreaksForHTML(Document.LiquidOtherConsistencyText).Sanitize(),
            Document.LiquidOtherOther, Formatting.ReplaceLineBreaksForHTML(Document.LiquidOtherOtherText).Sanitize()
        );

        lblLiquidThinAmount.Text = string.Join(", ", Document.LiquidThinAmount.Select(f => f.Text.Sanitize()).ToList());
        lblLiquidNectarAmount.Text = string.Join(", ", Document.LiquidNectarAmount.Select(f => f.Text.Sanitize()).ToList());
        lblLiquidHoneyAmount.Text = string.Join(", ", Document.LiquidHoneyAmount.Select(f => f.Text.Sanitize()).ToList());
        lblLiquidPuddingAmount.Text = string.Join(", ", Document.LiquidPuddingAmount.Select(f => f.Text.Sanitize()).ToList());
        lblLiquidOtherAmount.Text = string.Join(", ", Document.LiquidOtherAmount.Select(f => f.Text.Sanitize()).ToList());

        lblLiquidThinScore.Text = FormatPenetrationAspriationScale(Document.LiquidThinEightPointScore);
        lblLiquidNectarScore.Text = FormatPenetrationAspriationScale(Document.LiquidNectarEightPointScore);
        lblLiquidHoneyScore.Text = FormatPenetrationAspriationScale(Document.LiquidHoneyEightPointScore);
        lblLiquidPuddingScore.Text = FormatPenetrationAspriationScale(Document.LiquidPuddingEightPointScore);
        lblLiquidOtherScore.Text = FormatPenetrationAspriationScale(Document.LiquidOtherEightPointScore);

        //TEST HIDING COLUMNS ONLY
        //tblLiquidTest.ColumnsShowHide(false, 4, 5);

        lblLiquidThinLaryngeal.Text = FormatSwallowingOption(Document.LiquidThinLaryngealPenetrationResponse, Document.LiquidThinLaryngealPenetrationTiming);
        lblLiquidNectarLaryngeal.Text = FormatSwallowingOption(Document.LiquidNectarLaryngealPenetrationResponse, Document.LiquidNectarLaryngealPenetrationTiming);
        lblLiquidHoneyLaryngeal.Text = FormatSwallowingOption(Document.LiquidHoneyLaryngealPenetrationResponse, Document.LiquidHoneyLaryngealPenetrationTiming);
        lblLiquidPuddingLaryngeal.Text = FormatSwallowingOption(Document.LiquidPuddingLaryngealPenetrationResponse, Document.LiquidPuddingLaryngealPenetrationTiming);
        lblLiquidOtherLaryngeal.Text = FormatSwallowingOption(Document.LiquidOtherLaryngealPenetrationResponse, Document.LiquidOtherLaryngealPenetrationTiming);

        lblLiquidThinAspiration.Text = FormatSwallowingOption(Document.LiquidThinAspirationResponse, Document.LiquidThinAspirationTiming);
        lblLiquidNectarAspiration.Text = FormatSwallowingOption(Document.LiquidNectarAspirationResponse, Document.LiquidNectarAspirationTiming);
        lblLiquidHoneyAspiration.Text = FormatSwallowingOption(Document.LiquidHoneyAspirationResponse, Document.LiquidHoneyAspirationTiming);
        lblLiquidPuddingAspiration.Text = FormatSwallowingOption(Document.LiquidPuddingAspirationResponse, Document.LiquidPuddingAspirationTiming);
        lblLiquidOtherAspiration.Text = FormatSwallowingOption(Document.LiquidOtherAspirationResponse, Document.LiquidOtherAspirationTiming);

        if (Document.LiquidBehavioralReponseComments.HasValue())
            lblLiquidBehavioralReponseComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.LiquidBehavioralReponseComments).Sanitize();

        if (Document.LiquidStrategiesAttemptedNone.HasValue && Document.LiquidStrategiesAttemptedNone.Value)
            lblLiquidStrategiesAttempted.Text = "None";
        else if (Document.LiquidStrategiesAttemptedUnableToFollowStrategies.HasValue && Document.LiquidStrategiesAttemptedUnableToFollowStrategies.Value)
            lblLiquidStrategiesAttempted.Text = "Unable to Follow Strategies";
        else
            lblLiquidStrategiesAttempted.Text = string.Join(", ", Document.LiquidStrategiesAttempted.Select(f => f.Text.Sanitize()).ToList());

        if (Document.LiquidStrategiesAttemptedComments.HasValue())
            lblLiquidStrategiesAttemptedComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.LiquidStrategiesAttemptedComments).Sanitize();


        lblLiquidImpairmentsNoted.Text = string.Join(", ", Document.LiquidImpairmentsNoted.Select(f => f.Text.Sanitize()).ToList());
        lblLiquidObservations.Text = string.Join(", ", Document.LiquidObservations.Select(f => f.Text.Sanitize()).ToList());
        if (Document.LiquidOralPhaseComments.HasValue())
            lblLiquidOralPhaseComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.LiquidOralPhaseComments).Sanitize();

        lblLiquidVallecular.Text = Formatting.CheckboxAnswers(
            Document.LiquidVallecularPooling,"Pooling",
            Document.LiquidVallecularStasis, "Stasis"
            );

        lblLiquidPyriformSinus.Text = Formatting.CheckboxAnswers(
            Document.LiquidPyriformSinusPooling, "Pooling",
            Document.LiquidPyriformSinusStasis, "Stasis"
            );

        if (Document.LiquidCricopharyngealOpening.HasValue())
            lblLiquidCricopharyngealOpening.Text = Formatting.ReplaceLineBreaksForHTML(Document.LiquidCricopharyngealOpening).Sanitize();

        if (Document.LiquidPharyngealSqueeze.HasValue())
            lblLiquidPharyngealSqueeze.Text = Formatting.ReplaceLineBreaksForHTML(Document.LiquidPharyngealSqueeze).Sanitize();


        // Pharyngeal Phase - Swallowing
        lblLiquidInitiationofSwallow.Text = string.Join(", ", Document.LiquidInitiationOfSwallow.Select(f => f.Text.Sanitize()).ToList());
        if (Document.LiquidLaryngealExcursion.HasValue())
            lblLiquidLaryngealExcursion.Text = Formatting.ReplaceLineBreaksForHTML(Document.LiquidLaryngealExcursion).Sanitize();
        if (Document.LiquidVelopharyngealClosureCoordination.HasValue())
            lblLiquidVelopharyngealClosure.Text = Formatting.ReplaceLineBreaksForHTML(Document.LiquidVelopharyngealClosureCoordination).Sanitize();
        
        if (Document.LiquidPharyngealPhaseComments.HasValue())
            lblLiquidPharyngealPhaseComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.LiquidPharyngealPhaseComments).Sanitize();


        // Upper Esphageal Phase 

        lblLiquidUpperEsophagealPhase.Text = Formatting.CheckboxAnswers(
            Document.LiquidResidue, "Residue",
            Document.LiquidRetrogradeFlow, "Retrograde Flow",
            Document.LiquidNotScreened, "Not Screened"
            );

        if (Document.LiquidReflux.HasValue)
        {
            lblLiquidReflux.Text = Formatting.CheckboxAnswers(
                Document.LiquidReflux.Value == 1, "Not Present",
                Document.LiquidReflux.Value == 2, "Not Observed",
                Document.LiquidReflux.Value == 3, "Present"
            );
            
            var feeding = Formatting.CheckboxAnswers(
                    Document.LiquidRefluxPresentDuringFeeding, "During Feeding",
                    Document.LiquidRefluxPresentAfterFeeding, "After Feeding"
                );
            if (feeding.HasValue())
                lblLiquidReflux.Text += " - " + feeding;
        }

        if (Document.LiquidUpperEsophagealPhaseComments.HasValue())
            lblLiquidUpperEsophagealPhaseComments.Text =
                Formatting.ReplaceLineBreaksForHTML(Document.LiquidUpperEsophagealPhaseComments).Sanitize();

        if (Document.SwallowingLiquidComments.HasValue())
            lblSwallowingLiquidsComments.Text =
                Formatting.ReplaceLineBreaksForHTML(Document.SwallowingLiquidComments).Sanitize();

        #endregion

        #region Solids

        lblSolidRegularMethod.Text = Formatting.CheckboxAnswers(
            Document.SolidForkSpoonRegular, "Fork/Spoon",
            Document.SolidStrawRegular, "Straw",
            Document.SolidSelfFedRegular, "Self-fed",
            Document.SolidFedByExaminerRegular, "Fed by Examiner",
            Document.SolidOtherRegular, Formatting.ReplaceLineBreaksForHTML(Document.SolidOtherRegularText).Sanitize()
        );

        lblSolidMechanicalMethod.Text = Formatting.CheckboxAnswers(
            Document.SolidForkSpoonMechanical, "Fork/Spoon",
            Document.SolidStrawMechanical, "Straw",
            Document.SolidSelfFedMechanical, "Self-fed",
            Document.SolidFedByExaminerMechanical, "Fed by Examiner",
            Document.SolidOtherMechanical, Formatting.ReplaceLineBreaksForHTML(Document.SolidOtherMechanicalText).Sanitize()
        );

        lblSolidMechanicalSoftMethod.Text = Formatting.CheckboxAnswers(
            Document.SolidForkSpoonMechanicalSoft, "Fork/Spoon",
            Document.SolidStrawMechanicalSoft, "Straw",
            Document.SolidSelfFedMechanicalSoft, "Self-fed",
            Document.SolidFedByExaminerMechanicalSoft, "Fed by Examiner",
            Document.SolidOtherMechanicalSoft, Formatting.ReplaceLineBreaksForHTML(Document.SolidOtherMechanicalSoftText).Sanitize()
        );

        lblSolidChoppedMethod.Text = Formatting.CheckboxAnswers(
            Document.SolidForkSpoonChopped, "Fork/Spoon",
            Document.SolidStrawChopped, "Straw",
            Document.SolidSelfFedChopped, "Self-fed",
            Document.SolidFedByExaminerChopped, "Fed by Examiner",
            Document.SolidOtherChopped, Formatting.ReplaceLineBreaksForHTML(Document.SolidOtherChoppedText).Sanitize()
        );

        lblSolidMincedMethod.Text = Formatting.CheckboxAnswers(
            Document.SolidForkSpoonMinced, "Fork/Spoon",
            Document.SolidStrawMinced, "Straw",
            Document.SolidSelfFedMinced, "Self-fed",
            Document.SolidFedByExaminerMinced, "Fed by Examiner",
            Document.SolidOtherMinced, Formatting.ReplaceLineBreaksForHTML(Document.SolidOtherMincedText).Sanitize()
        );

        lblSolidPureedMethod.Text = Formatting.CheckboxAnswers(
            Document.SolidForkSpoonPureed, "Fork/Spoon",
            Document.SolidStrawPureed, "Straw",
            Document.SolidSelfFedPureed, "Self-fed",
            Document.SolidFedByExaminerPureed, "Fed by Examiner",
            Document.SolidOtherPureed, Formatting.ReplaceLineBreaksForHTML(Document.SolidOtherPureedText).Sanitize()
        );
        lblSolidOtherMethod.Text = Formatting.CheckboxAnswers(
            Document.SolidForkSpoonOther, Formatting.ReplaceLineBreaksForHTML(Document.SolidForkSpoonOtherText).Sanitize(),
            Document.SolidStrawOther, Formatting.ReplaceLineBreaksForHTML(Document.SolidStrawOtherText).Sanitize(),
            Document.SolidSelfFedOther, Formatting.ReplaceLineBreaksForHTML(Document.SolidSelfFedOtherText).Sanitize(),
            Document.SolidFedByExaminerOther, Formatting.ReplaceLineBreaksForHTML(Document.SolidFedByExaminerOtherText).Sanitize(),
            Document.SolidOtherOther, Formatting.ReplaceLineBreaksForHTML(Document.SolidOtherConsistencyText).Sanitize(),
            Document.SolidOtherOther, Formatting.ReplaceLineBreaksForHTML(Document.SolidOtherOtherText).Sanitize()
        );

        lblSolidRegularAmount.Text = string.Join(", ", Document.SolidRegularAmount.Select(f => f.Text.Sanitize()).ToList());
        lblSolidMechanicalAmount.Text = string.Join(", ", Document.SolidMechanicalAmount.Select(f => f.Text.Sanitize()).ToList());
        lblSolidMechanicalSoftAmount.Text = string.Join(", ", Document.SolidMechanicalSoftAmount.Select(f => f.Text.Sanitize()).ToList());
        lblSolidChoppedAmount.Text = string.Join(", ", Document.SolidChoppedAmount.Select(f => f.Text.Sanitize()).ToList());
        lblSolidMincedAmount.Text = string.Join(", ", Document.SolidMincedAmount.Select(f => f.Text.Sanitize()).ToList());
        lblSolidPureedAmount.Text = string.Join(", ", Document.SolidPureedAmount.Select(f => f.Text.Sanitize()).ToList());
        lblSolidOtherAmount.Text = string.Join(", ", Document.SolidOtherAmount.Select(f => f.Text.Sanitize()).ToList());

        lblSolidRegularScore.Text = FormatPenetrationAspriationScale(Document.SolidRegularEightPointScore);
        lblSolidMechanicalScore.Text = FormatPenetrationAspriationScale(Document.SolidMechanicalEightPointScore);
        lblSolidMechanicalSoftScore.Text = FormatPenetrationAspriationScale(Document.SolidMechanicalSoftEightPointScore);
        lblSolidChoppedScore.Text = FormatPenetrationAspriationScale(Document.SolidChoppedEightPointScore);
        lblSolidMincedScore.Text = FormatPenetrationAspriationScale(Document.SolidMincedEightPointScore);
        lblSolidPureedScore.Text = FormatPenetrationAspriationScale(Document.SolidPureedEightPointScore);
        lblSolidOtherScore.Text = FormatPenetrationAspriationScale(Document.SolidOtherEightPointScore);

        //TEST HIDING COLUMNS ONLY
        //tblSolidTest.ColumnsShowHide(false, 4, 5);

        lblSolidRegularLaryngeal.Text = FormatSwallowingOption(Document.SolidRegularLaryngealPenetrationResponse, Document.SolidRegularLaryngealPenetrationTiming);
        lblSolidMechanicalLaryngeal.Text = FormatSwallowingOption(Document.SolidMechanicalLaryngealPenetrationResponse, Document.SolidMechanicalLaryngealPenetrationTiming);
        lblSolidMechanicalSoftLaryngeal.Text = FormatSwallowingOption(Document.SolidMechanicalSoftLaryngealPenetrationResponse, Document.SolidMechanicalSoftLaryngealPenetrationTiming);
        lblSolidChoppedLaryngeal.Text = FormatSwallowingOption(Document.SolidChoppedLaryngealPenetrationResponse, Document.SolidChoppedLaryngealPenetrationTiming);
        lblSolidMincedLaryngeal.Text = FormatSwallowingOption(Document.SolidMincedLaryngealPenetrationResponse, Document.SolidMincedLaryngealPenetrationTiming);
        lblSolidPureedLaryngeal.Text = FormatSwallowingOption(Document.SolidPureedLaryngealPenetrationResponse, Document.SolidPureedLaryngealPenetrationTiming);
        lblSolidOtherLaryngeal.Text = FormatSwallowingOption(Document.SolidOtherLaryngealPenetrationResponse, Document.SolidOtherLaryngealPenetrationTiming);

        lblSolidRegularAspiration.Text = FormatSwallowingOption(Document.SolidRegularAspirationResponse, Document.SolidRegularAspirationTiming);
        lblSolidMechanicalAspiration.Text = FormatSwallowingOption(Document.SolidMechanicalAspirationResponse, Document.SolidMechanicalAspirationTiming);
        lblSolidMechanicalSoftAspiration.Text = FormatSwallowingOption(Document.SolidMechanicalSoftAspirationResponse, Document.SolidMechanicalSoftAspirationTiming);
        lblSolidChoppedAspiration.Text = FormatSwallowingOption(Document.SolidChoppedAspirationResponse, Document.SolidChoppedAspirationTiming);
        lblSolidMincedAspiration.Text = FormatSwallowingOption(Document.SolidMincedAspirationResponse, Document.SolidMincedAspirationTiming);
        lblSolidPureedAspiration.Text = FormatSwallowingOption(Document.SolidPureedAspirationResponse, Document.SolidPureedAspirationTiming);
        lblSolidOtherAspiration.Text = FormatSwallowingOption(Document.SolidOtherAspirationResponse, Document.SolidOtherAspirationTiming);


        if (Document.SolidBehavioralReponseComments.HasValue())
            lblSolidBehavioralReponseComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.SolidBehavioralReponseComments).Sanitize();

        if (Document.SolidStrategiesAttemptedNone.HasValue && Document.SolidStrategiesAttemptedNone.Value)
            lblSolidStrategiesAttempted.Text = "None";
        else if (Document.SolidStrategiesAttemptedUnableToFollowStrategies.HasValue && Document.SolidStrategiesAttemptedUnableToFollowStrategies.Value)
            lblSolidStrategiesAttempted.Text = "Unable to Follow Strategies";
        else
            lblSolidStrategiesAttempted.Text = string.Join(", ", Document.SolidStrategiesAttempted.Select(f => f.Text.Sanitize()).ToList());

        if (Document.SolidStrategiesAttemptedComments.HasValue())
            lblSolidStrategiesAttemptedComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.SolidStrategiesAttemptedComments).Sanitize();


        lblSolidImpairmentsNoted.Text = string.Join(", ", Document.SolidImpairmentsNoted.Select(f => f.Text.Sanitize()).ToList());
        lblSolidObservations.Text = string.Join(", ", Document.SolidObservations.Select(f => f.Text.Sanitize()).ToList());
        if (Document.SolidOralPhaseComments.HasValue())
            lblSolidOralPhaseComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.SolidOralPhaseComments).Sanitize();

        // Pharyngeal Phase - Swallowing
        List<string> temp = new List<string>();
        lblSolidInitiationofSwallow.Text = string.Join(", ", Document.SolidInitiationOfSwallow.Select(f => f.Text.Sanitize()).ToList());
        if (Document.SolidLaryngealExcursion.HasValue())
            lblSolidLaryngealExcursion.Text = Formatting.ReplaceLineBreaksForHTML(Document.SolidLaryngealExcursion).Sanitize();
        if (Document.SolidVelopharyngealClosureCoordination.HasValue())
            lblSolidVelopharyngealClosure.Text = Formatting.ReplaceLineBreaksForHTML(Document.SolidVelopharyngealClosureCoordination).Sanitize();
        if (Document.SolidVallecularPooling.HasValue && Document.SolidVallecularPooling.Value)
            temp.Add("Pooling");
        if (Document.SolidVallecularStasis.HasValue && Document.SolidVallecularStasis.Value)
            temp.Add("Stasis");
        lblSolidVallecular.Text = string.Join(", ", temp);
        temp.Clear();
        if (Document.SolidPyriformSinusPooling.HasValue && Document.SolidPyriformSinusPooling.Value)
            temp.Add("Pooling");
        if (Document.SolidPyriformSinusStasis.HasValue && Document.SolidPyriformSinusStasis.Value)
            temp.Add("Stasis");
        lblSolidPyriformSinus.Text = string.Join(", ", temp);
        temp.Clear();
        if (Document.SolidCricopharyngealOpening.HasValue())
            lblSolidCricopharyngealOpening.Text = Formatting.ReplaceLineBreaksForHTML(Document.SolidCricopharyngealOpening).Sanitize();
        if (Document.SolidPharyngealSqueeze.HasValue())
            lblSolidPharyngealSqueeze.Text = Formatting.ReplaceLineBreaksForHTML(Document.SolidPharyngealSqueeze).Sanitize();

        if (Document.SolidPharyngealPhaseComments.HasValue())
            lblSolidPharyngealPhaseComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.SolidPharyngealPhaseComments).Sanitize();

        // Upper Esphageal Phase 
        if (Document.SolidResidue.HasValue && Document.SolidResidue.Value)
            temp.Add("Residue");
        if (Document.SolidRetrogradeFlow.HasValue && Document.SolidRetrogradeFlow.Value)
            temp.Add("Retrograde Flow");
        if (Document.SolidNotScreened.HasValue && Document.SolidNotScreened.Value)
            temp.Add("Not Screened");
        lblSolidUpperEsophagealPhase.Text = string.Join(", ", temp);

        if(Document.SolidReflux.HasValue)
        {
            temp.Clear();
            if (Document.SolidReflux.Value == 1)
                temp.Add("Not Present");
            if (Document.SolidReflux.Value == 2)
                temp.Add("Not Observed");
            if (Document.SolidReflux.Value == 3)
                temp.Add("Present");

            lblSolidReflux.Text = string.Join(", ", temp);
            temp.Clear();
            if (Document.SolidRefluxPresentDuringFeeding.HasValue && Document.SolidRefluxPresentDuringFeeding.Value)
                temp.Add("During Feeding");
            if (Document.SolidRefluxPresentAfterFeeding.HasValue && Document.SolidRefluxPresentAfterFeeding.Value)
                temp.Add("After Feeding");
            if(temp.Any())
            lblSolidReflux.Text += " - " + string.Join(", ", temp);
        }

        if (Document.SolidUpperEsophagealPhaseComments.HasValue())
            lblSolidUpperEsophagealPhaseComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.SolidUpperEsophagealPhaseComments).Sanitize();

        if (Document.SwallowingSolidComments.HasValue())
            lblSwallowingSolidsComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.SwallowingSolidComments).Sanitize();
        #endregion

    }

    private void HideAnswers()
    {
        if (Document.ClinicialDysphagiaEvaluation == true)
        {
            divPositionExam.Visible = spnPositionExam.Text.HasValue();
        }
        else
        {
            divClinicialDysphagiaEvaluation.Visible = false;
        }

        if (Document.VideofluoroscopicFlexibleEndoscopic == 1)
        {
            divVideofluoroscopicTimeOut.Visible = lblVideofluoroscopicTimeOut.Text.HasValue();
            divVideofluoroscopicProceduralPain.Visible = lblVideofluoroscopicProceduralPain.Text.HasValue();
            divVideofluoroscopicPostProceduralPain.Visible = lblVideofluoroscopicPostProceduralPain.Text.HasValue();
            divVideofluoroscopicTolerated.Visible = lblVideofluoroscopicTolerated.Text.HasValue();
            divVideofluoroscopicTimeOutComments.Visible = lblVideofluoroscopicTimeOutComments.Text.HasValue();

            divPositionStudy.Visible = spnPositionStudy.Text.HasValue();
        }
        else
        {
            divVideofluoroscopic.Visible = false;
        }

        if (Document.VideofluoroscopicFlexibleEndoscopic == 2)
        {
            divFlexibleEndoscopicTimeOut.Visible = lblFlexibleEndoscopicTimeOut.Text.HasValue();
            divFlexibleEndoscopicProceduralPain.Visible = lblFlexibleEndoscopicProceduralPain.Text.HasValue();
            divFlexibleEndoscopicPostProceduralPain.Visible =
                lblFlexibleEndoscopicPostProceduralPain.Text.HasValue();
            divFlexibleEndoscopicTolerated.Visible = lblFlexibleEndoscopicTolerated.Text.HasValue();
            divFlexibleEndoscopicTimeOutComments.Visible = lblFlexibleEndoscopicTimeOutComments.Text.HasValue();

            divScope.Visible = lblScope.Text.HasValue();
            divAnesthesia.Visible = Document.Anesthesia.HasValue;
            divAnesthesiaDetails.Visible = Document.Anesthesia == true;
            divAnesthesiaType.Visible = lblAnesthesiaType.Text.HasValue();
            divAnesthesiaAdministered.Visible = lblAnesthesiaAdministered.Text.HasValue();
            divAnesthesiaNasalPassage.Visible = lblAnesthesiaNasalPassage.Text.HasValue();
        }
        else
        {
            divFlexibleEndoscopic.Visible = false;
        }

        divEvaluationType.Visible =
            divClinicialDysphagiaEvaluation.Visible ||
            divVideofluoroscopic.Visible ||
            divFlexibleEndoscopic.Visible;

        #region liquid
        divLiquidsTbl.Visible =
            Document.LiquidCupThin || Document.LiquidCupNectar || Document.LiquidCupHoney || Document.LiquidCupPudding || Document.LiquidCupOther ||
            Document.LiquidSpoonThin || Document.LiquidSpoonNectar || Document.LiquidSpoonHoney || Document.LiquidSpoonPudding || Document.LiquidSpoonOther ||
            Document.LiquidStrawThin || Document.LiquidStrawNectar || Document.LiquidStrawHoney || Document.LiquidStrawPudding || Document.LiquidStrawOther ||
            Document.LiquidSelfFedThin || Document.LiquidSelfFedNectar || Document.LiquidSelfFedHoney || Document.LiquidSelfFedPudding || Document.LiquidSelfFedOther ||
            Document.LiquidFedByExaminerThin || Document.LiquidFedByExaminerNectar || Document.LiquidFedByExaminerHoney || Document.LiquidFedByExaminerPudding || Document.LiquidFedByExaminerOther ||
            Document.LiquidOtherThin || Document.LiquidOtherNectar || Document.LiquidOtherHoney || Document.LiquidOtherPudding || Document.LiquidOtherOther ||
            Document.LiquidThinAmount.Any() || Document.LiquidNectarAmount.Any() || Document.LiquidHoneyAmount.Any() || Document.LiquidPuddingAmount.Any() || Document.LiquidOtherAmount.Any() ||
            Document.LiquidThinEightPointScore.HasValue || Document.LiquidHoneyEightPointScore.HasValue || Document.LiquidNectarEightPointScore.HasValue ||
            Document.LiquidPuddingEightPointScore.HasValue || Document.LiquidOtherEightPointScore.HasValue ||
            Document.LiquidThinLaryngealPenetration.HasValue || Document.LiquidNectarLaryngealPenetration.HasValue || Document.LiquidHoneyLaryngealPenetration.HasValue ||
            Document.LiquidPuddingLaryngealPenetration.HasValue || Document.LiquidOtherLaryngealPenetration.HasValue ||
            Document.LiquidThinAspiration.HasValue || Document.LiquidNectarAspiration.HasValue || Document.LiquidHoneyAspiration.HasValue ||
            Document.LiquidPuddingAspiration.HasValue || Document.LiquidOtherAspiration.HasValue || Document.LiquidBehavioralReponseComments.HasValue();


        divLiquidBehavioralReponseComments.Visible = Document.LiquidBehavioralReponseComments.HasValue();
        divLiquidStrategiesAttempted.Visible = lblLiquidStrategiesAttempted.Text.HasValue();
        divLiquidStrategiesAttemptedComments.Visible = lblLiquidStrategiesAttemptedComments.Text.HasValue();

        divLiquidStrategiesAttemptedHdr.Visible =
            divLiquidStrategiesAttempted.Visible ||
            divLiquidStrategiesAttemptedComments.Visible;

        divLiquidImpairmentsNoted.Visible = lblLiquidImpairmentsNoted.Text.HasValue();
        divLiquidObservations.Visible = lblLiquidObservations.Text.HasValue();
        divLiquidOralPhaseComments.Visible = lblLiquidOralPhaseComments.Text.HasValue();
        divLiquidOralPhaseSection.Visible =
            divLiquidImpairmentsNoted.Visible ||
            divLiquidObservations.Visible ||
            divLiquidOralPhaseComments.Visible;

        divLiquidInitiationofSwallow.Visible = lblLiquidInitiationofSwallow.Text.HasValue();
        divLiquidLaryngealExcursion.Visible = lblLiquidLaryngealExcursion.Text.HasValue();
        divLiquidVelopharyngealClosure.Visible = lblLiquidVelopharyngealClosure.Text.HasValue();
        divLiquidVallecular.Visible = lblLiquidVallecular.Text.HasValue();
        divLiquidPyriformSinus.Visible = lblLiquidPyriformSinus.Text.HasValue();
        divLiquidCricopharyngealOpening.Visible = lblLiquidCricopharyngealOpening.Text.HasValue();
        divLiquidPharyngealSqueeze.Visible = lblLiquidPharyngealSqueeze.Text.HasValue();
        divLiquidPharyngealPhaseComments.Visible = lblLiquidPharyngealPhaseComments.Text.HasValue();
        divLiquidPharyngealPhaseSection.Visible =
            divLiquidInitiationofSwallow.Visible ||
            divLiquidLaryngealExcursion.Visible ||
            divLiquidVelopharyngealClosure.Visible ||
            divLiquidVallecular.Visible ||
            divLiquidPyriformSinus.Visible ||
            divLiquidCricopharyngealOpening.Visible ||
            divLiquidPharyngealSqueeze.Visible ||
            divLiquidPharyngealPhaseComments.Visible;
        
        divLiquidUpperEsophagealPhase.Visible = lblLiquidUpperEsophagealPhase.Text.HasValue();
        divLiquidReflux.Visible = lblLiquidReflux.Text.HasValue();
        divLiquidUpperEsophagealPhaseComments.Visible = lblLiquidUpperEsophagealPhaseComments.Text.HasValue();
        divLiquidUpperEsophagealPhaseSection.Visible =
            divLiquidUpperEsophagealPhase.Visible ||
            divLiquidReflux.Visible ||
            divLiquidUpperEsophagealPhaseComments.Visible;
        
        divSwallowingLiquidsComments.Visible = lblSwallowingLiquidsComments.Text.HasValue();
        divLiquidClinicalFindings.Visible =
            divLiquidOralPhaseSection.Visible ||
            divLiquidPharyngealPhaseSection.Visible ||
            divLiquidUpperEsophagealPhaseSection.Visible;

        divLiquids.Visible = divLiquidsTbl.Visible || divLiquidStrategiesAttemptedHdr.Visible
            || divLiquidClinicalFindings.Visible || divSwallowingLiquidsComments.Visible;

        #endregion


        #region solid
        divSolidsTbl.Visible =
            Document.SolidForkSpoonRegular || Document.SolidForkSpoonMechanical || Document.SolidForkSpoonMechanicalSoft || Document.SolidForkSpoonChopped || Document.SolidForkSpoonMinced || Document.SolidForkSpoonPureed || Document.SolidForkSpoonOther ||
            Document.SolidStrawRegular || Document.SolidStrawMechanical || Document.SolidStrawMechanicalSoft || Document.SolidStrawChopped || Document.SolidStrawOther || Document.SolidStrawPureed || Document.SolidStrawMinced ||
            Document.SolidSelfFedRegular || Document.SolidSelfFedMechanical || Document.SolidSelfFedMechanicalSoft || Document.SolidSelfFedChopped || Document.SolidSelfFedOther || Document.SolidSelfFedMinced || Document.SolidSelfFedPureed ||
            Document.SolidFedByExaminerRegular || Document.SolidFedByExaminerMechanical || Document.SolidFedByExaminerMechanicalSoft || Document.SolidFedByExaminerChopped || Document.SolidFedByExaminerOther || Document.SolidFedByExaminerMinced || Document.SolidFedByExaminerPureed ||
            Document.SolidOtherRegular || Document.SolidOtherMechanical || Document.SolidOtherMechanicalSoft || Document.SolidOtherChopped || Document.SolidOtherOther || Document.SolidOtherMinced || Document.SolidOtherPureed ||
            Document.SolidRegularAmount.Any() || Document.SolidMechanicalAmount.Any() || Document.SolidMechanicalSoftAmount.Any() || Document.SolidChoppedAmount.Any() || Document.SolidOtherAmount.Any() || Document.SolidMincedAmount.Any() || Document.SolidPureedAmount.Any() ||
            Document.SolidRegularEightPointScore.HasValue || Document.SolidMechanicalSoftEightPointScore.HasValue || Document.SolidMechanicalEightPointScore.HasValue ||
            Document.SolidChoppedEightPointScore.HasValue || Document.SolidOtherEightPointScore.HasValue || Document.SolidMincedEightPointScore.HasValue || Document.SolidPureedEightPointScore.HasValue ||
            Document.SolidRegularLaryngealPenetration.HasValue || Document.SolidMechanicalLaryngealPenetration.HasValue || Document.SolidMechanicalSoftLaryngealPenetration.HasValue ||
            Document.SolidChoppedLaryngealPenetration.HasValue || Document.SolidOtherLaryngealPenetration.HasValue ||
            Document.SolidMincedLaryngealPenetration.HasValue || Document.SolidPureedLaryngealPenetration.HasValue ||
            Document.SolidRegularAspiration.HasValue || Document.SolidMechanicalAspiration.HasValue || Document.SolidMechanicalSoftAspiration.HasValue ||
            Document.SolidMincedAspiration.HasValue || Document.SolidPureedAspiration.HasValue || 
            Document.SolidChoppedAspiration.HasValue || Document.SolidOtherAspiration.HasValue || Document.SolidBehavioralReponseComments.HasValue();

        divSolidBehavioralReponseComments.Visible = Document.SolidBehavioralReponseComments.HasValue();
        divSolidStrategiesAttempted.Visible = lblSolidStrategiesAttempted.Text.HasValue();
        divSolidStrategiesAttemptedComments.Visible = lblSolidStrategiesAttemptedComments.Text.HasValue();

        divSolidStrategiesAttemptedHdr.Visible =
            divSolidStrategiesAttempted.Visible ||
            divSolidStrategiesAttemptedComments.Visible;

        divSolidImpairmentsNoted.Visible = lblSolidImpairmentsNoted.Text.HasValue();
        divSolidObservations.Visible = lblSolidObservations.Text.HasValue();
        divSolidOralPhaseComments.Visible = lblSolidOralPhaseComments.Text.HasValue();
        divSolidOralPhaseSection.Visible =
            divSolidImpairmentsNoted.Visible ||
            divSolidObservations.Visible ||
            divSolidOralPhaseComments.Visible;

        divSolidInitiationofSwallow.Visible = lblSolidInitiationofSwallow.Text.HasValue();
        divSolidLaryngealExcursion.Visible = lblSolidLaryngealExcursion.Text.HasValue();
        divSolidVelopharyngealClosure.Visible = lblSolidVelopharyngealClosure.Text.HasValue();
        divSolidVallecular.Visible = lblSolidVallecular.Text.HasValue();
        divSolidPyriformSinus.Visible = lblSolidPyriformSinus.Text.HasValue();
        divSolidCricopharyngealOpening.Visible = lblSolidCricopharyngealOpening.Text.HasValue();
        divSolidPharyngealSqueeze.Visible = lblSolidPharyngealSqueeze.Text.HasValue();
        divSolidPharyngealPhaseComments.Visible = lblSolidPharyngealPhaseComments.Text.HasValue();
        divSolidPharyngealPhaseSection.Visible =
            divSolidInitiationofSwallow.Visible ||
            divSolidLaryngealExcursion.Visible ||
            divSolidVelopharyngealClosure.Visible ||
            divSolidVallecular.Visible ||
            divSolidPyriformSinus.Visible ||
            divSolidCricopharyngealOpening.Visible ||
            divSolidPharyngealSqueeze.Visible ||
            divSolidPharyngealPhaseComments.Visible;

        divSolidUpperEsophagealPhase.Visible = lblSolidUpperEsophagealPhase.Text.HasValue();
        divSolidReflux.Visible = lblSolidReflux.Text.HasValue();
        divSolidUpperEsophagealPhaseComments.Visible = lblSolidUpperEsophagealPhaseComments.Text.HasValue();
        divSolidUpperEsophagealPhaseSection.Visible =
            divSolidUpperEsophagealPhase.Visible ||
            divSolidReflux.Visible ||
            divSolidUpperEsophagealPhaseComments.Visible;

        divSwallowingSolidsComments.Visible = lblSwallowingSolidsComments.Text.HasValue();
        divSolidClinicalFindings.Visible =
            divSolidOralPhaseSection.Visible ||
            divSolidPharyngealPhaseSection.Visible ||
            divSolidUpperEsophagealPhaseSection.Visible;

        divSolids.Visible = divSolidsTbl.Visible || divSolidStrategiesAttemptedHdr.Visible
            || divSolidClinicalFindings.Visible || divSwallowingSolidsComments.Visible;
        #endregion
    }

    private string FormatPenetrationAspriationScale(int? scale)
    {
        switch (scale)
        {
            case 1:
                return "1. Material does not enter the airway";
            case  2:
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

    private string FormatSwallowingOption(List<SwallowingOption> response, List<SwallowingOption> timing)
    {
        var result = String.Empty;

        result = string.Join(", ", response.Select(f => f.Text.Sanitize()).ToList());
        if (result.HasValue())
            result = "<b>Response:</b> " + result;

        var s = string.Join(", ", timing.Select(f => f.Text.Sanitize()).ToList());

        if (s.HasValue())
        {
            result = result.HasValue()
                ? string.Format("{0}<br /><b>Timing:</b> {1}", result, s)
                : string.Format("<b>Timing:</b> {0}", s);
        }

        return result;
    }
}