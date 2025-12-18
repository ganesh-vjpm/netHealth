using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;

public partial class DocumentViewers_ImmunizationsDocumentViewer : DocumentViewer<ImmunizationsDocument>
{
  public override void RenderViewer()
  {

    List<Immunization> orderedImmunizations = Document.Immunizations.OrderBy(imm => imm.ShortDescription).ThenByDescending(imm => imm.DateOfImmunization).ToList();

    rptImmunizations.DataSource = orderedImmunizations;
    rptImmunizations.DataBind();
  }

  #region Data Binding Events

  protected void rptImmunizations_ItemDataBound(object sender, RepeaterItemEventArgs e)
  {
      if (e.Item.ItemType == ListItemType.Header)
      {
          if (Document.PublicityConceptName.HasValue())
              ((Label)e.Item.FindControl("lblPublicityCode")).Text = Document.PublicityConceptName;
          else
              ((HtmlTableRow)e.Item.FindControl("trPublicityCode")).Visible = false;

          if (Document.ProtectionIndicator.HasValue())
              ((Label)e.Item.FindControl("lblProtectionIndicator")).Text = Document.ProtectionIndicator;
          else
              ((HtmlTableRow)e.Item.FindControl("trProtectionIndicator")).Visible = false;
      }
    if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
    {
      string displayDate = "" ;
      string displayTime = "" ;
      Immunization immunization = (Immunization)e.Item.DataItem;

      Label lblShortDescription = (Label)e.Item.FindControl("lblShortDescription");
      Label lblFullName = (Label)e.Item.FindControl("lblFullName");
      Label lblCVXCode = (Label)e.Item.FindControl("lblCVXCode");

      lblShortDescription.Text = immunization.ShortDescription;
      lblFullName.Text = immunization.FullVaccineName;
      lblCVXCode.Text = immunization.CVXCode;

      if (immunization.ManufacturerName.HasValue())
      {
          ((Label)e.Item.FindControl("lblManufacturer")).Text = immunization.ManufacturerName;
          ((Label)e.Item.FindControl("lblMVXCode")).Text = immunization.MVXCode;
      }
      else
      {
          ((HtmlTableRow)e.Item.FindControl("trManufacturer")).Visible = false;
          ((HtmlTableRow)e.Item.FindControl("trManufacturerCode")).Visible = false;
      }

      if (immunization.InformationSourceConceptName.HasValue())
          ((Label)e.Item.FindControl("lblImmunizationSource")).Text = immunization.InformationSourceConceptName;
      else
          ((HtmlTableRow)e.Item.FindControl("trImmunizationSource")).Visible = false;

      if (immunization.RefusalReasonConceptName.HasValue())
          ((Label)e.Item.FindControl("lblRefusalReason")).Text = immunization.RefusalReasonConceptName;
      else
          ((HtmlTableRow)e.Item.FindControl("trRefusalReason")).Visible = false;

      if (immunization.ImmunityConceptName.HasValue())
          ((Label)e.Item.FindControl("lblDiseaseImmunity")).Text = immunization.ImmunityConceptName;
      else
          ((HtmlTableRow)e.Item.FindControl("trDiseaseImmunity")).Visible = false;

      if (immunization.AdministrativeNotes.HasValue())
          ((Label)e.Item.FindControl("lblAdministrativeNotes")).Text = immunization.AdministrativeNotes;
      else
          ((HtmlTableRow)e.Item.FindControl("trAdministrativeNotes")).Visible = false;

      //Sub Table Left Side
      if (immunization.DateOfImmunization.HasValue)
          displayDate = immunization.DateOfImmunization.Value.ToShortDateString();
      if (immunization.TimeOfImmunization.HasValue)
          displayTime = immunization.TimeOfImmunization.Value.ToString(SessionManager.TimeDisplayFormat);
      if (displayDate.HasValue() || displayTime.HasValue())
          ((Label)e.Item.FindControl("lblDateAndTime")).Text = displayDate + " " + displayTime;
      else
          ((HtmlTableRow)e.Item.FindControl("trDateAndTime")).Visible = false;

      
      if (immunization.NextDue.HasValue)
          ((Label)e.Item.FindControl("lblNextDue")).Text = immunization.NextDue.Value.ToShortDateString();
      else
          ((HtmlTableRow)e.Item.FindControl("trNextDue")).Visible = false;


      if (immunization.AdminRouteConceptName.HasValue())
          ((Label)e.Item.FindControl("lblAdministrationRoute")).Text = immunization.AdminRouteConceptName;
      else
          ((HtmlTableRow)e.Item.FindControl("trAdministrationRoute")).Visible = false;

      if (immunization.OrderingPhysicianName.HasValue())
          ((Label)e.Item.FindControl("lblOrderedBy")).Text = immunization.OrderingPhysicianName;
      else
          ((HtmlTableRow)e.Item.FindControl("trOrderedBy")).Visible = false;

      if (immunization.AdminSiteConceptName.HasValue())
          ((Label)e.Item.FindControl("lblAdministrationSite")).Text = immunization.AdminSiteConceptName;
      else
          ((HtmlTableRow)e.Item.FindControl("trAdministrationSite")).Visible = false;

      //Sub Table Right Side
      if (immunization.AmountAdministered.HasValue() || immunization.Units.HasValue())
          ((Label)e.Item.FindControl("lblAmountAdministered")).Text = immunization.AmountAdministered + " " + immunization.Units;
      else
          ((HtmlTableRow)e.Item.FindControl("trAmountAdministered")).Visible = false;

      if (immunization.AdministeringPhysicianName.HasValue() || immunization.AdministeringClinicianName.HasValue())
      {
          ((Label)e.Item.FindControl("lblAdministeredBy")).Text = immunization.AdministeringPhysicianName.HasValue() ? immunization.AdministeringPhysicianName : immunization.AdministeringClinicianName;
      }
      else
          ((HtmlTableRow)e.Item.FindControl("trAdministeredBy")).Visible = false;

      if (immunization.VaccineLotNumber.HasValue() || immunization.Units.HasValue())
          ((Label)e.Item.FindControl("lblLotNumber")).Text = immunization.VaccineLotNumber;
      else
          ((HtmlTableRow)e.Item.FindControl("trLotNumber")).Visible = false;

      if (immunization.VaccineExpirationDate.HasValue)
          ((Label)e.Item.FindControl("lblExpDate")).Text = immunization.VaccineExpirationDate.ToShortDateString();
      else
          ((HtmlTableRow)e.Item.FindControl("trExpDate")).Visible = false;

      if (immunization.FundingConceptName.HasValue())
          ((Label)e.Item.FindControl("lblFunding")).Text = immunization.FundingConceptName;
      else
          ((HtmlTableRow)e.Item.FindControl("trFunding")).Visible = false;

      if (!String.IsNullOrEmpty(immunization.VaccineTypeCVXCode1))
      {
          if (immunization.VaccineTypeShortDescription1.HasValue())
              ((Label)e.Item.FindControl("lblVaccineType1")).Text = immunization.VaccineTypeShortDescription1;
          else
              ((HtmlTableRow)e.Item.FindControl("trVaccineType1")).Visible = false;
          if (immunization.VaccinePublishedDate1.HasValue)
              ((Label)e.Item.FindControl("lblDatePublished1")).Text = immunization.VaccinePublishedDate1.ToShortDateString();
          else
              ((HtmlTableRow)e.Item.FindControl("trDatePublished1")).Visible = false;
          if (immunization.VaccinePresentedDate1.HasValue)
              ((Label)e.Item.FindControl("lblDatePresented1")).Text = immunization.VaccinePresentedDate1.ToShortDateString();
          else
              ((HtmlTableRow)e.Item.FindControl("trDatePresented1")).Visible = false;
      }
      else
      {
          ((HtmlTableRow)e.Item.FindControl("trVaccineType1")).Visible = false;
          ((HtmlTableRow)e.Item.FindControl("trDatePublished1")).Visible = false;
          ((HtmlTableRow)e.Item.FindControl("trDatePresented1")).Visible = false;
      }
      if (!String.IsNullOrEmpty(immunization.VaccineTypeCVXCode2))
      {
          if (immunization.VaccineTypeShortDescription2.HasValue())
              ((Label)e.Item.FindControl("lblVaccineType2")).Text = immunization.VaccineTypeShortDescription2;
          else
              ((HtmlTableRow)e.Item.FindControl("trVaccineType2")).Visible = false;
          if (immunization.VaccinePublishedDate2.HasValue)
              ((Label)e.Item.FindControl("lblDatePublished2")).Text = immunization.VaccinePublishedDate2.ToShortDateString();
          else
              ((HtmlTableRow)e.Item.FindControl("trDatePublished2")).Visible = false;
          if (immunization.VaccinePresentedDate2.HasValue)
              ((Label)e.Item.FindControl("lblDatePresented2")).Text = immunization.VaccinePresentedDate2.ToShortDateString();
          else
              ((HtmlTableRow)e.Item.FindControl("trDatePresented2")).Visible = false;
      }
      else
      {
          ((HtmlTableRow)e.Item.FindControl("trVaccineType2")).Visible = false;
          ((HtmlTableRow)e.Item.FindControl("trDatePublished2")).Visible = false;
          ((HtmlTableRow)e.Item.FindControl("trDatePresented2")).Visible = false;
      }
      if (!String.IsNullOrEmpty(immunization.VaccineTypeCVXCode3))
      {
          if (immunization.VaccineTypeShortDescription3.HasValue())
              ((Label)e.Item.FindControl("lblVaccineType3")).Text = immunization.VaccineTypeShortDescription3;
          else
              ((HtmlTableRow)e.Item.FindControl("trVaccineType3")).Visible = false;
          if (immunization.VaccinePublishedDate3.HasValue)
              ((Label)e.Item.FindControl("lblDatePublished3")).Text = immunization.VaccinePublishedDate3.ToShortDateString();
          else
              ((HtmlTableRow)e.Item.FindControl("trDatePublished3")).Visible = false;
          if (immunization.VaccinePresentedDate3.HasValue)
              ((Label)e.Item.FindControl("lblDatePresented3")).Text = immunization.VaccinePresentedDate3.ToShortDateString();
          else
              ((HtmlTableRow)e.Item.FindControl("trDatePresented3")).Visible = false;
      }
      else
      {
          ((HtmlTableRow)e.Item.FindControl("trVaccineType3")).Visible = false;
          ((HtmlTableRow)e.Item.FindControl("trDatePublished3")).Visible = false;
          ((HtmlTableRow)e.Item.FindControl("trDatePresented3")).Visible = false;
      }


    }
  }

  #endregion
}
