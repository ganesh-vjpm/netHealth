<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_FallRiskAssessmentDocumentViewer" Codebehind="FallRiskAssessmentDocumentViewer.ascx.cs" %>

<table id="tblMedicalReasons" runat="server">
    <tr>
        <td style="text-align: left">
            <asp:Label runat="server" ID="lblUnableToAssess"><strong>Unable to perform assessment</strong></asp:Label>
        </td>
    </tr>
    <tr>
        <td>
            <strong>Medical Reason(s) for not completing risk assessments</strong>
        </td>
    </tr>
    <tr id="trBedRidden">
        <td style="padding-left: 10px">
            Bed Ridden
        </td>
    </tr>
    <tr id="trConfinedToAChairOrWheelChair">
        <td style="padding-left: 10px">
            Confined to a chair or wheelchair
        </td>
    </tr>
    <tr id="trDependentOnHelperPushing">
        <td style="padding-left: 10px">
           Dependent on helper pushing wheelchair
        </td>
    </tr>
    <tr id="trImmobile">
        <td style="padding-left: 10px">
            Immobile
        </td>
    </tr>
    <tr id="trIndependentOrMinimalHelp">
        <td style="padding-left: 10px">
            Independent or minimal help in wheelchair
        </td>
    </tr>
    <tr id="trPatientNotAmbulatory">
        <td style="padding-left: 10px">
            Patient is not ambulatory
        </td>
    </tr>
    <tr id="trOtherUnable">
        <td style="padding-left: 10px">
            Other: <asp:Label runat="server" ID="lblOtherMedicalReasonsText"></asp:Label>
        </td>
    </tr>
</table>
<table id="tblHistoryOfFalls" runat="server">
    <tr>
        <td style="text-align: left;"><strong>History of Falls</strong></td>
    </tr>
    <tr id="trHistoryOfFallsYes">
        <td>
           In the past year the patient has experienced two (2) or more falls, or a fall with an injury.
        </td>
    </tr>
    <tr id="trHistoryOfFallsNo">
        <td>
            In the past year the patient has not experienced two (2) or more falls, or a fall with an injury.
        </td>
    </tr>
</table>
<table id="tblHistoryOfFallsContributingFactors" runat="server">
    <tr id="trContributingFactors">
        <td>
            <strong>Contributing Factors</strong>
        </td>
    </tr>
    <tr id="trFear">
        <td style="padding-left: 10px">
            Fear
        </td>
    </tr>
    <tr id="trHomeFallHazards">
        <td style="padding-left: 10px">
            Home fall hazards
        </td>
    </tr>
    <tr id="trMedications">
        <td style="padding-left: 10px">
            Medications
        </td>
    </tr>
    <tr id="trMusculoskeletalOrBalanceDeficits">
        <td style="padding-left: 10px">
            Musculoskeletal or balance deficits
        </td>
    </tr>
    <tr id="trPosturalBloodPressure">
        <td style="padding-left: 10px">
            Postural blood pressure
        </td>
    </tr>
    <tr id="trVision">
        <td style="padding-left: 10px">
            Vision
        </td>
    </tr>
    <tr id="trOtherHistory">
        <td style="padding-left: 10px">
            Other: <asp:Label runat="server" ID="lblOtherContributingFactorsText"></asp:Label>
        </td>
    </tr>
</table>
<table id="tblFallsPoc" runat="server">
    <tr>
        <td><strong>Falls Plan of Care</strong></td>
    </tr>
    <tr id="trFallsPocGoals" runat="server">
        <td>
            <asp:Label runat="server" ID="lblFallsPocGoals"></asp:Label></td>
    </tr>
    <tr id="trFallsPocDescription" runat="server">
        <td>
            <asp:Label runat="server" ID="lblFallsPocDescription"></asp:Label></td>
    </tr>
    <tr id="trFallsPocReason" runat="server">
        <td>
            <asp:Label runat="server" ID="lblFallsPocReason"></asp:Label></td>
    </tr>
</table>
<table id="tblFallsPocComments" runat="server">
    <tr>
        <td style="text-align: left"><strong>Falls Plan of Care Comments</strong></td>
    </tr>
    <tr>
        <td>
            <asp:Label runat="server" ID="lblFallsPocComments"></asp:Label></td>
    </tr>
</table>
