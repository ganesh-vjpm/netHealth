using System.Collections.Generic;
using System.Linq;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.Common;

public partial class DocumentViewers_OralMotorExamDocumentViewer : DocumentViewer<OralMotorExamDocument>
{
    //string radio_checked = "~/images/radio_checked.gif";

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
        var unremarkable = Formatting.CheckboxAnswers(
            Document.FacialUnremarkable, "Facial",
            Document.LabialUnremarkable, "Labial",
            Document.MandibularUnremarkable, "Mandibular",
            Document.LingualUnremarkable, "Lingual",
            Document.DentitionUnremarkable, "Dentition",
            Document.ResonanceUnremarkable, "Velopharyngeal",
            Document.PhonationUnremarkable, "Laryngeal",
            Document.RespirationUnremarkable, "Respiration"
            );

        if (unremarkable.HasValue())
            lblUnremarkable.Text = string.Format("The following areas {0} were found to be unremarkable.", unremarkable);

        #region Articulation
        #region Facial
        lblFacialSymmetryAtRest.Text = formatOptionAnswers(Document.FacialSymmetryAtRest);
        lblFacialStrength.Text = formatOptionAnswers(Document.FacialStrength);
        lblFacialRangeOfMotion.Text = formatOptionAnswers(Document.FacialRangeOfMotion);
        lblFacialVoluntaryMovements.Text = formatOptionAnswers(Document.FacialVoluntaryMovements);
        lblFacialRapidAlternatingMovements.Text = formatOptionAnswers(Document.FacialRapidAlternatingMovements);
        lblFacialSensitivity.Text = formatOptionAnswers(Document.FacialSensitivity);
        lblFacialOralPraxis.Text = formatOptionAnswers(Document.FacialOralPraxis);
        lblFacialComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.FacialComments).Sanitize();
        #endregion

        #region Labial
        lblLabialSymmetryAtRest.Text = formatOptionAnswers(Document.LabialSymmetryAtRest);
        lblLabialStrength.Text = formatOptionAnswers(Document.LabialStrength);
        lblLabialRangeOfMotion.Text = formatOptionAnswers(Document.LabialRangeOfMotion);
        lblLabialVoluntaryMovements.Text = formatOptionAnswers(Document.LabialVoluntaryMovements);
        lblLabialRapidAlternatingMovements.Text = formatOptionAnswers(Document.LabialRapidAlternatingMovements);
        lblLabialSensitivity.Text = formatOptionAnswers(Document.LabialSensitivity);
        lblLabialOralPraxis.Text = formatOptionAnswers(Document.LabialOralPraxis);
        lblLabialComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.LabialComments).Sanitize();
        #endregion

        #region Mandibular
        lblMandibularSymmetryAtRest.Text = formatOptionAnswers(Document.MandibularSymmetryAtRest);
        lblMandibularStrength.Text = formatOptionAnswers(Document.MandibularStrength);
        lblMandibularRangeOfMotion.Text = formatOptionAnswers(Document.MandibularRangeOfMotion);
        lblMandibularVoluntaryMovements.Text = formatOptionAnswers(Document.MandibularVoluntaryMovements);
        lblMandibularRapidAlternatingMovements.Text = formatOptionAnswers(Document.MandibularRapidAlternatingMovements);
        lblMandibularSensitivity.Text = formatOptionAnswers(Document.MandibularSensitivity);
        lblMandibularOralPraxis.Text = formatOptionAnswers(Document.MandibularOralPraxis);
        lblMandibularComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.MandibularComments).Sanitize();
        #endregion

        #region Lingual
        lblLingualSymmetryAtRest.Text = formatOptionAnswers(Document.LingualSymmetryAtRest);
        lblLingualStrength.Text = formatOptionAnswers(Document.LingualStrength);
        lblLingualRangeOfMotion.Text = formatOptionAnswers(Document.LingualRangeOfMotion);
        lblLingualVoluntaryMovements.Text = formatOptionAnswers(Document.LingualVoluntaryMovements);
        lblLingualRapidAlternatingMovements.Text = formatOptionAnswers(Document.LingualRapidAlternatingMovements);
        lblLingualSensitivity.Text = formatOptionAnswers(Document.LingualSensitivity);
        lblLingualOralPraxis.Text = formatOptionAnswers(Document.LingualOralPraxis);
        lblLingualComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.LingualComments).Sanitize();
        #endregion
        #endregion

        #region Dentition
        lblDentition.Text = formatOptionAnswers(Document.Dentition);
        lblDentitionComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.DentitionComments).Sanitize();

        #endregion

        #region Resonance
        lblResonanceObservations.Text = formatOptionAnswers(Document.ResonanceObservations);
        lblResonanceStrength.Text = formatOptionAnswers(Document.ResonanceStrength);
        lblResonanceRangeOfMotion.Text = formatOptionAnswers(Document.ResonanceRangeOfMotion);
        lblResonanceAgility.Text = formatOptionAnswers(Document.ResonanceAgility);
        lblResonanceComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.ResonanceComments).Sanitize();
        #endregion

        #region Phonation
        lblPhonationObservations.Text = formatOptionAnswers(Document.PhonationObservations);
        lblPhonationStrength.Text = formatOptionAnswers(Document.PhonationStrength);
        lblPhonationRangeOfMotion.Text = formatOptionAnswers(Document.PhonationRangeOfMotion);
        lblPhonationAgility.Text = formatOptionAnswers(Document.PhonationAgility);
        lblPhonationComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.PhonationComments).Sanitize();
        #endregion

        #region Respiration
        lblHistoryOfRespirationProblems.Text = Formatting.ReplaceLineBreaksForHTML(Document.HistoryOfRespirationProblems).Sanitize();
        
        if (Document.Cough == 1)
            lblCough.Text = "Strong";
        else if (Document.Cough == 2)
            lblCough.Text = "Weak";

        lblVentilatorySupport.Text = formatYesNo(Document.VentilatorySupport);
        lblTrach.Text = formatYesNo(Document.Trach);
        lblSupplementalOxygen.Text = formatYesNo(Document.SupplementalOxygen);
        lblSufficientToSupportAudibleSpeech.Text = formatYesNo(Document.SufficientToSupportAudibleSpeech);

        lblAbdominal.Text = formatObservedBreathing(Document.AbdominalAtRest,Document.AbdominalSustainedPhonation,Document.AbdominalConversation);
        lblAbdominalComment.Text = Document.AbdominalComment;

        lblThoracic.Text = formatObservedBreathing(Document.ThoracicAtRest, Document.ThoracicSustainedPhonation, Document.ThoracicConversation);
        lblThoracicComment.Text = Document.ThoracicComment;

        lblClavicular.Text = formatObservedBreathing(Document.ClavicularAtRest, Document.ClavicularSustainedPhonation, Document.ClavicularConversation);
        lblClavicularComment.Text = Document.ClavicularComment;

        lblRespirationOtherText.Text = Document.RespirationOtherText.HasValue()
            ? Document.RespirationOtherText.Sanitize()
            : "Other";
        lblRespirationOther.Text = formatObservedBreathing(Document.RespirationOtherAtRest, Document.RespirationOtherSustainedPhonation, Document.RespirationOtherConversation);
        lblRespirationOtherComment.Text = Document.RespirationOtherComment;

        lblAtRestBreathes.Text = Formatting.CheckboxAnswers(
            Document.AtRestBreathesThroughNose, "Nose",
            Document.AtRestBreathesThroughMouth, "Mouth"
            );

        lblSpeaksOnResidualAir.Text = formatYesNo(Document.SpeaksOnResidualAir);
        lblInspiratoryStridor.Text = formatYesNo(Document.InspiratoryStridor);
        lblExpiratoryStridor.Text = formatYesNo(Document.ExpiratoryStridor);
        lblShortPhrasing.Text = formatYesNo(Document.ShortPhrasing);
        

        #endregion

        lblOralMotorExamComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.OralMotorExamComments).Sanitize();
    }

    private void HideAnswers()
    {
        divCursoryEvaluationAdequate.Visible = Document.CursoryEvaluationAdequate;
        divNotCursoryEvaluationAdequate.Visible = !Document.CursoryEvaluationAdequate;

        divUnremarkable.Visible = lblUnremarkable.Text.HasValue();

        #region Articulation
        #region Facial
        trFacialSymmetryAtRest.Visible = lblFacialSymmetryAtRest.Text.HasValue();
        trFacialStrength.Visible = lblFacialStrength.Text.HasValue();
        trFacialRangeOfMotion.Visible = lblFacialRangeOfMotion.Text.HasValue();
        trFacialVoluntaryMovements.Visible = lblFacialVoluntaryMovements.Text.HasValue();
        trFacialRapidAlternatingMovements.Visible = lblFacialRapidAlternatingMovements.Text.HasValue();
        trFacialSensitivity.Visible = lblFacialSensitivity.Text.HasValue();
        trFacialOralPraxis.Visible = lblFacialOralPraxis.Text.HasValue();
        trFacialComments.Visible = lblFacialComments.Text.HasValue();

        h3Facial.Visible =
            trFacialSymmetryAtRest.Visible ||
            trFacialStrength.Visible ||
            trFacialRangeOfMotion.Visible ||
            trFacialVoluntaryMovements.Visible ||
            trFacialRapidAlternatingMovements.Visible ||
            trFacialSensitivity.Visible ||
            trFacialOralPraxis.Visible ||
            trFacialComments.Visible;
        #endregion

        #region Labial
        trLabialSymmetryAtRest.Visible = lblLabialSymmetryAtRest.Text.HasValue();
        trLabialStrength.Visible = lblLabialStrength.Text.HasValue();
        trLabialRangeOfMotion.Visible = lblLabialRangeOfMotion.Text.HasValue();
        trLabialVoluntaryMovements.Visible = lblLabialVoluntaryMovements.Text.HasValue();
        trLabialRapidAlternatingMovements.Visible = lblLabialRapidAlternatingMovements.Text.HasValue();
        trLabialSensitivity.Visible = lblLabialSensitivity.Text.HasValue();
        trLabialOralPraxis.Visible = lblLabialOralPraxis.Text.HasValue();
        trLabialComments.Visible = lblLabialComments.Text.HasValue();

        h3Labial.Visible =
            trLabialSymmetryAtRest.Visible ||
            trLabialStrength.Visible ||
            trLabialRangeOfMotion.Visible ||
            trLabialVoluntaryMovements.Visible ||
            trLabialRapidAlternatingMovements.Visible ||
            trLabialSensitivity.Visible ||
            trLabialOralPraxis.Visible ||
            trLabialComments.Visible;
        #endregion

        #region Mandibular
        trMandibularSymmetryAtRest.Visible = lblMandibularSymmetryAtRest.Text.HasValue();
        trMandibularStrength.Visible = lblMandibularStrength.Text.HasValue();
        trMandibularRangeOfMotion.Visible = lblMandibularRangeOfMotion.Text.HasValue();
        trMandibularVoluntaryMovements.Visible = lblMandibularVoluntaryMovements.Text.HasValue();
        trMandibularRapidAlternatingMovements.Visible = lblMandibularRapidAlternatingMovements.Text.HasValue();
        trMandibularSensitivity.Visible = lblMandibularSensitivity.Text.HasValue();
        trMandibularOralPraxis.Visible = lblMandibularOralPraxis.Text.HasValue();
        trMandibularComments.Visible = lblMandibularComments.Text.HasValue();

        h3Mandibular.Visible =
            trMandibularSymmetryAtRest.Visible ||
            trMandibularStrength.Visible ||
            trMandibularRangeOfMotion.Visible ||
            trMandibularVoluntaryMovements.Visible ||
            trMandibularRapidAlternatingMovements.Visible ||
            trMandibularSensitivity.Visible ||
            trMandibularOralPraxis.Visible ||
            trMandibularComments.Visible;
        #endregion

        #region Lingual
        trLingualSymmetryAtRest.Visible = lblLingualSymmetryAtRest.Text.HasValue();
        trLingualStrength.Visible = lblLingualStrength.Text.HasValue();
        trLingualRangeOfMotion.Visible = lblLingualRangeOfMotion.Text.HasValue();
        trLingualVoluntaryMovements.Visible = lblLingualVoluntaryMovements.Text.HasValue();
        trLingualRapidAlternatingMovements.Visible = lblLingualRapidAlternatingMovements.Text.HasValue();
        trLingualSensitivity.Visible = lblLingualSensitivity.Text.HasValue();
        trLingualOralPraxis.Visible = lblLingualOralPraxis.Text.HasValue();
        trLingualComments.Visible = lblLingualComments.Text.HasValue();

        h3Lingual.Visible =
            trLingualSymmetryAtRest.Visible ||
            trLingualStrength.Visible ||
            trLingualRangeOfMotion.Visible ||
            trLingualVoluntaryMovements.Visible ||
            trLingualRapidAlternatingMovements.Visible ||
            trLingualSensitivity.Visible ||
            trLingualOralPraxis.Visible ||
            trLingualComments.Visible;
        #endregion

        divArticulationSection.Visible =
            h3Facial.Visible ||
            h3Labial.Visible ||
            h3Mandibular.Visible ||
            h3Lingual.Visible;
        #endregion

        #region Dentition
        trDentition.Visible = lblDentition.Text.HasValue();
        trDentitionComments.Visible = lblDentitionComments.Text.HasValue();

        divDentitionSection.Visible =
            trDentition.Visible ||
            trDentitionComments.Visible;

        #endregion

        #region Resonance

        trResonanceObservations.Visible = lblResonanceObservations.Text.HasValue();
        trResonanceStrength.Visible = lblResonanceStrength.Text.HasValue();
        trResonanceRangeOfMotion.Visible = lblResonanceRangeOfMotion.Text.HasValue();
        trResonanceAgility.Visible = lblResonanceAgility.Text.HasValue();
        trResonanceComments.Visible = lblResonanceComments.Text.HasValue();

        divResonanceSection.Visible =
            trResonanceObservations.Visible ||
            trResonanceStrength.Visible ||
            trResonanceRangeOfMotion.Visible ||
            trResonanceAgility.Visible ||
            trResonanceComments.Visible;

        #endregion

        #region Phonation

        trPhonationObservations.Visible = lblPhonationObservations.Text.HasValue();
        trPhonationStrength.Visible = lblPhonationStrength.Text.HasValue();
        trPhonationRangeOfMotion.Visible = lblPhonationRangeOfMotion.Text.HasValue();
        trPhonationAgility.Visible = lblPhonationAgility.Text.HasValue();
        trPhonationComments.Visible = lblPhonationComments.Text.HasValue();

        divPhonationSection.Visible =
            trPhonationObservations.Visible ||
            trPhonationStrength.Visible ||
            trPhonationRangeOfMotion.Visible ||
            trPhonationAgility.Visible ||
            trPhonationComments.Visible;

        #endregion

        #region Respiration

        trHistoryOfRespirationProblems.Visible = lblHistoryOfRespirationProblems.Text.HasValue();
        trCough.Visible = lblCough.Text.HasValue();
        
        trVentilatorySupport.Visible = lblVentilatorySupport.Text.HasValue();
        trTrach.Visible = lblTrach.Text.HasValue();
        trSupplementalOxygen.Visible = lblSupplementalOxygen.Text.HasValue();
        trSufficientToSupportAudibleSpeech.Visible = lblSufficientToSupportAudibleSpeech.Text.HasValue();

        trAbdominal.Visible = lblAbdominal.Text.HasValue() || lblAbdominalComment.Text.HasValue();
        trThoracic.Visible = lblThoracic.Text.HasValue() || lblThoracicComment.Text.HasValue();
        trClavicular.Visible = lblClavicular.Text.HasValue() || lblClavicularComment.Text.HasValue();
        trRespirationOther.Visible = lblRespirationOther.Text.HasValue() || lblRespirationOtherComment.Text.HasValue();
        trAtRestBreathes.Visible = lblAtRestBreathes.Text.HasValue();

        trSpeaksOnResidualAir.Visible = lblSpeaksOnResidualAir.Text.HasValue();
        trInspiratoryStridor.Visible = lblInspiratoryStridor.Text.HasValue();
        trExpiratoryStridor.Visible = lblExpiratoryStridor.Text.HasValue();
        trShortPhrasing.Visible = lblShortPhrasing.Text.HasValue();

        divRespirationSection.Visible =
            trHistoryOfRespirationProblems.Visible ||
            trCough.Visible ||
            trVentilatorySupport.Visible ||
            trTrach.Visible ||
            trSupplementalOxygen.Visible ||
            trSufficientToSupportAudibleSpeech.Visible ||
            trAbdominal.Visible ||
            trThoracic.Visible  ||
            trClavicular.Visible ||
            trRespirationOther.Visible ||
            trAtRestBreathes.Visible ||
            trSpeaksOnResidualAir.Visible ||
            trInspiratoryStridor.Visible ||
            trExpiratoryStridor.Visible ||
            trShortPhrasing.Visible;

        #endregion

        divOralMotorExamCommentsSection.Visible = lblOralMotorExamComments.Text.HasValue();

    }

    private string formatYesNo(int? value)
    {
        if (value == 1) return "Yes";
        if (value == 0) return "No";
        return string.Empty;
    }

    private string formatOptionAnswers(List<OralMotorExamOption> options)
    {
        return string.Join(", ", options.Select(f => f.Text.Sanitize()).ToList());
    }

    private string formatObservedBreathing(bool atRest, bool sustainedPhonation, bool conversation)
    {
        return Formatting.CheckboxAnswers(
            atRest, "At rest",
            sustainedPhonation, "Sustained phonation",
            conversation, "Conversation");
    }
    #endregion
}