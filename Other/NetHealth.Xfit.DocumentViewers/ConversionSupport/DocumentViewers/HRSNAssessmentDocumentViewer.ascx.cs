using NetHealth.WoundExpert.Collections;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using System.Web.WebPages;


public partial class DocumentViewers_HRSNAssessmentDocumentViewer : DocumentViewer<HRSNAssessmentDocument>
{
    public override void RenderViewer()
    {
        BuildForm();
    }

    private void BuildForm()
    {
        lblFinancial.Text = MapLoincAnswers(Document.Financial);
        lblEducation.Text = MapLoincAnswers(Document.Education);
        lblStress.Text = MapLoincAnswers(Document.Stress);
        // Depression Section
        lblDepressionInterest.Text = MapLoincAnswers(Document.DepressionInterest);
        lblDepressionHopeless.Text = MapLoincAnswers(Document.DepressionHopeless);
        // Physical Activity Section
        lblPhysicalActivityDays.Text = Document.PhysicalActivityDays?.ToString() ?? string.Empty;
        lblPhysicalActivityMinutes.Text = Document.PhysicalActivityMinutes?.ToString() ?? string.Empty;
        // Alcohol Section
        lblAlcoholFrequency.Text = MapLoincAnswers(Document.AlcoholFrequency);
        lblAlcoholQuantityPerDay.Text = MapLoincAnswers(Document.AlcoholQuantityPerDay);
        lblAlcoholSignificantQuantity.Text = MapLoincAnswers(Document.AlcoholSignificantQuantity);
        // NHANES Section
        lblRelationshipStatus.Text = MapLoincAnswers(Document.RelationshipStatus);
        lblPhone.Text = Document.Phone?.ToString() ?? string.Empty;
        lblGathering.Text = Document.Gathering?.ToString() ?? string.Empty;
        lblReligious.Text = Document.Religious?.ToString() ?? string.Empty;
        lblSupport.Text = MapLoincAnswers(Document.Support);
        // HARK Section
        lblEmotionalAbuseByPartner.Text = MapLoincAnswers(Document.EmotionalAbuseByPartner);
        lblFearfulOfPartner.Text = MapLoincAnswers(Document.FearfulOfPartner);
        lblSexualAbuseByPartner.Text = MapLoincAnswers(Document.SexualAbuseByPartner);
        lblPhysicalAbuseByPartner.Text = MapLoincAnswers(Document.PhysicalAbuseByPartner);   
    }

    // Return mapped LOINC answer description, empty string if NOT answered at all
    private string MapLoincAnswers(string loincCode)
    {
        if(!loincCode.IsEmpty())
        {
            if (HRSNAssessmentLOINCMappings.LOINCMapping.TryGetValue(loincCode, out string description))
            {
                return description;
            }
            return string.Empty;
        }
        return "";
    }
}
