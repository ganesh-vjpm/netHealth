<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_PhysicianOrdersDocumentViewer" Codebehind="PhysicianOrdersDocumentViewer.ascx.cs" %>
<%@ Register Src="~/UserControls/MedicationsViewer.ascx" TagName="MedicationsViewer" TagPrefix="WoundExpert" %>
<div id="divDocPropViewer" runat="server">
</div>
<h3 id="headerFromDashboardWarning" runat="server" style="color:Red" visible="false">This document was entered from the patient's dashboard</h3>
<table id="tblVerbalOrders" style="width: 100%;">
  <tr>
    <td id="tdVerbalOrders" runat="server" style="width: 190px;"><span class="vc">Verbal / Phone Orders:</span>
      <asp:Label ID="chkVerbalOrders" runat="server" CssClass="vc" />
    </td>
    <td id="tdVerbalOrdersClinician" runat="server" visible="false"><span class="vc"><asp:Label ID="lblClinicianDescription" runat="server">Clinician:</asp:Label></span>
      <asp:Label ID="ddlVerbalOrdersClinician" runat="server" CssClass="vc" />
    </td>
    <td id="tdVerbalOrdersReadBack" runat="server" visible="false"><span class="vc">Read Back and Verified:</span>
      <asp:Label ID="chkVerbalOrdersReadBack" runat="server" CssClass="vc" />
    </td>
  </tr>
</table>
<WoundExpert:ContentGroup ID="cgGoals" runat="server" Title="Goals">
  <asp:Label ID="lblGoals" runat="server" />
</WoundExpert:ContentGroup>
<WoundExpert:ContentGroup ID="cgWoundOrders" runat="server" Title="Wound Orders">
    <div style="padding-left: 20px;">
        <asp:Repeater ID="rptWoundOrdersWounds" runat="server" OnItemDataBound="rptWoundOrdersWounds_ItemDataBound">
            <ItemTemplate>
                <WoundExpert:ContentGroup ID="cgWound" runat="server" BodyCSSClass="cgBodyNoBG">
                    <span style="text-decoration:underline" id= "spnWoundProducts" runat="server" visible="false">Products</span>
                    <div style="padding-left: 20px;">
                        <asp:Repeater ID="rptFormularyProducts" runat="server" OnItemDataBound="rptFormularyProducts_ItemDataBound">
                            <ItemTemplate>
                                <table>
                                <tr><td><asp:Label ID="lblFormularyProduct" runat="server" Font-Bold="true"/></td></tr>
                                <tr ID="trUsedDuringTreatment" runat="server" Visible="false"><td>&nbsp;&nbsp;&nbsp;<asp:Label ID="lblUsedDuringTreatment" runat="server"/></td></tr>
                                <tr ID="trFrequencyAndDuration" runat="server" Visible="false"><td>&nbsp;&nbsp;&nbsp;<asp:Label ID="lblFrequencyAndDuration" runat="server"/></td></tr>
                                <tr ID="trPrescription" runat="server" Visible="false"><td>&nbsp;&nbsp;&nbsp;<asp:Label ID="lblPrescription" runat="server"/></td></tr>
                                <tr ID="trAllowSubstitute" runat="server" Visible="false"><td>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:Label ID="lblAllowSubstitute" runat="server"/></td></tr>
                                <tr ID="trProductICDCodes" runat="server" Visible="false"><td>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:Label ID="lblProductICDCodes" runat="server"/></td></tr>
                                <tr ID="trProductWPS" runat="server" Visible="false"><td>&nbsp;&nbsp;&nbsp;<asp:Label ID="lblProductWPS" runat="server"/></td></tr>
                                <tr ID="trNotesText" runat="server" Visible="false"><td>&nbsp;&nbsp;&nbsp;<asp:Label ID="lblNotesText" runat="server"/></td></tr>
                                </table>
                            </ItemTemplate> 
                        </asp:Repeater>
                    </div>
                    <span style="text-decoration:underline" id= "spnWoundOtherOrders" runat="server" visible="false">Other Orders</span>
                    <div style="padding-left: 20px;">
                        <asp:Repeater ID="rptWoundOrderWoundCategories" runat="server" OnItemDataBound="rptWoundOrderWoundCategories_ItemDataBound">
                            <ItemTemplate>
                                <asp:Label ID="lblWoundCategory" runat="server" />
                                <asp:Repeater ID="rptWoundOrderWoundCategoryOrders" runat="server" OnItemDataBound="rptWoundOrderWoundCategoryOrders_ItemDataBound">
                                    <HeaderTemplate>
                                        <ul>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <li style="list-style-type: square;">
                                            <asp:Label ID="lblWoundOrder" runat="server" />
                                            <asp:Label ID="lblWoundOrderText" runat="server" />
                                            <asp:Label ID="lblWoundOrderDME" runat="server"></asp:Label>
                                        </li>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        </ul>
                                    </FooterTemplate>
                                </asp:Repeater>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>
                </WoundExpert:ContentGroup>
            </ItemTemplate>
        </asp:Repeater>
    </div>
