<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_MultiStomaChartNotesDocumentViewer" Codebehind="MultiStomaChartNotesDocumentViewer.ascx.cs" %>

<%@ Register Src="../UserControls/StomaTreatmentNotes.ascx" TagName="TreatmentNotes" TagPrefix="WoundExpert" %>

<script language="javascript" type="text/javascript">
    function HideRows(printAll)
    {
      // Hide rows with no data.

      var multiStomaTableControl = getElementsByClassName(document, "table", "stomaTable");
            
      for (var stomaGroup = 0; stomaGroup < multiStomaTableControl.length; stomaGroup++)
      {
        var tbl = multiStomaTableControl[stomaGroup];
        var body = null;
        var trs = null;

        if (tbl)
        {
          body = tbl.getElementsByTagName('tbody')[0];
          trs = body.getElementsByTagName('tr');
        }
        else
        {
          return;
        }
        if (printAll != '1')
        {

          for (a = 0; a < trs.length; a++)
          {
            var tds = trs[a].getElementsByTagName('td');
            var startCells = false;
            var has1 = true;
            var has2 = true;
            var has3 = true;
            var tcCount = 0;
            for (b = 0; b < tds.length; b++)
            {
              var ctrl = GetControlID(tds[b].id);
              var start = ctrl.substring(0, 2);
              if (start == 'tc')
              {
                tcCount++;
              }
              else
              {
                continue;
              }
              // Check all the spans in the td. Innerhtml should be null.
              var spns = tds[b].getElementsByTagName('span')
              for (c = 0; c < spns.length; c++)
              {
                //alert ('spn  ' + spns[c].innerHTML)
                if (spns[c].innerHTML == "N/A" || spns[c].innerHTML == "" || spns[c].innerHTML == 'undefined')
                {
                  if (tcCount == 1)
                  {
                    has1 = false;
                  }
                  if (tcCount == 2)
                  {
                    has2 = false;
                  }
                  if (tcCount == 3)
                  {
                    has3 = false;
                  }
                  if (has1 == false && has2 == false && has3 == false)
                  {
                    trs[a].style.display = 'none';
                    break;
                  }
                }
              }
            }
          }
        }
      }
    }           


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
  <WoundExpert:ContentGroup ID="cgAssessments" runat="server" Title="Stoma Assessments" BodyCSSClass="cgBodyNoBGMultiChartNotes MultiChartWrapper">
    <asp:Repeater ID="rptStomas" runat="server" OnItemDataBound="rptStomas_ItemDataBound">
      <ItemTemplate>
        <table id="tblStomas" runat="server" class="SearchResults vtAllTD stomaTable" style="margin: 5px 0 10px 0; width: 666px; table-layout: fixed;">
          <tr id="trStomaNumbers" runat="server">
            <td id="TableCell1" runat="server" style="width: 195px;">
              <b>Stoma Number:</b>
            </td>
            <td runat="server" style="width: 165px;" id="tcStomaNumber1">
              <asp:Label ID="lblStomaNumber0" runat="server" />
            </td>
            <td runat="server" style="width: 165px;" id="tcStomaNumber2">
              <asp:Label ID="lblStomaNumber1" runat="server" />
            </td>
            <td runat="server" style="width: 165px;" id="tcStomaNumber3">
              <asp:Label ID="lblStomaNumber2" runat="server" />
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
          <tr id="trStomaType" runat="server">
            <td id="TableCell3" runat="server">
              <b>Stoma Type:</b>
            </td>
            <td runat="server" id="tcStomaType1">
              <asp:Label ID="lblStomaType0" runat="server" />
            </td>
            <td runat="server" id="tcStomaType2">
              <asp:Label ID="lblStomaType1" runat="server" />
            </td>
            <td runat="server" id="tcStomaType3">
              <asp:Label ID="lblStomaType2" runat="server" />
            </td>
          </tr>
          <tr id="trStomaConstruction" runat="server">
            <td id="TableCell4" runat="server">
              <b>Stoma Construction:</b>
            </td>
            <td runat="server" id="tcStomaConstruction1">
              <asp:Label ID="lblStomaConstruction0" runat="server" />
            </td>
            <td runat="server" id="tcStomaConstruction2">
              <asp:Label ID="lblStomaConstruction1" runat="server" />
            </td>
            <td runat="server" id="tcStomaConstruction3">
              <asp:Label ID="lblStomaConstruction2" runat="server" />
            </td>
          </tr>
          <tr id="trStomaLocation" runat="server">
            <td id="TableCell5" runat="server">
              <b>Stoma Location:</b>
            </td>
            <td runat="server" id="tcStomaLOcation1">
              <asp:Label ID="lblStomaLocation0" runat="server" />
            </td>
            <td runat="server" id="tcStomaLOcation2">
              <asp:Label ID="lblStomaLocation1" runat="server" />
            </td>
            <td runat="server" id="tcStomaLOcation3">
              <asp:Label ID="lblStomaLocation2" runat="server" />
            </td>
          </tr>
          <tr id="trSurgeryDate" runat="server">
            <td id="TableCell6" runat="server">
              <b>Surgery Date:</b>
            </td>
            <td runat="server" id="tcSurgeryDate1">
              <asp:Label ID="lblStomaSurgeryDate0" runat="server" />
            </td>
            <td runat="server" id="tcSurgeryDate2">
              <asp:Label ID="lblStomaSurgeryDate1" runat="server" />
            </td>
            <td runat="server" id="tcSurgeryDate3">
              <asp:Label ID="lblStomaSurgeryDate2" runat="server" />
            </td>
          </tr>
          <tr id="trStatus" runat="server">
            <td id="TableCell7" runat="server">
              <b>Stoma Status:</b>
            </td>
            <td runat="server" id="tcStomaStatus1">
              <asp:Label ID="lblStomaStatus0" runat="server" />
            </td>
            <td runat="server" id="tcStomaStatus2">
              <asp:Label ID="lblStomaStatus1" runat="server" />
            </td>
            <td runat="server" id="tcStomaStatus3">
              <asp:Label ID="lblStomaStatus2" runat="server" />
            </td>
          </tr>
          <tr id="trShape" runat="server">
            <td id="TableCell8" runat="server">
              <b>Shape:</b>
            </td>
            <td runat="server" id="tcShape1">
              <asp:Label ID="lblShape0" runat="server" />
            </td>
            <td runat="server" id="tcShape2">
              <asp:Label ID="lblShape1" runat="server" />
            </td>
            <td runat="server" id="tcShape3">
              <asp:Label ID="lblShape2" runat="server" />
            </td>
          </tr>
          <tr id="trSize" runat="server">
            <td id="TableCell9" runat="server">
              <asp:Label ID="lblSizeTitle" Font-Bold="true" runat="server" />
            </td>
            <td runat="server" id="tcSize1">
              <asp:Label ID="lblSize0" runat="server" />
            </td>
            <td runat="server" id="tcSize2">
              <asp:Label ID="lblSize1" runat="server" />
            </td>
            <td runat="server" id="tcSize3">
              <asp:Label ID="lblSize2" runat="server" />
            </td>
          </tr>
          <tr id="trStomaAppearance" runat="server">
            <td id="TableCell10" runat="server">
              <b>Stoma Appearance:</b>
            </td>
            <td runat="server" id="tcStomaAppearance1">
              <asp:Label ID="lblStomaAppearance0" runat="server" />
            </td>
            <td runat="server" id="tcStomaAppearance2">
              <asp:Label ID="lblStomaAppearance1" runat="server" />
            </td>
            <td runat="server" id="tcStomaAppearance3">
              <asp:Label ID="lblStomaAppearance2" runat="server" />
            </td>
          </tr>
          <tr id="trPeristomalSkinCondition" runat="server">
            <td id="TableCell11" runat="server">
              <b>Peristomal Skin Condition:</b>
            </td>
            <td runat="server" id="tcPeristomalSkinCondition1">
              <asp:Label ID="lblPeristomalSkinCondition0" runat="server" />
            </td>
            <td runat="server" id="tcPeristomalSkinCondition2">
              <asp:Label ID="lblPeristomalSkinCondition1" runat="server" />
            </td>
            <td runat="server" id="tcPeristomalSkinCondition3">
              <asp:Label ID="lblPeristomalSkinCondition2" runat="server" />
            </td>
          </tr>
          <tr id="trStomaFunctioning" runat="server">
            <td id="TableCell12" runat="server">
              <b>Stoma Functioning:</b>
            </td>
            <td runat="server" id="tcStomaFunctioning1">
              <asp:Label ID="lblStomaFunctioning0" runat="server" />
            </td>
            <td runat="server" id="tcStomaFunctioning2">
              <asp:Label ID="lblStomaFunctioning1" runat="server" />
            </td>
            <td runat="server" id="tcStomaFunctioning3">
              <asp:Label ID="lblStomaFunctioning2" runat="server" />
            </td>
          </tr>
          <tr id="trFlatusPresent" runat="server">
            <td id="TableCell13" runat="server">
              <b>Flatus Present:</b>
            </td>
            <td runat="server" id="tcFlatusPresent1">
              <asp:Label ID="lblFlatusPresent0" runat="server" />
            </td>
            <td runat="server" id="tcFlatusPresent2">
              <asp:Label ID="lblFlatusPresent1" runat="server" />
            </td>
            <td runat="server" id="tcFlatusPresent3">
              <asp:Label ID="lblFlatusPresent2" runat="server" />
            </td>
          </tr>
          <tr id="trStoolPresent" runat="server">
            <td id="TableCell14" runat="server">
              <b>Stool Present:</b>
            </td>
            <td runat="server" id="tcStoolPresent1">
              <asp:Label ID="lblStoolPresent0" runat="server" />
            </td>
            <td runat="server" id="tcStoolPresent2">
              <asp:Label ID="lblStoolPresent1" runat="server" />
            </td>
            <td runat="server" id="tcStoolPresent3">
              <asp:Label ID="lblStoolPresent2" runat="server" />
            </td>
          </tr>
          <tr id="trUrinePresent" runat="server">
            <td id="Td1" runat="server">
              <b>Urine Present:</b>
            </td>
            <td runat="server" id="tcUrinePresent1">
              <asp:Label ID="lblUrinePresent0" runat="server" />
            </td>
            <td runat="server" id="tcUrinePresent2">
              <asp:Label ID="lblUrinePresent1" runat="server" />
            </td>
            <td runat="server" id="tcUrinePresent3">
              <asp:Label ID="lblUrinePresent2" runat="server" />
            </td>
          </tr>
          <tr id="trAssessmentNotes" runat="server">
            <td>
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
    <WoundExpert:ContentGroup ID="cgTreatmentNotes" runat="server" Title="Treatment Notes" BodyCSSClass="scgBody">
      <asp:Repeater runat="server" ID="rptTreatmentNotes" OnItemDataBound="rptTreatmentNotes_ItemDataBound">
            <ItemTemplate>
                <WoundExpert:TreatmentNotes ID="ucTreatmentNotes" runat="server"></WoundExpert:TreatmentNotes>
                <br />
            </ItemTemplate>        
        </asp:Repeater>  
    </WoundExpert:ContentGroup>
  </WoundExpert:ContentGroup>