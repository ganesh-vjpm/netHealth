<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_WebUserControl" Codebehind="DebridementDocumentViewer.ascx.cs" %>
<%@ Register Src="~/DocumentLibrary/PhotoViewer.ascx" TagPrefix="WoundExpert" TagName="PhotoViewer" %>
<table style="width: 100%;" class="vtAllTD">
  <tr>
    <td>
      Debridement Performed for Assessment:
    </td>
    <td>
      <asp:Label ID="lblPerformedOnWound" runat="server" />
    </td>
  </tr>
  <tr id="trPerformedBy" runat="server">
    <td>
      Performed By:
    </td>
    <td>
      <asp:Label ID="lblPerformedBy" runat="server" />
    </td>
  </tr>
   
  <tr id="divDebridement" runat="server">
    <td style="width: 280px;">
      Debridement:
    </td>
    <td>
      <asp:Label ID="lblDebridement" runat="server" />
    </td>
  </tr>
  <tr id="divBurnDebridement" runat="server" visible="false">
      <td style="width: 280px;">Burn Size:
      </td>
      <td>
          <asp:Label ID="lblBurnDebridementDescription" runat="server" />
      </td>
  </tr>
  <tr id="divDescription" runat="server" class="DebridementSub">
    <td class="subItem">
      Debridement Description:
    </td>
    <td>
      <asp:Label ID="lblDescription" runat="server" />
    </td>
  </tr>
  <tr>
  <td colspan="2">
    <WoundExpert:PhotoViewer runat="server" ID="DebridementPhotoViewer" />
  </td>
  </tr>
  <tr id="divTimeOutTaken" runat="server" class="DebridementSub">
    <td class="subItem">
      Time-Out Taken:
    </td>
    <td>
      <asp:Label ID="lblTimeOutTaken" runat="server" />
    </td>
  </tr>
  <tr id="divPainControl" runat="server" class="DebridementSub">
    <td class="subItem">
      Pain Control:
    </td>
    <td>
      <asp:Label ID="lblPainControl" runat="server" />
    </td>
  </tr>
   <tr id="divDebLevel" runat="server" class="DebridementSub">
    <td class="subItem">
      Level:
    </td>
    <td>
      <asp:Label ID="lblDebLevel" runat="server" />
    </td>
  </tr>
  </table>
  <WoundExpert:ContentGroup ID="cgWoundExpertPostDebridementMeasurements" runat="server" Title="Post Debridement Measurements" BodyCSSClass="FullPage cgBodyNoBG" Collapsible="false">
  <table style="width: 100%;">
    <tr>
      <td class="TwoCells">
        <table style="width: 100%;" class="vtAllTD">
          <tr id="trWoundExpertPostLength" runat="server">
            <td style="width: 260px;">
              Length:
              <% Response.Write(LengthUnit); %>
            </td>
            <td style="text-align:right;">
              <asp:Label ID="txtWoundExpertLength" runat="server"></asp:Label>
            </td>
          </tr>
          <tr id="trWoundExpertPostWidth" runat="server">
            <td>
              Width:
              <% Response.Write(LengthUnit); %>
            </td>
            <td style="text-align:right;">
              <asp:Label ID="txtWoundExpertWidth" runat="server"></asp:Label>
            </td>
          </tr>
          <tr id="trWoundExpertPostDepth" runat="server">
            <td>
              Depth:
              <% Response.Write(LengthUnit); %>
            </td>
            <td style="text-align:right;">
              <asp:Label ID="txtWoundExpertDepth" runat="server"></asp:Label>
            </td>
          </tr>
          <tr id="trWoundExpertPostDebridementStage" runat="server">
            <td style="width: 125px;">
              Stage:
            </td>
            <td style="text-align:right;">
              <asp:Label ID="ddlWoundExpertStage" runat="server" />
            </td>
          </tr>
        </table>
      </td>
      <td class="vd">
        &nbsp;
      </td>
      <td class="TwoCells">
        <table style="width: 100%;">
          <tr id="trWoundExpertPostArea" runat="server">
            <td>
              Area:
              <% Response.Write(AreaUnit); %>
            </td>
            <td>
              <asp:Label ID="txtWoundExpertPostArea" runat="server"></asp:Label>
            </td>
          </tr>
            <tr id="trWoundExpertPostAreaTA" runat="server">
            <td>
              <asp:Label runat="server" id="lblWoundExpertPostAreaTA"></asp:Label>
            </td>
            <td>
              <asp:Label ID="txtWoundExpertPostAreaTA" runat="server"></asp:Label>
            </td>
          </tr>
           <tr id="trWoundExpertPostPercentage" runat="server">
            <td>Percent Debrided:</td>
            <td><asp:Label ID="txtWoundExpertPercentageDebrided" runat="server"></asp:Label></td>
          </tr>
           <tr id="trWoundExpertTotalAreaDebrided" runat="server">
            <td>
              Total Area Debrided: (sq cm)
            </td>
            <td>
              <asp:Label ID="txtWoundExpertTotalAreaDebrided" runat="server"></asp:Label>
            </td>
          </tr>
          <tr id="trWoundExpertPostVolume" runat="server">
            <td>
              Volume:
              <% Response.Write(VolumeUnit); %>
            </td>
            <td>
              <asp:Label ID="txtWoundExpertVolume" runat="server"></asp:Label>
            </td>
          </tr>
        </table>
      </td>
    </tr>
  </table>
