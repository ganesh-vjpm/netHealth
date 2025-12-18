<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_MultiWoundChartNotesDocumentViewer" Codebehind="MultiWoundChartNotesDocumentViewer.ascx.cs" %>
<%@ Register Src="~/UserControls/TreatmentNotes.ascx" TagName="TreatmentNotes" TagPrefix="WoundExpert" %>
<script language="javascript" type="text/javascript">



$(function() { $("tr[id *= 'trTunnelingOrUndermining']").css({display : 'none'});});


</script>

<WoundExpert:ContentGroup ID="cgVitals" runat="server" Title="Vital Signs">
        <table runat="server" width="100%" id="tblVitals" class="vtAllTD">
          <tr>
                <td class="TwoCells">
              <table style="width: 100%;">
                <tr>
                  <td>
                                <span>Height/Length(in):</span>
                  </td>
                  <td>
                    <asp:Label ID="lblHeight" runat="server"></asp:Label>
                  </td>
                </tr>
                <tr>
                  <td>
                    <span>Height/Length(cm):</span>
                  </td>
                  <td>
                    <asp:Label ID="lblMetricHeightConverted" runat="server"></asp:Label>
                  </td>
                </tr>
                <tr>
                  <td>
                                <span>Weight(lbs):</span>
                  </td>
                  <td>
                    <asp:Label ID="lblWeight" runat="server"></asp:Label>
                  </td>
                </tr>
                <tr>
                  <td>
                    <span>Weight(kgs):</span>
                  </td>
                  <td>
                    <asp:Label ID="lblMetricWeightConverted" runat="server"></asp:Label>
                  </td>
                </tr>
                <tr>
                            <td>
                    <span>Temperature(&#176;F):</span>
                  </td>
                  <td>
                    <asp:Label ID="lblTemp" runat="server" />
                  </td>
                </tr>
                <tr>
                  <td>
                    <span>Temperature(&#176;C):</span>
                  </td>
                  <td>
                    <asp:Label ID="lblMetricTempConverted" runat="server" />
                  </td>
                </tr>
                <tr>
                  <td>
                    <span style="white-space:nowrap;">Respiratory Rate(breaths/min):</span>
                  </td>
                  <td>
                    <asp:Label ID="lblRespiratoryRate" runat="server" />
                  </td>
                </tr>
                <tr>
                  <td>
                    <span style="white-space:nowrap;">Capillary Blood Glucose(mg/dl):</span>
                  </td>
                  <td>
                    <asp:Label ID="lblBloodGlucose" runat="server" />
                  </td>
                </tr>
              </table>
            </td>
            <td class="vd">
              &nbsp;
            </td>
                <td class="TwoCells">
              <table style="width: 100%;">
                <tr>
                            <td>
                    <asp:Label ID="Label2" runat="server" Text="Pulse(bpm):" />
                  </td>
                  <td>
                    <asp:Label ID="lblPulse" runat="server" />
                  </td>
                </tr>
                <tr>
                  <td>
                    <asp:Label ID="Label3" runat="server" Text="Blood Pressure(mmHg):" style="white-space:nowrap;" />
                  </td>
                  <td>
                    <asp:Label ID="lblBloodPressure" runat="server" />
                  </td>
                </tr>
                <tr>
                  <td>
                    <asp:Label ID="Label4" runat="server" Text="Unable to obtain blood pressure:" />
                  </td>
                  <td>
                      <asp:Label ID="lblUnableToObtainBP" runat="server"></asp:Label>
                  </td>
                </tr>
                <tr>
                  <td>
                    <asp:Label ID="Label1" runat="server" Text="Body Mass Index(BMI):" />
                  </td>
                  <td>
                    <asp:Label ID="lblBMI" runat="server" />
                  </td>
                </tr>
                <tr>
                  <td>
                    <asp:Label ID="lblPulseTxt" runat="server" Text="Pulse Oximetry (%):" />
                  </td>
                  <td>
                    <asp:Label ID="lblPulseOximetry" runat="server" />
                  </td>
                </tr>
              </table>
            </td>
          </tr>
        </table>
      </WoundExpert:ContentGroup>
  <WoundExpert:ContentGroup ID="cgAssessments" runat="server" Title="Wound Assessments"
    BodyCSSClass="cgBodyNoBG MultiWoundChartWrapper">
    <asp:Repeater ID="rptWounds" runat="server" OnItemDataBound="rptWounds_ItemDataBound">
      <ItemTemplate>
        <table id="tblWounds" runat="server" class="SearchResults vtAllTD" style="margin: 5px 0 10px 0;
          width: 666px; table-layout: fixed;">
          <tr id="trWoundNumbers" runat="server">
            <td id="TableCell1" runat="server" class="MultiWoundHeader">
              <b>Wound Number:</b>
            </td>
            <td runat="server" style="width: 165px; text-align: center;" id="tcWoundNumber1"
              class="MultiWoundHeader">
              <asp:Label ID="lblWoundNumber0" runat="server" />
            </td>
            <td runat="server" style="width: 165px; text-align: center;" id="tcWoundNumber2"
              class="MultiWoundHeader">
              <asp:Label ID="lblWoundNumber1" runat="server" />
            </td>
            <td runat="server" style="width: 165px; text-align: center;" id="tcWoundNumber3"
              class="MultiWoundHeader">
              <asp:Label ID="lblWoundNumber2" runat="server" />
            </td>
          </tr>
          <tr id="trPhotos" runat="server">
            <td id="TableCell2" runat="server">
              <b>Photos:</b>
            </td>
            <td runat="server" id="tcPhotos1" class="MultiWoundImages">
              <asp:PlaceHolder ID="Photos0" runat="server" />
            </td>
            <td runat="server" id="tcPhotos2" class="MultiWoundImages">
              <asp:PlaceHolder ID="Photos1" runat="server" />
            </td>
            <td runat="server" id="tcPhotos3" class="MultiWoundImages">
              <asp:PlaceHolder ID="Photos2" runat="server" />
            </td>
          </tr>
          <tr id="trLocation" runat="server">
            <td id="TableCell3" runat="server">
              <b>Wound Location:</b>
            </td>
            <td runat="server" id="tcWoundLOcation1">
              <asp:Label ID="lblWoundLocation0" runat="server" />
            </td>
            <td runat="server" id="tcWoundLOcation2">
              <asp:Label ID="lblWoundLocation1" runat="server" />
            </td>
            <td runat="server" id="tcWoundLOcation3">
              <asp:Label ID="lblWoundLocation2" runat="server" />
            </td>
          </tr>
          <tr id="trWoundType" runat="server">
            <td id="TableCell4" runat="server">
              <b>Wound Type:</b>
            </td>
            <td runat="server" id="tcWoundType1">
              <asp:Label ID="lblWoundType0" runat="server" />
            </td>
            <td runat="server" id="tcWoundType2">
              <asp:Label ID="lblWoundType1" runat="server" />
            </td>
            <td runat="server" id="tcWoundType3">
              <asp:Label ID="lblWoundType2" runat="server" />
            </td>
          </tr>
          <tr id="trPrimaryWoundEtiologyType" runat="server" visible="false">
            <td>
              <b><asp:Label runat="server" id="lblPrimaryWoundEtiologyTypeText" text="Primary Wound Type:"></asp:Label></b>
            </td>
            <td runat="server" id="tcPrimaryWoundEtiologyType1">
              <asp:Label ID="lblPrimaryWoundEtiologyType0" runat="server" />
            </td>
            <td runat="server" id="tcPrimaryWoundEtiologyType2">
              <asp:Label ID="lblPrimaryWoundEtiologyType1" runat="server" />
            </td>
            <td runat="server" id="tcPrimaryWoundEtiologyType3">
              <asp:Label ID="lblPrimaryWoundEtiologyType2" runat="server" />
            </td>
          </tr>
          <tr id="trAdditionalWoundType" runat="server">
            <td id="TableCell4A" runat="server">
              <b>Additional Wound Type:</b>
            </td>
            <td id="tcAdditionalWoundType1" runat="server">
              <asp:Label ID="lblAdditionalWoundType0" runat="server" />
            </td>
            <td id="tcAdditionalWoundType2" runat="server">
              <asp:Label ID="lblAdditionalWoundType1" runat="server" />
            </td>
            <td id="tcAdditionalWoundType3" runat="server">
              <asp:Label ID="lblAdditionalWoundType2" runat="server" />
            </td>
          </tr>
          <tr id="trAquiredAtFacility" runat="server">
            <td id="tcAcquiredAtFacilityTitle" runat="server">
              <b>Acquired At Facility:</b>
            </td>
            <td runat="server" id="tcAquiredAtFacility1">
              <asp:Label ID="lblWoundAquiredAtFacility0" runat="server" />
            </td>
            <td runat="server" id="tcAquiredAtFacility2">
              <asp:Label ID="lblWoundAquiredAtFacility1" runat="server" />
            </td>
            <td runat="server" id="tcAquiredAtFacility3">
              <asp:Label ID="lblWoundAquiredAtFacility2" runat="server" />
            </td>
          </tr>
          <tr id="trDateAquired" runat="server">
            <td id="TableCell5" runat="server">
              <b>Date Acquired:</b>
            </td>
            <td runat="server" id="tcDateAquired1">
              <asp:Label ID="lblWoundDateAquired0" runat="server" />
            </td>
            <td runat="server" id="tcDateAquired2">
              <asp:Label ID="lblWoundDateAquired1" runat="server" />
            </td>
            <td runat="server" id="tcDateAquired3">
              <asp:Label ID="lblWoundDateAquired2" runat="server" />
            </td>
          </tr>
          <tr id="trWoundCondition" runat="server">
            <td><b>Wound Condition</b></td>
            <td id="tcWoundCondition0" runat="server"><asp:Label ID="lblWoundCondition0" runat="server"></asp:Label></td>
            <td id="tcWoundCondition1" runat="server"><asp:Label ID="lblWoundCondition1" runat="server"></asp:Label></td>
            <td id="tcWoundCondition2" runat="server"><asp:Label ID="lblWoundCondition2" runat="server"></asp:Label></td>
          </tr>
          <tr id="trStatus" runat="server">
            <td id="TableCell6" runat="server">
              <b>Wound Status:</b>
            </td>
            <td runat="server" id="tcWoundStatus1">
              <asp:Label ID="lblWoundStatus0" runat="server" />
            </td>
            <td runat="server" id="tcWoundStatus2">
              <asp:Label ID="lblWoundStatus1" runat="server" />
            </td>
            <td runat="server" id="tcWoundStatus3">
              <asp:Label ID="lblWoundStatus2" runat="server" />
            </td>
          </tr>
          <tr id="trTreatmentDuration" runat="server">
            <td id="TableCell7" runat="server">
              <b>Treatment Duration (minutes):</b>
            </td>
            <td id="tcTreatmentDuration1" runat="server">
              <asp:Label ID="lblTreatmentDuration0" runat="server" />
            </td>
            <td id="tcTreatmentDuration2" runat="server">
              <asp:Label ID="lblTreatmentDuration1" runat="server" />
            </td>
            <td id="tcTreatmentDuration3" runat="server">
              <asp:Label ID="lblTreatmentDuration2" runat="server" />
            </td>
          </tr>
          <tr id="trLengthWidthDepth" runat="server">
            <td id="TableCell8" runat="server">
              <b>Measurements L x W x D
                <%= strLengthUnit %>
              </b>
            </td>
            <td runat="server" id="tcLengthWidthDepth1">
              <asp:Label ID="lblLWD0" runat="server" />
            </td>
            <td runat="server" id="tcLengthWidthDepth2">
              <asp:Label ID="lblLWD1" runat="server" />
            </td>
            <td runat="server" id="tcLengthWidthDepth3">
              <asp:Label ID="lblLWD2" runat="server" />
            </td>
          </tr>
          <tr id="divDepthDescription" runat ="server" visible="false">
            <td><b>Depth Description:</b></td>
            <td runat ="server" id = "tcDepthDescription0">
                <asp:Label ID="lblDepthDescription0" runat="server"></asp:Label>
            </td>
            <td runat ="server" id = "tcDepthDescription1">
                <asp:Label ID="lblDepthDescription1" runat="server"></asp:Label>
            </td>
            <td runat ="server" id = "tcDepthDescription2">
                <asp:Label ID="lblDepthDescription2" runat="server"></asp:Label>
            </td>
            </tr>
          <tr id="trPushScore" runat="server">
            <td>
              <b>Push Score:</b>
            </td>
            <td runat="server" id="tcPushScore1">
              <asp:Label ID="lblPushScore0" runat="server" />
            </td>
            <td runat="server" id="tcPushScore2">
              <asp:Label ID="lblPushScore1" runat="server" />
            </td>
            <td runat="server" id="tcPushScore3">
              <asp:Label ID="lblPushScore2" runat="server" />
            </td>
          </tr>
          <tr id="trHypergranulated" runat="server">
            <td id="TableCell9" runat="server">
              <b>Hypergranulated:</b>
            </td>
            <td runat="server" id="tcHypergranulated1">
              <asp:Label ID="lblHypergranulated0" runat="server" />
            </td>
            <td runat="server" id="tcHypergranulated2">
              <asp:Label ID="lblHypergranulated1" runat="server" />
            </td>
            <td runat="server" id="tcHypergranulated3">
              <asp:Label ID="lblHypergranulated2" runat="server" />
            </td>
          </tr>
          <tr id="trArea" runat="server">
            <td id="TableCell10" runat="server">
              <b>Area
                <%= strAreaUnit %>
                :</b>
            </td>
            <td runat="server" id="tcArea1">
              <asp:Label ID="lblArea0" runat="server" />
            </td>
            <td runat="server" id="tcArea2">
              <asp:Label ID="lblArea1" runat="server" />
            </td>
            <td runat="server" id="tcArea3">
              <asp:Label ID="lblArea2" runat="server" />
            </td>
          </tr>
          <tr id="trTaArea" runat="server" visible="false">
            <td id="Td14" runat="server">
              <b><%= taAreaLabel %></b>
            </td>
            <td runat="server" id="tcTaArea1">
              <asp:Label ID="lblTaArea0" runat="server" />
            </td>
            <td runat="server" id="tcTaArea2">
              <asp:Label ID="lblTaArea1" runat="server" />
            </td>
            <td runat="server" id="tcTaArea3">
              <asp:Label ID="lblTaArea2" runat="server" />
            </td>
          </tr>
          <tr id="trVolume" runat="server">
            <td id="TableCell11" runat="server">
              <b>Volume
                 <%= strVolumeUnit %>
                :</b>
            </td>
            <td runat="server" id="tcVolume1">
              <asp:Label ID="lblVolume0" runat="server" />
            </td>
            <td runat="server" id="tcVolume2">
              <asp:Label ID="lblVolume1" runat="server" />
            </td>
            <td runat="server" id="tcVolume3">
              <asp:Label ID="lblVolume2" runat="server" />
            </td>
          </tr>
          <tr id="trTunnelingOrUndermining" runat="server">
            <td id="TableCell12" runat="server">
              <b>Tunneling or Undermining</b>
            </td>
            <td runat="server" id="tcTunnelingOrUndermining1">
              <asp:Label ID="lblTunnelingOrUndermining0" runat="server" />
            </td>
            <td runat="server" id="tcTunnelingOrUndermining2">
              <asp:Label ID="lblTunnelingOrUndermining1" runat="server" />
            </td>
            <td runat="server" id="tcTunnelingOrUndermining3">
              <asp:Label ID="lblTunnelingOrUndermining2" runat="server" />
            </td>
          </tr>
          <tr id="trTunnelingOrUnderminingPosition" runat="server">
            <td id="TableCell13" runat="server">
              <b>Position (o'clock):</b>
            </td>
            <td runat="server" id="tcTunnelingOrUnderminingPosition1">
              <asp:Label ID="lblTunnelingUnderminingPosition0" runat="server" />
            </td>
            <td runat="server" id="tcTunnelingOrUnderminingPosition2">
              <asp:Label ID="lblTunnelingUnderminingPosition1" runat="server" />
            </td>
            <td runat="server" id="tcTunnelingOrUnderminingPosition3">
              <asp:Label ID="lblTunnelingUnderminingPosition2" runat="server" />
            </td>
          </tr>
          <tr id="trTunnelingOrUnderminingDistance" runat="server">
            <td id="TableCell14" runat="server">
              <b>Maximum Distance
                <%= strLengthUnit %>
                :</b>
            </td>
            <td runat="server" id="tcTunnelingOrUnderminingDistance1">
              <asp:Label ID="lblTunnelingUnderminingDistance0" runat="server" />
            </td>
            <td runat="server" id="tcTunnelingOrUnderminingDistance2">
              <asp:Label ID="lblTunnelingUnderminingDistance1" runat="server" />
            </td>
            <td runat="server" id="tcTunnelingOrUnderminingDistance3">
              <asp:Label ID="lblTunnelingUnderminingDistance2" runat="server" />
            </td>
          </tr>
          <tr id="trTunneling" runat="server">
            <td id="TableCell15" runat="server">
              <b>Tunneling:</b>
            </td>
            <td runat="server" id="tcTunneling1">
              <asp:Label ID="lblTunneling0" runat="server" />
            </td>
            <td runat="server" id="tcTunneling2">
              <asp:Label ID="lblTunneling1" runat="server" />
            </td>
            <td runat="server" id="tcTunneling3">
              <asp:Label ID="lblTunneling2" runat="server" />
            </td>
          </tr>
          <!-- Insert Tunneling Data here -- starting at row 17 -->
          <tr id="trUndermining" runat="server">
            <td id="TableCell19" runat="server">
              <b>Undermining:</b>
            </td>
            <td runat="server" id="tcUndermining1">
              <asp:Label ID="lblUndermining0" runat="server" />
            </td>
            <td runat="server" id="tcUndermining2">
              <asp:Label ID="lblUndermining1" runat="server" />
            </td>
            <td runat="server" id="tcUndermining3">
              <asp:Label ID="lblUndermining2" runat="server" />
            </td>
          </tr>
          <!-- Insert Undermining Data here -->
          <tr id="trSinusTract" runat="server">
            <td id="TableCell23" runat="server">
              <b>Sinus Tract:</b>
            </td>
            <td runat="server" id="tcSinusTract1">
              <asp:Label ID="lblSinusTract0" runat="server" />
            </td>
            <td runat="server" id="tcSinusTract2">
              <asp:Label ID="lblSinusTract1" runat="server" />
            </td>
            <td runat="server" id="tcSinusTract3">
              <asp:Label ID="lblSinusTract2" runat="server" />
            </td>
          </tr>
          <!-- Insert Sinus Tract Data here -->
          <tr id="trWoundEncounter" runat="server">
            <td id="Td13" runat="server">
              <b>Wound Encounter:</b>
            </td>
            <td runat="server" id="tcWoundEncounter1">
              <asp:Label ID="lblWoundEncounter0" runat="server" />
            </td>
            <td runat="server" id="tcWoundEncounter2">
              <asp:Label ID="lblWoundEncounter1" runat="server" />
            </td>
            <td runat="server" id="tcWoundEncounter3">
              <asp:Label ID="lblWoundEncounter2" runat="server" />
            </td>
          </tr>
          <tr id="trWoundProgress" runat="server">
            <td id="TableCell26" runat="server">
              <b>Wound Progress:</b>
            </td>
            <td runat="server" id="tcWoundProgress1">
              <asp:Label ID="lblWoundProgress0" runat="server" />
            </td>
            <td runat="server" id="tcWoundProgress2">
              <asp:Label ID="lblWoundProgress1" runat="server" />
            </td>
            <td runat="server" id="tcWoundProgress3">
              <asp:Label ID="lblWoundProgress2" runat="server" />
            </td>
          </tr>
          <tr id="trStage" runat="server">
            <td id="TableCell27" runat="server">
              <b>
                <asp:Label ID="lblStageTitle" runat="server" Text="Stage:" /></b>
            </td>
            <td runat="server" id="tcStage1">
              <asp:Label ID="lblStage0" runat="server" />
            </td>
            <td runat="server" id="tcStage2">
              <asp:Label ID="lblStage1" runat="server" />
            </td>
            <td runat="server" id="tcStage3">
              <asp:Label ID="lblStage2" runat="server" />
            </td>
          </tr>
          <tr id="trExudateAmount" runat="server">
            <td id="TableCell28" runat="server">
              <b>Exudate Amount:</b>
            </td>
            <td runat="server" id="tcExudateAmount1">
              <asp:Label ID="lblExudateAmmount0" runat="server" />
            </td>
            <td runat="server" id="tcExudateAmount2">
              <asp:Label ID="lblExudateAmmount1" runat="server" />
            </td>
            <td runat="server" id="tcExudateAmount3">
              <asp:Label ID="lblExudateAmmount2" runat="server" />
            </td>
          </tr>
          <tr id="trExudateType" runat="server">
            <td id="TableCell29" runat="server">
              <b>Exudate Type:</b>
            </td>
            <td runat="server" id="tcExudateType1">
              <asp:Label ID="lblExudateType0" runat="server" />
            </td>
            <td runat="server" id="tcExudateType2">
              <asp:Label ID="lblExudateType1" runat="server" />
            </td>
            <td runat="server" id="tcExudateType3">
              <asp:Label ID="lblExudateType2" runat="server" />
            </td>
          </tr>
          <tr id="trColor" runat="server">
            <td id="TableCell30" runat="server">
              <b>Color:</b>
            </td>
            <td runat="server" id="tcColor1">
              <asp:Label ID="lblColor0" runat="server" />
            </td>
            <td runat="server" id="tcColor2">
              <asp:Label ID="lblColor1" runat="server" />
            </td>
            <td runat="server" id="tcColor3">
              <asp:Label ID="lblColor2" runat="server" />
            </td>
          </tr>
          <tr id="trCultureSent" runat="server">
            <td id="TableCell33" runat="server">
              <b>Culture Sent:</b>
            </td>
            <td runat="server" id="tcCultureSent1">
              <asp:Label ID="lblCultureSent0" runat="server" />
            </td>
            <td runat="server" id="tcCultureSent2">
              <asp:Label ID="lblCultureSent1" runat="server" />
            </td>
            <td runat="server" id="tcCultureSent3">
              <asp:Label ID="lblCultureSent2" runat="server" />
            </td>
          </tr>
          <tr id="trDateCultureSent" runat="server">
            <td id="TableCell34" runat="server">
              <b>Date Sent:</b>
            </td>
            <td runat="server" id="tcDateCultureSent1">
              <asp:Label ID="lblDateCultureSent0" runat="server" />
            </td>
            <td runat="server" id="tcDateCultureSent2">
              <asp:Label ID="lblDateCultureSent1" runat="server" />
            </td>
            <td runat="server" id="tcDateCultureSent3">
              <asp:Label ID="lblDateCultureSent2" runat="server" />
            </td>
          </tr>
          <tr id="trOdor" runat="server">
            <td id="TableCell35" runat="server">
              <b>Odor:</b>
            </td>
            <td runat="server" id="tcOdor1">
              <asp:Label ID="lblOdor0" runat="server" />
            </td>
            <td runat="server" id="tcOdor2">
              <asp:Label ID="lblOdor1" runat="server" />
            </td>
            <td runat="server" id="tcOdor3">
              <asp:Label ID="lblOdor2" runat="server" />
            </td>
          </tr>
          <tr id="trPain" runat="server">
            <td id="TableCell36" runat="server">
              <b>Pain:</b>
            </td>
            <td runat="server" id="tcPain1">
              <asp:Label ID="lblPain0" runat="server" />
            </td>
            <td runat="server" id="tcPain2">
              <asp:Label ID="lblPain1" runat="server" />
            </td>
            <td runat="server" id="tcPain3">
              <asp:Label ID="lblPain2" runat="server" />
            </td>
          </tr>
          <tr id="divEdges" runat ="server" visible="false">
            <td><b>Edges:</b></td>
            <td runat="server" id="tcEdges0">
                <asp:Label ID="lblEdges0" runat="server"></asp:Label>
            </td>
            <td runat="server" id="tcEdges1">
                <asp:Label ID="lblEdges1" runat="server"></asp:Label>
            </td>
            <td runat="server" id="tcEdges2">
                <asp:Label ID="lblEdges2" runat="server"></asp:Label>
            </td>
            </tr>
          <tr id="divNecroticTissueAmount" runat ="server" visible="false">
            <td><b>Necrotic Tissue Amount:</b></td>
            <td runat="server" id ="tcNecroticTissueAmount0">
                <asp:Label ID="lblNecroticTissueAmount0" runat="server"></asp:Label>
            </td>
            <td runat="server" id ="tcNecroticTissueAmount1">
                <asp:Label ID="lblNecroticTissueAmount1" runat="server"></asp:Label>
            </td>
            <td runat="server" id ="tcNecroticTissueAmount2">
                <asp:Label ID="lblNecroticTissueAmount2" runat="server"></asp:Label>
            </td>
            </tr>
            </tr>
            <tr id="divNecroticTissueType" runat ="server" visible="false">
            <td><b>Necrotic Tissue Type:</b></td>
            <td runat="server" id = "tcNecroticTissueType0">
                <asp:Label ID="lblNecroticTissueType0" runat="server"></asp:Label>
            </td>
            <td runat="server" id = "tcNecroticTissueType1">
                <asp:Label ID="lblNecroticTissueType1" runat="server"></asp:Label>
            </td>
            <td runat="server" id = "tcNecroticTissueType2">
                <asp:Label ID="lblNecroticTissueType2" runat="server"></asp:Label>
            </td>
          </tr>
          <tr id="divSkinColorSurroundingWound" runat ="server" visible="false">
            <td><b>Skin Color Surrounding Wound:</b></td>
            <td runat="server" id = "tcSkinColorSurroundingWound0">
                <asp:Label ID="lblSkinColorSurroundingWound0" runat="server"></asp:Label>
            </td>
            <td runat="server" id = "tcSkinColorSurroundingWound1">
                <asp:Label ID="lblSkinColorSurroundingWound1" runat="server"></asp:Label>
            </td>
            <td runat="server" id = "tcSkinColorSurroundingWound2">
                <asp:Label ID="lblSkinColorSurroundingWound2" runat="server"></asp:Label>
            </td>
          </tr>
          <tr id="divPeripheralTissueEdema" runat ="server" visible="false">
            <td><b>Peripheral Tissue Edema:</b></td>
            <td runat="server" id = "tcPeripheralTissueEdema0">
                <asp:Label ID="lblPeripheralTissueEdema0" runat="server"></asp:Label>
            </td>
            <td runat="server" id = "tcPeripheralTissueEdema1">
                <asp:Label ID="lblPeripheralTissueEdema1" runat="server"></asp:Label>
            </td>
            <td runat="server" id = "tcPeripheralTissueEdema2">
                <asp:Label ID="lblPeripheralTissueEdema2" runat="server"></asp:Label>
            </td>
            </tr>
          <tr id="divPeripheralTissueInduration" runat ="server" visible="false">
            <td><b>Peripheral Tissue Induration:</b></td>
            <td runat="server" id = "tcPeripheralTissueInduration0">
                <asp:Label ID="lblPeripheralTissueInduration0" runat="server"></asp:Label>
            </td>
            <td runat="server" id = "tcPeripheralTissueInduration1">
                <asp:Label ID="lblPeripheralTissueInduration1" runat="server"></asp:Label>
            </td>
            <td runat="server" id = "tcPeripheralTissueInduration2">
                <asp:Label ID="lblPeripheralTissueInduration2" runat="server"></asp:Label>
            </td>
            </tr>
          <tr id="trWoundMargin" runat="server">
            <td id="TableCell37" runat="server">
              <b>Wound Margin:</b>
            </td>
            <td runat="server" id="tcWoundMargin1">
              <asp:Label ID="lblWoundMargin0" runat="server" />
            </td>
            <td runat="server" id="tcWoundMargin2">
              <asp:Label ID="lblWoundMargin1" runat="server" />
            </td>
            <td runat="server" id="tcWoundMargin3">
              <asp:Label ID="lblWoundMargin2" runat="server" />
            </td>
          </tr>

          <tr id="trPushTissueType" runat="server">
            <td>
              <b>Tissue Type:</b>
            </td>
            <td runat="server" id="tcPushTissueType1">
              <asp:Label ID="lblPushTissueType0" runat="server" />
            </td>
            <td runat="server" id="tcPushTissueType2">
              <asp:Label ID="lblPushTissueType1" runat="server" />
            </td>
            <td runat="server" id="tcPushTissueType3">
              <asp:Label ID="lblPushTissueType2" runat="server" />
            </td>
          </tr>
          <tr id="trAdherentYellowSlough" runat="server">
            <td id="TableCell38" runat="server">
              <b>Adherent Yellow Slough:</b>
            </td>
            <td runat="server" id="tcAdherentYellowSlough1">
              <asp:Label ID="lblAdherentYellowSlough0" runat="server" />
            </td>
            <td runat="server" id="tcAdherentYellowSlough2">
              <asp:Label ID="lblAdherentYellowSlough1" runat="server" />
            </td>
            <td runat="server" id="tcAdherentYellowSlough3">
              <asp:Label ID="lblAdherentYellowSlough2" runat="server" />
            </td>
          </tr>
          <tr id="trMoistYellowSlough" runat="server">
            <td id="TableCell39" runat="server">
              <b>Moist Yellow Slough:</b>
            </td>
            <td runat="server" id="tcMoistYellowSlough1">
              <asp:Label ID="lblMoistYellowSlough0" runat="server" />
            </td>
            <td runat="server" id="tcMoistYellowSlough2">
              <asp:Label ID="lblMoistYellowSlough1" runat="server" />
            </td>
            <td runat="server" id="tcMoistYellowSlough3">
              <asp:Label ID="lblMoistYellowSlough2" runat="server" />
            </td>
          </tr>
          <tr id="trSlough" runat="server">
            <td id="TableCell40" runat="server">
              <b>Slough:</b>
            </td>
            <td runat="server" id="tcSlough1">
              <asp:Label ID="lblSlough0" runat="server" />
            </td>
            <td runat="server" id="tcSlough2">
              <asp:Label ID="lblSlough1" runat="server" />
            </td>
            <td runat="server" id="tcSlough3">
              <asp:Label ID="lblSlough2" runat="server" />
            </td>
          </tr>
          <tr id="trDryBlackEschar" runat="server">
            <td id="TableCell41" runat="server">
              <b>Dry Black Eschar:</b>
            </td>
            <td runat="server" id="tcDryBlackEschar1">
              <asp:Label ID="lblDryBlackEschar0" runat="server" />
            </td>
            <td runat="server" id="tcDryBlackEschar2">
              <asp:Label ID="lblDryBlackEschar1" runat="server" />
            </td>
            <td runat="server" id="tcDryBlackEschar3">
              <asp:Label ID="lblDryBlackEschar2" runat="server" />
            </td>
          </tr>
          <tr id="trBogginess" runat="server">
            <td id="Td11" runat="server" style="padding-left:15px;">
              <b>
                Bogginess:
            </td>
            <td runat="server" id="tcBogginesss1">
              <asp:Label ID="lblBogginess0" runat="server" />
            </td>
            <td runat="server" id="tcBogginess2">
              <asp:Label ID="lblBogginess1" runat="server" />
            </td>
            <td runat="server" id="tcBogginess3">
              <asp:Label ID="lblBogginess2" runat="server" />
            </td>
          </tr>
          <tr id="trDryEscharFluctuance" runat="server">
            <td id="Td12" runat="server" style="padding-left:15px;">
              <b>
                Fluctuance:
            </td>
            <td runat="server" id="tcDryEscharFluctuance1">
              <asp:Label ID="lblDryEscharFluctuance0" runat="server" />
            </td>
            <td runat="server" id="tcDryEscharFluctuance2">
              <asp:Label ID="lblDryEscharFluctuance1" runat="server" />
            </td>
            <td runat="server" id="tcDryEscharFluctuance3">
              <asp:Label ID="lblDryEscharFluctuance2" runat="server" />
            </td>
          </tr>
          <tr id="trMoistBlackEschar" runat="server">
            <td id="TableCell42" runat="server">
              <b>Moist Black Eschar:</b>
            </td>
            <td runat="server" id="tcMoistBlackEschar1">
              <asp:Label ID="lblMoistBlackEschar0" runat="server" />
            </td>
            <td runat="server" id="tcMoistBlackEschar2">
              <asp:Label ID="lblMoistBlackEschar1" runat="server" />
            </td>
            <td runat="server" id="tcMoistBlackEschar3">
              <asp:Label ID="lblMoistBlackEschar2" runat="server" />
            </td>
          </tr>
          <tr id="trEschar" runat="server">
            <td id="TableCell43" runat="server">
              <b>Eschar:</b>
            </td>
            <td runat="server" id="tcEschar1">
              <asp:Label ID="lblEschar0" runat="server" />
            </td>
            <td runat="server" id="tcEschar2">
              <asp:Label ID="lblEschar1" runat="server" />
            </td>
            <td runat="server" id="tcEschar3">
              <asp:Label ID="lblEschar2" runat="server" />
            </td>
          </tr>
          <tr id="trEpithelialization" runat="server">
            <td id="TableCell44" runat="server">
              <b>Epithelialization:</b>
            </td>
            <td runat="server" id="tcEpithelialization1">
              <asp:Label ID="lblEpithelialization0" runat="server" />
            </td>
            <td runat="server" id="tcEpithelialization2">
              <asp:Label ID="lblEpithelialization1" runat="server" />
            </td>
            <td runat="server" id="tcEpithelialization3">
              <asp:Label ID="lblEpithelialization2" runat="server" />
            </td>
          </tr>
          <tr id="trGranulation" runat="server">
            <td id="TableCell45" runat="server">
              <b>Granulation:</b>
            </td>
            <td runat="server" id="tc1">
              <asp:Label ID="lblGranulation0" runat="server" />
            </td>
            <td runat="server" id="tcGranulation2">
              <asp:Label ID="lblGranulation1" runat="server" />
            </td>
            <td runat="server" id="tcGranulation3">
              <asp:Label ID="lblGranulation2" runat="server" />
            </td>
          </tr>
          <tr id="divGranulationTissueType" runat="server" visible="false">
              <td>
                <b>Granulation Tissue Type:</b>
              </td>
              <td runat="server" id="tcGranulationTissueType0">
                <asp:Label ID="lblGranulationTissueType0" runat="server">
                </asp:Label>
              </td>
              <td runat="server" id="tcGranulationTissueType1">
                <asp:Label ID="lblGranulationTissueType1" runat="server">
                </asp:Label>
              </td>
              <td runat="server" id="tcGranulationTissueType2">
                <asp:Label ID="lblGranulationTissueType2" runat="server">
                </asp:Label>
              </td>
            </tr>
		  <tr id="trNonGranulation" runat="server">
            <td id="Td7" runat="server">
              <b>Non-granulation:</b>
            </td>
            <td runat="server" id="Td8">
              <asp:Label ID="lblNonGranulation0" runat="server" />
            </td>
            <td runat="server" id="Td9">
              <asp:Label ID="lblNonGranulation1" runat="server" />
            </td>
            <td runat="server" id="Td10">
              <asp:Label ID="lblNonGranulation2" runat="server" />
            </td>
          </tr>
          <tr id="trExposedStructure" runat="server">
            <td id="TableCell46" runat="server">
              <b>Exposed Structures:</b>
            </td>
            <td runat="server" id="tcExposedStructure1">
              <asp:Label ID="lblExposed0" runat="server" />
            </td>
            <td runat="server" id="tcExposedStructure2">
              <asp:Label ID="lblExposed1" runat="server" />
            </td>
            <td runat="server" id="tcExposedStructure3">
              <asp:Label ID="lblExposed2" runat="server" />
            </td>
          </tr>
          <tr id="trExposedStructuresNecrosis" runat="server">
            <td id="Tablecell100" runat="server">
              <b>Exposed Structures Necrosis:</b>
            </td>
            <td runat="server" id="tcExposedStructuresNecrosis1">
              <asp:Label ID="lblExposedNecrosis0" runat="server">
              </asp:Label>
            </td>
            <td runat="server" id="tcExposedStructuresNecrosis2">
              <asp:Label ID="lblExposedNecrosis1" runat="server">
              </asp:Label>
            </td>
            <td runat="server" id="tcExposedStructuresNecrosis3">
              <asp:Label ID="lblExposedNecrosis2" runat="server">
              </asp:Label>
            </td>
          </tr>
          <tr id="trLowerExtremityEdema" runat="server">
            <td id="TableCell47" runat="server">
              <b>Lower Extremity Edema:</b>
            </td>
            <td runat="server" id="tcLowerExtremityEdema1">
              <asp:Label ID="lblLowerExtremityEdema0" runat="server" />
            </td>
            <td runat="server" id="tcLowerExtremityEdema2">
              <asp:Label ID="lblLowerExtremityEdema1" runat="server" />
            </td>
            <td runat="server" id="tcLowerExtremityEdema3">
              <asp:Label ID="lblLowerExtremityEdema2" runat="server" />
            </td>
          </tr>
          <tr id="trImmobility" runat="server">
            <td id="TableCell48" runat="server">
              <b>Immobility:</b>
            </td>
            <td runat="server" id="tcImmobility1">
              <asp:Label ID="lblImmobility0" runat="server" />
            </td>
            <td runat="server" id="tcImmobility2">
              <asp:Label ID="lblImmobility1" runat="server" />
            </td>
            <td runat="server" id="tcImmobility3">
              <asp:Label ID="lblImmobility2" runat="server" />
            </td>
          </tr>
          <tr id="trProtectiveSensation" runat="server">
            <td id="TableCell49" runat="server">
              <b>Loss of Protective Sensation:</b>
            </td>
            <td runat="server" id="tcProtectiveSensation1">
              <asp:Label ID="lblProtectiveSensation0" runat="server" />
            </td>
            <td runat="server" id="tcProtectiveSensation2">
              <asp:Label ID="lblProtectiveSensation1" runat="server" />
            </td>
            <td runat="server" id="tcProtectiveSensation3">
              <asp:Label ID="lblProtectiveSensation2" runat="server" />
            </td>
          </tr>
          <tr id="trInadequateNutrition" runat="server">
            <td id="TableCell50" runat="server">
              <b>Signs of Inadequate Nutrition:</b>
            </td>
            <td runat="server" id="tcInadequateNutrition1">
              <asp:Label ID="lblInadequateNutrition0" runat="server" />
            </td>
            <td runat="server" id="tcInadequateNutrition2">
              <asp:Label ID="lblInadequateNutrition1" runat="server" />
            </td>
            <td runat="server" id="tcInadequateNutrition3">
              <asp:Label ID="lblInadequateNutrition2" runat="server" />
            </td>
          </tr>
          <tr id="trDecreasedPerfusion" runat="server">
            <td id="TableCell51" runat="server">
              <b>Signs of Decreased Perfusion:</b>
            </td>
            <td runat="server" id="tcDecreasedPerfusion1">
              <asp:Label ID="lbldecreasedPerfusion0" runat="server" />
            </td>
            <td runat="server" id="tcDecreasedPerfusion2">
              <asp:Label ID="lbldecreasedPerfusion1" runat="server" />
            </td>
            <td runat="server" id="tcDecreasedPerfusion3">
              <asp:Label ID="lbldecreasedPerfusion2" runat="server" />
            </td>
          </tr>
          <tr id="trDateNotifiedDietary" runat="server">
            <td id="TableCell17" runat="server">
              <b>Date Notified Dietary:</b>
            </td>
            <td runat="server" id="tctrDateNotifiedDietary1">
              <asp:Label ID="lblDateNotifiedDietary0" runat="server" />
            </td>
            <td runat="server" id="tctrDateNotifiedDietary2">
              <asp:Label ID="lblDateNotifiedDietary1" runat="server" />
            </td>
            <td runat="server" id="tctrDateNotifiedDietary3">
              <asp:Label ID="lblDateNotifiedDietary2" runat="server" />
            </td>
          </tr>
          <tr id="trDateNotifiedFamily" runat="server">
            <td id="TableCell31" runat="server">
              <b>Date Notified Family:</b>
            </td>
            <td runat="server" id="tcDateNotifiedFamily1">
              <asp:Label ID="lblDateNotifiedFamily0" runat="server" />
            </td>
            <td runat="server" id="tcDateNotifiedFamily2">
              <asp:Label ID="lblDateNotifiedFamily1" runat="server" />
            </td>
            <td runat="server" id="tcDateNotifiedFamily3">
              <asp:Label ID="lblDateNotifiedFamily2" runat="server" />
            </td>
          </tr>
          <tr id="trDateNotifiedPhysician" runat="server">
            <td id="TableCell32" runat="server">
              <b>Date Notified Physician:</b>
            </td>
            <td runat="server" id="tcDateNotifiedPhysician1">
              <asp:Label ID="lblDateNotifiedPhysician0" runat="server" />
            </td>
            <td runat="server" id="tcDateNotifiedPhysician2">
              <asp:Label ID="lblDateNotifiedPhysician1" runat="server" />
            </td>
            <td runat="server" id="tcDateNotifiedPhysician3">
              <asp:Label ID="lblDateNotifiedPhysician2" runat="server" />
            </td>
          </tr>
          <tr id="trTreatmentResponse" runat="server">
            <td id="TableCell52" runat="server">
              <b>Response to Treatment:</b>
            </td>
            <td runat="server" id="tcTreatmentResponse1">
              <asp:Label ID="lblTreatmentResponse0" runat="server" />
            </td>
            <td runat="server" id="tcTreatmentResponse2">
              <asp:Label ID="lblTreatmentResponse1" runat="server" />
            </td>
            <td runat="server" id="tcTreatmentResponse3">
              <asp:Label ID="lblTreatmentResponse2" runat="server" />
            </td>
          </tr>
          <tr id="trTreatment" runat="server">
            <td id="TableCell53" runat="server">
              <b>Treatment:</b>
            </td>
            <td runat="server" id="tcTreatment1">
              <asp:Label ID="lblTreatment0" runat="server" />
            </td>
            <td runat="server" id="tcTreatment2">
              <asp:Label ID="lblTreatment1" runat="server" />
            </td>
            <td runat="server" id="tcTreatment3">
              <asp:Label ID="lblTreatment2" runat="server" />
            </td>
          </tr>
          <tr id="trDebridement" runat="server">
            <td id="TableCell54" runat="server">
              <b>Debridement:</b>
            </td>
            <td runat="server" id="tcDebridement1">
              <asp:Label ID="lblDebridement0" runat="server" />
            </td>
            <td runat="server" id="tcDebridement2">
              <asp:Label ID="lblDebridement1" runat="server" />
            </td>
            <td runat="server" id="tcDebridement3">
              <asp:Label ID="lblDebridement2" runat="server" />
            </td>
          </tr>
          <tr id="trTimeOutTaken" runat="server">
            <td id="TableCell55" runat="server">
              <b>Time-Out Taken:</b>
            </td>
            <td runat="server" id="tcTimeOutTaken1">
              <asp:Label ID="lblTimeOutTaken0" runat="server" />
            </td>
            <td runat="server" id="tcTimeOutTaken2">
              <asp:Label ID="lblTimeOutTaken1" runat="server" />
            </td>
            <td runat="server" id="tcTimeOutTaken3">
              <asp:Label ID="lblTimeOutTaken2" runat="server" />
            </td>
          </tr>
          <tr id="trPainControl" runat="server">
            <td id="TableCell56" runat="server">
              <b>Pain Control:</b>
            </td>
            <td runat="server" id="tcPainControl1">
              <asp:Label ID="lblPainControl0" runat="server" />
            </td>
            <td runat="server" id="tcPainControl">
              <asp:Label ID="lblPainControl1" runat="server" />
            </td>
            <td runat="server" id="tcPainControl3">
              <asp:Label ID="lblPainControl2" runat="server" />
            </td>
          </tr>
		  <tr id="trMedicalNecessity" runat="server">
            <td id="tdMedicalNecessityTitle" runat="server">
              <b>Medical Necessity: The Ulcer Base is:</b>
            </td>
            <td runat="server" id="tdMedicalNecessity0">
              <asp:Label ID="lblMedicalNecessity0" runat="server" />
            </td>
            <td runat="server" id="tdMedicalNecessity1">
              <asp:Label ID="lblMedicalNecessity1" runat="server" />
            </td>
            <td runat="server" id="tdMedicalNecessity2">
              <asp:Label ID="lblMedicalNecessity2" runat="server" />
            </td>
          </tr>
          <tr id="trTissueDebrided" runat="server">
            <td id="TableCell57" runat="server">
              <b>Tissue Debrided:</b>
            </td>
            <td runat="server" id="tcTissueDebrided1">
              <asp:Label ID="lblDebrided0" runat="server" />
            </td>
            <td runat="server" id="tcTissueDebrided2">
              <asp:Label ID="lblDebrided1" runat="server" />
            </td>
            <td runat="server" id="tcTissueDebrided3">
              <asp:Label ID="lblDebrided2" runat="server" />
            </td>
          </tr>
          <tr id="trTissueDebridedDevitalized" runat="server">
            <td id="tdTissueDebridedDevitalized" runat="server">
              <b>Devitalized Tissue Debrided:</b>
            </td>
            <td runat="server" id="tcTissueDebridedDevitalized1">
              <asp:Label ID="lblDebridedDevitalized0" runat="server" />
            </td>
            <td runat="server" id="tcTissueDebridedDevitalized2">
              <asp:Label ID="lblDebridedDevitalized1" runat="server" />
            </td>
            <td runat="server" id="tcTissueDebridedDevitalized3">
              <asp:Label ID="lblDebridedDevitalized2" runat="server" />
            </td>
          </tr>
          <tr id="trDebLevel" runat="server">
            <td id="TableCell58" runat="server">
              <b>Level:</b>
            </td>
            <td runat="server" id="tcDebLevel1">
              <asp:Label ID="lblDebLevel0" runat="server" />
            </td>
            <td runat="server" id="tcDebLevel2">
              <asp:Label ID="lblDebLevel1" runat="server" />
            </td>
            <td runat="server" id="tcDebLevel3">
              <asp:Label ID="lblDebLevel2" runat="server" />
            </td>
          </tr>
          <tr id="trAreaMeasurement" runat="server">
            <td id="Td5" runat="server">          
                <b>Debridement Area (sq cm):</b>          
            </td>
            <td runat="server" id="tcAreaMeasurement1">
              <asp:Label ID="lblAreaMeasurement0" runat="server" />
            </td>
            <td runat="server" id="tcAreaMeasurement2">
              <asp:Label ID="lblAreaMeasurement1" runat="server" />
            </td>
            <td runat="server" id="tcAreaMeasurement3">
              <asp:Label ID="lblAreaMeasurement2" runat="server" />
            </td>
          </tr>
          <tr id="trDebridementInstrument" runat="server">
            <td id="TableCell59" runat="server">
              <b>Instrument:</b>
            </td>
            <td runat="server" id="tcDebridementInstrument1">
              <asp:Label ID="lblInstrument0" runat="server" />
            </td>
            <td runat="server" id="tcDebridementInstrument2">
              <asp:Label ID="lblInstrument1" runat="server" />
            </td>
            <td runat="server" id="tcDebridementInstrument3">
              <asp:Label ID="lblInstrument2" runat="server" />
            </td>
          </tr>
          <tr id="trBleeding" runat="server">
            <td id="TableCell60" runat="server">
              <b>Bleeding:</b>
            </td>
            <td runat="server" id="tcBleeding1">
              <asp:Label ID="lblBleeding0" runat="server" />
            </td>
            <td runat="server" id="tcBleeding2">
              <asp:Label ID="lblBleeding1" runat="server" />
            </td>
            <td runat="server" id="tcBleeding3">
              <asp:Label ID="lblBleeding2" runat="server" />
            </td>
          </tr>
          <tr id="trHemostasisAchieved" runat="server">
            <td id="TableCell61" runat="server">
              <b>Hemostasis Achieved:</b>
            </td>
            <td runat="server" id="tcHemostasisAchieved1">
              <asp:Label ID="lblHemostasisAchieved0" runat="server" />
            </td>
            <td runat="server" id="tcHemostasisAchieved2">
              <asp:Label ID="lblHemostasisAchieved1" runat="server" />
            </td>
            <td runat="server" id="tcHemostasisAchieved3">
              <asp:Label ID="lblHemostasisAchieved2" runat="server" />
            </td>
          </tr>
          <tr id="trProcPain" runat="server">
            <td id="TableCell62" runat="server">
              <b>Procedural Pain:</b>
            </td>
            <td runat="server" id="tcProcPain1">
              <asp:Label ID="lblProceduralPain0" runat="server" />
            </td>
            <td runat="server" id="tcProcPain2">
              <asp:Label ID="lblProceduralPain1" runat="server" />
            </td>
            <td runat="server" id="tcProcPain3">
              <asp:Label ID="lblProceduralPain2" runat="server" />
            </td>
          </tr>
          <tr id="trPostProcPain" runat="server">
            <td id="TableCell63" runat="server">
              <b>Post Procedural Pain:</b>
            </td>
            <td runat="server" id="tcPostProcPain1">
              <asp:Label ID="lblPostProceduralPain0" runat="server" />
            </td>
            <td runat="server" id="tcPostProcPain2">
              <asp:Label ID="lblPostProceduralPain1" runat="server" />
            </td>
            <td runat="server" id="tcPostProcPain3">
              <asp:Label ID="lblPostProceduralPain2" runat="server" />
            </td>
          </tr>
          <tr id="trDebTreatmentResponse" runat="server">
            <td>
              <b>Debridement Treatment Response:</b>
            </td>
            <td runat="server" id="tcDebTreatmentResponse1">
              <asp:Label ID="lblDebTreatmentResponse0" runat="server" />
            </td>
            <td runat="server" id="tcDebTreatmentResponse2">
              <asp:Label ID="lblDebTreatmentResponse1" runat="server" />
            </td>
            <td runat="server" id="tcDebTreatmentResponse3">
              <asp:Label ID="lblDebTreatmentResponse2" runat="server" />
            </td>
          </tr>
          <tr id="trDebTreatmentResponseReason" runat="server">
            <td>
              <b>Response Comments:</b>
            </td>
            <td runat="server" id="tcDebTreatmentResponseReason1">
              <asp:Label ID="lblDebTreatmentResponseReason0" runat="server" />
            </td>
            <td runat="server" id="tcDebTreatmentResponseReason2">
              <asp:Label ID="lblDebTreatmentResponseReason1" runat="server" />
            </td>
            <td runat="server" id="tcDebTreatmentResponseReason3">
              <asp:Label ID="lblDebTreatmentResponseReason2" runat="server" />
            </td>
          </tr>
          <tr id="trPostLengthWidthDepth" runat="server">
            <td id="Td1" runat="server">
              <b>Post Debridement Measurements L x W x D
                 <%= strLengthUnit %>
              </b>
            </td>
            <td runat="server" id="tcPostLengthWidthDepth1">
              <asp:Label ID="lblPLWD0" runat="server" />
            </td>
            <td runat="server" id="tcPostLengthWidthDepth2">
              <asp:Label ID="lblPLWD1" runat="server" />
            </td>
            <td runat="server" id="tcPostLengthWidthDepth3">
              <asp:Label ID="lblPLWD2" runat="server" />
            </td>
          </tr>
          <tr id="trPercentDebrided" runat="server">
            <td id="Td6" runat="server">
                <b>Percent Debrided:</b>
            </td>
            <td runat="server" id="tcPercentDebrided0">
              <asp:Label ID="lblPercentDebrided0" runat="server" />
            </td>
            <td runat="server" id="tcPercentDebrided1">
              <asp:Label ID="lblPercentDebrided1" runat="server" />
            </td>
            <td runat="server" id="tcPercentDebrided2">
              <asp:Label ID="lblPercentDebrided2" runat="server" />
            </td>
          </tr>          
          <tr id="trPostArea" runat="server">
            <td id="Td2" runat="server">
              <b>Post Debridement Area:
                <%= strAreaUnit %></b>
            </td>
            <td runat="server" id="tcPostArea1">
              <asp:Label ID="lblPostArea0" runat="server" />
            </td>
            <td runat="server" id="tcPostArea2">
              <asp:Label ID="lblPostArea1" runat="server" />
            </td>
            <td runat="server" id="tcPostArea3">
              <asp:Label ID="lblPostArea2" runat="server" />
            </td>
          </tr>
          <tr id="trPostVolume" runat="server">
            <td id="Td3" runat="server">
              <b>Post Debridement Volume:
                <%=strVolumeUnit %></b>
            </td>
            <td runat="server" id="tcPostVolume1">
              <asp:Label ID="lblPostVolume0" runat="server" />
            </td>
            <td runat="server" id="tcPostVolume2">
              <asp:Label ID="lblPostVolume1" runat="server" />
            </td>
            <td runat="server" id="tcPostVolume3">
              <asp:Label ID="lblPostVolume2" runat="server" />
            </td>
          </tr>
          <tr id="trPostStage" runat="server">
            <td id="Td4" runat="server">
              <b>Post Debridement Stage:</b>
            </td>
            <td runat="server" id="tcPostStage1">
              <asp:Label ID="lblPostStage0" runat="server" />
            </td>
            <td runat="server" id="tcPostStage2">
              <asp:Label ID="lblPostStage1" runat="server" />
            </td>
            <td runat="server" id="tcPostStage3">
              <asp:Label ID="lblPostStage2" runat="server" />
            </td>
          </tr>
          <tr id="trParing" runat="server">
            <td id="TableCell64" runat="server">
              <b>Paring:</b>
            </td>
            <td runat="server" id="tcParing1">
              <asp:Label ID="lblParing0" runat="server" />
            </td>
            <td runat="server" id="tcParing2">
              <asp:Label ID="lblParing1" runat="server" />
            </td>
            <td runat="server" id="tcParing3">
              <asp:Label ID="lblParing2" runat="server" />
            </td>
          </tr>
          <tr id="trHyperGranulationTreatment" runat="server">
            <td id="TableCell65" runat="server">
              <b>Hypergranulation Treated:</b>
            </td>
            <td runat="server" id="tcHyperGranulationTreatment1">
              <asp:Label ID="lblHyperGranulationTreatment0" runat="server" />
            </td>
            <td runat="server" id="tcHyperGranulationTreatment2">
              <asp:Label ID="lblHyperGranulationTreatment1" runat="server" />
            </td>
            <td runat="server" id="tcHyperGranulationTreatment3">
              <asp:Label ID="lblHyperGranulationTreatment2" runat="server" />
            </td>
          </tr>
          <tr id="trNormalTextureForPatient" runat="server">
            <td id="TableCell79" runat="server">
              <b>Periwound Texture:</b>
            </td>
            <td runat="server" id="tcNormalTextureForPatient1">
              <asp:Label ID="lblNormalTextureForPatient0" runat="server" />
            </td>
            <td runat="server" id="tcNormalTextureForPatient2">
              <asp:Label ID="lblNormalTextureForPatient1" runat="server" />
            </td>
            <td runat="server" id="tcNormalTextureForPatient3">
              <asp:Label ID="lblNormalTextureForPatient2" runat="server" />
            </td>
          </tr>
          <tr id="trShiny" runat="server">
            <td id="TableCell80" runat="server">
              <b>Shiny:</b>
            </td>
            <td runat="server" id="tcShiny1">
              <asp:Label ID="lblShiny0" runat="server" />
            </td>
            <td runat="server" id="tcShiny2">
              <asp:Label ID="lblShiny1" runat="server" />
            </td>
            <td runat="server" id="tcShiny3">
              <asp:Label ID="lblShiny2" runat="server" />
            </td>
          </tr>
          <tr id="trMoistureForPatient" runat="server">
            <td id="TableCell81" runat="server">
              <b>Periwound Moisture:</b>
            </td>
            <td runat="server" id="tcMoistureForPatient1">
              <asp:Label ID="lblNormalMoistureForPatient0" runat="server" />
            </td>
            <td runat="server" id="tcMoistureForPatient2">
              <asp:Label ID="lblNormalMoistureForPatient1" runat="server" />
            </td>
            <td runat="server" id="tcMoistureForPatient3">
              <asp:Label ID="lblNormalMoistureForPatient2" runat="server" />
            </td>
          </tr>
          <tr id="trNormalColorForPatient" runat="server">
            <td id="TableCell82" runat="server">
              <b>Periwound Color:</b>
            </td>
            <td runat="server" id="tcNormalColorForPatient1">
              <asp:Label ID="lblNormalColorForPatient0" runat="server" />
            </td>
            <td runat="server" id="tcNormalColorForPatient2">
              <asp:Label ID="lblNormalColorForPatient1" runat="server" />
            </td>
            <td runat="server" id="tcNormalColorForPatient3">
              <asp:Label ID="lblNormalColorForPatient2" runat="server" />
            </td>
          </tr>
          <tr id="divBWATScore" runat="server" visible="false">
            <td id="bWATScore0" runat="server">
              <b>BWAT Score:</b>
            </td>
            <td runat="server" id="tcBWATScore0">
              <asp:Label ID="lblBWATScore0" runat="server" />
            </td>
            <td runat="server" id="tcBWATScore1">
              <asp:Label ID="lblBWATScore1" runat="server" />
            </td>
            <td runat="server" id="tcBWATScore2">
              <asp:Label ID="lblBWATScore2" runat="server" />
            </td>
          </tr>
          <tr id="trTemperature" runat="server">
            <td id="TableCell83" runat="server">
              <b>Temperature:</b>
            </td>
            <td runat="server" id="tcTemperature1">
              <asp:Label ID="lblTemperature0" runat="server" />
            </td>
            <td runat="server" id="tcTemperature2">
              <asp:Label ID="lblTemperature1" runat="server" />
            </td>
            <td runat="server" id="tcTemperature3">
              <asp:Label ID="lblTemperature2" runat="server" />
            </td>
          </tr>
          <tr id="trSSOfInfection" runat="server">
            <td id="TableCell84" runat="server">
              <b>s/s of Infection:</b>
            </td>
            <td runat="server" id="tcSSOfInfection1">
              <asp:Label ID="lblSSOfInfection0" runat="server" />
            </td>
            <td runat="server" id="tcSSOfInfection2">
              <asp:Label ID="lblSSOfInfection1" runat="server" />
            </td>
            <td runat="server" id="tcSSOfInfection3">
              <asp:Label ID="lblSSOfInfection2" runat="server" />
            </td>
          </tr>
          <tr id="trLocalPulse" runat="server">
            <td id="TableCell85" runat="server">
              <b>Local Pulse:</b>
            </td>
            <td runat="server" id="tcLocalPulse1">
              <asp:Label ID="lblLocalPulse0" runat="server" />
            </td>
            <td runat="server" id="tcLocalPulse2">
              <asp:Label ID="lblLocalPulse1" runat="server" />
            </td>
            <td runat="server" id="tcLocalPulse3">
              <asp:Label ID="lblLocalPulse2" runat="server" />
            </td>
          </tr>
          <tr id="trGeneralCompliance" runat="server">
            <td id="TableCell86" runat="server">
              <b>General Non-Compliance:</b>
            </td>
            <td runat="server" id="tcGeneralCompliance1">
              <asp:Label ID="lblGeneralCompliance0" runat="server" />
            </td>
            <td runat="server" id="tcGeneralCompliance2">
              <asp:Label ID="lblGeneralCompliance1" runat="server" />
            </td>
            <td runat="server" id="tcGeneralCompliance3">
              <asp:Label ID="lblGeneralCompliance2" runat="server" />
            </td>
          </tr>
          <tr id="trCompression" runat="server">
            <td id="TableCell87" runat="server">
              <b>Compression:</b>
            </td>
            <td runat="server" id="tcvCompression1">
              <asp:Label ID="lblCompression0" runat="server" />
            </td>
            <td runat="server" id="tcCompression2">
              <asp:Label ID="lblCompression1" runat="server" />
            </td>
            <td runat="server" id="tcCompression3">
              <asp:Label ID="lblCompression2" runat="server" />
            </td>
          </tr>
          <tr id="trDiet" runat="server">
            <td id="TableCell88" runat="server">
              <b>Diet:</b>
            </td>
            <td runat="server" id="tcDiet1">
              <asp:Label ID="lblDiet0" runat="server" />
            </td>
            <td runat="server" id="tcDiet2">
              <asp:Label ID="lblDiet1" runat="server" />
            </td>
            <td runat="server" id="tcDiet3">
              <asp:Label ID="lblDiet2" runat="server" />
            </td>
          </tr>
          <tr id="trDressingChanges" runat="server">
            <td id="TableCell89" runat="server">
              <b>Dressing Changes:</b>
            </td>
            <td runat="server" id="tcDressingChanges1">
              <asp:Label ID="lblDressingChanges0" runat="server" />
            </td>
            <td runat="server" id="tcDressingChanges2">
              <asp:Label ID="lblDressingChanges1" runat="server" />
            </td>
            <td runat="server" id="tcDressingChanges3">
              <asp:Label ID="lblDressingChanges2" runat="server" />
            </td>
          </tr>
          <tr id="trExercise" runat="server">
            <td id="TableCell90" runat="server">
              <b>Exercise:</b>
            </td>
            <td runat="server" id="tcExercise1">
              <asp:Label ID="lblExercise0" runat="server" />
            </td>
            <td runat="server" id="tcExercise2">
              <asp:Label ID="lblExercise1" runat="server" />
            </td>
            <td runat="server" id="tcExercise3">
              <asp:Label ID="lblExercise2" runat="server" />
            </td>
          </tr>
          <tr id="trLimbElevation" runat="server">
            <td id="TableCell91" runat="server">
              <b>Limb Elevation:</b>
            </td>
            <td runat="server" id="tcLimbElevation1">
              <asp:Label ID="lblLimbElevation0" runat="server" />
            </td>
            <td runat="server" id="tcLimbElevation2">
              <asp:Label ID="lblLimbElevation1" runat="server" />
            </td>
            <td runat="server" id="tcLimbElevation3">
              <asp:Label ID="lblLimbElevation2" runat="server" />
            </td>
          </tr>
          <tr id="trMedication" runat="server">
            <td id="TableCell92" runat="server">
              <b>Medication:</b>
            </td>
            <td runat="server" id="tcMedication1">
              <asp:Label ID="lblMedication0" runat="server" />
            </td>
            <td runat="server" id="tcMedication2">
              <asp:Label ID="lblMedication1" runat="server" />
            </td>
            <td runat="server" id="tcMedication3">
              <asp:Label ID="lblMedication2" runat="server" />
            </td>
          </tr>
          <tr id="trOffLoadingProtection" runat="server">
            <td id="TableCell93" runat="server">
              <b>Off-Loading / Protection:</b>
            </td>
            <td runat="server" id="tcOffLoadingProtection1">
              <asp:Label ID="lblOffLoadingProtection0" runat="server" />
            </td>
            <td runat="server" id="tcOffLoadingProtection2">
              <asp:Label ID="lblOffLoadingProtection1" runat="server" />
            </td>
            <td runat="server" id="tcOffLoadingProtection3">
              <asp:Label ID="lblOffLoadingProtection2" runat="server" />
            </td>
          </tr>
          <tr id="trSmokingCessation" runat="server">
            <td id="TableCell94" runat="server">
              <b>Smoking Cessation:</b>
            </td>
            <td runat="server" id="tcSmokingCessation1">
              <asp:Label ID="lblSmokingCessation0" runat="server" />
            </td>
            <td runat="server" id="tcSmokingCessation2">
              <asp:Label ID="lblSmokingCessation1" runat="server" />
            </td>
            <td runat="server" id="tcSmokingCessation3">
              <asp:Label ID="lblSmokingCessation2" runat="server" />
            </td>
          </tr>
          <tr id="trWoundVisits" runat="server">
            <td id="TableCell95" runat="server">
              <b>Wound Visits:</b>
            </td>
            <td runat="server" id="tcWoundVisits1">
              <asp:Label ID="lblWoundVisits0" runat="server" />
            </td>
            <td runat="server" id="tcWoundVisits2">
              <asp:Label ID="lblWoundVisits1" runat="server" />
            </td>
            <td runat="server" id="tcWoundVisits3">
              <asp:Label ID="lblWoundVisits2" runat="server" />
            </td>
          </tr>
          <tr id="trHBOVisits" runat="server">
            <td id="TableCell96" runat="server">
              <b>HBO Visits:</b>
            </td>
            <td runat="server" id="tcHBOVisits1">
              <asp:Label ID="lblHBOVisits0" runat="server" />
            </td>
            <td runat="server" id="tcHBOVisits2">
              <asp:Label ID="lblHBOVisits1" runat="server" />
            </td>
            <td runat="server" id="tcHBOVisits3">
              <asp:Label ID="lblHBOVisits2" runat="server" />
            </td>
          </tr>
          <tr id="trOther" runat="server">
            <td id="TableCell97" runat="server">
              <b>Other:</b>
            </td>
            <td runat="server" id="tcOther1">
              <asp:Label ID="lblOther0" runat="server" />
            </td>
            <td runat="server" id="tcOther2">
              <asp:Label ID="lblOther1" runat="server" />
            </td>
            <td runat="server" id="tcOther3">
              <asp:Label ID="lblOther2" runat="server" />
            </td>
          </tr>
          <tr id="trAdvancedProducts" runat="server">
            <td id="TableCell98" runat="server">
              <b>Products Used:</b>
            </td>
            <td runat="server" id="tcAdvancedProducts1">
              <asp:Label ID="lblAdvancedProducts0" runat="server" />
            </td>
            <td runat="server" id="tcAdvancedProducts2">
              <asp:Label ID="lblAdvancedProducts1" runat="server" />
            </td>
            <td runat="server" id="tcAdvancedProducts3">
              <asp:Label ID="lblAdvancedProducts2" runat="server" />
            </td>
          </tr>
          <tr id="trAssessmentNotes" runat="server">
            <td id="TableCell99" runat="server">
              <b>Assessment Notes:</b>
            </td>
            <td runat="server" id="tcAssessmentNotes1">
              <asp:Label ID="lblAssessmentNotes0" runat="server" />
            </td>
            <td runat="server" id="tcAssessmentNotes2">
              <asp:Label ID="lblAssessmentNotes1" runat="server" />
            </td>
            <td runat="server" id="tcAssessmentNotes3">
              <asp:Label ID="lblAssessmentNotes2" runat="server" />
            </td>
          </tr>
        </table>
      </ItemTemplate>
    </asp:Repeater>
   <WoundExpert:ContentGroup ID="cgTreatmentNotes" runat="server" Title="Treatment Notes"
      BodyCSSClass="scgBody">
        <asp:Repeater runat="server" ID="rptTreatmentNotes" OnItemDataBound="rptTreatmentNotes_ItemDataBound">
            <ItemTemplate>
                <WoundExpert:TreatmentNotes ID="ucTreatmentNotes" runat="server"></WoundExpert:TreatmentNotes>
                <br />
            </ItemTemplate>        
        </asp:Repeater>          
    </WoundExpert:ContentGroup>
  </WoundExpert:ContentGroup>
