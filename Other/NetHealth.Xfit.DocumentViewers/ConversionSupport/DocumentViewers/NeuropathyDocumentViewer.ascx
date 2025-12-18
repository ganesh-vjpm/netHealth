<%@ Control Language="C#" AutoEventWireup="true"
  Inherits="DocumentViewers_NeuropathyDocumentViewer" Codebehind="NeuropathyDocumentViewer.ascx.cs" %>

<WoundExpert:ContentGroup ID="cgDiagram" runat="server">
    <style type="text/css">
        .NotPerformed tbody{
            display:grid;
        }
    </style>
  <table id="tblNotPerformed" runat="server" class ="NotPerformed">
    <tr runat="server" id="trNotPerformedMedicalReason">
      <td>
        <asp:Image ID="imgNotPerformedMedicalReason" runat="server" CssClass="imgCheck" ImageUrl="~/images/checkbox_unchecked.gif" />
        <asp:Label ID="lblNotPerformedMedicalReasonText" runat="server" Text="Foot exam not performed for medical reason" />
      </td>
    </tr>
    <tr runat="server" id="trNotPerformedDocumentedReasons">
      <td>
        <asp:Image ID="imgNotPerformedDocumentedReasons" runat="server" CssClass="imgCheck" ImageUrl="~/images/checkbox_unchecked.gif" />
        <asp:Label ID="lblNotPerformedDocumentedReasonsText" runat="server" Text="Footwear evaluation not performed for documented reasons" />
      </td>
    </tr>
    <tr runat="server" id="trNotPerformedReasonCode">
       <td>
            Reason:                   
        </td>
        <td>
           <asp:Label ID="lblNotPerformedReasonCodeText" runat="server"></asp:Label>
        </td>
    </tr>
  </table>
  <table id="tblImage" runat="server" width="100%">
    <tr>
      <td colspan="3" align="center">
        <div style="font-family:Sans-Serif; font-size:medium; margin: 5px 0px 5px 0px;" >Site Locations</div>
        <img runat="server" src="" id="imgFootLocations" alt="pain locations" />
      </td>
    </tr>
    <tr>
      <td colspan="4" align="center">
        C = Callus, U = Ulcer, R = Redness, W = Warmth, M = Maceration
        <br />
        PU = Pre-ulcerative lesion, F = Fissure, S = Swelling, D = Dryness
      </td>
    </tr>
    <tr>
    </tr>
    <tr>
      <td colspan="4">
        &nbsp;
      </td>
    </tr>
  </table>
  <br />
  <div id="divSiteLocationText" runat="server">
  </div>
  <br />
