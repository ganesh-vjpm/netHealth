<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_Console_WoundMeasurements" ClientIDMode="Predictable" Codebehind="WoundMeasurements.ascx.cs" %>

<table  class="grid black margins oneuiWoundAssessments">
  <tr class="gridHeader gridRow">
    <td class="gridCell">
      Wound
    </td>
    <td class="gridCell" runat="server" id="tdPhotoUploadHeader" visible="false">
      Measurement Photo
    </td>
    <td class="gridCell">
      Length <asp:Label ID="lblLengthUnit" runat="server"></asp:Label>
    </td>
    <td class="gridCell">
      Width <asp:Label ID="lblWidthUnit" runat="server"></asp:Label>
    </td>
    <td class="gridCell">
      Depth <asp:Label ID="lblDepthUnit" runat="server"></asp:Label>
    </td>
    <td class="gridCell">
      Area <asp:Label ID="lblAreaUnit" runat="server"></asp:Label>
    </td>
    <asp:TableCell runat="server" CssClass="gridCell" ID="tdTAMeasuredAreaHeader" Visible="false">
        Tissue Analytics Area <asp:Label ID="lblTAMeasuredAreaUnit" runat="server"></asp:Label>
    </asp:TableCell>
    <td class="gridCell">
      Volume <asp:Label ID="lblVolumeUnit" runat="server"></asp:Label> 
    </td>
  </tr>
  <asp:ListView ID="lvMeasurements" runat="server" OnItemDataBound="lvMeasurements_DataBind" ClientIDRowSuffix="WoundID">
    <ItemTemplate>
      <tr class="<%# Container.DisplayIndex % 2 == 0 ? "even" : "odd" %> gridRow woundMeasurements">
          <td class="gridCell">
              <a id="lnkUnlockDocument" runat="server" visible="false">
                  <img id="imgLockedDoc" runat="server" src="~/images/icn_lock.gif" style="vertical-align: bottom;" /></a>
              <asp:Label ID="lblWound" runat="server"></asp:Label>
             
              <asp:Label ID="lblWoundPrevAssessmentDate" runat="server" CssClass="p" Visible="false"></asp:Label>
              <asp:HiddenField ID="hdnWoundDocumentID" runat="server" />
              <asp:HiddenField ID="hdnWoundAssessmentDocumentID" runat="server" />
          </td>
        <td class="gridCellNoWrap">
          <WoundExpert:TextBox CssClass="measurement TrueSeeLength" ID="txtLength" runat="server" Width="50px" data-MeasurementType="Length" MaxLength="5"></WoundExpert:TextBox>
          <asp:Label ID="lblPrevLength" runat="server" CssClass="p"  Visible="false"></asp:Label>
          <asp:CompareValidator ID="valLength" runat="server" CssClass="CallOut" Display="dynamic"
            ControlToValidate="txtLength" Type="Double" Operator="DataTypeCheck" Text="*<br />Decimal Numbers Only"
            ErrorMessage="Wound Measurements - Length must be a decimal or whole number between 1.0 and 999.9 with no letters or other special characters."></asp:CompareValidator>
        </td>
        <td class="gridCellNoWrap">
          <WoundExpert:TextBox CssClass="measurement TrueSeeWidth" ID="txtWidth" runat="server" Width="50px" data-MeasurementType="Width" MaxLength="5"></WoundExpert:TextBox>
           <asp:Label ID="lblPrevWidth" runat="server" CssClass="p"  Visible="false"></asp:Label>
          <asp:CompareValidator ID="valWidth" runat="server" CssClass="CallOut" Display="dynamic"
            ControlToValidate="txtWidth" Type="Double" Operator="DataTypeCheck" Text="*<br />Decimal Numbers Only"
            ErrorMessage="Wound Measurements - Width must be a decimal or whole number between 1.0 and 999.9 with no letters or other special characters."></asp:CompareValidator>
        </td>
        <td class="gridCellNoWrap">
          <WoundExpert:TextBox CssClass="measurement TrueSeeDepth" ID="txtDepth" runat="server" Width="50px" data-MeasurementType="Depth" MaxLength="5"></WoundExpert:TextBox>
           <asp:Label ID="lblPrevDepth" runat="server" CssClass="p" Visible="false"></asp:Label>
          <asp:Label ID="lblNoMeasurableDepth" runat="server" AssociatedControlID="chkNoMeasurableDepth" Text="No Depth:"></asp:Label>
          <WoundExpert:CheckBox CssClass="noDepth" ID="chkNoMeasurableDepth" runat="server" />
          <asp:CompareValidator ID="valDepth" runat="server" CssClass="CallOut" Display="dynamic"
            ControlToValidate="txtDepth" Type="Double" Operator="DataTypeCheck" Text="*<br />Decimal Numbers Only"
            ErrorMessage="Wound Measurements - Depth must be a decimal or whole number between 1.0 and 999.9 with no letters or other special characters."></asp:CompareValidator>
        </td>
        <td class="gridCellNoWrap">
          <input ID="hdnArea" type="hidden" runat="server" CssClass="measurement" data-MeasurementType="Area"/>
          <WoundExpert:TextBox CssClass="measurement" ID="txtArea" runat="server" Width="50px" data-MeasurementType="Area" MaxLength="10"></WoundExpert:TextBox>
           <asp:Label ID="lblPrevArea" runat="server" CssClass="p" Visible="false"></asp:Label>
          <asp:CompareValidator ID="valArea" runat="server" CssClass="CallOut" Display="dynamic"
            ControlToValidate="txtArea" Type="Double" Operator="DataTypeCheck" Text="*<br />Decimal Numbers Only"
            ErrorMessage="Wound Measurements - Area must be a decimal or whole number between 1.0 and 999.9 with no letters or other special characters."></asp:CompareValidator>
        </td>
        <td class="gridCellNoWrap">
          <input ID="hdnTAMeasuredArea" type="hidden" runat="server" CssClass="measurement" data-MeasurementType="Area"/>
          <WoundExpert:TextBox CssClass="measurement" ID="txtTAMeasuredArea" runat="server" Width="50px" data-MeasurementType="Area" MaxLength="10" Enabled="false"></WoundExpert:TextBox>
           <asp:Label ID="lblPrevAreaTA" runat="server" CssClass="p" Visible="false"></asp:Label>
        </td>
        <td class="gridCellNoWrap">
          <input ID="hdnVolume" type="hidden" runat="server" CssClass="measurement" data-MeasurementType="Volume"/>
          <WoundExpert:TextBox CssClass="measurement" ID="txtVolume" runat="server" Width="50px" data-MeasurementType="Volume" MaxLength="10"></WoundExpert:TextBox>
           <asp:Label ID="lblPrevVolume" runat="server" CssClass="p" Visible="false"></asp:Label>
          <asp:CompareValidator ID="valVolume" runat="server" CssClass="CallOut" Display="dynamic"
            ControlToValidate="txtVolume" Type="Double" Operator="DataTypeCheck" Text="*<br />Decimal Numbers Only"
            ErrorMessage="Wound Measurements - Volume must be a decimal or whole number between 1.0 and 999.9 with no letters or other special characters."></asp:CompareValidator>
        </td>
      </tr>
    </ItemTemplate>
  </asp:ListView>
</table>

<div id="signedAssessmentsMessage" runat="server" class="CallOut" style="text-align:center" visible="false">
Some Wound Assessment forms have been signed.  To edit those measurements, click the tab for the wound that needs to be edited.
<br /><br />
</div>

