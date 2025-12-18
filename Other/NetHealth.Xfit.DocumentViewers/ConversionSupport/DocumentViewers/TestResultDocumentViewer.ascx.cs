using System;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Collections.Generic;
using System.Linq;
using NetHealth.WoundExpert.BasePages;
using NetHealth.WoundExpert.Business;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Security;
using NetHealth.WoundExpert.TransferObjects;
using NetHealth.WoundExpert.ExtensionMethods;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.DocumentUtilities.Interfaces;


public partial class DocumentViewers_TestResultDocumentViewer : DocumentViewer<TestResultDocument>, IDocumentPropertiesViewer
{
    public override void RenderViewer()
    {
        TestResultDocument doc = this.Document;
        BindData();
    }

    protected void BindData()
    {
        string formalName = String.Format("{0}, {1} {2}", Document.Properties.Patient.LastName, Document.Properties.Patient.FirstName, Document.Properties.Patient.MiddleName);
        cgDemographicInformation.Title = String.Format("{0} ({1})", formalName, Document.Properties.Patient.PatientNumber);
        if (!String.IsNullOrEmpty(Document.Test))
            lblTestName.Text = Document.Test;
        else
            trTestName.Visible = false;
        if (Document.DateOfTest.HasValue)
            lblReportDate.Text = Document.DateOfTest.Value.ToString("MM/dd/yyyy");
        else
            trReportDate.Visible = false;
        if (!String.IsNullOrEmpty(Document.TestResultStatus))
            lblTestStatus.Text = Document.TestResultStatus;
        else
            trTestStatus.Visible = false;
        //Display Discrete Result Data, Testing Facility and Specimen Information
        if (Document.Results.Count > 0)
        {
            List<List<TestResult>> groupedTestResults = new List<List<TestResult>>();
            if (Document.Results.Where(r => r.ParentTestResultID.HasValue).Count() > 0)
            {
                var parentResults = Document.Results.Where(r => !r.ParentTestResultID.HasValue);
                foreach (TestResult tr in parentResults)
                {
	                List<TestResult> resultGroup = new List<TestResult>();
	                resultGroup.Add(tr);
	                resultGroup.AddRange(Document.Results.Where(r => r.ParentTestResultID.HasValue && r.ParentTestResultID == tr.TestResultID));
	                groupedTestResults.Add(resultGroup);
                }
            }
            else
                groupedTestResults.Add(Document.Results);
            lvAllTestResults.Visible = true;
            lvAllTestResults.DataSource = groupedTestResults;
            lvAllTestResults.DataBind();
        }
        else
            lvAllTestResults.Visible = false;
        if (Document.TestingFacilityID.HasValue)
        {
            TestingFacilityTO TestingFacilityData = new TestingFacilityTO();
            TestingFacilityData = TestingFacility.GetTestingFacility(Document.TestingFacilityID.Value);
            if (!String.IsNullOrEmpty(TestingFacilityData.TestingFacilityName))
                lblTestingFacilityName.Text = TestingFacilityData.TestingFacilityName;
            else
                trTestingFacilityName.Visible = false;
            String address = TestingFacilityData.Address.FormattedAddress();
            if (!String.IsNullOrEmpty(address))
            {
                if ((!String.IsNullOrEmpty(TestingFacilityData.Country)) || (!String.IsNullOrEmpty(TestingFacilityData.CountryCode)))
                {
                    address += "<br />";
                    if (!String.IsNullOrEmpty(TestingFacilityData.Country))
                        address += TestingFacilityData.Country;
                    if (!String.IsNullOrEmpty(TestingFacilityData.CountryCode))
                        address += " " + TestingFacilityData.CountryCode;
                }
                lblTestingFacilityAddress.Text = address;
            }
            else
                trTestingFacilityAddress.Visible = false;
        }
        else
        {
            trTestingFacilityName.Visible = false;
            trTestingFacilityAddress.Visible = false;
        }
        if (!String.IsNullOrEmpty(Document.SpecimenSource))
            lblSpecimenSource.Text = Document.SpecimenSource;
        else
            trSpecimenSource.Visible = false;
        if (Document.SpecimenCollectionStartDate.HasValue)
            lblSpecimenCollectionStartDate.Text = Document.SpecimenCollectionStartDate.Value.ToString("MM/dd/yyyy");
        else
            trSpecimenCollectionStartDate.Visible = false;
        if (Document.SpecimenCollectionEndDate.HasValue)
            lblSpecimenCollectionEndDate.Text = Document.SpecimenCollectionEndDate.Value.ToString("MM/dd/yyyy");
        else
            trSpecimenCollectionEndDate.Visible = false;
        if (!String.IsNullOrEmpty(Document.SpecimenRejectReason))
            lblSpecimenRejectReason.Text = Document.SpecimenRejectReason;
        else
            trSpecimenRejectReason.Visible = false;
        if (!String.IsNullOrEmpty(Document.SpecimenQuality))
            lblSpecimenQuality.Text = Document.SpecimenQuality;
        else
            trSpecimenQuality.Visible = false;
        if (!String.IsNullOrEmpty(Document.SpecimenAppropriateness))
            lblSpecimenAppropriateness.Text = Document.SpecimenAppropriateness;
        else
            trSpecimenAppropriateness.Visible = false;
        if (!String.IsNullOrEmpty(Document.SpecimenCondition))
            lblSpecimenCondition.Text = Document.SpecimenCondition;
        else
            trSpecimenCondition.Visible = false;
        if (!String.IsNullOrEmpty(Document.Comments))
            lblComments.Text = Document.Comments;
        if (!String.IsNullOrEmpty(Document.ObservationResults))
        {
            lblObservationResults.Text = Document.ObservationResults.Replace("\n", "<br/>").Replace(" ", "&nbsp;");
            if (Document.Results.Count > 0)
                lblObservationResults.Text = "<br /><b>Result Text:</b><br />  " + lblObservationResults.Text;
            lblObservationResults.Visible = true;
        }
        else
        {
            lblObservationResults.Visible = false;
        }
    }