</WoundExpert:ContentGroup>
<WoundExpert:ContentGroup ID="ContentGroup3" runat="server" Title="Assessment And Footwear Items">
  <table>
    <tr>
      <td class="TwoCells">
        <table>
          <tr>
            <td>
              <b><u><asp:Label ID="lblAssessmentHeader" runat="server" Text="Assessment Items" /></u></b>
            </td>
          </tr>
          <tr>
            <td>
              <asp:Label ID="lblAssessmentText1" runat="server" Text="Loss of Protective Sensation:"
                Width="96%" />
            </td>
            <td>
              <asp:Label ID="lblLossProtectiveSensation" runat="server">
              </asp:Label>
            </td>
          </tr>
          <tr id="trLossProtectiveSensationDetails" runat="server">
            <td>
              <asp:Label ID="lblLossProtectiveSensationDetails" runat="server" />
            </td>
            <td>
            </td>
          </tr>
          <tr>
            <td>
              <asp:Label ID="lblAssessmentText2" runat="server" Text="Absent Pedal Pulses:" Width="96%" />
            </td>
            <td>
              <asp:Label ID="lblAbsentPedalPulse" runat="server">
              </asp:Label>
            </td>
          </tr>
          <tr id="trAbsentPedalPulseDetails" runat="server">
            <td>
              <asp:Label ID="lblAbsentPedalPulseDetails" runat="server" />
            </td>
            <td>
            </td>
          </tr>
          <tr id="trAbsentPosteriorTibialPulses" runat="server">
            <td>
              <asp:Label ID="lblAbsentPosteriorTibialPulsesText" runat="server" Text="Absent Posterior Tibial Pulses:" Width="96%" />
            </td>
            <td>
              <asp:Label ID="lblAbsentPosteriorTibialPulses" runat="server">
              </asp:Label>
            </td>
          </tr>
          <tr id="trAbsentPosteriorTibialPulsesDetails" runat="server">
            <td>
              <asp:Label ID="lblAbsentPosteriorTibialPulsesDetails" runat="server" />
            </td>
            <td>
            </td>
          </tr>
          <tr>
            <td>
              <asp:Label ID="lblAssessmentText3" runat="server" Text="Severe Deformity:" Width="96%" />
            </td>
            <td>
              <asp:Label ID="lblSevereDeformity" runat="server">
              </asp:Label>
            </td>
          </tr>
          <tr id="trSevereDeformityDetails" runat="server">
            <td>
              <asp:Label ID="lblSevereDeformityDetails" runat="server" />
            </td>
            <td>
            </td>
          </tr>
          <tr>
            <td>
              <asp:Label ID="lblAssessmentText4" runat="server" Text="Prior Foot Ulcer:" Width="96%" />
            </td>
            <td>
              <asp:Label ID="lblPriorFootUlcer" runat="server">
              </asp:Label>
            </td>
          </tr>
          <tr id="trPriorFootUlcerDetails" runat="server">
            <td>
              <asp:Label ID="lblPriorFootUlcerDetails" runat="server" />
            </td>
            <td>
            </td>
          </tr>
          <tr>
            <td>
              <asp:Label ID="lblAssessmentText5" runat="server" Text="Prior Amputation:" Width="96%" />
            </td>
            <td>
              <asp:Label ID="lblPriorAmputation" runat="server">
              </asp:Label>
            </td>
          </tr>
          <tr id="trPriorAmputationDetails" runat="server">
            <td>
              <asp:Label ID="lblPriorAmputationDetails" runat="server" />
            </td>
            <td>
            </td>
          </tr>
          <tr>
          </tr>
          <tr id="trFooter" runat="server" style="width: 100%; height: 20px; text-align: center;"
            valign="Bottom">
            <td colspan="2">
              &nbsp<asp:Label ID="lblCalculatedRiskLevel" runat="server" Font-Bold="true" Text="Risk Level:____" />&nbsp;&nbsp;
            </td>
          </tr>
        </table>
      </td>
      <td class="vd">
        &nbsp;
      </td>
      <td class="TwoCells" style="width: 58%">
        <table>
          <tr>
            <td>
              <b><u><asp:Label ID="lblFootAssessmentHeader" runat="server" Text="Footwear Assessment Items" /></u></b>
            </td>
          </tr>
          <tr>
            <td>
              <asp:Label ID="lblFootAssessmentText1" runat="server" Text="Does the patient wear appropriate shoes:"
                Width="96%" />
            </td>
            <td>
              <asp:Label ID="lblAppropriateShoes" runat="server">
              </asp:Label>
            </td>
          </tr>
          <tr id="trAppropriateShoesDetails" runat="server">
            <td>
              <asp:Label ID="lblAppropriateShoesDetails" runat="server" />
            </td>
            <td>
            </td>
          </tr>
          <tr>
            <td>
              <asp:Label ID="lblFootAssessmentText2" runat="server" Text="Does the patient need inserts:"
                Width="96%" />
            </td>
            <td id="tcFootAssessment2">
              <asp:Label ID="lblNeedInserts" runat="server">
              </asp:Label>
            </td>
          </tr>
          <tr id="trNeedInsertsDetails" runat="server">
            <td>
              <asp:Label ID="lblNeedInsertsDetails" runat="server" />
            </td>
            <td>
            </td>
          </tr>
          <tr>
            <td>
              <asp:Label ID="lblFootAssessmentText3" runat="server" Text="Should therapeutic footwear be prescribed:"
                Width="96%" />
            </td>
            <td>
              <asp:Label ID="lblTherapeuticFootwearPrescribed" runat="server">
              </asp:Label>
            </td>
          </tr>
          <tr id="trTherapeuticFootwearPrescribedDetails" runat="server">
            <td>
              <asp:Label ID="lblTherapeuticFootwearPrescribedDetails" runat="server" />
            </td>
            <td>
            </td>
          </tr>
          <tr id="trEductaion1" runat="server" visible="false">
            <td>
              <b><u>Eductaion Assessment Items</u></b>
            </td>
          </tr>
          <tr id="trEductaion2" runat="server" visible="false">
            <td>
              <asp:Label ID="Label1" runat="server" Text="Has the patient had prior foot care education:"
                Width="96%" />
            </td>
            <td>
              <asp:Label ID="lblPriorFootCareEducation" runat="server">
              </asp:Label>
            </td>
          </tr>
          <tr id="trEductaion3" runat="server" visible="false">
            <td>
              <asp:Label ID="Label3" runat="server" Text="Can the patient demonstrate appropriate self care:"
                Width="96%" />
            </td>
            <td id="Td1">
              <asp:Label ID="lblAppropriateSelfCare" runat="server">
              </asp:Label>
            </td>
          </tr>
        </table>
      </td>
    </tr>
  </table>
