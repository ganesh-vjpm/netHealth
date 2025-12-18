<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_WoundAssessmentDocumentViewer" Codebehind="WoundAssessmentDocumentViewer.ascx.cs" %>
<%@ Register Src="~/DocumentLibrary/PhotoViewer.ascx" TagPrefix="WoundExpert" TagName="PhotoViewer" %>
<%@ Register Src="../UserControls/TreatmentNotes.ascx" TagName="TreatmentNotes" TagPrefix="WoundExpert" %>
<%@ Register TagPrefix="WoundExpert" TagName="CustomQuestions" Src="~/DocumentLibrary/CustomQuestionsViewer.ascx" %>
<div id="divNoWoundTypeWarning" runat="server" visible="false" style="width: 400px;
  text-align: center; margin: 10px auto;">
  This wound entry is for data tracking purposes only and does not reflect any actual
  clinical condition for the patient.
</div>
<div id="divNurseOnlyVisitWarning" runat="server" visible="false" class="CallOut" style="width: 400px;
  text-align: center; margin: 10px auto;">
  This is a Nurse Only Visit. If a wound measurement was not taken on this visit,<br />the data entered reflects the measurements from the previous visit.
</div>
    <div id="divWeeksInTreatment" runat="server" style="width:100%; text-align:center; font-size:small;">
        <br />
        <b>Weeks in Treatment: <asp:Literal ID="litWeeksInTreatment" runat="server"></asp:Literal></b>
    </div>  
<div class="cg" id="divWoundStatus" runat="server">
  <h2>
    Wound Status
  </h2>
  <div class="cgBodyNoBG FullPage">
    <table width="100%" id="Table8" class="vtAllTD">
      <tr>
        <td class="TwoCells">
          <table style="width: 100%;">
            <tr>
              <td style="width: 110px;">
                Wound Number:
              </td>
              <td>
                <asp:Label ID="lblWoundNumber" runat="server"></asp:Label>
              </td>
            </tr>
            <tr>
              <td>
                Wound Location:
              </td>
              <td>
                <asp:Label ID="lblWoundLocation" runat="server"></asp:Label>
              </td>
            </tr>
            <tr>
              <td>
                Wound Type:
              </td>
              <td>
                <asp:Label ID="lblWoundType" runat="server"></asp:Label>
              </td>
            </tr>
            <tr id="trPrimaryWoundEtiologyType" runat="server" visible="false">
              <td>
                <asp:Label ID="lblPrimaryWoundEtiologyTypeText" runat="server" Text="Primary Wound Type:"></asp:Label>
              </td>
              <td>
                <asp:Label ID="lblPrimaryWoundEtiologyType" runat="server"></asp:Label>
              </td>
            </tr>
            <tr id="trAdditionalWoundType" runat="server">
              <td style="vertical-align: middle;">
                <asp:Label ID="lblAdditionalWoundTypeLabel" runat="server"></asp:Label>
              </td>
              <td style="vertical-align: middle;">
                <asp:Label ID="lblAdditionalWoundType" runat="server"></asp:Label>
              </td>
            </tr>
            <tr id="trDateWoundAcquired" runat="server">
              <td>
                Date Acquired:
              </td>
              <td>
                <asp:Label ID="lblWoundDateAquired" runat="server"></asp:Label>
              </td>
            </tr>
              <tr id="trAcquiredAtFacility" runat="server">
              <td>
              Acquired at Facility:
              </td>
              <td>
                <asp:Label ID="lblAcquiredAtFacility" runat="server"></asp:Label>
              </td>
            </tr>
             <tr id="trAcquiredUnit" runat="server">
              <td>
              Unit Acquired:
              </td>
              <td>
                <asp:Label ID="lblAcquiredUnit" runat="server"></asp:Label>
              </td>
            </tr>
             <tr id="trRecurrence" runat="server">
              <td>
              Recurrence of previously resolved wound:
              </td>
              <td>
                <asp:Label ID="lblRecurrence" runat="server"></asp:Label>
              </td>
            </tr>
            <tr id="trOriginalWound" runat="server">
              <td>
              Original Wound:
              </td>
              <td>
                <asp:Label ID="lblOriginalWound" runat="server"></asp:Label>
              </td>
            </tr>
             <tr id="trWoundNotes" runat="server">
              <td>
              Wound Notes:
              </td>
              <td>
                <asp:Label ID="lblWoundNotes" runat="server"></asp:Label>
              </td>
            </tr>
          </table>
        </td>
        <td class="vd">
          &nbsp;
        </td>
        <td class="TwoCells">
          <table style="width: 100%;">
            <tr id="trWoundCondition" runat="server">
                <td>Wound Condition:</td>
                <td><asp:Label ID="lblWoundCondition" runat="server"></asp:Label></td>
            </tr>
             <tr id="trWoundStatus" runat="server">
              <td>
                Wound Status:
              </td>
              <td>
                <asp:Label ID="lblWoundStatus" runat="server">
                </asp:Label>
              </td>
            </tr>
             <tr id="trAccidentResult" runat="server">
              <td>
              Is the patient's wound a direct result of an accident?
              </td>
              <td>
                <asp:Label ID="lblAccidentResult" runat="server"></asp:Label>
              </td>
            </tr>
             <tr id="trAccidentDate" runat="server">
              <td>
              Date of Accident:
              </td>
              <td>
                <asp:Label ID="lblAccidentDate" runat="server"></asp:Label>
              </td>
            </tr>
            <tr id="trResponsibleParty" runat="server">
              <td>
                Responsible Party:
              </td>
              <td>
                <asp:Label ID="lblResponsibleParty" runat="server"></asp:Label>
              </td>
            </tr>
               <tr id="trAvoidableWound" runat="server">
              <td>
               Avoidable Wound:
              </td>
              <td>
                <asp:Label ID="lblAvoidableWound" runat="server"></asp:Label>
              </td>
            </tr>
              <tr id="trResolutionDate1" runat="server">
              <td>
               Date of Resolution:
              </td>
              <td>
                <asp:Label ID="lblResolutionDate1" runat="server"></asp:Label>
              </td>
            </tr>
            <tr id="divTreatmentDuration" runat="server">
              <td>
                Treatment Duration (minutes):
              </td>
              <td>
                <asp:Label ID="lblTreatmentDuration" runat="server"></asp:Label>
              </td>
            </tr>
            <tr id="divPushScore" runat="server">
              <td>
                PUSH Score:
              </td>
              <td>
                <asp:Label ID="lblPushScore" runat="server"></asp:Label>
              </td>
            </tr>
          </table>
        </td>
      </tr>
    </table>
  </div>
