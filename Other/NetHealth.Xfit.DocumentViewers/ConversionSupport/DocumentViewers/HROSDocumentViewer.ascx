<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_HROSDocumentViewer" Codebehind="HROSDocumentViewer.ascx.cs" %>
<%@ Register Src="../UserControls/Allergies.ascx" TagName="Allergies" TagPrefix="WoundExpert" %>
<%@ Register Src="~/UserControls/MedicationsViewer.ascx" TagName="Medications" TagPrefix="WoundExpert" %>

<asp:Label ID="lblUnableToProvideHistory" runat="server" Text="<br />Patient / Caregiver unable to provide history." />
<WoundExpert:ContentGroup ID="cgChiefComplaint" runat="server" Title="Chief Complaint" BodyCSSClass="cgBodyNoBGNoPad">
  <asp:Label ID="lblChiefComplaint" runat="Server" />
</WoundExpert:ContentGroup>
<WoundExpert:ContentGroup ID="cgHistoryOfPresentIllness" runat="server" Title="History of Present Illness" BodyCSSClass="cgBodyNoBGNoPad">
  <asp:Repeater runat="server" ID="rptHPIElements">
    <ItemTemplate>
      <b>
        <%# Eval("Label") %></b>:
      <%# Eval("Element")%>
      <br />
    </ItemTemplate>
  </asp:Repeater>
  <br />
  <asp:Repeater runat="server" ID="rptHPIConditions" Visible='false'>
    <HeaderTemplate>
      <strong>Chronic/Inactive Conditions</strong><br />
    </HeaderTemplate>
    <ItemTemplate>
      <b>Condition
        <%# Eval("SortOrder") %></b>:
      <%# Eval("Condition")%>
      <br />
    </ItemTemplate>
  </asp:Repeater>
  <asp:Label ID="lblHistoryOfPresentIllness" runat="server" />
</WoundExpert:ContentGroup>
<WoundExpert:Allergies ID="ucAllergies" runat="server" Mode="Details" />
<div id="divUnableToDiscuss" runat="server" visible="false">
    <asp:Label ID="lblUnableToDiscussPlan" ClientIDMode="Static" runat="server" Text="Unable to discuss Advanced Care Plan:"/>
    <asp:Label ID="lblUnableToDiscussPlanAnswer" ClientIDMode="Static" runat="server"/>
    <br />
 </div>
<div id="divPlanDiscussed" runat="server" visible="false">
    <asp:Label ID="lblDiscussPlan" runat="server" Text="Advanced Care Plan was discussed with the patient and/or surrogate decision maker:"/>
    <asp:Label ID="lblDiscussPlanAnswer" runat="server"/>
    <br />
</div>
<WoundExpert:ContentGroup ID="cgPastFamilyHistory" runat="server" Title="Family and Social History" BodyCSSClass="cgBodyNoBGNoPad">
  <table id="tblPastFamilyHistory" runat="server" width="100%">
    <tr>
      <td id="tdMainPastFamilyHistory" runat="server" />
    </tr>
  </table>
</WoundExpert:ContentGroup>
<div id="cgROS" runat="server" />
<WoundExpert:ContentGroup ID="cgOldPastMedicalSurgicalHistory" runat="Server" Title="Past Medical/Surgical History" BodyCSSClass="cgBodyNoBGNoPad">
  <asp:Label ID="lblOldPastMedicalSurgicalHistory" runat="server" EnableViewState="false" />
</WoundExpert:ContentGroup>
<WoundExpert:ContentGroup ID="cgOldMedications" runat="server" Title="Medications" BodyCSSClass="cgBodyNoBGNoPad">
  <asp:Label ID="lblOldMedications" runat="server" EnableViewState="False" />
</WoundExpert:ContentGroup>
<WoundExpert:ContentGroup ID="cgMedications" runat="server" Title="Patient Medications" BodyCSSClass="cgBodyNoBGNoPad">
</WoundExpert:ContentGroup>
<%--<WoundExpert:ContentGroup ID="cgMedications" runat="server" Title="Medications" BodyCSSClass="cgBodyNoBGNoPad">
 <table id="tblPatientMedications" runat="server">
 </table>
</WoundExpert:ContentGroup>--%>