</WoundExpert:ContentGroup>
<WoundExpert:ContentGroup ID="cgAdditionalOrders" runat="server" Title="Additional Orders">
    <span style="text-decoration:underline" id= "spnProductsOtherOrders" runat="server" visible="false">Products</span>
    <div style="padding-left: 20px;">
        <asp:Repeater ID="rptOtherFormularyProducts" runat="server" OnItemDataBound="rptOtherFormularyProducts_ItemDataBound">
            <ItemTemplate>
                <table>
                    <tr><td><asp:Label ID="lblFormularyProduct" runat="server" Font-Bold="true"/></td></tr>
                    <tr ID="trUsedDuringTreatment" runat="server" Visible="false"><td>&nbsp;&nbsp;&nbsp;<asp:Label ID="lblUsedDuringTreatment" runat="server"/></td></tr>
                    <tr ID="trFrequencyAndDuration" runat="server" Visible="false"><td>&nbsp;&nbsp;&nbsp;<asp:Label ID="lblFrequencyAndDuration" runat="server"/></td></tr>
                    <tr ID="trPrescription" runat="server" Visible="false"><td>&nbsp;&nbsp;&nbsp;<asp:Label ID="lblPrescription" runat="server"/></td></tr>
                    <tr ID="trAllowSubstitute" runat="server" Visible="false"><td>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:Label ID="lblAllowSubstitute" runat="server"/></td></tr>
                    <tr ID="trProductICDCodes" runat="server" Visible="false"><td>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:Label ID="lblProductICDCodes" runat="server"/></td></tr>
                    <tr ID="trProductWPS" runat="server" Visible="false"><td>&nbsp;&nbsp;&nbsp;<asp:Label ID="lblProductWPS" runat="server"/></td></tr>
                    <tr ID="trNotesText" runat="server" Visible="false"><td>&nbsp;&nbsp;&nbsp;<asp:Label ID="lblNotesText" runat="server"/></td></tr>
                </table>
            </ItemTemplate> 
        </asp:Repeater>
    </div>
    <span style="text-decoration:underline" id= "spnOtherOrders" runat="server" visible="false">Other Orders</span>
    <div style="padding-left: 20px;">
        <asp:Repeater ID="rptAdditionalOrderWoundCategories" runat="server" OnItemDataBound="rptAdditionalOrderCategories_ItemDataBound">
            <ItemTemplate>
                <asp:Label ID="lblCategory" runat="server" />
                <asp:Repeater ID="rptAdditionalOrderCategoryOrders" runat="server" OnItemDataBound="rptAdditionalOrderCategoryOrders_ItemDataBound">
                    <HeaderTemplate>
                        <ul>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <li style="list-style-type: square;">
                            <asp:Label ID="lblOrder" runat="server" />
                            <asp:Label ID="lblOrderText" runat="server" />
                            <asp:Label ID="lblOrderDME" runat="server"></asp:Label>
                        </li>
                    </ItemTemplate>
                    <FooterTemplate>
                        </ul>
                    </FooterTemplate>
                </asp:Repeater>
            </ItemTemplate>
        </asp:Repeater>
    </div>