</div>
<WoundExpert:PhotoViewer runat="server" ID="WoundAssessmentPhotoViewer" />
<div class="cg" id="divWoundMeasurements" runat="server">
  <h2>
    Wound Measurements
  </h2>
  <div class="cgBodyNoBG FullPage">
    <table width="100%" id="Table1">
      <tr>
        <td class="TwoCells">
          <table style="width: 100%;">
            <tr id="trLength" runat="server">
              <td>
                Length:
                <%= LengthUnit %>
              </td>
              <td>
                <asp:Label ID="lblLength" runat="server"></asp:Label>
              </td>
            </tr>
            <tr id="trWidth" runat="server">
              <td>
                Width:
                <%= LengthUnit %>
              </td>
              <td>
                <asp:Label ID="lblWidth" runat="server"></asp:Label>
              </td>
            </tr>
            <tr id="trDepth" runat="server">
              <td>
                Depth:
                <%= LengthUnit %>
              </td>
              <td>
                <asp:Label ID="lblDepth" runat="server"></asp:Label>
              </td>
            </tr>
            <tr id="trNoMeasurableDepth" runat="server">
              <td>
                No Measurable Depth:
              </td>
              <td>
                <asp:Image ID="imgNoMeasurableDepth" runat="server" CssClass="imgCheck" ImageUrl="~/images/checkbox_unchecked.gif" />
              </td>
            </tr>
            <tr id="divDepthDescription" runat ="server" visible="false">
            <td>Depth Description:</td>
            <td>
                <asp:Label ID="lblDepthDescription" runat="server"></asp:Label>
            </td>
            </tr>
            <tr id="divHypergranulated" runat="server">
              <td>
                Hypergranulated:
              </td>
              <td>
                <asp:Label ID="lblHypergranulated" runat="server">
                </asp:Label>
              </td>
            </tr>
            <tr id="trArea" runat="server">
              <td>
                Area:
                <%= AreaUnit %>
              </td>
              <td>
                <asp:Label ID="lblArea" runat="server"></asp:Label>
              </td>
            </tr>
            <tr id="trAreaTA" runat="server" visible="false">
              <td>
                <asp:Label runat="server" id="lblAreaTA"></asp:Label>
              </td>
              <td>
                <asp:Label ID="txtAreaTA" runat="server"></asp:Label>
              </td>
            </tr>
            <tr id="trVolume" runat="server">
              <td>
                Volume:
                <%= VolumeUnit %>
              </td>
              <td>
                <asp:Label ID="lblVolume" runat="server"></asp:Label>
              </td>
            </tr>
			<tr id="trPerNursingAssessment" runat="server">
				<td>
					Per Nursing Assessment:
				</td>
				<td>
					<asp:Label ID="lblPerNursingAssessment" runat="server" />
				</td>		
			</tr>
          </table>
        </td>
        <td class="vd">
          &nbsp;
        </td>
        <td class="TwoCells">
          <table style="width: 100%;">
            <tr id="divTunnelingorUndermining" runat="server">
              <td>
                Tunneling or Undermining:
              </td>
              <td>
                <asp:Label ID="lblTunnelingOrUndermining" runat="server">
                </asp:Label>
              </td>
            </tr>
            <tr id="divTunnelingOrUnderminingDescription1" runat="server">
              <td class="subItem">
                Position (o'clock):
              </td>
              <td>
                <asp:Label ID="lblTunnelingUnderminingPosition" runat="server">
                </asp:Label>
              </td>
            </tr>
            <tr id="divTunnelingOrUnderminingDescription2" runat="server">
              <td class="subItem">
                Maximum Distance:<%= LengthUnit %>
              </td>
              <td>
                <asp:Label ID="lblTunnelingUnderminingDistance" runat="server"></asp:Label>
              </td>
            </tr>
            <tr id="divTunneling" runat="server">
              <td>
                Tunneling:
              </td>
              <td>
                <asp:Label ID="lblTunneling" runat="server"></asp:Label>
              </td>
            </tr>
            <%= WriteTunnelingLocationDescriptions() %>
            <tr id="divUndermining" runat="server">
              <td>
                Undermining:
              </td>
              <td>
                <asp:Label ID="lblUndermining" runat="server">
                </asp:Label>
              </td>
            </tr>
            <%= WriteUnderminingLocationDescriptions() %>
            <tr id="divSinusTract" runat="server">
              <td>
                Sinus Tract:
              </td>
              <td>
                <asp:Label ID="lblSinusTract" runat="server">
                </asp:Label>
              </td>
            </tr>
            <%= WriteSinusTractLocationDescriptions() %>
          </table>
        </td>
      </tr>
    </table>
  </div>
</div>
<div class="cg" id="divWoundDescription" runat="server">
  <h2>
    Wound Description
  </h2>
    <table width="100%" id="tblWoundDescriptionMain" runat="server">
      <tr>
        <td class="TwoCells">
          <table id="tblWoundDescriptionDetails" runat="server" style="width: 100%;">
          <tr id="divWoundEncounter" runat="server">
              <td>
                Wound Encounter:
              </td>
              <td>
                <asp:Label ID="lblWoundEncounter" runat="server">
                </asp:Label>
              </td>
            </tr>
            <tr id="divWoundProgress" runat="server">
              <td>
                Wound Progress:
              </td>
              <td>
                <asp:Label ID="lblWoundProgress" runat="server">
                </asp:Label>
              </td>
            </tr>
            <tr id="trWoundStage" runat="server">
              <td>
                <%= StageTitle %>
              </td>
              <td>
                <asp:Label ID="lblStage" runat="server">
                </asp:Label>
              </td>
            </tr>
            <tr id="trExudateAmount" runat="server">
              <td>
                Exudate Amount:
              </td>
              <td>
                <asp:Label ID="lblExudateAmmount" runat="server">
                </asp:Label>
              </td>
            </tr>
            <tr id="divExudateType" runat="server">
              <td>
                Exudate Type:
              </td>
              <td>
                <asp:Label ID="lblExudateType" runat="server">
                </asp:Label>
              </td>
            </tr>
            <tr id="divColor" runat="server">
              <td>
                Color:
              </td>
              <td>
                <asp:Label ID="lblColor" runat="server">
                </asp:Label>
              </td>
            </tr>
            <tr id="divSurroundingSkinColor" runat="server">
              <td>
                Surrounding Skin Color:
              </td>
              <td>
                <asp:Label ID="lblSurroundingSkinColor" runat="server" />
              </td>
            </tr>
            <tr id="divSurroundingSkin" runat="server">
              <td>
                Surrounding Skin:
              </td>
              <td>
                <asp:Label ID="lblSurroundingSkin" runat="server" />
              </td>
            </tr>
            <tr id="divCultureSent" runat="server">
              <td>
                Culture Sent:
              </td>
              <td>
                <asp:Label ID="lblCultureSent" runat="server">
                </asp:Label>
              </td>
            </tr>
            <tr id="divdateCultureSent" runat="server">
              <td>
                Date Sent:
              </td>
              <td>
                <asp:Label ID="lblDateCultureSent" runat="server"></asp:Label>
              </td>
            </tr>
            <tr id="divOdor" runat="server">
              <td>
                Odor:
              </td>
              <td>
                <asp:Label ID="lblOdor" runat="server">
                </asp:Label>
              </td>
            </tr>
            <tr id="divPain" runat="server">
              <td>
                Pain:
              </td>
              <td>
                <asp:Label ID="lblPain" runat="server"></asp:Label>
              </td>
            </tr>
              <tr>
                  <td colspan="2">
                    <asp:Image ID="imgPainPatientIsNotEligible" runat="server" Visible="false" CssClass="imgCheck" ImageUrl="~/images/checkbox_unchecked.gif" />
                    <asp:Label runat="server" id="lblPainPatientIsNotEligibleText" Visible="false" Text="Patient is not Eligible for<br />Pain Assessment"></asp:Label>
                  </td>
              </tr>
              <tr runat="server" id="trPainPatientIsNotEligible" visible="false">
                  <td>
                    <asp:Label runat="server" id="lblPainPatientIsNotEligibleReasonText" Text="Reason:"></asp:Label>
                  </td>
                  <td>
                    <asp:Label runat="server" id="lblPainPatientIsNotEligibleReason"></asp:Label>
                  </td>
              </tr>
              <tr runat="server" id="trPainPatientIsNotEligibleOther" visible="false">
                  <td>
                    <asp:Label runat="server" id="lblPainPatientIsNotEligibleReasonOtherText" Text="Other specify:"></asp:Label>
                  </td>
                  <td>
                    <asp:Label runat="server" id="lblPainPatientIsNotEligibleReasonOther"></asp:Label>
                  </td>
              </tr>
            <tr id="divEdges" runat ="server" visible="false">
            <td>Edges:</td>
            <td>
                <asp:Label ID="lblEdges" runat="server"></asp:Label>
            </td>
            </tr>
            <tr id="divWoundMargin" runat="server">
              <td>
                Wound Margin:
              </td>
              <td>
                <asp:Label ID="lblWoundMargin" runat="server">
                </asp:Label>
              </td>
            </tr>
            <tr id="divPushTissueType" runat="server">
              <td>
                Tissue Type:
              </td>
              <td>
                <asp:Label ID="lblPushTissueType" runat="server">
                </asp:Label>
              </td>
            </tr>
            <tr id="divSloughLessThan20" runat="server">
              <td>
                Less than 20% slough/fibrin?
              </td>
              <td style="vertical-align: middle;">
                <asp:Label ID="lblSloughLessThan20" runat="server"></asp:Label>
              </td>
            </tr>
            <tr id="divNecroticTissueAmount" runat ="server" visible="false">
            <td>Necrotic Tissue Amount:</td>
            <td>
                <asp:Label ID="lblNecroticTissueAmount" runat="server"></asp:Label>
            </td>
            </tr>
            <tr id="divNecroticTissueType" runat ="server" visible="false">
            <td>Necrotic Tissue Type:</td>
            <td>
                <asp:Label ID="lblNecroticTissueType" runat="server"></asp:Label>
            </td>
            </tr>
            <tr id="divSkinColorSurroundingWound" runat ="server" visible="false">
            <td>Skin Color Surrounding Wound:</td>
            <td>
                <asp:Label ID="lblSkinColorSurroundingWound" runat="server"></asp:Label>
            </td>
            </tr>
            <tr id="divPeripheralTissueEdema" runat ="server" visible="false">
            <td>Peripheral Tissue Edema:</td>
            <td>
                <asp:Label ID="lblPeripheralTissueEdema" runat="server"></asp:Label>
            </td>
            </tr>
             <tr id="divPeripheralTissueInduration" runat ="server" visible="false">
            <td>Peripheral Tissue Induration:</td>
            <td>
                <asp:Label ID="lblPeripheralTissueInduration" runat="server"></asp:Label>
            </td>
            </tr>
          </table>
          <br />
          <table id="divWoundBase" runat="server" style="width: 100%;">
            <tr id="woundBaseHeader" runat="server" visible="false">
              <td>
                &nbsp;
              </td>
              <td>
                Percentage
              </td>
            </tr>
            <tr id="divAdherentYellowSlough" runat="server">
              <td>
                 <asp:Label ID="lblAdherentYellowSloughTitle" runat="server"></asp:Label>
              </td>
              <td>
                <asp:Label ID="lblAdherentYellowSlough" runat="server">
                </asp:Label>
              </td>
            </tr>
            <tr id="divMoistYellowSlough" runat="server">
              <td>
                <asp:Label ID="lblMoistYellowSloughTitle" runat="server"></asp:Label>
              </td>
              <td>
                <asp:Label ID="lblMoistYellowSlough" runat="server">
                </asp:Label>
              </td>
            </tr>
            <tr id="divSlough" runat="server">
              <td>
                Slough:
              </td>
              <td>
                <asp:Label ID="lblSlough" runat="server">
                </asp:Label>
              </td>
            </tr>
            <tr id="divDryBlackEschar" runat="server">
              <td>
                Dry Black Eschar:
              </td>
              <td>
                <asp:Label ID="lblDryBlackEschar" runat="server">
                </asp:Label>
              </td>
            </tr>
            <tr id="divDryBlackEscharBogginess" runat="server" >
              <td style="padding-left:15px">
                Bogginess:
              </td>
              <td>
                <asp:Label ID="lblDryBlackEscharBogginess" runat="server">
                </asp:Label>
              </td>
            </tr>
            <tr id="divDryBlackEscharFluctuance" runat="server">
              <td style="padding-left:15px">
                Fluctuance:
              </td>
              <td>
                <asp:Label ID="lblDryBlackEscharFluctuance" runat="server">
                </asp:Label>
              </td>
            </tr>
            <tr id="divMoistBlackEschar" runat="server">
              <td>
                Moist Black Eschar:
              </td>
              <td>
                <asp:Label ID="lblMoistBlackEschar" runat="server">
                </asp:Label>
              </td>
            </tr>
            <tr id="divEschar" runat="server">
              <td>
                Eschar:
              </td>
              <td>
                <asp:Label ID="lblEschar" runat="server">
                </asp:Label>
              </td>
            </tr>
            <tr id="divEpithelialization" runat="server">
              <td>
                Epithelialization:
              </td>
              <td>
                <asp:Label ID="lblEpithelialization" runat="server">
                </asp:Label>
              </td>
            </tr>
            <tr id="divGranulation" runat="server">
              <td>
                Granulation:
              </td>
              <td>
                <asp:Label ID="lblRedGranulation" runat="server">
                </asp:Label>
              </td>
            </tr>
            <tr id="divGranulationTissueType" runat="server" visible="false">
              <td>
                Granulation Tissue Type:
              </td>
              <td>
                <asp:Label ID="lblGranulationTissueType" runat="server">
                </asp:Label>
              </td>
            </tr>
            <tr id="divGranulationTexture" runat="server">
              <td class="subItem">
                Granulation Texture:
              </td>
              <td>
                <asp:Label ID="lblGranulationTexture" runat="server">
                </asp:Label>
              </td>
            </tr>
            <tr id="divGranulationColor1" runat="server">
              <td class="subItem">
                Pale Grey:
              </td>
              <td>
                <asp:Label ID="lblGranulationColorGrey" runat="server">
                </asp:Label>
              </td>
            </tr>
            <tr id="divGranulationColor2" runat="server">
              <td class="subItem">
                Bright Red:
              </td>
              <td>
                <asp:Label ID="lblGranulationColorRed" runat="server">
                </asp:Label>
              </td>
            </tr>
            <tr id="divGranulationColor3" runat="server">
              <td class="subItem">
                Pink:
              </td>
              <td>
                <asp:Label ID="lblGranulationColorPink" runat="server">
                </asp:Label>
              </td>
            </tr>
            <tr id="divGranulationColor4" runat="server">
                <td class="subItem">
                  Hypergranulated:
                </td>
                <td>
                    <asp:Label ID="lblGranHyperGranulated" runat="server"></asp:Label>
                </td>
              </tr>
			<tr id="divNonGranulation" runat="server">
				<td>
					Non-granulation:
				</td>
				<td>
					<asp:Label ID="lblNonGranulation" runat="server"></asp:Label>
				</td>
			</tr>
			<tr id="divNonGranulationBiofilm" runat="server">
				<td class="subItem">
					Biofilm:
				</td>
				<td>
					<asp:Label ID="lblNonGranulationBiofilm" runat="server"></asp:Label>
				</td>
			</tr>
			<tr id="divNonGranulationDessicated" runat="server">
				<td class="subItem">
					Desiccated:
				</td>
				<td>
					<asp:Label ID="lblNonGranulationDessicated" runat="server"></asp:Label>
				</td>
			</tr>
          </table>
        </td>
        <td class="vd">
          &nbsp;
        </td>
        <td class="TwoCells">
            <table id="divExposedStructure" runat="server" style="width: 100%;">
            <tr id="exposedStructureHeader" runat="server" visible="false">
              <th colspan="2">
                Exposed Structure
              </th>
            </tr>
            <tr id="divLimitedBreakdownOfSkin" runat="server">
              <td id="tdLimitedToBreakdownOfSkin" runat="server">
                Limited to Breakdown of Skin:
              </td>
              <td id="tdLimitedByBreakdownOfSkin" runat="server" visible="false">
                Limited by Breakdown of Skin:
              </td>
              <td>
                <asp:Label ID="lblLimitedBreakdownOfSkin" runat="server"></asp:Label>
              </td>
            </tr>
            <tr id="divAdiposeExposed" runat="server">
              <td>
                Adipose Exposed:
              </td>
              <td>
                <asp:Label ID="lblAdiposeExposed" runat="server"></asp:Label>
              </td>
            </tr>
            <tr id="divExposedAdiposeNecrosis" runat="server">
              <td>
                 Exposed Adipose Necrosis:
              </td>
              <td>
                <asp:Label ID="lblExposedAdiposeNecrosis" runat="server">
                </asp:Label>
              </td>
            </tr>
            <tr id="trMuscleExposed" runat="Server">
              <td>
                Muscle Exposed:
              </td>
              <td>
                <asp:Label ID="lblMuscleExposed" runat="server"></asp:Label>
              </td>
            </tr>
            <tr id="divExposedMuscleNecrosis" runat="server">
              <td>
                 Exposed Muscle Necrosis:
              </td>
              <td>
                <asp:Label ID="lblExposedMuscleNecrosis" runat="server">
                </asp:Label>
              </td>
            </tr>
            <tr id="trTendonExposed" runat="server">
              <td>
                Tendon Exposed:
              </td>
              <td>
                <asp:Label ID="lblTendonExposed" runat="server">
                </asp:Label>
              </td>
            </tr>
            <tr id="trExposedTendonNecrosis" runat="server">
              <td>
                 Exposed Tendon Necrosis:
              </td>
              <td>
                <asp:Label ID="lblExposedTendonNecrosis" runat="server">
                </asp:Label>
              </td>
            </tr>
            <tr id="divLigamentExposed" runat="server">
              <td>
                Ligament Exposed:
              </td>
              <td>
                <asp:Label ID="lblLigamentExposed" runat="server"></asp:Label>
              </td>
            </tr>
             <tr id="divExposedLigamentNecrosis" runat="server">
              <td>
                 Exposed Ligament Necrosis:
              </td>
              <td>
                <asp:Label ID="lblExposedLigamentNecrosis" runat="server">
                </asp:Label>
              </td>
            </tr>
            <tr id="trCapsuleExposded" runat="server">
              <td>
                Capsule Exposed:
              </td>
              <td>
                <asp:Label ID="lblCapsuleExposed" runat="server"></asp:Label>
              </td>
            </tr>
            <tr id="divExposedCapsuleNecrosis" runat="server">
              <td>
                 Exposed Capsule Necrosis:
              </td>
              <td>
                <asp:Label ID="lblExposedCapsuleNecrosis" runat="server">
                </asp:Label>
              </td>
            </tr>
            <tr id="trJointExposed" runat="server">
              <td>
                Joint Exposed:
              </td>
              <td>
                <asp:Label ID="lblJointExposed" runat="server"></asp:Label>
              </td>
            </tr>
             <tr id="divExposedJointNecrosis" runat="server">
              <td>
                 Exposed Joint Necrosis:
              </td>
              <td>
                <asp:Label ID="lblExposedJointNecrosis" runat="server">
                </asp:Label>
              </td>
            </tr>
            <tr id="trBoneExposed" runat="server">
              <td>
                Bone Exposed:
              </td>
              <td>
                <asp:Label ID="lblBoneExposed" runat="server"></asp:Label>
              </td>
            </tr>
            <tr id="divExposedBoneNecrosis" runat="server">
              <td>
                 Exposed Bone Necrosis:
              </td>
              <td>
                <asp:Label ID="lblExposedBoneNecrosis" runat="server">
                </asp:Label>
              </td>
            </tr>
            <tr id="trSuspectedOsteomyelitis" runat="server">
              <td style="padding-left:15px;">
                Suspected Osteomyelitis:
              </td>
              <td>
                <asp:Label ID="lblSuspectedOsteomyelitis" runat="server"></asp:Label>
              </td>
            </tr>
            <tr id="divMisc" runat="server">
              <th colspan="2">
                Misc
              </th>
            </tr>
            <tr id="divLowerExtremityEdema" runat="server" visible="false">
              <td>
                Lower Extremity Edema:
              </td>
              <td>
                <asp:Label ID="lblLowerExtremityEdema" runat="server"></asp:Label>
              </td>
            </tr>
            <tr id="divImmobility" runat="server">
              <td>
                Immobility:
              </td>
              <td>
                <asp:Label ID="lblImmobility" runat="server"></asp:Label>
              </td>
            </tr>
            <tr id="divProtectiveSensation" runat="server">
              <td>
                Loss of Protective Sensation:
              </td>
              <td>
                <asp:Label ID="lblProtectiveSensation" runat="server"></asp:Label>
              </td>
            </tr>
            <tr id="divInadequateNutrition" runat="server">
              <td>
                Signs of Inadequate Nutrition:
              </td>
              <td>
                <asp:Label ID="lblInadequateNutrition" runat="server"></asp:Label>
              </td>
            </tr>
            <tr id="divdecreasedPerfusion" runat="server">
              <td>
                Signs of Decreased Perfusion:
              </td>
              <td>
                <asp:Label ID="lbldecreasedPerfusion" runat="server"></asp:Label>
              </td>
            </tr>
          </table>
          </WoundExpert:ContentGroup>



        </td>
      </tr>
    </table>
</div>
<div class="cg" id="divWoundDetails" runat="server">
  <h2>
    Wound Procedures
  </h2>
  <div class="cgBodyNoBG FullPage">
    <table width="100%" id="Table2">
      <tr>
        <td class="TwoCells">
          <table id="tableWoundDetails" runat="server" style="width: 100%;">
            <tr id="divNotificationDietary" runat="server">
              <td>
                Date Notified Dietary:
              </td>
              <td>
                <asp:Label ID="lblDateNotifiedDietary" runat="server"></asp:Label>
              </td>
            </tr>
            <tr id="divNotificationFamily" runat="server">
              <td>
                Date Notified Family:
              </td>
              <td>
                <asp:Label ID="lblDateNotifiedFamily" runat="server"></asp:Label>
              </td>
            </tr>
            <tr id="divNotificationPhysician" runat="server">
              <td>
                Date Notified Physician:
              </td>
              <td>
                <asp:Label ID="lblDateNotifiedPhysician" runat="server"></asp:Label>
              </td>
            </tr>
            <tr id="divPlanOfCareUpdated" runat="server">
              <td>
                Plan Of Care Updated:
              </td>
              <td>
                <asp:Label ID="lblPlanOfCareUpdated" runat="server">
                </asp:Label>
              </td>
            </tr>
            <tr id="divTreatmentResponse" runat="server">
              <td>
                Response to Treatment:
              </td>
              <td>
                <asp:Label ID="lblTreatmentResponse" runat="server">
                </asp:Label>
              </td>
            </tr>
            <tr id="divTreatment" runat="server">
              <td>
                Treatment:
              </td>
              <td>
                <asp:Label ID="lblTreatment" runat="server">
                </asp:Label>
              </td>
            </tr>
            <tr id="divParing" runat="server">
              <td>
                Paring:
              </td>
              <td>
                <asp:Label ID="lblParing" runat="server">
                </asp:Label>
              </td>
            </tr>
            <tr id="divHyperGranulationTreated" runat="server">
              <td>
                Hypergranulation Treated:
              </td>
              <td>
                <asp:Label ID="lblHyperGranulationTreatment" runat="server">
                </asp:Label>
              </td>
            </tr>
          </table>
        </td>
        <td class="vd">
          &nbsp;
        </td>
        <td class="TwoCells">
          &nbsp;
        </td>
      </tr>
    </table>
  </div>
</div>
<div class="cg" id="DivPeriWoundSkin" runat="server">
  <h2>
    <asp:Literal ID="litPeripheralTitle" runat="server"></asp:Literal>
  </h2>
  <div class="cgBodyNoBG FullPage">
    <table width="100%" id="tblPerriSkin">
      <tr>
        <td class="TwoCells">
          <table style="width: 100%;" id="tblTexture" runat="server">
            <tr>
              <th colspan="2">
                Texture
              </th>
            </tr>
            <tr id="trTextureNormal" runat="server">
              <td  style="width:270px;">
                Normal For Patient:
              </td>
              <td>
                <asp:Label ID="lblNormalTextureForPatient" runat="server"></asp:Label>
              </td>
            </tr>
            <tr id="divBrawnyInduration" runat="server">
              <td>
                Brawny Induration:
              </td>
              <td>
                <asp:Label ID="lblBrawnyInduration" runat="server"></asp:Label>
              </td>
            </tr>
            <tr id="divCellulitis" runat="server">
              <td>
                Cellulitis:
              </td>
              <td>
                <asp:Label ID="lblCellulitis" runat="server"></asp:Label>
              </td>
            </tr>
            <tr id="divEdema" runat="server">
              <td style="width:270px;">
                Edema:
              </td>
              <td>
                <asp:Label ID="lblEdema" runat="server"></asp:Label>
              </td>
            </tr>
            <tr id="trEdemaNumericExtent" runat="server">
              <td style="padding-left:15px;">
                Numeric Extent:
              </td>
              <td>
                <asp:Label ID="lblEdemaNumericExtent" runat="server"></asp:Label>
              </td>
            </tr>
            <tr id="divExcoriation" runat="server">
              <td>
                Excoriation:
              </td>
              <td>
                <asp:Label ID="lblExcoriation" runat="server"></asp:Label>
              </td>
            </tr>
            <tr id="divInduration" runat="server">
              <td>
                Induration:
              </td>
              <td>
                <asp:Label ID="lblInduration" runat="server"></asp:Label>
              </td>
            </tr>
            <tr id="divNecrotic" runat="server">
              <td>
                Necrotic Tissue:
              </td>
              <td>
                <asp:Label ID="lblNecrotic" runat="server"></asp:Label>
              </td>
            </tr>
            <tr id="divCallus" runat="server">
              <td>
                Callus:
              </td>
              <td>
                <asp:Label ID="lblCallus" runat="server"></asp:Label>
              </td>
            </tr>
            <tr id="divCrepitus" runat="server">
              <td>
                Crepitus:
              </td>
              <td>
                <asp:Label ID="lblCrepitus" runat="server"></asp:Label>
              </td>
            </tr>
            <tr id="divFluctuance" runat="server">
              <td>
                Fluctuance:
              </td>
              <td>
                <asp:Label ID="lblFluctuance" runat="server"></asp:Label>
              </td>
            </tr>
            <tr id="divFriable" runat="server">
              <td>
                Friable:
              </td>
              <td>
                <asp:Label ID="lblFriable" runat="server"></asp:Label>
              </td>
            </tr>
            <tr id="divRash" runat="server">
              <td>
                Rash:
              </td>
              <td>
                <asp:Label ID="lblRash" runat="server"></asp:Label>
              </td>
            </tr>
            <tr id="divScarTissue" runat="server">
              <td>
                Scar Tissue:
              </td>
              <td>
                <asp:Label ID="lblScarTissue" runat="server"></asp:Label>
              </td>
            </tr>
            <tr id="divShiny" runat="server">
              <td>
                Shiny:
              </td>
              <td>
                <asp:Label ID="lblShiny" runat="server">
                </asp:Label>
              </td>
            </tr>
            <tr id="divDenuded" runat="server">
              <td>
                Denuded:
              </td>
              <td>
                <asp:Label ID="lblDenuded" runat="server">
                </asp:Label>
              </td>
            </tr>
          </table>
          <table id="tblMoisture" runat="server" style="width: 100%;">
            <tr id="divMoistureHeader" runat="server" >
              <th colspan="2" style="width:213px;">
                Moisture
              </th>
            </tr>
            <tr id="trMoistureNormal" runat="server">
              <td style="width:270px;">
                Normal For Patient:
              </td>
              <td>
                <asp:Label ID="lblNormalMoistureForPatient" runat="server"></asp:Label>
              </td>
            </tr>
            <tr id="divDryScaly" runat="server" >
              <td style="width:270px;">
                Dry / Scaly:
              </td>
              <td>
                <asp:Label ID="lblDryScaly" runat="server"></asp:Label>
              </td>
            </tr>
            <tr id="divMoist" runat="server">
              <td style="width:270px;">
                Moist:
              </td>
              <td>
                <asp:Label ID="lblMoist" runat="server">
                </asp:Label>
              </td>
            </tr>
            <tr id="divMaceration" runat="server">
              <td style="width:270px;">
                Maceration:
              </td>
              <td>
                <asp:Label ID="lblMaceration" runat="server"></asp:Label>
              </td>
            </tr>
          </table>
        </td>
        <td class="vd">
          &nbsp;
        </td>
        <td class="TwoCells">
          <table style="width: 100%;" id="tblColorsPresent" runat="server">
            <tr>
              <th colspan="2">
                Color
              </th>
            </tr>
            <tr id="trColorNormal" runat="server">
              <td style="width: 270px;">
                Normal For Patient:
              </td>
              <td>
                <asp:Label ID="lblNormalColorForPatient" runat="server"></asp:Label>
              </td>
            </tr>
            <tr id="divAtropheBlanche" runat="server">
              <td style="width:270px;">
                Atrophe Blanche:
              </td>
              <td >
                <asp:Label ID="lblAtropheBlanche" runat="server"></asp:Label>
              </td>
            </tr>
            <tr id="divCyanosis" runat="server">
              <td style="width:270px;">
                Cyanosis:
              </td>
              <td>
                <asp:Label ID="lblCyanosis" runat="server"></asp:Label>
              </td>
            </tr>
            <tr id="divEcchymosis" runat="server">
              <td style="width:270px;">
                Ecchymosis:
              </td>
              <td>
                <asp:Label ID="lblEcchymosis" runat="server"></asp:Label>
              </td>
            </tr>
            <tr id="divErythema" runat="server">
              <td style="width:270px;">
                Erythema:
              </td>
              <td>
                <asp:Label ID="lblErythema" runat="server"></asp:Label>
              </td>
            </tr>
            <tr id="divHemosiderosis" runat="server">
              <td style="width:270px;">
                Hemosiderin Staining:
              </td>
              <td>
                <asp:Label ID="lblHemosiderosis" runat="server"></asp:Label>
              </td>
            </tr>
            <tr id="divPallor" runat="server">
              <td style="width:270px;">
                Pallor:
              </td>
              <td>
                <asp:Label ID="lblPallor" runat="server"></asp:Label>
              </td>
            </tr>
            <tr id="divRubor" runat="server">
              <td style="width:270px;">
                Rubor:
              </td>
              <td>
                <asp:Label ID="lblRubor" runat="server"></asp:Label>
              </td>
            </tr>
          </table>
          <table width="100%;" style="width: 100%;">
            <tr id="divPeriTemperatureHeader" runat="server">
              <th colspan="2">
                Temperature
              </th>
            </tr>
            <tr id="divPeriTemperature" runat="server">
              <td style="width: 270px;">
                Temperature:
              </td>
              <td>
                <asp:Label ID="lblTemperature" runat="server"></asp:Label>
              </td>
            </tr>
            <tr id="divPeriSystemicInfectionHeader" runat="server">
              <th colspan="2">
                S/S of Infection
              </th>
            </tr>
            <tr id="divSystemicInfection" runat="server">
              <td style="width: 270px;">
                S/S Present:
              </td>
              <td>
                <asp:Label ID="lblSSOfInfection" runat="server"></asp:Label>
              </td>
            </tr>
            <tr id="trSS1" runat="server" visible="false">
              <td colspan="2">
                Confirmation Description & Treatment Plan:
                <asp:Label ID="lblSSList" runat="server" />
              </td>
            </tr>
            <tr id="divLocalPulseHeader" runat="server">
              <th colspan="2">
                Local Pulse
              </th>
            </tr>
            <tr id="divLocalPulse" runat="server">
              <td style="width: 270px;">
                Local Pulse:
              </td>
              <td>
                <asp:Label ID="lblLocalPulse" runat="server">
                </asp:Label>
              </td>
            </tr>
          </table>
        </td>
      </tr>
    </table>
  </div>
</div>
<div class="cg" id="divPatientAdherence" runat="server">
  <h2>
    Patient Adherence
  </h2>
  <div class="cgBodyNoBG FullPage">
    <table style="width: 100%;">
      <tr>
        <td class="TwoCells">
          <table style="width: 100%;">
            <tr id="trGeneralCompliance" runat="server">
              <td  style="width:270px;">
                General Non-Compliance:
              </td>
              <td>
                <asp:Label ID="lblGeneralCompliance" runat="server"></asp:Label>
              </td>
            </tr>
            <tr id="trCompression" runat="server">
              <td>
                Compression:
              </td>
              <td>
                <asp:Label ID="lblCompression" runat="server"></asp:Label>
              </td>
            </tr>
            <tr id="trNonCompDiet" runat="server">
              <td>
                Diet:
              </td>
              <td>
                <asp:Label ID="lblDiet" runat="server"></asp:Label>
              </td>
            </tr>
            <tr id="trNonCompDressingChanges" runat="server">
              <td>
                Dressing Changes:
              </td>
              <td>
                <asp:Label ID="lblDressingChanges" runat="server"></asp:Label>
              </td>
            </tr>
            <tr runat="server" id="trNonCompExercise">
              <td>
                Exercise:
              </td>
              <td>
                <asp:Label ID="lblExercise" runat="server"></asp:Label>
              </td>
            </tr>
            <tr id="trNonCompLimElevation" runat="server">
              <td>
                Limb Elevation:
              </td>
              <td>
                <asp:Label ID="lblLimbElevation" runat="server"></asp:Label>
              </td>
            </tr>
          </table>
        </td>
        <td class="vd">
          &nbsp;
        </td>
        <td class="TwoCells">
          <table style="width: 100%;">
            <tr id="trNonCompMedication" runat="server">
              <td>
                Medication:
              </td>
              <td>
                <asp:Label ID="lblMedication" runat="server"></asp:Label>
              </td>
            </tr>
            <tr id="trNonCompOffloading" runat="server">
              <td>
                Off-Loading / Protection:
              </td>
              <td>
                <asp:Label ID="lblOffLoadingProtection" runat="server"></asp:Label>
              </td>
            </tr>
            <tr id="trNonCompSmoking" runat="Server">
              <td>
                Smoking Cessation:
              </td>
              <td>
                <asp:Label ID="lblSmokingCessation" runat="server"></asp:Label>
              </td>
            </tr>
            <tr id="trNonCompWoundVisits" runat="server">
              <td>
                Wound Visits:
              </td>
              <td>
                <asp:Label ID="lblWoundVisits" runat="server"></asp:Label>
              </td>
            </tr>
            <tr id="trNonCompHBOVisits" runat="server">
              <td>
                HBO Visits:
              </td>
              <td>
                <asp:Label ID="lblHBOVisits" runat="server"></asp:Label>
              </td>
            </tr>
            <tr id="trNonCompOther" runat="server">
              <td>
                Other:
              </td>
              <td>
                <asp:Label ID="lblOther" runat="server"></asp:Label>
              </td>
            </tr>
          </table>
        </td>
      </tr>
    </table>
  </div>
</div>
<div class="cg" id="divAdvancedProduct" runat="server">
  <h2>
    Products Used
  </h2>
  <div class="cgBodyNoBG FullPage">
    <table width="100%">
      <tr>
        <td style="width: 100%; margin-left: auto; margin-right: auto;">
          <asp:Label ID="lblAdvancedProducts" runat="server">
          </asp:Label>
        </td>
      </tr>
    </table>
  </div>
</div>
 <WoundExpert:CustomQuestions ID="customQuestionsViewer" runat="server" />
 <div class="cg" id="divBWATScore" runat="server" visible="false">
    <asp:Label ID = "lblBWATScore" runat="server" style="font-weight:bold;"></asp:Label><br />
    <asp:Label ID = "lblBwatCopyright">© 2001 Barbara Bates-Jensen</asp:Label>
 </div>
<div class="cg" id="divNotes" runat="server">
  <h2>
    Assessment Notes</h2>
  <div class="cgBodyNoBG">
    <asp:Label ID="lblAssessmentNotes" runat="server"></asp:Label></div>
</div>
<div class="cg" id="divTreatmentNotes" runat="server">
  <h2>Treatment Notes</h2>
  <div>
    <WoundExpert:TreatmentNotes ID="ucTreatmentNotes" runat="server">
    </WoundExpert:TreatmentNotes>
  </div>
  <div style="margin-left:5px;">
    <div id="divESigsTreatmentNotes" runat="server">
      <asp:Repeater ID="rptESigsTreatmentNotes" runat="Server" EnableViewState="False" OnItemDataBound="rptESigs_ItemDataBound">
          <HeaderTemplate>
              <table width="100%">
                  <tr>
                      <td colspan="2">
                          <h2 class="fakeContentGroupTitle">Treatment Notes Electronic Signature(s)</h2>
                      </td>
                  </tr>
                  <tr>
                      <td width="50%">
                          <b><u>Signed By:</u></b>
                      </td>
                      <td width="50%">
                          <b><u>Date:</u></b>
                      </td>
                  </tr>
          </HeaderTemplate>
          <ItemTemplate>
              <tr>
                  <td id="tdSignedBy" runat="server"></td>
                  <td id="tdDateSigned" runat="server" />
              </tr>
          </ItemTemplate>
          <FooterTemplate>
                  <tr><td colspan="2">&nbsp;</td></tr>
              </table>
          </FooterTemplate>
      </asp:Repeater> 
    </div>
    <div id="divEnteredByTreatmentNotes" runat="server" class="centered">
      <asp:Label ID="lblEnteredByTreatmentNotes" runat="server" EnableViewState="False" />
      <br />
    </div>
  </div>
  <br />
</div>
<div id="divESigsWoundAssessment" runat="server">
  <asp:Repeater ID="rptESigsWoundAssessment" runat="Server" EnableViewState="False" OnItemDataBound="rptESigs_ItemDataBound">
    <HeaderTemplate>
        <table width="100%">
            <tr>
                <td colspan="2">
                    <h2 class="fakeContentGroupTitle">Wound Assessment Electronic Signature(s)</h2>
                </td>
            </tr>
            <tr>
                <td width="50%">
                    <b><u>Signed By:</u></b>
                </td>
                <td width="50%">
                    <b><u>Date:</u></b>
                </td>
            </tr>
    </HeaderTemplate>
    <ItemTemplate>
        <tr>
            <td id="tdSignedBy" runat="server"></td>
            <td id="tdDateSigned" runat="server" />
        </tr>
    </ItemTemplate>
    <FooterTemplate>
            <tr><td colspan="2">&nbsp;</td></tr>
        </table>
    </FooterTemplate>
  </asp:Repeater> 
</div>
