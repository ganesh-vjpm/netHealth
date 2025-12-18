using System;
using System.Text;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Collections.Generic;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using NetHealth.WoundExpert.Business;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Controls;
using NetHealth.WoundExpert.TransferObjects;
using NetHealth.WoundExpert.Collections;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities;

public partial class UserControls_PatientSummaryRiskAssessments : PatientSummaryCustomControl
{
    private List<OptionPlusTO> _riskAssessments = new List<OptionPlusTO>();

    #region Events

    protected void Page_Load(object sender, EventArgs e)
    {
        cgRiskAssessments.Title = SectionName;
        ShowPatientRiskAssessments();
    }

    protected void rptRiskAssessments_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            OptionPlusTO item = (OptionPlusTO)e.Item.DataItem;

            Label lblRiskAssessment = (Label)e.Item.FindControl("lblRiskAssessment");
            Label lblRiskLevel = (Label)e.Item.FindControl("lblRiskLevel");
            Label lblLastAssessmentDate = (Label)e.Item.FindControl("lblLastAssessmentDate");

            lblRiskAssessment.Text = item.Description;
            lblRiskLevel.Text = item.Value;
            lblLastAssessmentDate.Text = item.ExtraInfo;

        }
    }


    #endregion

    #region Methods

    private void ShowPatientRiskAssessments()
    {

      FallRiskDocument latestPatientFallAssessmentInstance = new FallRiskDocument();
      latestPatientFallAssessmentInstance = DocumentLibrary.Find<FallRiskDocument>(this.PatientID, this.VisitID);//FallAssessment.GetLatestPatientFallAssessmentInstance(this.VisitID, this.PatientID, this.StartDate);

    if (latestPatientFallAssessmentInstance != null)
        {
            OptionPlusTO opt = new OptionPlusTO();
            opt.Description = "Fall Risk Assessment";
            opt.Value = latestPatientFallAssessmentInstance.RiskLevel;
      opt.ExtraInfo = latestPatientFallAssessmentInstance.Properties.DocumentDateTime.ToShortDateString();
            _riskAssessments.Add(opt);
        }

    NutritionRiskDocument latestPatientNutritionAssessmentInstance = new NutritionRiskDocument();
    latestPatientNutritionAssessmentInstance = DocumentLibrary.Find<NutritionRiskDocument>(this.PatientID, this.VisitID);//NutritionAssessment.GetLatestPatientNutritionAssessmentInstance(this.VisitID, this.PatientID, this.StartDate);

    if (latestPatientNutritionAssessmentInstance != null)
        {
            OptionPlusTO opt = new OptionPlusTO();
            opt.Description = "Nutrition Risk Assessment";
            opt.Value = latestPatientNutritionAssessmentInstance.RiskLevel;
      opt.ExtraInfo = latestPatientNutritionAssessmentInstance.Properties.DocumentDateTime.ToShortDateString();
            _riskAssessments.Add(opt);
        }

    PressureUlcerRiskDocument latestPatientPressureUlcerAssessmentInstance = new PressureUlcerRiskDocument();
    latestPatientPressureUlcerAssessmentInstance = DocumentLibrary.Find<PressureUlcerRiskDocument>(this.PatientID, this.VisitID);//PressureUlcerAssessment.GetLatestPatientPressureUlcerAssessmentInstance(this.VisitID, this.PatientID, this.StartDate);

    if (latestPatientPressureUlcerAssessmentInstance != null)
        {
            OptionPlusTO opt = new OptionPlusTO();
            opt.Description = "Pressure Ulcer Risk Assessment";
            opt.Value = latestPatientPressureUlcerAssessmentInstance.RiskLevel;
      opt.ExtraInfo = latestPatientPressureUlcerAssessmentInstance.Properties.DocumentDateTime.ToShortDateString();
            _riskAssessments.Add(opt);
        }

        HasData = (_riskAssessments.Count > 0);

        this.Visible = HasData;

        if (HasData)
        {
            rptRiskAssessments.DataSource = _riskAssessments;
            rptRiskAssessments.DataBind();
        }

    }


    #endregion

}
