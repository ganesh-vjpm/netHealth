using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;

namespace WebApplication.DocumentViewers
{
    public partial class InstrumentSwallowEvalDocumentViewer : DocumentViewer<InstrumentSwallowEvalDocument>
    {
        #region overrides
        public override void RenderViewer()
        {
            BindLabels();
            HideAnswers();
        }
        #endregion

        #region Private Methods   

        private void BindLabels()
        {
            //Evaluation Type
            lblEvaluationType.Text = Document.EvaluationType.OptionText.ToDocumentOtherValue(Document.EvaluationTypeOther);
            lblViews.Text = Document.BariumViews.ToDocumentJoinedString();
            lblBariumPosition.Text = Document.BariumPosition.ToDocumentJoinedString();
            lblScopeNum.Text = Document.ScopeNum;
            lblEntry.Text = Document.Entry.ToDocumentOtherValue(Document.EntryOther);
            //COMPLEX PATIENT CARE NEEDS
            lblPresent.Text =Document.Present.ToDocumentJoinedString();
            lblTidalVolume.Text = Document.TidalVolume.ToDocumentNumericValue();
            lblFiO2.Text = Document.FiO2.ToDocumentNumericValue();
            lblPeep.Text = Document.Peep.ToDocumentNumericValue();
            lblRr.Text = Document.Rr.ToDocumentNumericValue();
            lblVapothermSettings.Text = Document.VapothermSettings;
            lblNumberOfChestTubes.Text = Document.NumberOfChestTubes.ToDocumentNumericValue();
            lblDrainsLocation.Text = Document.DrainsLocation;
            lblWoundVacLocation.Text = Document.WoundVacLocation;
            lblNutrition.Text = Document.Nutrition.ToDocumentOtherValue(Document.NutritionOther);
            lblComplexPatientCareComments.Text = Document.ComplexPatientCareNeedsComments;
            //  VITALS/PAIN
            lblPreTreatmentPosition.Text = Document.PreTreatmentPosition.ToDocumentJoinedString();
            lblPreTreatmentBPPosition.Text = Document.PreTreatmentBPPosition;
            lblPreTreatmentHr.Text = Document.PreTreatmentHr;
            lblPreTreatmentRr.Text = Document.PreTreatmentRr;
            lblPreTreatmentO2Sat.Text = Document.PreTreatmentO2Sat;
            lblPreTreatmentLitersO2.Text = Document.PreTreatmentLitersO2;
            lblPreTreatmentSupplementalO2.Text = Document.PreTreatmentSupplementalO2;
            lblPreTreatmentPain.Text = Document.PreTreatmentPain;

            lblDuringTreatmentPosition.Text = Document.DuringTreatmentPosition.ToDocumentJoinedString();
            lblDuringTreatmentBPPosition.Text = Document.DuringTreatmentBPPosition;
            lblDuringTreatmentHr.Text = Document.DuringTreatmentHr;
            lblDuringTreatmentRr.Text = Document.DuringTreatmentRr;
            lblDuringTreatmentO2Sat.Text = Document.DuringTreatmentO2Sat;
            lblDuringTreatmentLitersO2.Text = Document.DuringTreatmentLitersO2;
            lblDuringTreatmentSupplementalO2.Text = Document.DuringTreatmentSupplementalO2;
            lblDuringTreatmentPain.Text = Document.DuringTreatmentPain;

            lblPostTreatmentPosition.Text = Document.PostTreatmentPosition.ToDocumentJoinedString();
            lblPostTreatmentBPPosition.Text = Document.PostTreatmentBPPosition;
            lblPostTreatmentHr.Text = Document.PostTreatmentHr;
            lblPostTreatmentRr.Text = Document.PostTreatmentRr;
            lblPostTreatmentO2Sat.Text = Document.PostTreatmentO2Sat;
            lblPostTreatmentLitersO2.Text = Document.PostTreatmentLitersO2;
            lblPostTreatmentSupplementalO2.Text = Document.PostTreatmentSupplementalO2;
            lblPostTreatmentPain.Text = Document.PostTreatmentPain;
            lblVitalsPainComments.Text = Document.VitalsPainComments;
            //  FUNCTIONAL COGNITION AND COMMUNICATION
            lblCCWFL.Text = Document.CognitiveCommunicationWFL.ToDocumentYesNoValue();
            lblMentalStatus.Text = Document.MentalStatus.ToDocumentJoinedString();
            lblEngagement.Text = Document.Engagement.ToDocumentJoinedString();
            lblCommunication.Text = Document.Communication.ToDocumentJoinedString();
            lblFunctionalCognitionAndCommunicationComments.Text = Document.FunctionalCognitionAndCommunicationComments;
            //Oral Mech Exam
            lblLaryngealAnatomy.Text = Document.LaryngealAnatomy;
            lblOralMechExamIsUnremarkable.Text = Document.OralExamUnRemarkable.ToDocumentYesNoValue();
            lblFacialSymmetry.Text =Document.FacialSymmetry.ToDocumentJoinedString();
            lblNaturalDentition.Text = Document.NaturalDentition.ToDocumentJoinedString();

            lblLabialIntact.Text = Document.LabialIntact.ToDocumentYesNoValue();
            lblLabialRom.Text =Document.LabialRom.ToDocumentJoinedString();
            lblLabialStrength.Text = Document.LabialStrength.ToDocumentJoinedString();
            lblLabialCoordination.Text = Document.LabialCoordination.ToDocumentJoinedString();

            lblLingualIntact.Text = Document.LingualIntact.ToDocumentYesNoValue();
            lblLingualRom.Text =Document.LingualRom.ToDocumentJoinedString();
            lblLingualStrength.Text = Document.LingualStrength.ToDocumentJoinedString();
            lblLingualCoordination.Text = Document.LingualCoordination.ToDocumentJoinedString();

            lblVelarFunctionIntact.Text = Document.VelarIntact.ToDocumentYesNoValue();
            lblVelarElevation.Text = Document.VelarElevation.ToDocumentJoinedString();
            lblVocalQuality.Text = Document.VocalQuality.ToDocumentJoinedString();
            lblOralMechComments.Text = Document.OralMechComments;
            //PO Trial Exam

            lblSolidConsistenciesPresented.Text = Document.SolidConsistenciesPresented.ToDocumentYesNoValue();
            lblSolidConsistancyBehaviourResponse.Text = Document.SolidConsistancyBehaviourResponse;
            lblRegularPresentedBy.Text = Document.RegularPresentedBy.ToDocumentOtherValue(Document.RegularPresentedByOther);
            lblRegularMethod.Text = Document.RegularMethod.ToDocumentOtherValue(Document.RegularMethodOther);
            lblRegularAmount.Text = Document.RegularAmount;
            lblRegularPAS.Text = Document.RegularPAS;

            lblSoftPresentedBy.Text = Document.SoftPresentedBy.ToDocumentOtherValue(Document.SoftPresentedByOther);
            lblSoftMethod.Text = Document.SoftMethod.ToDocumentOtherValue(Document.SoftMethodOther);
            lblSoftAmount.Text = Document.SoftAmount;
            lblSoftPAS.Text = Document.SoftPAS;

            lblGroundPresentedBy.Text = Document.GroundPresentedBy.ToDocumentOtherValue(Document.GroundPresentedByOther);
            lblGroundMethod.Text = Document.GroundMethod.ToDocumentOtherValue(Document.GroundMethodOther);
            lblGroundAmount.Text = Document.GroundAmount;
            lblGroundPAS.Text = Document.GroundPAS;

            lblPureePresentedBy.Text = Document.PureePresentedBy.ToDocumentOtherValue(Document.PureePresentedByOther);
            lblPureeMethod.Text = Document.PureeMethod.ToDocumentOtherValue(Document.PureeMethodOther);
            lblPureeAmount.Text = Document.PureeAmount;
            lblPureePAS.Text = Document.PureePAS;

            lblLiquidizedPresentedBy.Text = Document.LiquidizedPresentedBy.ToDocumentOtherValue(Document.LiquidizedPresentedByOther);
            lblLiquidizedMethod.Text = Document.LiquidizedMethod.ToDocumentOtherValue(Document.LiquidizedMethodOther);
            lblLiquidizedAmount.Text = Document.LiquidizedAmount;
            lblLiquidizedPAS.Text = Document.LiquidizedPAS;

            if (!Document.Version.HasValue)
            {
                lblOtherSolidConsistancy.Text = Document.OtherSolidConsistency;
                lblOtherPresentedBy.Text = Document.OtherPresentedBy.ToDocumentOtherValue(Document.OtherPresentedByOther);
                lblOtherMethod.Text = Document.OtherMethod.ToDocumentOtherValue(Document.OtherMethodOther);
                lblOtherAmount.Text = Document.OtherAmount;
                lblOtherPAS.Text = Document.OtherPAS;

                tdRegularSolidConsistancy.InnerText = "Regular";
                tdSoftSolidConsistancy.InnerText = "Soft & Bite-Sized/Mechanical Soft";
                tdGroundSolidConsistancy.InnerText = "Ground";
                tdPureeSolidConsistancy.InnerText = "Puree";

                lblOtherLiquidConsistancy.Text = Document.OtherLiquidConsistency;
                lblOtherLiquidPresentedBy.Text = Document.OtherLiquidPresentedBy.ToDocumentOtherValue(Document.OtherLiquidPresentedByOther);
                lblOtherLiquidMethod.Text = Document.OtherLiquidMethod.ToDocumentOtherValue(Document.OtherLiquidMethodOther);
                lblOtherLiquidAmount.Text = Document.OtherLiquidAmount;
                lblOtherLiquidPAS.Text = Document.OtherLiquidPAS;

                tdThinLiquidConsistancy.InnerText = "Thin";
                tdMildLiquidConsistancy.InnerText = "Mildly Thick/Nectar Thick";
                tdModerateThickConsistancy.InnerText = "Moderately Thick/Honey Thick";
            }

            lblLiquidConsistanciesPresented.Text = Document.LiquidConsistenciesPresented.ToDocumentYesNoValue();
            lblLiquidConsistancyBehaviourResponse.Text = Document.LiquidConsistancyBehaviourResponse;
            lblThinLiquidPresentedBy.Text = Document.ThinPresentedBy.ToDocumentOtherValue(Document.ThinPresentedByOther);
            lblThinLiquidMethod.Text = Document.ThinMethod.ToDocumentOtherValue(Document.ThinMethodOther);
            lblThinLiquidAmount.Text = Document.ThinAmount;
            lblThinLiquidPAS.Text = Document.ThinPAS;

            lblSlightlyThickPresentedBy.Text = Document.SlightlyPresentedBy.ToDocumentOtherValue(Document.SlightlyPresentedByOther);
            lblSlightlyThickMethod.Text = Document.SlightlyMethod.ToDocumentOtherValue(Document.SlightlyMethodOther);
            lblSlightlyThickAmount.Text = Document.SlightlyAmount;
            lblSlightlyThickPAS.Text = Document.SlightlyPAS;

            lblMildPresentedBy.Text = Document.MildThickPresentedBy.ToDocumentOtherValue(Document.MildThickPresentedByOther);
            lblMildMethod.Text = Document.MildThickMethodOther.HasValue() ? Document.MildThickMethodOther : Document.MildThickMethod;
            lblMildAmount.Text = Document.MildThickAmount;
            lblMildLiquidPAS.Text = Document.MildThickPAS;

            lblModerateThickPresentedBy.Text = Document.ModerateThickPresentedBy.ToDocumentOtherValue(Document.ModerateThickPresentedByOther);
            lblModerateThickMethod.Text = Document.ModerateThickMethod.ToDocumentOtherValue(Document.ModerateThickMethodOther);
            lblModerateThickAmount.Text = Document.ModerateThickAmount;
            lblModerateThickPAS.Text = Document.ModerateThickPAS;

            lblExtremelyThickPresentedBy.Text = Document.ExtremelyThickPresentedBy.ToDocumentOtherValue(Document.ExtremelyThickPresentedByOther);
            lblExtremelyThickMethod.Text = Document.ExtremelyThickMethod.ToDocumentOtherValue(Document.ExtremelyThickMethodOther);
            lblExtremelyThickAmount.Text = Document.ExtremelyThickAmount;
            lblExtremelyThickPAS.Text = Document.ExtremelyThickPAS;

            lblStructuralAbnormalities.Text = Document.StructuralAbnormalities.ToDocumentJoinedString();
            lblCompensatoryStrategies.Text = Document.CompensatoryStrategies.ToDocumentJoinedString();
            lblOPComponents.Text = Document.OPComponents;
            lblEPComponents.Text = Document.EPComponents;
        }

