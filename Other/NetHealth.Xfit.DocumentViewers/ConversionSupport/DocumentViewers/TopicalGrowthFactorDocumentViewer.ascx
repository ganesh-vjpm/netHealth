<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_TopicalGrowthFactorDocumentViewer" Codebehind="TopicalGrowthFactorDocumentViewer.ascx.cs" %>
<table style="width: 100%;" class="vtAllTD">
  <tr>
    <td style="width: 330px;">
      Topical Growth Factor Applied for Wound Assessment:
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
  <tr>
    <td>
      <asp:Label ID="lblTopicalGrowthFactorType" runat="server" Text="Topical Growth Factor:"
        AssociatedControlID="ddlTopicalGrowthFactorType" />
    </td>
    <td>
      <asp:Label ID="ddlTopicalGrowthFactorType" runat="server" />
    </td>
  </tr>
  <tr id="trApplicationStartDate" runat="server">
    <td class="subItem">
      Application Start Date:
    </td>
    <td>
      <asp:Label ID="lblApplicationStartDate" runat="server" />
    </td>
  </tr>
  <tr id="trApplicationEndDate" runat="server">
    <td class="subItem">
      Application End Date:
    </td>
    <td>
      <asp:Label ID="lblApplicationEndDate" runat="server" />
    </td>
  </tr>
  <tr id="trApplicationNumber" runat="server">
    <td class="subItem">
      Application Number:
    </td>
    <td>
      <asp:Label ID="txtApplicationNumber" runat="server" />
    </td>
  </tr>
  <tr id="trTimeOutTaken" runat="server" class="TopicalGrowthFactorSub">
        <td class="subItem">        
        Time-Out Taken:
    </td>
    <td>
      <asp:Label DataTextField="Description" DataValueField="Value" ID="ddlTimeOutTaken"
        runat="server">
      </asp:Label>
    </td>
  </tr>
  <tr id="trTotalVolumeApplied" runat="server">
    <td class="subItem">
      Total Volume Applied:
    </td>
    <td>
      <asp:Label ID="txtTotalVolumeApplied" runat="server" />
      <span class="p">cc</span>
    </td>
  </tr>
  <tr id="trBleeding" runat="server" class="TopicalGrowthFactorSub">
    <td class="subItem">
      Bleeding:
    </td>
    <td>
      <asp:Label DataTextField="Description" DataValueField="Value" ID="ddlBleeding" runat="server">
      </asp:Label>
    </td>
  </tr>
  <tr id="trHemostasisAchieved" runat="server" class="TopicalGrowthFactorSub">
    <td class="subItem">
      Hemostasis Achieved:
    </td>
    <td>
      <asp:Label DataTextField="Description" DataValueField="Value" ID="ddlHemostasisAchieved"
        runat="server">
      </asp:Label>
    </td>
  </tr>
  <tr id="trProcPain" runat="server" class="TopicalGrowthFactorSub">
    <td class="subItem">
      Procedural Pain:
    </td>
    <td>
      <asp:Label DataTextField="Description" DataValueField="Value" ID="ddlProceduralPain"
        runat="server" />
    </td>
  </tr>
  <tr id="trPostProcPain" runat="server" class="TopicalGrowthFactorSub">
    <td class="subItem">
      Post Procedural Pain:
    </td>
    <td>
      <asp:Label DataTextField="Description" DataValueField="Value" ID="ddlPostProceduralPain"
        runat="server" />
    </td>
  </tr>
  <tr id="trTreatmentResponse" runat="server" class="TopicalGrowthFactorSub">
    <td class="subItem">
      Response to Treatment:
    </td>
    <td>
      <asp:Label DataTextField="Description" DataValueField="Value" ID="ddlTreatmentResponse"
        runat="server" />
    </td>
  </tr>
  <tr id="trTreatmentResponseReason" runat="server" class="TopicalGrowthFactorSub">
    <td class="subItem vt">
      <div class="subItem">
        Comments:
      </div>
    </td>
    <td>
      <asp:Label ID="txtNegativeTreatmentResponseReason" runat="server" />
    </td>
  </tr>
</table>