</WoundExpert:ContentGroup>
<WoundExpert:ContentGroup ID="cgSkinSubstituteAdvancedTherapy" Title="Cell Based Therapy" runat="server" Collapsible="false" CssClass="cg" BodyCSSClass="cgBodyNoBG">
  <ul runat="server" id="ulSkinSubstituteAdvancedTherapies" visible="false">
    <li style="list-style-type:square;"><asp:Label runat="server" id="lblSkinSubstituteAdvancedTherapy" /></li>
  </ul>
  <div id="divIVQuickView" runat="server" visible="false" style="padding-top:10px; padding-left:20px;">
    <table style="width:100%;">
      <tr>
          <td class="TwoCells" align="left" valign="top" style="border-bottom: 1px solid black;" colspan="3">
              <asp:Label ID="lblProduct" runat="server" style="font-size: 12px; font-weight:bold;" /><asp:Label runat="server" style="font-size: 12px; font-weight:bold;" Text=" Insurance Verification Form - Quick View" />
          </td>
      </tr>
      <tr>
        <td class="TwoCells" style="">
          <table style="width:50%;">
            <tr runat="server" id="trQVProductRequested">
              <td><asp:Label ID="lblQVProductRequestedText" runat="server" /></td>
              <td><asp:Label ID="lblQVProductRequested" runat="server"  /></td>
            </tr>
            <tr runat="server" id="trQVUnitsRequested">
              <td><asp:Label runat="server" ID="lblQVUnitsRequestedText" /></td>
              <td><asp:Label runat="server" ID="lblQVUnitsRequested" /></td>
            </tr>
            <tr runat="server" id="trQVProcedureSetting">
              <td><asp:Label runat="server" ID="lblQVProcedureSettingText" /></td>
              <td><asp:Label runat="server" ID="lblQVProcedureSetting" /></td>
            </tr>
            <tr runat="server" id="trQVDesiredProcedureDate">
              <td><asp:Label runat="server" ID="lblQVDesiredProcedureDateText" /></td>
              <td><asp:Label runat="server" ID="lblQVDesiredProcedureDate" /></td>
            </tr>
            <tr runat="server" id="trQVFacilityPlaceOfService">
              <td><asp:Label ID="lblQVFacilityPlaceOfServiceText" runat="server" /></td>
              <td><asp:Label ID="lblQVFacilityPlaceOfService" runat="server" /></td>
            </tr>
            <tr runat="server" id="trQVPInsuranceParticipatingStatus">
              <td><asp:Label ID="lblQVPInsuranceParticipatingStatusText" runat="server" /></td>
              <td><asp:Label ID="lblQVPInsuranceParticipatingStatus" runat="server" /></td>
            </tr>
            <tr runat="server" id="trQVTreatedPreviously">
              <td><asp:Label runat="server" ID="lblQVTreatedPreviouslyText" /></td>
              <td><asp:Label runat="server" ID="lblQVTreatedPreviously" /></td>
            </tr>
            <tr runat="server" id="trQVContactAboutCostSharing">
              <td><asp:Label ID="lblQVContactAboutCostSharingText" runat="server" /></td>
              <td><asp:Label ID="lblQVContactAboutCostSharing" runat="server" /></td>
            </tr>
            <tr runat="server" id="trQVPInsurancePreferredProvider">
              <td><asp:Label ID="lblQVPInsurancePreferredProviderText" runat="server" /></td>
              <td><asp:Label ID="lblQVPInsurancePreferredProvider" runat="server" /></td>
            </tr>
          </table>
        </td>
      </tr>
    </table>
  </div>
  <div id="divOrderQuickView" runat="server" visible="false" style="padding-top:10px; padding-left:20px;">
    <table style="width:100%">
      <tr>
          <td class="TwoCells" align="left" valign="top" style="border-bottom: 1px solid black; " colspan="3">
              <asp:Label ID="lblProduct2" runat="server" style="font-size: 12px; font-weight:bold;" /><asp:Label ID="lblOrderHeaderText" runat="server" style="font-size: 12px; font-weight:bold;" Text=" Order Form - Quick View" />
          </td>
      </tr>
      <tr>
        <td style="vertical-align:top; " class="TwoCells">
          <table style="width:100%;">
            <tr runat="server" id="trOasisProductSelected">
              <td><asp:Label runat="server" ID="lblOasisProductSelectedText" /></td>
              <td><asp:Label runat="server" ID="lblOasisProductSelected" /></td>
            </tr>
            <tr runat="server" id="trQVProductDescription">
              <td><asp:Label runat="server" ID="lblQVProductDescriptionText" /></td>
              <td><asp:Label runat="server" ID="lblQVProductDescription" /></td>
            </tr>
            <tr runat="server" id="trQVProcedureDate">
              <td><asp:Label runat="server" ID="lblQVProcedureDateText" /></td>
              <td><asp:Label ID="lblQVProcedureDate" runat="server" /></td>
            </tr>
            <tr runat="server" id="trQVProcedureTime">
              <td><asp:Label runat="server" ID="lblQVProcedureTimeText" /></td>
              <td><asp:Label runat="server" ID="lblQVProcedureTime" /></td>
            </tr>
            <tr runat="server" id="trQVQuantity">
              <td><asp:Label runat="server" ID="lblQVQuantityText" /></td>
              <td><asp:Label runat="server" ID="lblQVQuantity" /></td>
            </tr>
            <tr runat="server" id="trQVRequestedDeliveryDate">
              <td><asp:Label ID="lblQVRequestedDeliveryDateText" runat="server" /></td>
              <td><asp:Label ID="lblQVRequestedDeliveryDate" runat="server" /></td>
            </tr>
            <tr runat="server" id="trQVPONumber">
              <td><asp:Label runat="server" ID="lblQVPONumberText" /></td>
              <td><asp:Label runat="server" ID="lblQVPONumber" /></td>
            </tr>
            <tr runat="server" id="trQVCarrierOption">
              <td><asp:Label runat="server" ID="lblQVCarrierOptionText" /></td>
              <td><asp:Label runat="server" ID="lblQVCarrierOption" /></td>
            </tr>
          </table>
        </td>
        <td class="vd">&nbsp;</td>
        <td style="vertical-align:top; ">
          <table style="width:100%;">
            <tr runat="server" id="trQVShipTo">
              <td><asp:Label ID="lblQVShipToText" runat="server" /></td>
              <td><asp:Label ID="lblQVShipTo" runat="server" /></td>
            </tr>
            <tr runat="server" id="trQVShippingAddress1">
              <td><asp:Label ID="lblQVShippingAddress1Text" runat="server" /></td>
              <td><asp:Label ID="lblQVShippingAddress1" runat="server" /></td>
            </tr>
            <tr runat="server" id="trQVShippingAddress2">
              <td><asp:Label ID="lblQVShippingAddress2Text" runat="server" /></td>
              <td><asp:Label ID="lblQVShippingAddress2" runat="server" /></td>
            </tr>
            <tr runat="server" id="trQVShippingAddressCity">
              <td><asp:Label ID="lblQVShippingAddressCityText" runat="server" /></td>
              <td><asp:Label ID="lblQVShippingAddressCity" runat="server" /></td>
            </tr>
            <tr runat="server" id="trQVShippingAddressState">
              <td><asp:Label ID="lblQVShippingAddressStateText" runat="server" /></td>
              <td><asp:Label ID="lblQVShippingAddressState" runat="server"  /></td>
            </tr>
            <tr runat="server" id="trQVShippingAddressZip">
              <td><asp:Label ID="lblQVShippingAddressZipText" runat="server" /></td>
              <td><asp:Label ID="lblQVShippingAddressZip" runat="server" />&nbsp;&nbsp;<asp:Label ID="lblQVShippingAddressZip2" runat="server" /></td>
            </tr>
          </table>
        </td>
      </tr>
    </table>
  </div>