</WoundExpert:ContentGroup>
  <table style="width: 100%;" class="vtAllTD">
  <tr id="divArea" runat="server" class="DebridementSub">
    <td class="subItem">
      Area (sq cm):
    </td>
    <td>
      <asp:Label ID="lblArea" runat="server" />
    </td>
  </tr>
  <tr id="divMedicalNecessity" runat="server" class="DebridementSub">
	<td class="subItem">
		Medical Necessity: The ulcer base is:
	</td>
	<td>
		<asp:Label ID="lblMedicalNecessityList" runat="server" />
	</td>
  </tr>
  <tr id="divTissueDebrided" runat="server" class="DebridementSub">
    <td>
      <div class="subItem">
        Tissue and other material debrided:
      </div>
    </td>
    <td>
      <asp:Label ID="lblTissueDebridedList" runat="server" />
    </td>
  </tr>
  <tr id="divTissueDebridedDevitalized" runat="server" class="DebridementSub">
    <td>
      <div class="subItem">
        Devitalized Tissue Debrided:
      </div>
    </td>
    <td>
      <asp:Label ID="lblTissueDebridedDevitalizedList" runat="server" />
    </td>
  </tr>
  <tr id="divDebridementInstrument" runat="server" class="DebridementSub">
    <td class="subItem">
      Instrument:
    </td>
    <td>
      <asp:Label ID="lblInstrument" runat="server" />
    </td>
  </tr>
  <tr id="divBleeding" runat="server" class="DebridementSub">
    <td class="subItem">
      Bleeding:
    </td>
    <td>
      <asp:Label ID="lblBleeding" runat="server" />
    </td>
  </tr>
  <tr id="divHemostasisAchieved" runat="server" class="DebridementSub">
    <td class="subItem">
      Hemostasis Achieved:
    </td>
    <td>
      <asp:Label ID="lblHemostasisAchieved" runat="server" />
    </td>
  </tr>
  <tr id="divProcPain" runat="server" class="DebridementSub">
    <td class="subItem">
      Procedural Pain:
    </td>
    <td>
      <asp:Label ID="lblProceduralPain" runat="server" />
    </td>
  </tr>
  <tr id="divPostProcPain" runat="server" class="DebridementSub">
    <td class="subItem">
      Post Procedural Pain:
    </td>
    <td>
      <asp:Label ID="lblPostProceduralPain" runat="server" />
    </td>
  </tr>
  <tr id="divTreatmentResponse" runat="server" class="DebridementSub">
    <td class="subItem">
      Response to Treatment:
    </td>
    <td>
      <asp:Label ID="lblTreatmentResponse" runat="server" />
    </td>
  </tr>
  <tr id="divTreatmentResponseReason" runat="server" class="DebridementSub">
    <td class="subItem vt">
      Comments:
    </td>
    <td>
      <asp:Label ID="lblNegativeTreatmentResponseReason" runat="server" />
    </td>
  </tr>
</table>
<WoundExpert:ContentGroup ID="cgPostDebridementMeasurements" runat="server" Title="Post Debridement Measurements" BodyCSSClass="FullPage cgBodyNoBG" Collapsible="false">
  <table style="width: 100%;">
    <tr>
      <td class="TwoCells">
        <table style="width: 100%;" class="vtAllTD">
          <tr id="trPostLength" runat="server">
            <td style="width: 280px;">
              Length:
              <% Response.Write(LengthUnit); %>
            </td>
            <td>
              <asp:Label ID="txtLength" runat="server"></asp:Label>
            </td>
          </tr>
          <tr id="trPostWidth" runat="server">
            <td>
              Width:
              <% Response.Write(LengthUnit); %>
            </td>
            <td>
              <asp:Label ID="txtWidth" runat="server"></asp:Label>
            </td>
          </tr>
          <tr id="trPostDepth" runat="server">
            <td>
              Depth:
              <% Response.Write(LengthUnit); %>
            </td>
            <td>
              <asp:Label ID="txtDepth" runat="server"></asp:Label>
            </td>
          </tr>
          <tr id="trPostPercentage" runat="server">
            <td>Percentage Debrided:</td>
            <td><asp:Label ID="txtPercentageDebrided" runat="server"></asp:Label></td>
          </tr>
          <tr id="trPostArea" runat="server">
            <td>
              Area:
              <% Response.Write(AreaUnit); %>
            </td>
            <td>
              <asp:Label ID="txtPostArea" runat="server"></asp:Label>
            </td>
          </tr>
          <tr id="trPostVolume" runat="server">
            <td>
              Volume:
              <% Response.Write(VolumeUnit); %>
            </td>
            <td>
              <asp:Label ID="txtVolume" runat="server"></asp:Label>
            </td>
          </tr>
        </table>
      </td>
      <td class="vd">
        &nbsp;
      </td>
      <td class="TwoCells">
        <table style="width: 100%;">
          <tr id="trPostDebridementStage" runat="server">
            <td style="width: 125px;">
              Stage:
            </td>
            <td>
              <asp:Label ID="ddlStage" runat="server" />
            </td>
          </tr>
        </table>
      </td>
    </tr>
  </table>
</WoundExpert:ContentGroup>
