<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_BurnAssessmentDocumentViewer" Codebehind="BurnAssessmentDocumentViewer.ascx.cs" %>
<%@ Register Src="~/DocumentLibrary/PhotoViewer.ascx" TagPrefix="WoundExpert" TagName="PhotoViewer" %>
<%@ Register Src="../UserControls/BurnTreatmentNotes.ascx" TagName="TreatmentNotes" TagPrefix="WoundExpert" %>

  <WoundExpert:ContentGroup ID="divBurnStatus" runat="server" Title="Burn Status" BodyCSSClass="FullPage cgBodyNoBG">
    <table width="100%" class="vtAllTD">
      <tr>
        <td class="TwoCells">
          <table style="width: 100%;">
            <tr>
              <td>
                Burn Number:
              </td>
              <td>
                <asp:Label ID="lblBurnNumber" runat="server" />
              </td>
            </tr>
            <tr>
              <td>
                Burn Location:
              </td>
              <td>
                <asp:Label ID="lblAreaOfInjury" runat="server" />
              </td>
            </tr>
            <tr>
              <td>
                Burn Type:
              </td>
              <td>
                <asp:Label ID="lblBurnType" runat="server" />
              </td>
            </tr>
            <tr>
              <td>
                Date Acquired:
              </td>
              <td>
                <asp:Label ID="lblDateAcquired" runat="server" />
              </td>
            </tr>
          </table>
        </td>
        <td class="vd">
          &nbsp;
        </td>
        <td class="TwoCells">
          <table>
            <tr>
              <td>
                Burn Status:
              </td>
              <td>
                <asp:Label ID="ddlBurnStatus" runat="server" />
              </td>
            </tr>
            <tr id="trOverallBurnSize" runat="server">
              <td>
                Overall Burn Size (%):
              </td>
              <td>
                <asp:Label ID="txtOverallBurnSize" Width="60px" runat="server" />
              </td>
            </tr>
          </table>
        </td>
      </tr>
    </table>
  </WoundExpert:ContentGroup>
  <WoundExpert:PhotoViewer runat="server" ID="BurnAssessmentPhotoViewer" />
  <div class="cg" id="cgBurnDescription" runat="server">
    <h2>
      Burn Description</h2>
    <div class="cgBodyNoBG FullPage">
      <table width="100%" class="vtAllTD">
        <tr>
          <td class="TwoCells">
            <table style="width: 100%;">
              <tr id="trBurnDepth" runat="server">
                <td style="width: 110px;">
                  Depth:
                </td>
                <td>
                  <asp:Label ID="ddlBurnDepth" runat="server" />
                </td>
              </tr>
              <tr id="trBurnProgress" runat="server">
                <td>
                  Burn Progress:
                </td>
                <td>
                  <asp:Label ID="ddlBurnProgress" runat="server" />
                </td>
              </tr>
              <tr id="divExudateAmount" runat="server">
                <td>
                  Exudate Amount:
                </td>
                <td>
                  <asp:Label ID="ddlExudateAmount" runat="server" />
                </td>
              </tr>
              <tr id="divExudateType" runat="server">
                <td>
                  Exudate Type:
                </td>
                <td>
                  <asp:Label ID="ddlExudateType" runat="server" />
                </td>
              </tr>
              <tr id="divOdor" runat="server">
                <td>
                  Odor:
                </td>
                <td>
                  <asp:Label ID="ddlOdor" runat="server" />
                </td>
              </tr>
              <tr id="divCultureSent" runat="server">
                <td>
                  Culture Sent:
                </td>
                <td>
                  <asp:Label ID="ddlCultureSent" runat="server" />
                </td>
              </tr>
              <tr id="divDateCultureSent" runat="server">
                <td>
                  Date Sent:
                </td>
                <td>
                  <asp:Label ID="txtDateCultureSent" runat="server" />
                </td>
              </tr>
              <tr id="divPain" runat="server">
                <td>
                  Pain:
                </td>
                <td>
                  <asp:Label ID="ddlPain" runat="server" />
                </td>
              </tr>
              <tr id="divPeriBurnSkin" runat="server">
                <td>
                  Peri-Burn Skin:
                </td>
                <td>
                  <asp:Label ID="ddlPeriBurnSkin" runat="server" />
                </td>
              </tr>
              <tr id="woundBaseHeader1" runat="server">
                <td colspan="2">
                  &nbsp;
                </td>
              </tr>
              <tr id="woundBaseHeader2" runat="server">
                <td>
                  &nbsp;
                </td>
                <td>
                  Percentage:
                </td>
              </tr>
              <tr id="divEschar" runat="server">
                <td>
                  Eschar:
                </td>
                <td>
                  <asp:Label ID="ddlEschar" runat="server" />
                </td>
              </tr>
              <tr id="divBlister" runat="server">
                <td>
                  Blister:
                </td>
                <td>
                  <asp:Label ID="ddlBlister" runat="server" />
                </td>
              </tr>
              <tr id="divSlough" runat="server">
                <td>
                  Slough:
                </td>
                <td>
                  <asp:Label ID="ddlSlough" runat="server" />
                </td>
              </tr>
              <tr id="divGranulation" runat="server">
                <td>
                  Granulation:
                </td>
                <td>
                  <asp:Label ID="ddlGranulation" runat="server" />
                </td>
              </tr>
              <tr id="divGranulationTexture" runat="server">
                <td class="subItem">
                  Texture:
                </td>
                <td>
                  <asp:Label ID="ddlGranulationTexture" runat="server" />
                </td>
              </tr>
              <tr id="divEpithelialization" runat="server">
                <td>
                  Epithelialization:
                </td>
                <td>
                  <asp:Label ID="ddlEpithelialization" runat="server" />
                </td>
              </tr>
            </table>
          </td>
          <td class="vd">
            &nbsp;
          </td>
          <td class="TwoCells">
            <table id="divExposedStructure" style="width: 100%;" runat="server" class="vmAllTD">
              <tr>
                <th colspan="2">
                  Exposed Structure
                </th>
              </tr>
              <tr id="trTendonExposed" runat="server">
                <td style="width: 40%;">
                  <span>Tendon Exposed:</span>
                </td>
                <td>
                  <asp:Label ID="rbTendonExposed" runat="server" />
                </td>
              </tr>
              <tr id="divLigamentExposed" runat="server">
                <td>
                  Ligament Exposed:
                </td>
                <td>
                  <asp:Label ID="rbLigamentExposed" runat="server" />
                </td>
              </tr>
              <tr id="divMuscleExposed" runat="server">
                <td>
                  Muscle Exposed:
                </td>
                <td>
                  <asp:Label ID="rbMuscleExposed" runat="server" />
                </td>
              </tr>
              <tr id="divJointExposed" runat="server">
                <td>
                  Joint Exposed:
                </td>
                <td>
                  <asp:Label ID="rbJointExposed" runat="server" />
                </td>
              </tr>
              <tr id="divBoneExposed" runat="server">
                <td>
                  Bone Exposed:
                </td>
                <td>
                  <asp:Label ID="rbBoneExposed" runat="server" />
                </td>
              </tr>
            </table>
          </td>
        </tr>
      </table>
    </div>
  </div>
  <WoundExpert:ContentGroup ID="cgBurnComplications" runat="server" Title="Burn Complications"
    BodyCSSClass="FullPage cgBodyNoBG">
    <table width="100%" class="vtAllTD">
      <tr>
        <td class="TwoCells">
          <table style="width: 100%;">
            <tr id="trPeripheralNeuropathy" runat="server">
              <td style="width: 140px;">
                Peripheral Neuropathy:
              </td>
              <td>
                <asp:Label ID="rbPeripheralNeuropathy" runat="server" />
              </td>
            </tr>
            <tr id="divPeripheralNeuropathyDescription" runat="server">
              <td class="subItem">
                Comments:
              </td>
              <td>
                <asp:Label ID="txtPeripheralNeuropathy" runat="server" />
              </td>
            </tr>
            <tr id="trScarContracture" runat="server">
              <td>
                Scar Contracture:
              </td>
              <td>
                <asp:Label ID="rbScarContracture" runat="server" />
              </td>
            </tr>
            <tr id="divScarContractureComments" runat="server">
              <td class="subItem">
                Comments:
              </td>
              <td>
                <asp:Label ID="txtScarContracture" runat="server" />
              </td>
            </tr>
            <tr id="trJointContracture" runat="server">
              <td>
                Joint Contracture:
              </td>
              <td>
                <asp:Label ID="rbJointContracture" runat="server" />
              </td>
            </tr>
            <tr id="divJointContracture" runat="server">
              <td class="subItem">
                Comments:
              </td>
              <td>
                <asp:Label ID="txtJointContracture" runat="server" />
              </td>
            </tr>
            <tr id="trHeterotopicOssification" runat="server">
              <td>
                Heterotopic Ossification:
              </td>
              <td>
                <asp:Label ID="rbHeterotopicOssification" runat="server" />
              </td>
            </tr>
            <tr id="divHeterotopicOssification" runat="server">
              <td class="subItem">
                Comments:
              </td>
              <td>
                <asp:Label ID="txtHeterotopicOssification" runat="server" />
              </td>
            </tr>
          </table>
        </td>
        <td class="vd">
          &nbsp;
        </td>
        <td class="TwoCells">
          <table style="width: 100%;">
            <tr id="trHypertrophicScar" runat="server">
              <td style="width: 140px;">
                Hypertrophic Scar:
              </td>
              <td>
                <asp:Label ID="rbHypertrophicScar" runat="server" />
              </td>
            </tr>
            <tr id="divHypertrophicScar" runat="server">
              <td class="subItem">
                Comments:
              </td>
              <td>
                <asp:Label ID="txtHypertrophicScar" runat="server" />
              </td>
            </tr>
            <tr id="trKeloid" runat="server">
              <td>
                Keloid:
              </td>
              <td>
                <asp:Label ID="rbKeloid" runat="server" />
              </td>
            </tr>
            <tr id="divKeloid" runat="server">
              <td class="subItem">
                Comments:
              </td>
              <td>
                <asp:Label ID="txtKeloid" runat="server" />
              </td>
            </tr>
            <tr id="trEdema" runat="server">
              <td>
                Edema:
              </td>
              <td>
                <asp:Label ID="rbEdema" runat="server" />
              </td>
            </tr>
            <tr id="divEdema" runat="server">
              <td class="subItem">
                Comments:
              </td>
              <td>
                <asp:Label ID="txtEdema" runat="server" />
              </td>
            </tr>
          </table>
        </td>
      </tr>
    </table>
  </WoundExpert:ContentGroup>
  <WoundExpert:ContentGroup ID="cgGrafts" runat="server" Title="Graft Assessments"
    BodyCSSClass="cgBodyNoBGNoPad">
    <table id="GraftTable" class="vtAllTD" style="width: 100%; border-collapse: collapse;">
      <asp:Repeater ID="rptGrafts" runat="server" OnItemDataBound="rptGrafts_OnItemDataBound">
        <ItemTemplate>
          <tr id="trIdentification" runat="server">
            <td style="width: 90px;">
              Type:
            </td>
            <td style="width: 120px;">
              <asp:Label ID="lblGraftType" runat="server" />
            </td>
            <td style="width: 100px;">
              Description:
            </td>
            <td>
              <asp:Label ID="lblGraftDescription" runat="server" />
            </td>
            <td style="width: 90px;">
              Last Applied:
            </td>
            <td style="width: 90px;">
              <asp:Label ID="lblLastApplication" runat="server" />
            </td>
          </tr>
          <tr id="trGraftDataEntry" runat="server">
            <td>
              <asp:Label ID="Label3" runat="server" AssociatedControlID="ddlGraftProgress" Text="Graft Progress:" />
            </td>
            <td>
              <asp:Label ID="ddlGraftProgress" runat="server" />
            </td>
            <td>
              Exudate Amount:
            </td>
            <td>
              <asp:Label ID="ddlGraftExudateAmount" runat="server" />
            </td>
            <td>
              Exudate Type:
            </td>
            <td>
              <asp:Label ID="ddlGraftExudateType" runat="server" />
            </td>
          </tr>
          <tr>
            <td colspan="6">
              <hr />
            </td>
          </tr>
        </ItemTemplate>
      </asp:Repeater>
    </table>
  </WoundExpert:ContentGroup>
  <WoundExpert:ContentGroup ID="cgFlaps" runat="server" Title="Flap Assessments" BodyCSSClass="cgBodyNoBGNoPad">
    <table id="FlapTable" class="vtAllTD" style="width: 100%; border-collapse: collapse;">
      <asp:Repeater ID="rptFlaps" runat="server" OnItemDataBound="rptFlaps_OnItemDataBound">
        <ItemTemplate>
           <tr id="trIdentification" runat="server">
            <td style="width: 90px;">
              Type:
            </td>
            <td style="width: 120px;">
              <asp:Label ID="lblFlapType" runat="server" />
            </td>
            <td style="width: 100px;">
              Description:
            </td>
            <td>
              <asp:Label ID="lblFlapDescription" runat="server" />
            </td>
            <td style="width: 90px;">
              Last Applied:
            </td>
            <td style="width: 90px;">
              <asp:Label ID="lblLastApplication" runat="server" />
            </td>
          </tr>
          <tr id="trFlapDataEntry" runat="server">
            <td>
              <asp:Label ID="Label3" runat="server" AssociatedControlID="ddlFlapProgress" Text="Flap Progress:" />
            </td>
            <td>
              <asp:Label ID="ddlFlapProgress" runat="server" />
            </td>
            <td>
              Exudate Amount:
            </td>
            <td>
              <asp:Label ID="ddlFlapExudateAmount" runat="server" />
            </td>
            <td>
              Exudate Type:
            </td>
            <td>
              <asp:Label ID="ddlFlapExudateType" runat="server" />
            </td>
          </tr>
          <tr>
            <td colspan="6">
              <hr />
            </td>
          </tr>
        </ItemTemplate>
      </asp:Repeater>
    </table>
  </WoundExpert:ContentGroup>
  <WoundExpert:ContentGroup ID="cgTreatmentNotes" runat="server" Title="Treatment Notes"
     BodyCSSClass="scgBody">
        <WoundExpert:TreatmentNotes ID="ucBurnTreatmentNotes" runat="server"></WoundExpert:TreatmentNotes>
  </WoundExpert:ContentGroup>