</WoundExpert:ContentGroup>
<WoundExpert:ContentGroup ID="cgHBOAdvancedTherapy" Title="HBO" runat="server" Collapsible="false" CssClass="cg" BodyCSSClass="cgBodyNoBG">
  <asp:Repeater ID="rptHBOAdvancedTherapies" runat="server">
    <HeaderTemplate>
      <ul>
    </HeaderTemplate>
    <FooterTemplate>
      </ul>
    </FooterTemplate>
    <ItemTemplate>
      <li style="list-style-type: square;">
        <%# Container.DataItem %>
      </li>
    </ItemTemplate>
  </asp:Repeater>
</WoundExpert:ContentGroup>
<WoundExpert:ContentGroup ID="cgNPWTAdvancedTherapy" Title="Negative Pressure Wound Therapy" runat="server" Collapsible="false" CssClass="cg" BodyCSSClass="cgBodyNoBG">
  <asp:Repeater ID="rptNPWTAdvancedTherapies" runat="server">
    <HeaderTemplate>
      <ul>
    </HeaderTemplate>
    <FooterTemplate>
      </ul>
    </FooterTemplate>
    <ItemTemplate>
      <li style="list-style-type: square;">
        <%# Container.DataItem %>
      </li>
    </ItemTemplate>
  </asp:Repeater>
