<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_ImmunizationsDocumentViewer" Codebehind="ImmunizationsDocumentViewer.ascx.cs" %>
<WoundExpert:ContentGroup ID="cgImmunizations" runat="server" Title="Immunizations" CssClass="cg" BodyCSSClass="cgBodyNoBG">
</WoundExpert:ContentGroup>
<asp:Repeater runat="server" ID="rptImmunizations" OnItemDataBound="rptImmunizations_ItemDataBound">
  <HeaderTemplate>
    <table width="100%">
        <tr id='trPublicityCode' runat='server'>
          <td colspan="3" style="font-weight: bold">
            Publicity:
          </td>
          <td colspan="4">
            <asp:Label runat="server" ID="lblPublicityCode" />
          </td>
        </tr>
        <tr id='trProtectionIndicator' runat='server'>
          <td colspan="3" style="font-weight: bold">
            Protect Immunization Information?
          </td>
          <td colspan="4">
            <asp:Label runat="server" ID="lblProtectionIndicator" />
          </td>
        </tr>
        <tr>
          <td colspan='7'>&nbsp;</td>
        </tr>

  </HeaderTemplate>
  <ItemTemplate>
    <tr>
      <td colspan='6' style="font-weight:bolder">
        <asp:Label runat='server' ID='lblShortDescription'/>
      </td>
      <td style="font-weight: bold">CVX Code: <asp:Label runat="server" ID="lblCVXCode"></asp:Label></td>
    </tr>
    <tr>
      <td width='30'>&nbsp;</td>
      <td colspan="6">
        <asp:Label runat="server" ID="lblFullName"></asp:Label>
      </td>
    </tr>
    <tr id='trManufacturer' runat='server'>
      <td width='30'>&nbsp;</td>
      <td colspan="2" style="font-weight: bold">
        Manufacturer:
      </td>
      <td colspan="4">
        <asp:Label runat="server" ID="lblManufacturer" />
      </td>
    </tr>
    <tr id='trManufacturerCode' runat='server'>
      <td width='30'>&nbsp;</td>
      <td colspan="2" style="font-weight: bold">
        Manufacturer Code:
      </td>
      <td colspan="4">
        <asp:Label runat="server" ID="lblMVXCode" />
      </td>
    </tr>
    <tr id='trImmunizationSource' runat='server'>
      <td width='30'>&nbsp;</td>
      <td colspan="2" style="font-weight: bold">
        Immunization Source:
      </td>
      <td colspan="4">
        <asp:Label runat="server" ID="lblImmunizationSource" />
      </td>
    </tr>
    <tr id='trRefusalReason' runat='server'>
      <td width='30'>&nbsp;</td>
      <td colspan="2" style="font-weight: bold">
        Refusal Reason:
      </td>
      <td colspan="4">
        <asp:Label runat="server" ID="lblRefusalReason" />
      </td>
    </tr>
    <tr id='trDiseaseImmunity' runat='server'>
      <td width='30'>&nbsp;</td>
      <td colspan="2" style="font-weight: bold">
        Disease w/ Presumed Immunity:
      </td>
      <td colspan="4">
        <asp:Label runat="server" ID="lblDiseaseImmunity" />
      </td>
    </tr>
    <tr id='trAdministrativeNotes' runat='server'>
      <td width='30'>&nbsp;</td>
      <td colspan="2" style="font-weight: bold">
        Administrative Notes:
      </td>
      <td colspan="4">
        <asp:Label runat="server" ID="lblAdministrativeNotes" />
      </td>
    </tr>
    <tr id='trSubTable' runat='server'>
      <td width='30'>&nbsp;</td>
      <td colspan="3">
        <table width="100%">
            <tr id='trDateAndTime' runat='server' width="100%">
              <td style="font-weight: bold">
                Date of Immunization:
              </td>
              <td>
                <asp:Label runat="server" ID="lblDateAndTime" />
              </td>
            </tr>
            <tr id='trAmountAdministered' runat='server' width="100%">
              <td style="font-weight: bold">
                Amount Administered:
              </td>
              <td>
                <asp:Label runat="server" ID="lblAmountAdministered" />
              </td>
            </tr>
            <tr id='trAdministeredBy' runat='server' width="100%">
              <td style="font-weight: bold">
                Administered By:
              </td>
              <td>
                <asp:Label runat="server" ID="lblAdministeredBy" />
              </td>
            </tr>
            <tr id='trLotNumber' runat='server' width="100%">
              <td style="font-weight: bold">
                Vaccine Lot #:
              </td>
              <td>
                <asp:Label runat="server" ID="lblLotNumber" />
              </td>
            </tr>
            <tr id='trExpDate' runat='server' width="100%">
              <td style="font-weight: bold">
                Vaccine Exp Date:
              </td>
              <td>
                <asp:Label runat="server" ID="lblExpDate" />
              </td>
            </tr>            
        </table>
      </td>
      <td colspan="3">
        <table width="100%">
            <tr id='trNextDue' runat='server' width="100%">
              <td style="font-weight: bold">
                Next Due:
              </td>
              <td>
                <asp:Label runat="server" ID="lblNextDue" />
              </td>
            </tr>
            <tr id='trOrderedBy' runat='server' width="100%">
              <td style="font-weight: bold">
                Ordered By:
              </td>
              <td>
                <asp:Label runat="server" ID="lblOrderedBy" />
              </td>
            </tr>
            <tr id='trAdministrationRoute' runat='server' width="100%">
              <td style="font-weight: bold">
                Administration Route:
              </td>
              <td>
                <asp:Label runat="server" ID="lblAdministrationRoute" />
              </td>
            </tr>
            <tr id='trAdministrationSite' runat='server' width="100%">
              <td style="font-weight: bold">
                Administration Site:
              </td>
              <td>
                <asp:Label runat="server" ID="lblAdministrationSite" />
              </td>
            </tr>
        </table>
      </td>
    </tr>
    <tr id='trFunding' runat='server'>
      <td width='30'>&nbsp;</td>
      <td colspan="2" style="font-weight: bold">
        Vaccine Funding Program Eligibility:
      </td>
      <td colspan="4">
        <asp:Label runat="server" ID="lblFunding" />
      </td>
    </tr>
    <tr id='trVaccineType1' runat='server'>
      <td width='30'>&nbsp;</td>
      <td colspan="2" style="font-weight: bold">
        Vaccine Information Statement Type:
      </td>
      <td colspan="4">
        <asp:Label runat="server" ID="lblVaccineType1" />
      </td>
    </tr>
    <tr id='trDatePublished1' runat='server'>
      <td width='30'>&nbsp;</td>
      <td width='30'>&nbsp;</td>
      <td colspan="2" style="font-weight: bold">
        Date Vaccination Information Statement Published:
      </td>
      <td colspan="3">
        <asp:Label runat="server" ID="lblDatePublished1" />
      </td>
    </tr>
    <tr id='trDatePresented1' runat='server'>
      <td width='30'>&nbsp;</td>
      <td width='30'>&nbsp;</td>
      <td colspan="2" style="font-weight: bold">
        Date Vaccination Information Statement Presented:
      </td>
      <td colspan="3">
        <asp:Label runat="server" ID="lblDatePresented1" />
      </td>
    </tr>
    <tr id='trVaccineType2' runat='server'>
      <td width='30'>&nbsp;</td>
      <td colspan="2" style="font-weight: bold">
        Vaccine Information Statement Type:
      </td>
      <td colspan="4">
        <asp:Label runat="server" ID="lblVaccineType2" />
      </td>
    </tr>
    <tr id='trDatePublished2' runat='server'>
      <td width='30'>&nbsp;</td>
      <td width='30'>&nbsp;</td>
      <td colspan="2" style="font-weight: bold">
        Date Vaccination Information Statement Published:
      </td>
      <td colspan="3">
        <asp:Label runat="server" ID="lblDatePublished2" />
      </td>
    </tr>
    <tr id='trDatePresented2' runat='server'>
      <td width='30'>&nbsp;</td>
      <td width='30'>&nbsp;</td>
      <td colspan="2" style="font-weight: bold">
        Date Vaccination Information Statement Presented:
      </td>
      <td colspan="3">
        <asp:Label runat="server" ID="lblDatePresented2" />
      </td>
    </tr><tr id='trVaccineType3' runat='server'>
      <td width='30'>&nbsp;</td>
      <td colspan="2" style="font-weight: bold">
        Vaccine Information Statement Type:
      </td>
      <td colspan="4">
        <asp:Label runat="server" ID="lblVaccineType3" />
      </td>
    </tr>
    <tr id='trDatePublished3' runat='server'>
      <td width='30'>&nbsp;</td>
      <td width='30'>&nbsp;</td>
      <td colspan="2" style="font-weight: bold">
        Date Vaccination Information Statement Published:
      </td>
      <td colspan="3">
        <asp:Label runat="server" ID="lblDatePublished3" />
      </td>
    </tr>
    <tr id='trDatePresented3' runat='server'>
      <td width='30'>&nbsp;</td>
      <td width='30'>&nbsp;</td>
      <td colspan="2" style="font-weight: bold">
        Date Vaccination Information Statement Presented:
      </td>
      <td colspan="3">
        <asp:Label runat="server" ID="lblDatePresented3" />
      </td>
    </tr>

  </ItemTemplate>
  <SeparatorTemplate>
    <tr>
      <td colspan='7'>&nbsp;</td>
    </tr>
  </SeparatorTemplate>
  <FooterTemplate>
    </table>
  </FooterTemplate>
</asp:Repeater>
