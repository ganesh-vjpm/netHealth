using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.Business;
using NetHealth.WoundExpert.TransferObjects;
using NetHealth.WoundExpert.DocumentUtilities.Interfaces;
using System.Text;
using StructureMap.Attributes;
using NetHealth.EHR.Domain.Contracts;

public partial class DocumentViewers_ProgressNoteDocumentViewer : DocumentViewer<ProgressNoteDocument>, IDocumentPropertiesViewer, INotesViewer
{
        [SetterProperty]
        public ICodeTableService _codeTableService { get; set; }

		protected override void OnLoad(EventArgs e)
		{
            ucDocPropViewer.DocumentFacilityOptions = this.DocumentFacilityOptions;

            ucDocPropViewer.Document = Document;
            ucDocPropViewer.DocumentFacilityOptions = this.DocumentFacilityOptions;
            ucDocPropViewer.DocumentProperties = Document.Properties;

			base.OnLoad(e);
		}

    public override void RenderViewer()
    {
        if (!String.IsNullOrEmpty(this.Document.SubjectiveSection) || !String.IsNullOrEmpty(this.Document.PhysicianSubjectiveSection) || this.Document.SubjectiveManualContributions.Any())
        {
            lblSubjective.InnerHtml = FormatLineBreaks(HttpUtility.HtmlDecode(this.Document.SubjectiveSection), this.Document) + "<br /><br />" + FormatLineBreaks(HttpUtility.HtmlDecode(this.Document.PhysicianSubjectiveSection), this.Document);
            lblSubjectiveContributor.InnerHtml = FormatContributorList(this.Document.SubjectiveManualContributions);
        }
          
        else
            cgSubjective.Visible = false;

        if (!String.IsNullOrEmpty(this.Document.ObjectiveSection) || !String.IsNullOrEmpty(this.Document.PhysicianObjectiveSection) || this.Document.ObjectiveManualContributions.Any())
        {
            lblObjective.InnerHtml = FormatLineBreaks(HttpUtility.HtmlDecode(this.Document.ObjectiveSection), this.Document) + "<br /><br />" + FormatLineBreaks(HttpUtility.HtmlDecode(this.Document.PhysicianObjectiveSection), this.Document);
            lblObjectiveContributor.InnerHtml = FormatContributorList(this.Document.ObjectiveManualContributions);
        }

        else
            cgObjective.Visible = false;

        if (!String.IsNullOrEmpty(this.Document.AssessmentSection) || !String.IsNullOrEmpty(this.Document.PhysicianAssessmentSection) || this.Document.AssessmentManualContributions.Any())
        {
            lblAssessment.InnerHtml = FormatLineBreaks(HttpUtility.HtmlDecode(this.Document.AssessmentSection), this.Document) + "<br /><br />" + FormatLineBreaks(HttpUtility.HtmlDecode(this.Document.PhysicianAssessmentSection), this.Document);
            lblAssessmentContributor.InnerHtml = FormatContributorList(this.Document.AssessmentManualContributions);
        }
        else
            cgAssessment.Visible = false;

        if (!String.IsNullOrEmpty(this.Document.DiagnosisSection))
        {
		    lblDiagnosis.InnerHtml = FormatLineBreaks(HttpUtility.HtmlDecode(this.Document.DiagnosisSection), this.Document);
            cgDiagnosis.Visible = true;
        }
        else
            cgDiagnosis.Visible = false;

        if (!String.IsNullOrEmpty(this.Document.PlanSection) || !String.IsNullOrEmpty(this.Document.PhysicianPlanSection) || this.Document.PlanManualContributions.Any())
        {
            lblPlan.InnerHtml = FormatLineBreaks(HttpUtility.HtmlDecode(this.Document.PlanSection), this.Document) + "<br /><br />" + FormatLineBreaks(HttpUtility.HtmlDecode(this.Document.PhysicianPlanSection), this.Document);
            lblPlanContributor.InnerHtml = FormatContributorList(this.Document.PlanManualContributions);
        }
        else
            cgPlan.Visible = false;

        if (!String.IsNullOrEmpty(this.Document.ProceduresSection) || !String.IsNullOrEmpty(this.Document.PhysicianProceduresSection) || this.Document.ProceduresManualContributions.Any())
        {
            lblProcedures.InnerHtml = FormatLineBreaks(HttpUtility.HtmlDecode(this.Document.ProceduresSection), this.Document) + "<br /><br />" + FormatLineBreaks(HttpUtility.HtmlDecode(this.Document.PhysicianProceduresSection), this.Document);
            lblProceduresContributor.InnerHtml = FormatContributorList(this.Document.ProceduresManualContributions);
        }
        else
            cgProcedures.Visible = false;

        if (CurrentFacility.Settings.HasSetting("ShowPCPNameInProgressNote"))
        {
            PatientDocument patient = DocumentLibrary.Find<PatientDocument>(this.Document.Properties.Patient.ID.Value);
            if (patient.PrimaryCarePhysician != null)
                lblPCP.Text = patient.PrimaryCarePhysician.FormalName;
        }
        else
            trPCP.Visible = false;

        if (CurrentFacility.Settings.HasSetting(NetHealth.AccessControl.FacilitySettings.SHOW_VISIT_TYPE_IN_PROGRESSNOTE))
        {
            if (Document.Properties.VisitID.HasValue)
            {
                VisitTO visit = Visit.GetVisit(Document.Properties.VisitID.Value);

                if (visit?.VisitTypeID != null)
                {
                    var type = _codeTableService.GetCurrentItems("VisitType", this.CurrentFacility.FacilityList).FirstOrDefault(a => a.Code == visit.VisitTypeID);
                    lblVisitType.Text = type?.CodeValue;
                }
            }
        }
        else
        {
            trVisitType.Visible = false;
        }
    }

    protected string FormatContributorList(List<Contribution> contributors)
    {
        if (!contributors.Any())
        {
            return "";
        }
        else
        {
            StringBuilder sb = new StringBuilder();
            foreach (var contributor in contributors)
            {
                sb.Append(string.Format("<span><em>{0}</em></span><br />", contributor.Format(this.CurrentFacility.HourDifferenceBetweenPittsburgh, SessionManager.TwentyFourHourTime)));
            }
            return sb.ToString();
        }
    }

            protected string FormatLineBreaks(string text , ProgressNoteDocument document)
    {
        if (document.Properties.DateAdded < Convert.ToDateTime("07/10/2010")) //Date of our Q2 release. Current RTF Control was making extra line breaks in IE
        {
            return Formatting.ReplaceLineBreaksForHTML(text);
        }
        else
        {
            return text;
        }
    }

		#region IDocumentPropertiesViewer Members

		public DocumentProperties docProperties { get; set; }

		public NetHealth.WoundExpert.DocumentUtilities.DocumentProperties DocumentProperties
		{
			get
			{
				return docProperties;
			}
			set
			{
				docProperties = value;
			}
		}

		public void HideProperties()
		{
		}

		#endregion

        #region INotesViewer Members

        public void SetNotes(string notes)
        {
            //No notes
        }

        #endregion
}