    #region IDocumentPropertiesViewer Members

    public DocumentProperties DocumentProperties { get; set; }

    public void HideProperties()
    {
        //Do Nothing
    }

    #endregion
    protected void lvTestResults_SelectedIndexChanged(object sender, EventArgs e)
    {

    }

    protected void lvTestResults_ItemDataBound(object sender, System.Web.UI.WebControls.ListViewItemEventArgs e)
    {
        TestResult tr = (TestResult)e.Item.DataItem;
        Label lblResult = (Label)e.Item.FindControl("lblResult");
        if (tr.Result.HasValue)
            lblResult.Text = tr.Result.ToString();
        else if (!String.IsNullOrEmpty(tr.TextResult))
            lblResult.Text = tr.TextResult;
        Label lblRange = (Label)e.Item.FindControl("lblRange");
        if (tr.LoNormValue.HasValue || tr.HiNormValue.HasValue)
        {
            if (!tr.HiNormValue.HasValue)
                lblRange.Text = ">= " + tr.LoNormValue.Value.ToString();
            else if (!tr.LoNormValue.HasValue)
                lblRange.Text = "<= " + tr.HiNormValue.Value.ToString();
            else
                lblRange.Text = tr.LoNormValue.Value.ToString() + " - " + tr.HiNormValue.Value.ToString();
        }
        else if (!String.IsNullOrEmpty(tr.ReferenceRange))
            lblRange.Text = tr.ReferenceRange;
        var lblAbnormalFlag = e.Item.FindControl("lblAbnormalFlag") as Label;
        var trResult = e.Item.FindControl("trResult") as HtmlTableRow;
        if (!String.IsNullOrEmpty(lblAbnormalFlag.Text) && lblAbnormalFlag.Text.ToUpper() != "N")
            trResult.Style["color"] = "Red";
    }

    protected void lvAllTestResults_ItemDataBound(object sender, ListViewItemEventArgs e)
    {
        if (e.Item.ItemType == ListViewItemType.DataItem)
        {
            ListView lvTestResults = (ListView)e.Item.FindControl("lvTestResults");
            var data = (List<TestResult>)e.Item.DataItem;
            lvTestResults.DataSource = data;
            lvTestResults.DataBind();
        }
    }
}