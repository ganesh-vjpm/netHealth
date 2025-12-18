using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Collections;

public partial class DocumentViewers_LowerExtremityDocumentViewer : DocumentViewer<LowerExtremityDocument>
{
    protected string MeasurementUnit = "";
    private string checkbox_checked = "~/images/checkbox_checked.gif";

    #region Overrides

    public override void RenderViewer()
    {
        //lblFormTitle.Text = FormDisplayName;
        if (Document.UseCentimeters)
        {
            MeasurementUnit = "cm";
        }
        else
        {
            MeasurementUnit = "mm";
        }

        BindLabels();

        CustomizeForFacilityPrefs();

        if (!CurrentFacility.Settings.HasSetting("PrintAllQuestions"))
            HideAnswers();
    }

    #endregion

    private void CustomizeForFacilityPrefs()
    {
        if (!DocumentSettings.HasSetting("AccelecareClient"))
        {
            trAnkleMeasurementHeader.Visible = false;
            trCalfMeasurementHeader.Visible = false;
            trHandheldDoppler.Visible = false;
            trDopplerDorsalisPedis.Visible = false;
            trDopplerPosteriorTibial.Visible = false;
        }
        else
        {
            trPopliteal.Visible = false;
        }

        if (!DocumentSettings.HasSetting("Vascularassessment"))
            cgVascularAssessment.Visible = false;

        if (!DocumentSettings.HasSetting("Neuroriskassessment"))
            cgNeurologicalRiskAssessment.Visible = false;

        if (!DocumentSettings.HasSetting("LowerExtremetyToe"))
            trToe.Visible = false;

        if (!DocumentSettings.HasSetting("LowerExtremetyTBI"))
            trTBI.Visible = false;

        if (!DocumentSettings.HasSetting("LowerExtremityPointofMeasurement"))
        {
            tdCalfPoint.Visible = false;
            tdCalfReference.Visible = false;
            tdCalfNoReference.Visible = true;

            tdAnklePoint.Visible = false;
            tdAnkleReference.Visible = false;
            tdAnkleNoReference.Visible = true;

            tdFootPoint.Visible = false;
            tdFootReference.Visible = false;
            tdFootNoReference.Visible = true;
        }
        else
        {
            tdCalfPoint.Visible = true;
            tdCalfReference.Visible = true;
            tdCalfNoReference.Visible = false;

            tdAnklePoint.Visible = true;
            tdAnkleReference.Visible = true;
            tdAnkleNoReference.Visible = false;

            tdFootPoint.Visible = true;
            tdFootReference.Visible = true;
            tdFootNoReference.Visible = false;
        }

        if (!DocumentSettings.HasSetting("LowerExtremetyAnkle"))
            trAnklePoint.Visible = false;

        if (!DocumentSettings.HasSetting("LowerExtremetyFoot") || DocumentSettings.HasSetting("AccelecareClient"))
            trFootPoint.Visible = false;

        if (!DocumentSettings.HasSetting("LowerExtremetyCalf"))
            trCalfPoint.Visible = false;

        if (!DocumentSettings.HasSetting("PQRSMeasure126") || !Document.AssessmentNotPerformed.HasValue)
        {
            divAssessmentNotPerformed.Visible = false;
        }
    }