</WoundExpert:ContentGroup>
<WoundExpert:ContentGroup ID="cgManagementPlan" runat="server" Title="Neuropathy Management Plan"
  BodyCSSClass="FullPage cgBodyNoBG">
  <table width="100%" id="tblCheckList" runat="server">
    <tr>
      <td class="class1">
        <asp:Repeater ID="checkListRepeater" runat="server" OnItemDataBound="checkListRepeater_ItemDataBound">
          <HeaderTemplate>
            <table style="width: 100%;">
          </HeaderTemplate>
          <FooterTemplate>
            </table></FooterTemplate>
          <ItemTemplate>
            <tr id="trHeader" style="text-align: left;" runat="server">
              <th id="thHeader" style="width: 40%; text-align: left;">
                <b style="vertical-align: middle;">
                  <%# Eval("GroupName")%></b>
                <asp:HiddenField ID="hdnGrpName" runat="server" />
              </th>
            </tr>
            <tr id="tr1" style="text-align: left;" runat="server">
            </tr>
            <tr class="csTrItems" id="trItem" runat="server" style="text-align: left;">
              <td id="tdAnswered" style="width: 4px; text-align: left; padding-left: 20px;">
                <asp:Image runat="server" ImageUrl="../images/checkbox_checked.gif" Style="vertical-align: middle;"
                  ID="imgCheckBox" Visible="false" />
                <asp:Image runat="server" ImageUrl="../images/checkbox_unchecked.gif" Style="vertical-align: middle;"
                  ID="imgUncheckedBox" Visible="false" />
                <asp:HiddenField ID="hdnAnswered" runat="server" />
              </td>
              <td style="width: 80%; text-align: left; padding-left: 10px;">
                <%# Eval("Question")%>
              </td>
              <td id="tdTextAnswer" style="width: 5%; text-align: left;" runat="server">
                <%# Eval("Answer") %>
              </td>
            </tr>
          </ItemTemplate>
        </asp:Repeater>
      </td>
    </tr>
  </table>
</WoundExpert:ContentGroup>
<WoundExpert:ContentGroup ID="cgFootMeasurements" runat="server" Title="Foot Measurements (Standard Measuring Device)">
  <table>
    <tr>
      <td style="width:175px;">
      </td>
      <td style="width:200px; text-align:center;">
        <span style="text-decoration:underline;">Left</span>
      </td>
      <td style="width:200px; text-align:center;">
        <span style="text-decoration:underline;">Right</span>
      </td>
    </tr>
    <tr>
      <td>
        <asp:Label ID="lblHeelToToeLengthText" runat="server" Text="(Heel-to-Toe) Length" />
      </td>
      <td style="text-align:center;">
        <asp:Label ID="lblLeftHeelToToeLength" runat="server" />
      </td>
      <td style="text-align:center;">
        <asp:Label ID="lblRightHeelToToeLength" runat="server" />
      </td>
    </tr>
    <tr>
      <td>
        <asp:Label ID="lblWidthText" runat="server" Text="Width" />
      </td>
      <td style="text-align:center;">
        <asp:Label ID="lblLeftWidth" runat="server" />
      </td>
      <td style="text-align:center;">
        <asp:Label ID="lblRightWidth" runat="server" />
      </td>
    </tr>
    <tr>
      <td>
        <asp:Label ID="lblHeelToBallArchLengthText" runat="server" Text="(Heel-to-Ball) Arch Length" />
      </td>
      <td style="text-align:center;">
        <asp:Label ID="lblLeftHeelToBallArchLength" runat="server" />
      </td>
      <td style="text-align:center;">
        <asp:Label ID="lblRightHeelToBallArchLength" runat="server" />
      </td>
    </tr>
    <tr>
      <td>
        <asp:Label ID="lblRecommendedShoeSizeText" runat="server" Text="Recommended Shoe Size" />
      </td>
      <td style="text-align:center;">
        <asp:Label ID="lblRecommendedShoeSize" runat="server" />
      </td>
    </tr>
  </table>
</WoundExpert:ContentGroup>