</WoundExpert:ContentGroup>
<WoundExpert:ContentGroup ID="cgPneumaticCompressionAdvancedTherapy" Title="Pneumatic Compression" runat="server" Collapsible="false" CssClass="cg" BodyCSSClass="cgBodyNoBG">
  <asp:Repeater ID="rptPneumaticCompressionAdvancedTherapies" runat="server">
    <HeaderTemplate>
      <ul>
    </HeaderTemplate>
    <FooterTemplate>
      </ul>
    </FooterTemplate>
    <ItemTemplate>
      <li style="list-style-type: square;">
        <%# Container.DataItem %>
      </li>
    </ItemTemplate>
  </asp:Repeater>
</WoundExpert:ContentGroup>
<asp:Repeater ID="rptAncillaryGroups" runat="server" OnItemDataBound="rptAncillaryGroups_ItemDataBound">
  <ItemTemplate>
    <WoundExpert:ContentGroup ID="cgAncillaryGroupTitle" runat="server" Title='<%# Eval("GroupName")%>' Collapsible="false" CssClass="cg" BodyCSSClass="cgBodyNoBG">
      <asp:Repeater ID="rptAncillaryItems" runat="server" OnItemDataBound="rptAncillaryItems_ItemDataBound">
        <HeaderTemplate>
          <ul>
        </HeaderTemplate>
        <FooterTemplate>
          </ul></FooterTemplate>
        <ItemTemplate>
          <li style="list-style-type: square;"><b>
            <asp:Label ID="chkItem" runat="server" Text="" /></b>
            <asp:Label ID="txtTestClass" runat="server" /><asp:Label ID="txtAncillaryItem" runat="server" /><br />&nbsp;&nbsp;&nbsp;&nbsp;
            <div id="divSpecimenSource" runat="server" visible="false">
                <asp:Label ID="lblSpecimenSource" runat="server"/><br />&nbsp;&nbsp;&nbsp;&nbsp;
            </div>           
            <asp:Label ID="lblLOINCNumber" runat="server" Text="LOINC Number:" Visible="false" />
            <asp:Label ID="lblLOINCNumberText" runat="server" Text='<%# Eval("LOINCNum") %>' />&nbsp;&nbsp;
            <asp:Label ID="lblLOINCName" runat="server" Text="" />          
              <div>
                  <asp:Label ID="lblPrescriptionText" runat="server" Text="Prescription: " Visible="false" /><asp:Label ID="lblPrescriptionValue" runat="server" Text="" Visible="false" />
                  &nbsp;&nbsp;<asp:Label ID="lblDischargeInstructions" runat="server" Text="Discharge Instructions: " Visible="false" /><asp:Label ID="lblDischargeInstructionsValue" runat="server" Text="" Visible="false" />
                  &nbsp;&nbsp;<asp:Label ID="lblReferredAway" runat="server" Text="Referred Away: " Visible="false" /><asp:Label ID="lblReferredAwayValue" runat="server" Text="" Visible="false" /><br />
              </div><br />
              <b><asp:Label ID="lblReasonForReferral" runat="server" Text="Reason for Referral" Visible="false" /></b><br />
              &nbsp;&nbsp;<asp:Label ID="lblReasonForReferralValue" runat="server" Text="" Visible="false" /><br />
              <br />
              <div id="dvReferralContact" runat="server" visible="false">
                  <b><asp:Label ID="Label1" runat="server" Text="Referral Contact" /></b><br />
                  <span id="spnPhyName" runat="server" >&nbsp;&nbsp;<asp:Label ID="lblPhyFirstName" runat="server" Text="First Name: " Visible="false" /><asp:Label ID="lblPhyFirstNameValue" runat="server" Text="" Visible="false" />&nbsp;&nbsp;
                            &nbsp;&nbsp;<asp:Label ID="lblPhyLastName" runat="server" Text="Last Name: " Visible="false" /><asp:Label ID="lblPhyLastNameValue" runat="server" Text="" Visible="false" /></span>
                  <span id="spnPhyAddress1"  runat="server" ><br />&nbsp;&nbsp;<asp:Label ID="lblPhyAddress1" runat="server" Text="Address 1: " Visible="false" /><asp:Label ID="lblPhyAddress1Value" runat="server" Text="" Visible="false" /></span>
                  <span id="spnPhyAddress2" runat="server" ><br />&nbsp;&nbsp;<asp:Label ID="lblPhyAddress2" runat="server" Text="Address 2: " Visible="false" /><asp:Label ID="lblPhyAddress2Value" runat="server" Text="" Visible="false" /></span>
                  <span id="spnPhyCity" runat="server" ><br />&nbsp;&nbsp;<asp:Label ID="lblPhyCity" runat="server" Text="City: " Visible="false" /><asp:Label ID="lblPhyCityValue" runat="server" Text="" Visible="false" />&nbsp;&nbsp;
                  &nbsp;&nbsp;<asp:Label ID="lblPhyState" runat="server" Text="State: " Visible="false" /><asp:Label ID="lblPhyStateValue" runat="server" Text="" Visible="false" />&nbsp;&nbsp;
                  &nbsp;&nbsp;<asp:Label ID="lblPhyZip" runat="server" Text="Zip: " Visible="false" /><asp:Label ID="lblPhyZipValue" runat="server" Text="" Visible="false" /></span>
                  <span id="spnPhyPhone" runat="server" ><br />&nbsp;&nbsp;<asp:Label ID="lblPhyPhone" runat="server" Text="Phone Number: " Visible="false" /><asp:Label ID="lblPhyPhoneValue" runat="server" Text="" Visible="false" /></span><br />
              </div>
              <div>
                  <asp:Label ID="lblAucModifierText" runat="server" Text="AUC Modifier: " Visible="false" /><asp:Label ID="lblAucModifierValue" runat="server" Text="" Visible="false" />&nbsp;&nbsp;
                  <asp:Label ID="lblCdsmCodeText" runat="server" Text="CDSM Code: " Visible="false" /><asp:Label ID="lblCdsmCodeValue" runat="server" Text="" Visible="false" />
                  <asp:Label ID="lblCdsmDescriptionValue" runat="server" Text="" Visible="false" />
              </div>

          </li><br />
        </ItemTemplate>
      </asp:Repeater>
    </WoundExpert:ContentGroup>
  </ItemTemplate>