        private void HideAnswers()
        {
            trEvaluationType.Visible = lblEvaluationType.Text.HasValue();

            var showBarium = Document.EvaluationType.OptionText == Document.evalBarium;
            var showEndo = Document.EvaluationType.OptionText == Document.evalEndoscopic;
            
            if (showBarium)
            {
                trModifiedBariumSwallowSection.Visible = true;
                trFlexibleEndoscopeSection.Visible = false;
                trViews.Visible = lblViews.Text.HasValue();
                trBariumPosition.Visible= lblBariumPosition.Text.HasValue();

            }
            else if (showEndo)
            {
                trModifiedBariumSwallowSection.Visible = false;
                trFlexibleEndoscopeSection.Visible = true;
                trScopeNum.Visible = lblScopeNum.Text.HasValue();
                trEntry.Visible = lblEntry.Text.HasValue();
            }

            // COMPLEX PATIENT CARE NEEDS
            trPresent.Visible = lblPresent.Text.HasValue();
            trTidalVolume.Visible = lblTidalVolume.Text.HasValue();
            trFiO2.Visible = lblFiO2.Text.HasValue();
            trPeep.Visible = lblPeep.Text.HasValue();
            trRr.Visible = lblRr.Text.HasValue();
            trVentSettings.Visible = trTidalVolume.Visible || trFiO2.Visible || trPeep.Visible || trRr.Visible;
            trVapothermSettings.Visible = lblVapothermSettings.Text.HasValue();
            trNumberOfChestTubes.Visible = lblNumberOfChestTubes.Text.HasValue();
            trDrainsLocation.Visible = lblDrainsLocation.Text.HasValue();
            trWoundVacLocation.Visible = lblWoundVacLocation.Text.HasValue();
            trNutrition.Visible = lblNutrition.Text.HasValue();
            trComplexPatientCareComments.Visible = lblComplexPatientCareComments.Text.HasValue();

            // VITALS/PAIN
            trPreTreatmentPosition.Visible = lblPreTreatmentPosition.Text.HasValue();
            trPreTreatmentBPPosition.Visible = lblPreTreatmentBPPosition.Text.HasValue();
            trPreTreatmentHr.Visible = lblPreTreatmentHr.Text.HasValue();
            trPreTreatmentRr.Visible = lblPreTreatmentRr.Text.HasValue();
            trPreTreatmentO2Sat.Visible = lblPreTreatmentO2Sat.Text.HasValue();
            trPreTreatmentLitersO2.Visible = lblPreTreatmentLitersO2.Text.HasValue();
            trPreTreatmentSupplementalO2.Visible = lblPreTreatmentSupplementalO2.Text.HasValue();
            trPreTreatmentPain.Visible = lblPreTreatmentPain.Text.HasValue();
            trDuringTreatmentPosition.Visible = lblDuringTreatmentPosition.Text.HasValue();
            trDuringTreatmentBPPosition.Visible = lblDuringTreatmentBPPosition.Text.HasValue();
            trDuringTreatmentHr.Visible = lblDuringTreatmentHr.Text.HasValue();
            trDuringTreatmentRr.Visible = lblDuringTreatmentRr.Text.HasValue();
            trDuringTreatmentO2Sat.Visible = lblDuringTreatmentO2Sat.Text.HasValue();
            trDuringTreatmentLitersO2.Visible = lblDuringTreatmentLitersO2.Text.HasValue();
            trDuringTreatmentSupplementalO2.Visible = lblDuringTreatmentSupplementalO2.Text.HasValue();
            trDuringTreatmentPain.Visible = lblDuringTreatmentPain.Text.HasValue();
            trPostTreatmentPosition.Visible = lblPostTreatmentPosition.Text.HasValue();
            trPostTreatmentBPPosition.Visible = lblPostTreatmentBPPosition.Text.HasValue();
            trPostTreatmentHr.Visible = lblPostTreatmentHr.Text.HasValue();
            trPostTreatmentRr.Visible = lblPostTreatmentRr.Text.HasValue();
            trPostTreatmentO2Sat.Visible = lblPostTreatmentO2Sat.Text.HasValue();
            trPostTreatmentLitersO2.Visible = lblPostTreatmentLitersO2.Text.HasValue();
            trPostTreatmentSupplementalO2.Visible = lblPostTreatmentSupplementalO2.Text.HasValue();
            trPostTreatmentPain.Visible = lblPostTreatmentPain.Text.HasValue();
            trVitalsPainComments.Visible = lblVitalsPainComments.Text.HasValue();

            // FUNCTIONAL COGNITION AND COMMUNICATION
            trCCWFL.Visible = lblCCWFL.Text.HasValue();
            trMentalStatus.Visible = lblMentalStatus.Text.HasValue();
            trEngagement.Visible = lblEngagement.Text.HasValue();
            trCommunication.Visible = lblCommunication.Text.HasValue();
            trFunctionalCognitionAndCommunicationComments.Visible = lblFunctionalCognitionAndCommunicationComments.Text.HasValue();
            
            //Oral Mech Exam

            //Only show the Mech Pieces if the exam is Remarkable (false);
            var showOralMech= !(Document.OralExamUnRemarkable.HasValue && Document.OralExamUnRemarkable.Value);
            trOralMechExamISUnremarkable.Visible = lblOralMechExamIsUnremarkable.Text.HasValue();

            trFacialSymmetry.Visible= showOralMech && lblFacialSymmetry.Text.HasValue();
            trNaturalDentition.Visible = showOralMech && lblNaturalDentition.Text.HasValue();
            trNaturalDentitionIntact.Visible = showOralMech && lblNaturalDentitionIntact.Text.HasValue();

            var showLabial = !(Document.LabialIntact.HasValue && Document.LabialIntact.Value);

            trLabialIntact.Visible = lblLabialIntact.Text.HasValue();
            trLabialRom.Visible= showLabial && lblLabialRom.Text.HasValue();
            trLabialStrength.Visible = showLabial && lblLabialStrength.Text.HasValue();
            trLabialCoordination.Visible = showLabial && lblLabialCoordination.Text.HasValue();

            var showLingual = !(Document.LingualIntact.HasValue && Document.LingualIntact.Value);

            trLingualIntact.Visible = lblLingualIntact.Text.HasValue();
            trLingualRom.Visible = showLingual && lblLingualRom.Text.HasValue();
            trLingualStrength.Visible = showLingual && lblLingualStrength.Text.HasValue();
            trLingualCoordination.Visible= showLingual && lblLingualCoordination.Text.HasValue();

            var showVelar = !(Document.VelarIntact.HasValue && Document.VelarIntact.Value);
            trVelarFunctionIntact.Visible =lblVelarFunctionIntact.Text.HasValue();
            trVelarElevation.Visible = showVelar && lblVelarElevation.Text.HasValue();

            trVocalQualityWFL.Visible = lblVocalQualityWFL.Text.HasValue();
            trVocalQuality.Visible = lblVocalQuality.Text.HasValue();
            trOralMechComments.Visible=lblOralMechComments.Text.HasValue();


            //PO Trial Exam

            trLaryngealAnatomy.Visible = lblLaryngealAnatomy.Text.HasValue();
            trSolidConsistenciesPresented.Visible = lblSolidConsistenciesPresented.Text.HasValue();

            var showSolidConsistencies = Document.SolidConsistenciesPresented.HasValue && Document.SolidConsistenciesPresented.Value;

            trSolidConsistenciesSection.Visible = showSolidConsistencies;
            trSolidConsistancyBehaviourResponse.Visible = lblSolidConsistancyBehaviourResponse.Text.HasValue();

            trRegularSolidConsistancy.Visible = lblRegularPresentedBy.Text.HasValue() || lblRegularMethod.Text.HasValue() || lblRegularAmount.Text.HasValue() || lblRegularPAS.Text.HasValue();
            trSoftSolidConsistancy.Visible = lblSoftPresentedBy.Text.HasValue() || lblSoftMethod.Text.HasValue() || lblSoftAmount.Text.HasValue() || lblSoftPAS.Text.HasValue(); 
            trGroundSolidConsistancy.Visible = lblGroundPresentedBy.Text.HasValue() || lblGroundMethod.Text.HasValue() || lblGroundAmount.Text.HasValue() || lblGroundPAS.Text.HasValue();
            trPureeSolidConsistancy.Visible = lblPureePresentedBy.Text.HasValue() || lblPureeMethod.Text.HasValue() || lblPureeAmount.Text.HasValue() | lblPureePAS.Text.HasValue();
            trLiquidizedSolidConsistancy.Visible = lblLiquidizedPresentedBy.Text.HasValue() || lblLiquidizedMethod.Text.HasValue() || lblLiquidizedAmount.Text.HasValue() || lblLiquidizedPAS.Text.HasValue();
            trOtherSolidConsistancy.Visible = lblOtherSolidConsistancy.Text.HasValue()|| lblOtherPresentedBy.Text.HasValue() || lblOtherMethod.Text.HasValue() || lblOtherAmount.Text.HasValue() || lblOtherPAS.Text.HasValue();

            trLiquidConsistanciesPresented.Visible = lblLiquidConsistanciesPresented.Text.HasValue();
            var showLiquidConsistencies = Document.LiquidConsistenciesPresented.HasValue && Document.LiquidConsistenciesPresented.Value;
            trLiquidConsistenciesSection.Visible = showLiquidConsistencies;
            trLiquidConsistancyBehaviourResponse.Visible = lblLiquidConsistancyBehaviourResponse.Text.HasValue();
            trThinLiquidConsistancy.Visible = lblThinLiquidPresentedBy.Text.HasValue() || lblThinLiquidMethod.Text.HasValue() || lblThinLiquidAmount.Text.HasValue() || lblThinLiquidPAS.Text.HasValue();
            trSlightlyThickConsistancy.Visible = lblSlightlyThickPresentedBy.Text.HasValue() || lblSlightlyThickMethod.Text.HasValue() || lblSlightlyThickAmount.Text.HasValue() || lblSlightlyThickPAS.Text.HasValue();
            trMildLiquidConsistancy.Visible = lblMildPresentedBy.Text.HasValue() || lblMildMethod.Text.HasValue() || lblMildAmount.Text.HasValue() || lblMildLiquidPAS.Text.HasValue();
            trModerateThickConsistancy.Visible = lblModerateThickPresentedBy.Text.HasValue() || lblModerateThickMethod.Text.HasValue() || lblModerateThickAmount.Text.HasValue() || lblModerateThickPAS.Text.HasValue();
            trExtremelyThickConsistancy.Visible = lblExtremelyThickPresentedBy.Text.HasValue() || lblExtremelyThickMethod.Text.HasValue() || lblExtremelyThickAmount.Text.HasValue() || lblExtremelyThickPAS.Text.HasValue();
            trOtherLiquidConsistancy.Visible = lblOtherLiquidConsistancy.Text.HasValue()|| lblOtherLiquidPresentedBy.Text.HasValue() || lblOtherLiquidMethod.Text.HasValue()|| lblOtherLiquidAmount.Text.HasValue() || lblOtherLiquidPAS.Text.HasValue();

            trStructuralAbnormalities.Visible = lblStructuralAbnormalities.Text.HasValue();
            trCompensatoryStrategies.Visible = lblCompensatoryStrategies.Text.HasValue();
           
            trOPComponents.Visible = lblOPComponents.Text.HasValue();
            trEPComponents.Visible = showBarium && lblEPComponents.Text.HasValue();

            //Hiding headers when there is no data in the fields
            trEvaluationTypeHeader.Visible = trEvaluationType.Visible;
            trModifiedBariumSwallowSection.Visible = trViews.Visible || trBariumPosition.Visible;
            trFlexibleEndoscopeSection.Visible = trScopeNum.Visible || trEntry.Visible;
            trVentSettings.Visible = trTidalVolume.Visible || trFiO2.Visible || trPeep.Visible || trRr.Visible;
            trComplexPatientCareNeedsHeader.Visible = trVentSettings.Visible || trPresent.Visible || trVapothermSettings.Visible || trNumberOfChestTubes.Visible || trDrainsLocation.Visible ||
              trWoundVacLocation.Visible || trNutrition.Visible || trComplexPatientCareComments.Visible;
            trVitalPainHeader.Visible = trPreTreatmentPosition.Visible || trPostTreatmentPosition.Visible || trDuringTreatmentPosition.Visible || trPreTreatmentBPPosition.Visible || trPreTreatmentHr.Visible ||
              trPreTreatmentRr.Visible || trPreTreatmentO2Sat.Visible || trPreTreatmentLitersO2.Visible || trPreTreatmentSupplementalO2.Visible || trPreTreatmentPain.Visible || trPostTreatmentBPPosition.Visible ||
              trPostTreatmentHr.Visible || trPostTreatmentRr.Visible || trPostTreatmentO2Sat.Visible || trPostTreatmentLitersO2.Visible || trPostTreatmentSupplementalO2.Visible || trPostTreatmentPain.Visible ||
              trDuringTreatmentBPPosition.Visible || trDuringTreatmentHr.Visible || trDuringTreatmentRr.Visible || trDuringTreatmentO2Sat.Visible || trDuringTreatmentLitersO2.Visible || trDuringTreatmentSupplementalO2.Visible ||
              trDuringTreatmentPain.Visible || trVitalsPainComments.Visible;
              trPreTreatmentHeader.Visible = trVitalPainHeader.Visible;
            trFunctionalCognitionAndCommunication.Visible = trCCWFL.Visible || trMentalStatus.Visible || trEngagement.Visible || trCommunication.Visible || trFunctionalCognitionAndCommunicationComments.Visible;
            tr1OralMechExamHeader.Visible = trOralMechExamISUnremarkable.Visible || trFacialSymmetry.Visible || trNaturalDentition.Visible || trNaturalDentitionIntact.Visible || trLabialIntact.Visible || trLabialRom.Visible ||
               trLabialStrength.Visible || trLabialCoordination.Visible || trLingualIntact.Visible || trLingualRom.Visible || trLingualStrength.Visible || trLingualCoordination.Visible || trVelarFunctionIntact.Visible ||
               trVelarElevation.Visible || trVocalQualityWFL.Visible || trVocalQuality.Visible || trOralMechComments.Visible;
            trPOTrialsHeader.Visible = trSolidConsistenciesPresented.Visible || trSolidConsistenciesSection.Visible || trRegularSolidConsistancy.Visible || trSoftSolidConsistancy.Visible || trGroundSolidConsistancy.Visible ||
              trPureeSolidConsistancy.Visible || trLiquidizedSolidConsistancy.Visible || trOtherSolidConsistancy.Visible || trLiquidConsistanciesPresented.Visible || trLiquidConsistenciesSection.Visible || trLiquidConsistancyBehaviourResponse.Visible || trThinLiquidConsistancy.Visible || trMildLiquidConsistancy.Visible ||
               trModerateThickConsistancy.Visible || trOtherLiquidConsistancy.Visible || trStructuralAbnormalities.Visible || trCompensatoryStrategies.Visible || trSlightlyThickConsistancy.Visible || trExtremelyThickConsistancy.Visible;
            trOPComponentsHeader.Visible = trOPComponents.Visible || trEPComponents.Visible;
        }

        #endregion
    }
}