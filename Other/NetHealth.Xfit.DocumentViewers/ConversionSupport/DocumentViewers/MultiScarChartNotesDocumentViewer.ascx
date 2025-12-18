<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_MultiScarChartNotesDocumentViewer" Codebehind="MultiScarChartNotesDocumentViewer.ascx.cs" %>


<%@ Register Src="../UserControls/ScarTreatmentNotes.ascx" TagName="TreatmentNotes"
  TagPrefix="WoundExpert" %>
  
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
                                <span>Weight(lbs):</span>
              </td>
              <td>
                <asp:Label ID="lblWeight" runat="server"></asp:Label>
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
  <WoundExpert:ContentGroup ID="cgAssessments" runat="server" Title="Scar Assessments"
    BodyCSSClass="cgBodyNoBGMultiChartNotes">
    <asp:Repeater ID="rptScars" runat="server" OnItemDataBound="rptScars_ItemDataBound">
      <ItemTemplate>
        <table id="tblScars" class="SearchResults vtAllTD" style="margin: 5px 0 10px 0; width: 686px;
          table-layout: fixed;">
          <tr id="trScarNumber" runat="server">
            <td id="tcScarNumber0" runat="server">
              <b>Scar Number:</b>
            </td>
            <td runat="server" style="width: 165px; text-align: center;" id="tcScarNumber1">
              <asp:Label ID="lblScarNumber0" runat="server" />
            </td>
            <td runat="server" style="width: 165px; text-align: center;" id="tcScarNumber2">
              <asp:Label ID="lblScarNumber1" runat="server" />
            </td>
            <td runat="server" style="width: 165px; text-align: center;" id="tcScarNumber3">
              <asp:Label ID="lblScarNumber2" runat="server" />
            </td>
          </tr>
          <tr id="trPhotos" runat="server">
            <td id="TableCell2" runat="server">
              <b>Photos:</b>
            </td>
            <td runat="server" id="tcPhotos1" class="MultiImages">
              <asp:PlaceHolder ID="Photos0" runat="server" />
            </td>
            <td runat="server" id="tcPhotos2" class="MultiImages">
              <asp:PlaceHolder ID="Photos1" runat="server" />
            </td>
            <td runat="server" id="tcPhotos3" class="MultiImages">
              <asp:PlaceHolder ID="Photos2" runat="server" />
            </td>
          </tr>
          <tr id="trScarLocation" runat="server">
            <td id="tcScarLocation0" runat="server">
              <b>Scar Location:</b>
            </td>
            <td runat="server" id="tcScarLocation1">
              <asp:Label ID="lblScarLocation0" runat="server" />
            </td>
            <td runat="server" id="tcScarLocation2">
              <asp:Label ID="lblScarLocation1" runat="server" />
            </td>
            <td runat="server" id="tcScarLocation3">
              <asp:Label ID="lblScarLocation2" runat="server" />
            </td>
          </tr>
          <tr id="trAssociatedBurn" runat="server">
            <td id="tcAssociatedBurn0" runat="server">
              <b>Associated Burn:</b>
            </td>
            <td runat="server" id="tcAssociatedBurn1">
              <asp:Label ID="lblAssociatedBurn0" runat="server" />
            </td>
            <td runat="server" id="tcAssociatedBurn2">
              <asp:Label ID="lblAssociatedBurn1" runat="server" />
            </td>
            <td runat="server" id="tcAssociatedBurn3">
              <asp:Label ID="lblAssociatedBurn2" runat="server" />
            </td>
          </tr>
          <tr id="trAssociatedBurnType" runat="server">
            <td id="tcAssociatedBurnType0" runat="server">
              <b>Associated Burn Type:</b>
            </td>
            <td runat="server" id="tcAssociatedBurnType1">
              <asp:Label ID="lblAssociatedBurnType0" runat="server" />
            </td>
            <td runat="server" id="tcAssociatedBurnType2">
              <asp:Label ID="lblAssociatedBurnType1" runat="server" />
            </td>
            <td runat="server" id="tcAssociatedBurnType3">
              <asp:Label ID="lblAssociatedBurnType2" runat="server" />
            </td>
          </tr>
          <tr id="trScarDateAcquired" runat="server">
            <td id="tcScarDateAcquired0" runat="server">
              <b>Date Acquired:</b>
            </td>
            <td runat="server" id="tcScarDateAcquired1">
              <asp:Label ID="lblScarDateAcquired0" runat="server" />
            </td>
            <td runat="server" id="tcScarDateAcquired2">
              <asp:Label ID="lblScarDateAcquired1" runat="server" />
            </td>
            <td runat="server" id="tcScarDateAcquired3">
              <asp:Label ID="lblScarDateAcquired2" runat="server" />
            </td>
          </tr>
          <tr id="trScarStatus" runat="server">
            <td id="tcScarStatus0" runat="server">
              <b>Scar Status:</b>
            </td>
            <td runat="server" id="tcScarStatus1">
              <asp:Label ID="lblScarStatus0" runat="server" />
            </td>
            <td runat="server" id="tcScarStatus2">
              <asp:Label ID="lblScarStatus1" runat="server" />
            </td>
            <td runat="server" id="tcScarStatus3">
              <asp:Label ID="lblScarStatus2" runat="server" />
            </td>
          </tr>
          <asp:Repeater ID="rptDynamicItemsInGrid" runat="server">
            <ItemTemplate>
              <tr>
                <td>
                  <b>
                    <asp:Label ID="lblItemTitle" runat="server" Text='<%# Eval("Header") %>' /></b>
                </td>
                <td>
                  <asp:Label ID="lblItemValue1" runat="server" Text='<%# Eval("ColumnText1") %>' />
                </td>
                <td>
                  <asp:Label ID="lblItemValue2" runat="server" Text='<%# Eval("ColumnText2") %>' />
                </td>
                <td>
                  <asp:Label ID="lblItemValue3" runat="server" Text='<%# Eval("ColumnText3") %>' />
                </td>
              </tr>
            </ItemTemplate>
          </asp:Repeater>
          <tr id="trScarAssessmentScore" runat="server">
            <td id="tcScarAssessmentScore0" runat="server">
              <b>Scar Assessment Score:</b>
            </td>
            <td runat="server" id="tcScarAssessmentScore1">
              <asp:Label ID="lblScarAssessmentScore0" runat="server" />
            </td>
            <td runat="server" id="tcScarAssessmentScore2">
              <asp:Label ID="lblScarAssessmentScore1" runat="server" />
            </td>
            <td runat="server" id="tcScarAssessmentScore3">
              <asp:Label ID="lblScarAssessmentScore2" runat="server" />
            </td>
          </tr>
          <tr id="trPain" runat="server">
            <td id="tcPain0" runat="server">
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
          <tr id="trItching" runat="server">
            <td id="tcItching0" runat="server">
              <b>Itching:</b>
            </td>
            <td runat="server" id="tcItching1">
              <asp:Label ID="lblItching0" runat="server" />
            </td>
            <td runat="server" id="tcItching2">
              <asp:Label ID="lblItching1" runat="server" />
            </td>
            <td runat="server" id="tcItching3">
              <asp:Label ID="lblItching2" runat="server" />
            </td>
          </tr>
          <tr id="trScarContracturePresent" runat="server">
            <td id="tcScarContracturePresent0" runat="server">
              <b>Scar Contracture Present:</b>
            </td>
            <td runat="server" id="tcScarContracturePresent1">
              <asp:Label ID="lblScarContracturePresent0" runat="server" />
            </td>
            <td runat="server" id="tcScarContracturePresent2">
              <asp:Label ID="lblScarContracturePresent1" runat="server" />
            </td>
            <td runat="server" id="tcScarContracturePresent3">
              <asp:Label ID="lblScarContracturePresent2" runat="server" />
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
    <div class="cg" runat="server" id="cgDynamicScarItemsOutsideGrid">
      <h2>
        Assessment Items</h2>
      <div class="cgBodyNoBG">
       <%-- <asp:Repeater ID="rptDynamicScarItemsOutsideGrid" runat="server" OnItemDataBound="rptDynamicScarItemsOutsideGrid_ItemDataBound">
          <ItemTemplate>
            <div class="cg" runat="server" id="cgBurn">
              <h2>
                <asp:Label ID="lblScarIdentification" runat="server" /></h2>
              <div class="cgBodyNoBG">
                <asp:DataList ID="dlAssessmentItem" runat="server" ExtractTemplateRows="True" DataKeyField="FacilityID"
                  Width="100%" HorizontalAlign="center" OnItemDataBound="dlAssessmentItem_ItemDataBound"
                  CssClass="ScarAssessmentItems" BorderWidth="0px">
                  <HeaderTemplate>
                    <asp:Table ID="tblHeader" runat="server">
                      <asp:TableRow ID="trHeader" runat="server">
                        <asp:TableCell ID="TableCellH1" runat="server" HorizontalAlign="Center">
                         &nbsp;         
                        </asp:TableCell>
                        <asp:TableCell ID="TableCellH2" runat="server" ColumnSpan="1" Font-Bold="true">
                                    Score
                        </asp:TableCell><asp:TableCell ID="TableCellH5" runat="server" HorizontalAlign="Center"
                          ColumnSpan="1" Font-Bold="true">
                                    Assessment
                        </asp:TableCell></asp:TableRow>
                    </asp:Table>
                  </HeaderTemplate>
                  <ItemTemplate>
                    <asp:Table ID="tblAssessment" runat="server">
                      <asp:TableRow ID="trAssessmentGroup" runat="server">
                        <asp:TableCell ID="tcGroupName" runat="server" ColumnSpan="3" HorizontalAlign="Left">
                          <asp:Label ID="lblGroupName" runat="server" Font-Bold="true" Text='<%# Eval("GroupName") %>' />
                        </asp:TableCell></asp:TableRow>
                      <asp:TableRow ID="trAssessmentItem" CssClass="trAssessmentItem" runat="server">
                        <asp:TableCell ID="tcAssessmentText" CssClass="tcAssessmentText" runat="server" ColumnSpan="1"
                          HorizontalAlign="left" Style="padding-left: 20px;">
                          &bull;
                          <asp:Label ID="lblAssessmentText" runat="server" Text='<%# Eval("AssessmentText") %>'
                            Width="96%" />
                        </asp:TableCell>
                        <asp:TableCell ID="tcAssessmentScore" CssClass="tcAssessmentScore" runat="server"
                          ColumnSpan="1" Width="5%" HorizontalAlign="Center">
                          <asp:Label ID="lblAssessmentItemScore" runat="server" Text='<%# Eval("AssessmentScore") %>' />
                        </asp:TableCell>
                        <asp:TableCell ID="tcAssessment" CssClass="tcAssessment" runat="server" Width="20%"
                          ColumnSpan="1" HorizontalAlign="center">
                          <asp:Label ID="lblAssessmentSelection" runat="server"></asp:Label>
                        </asp:TableCell>
                      </asp:TableRow>
                    </asp:Table>
                  </ItemTemplate>
                </asp:DataList>
                <div id="tblFooter" runat="server" style="text-align: center; margin: 0 auto;">
                  <b>Score: &nbsp;
                    <asp:Label ID="lblCalculatedScore" runat="server" /></b>
                </div>
              </div>
            </div>
          </ItemTemplate>
        </asp:Repeater>--%>        
      </div>
    </div>
  </WoundExpert:ContentGroup>
  <WoundExpert:ContentGroup ID="cgTreatmentNotes" runat="server" Title="Treatment Notes"
          BodyCSSClass="scgBody">
          <asp:Repeater runat="server" ID="rptTreatmentNotes" OnItemDataBound="rptTreatmentNotes_ItemDataBound">
            <ItemTemplate>
              <Woundexpert:TreatmentNotes ID="ucTreatmentNotes" runat="server">
              </Woundexpert:TreatmentNotes>  
            </ItemTemplate>        
          </asp:Repeater>         
  </WoundExpert:ContentGroup>  