    private void BindLabels()
    {
        lblEdemaLeft.Text = Document.LeftCTEdema;
        lblEdemaRight.Text = Document.RightCTEdema;

        if (Document.AssessmentNotPerformed.HasValue && Document.AssessmentNotPerformed.Value)
        {
            imgAssessmentNotPerformed.ImageUrl = checkbox_checked;
        }

        lblCalfPointOfMeasurementReference.Text = Document.CalfMeasurementFrom;
        lblCalfPointOfMeasurementDistance.Text = Formatting.NullableFloatToString(Document.CalfPointOfMeasurement);
        lblLeftCalfMeasurement.Text = Formatting.NullableFloatToString(Document.LeftCalfMeasurement);
        lblRightCalfMeasurement.Text = Formatting.NullableFloatToString(Document.RightCalfMeasurement);

        lblAnklePointOfMeasurementReference.Text = Document.AnkleMeasurementFrom;
        lblAnklePointOfMeasurementDistance.Text = Formatting.NullableFloatToString(Document.AnklePointOfMeasurement);
        lblLeftAnkleMeasurement.Text = Formatting.NullableFloatToString(Document.LeftAnkleMeasurement);
        lblRightAnkleMeasurement.Text = Formatting.NullableFloatToString(Document.RightAnkleMeasurement);

        lblFootPointOfMeasurementReference.Text = Document.FootMeasurementFrom;
        lblFootPointOfMeasurementDistance.Text = Formatting.NullableFloatToString(Document.FootPointOfMeasurement);
        lblLeftFootMeasurement.Text = Formatting.NullableFloatToString(Document.LeftFootMeasurement);
        lblRightFootMeasurement.Text = Formatting.NullableFloatToString(Document.RightFootMeasurement);


        lblCompressionDeviceInUseLeft.Text = Document.CompressionLeftDeviceInUse;
        lblCompressionDeviceInUseRight.Text = Document.CompressionRightDeviceInUse;

        lblDeviceUsedCorrectlyLeft.Text = Document.CompressionLeftUsedCorrectly;
        lblDeviceUsedCorrectlyRight.Text = Document.CompressionRightUsedCorrectly;

        lblCompressionDeviceUsedLeft.Text = Document.CompressionLeftDeviceUsed;
        lblCompressionDeviceUsedRight.Text = Document.CompressionRightDeviceUsed;

        lblSensationLeft.Text = Document.LeftSensation;
        lblSensationRight.Text = Document.RightSensation;

        lblPoplitealLeft.Text = Document.LeftPopliteal;
        lblPoplitealRight.Text = Document.RightPopliteal;

        lblPosteriorTibialLeft.Text = Document.LeftPosteriorTibial;
        lblPosteriorTibialRight.Text = Document.RightPosteriorTibial;

        lblDorsalisPedisLeft.Text = Document.LeftDorsalisPedis;
        lblDorsalisPedisRight.Text = Document.RightDorsalisPedis;

        lblBrachialPressureLeft.Text = Formatting.NullableIntToString(Document.LeftBrachialPressure);
        lblBrachialPressureRight.Text = Formatting.NullableIntToString(Document.RightBrachialPressure);

        lblAnklePressureLeft.Text = Formatting.NullableIntToString(Document.LeftAnklePressure);
        lblAnklePressureRight.Text = Formatting.NullableIntToString(Document.RightAnklePressure);

        lblToePressureLeft.Text = Formatting.NullableIntToString(Document.LeftToePressure);
        lblToePressureRight.Text = Formatting.NullableIntToString(Document.RightToePressure);

        lblABILeft.Text = Document.LeftABI;
        lblABIRight.Text = Document.RightABI;
        lblTBILeft.Text = Document.LeftTBI;
        lblTBIRight.Text = Document.RightTBI;

        if (DocumentSettings.HasSetting("AccelecareClient"))
        {
            lblDopplerDorsalisPedisLeft.Text = Document.LeftDopplerDorsalisPedis;
            lblDopplerDorsalisPedisRight.Text = Document.RightDopplerDorsalisPedis;
            lblDopplerPosteriorTibialLeft.Text = Document.LeftDopplerPosteriorTibial;
            lblDopplerPosteriorTibialRight.Text = Document.RightDopplerPosteriorTibial;
        }

        lblExtremetyColorLeft.Text = Document.LeftExtremityColor;
        lblExtremetyColorRight.Text = Document.RightExtremityColor;

        lblHairGrowthLeft.Text = Document.LeftHairGrowthExtremity;
        lblHairGrowthRight.Text = Document.RightHairGrowthExtremity;

        lblTemperatureOfExtremityLeft.Text = Document.LeftTemperatureExtremity;
        lblTemperatureOfExtremityRight.Text = Document.RightTemperatureExtremity;

        lblCapillaryRefillLeft.Text = Document.LeftCapillaryRefill;
        lblCapillaryRefillRight.Text = Document.RightCapillaryRefill;

        lblErythemaLeft.Text = Document.LeftErythema;
        lblErythemaRight.Text = Document.RightErythema;

        lblDependentRuborLeft.Text = Document.LeftDependentRubor;
        lblDependentRuborRight.Text = Document.RightDependentRubor;

        lblHyperpigmentationLeft.Text = Document.LeftHyperpigmentation;
        lblHyperpigmentationRight.Text = Document.RightHyperpigmentation;

        lblLipodermatosclerosisLeft.Text = Document.LeftLipodermatosclerosis;
        lblLipodermatosclerosisRight.Text = Document.RightLipodermatosclerosis;

        lblOffLoadingDeviceInUseLeft.Text = Document.LeftDeviceInUse;
        lblOffLoadingDeviceInUseRight.Text = Document.RightDeviceInUse;

        lblOffLoadingDeviceUsedLeft.Text = Document.LeftDeviceUsed;
        lblOffLoadingDeviceUsedRight.Text = Document.RightDeviceUsed;

        lblOffLoadingDeviceUsedCorrectlyLeft.Text = Document.LeftUsedCorrectly;
        lblOffLoadingDeviceUsedCorrectlyRight.Text = Document.RightUsedCorrectly;

        if (Document.LastVascularStudy.HasValue)
            lblLastVascularStudy.Text = Document.LastVascularStudy.Value.ToShortDateString();
        lblSurgicalCandidate.Text = Document.SurgicalCandidate;

        //#region collapse vascular assessment

        //bool showVascular = false;
        //if (lblPoplitealLeft.SelectedIndex != 0)
        //  showVascular = true;
        //if (lblPoplitealRight.SelectedIndex != 0)
        //  showVascular = true;

        //if (lblPosteriorTibialLeft.SelectedIndex != 0)
        //  showVascular = true;
        //if (lblPosteriorTibialRight.SelectedIndex != 0)
        //  showVascular = true;

        //if (lblDorsalisPedisLeft.SelectedIndex != 0)
        //  showVascular = true;
        //if (lblDorsalisPedisRight.SelectedIndex != 0)
        //  showVascular = true;

        //if (!string.IsNullOrEmpty(txtBrachialPressureLeft.Text))
        //  showVascular = true;
        //if (!string.IsNullOrEmpty(txtBrachialPressureRight.Text))
        //  showVascular = true;

        //if (!string.IsNullOrEmpty(txtAnklePressureLeft.Text))
        //  showVascular = true;
        //if (!string.IsNullOrEmpty(txtAnklePressureRight.Text))
        //  showVascular = true;

        //if (!string.IsNullOrEmpty(txtToePressureLeft.Text))
        //  showVascular = true;
        //if (!string.IsNullOrEmpty(txtToePressureRight.Text))
        //  showVascular = true;

        //if (lblExtremetyColorLeft.SelectedIndex != 0)
        //  showVascular = true;
        //if (lblExtremetyColorRight.SelectedIndex != 0)
        //  showVascular = true;

        //if (lblHairGrowthLeft.SelectedIndex != 0)
        //  showVascular = true;
        //if (lblHairGrowthRight.SelectedIndex != 0)
        //  showVascular = true;

        //if (lblTemperatureOfExtremityLeft.SelectedIndex != 0)
        //  showVascular = true;
        //if (lblTemperatureOfExtremityRight.SelectedIndex != 0)
        //  showVascular = true;

        //if (lblCapillaryRefillLeft.SelectedIndex != 0)
        //  showVascular = true;
        //if (lblCapillaryRefillRight.SelectedIndex != 0)
        //  showVascular = true;

        //if (lblErythemaLeft.SelectedIndex != 0)
        //  showVascular = true;
        //if (lblErythemaRight.SelectedIndex != 0)
        //  showVascular = true;

        //if (lblDependentRuborLeft.SelectedIndex != 0)
        //  showVascular = true;
        //if (lblDependentRuborRight.SelectedIndex != 0)
        //  showVascular = true;

        //if (lblHyperpigmentationLeft.SelectedIndex != 0)
        //  showVascular = true;
        //if (lblHyperpigmentationRight.SelectedIndex != 0)
        //  showVascular = true;

        //if (lblLipodermatosclerosisLeft.SelectedIndex != 0)
        //  showVascular = true;
        //if (lblLipodermatosclerosisRight.SelectedIndex != 0)
        //  showVascular = true;


        //if (showVascular)
        //  cgVascularAssessment.CollapsedState = NetHealth.WoundExpert.Controls.ContentGroup.CollapseMode.Expanded;
        //else
        //  cgVascularAssessment.CollapsedState = NetHealth.WoundExpert.Controls.ContentGroup.CollapseMode.Collapsed;

        //#endregion

        //#region collapse Neurological Risk assessment

        //bool showNeuro = false;
        //if (lblSensationLeft.SelectedIndex != 0)
        //  showNeuro = true;
        //if (lblSensationRight.SelectedIndex != 0)
        //  showNeuro = true;

        //if (showNeuro)
        //  cgNeurologicalRiskAssessment.CollapsedState = NetHealth.WoundExpert.Controls.ContentGroup.CollapseMode.Expanded;
        //else
        //  cgNeurologicalRiskAssessment.CollapsedState = NetHealth.WoundExpert.Controls.ContentGroup.CollapseMode.Collapsed;

        //#endregion

        //#region collapse OffLoading assessment

        //bool showOffLoading = false;
        //if (lblOffLoadingDeviceInUseLeft.SelectedIndex != 0)
        //  showOffLoading = true;
        //if (lblOffLoadingDeviceInUseRight.SelectedIndex != 0)
        //  showOffLoading = true;

        //if (showOffLoading)
        //  cgOffLoading.CollapsedState = NetHealth.WoundExpert.Controls.ContentGroup.CollapseMode.Expanded;
        //else
        //  cgOffLoading.CollapsedState = NetHealth.WoundExpert.Controls.ContentGroup.CollapseMode.Collapsed;

        //#endregion

        //#region collapse Edema assessment

        //bool showEdema = false;
        //if (lblEdemaLeft.SelectedIndex != 0)
        //  showEdema = true;
        //if (lblEdemaRight.SelectedIndex != 0)
        //  showEdema = true;

        //if (lblCompressionDeviceInUseLeft.SelectedIndex != 0)
        //  showEdema = true;
        //if (lblCompressionDeviceInUseRight.SelectedIndex != 0)
        //  showEdema = true;

        //if (showEdema)
        //  cgEdemaAssessment.CollapsedState = NetHealth.WoundExpert.Controls.ContentGroup.CollapseMode.Expanded;
        //else
        //  cgEdemaAssessment.CollapsedState = NetHealth.WoundExpert.Controls.ContentGroup.CollapseMode.Collapsed;

        //#endregion
    }

