<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_MultiBurnChartNotesDocumentViewer" Codebehind="MultiBurnChartNotesDocumentViewer.ascx.cs" %>

<%@ Register Src="../UserControls/BurnTreatmentNotes.ascx" TagName="TreatmentNotes"
  TagPrefix="WoundExpert" %>
  
  <WoundExpert:ContentGroup ID="cgVitals" runat="server" Title="Vital Signs">
        <table runat="server" width="100%" id="tblVitals" class="vtAllTD">
      <tr>
        <td class="TwoCells">
          <table style="width: 100%;">
            <tr>
              <td>
                                <span>Height/Length (in):</span>
              </td>
              <td>
                <asp:Label ID="lblHeight" runat="server"></asp:Label>
              </td>
            </tr>
            <tr>
              <td>
                                <span>Height/Length (cm):</span>
              </td>
              <td>
                <asp:Label ID="lblMetricHeightConverted" runat="server"></asp:Label>
              </td>
            </tr>
            <tr>
              <td>
                                <span>Weight (lbs):</span>
              </td>
              <td>
                <asp:Label ID="lblWeight" runat="server"></asp:Label>
              </td>
            </tr>
            <tr>
              <td>
                                <span>Weight (kgs):</span>
              </td>
              <td>
                <asp:Label ID="lblMetricWeightConverted" runat="server"></asp:Label>
              </td>
            </tr>
            <tr>
                            <td>
                <span>Temperature (&#176;F):</span>
              </td>
              <td>
                <asp:Label ID="lblTemp" runat="server" />
              </td>
            </tr>
            <tr>
                            <td>
                <span>Temperature (&#176;C):</span>
              </td>
              <td>
                <asp:Label ID="lblMetricTemperatureConverted" runat="server" />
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
            <tr runat="server">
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
  <WoundExpert:ContentGroup ID="cgAssessments" runat="server" Title="Burn Assessments"
    BodyCSSClass="cgBodyNoBGMultiChartNotes MultiChartWrapper">
    <asp:Repeater ID="rptBurns" runat="server" OnItemDataBound="rptBurns_ItemDataBound">
      <ItemTemplate>
        <table id="tblBurns" runat="server" class="SearchResults vtAllTD" style="margin: 5px 0 10px 0;
          width: 666px; table-layout: fixed;">
          <tr id="trBurnNumber" runat="server">
            <td id="TableCell1" runat="server" style="width: 195px;">
              <b>Burn Number:</b>
            </td>
            <td runat="server" style="width: 165px; text-align: center;" class="MultiHeader"
              id="tcBurnNumber1">
              <asp:Label ID="lblBurnNumber0" runat="server" />
            </td>
            <td runat="server" style="width: 165px; text-align: center;" class="MultiHeader"
              id="tcBurnNumber2">
              <asp:Label ID="lblBurnNumber1" runat="server" />
            </td>
            <td runat="server" style="width: 165px; text-align: center;" class="MultiHeader"
              id="tcBurnNumber3">
              <asp:Label ID="lblBurnNumber2" runat="server" />
            </td>
          </tr>
          <tr id="trPhotos" runat="server">
            <td id="TableCell2" runat="server">
              <b>Photos:</b>
            </td>
            <td runat="server" id="tcPhotos0" class="MultiImages">
              <asp:PlaceHolder ID="Photos0" runat="server" />
            </td>
            <td runat="server" id="tcPhotos1" class="MultiImages">
              <asp:PlaceHolder ID="Photos1" runat="server" />
            </td>
            <td runat="server" id="tcPhotos2" class="MultiImages">
              <asp:PlaceHolder ID="Photos2" runat="server" />
            </td>
          </tr>
          <tr id="trBurnLocation" runat="server">
            <td id="TableCell3" runat="server">
              <b>Burn Location:</b>
            </td>
            <td runat="server" id="tcBurnLOcation1">
              <asp:Label ID="lblBurnLocation0" runat="server" />
            </td>
            <td runat="server" id="tcBurnLOcation2">
              <asp:Label ID="lblBurnLocation1" runat="server" />
            </td>
            <td runat="server" id="tcBurnLOcation3">
              <asp:Label ID="lblBurnLocation2" runat="server" />
            </td>
          </tr>
          <tr id="trBurnType" runat="server">
            <td id="TableCell4" runat="server">
              <b>Burn Type:</b>
            </td>
            <td runat="server" id="tcBurnType1">
              <asp:Label ID="lblBurnType0" runat="server" />
            </td>
            <td runat="server" id="tcBurnType2">
              <asp:Label ID="lblBurnType1" runat="server" />
            </td>
            <td runat="server" id="tcBurnType3">
              <asp:Label ID="lblBurnType2" runat="server" />
            </td>
          </tr>
          <tr id="trBurnDateAcquired" runat="server">
            <td id="TableCell5" runat="server">
              <b>Date Acquired:</b>
            </td>
            <td runat="server" id="tcDateAquired1">
              <asp:Label ID="lblBurnDateAquired0" runat="server" />
            </td>
            <td runat="server" id="tcDateAquired2">
              <asp:Label ID="lblBurnDateAquired1" runat="server" />
            </td>
            <td runat="server" id="tcDateAquired3">
              <asp:Label ID="lblBurnDateAquired2" runat="server" />
            </td>
          </tr>
          <tr id="trBurnDepth" runat="server">
            <td id="tcBurnDepth0" runat="server">
              <b>Burn Depth:</b>
            </td>
            <td runat="server" id="tcBurnDepth1">
              <asp:Label ID="lblBurnDepth0" runat="server" />
            </td>
            <td runat="server" id="tcBurnDepth2">
              <asp:Label ID="lblBurnDepth1" runat="server" />
            </td>
            <td runat="server" id="tcBurnDepth3">
              <asp:Label ID="lblBurnDepth2" runat="server" />
            </td>
          </tr>
          <tr id="trExudateAmount" runat="server">
            <td id="tcExudateAmount0" runat="server">
              <b>Exudate Amount:</b>
            </td>
            <td runat="server" id="tcExudateAmount1">
              <asp:Label ID="lblExudateAmount0" runat="server" />
            </td>
            <td runat="server" id="tcExudateAmount2">
              <asp:Label ID="lblExudateAmount1" runat="server" />
            </td>
            <td runat="server" id="tcExudateAmount3">
              <asp:Label ID="lblExudateAmount2" runat="server" />
            </td>
          </tr>
          <tr id="trExudateType" runat="server">
            <td id="tcExudateType0" runat="server">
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
          <tr id="trOdor" runat="server">
            <td id="tcOdor0" runat="server">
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
          <tr id="trCultureSent" runat="server">
            <td id="tcCultureSent0" runat="server">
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
          <tr id="trPeriBurnSkin" runat="server">
            <td id="tcPeriBurnSkin0" runat="server">
              <b>Peri-Burn Skin:</b>
            </td>
            <td runat="server" id="tcPeriBurnSkin1">
              <asp:Label ID="lblPeriBurnSkin0" runat="server" />
            </td>
            <td runat="server" id="tcPeriBurnSkin2">
              <asp:Label ID="lblPeriBurnSkin1" runat="server" />
            </td>
            <td runat="server" id="tcPeriBurnSkin3">
              <asp:Label ID="lblPeriBurnSkin2" runat="server" />
            </td>
          </tr>
          <tr id="trEschar" runat="server">
            <td id="tcEschar0" runat="server">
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
          <tr id="trBlister" runat="server">
            <td id="tcBlister0" runat="server">
              <b>Blister:</b>
            </td>
            <td runat="server" id="tcBlister1">
              <asp:Label ID="lblBlister0" runat="server" />
            </td>
            <td runat="server" id="tcBlister2">
              <asp:Label ID="lblBlister1" runat="server" />
            </td>
            <td runat="server" id="tcBlister3">
              <asp:Label ID="lblBlister2" runat="server" />
            </td>
          </tr>
          <tr id="trSlough" runat="server">
            <td id="tcSlough0" runat="server">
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
          <tr id="trGranulation" runat="server">
            <td id="tcGranulation0" runat="server">
              <b>Granulation:</b>
            </td>
            <td runat="server" id="tcGranulation1">
              <asp:Label ID="lblGranulation0" runat="server" />
            </td>
            <td runat="server" id="tcGranulation2">
              <asp:Label ID="lblGranulation1" runat="server" />
            </td>
            <td runat="server" id="tcGranulation3">
              <asp:Label ID="lblGranulation2" runat="server" />
            </td>
          </tr>
          <tr id="trGranulationTexture" runat="server">
            <td id="tcGranulationTexture0" runat="server" class="subItem">
              <b>Texture:</b>
            </td>
            <td runat="server" id="tcGranulationTexture1">
              <asp:Label ID="lblGranulationTexture0" runat="server" />
            </td>
            <td runat="server" id="tcGranulationTexture2">
              <asp:Label ID="lblGranulationTexture1" runat="server" />
            </td>
            <td runat="server" id="tcGranulationTexture3">
              <asp:Label ID="lblGranulationTexture2" runat="server" />
            </td>
          </tr>
          <tr id="trEpithelization" runat="server">
            <td id="tcEpithelization0" runat="server">
              <b>Epithelization:</b>
            </td>
            <td runat="server" id="tcEpithelization1">
              <asp:Label ID="lblEpithelization0" runat="server" />
            </td>
            <td runat="server" id="tcEpithelization2">
              <asp:Label ID="lblEpithelization1" runat="server" />
            </td>
            <td runat="server" id="tcEpithelization3">
              <asp:Label ID="lblEpithelization2" runat="server" />
            </td>
          </tr>
          <tr id="trPeripheralNeuropathy" runat="server">
            <td id="tcPeripheralNeuropathy0" runat="server">
              <b>Peripheral Neuropathy:</b>
            </td>
            <td runat="server" id="tcPeripheralNeuropathy1">
              <asp:Label ID="lblPeripheralNeuropathy0" runat="server" />
            </td>
            <td runat="server" id="tcPeripheralNeuropathy2">
              <asp:Label ID="lblPeripheralNeuropathy1" runat="server" />
            </td>
            <td runat="server" id="tcPeripheralNeuropathy3">
              <asp:Label ID="lblPeripheralNeuropathy2" runat="server" />
            </td>
          </tr>
          <tr id="trScarContracture" runat="server">
            <td id="tcScarContracture0" runat="server">
              <b>Scar Contracture:</b>
            </td>
            <td runat="server" id="tcScarContracture1">
              <asp:Label ID="lblScarContracture0" runat="server" />
            </td>
            <td runat="server" id="tcScarContracture2">
              <asp:Label ID="lblScarContracture1" runat="server" />
            </td>
            <td runat="server" id="tcScarContracture3">
              <asp:Label ID="lblScarContracture2" runat="server" />
            </td>
          </tr>
          <tr id="trJointContracture" runat="server">
            <td id="tcJointContracture0" runat="server">
              <b>Joint Contracture:</b>
            </td>
            <td runat="server" id="tcJointContracture1">
              <asp:Label ID="lblJointContracture0" runat="server" />
            </td>
            <td runat="server" id="tcJointContracture2">
              <asp:Label ID="lblJointContracture1" runat="server" />
            </td>
            <td runat="server" id="tcJointContracture3">
              <asp:Label ID="lblJointContracture2" runat="server" />
            </td>
          </tr>
          <tr id="trHeterotrophicOssification" runat="server">
            <td id="tcHeterotrophicOssification0" runat="server">
              <b>Heterotrophic Ossification</b>
            </td>
            <td runat="server" id="tcHeterotrophicOssification1">
              <asp:Label ID="lblHeterotrophicOssification0" runat="server" />
            </td>
            <td runat="server" id="tcHeterotrophicOssification2">
              <asp:Label ID="lblHeterotrophicOssification1" runat="server" />
            </td>
            <td runat="server" id="tcHeterotrophicOssification3">
              <asp:Label ID="lblHeterotrophicOssification2" runat="server" />
            </td>
          </tr>
          <tr id="trHypertrophicScar" runat="server">
            <td id="tcHypertrophicScar0" runat="server">
              <b>Hypertrophic Scar:</b>
            </td>
            <td runat="server" id="tcHypertrophicScar1">
              <asp:Label ID="lblHypertrophicScar0" runat="server" />
            </td>
            <td runat="server" id="tcHypertrophicScar2">
              <asp:Label ID="lblHypertrophicScar1" runat="server" />
            </td>
            <td runat="server" id="tcHypertrophicScar3">
              <asp:Label ID="lblHypertrophicScar2" runat="server" />
            </td>
          </tr>
          <tr id="trKeloid" runat="server">
            <td id="tcKeloid0" runat="server">
              <b>Keloid:</b>
            </td>
            <td runat="server" id="tcKeloid1">
              <asp:Label ID="lblKeloid0" runat="server" />
            </td>
            <td runat="server" id="tcKeloid2">
              <asp:Label ID="lblKeloid1" runat="server" />
            </td>
            <td runat="server" id="tcKeloid3">
              <asp:Label ID="lblKeloid2" runat="server" />
            </td>
          </tr>
          <tr id="trEdema" runat="server">
            <td id="tcEdema0" runat="server">
              <b>Edema:</b>
            </td>
            <td runat="server" id="tcEdema1">
              <asp:Label ID="lblEdema0" runat="server" />
            </td>
            <td runat="server" id="tcEdema2">
              <asp:Label ID="lblEdema1" runat="server" />
            </td>
            <td runat="server" id="tcEdema3">
              <asp:Label ID="lblEdema2" runat="server" />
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
    <div class="cg" runat="server" id="cgTransplants">
    <h2>Grafts / Flaps</h2>
    <div class="cgBodyNoBG">
      <asp:Repeater ID="rptTransplantBurns" runat="server" OnItemDataBound="rptTransplantBurns_OnItemDataBound" >
        <ItemTemplate>
          <div class="cg" runat="server" id="cgBurn">
            <h2>
              <asp:Label ID="lblBurnIdentification" runat="server" /></h2>
            <div class="cgBodyNoBG">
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
            </div>
          </div>
        </ItemTemplate>
      </asp:Repeater>
    </div>
  </div>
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
