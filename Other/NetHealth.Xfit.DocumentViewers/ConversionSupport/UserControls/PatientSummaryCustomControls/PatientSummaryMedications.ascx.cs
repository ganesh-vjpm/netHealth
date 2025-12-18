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

public partial class UserControls_PatientSummaryMedications : PatientSummaryCustomControl
{
    private List<PatientMedicationDetailTO> _patientMeds = new List<PatientMedicationDetailTO>();

    #region Events

    protected void Page_Load(object sender, EventArgs e)
    {
        cgMedications.Title = string.Format("{0} (for {1} - {2} Admission)", SectionName, StartDate.ToShortDateString(), EndDate.ToShortDateString());
        ShowPatientMedications();
    }

    protected void rptMedications_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            PatientMedicationDetailTO item = (PatientMedicationDetailTO)e.Item.DataItem;

            Label lblMedicationName = (Label)e.Item.FindControl("lblMedicationName");
            Label lblDose = (Label)e.Item.FindControl("lblDose");
            Label lblRoute = (Label)e.Item.FindControl("lblRoute");
            Label lblFrequency = (Label)e.Item.FindControl("lblFrequency");
            Label lblStartDate = (Label)e.Item.FindControl("lblStartDate");

            lblMedicationName.Text = item.MedicationName;
            if (item.Dosage != String.Empty)
                lblDose.Text = item.Dosage;
            if (item.RouteDetail != String.Empty)
                lblRoute.Text = item.RouteDetail;
            if (item.Time != String.Empty)
                lblFrequency.Text = item.Time;
            if (item.StartDate.HasValue)
                lblStartDate.Text = item.StartDate.Value.ToShortDateString();

        }
    }


    #endregion

    #region Methods

    public class PatientMedicationComparer : IComparer<PatientMedicationDetailTO>
    {
      public int Compare(PatientMedicationDetailTO m1, PatientMedicationDetailTO m2)
      {
        if (!m1.StartDate.HasValue && !m2.StartDate.HasValue)
          return 0;
        else if (m1.StartDate.HasValue && !m2.StartDate.HasValue)
          return -1;
        else if (!m1.StartDate.HasValue && m2.StartDate.HasValue)
          return 1;
        else if (m1.StartDate.Value > m2.StartDate.Value)
          return -1;
        else if (m1.StartDate.Value < m2.StartDate.Value)
          return 1;
        else
          return 0;
      }
    }

    private void ShowPatientMedications()
    {
        _patientMeds = (List<PatientMedicationDetailTO>)HttpContext.Current.Items["patientSummaryMedications"];
        List<PatientMedicationDetailTO> displayedMedications = new List<PatientMedicationDetailTO>();
        if (_patientMeds == null)
        {
            //no cache, so grab them and cache it for the other controls to use
            _patientMeds = Admission.GetCurrentMedicationsDetails(AdmissionID, 2);
            // Per Defect 1688, switching from the Admission Medications report list to the Current Medications report list
            // No one is quite sure why there are two different reports
            //_patientMeds = Admission.GetAdmissionMedicationsDetails(AdmissionID, 2);

            HttpContext.Current.Items["patientSummaryMedications"] = _patientMeds;
        }
        if (_patientMeds.Count > 0)
        {
            foreach (PatientMedicationDetailTO med in _patientMeds)
                if (med.Active)
                    displayedMedications.Add(med);
        }

        displayedMedications.Sort(new PatientMedicationComparer());

        HasData = (displayedMedications.Count > 0);

        this.Visible = HasData;

        if (HasData)
        {
            rptMedications.DataSource = displayedMedications;
            rptMedications.DataBind();
        }

    }


    #endregion

}