    private void HideAnswers()
    {
        trEdema.Visible = !Methods.ControlIsEmpty(trEdema);
        trCalfPoint.Visible = !Methods.ControlIsEmpty(trCalfPoint);
        trAnklePoint.Visible = !Methods.ControlIsEmpty(trAnklePoint);
        trFootPoint.Visible = !Methods.ControlIsEmpty(trFootPoint);

        if (!Document.AssessmentNotPerformed.HasValue)
        {
            divAssessmentNotPerformed.Visible = false;
        }

        if (!CurrentFacility.Settings.HasSetting("LowerExtremetyFoot") || this.CurrentFacility.Settings.HasSetting("AccelecareClient"))
            trFootPoint.Visible = false;

        trCompressionDeviceInUse.Visible = !Methods.ControlIsEmpty(trCompressionDeviceInUse);
        if (trCompressionDeviceInUse.Visible)
        {
            trCompressionDeviceUsedCorrectly.Visible = !Methods.ControlIsEmpty(trCompressionDeviceUsedCorrectly); ;
            trCompressionDeviceUsed.Visible = !Methods.ControlIsEmpty(trCompressionDeviceUsed);
        }
        else
        {
            trCompressionDeviceUsed.Visible = false;
            trCompressionDeviceUsedCorrectly.Visible = false;
        }

        cgEdemaAssessment.Visible = !Methods.ControlIsEmpty(cgEdemaAssessment);
        cgNeurologicalRiskAssessment.Visible = !Methods.ControlIsEmpty(cgNeurologicalRiskAssessment);
        cgVascularAssessment.Visible = !Methods.ControlIsEmpty(cgVascularAssessment);

        if (cgVascularAssessment.Visible)
        {
            trPopliteal.Visible = (!DocumentSettings.HasSetting("AccelecareClient") || !Methods.ControlIsEmpty(trPopliteal));
            trDorsalisPedis.Visible = !Methods.ControlIsEmpty(trDorsalisPedis); ;
            trPosteriorTibial.Visible = !Methods.ControlIsEmpty(trPosteriorTibial);
            if (!trPopliteal.Visible && !trDorsalisPedis.Visible && !trPosteriorTibial.Visible)
                trPulses.Visible = false;

            tdLastVascularStudy.Visible = tdLastVascularStudyLabel.Visible = !Methods.ControlIsEmpty(tdLastVascularStudy);
            tdSurgicalCandidate.Visible = tdSurgicalCandidateLabel.Visible = !Methods.ControlIsEmpty(tdSurgicalCandidate);

            if ((!tdLastVascularStudy.Visible && !tdSurgicalCandidate.Visible) || !DocumentSettings.HasSetting("LEALastVascularStudy"))
                tblLastVascularStudy.Visible = false;
        }

        trAnklePressure.Visible = !Methods.ControlIsEmpty(trAnklePressure);
        trBrachialPressure.Visible = !Methods.ControlIsEmpty(trBrachialPressure);
        trABI.Visible = !Methods.ControlIsEmpty(trABI);
        trTBI.Visible = !Methods.ControlIsEmpty(trTBI);
        trToe.Visible = !Methods.ControlIsEmpty(trToe);

        if (!trAnklePressure.Visible && !trBrachialPressure.Visible && !trABI.Visible && !trTBI.Visible && !trToe.Visible)
            trBloodPressures.Visible = false;

        trDopplerDorsalisPedis.Visible = DocumentSettings.HasSetting("AccelecareClient") && (!Methods.ControlIsEmpty(trDopplerDorsalisPedis));
        trDopplerPosteriorTibial.Visible = DocumentSettings.HasSetting("AccelecareClient") && (!Methods.ControlIsEmpty(trDopplerPosteriorTibial));


        trExtremityColor.Visible = !Methods.ControlIsEmpty(trExtremityColor);
        trHairGrowth.Visible = !Methods.ControlIsEmpty(trHairGrowth);
        trTemperatureOfExtremity.Visible = !Methods.ControlIsEmpty(trTemperatureOfExtremity);
        trCapillaryRefill.Visible = !Methods.ControlIsEmpty(trCapillaryRefill);
        trErythema.Visible = !Methods.ControlIsEmpty(trErythema);
        trDependentRubor.Visible = !Methods.ControlIsEmpty(trDependentRubor);
        trHyperpigmentation.Visible = !Methods.ControlIsEmpty(trHyperpigmentation);
        trLipodermatosclerosis.Visible = !Methods.ControlIsEmpty(trLipodermatosclerosis);

        if (!trExtremityColor.Visible && !trHairGrowth.Visible && !trTemperatureOfExtremity.Visible && !trCapillaryRefill.Visible &&
                !trErythema.Visible && !trDependentRubor.Visible && !trHyperpigmentation.Visible && !trLipodermatosclerosis.Visible)
            trExtremityColors.Visible = false;

        cgOffLoading.Visible = !Methods.ControlIsEmpty(cgOffLoading);
        if (cgOffLoading.Visible)
        {
            trOffLoadingDeviceInUse.Visible = !Methods.ControlIsEmpty(trOffLoadingDeviceInUse);
            trOffloadingDeviceUsed.Visible = !Methods.ControlIsEmpty(trOffloadingDeviceUsed);
            trOffloadingDeviceUsedCorrectly.Visible = !Methods.ControlIsEmpty(trOffloadingDeviceUsedCorrectly);
        }
    }

}