</asp:Repeater>

<WoundExpert:ContentGroup ID="cgMedications" runat="server" Title="Patient Medications" BodyCSSClass="cgBodyNoBGNoPad">
<span id="spnAllergies" style="font-weight:bold" runat="server">Allergies:</span><span id="spnAllergiesText" runat="server"></span>
<asp:Repeater ID="rptMedications" runat="server" OnItemDataBound="rptMedications_ItemDataBound">
<ItemTemplate>
    <table style="width: 100%; margin: 30px auto;">
    <tr>
        <td style="width: 30%;"><b>Medication:</b><br />
        <asp:label id="lblMedicationName" runat="server">
        </asp:label></td>
        <td style="width: 20%;"><b>Route:</b><br />
        <asp:label id="lblRouteDetail" runat="server" style="text-decoration: none;">
        </asp:label></td>
        <td style="width: 30%;"><b>Strength:</b><br />
        <asp:label id="lblStrength" runat="server" style="text-decoration: none;">
        </asp:label></td>
        <td style="width: 20%;"><b>Form:</b><br />
        <asp:label id="lblForm" runat="server" style="text-decoration: none;">
        </asp:label></td>
    </tr>
    <tr>
        <td style="width: 50%;" colspan="4"><b>Class:</b><br />
        <asp:label id="lblMedicationClass" runat="server" style="text-decoration: none;">
        </asp:label></td>
    </tr>
    <tr>
        <td><b>Dose:</b><br />
        <asp:label id="lblDosage" runat="server" style="text-decoration: none;">
        </asp:label></td>
        <td colspan="2"><b>SIG:</b><br />
        <asp:label id="lblSIG" runat="server"  style="text-decoration: none;">
        </asp:label></td>
        <td><b>Indication:</b><br />
        <asp:label id="lblReasonIndication" runat="server" style="text-decoration: none;">
        </asp:label></td>
    </tr>
    <tr>
        <td colspan="2"><b>Number of Refills:</b><br />
        <asp:label id="lblNumRefills" runat="server" style="text-decoration: none;">
        </asp:label></td>
        <td colspan="2"><b>Number of Units:</b><br />
        <asp:label id="lblNumOfUnits" runat="server" style="text-decoration: none;">
        </asp:label>&nbsp;<asp:Label runat="server" ID="lblUnitOfMeasure"></asp:Label></td>
    </tr>
    <tr>
        <td><b>Generic Substitution:</b><br />
        <asp:label id="lblAllowsGenMed" runat="server" style="text-decoration: none;">
        </asp:label></td>
        <td><b>Start Date:</b><br />
        <asp:label id="lblStartDate" runat="server" style="text-decoration: none;">
        </asp:label></td>
        <td><b>End Date:</b><br />
        <asp:label id="lblEndDate" runat="server" style="text-decoration: none;">
        </asp:label></td>
        <td>
        <asp:Label ID="lblOneTimeAdministered" runat="server" Font-Bold="true"></asp:Label><br />
        <asp:Label ID="lblOneTimeAdministeredYesNo" runat="server"></asp:Label></td>
    </tr>
    <tr id="trAdministeredTimes" runat="server">
        <td><b>Time Administered:</b><br />
        <asp:label id="lblTimeAdministered" runat="server" style="text-decoration: none;">
        </asp:label>
        </td>
        <td><b>Time Discontinued:</b><br />
        <asp:label id="lblTimeDiscontinued" runat="server" style="text-decoration: none;">
        </asp:label>
        </td>
    </tr>

    <tr id="trPrimaryDiagnosis" runat="server">
        <td colspan="4"><b>Primary Diagnosis:</b><br />
        <asp:label id="lblPrimarydiagnosis" runat="server" style="text-decoration: none;">
        </asp:label>
        </td>
    </tr>
    <tr id="trSecondaryDiagnosis" runat="server" >
        <td colspan="4"><b>Secondary Diagnosis:</b><br />
        <asp:label id="lblSecondaryDiagnosis" runat="server" style="text-decoration: none;">
        </asp:label>
        </td>
    </tr>

    <tr>
        <td><b>Note to Pharmacy:</b></td>
    </tr>
    <tr>
        <td colspan="4">
        <asp:label id="lblInstructions" runat="server" style="text-decoration: none;">
        </asp:label>
        </td>
    </tr>
    </table>
</ItemTemplate>
</asp:Repeater>
</WoundExpert:ContentGroup>
