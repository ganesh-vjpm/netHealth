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

public partial class UserControls_PatientSummaryMedicationAdverseReactions : PatientSummaryCustomControl
{
    private List<PatientMedicationDetailTO> _patientMeds = new List<PatientMedicationDetailTO>();

    #region Events

    protected void Page_Load(object sender, EventArgs e)
    {
        cgMedicationAdverseReactions.Title = string.Format("{0} (for {1} - {2} Admission)", SectionName, StartDate.ToShortDateString(), EndDate.ToShortDateString());
        ShowPatientMedicationAdverseReactions();
    }

    protected void rptMedicationAdverseReactions_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            PatientMedicationDetailTO item = (PatientMedicationDetailTO)e.Item.DataItem;

            Label lblReaction = (Label)e.Item.FindControl("lblReaction");

            if (item.AdverseReaction != String.Empty)
                lblReaction.Text = string.Format("{0}, Adverse Reaction: {1}", item.MedicationName, item.AdverseReaction);
        }
    }


    #endregion

    #region Methods

    private void ShowPatientMedicationAdverseReactions()
    {
        _patientMeds = (List<PatientMedicationDetailTO>)HttpContext.Current.Items["patientSummaryMedications"];
        if (_patientMeds == null)
        {
            //no cache, so grab them and cache it for the other controls to use
            _patientMeds = Admission.GetCurrentMedicationsDetails(AdmissionID, 2);
            // Per Defect 1688, switching from the Admission Medications report list to the Current Medications report list
            // No one is quite sure why there are two different reports
            //_patientMeds = Admission.GetAdmissionMedicationsDetails(AdmissionID, 2);

            HttpContext.Current.Items["patientSummaryMedications"] = _patientMeds;
        }

        List<PatientMedicationDetailTO> _patientMedsWithAdverseReactions = new List<PatientMedicationDetailTO>();

        foreach (PatientMedicationDetailTO med in _patientMeds)
            if (med.AdverseReaction != String.Empty)
                _patientMedsWithAdverseReactions.Add(med);


        HasData = (_patientMedsWithAdverseReactions.Count > 0);

        this.Visible = HasData;

        if (HasData)
        {
            rptMedicationAdverseReactions.DataSource = _patientMedsWithAdverseReactions;
            rptMedicationAdverseReactions.DataBind();
        }

    }


    #endregion

}
