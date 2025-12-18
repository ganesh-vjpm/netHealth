
<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_SkinSubstituteQuickView" Codebehind="SkinSubstituteQuickView.ascx.cs" %>

<link rel="Stylesheet" href="../Styles/DateControl.css" type="text/css" />
<link rel="stylesheet" type="text/css" href="../Styles/ConsoleGrid.css" />
<link rel="stylesheet" type="text/css" href="../Styles/General/BaseTheme.css" />
<style type="text/css">
  .recommended{ background-color:#FFCC99; }
  .SubHeading
  {
    text-decoration:underline; 
    font-size:15px;
  }
  .ProductOrderingInfoTextBox
  {
    width:40px;
  }
  .padLeft { padding-left:20px; }
  .padTop { padding-top: 10px; }

  .required{
      background-color: rgb(255, 153, 153);
  }
  .AcknowledgementText {
      display: block; 
      margin-left: 20px;
  }

  .AcceptedAgreement {
    float: left; 
    margin-right: 7px;
  }

  .custom-padding td{
     padding: 10px 20px 10px 20px;
  }

  .QVAcknowledgementText{
     padding-left:25px;
     text-align:justify;
  }
  .margin-10-Left {
      margin-left:10px;
  }
  .margin-10-Right{
      margin-right:10%;
  }
  .pad-1-Left {
      padding-left:2px;
  }

  .validation-Text{      
    width: 35%;
    vertical-align: text-top;
  }
    .tableWidth {
        width: 100% !important;
    }
    .tdLabel {
        width: 50%;
    }
    .td-25-width {
        width: 25%;
    }
    .td-30-width {
        width: 30%;
    }
    .pad-13-left {
        padding-left:13px;
    }

  .product-Selection{    
    padding-left: 4%;
    width: 400px;
  }
    .product-Selection > span, .cpt-codes-selection > div > span {
        line-height:20px;
    }
    .cgWoundList {
        padding-bottom:0px;
    }
  .lab-Dates-label{
      padding-left:5px;
  }
   .display-none{
        display:none;
    }
    .validationText {
        color:red;
    }
    .display-inherit {
        display:inherit;
    }
    .productRequested{    
        width: 400px;
    }
    .align-top {
        vertical-align:top
    }
    .cpt-code-validation{
        padding-left: 7px;
        display: inline-block;
    }
    .cpt-codes-selection{
        vertical-align:top;
    }
</style>
<asp:HiddenField runat="server" ID="hdnAllRequiredFieldsCompleteForIV" Value="" />
<asp:HiddenField runat="server" ID="hdnAllRequiredFieldsCompleteForOrder" Value="" />
<asp:HiddenField runat="server" ID="hdnReqFieldsListIV" Value="" />
<asp:HiddenField runat="server" ID="hdnReqFieldsListOrder" Value="" />
<asp:HiddenField runat="server" ID="hdnRecFieldsListIV" Value="" />
<asp:HiddenField runat="server" ID="hdnRecFieldsListOrder" Value="" />
<asp:HiddenField runat="server" ID="hdnIVDocumentType" Value="" />
<asp:HiddenField runat="server" ID="hdnOrderDocumentType" Value="" />
<asp:HiddenField runat="server" ID="hdnPhysicianID" Value="" />
<asp:HiddenField runat="server" ID="hdnWounds" Value="" />
<asp:HiddenField runat="server" ID="hdnSelectedWoundInformation" Value="" />
<asp:HiddenField runat="server" ID="hdnSupportingDocumentationTO" Value="" />
<asp:HiddenField runat="server" ID="hdnEndDate" Value="" />
<asp:HiddenField runat="server" ID="hdnAdmissionDate" Value="" />
<asp:HiddenField runat="server" ID="hdnEncPatientID" Value="" />
<asp:HiddenField runat="server" ID="hdnEncUserID" Value="" />
<asp:HiddenField ID="hdnProcedureDates" runat="server" ClientIDMode="Static"/>
<!--research section-->
<asp:HiddenField runat="server" ID="hdnResearchWounds" Value="" />
<asp:HiddenField runat="server" ID="hdnPatientName" Value="" />
<asp:HiddenField runat="server" ID="hdnProcedureSettingOther" Value="" />

<div id="divWounds" runat="server">
    <div class="cg">
      <h2 id="WoundsQuickViewHeader">Choose Wound(s):</h2>   
      <div class="cgBodyNoBGNoPad"></div>
    </div>
    <table class="padLeft padTop">
      <tr id="trWounds" runat="server">
        <td>
            <div id="divQVWoundInfo" style="display: none; width: 600px; border: solid 2px #00238a;">
              <WoundExpert:ContentGroup ID="cgQVWoundInfo" runat="server" Collapsible="false" Title="Wound Information" CssClass="cgSkinSub" BodyCSSClass="cgBodyNoBG">
                <asp:Repeater runat='server' id='rptQVWoundInfo' OnItemDataBound="rptWoundInfo_ItemDataBound">
                  <HeaderTemplate>
                    <table id="tblWoundInfo" style="width: 580px; margin-left: auto; margin-right: auto;" cellpadding="0" cellspacing="0">
                  </HeaderTemplate>
                  <ItemTemplate>
                  <tr id='trWound' runat='server'>
                    <td>
                      <table style= "width: 100%;" cellpadding="3" cellspacing="0">            
                        <asp:HiddenField runat='server' ID='hdnWoundDocumentID' />
                        <asp:HiddenField runat="server" ID="hdnWoundNumber" />
                        <asp:HiddenField runat="server" ID="hdnWoundType" />
                        <asp:HiddenField runat="server" ID="hdnWoundLocation" />
                        <tr>
                          <td colspan='2' width='100%'>
                            <br />
                            <h2 class="fakeContentGroupTitle"><asp:Label runat='server' ID='lblWoundName' /></h2>
                          </td>
                        </tr>

                        <tr id="Tr0" runat='server'>
                          <td><asp:Label ID="lblDurationOfWoundTxt" runat="server" /></td>
                          <td>
                            <asp:Label runat='server' ID='lblDurationOfWound' />
                            <asp:HiddenField runat='server' ID='hdnDurationOfWound' />
                          </td>
                        </tr>
                        <tr id="Tr1" runat='server'>
                          <td><asp:Label ID="lblResultOfAccidentTxt" runat="server" /></td>
                          <td>
                            <asp:Label runat='server' ID='lblResultOfAccident' />
                            <asp:HiddenField runat='server' ID='hdnResultOfAccident' />
                          </td>
                        </tr>
                        <tr id="Tr2" runat='server'>
                          <td><asp:Label ID="lblDateOfAccidentTxt" runat="server" /></td>
                          <td>
                            <asp:Label runat='server' ID='lblDateOfAccident' />
                            <asp:HiddenField runat='server' ID='hdnDateOfAccident' />
                          </td>
                        </tr>
                        <tr id="Tr3" runat='server'>
                          <td><asp:Label ID="lblAccidentTypeTxt" runat="server" /></td>
                          <td>
                            <asp:Label runat='server' ID='lblAccidentType' />
                            <asp:HiddenField runat='server' ID='hdnAccidentType' />
                          </td>
                        </tr>
                        <tr id="Tr4" runat='server'>
                          <td><asp:Label ID="lblResponsiblePartyTxt" runat="server" /></td>
                          <td>
                            <asp:Label runat='server' ID='lblResponsibleParty' />
                            <asp:HiddenField runat='server' ID='hdnResponsibleParty' />
                          </td>
                        </tr>
                        <tr id="Tr5" runat='server'>
                          <td><asp:Label ID="lblLengthTxt" runat="server" /></td>
                          <td>
                            <asp:Label runat='server' ID='lblLength' />
                            <asp:HiddenField runat='server' ID='hdnLength' />
                          </td>
                        </tr>
                        <tr id="Tr6" runat='server'>
                          <td><asp:Label ID="lblWidthTxt" runat="server" /></td>
                          <td>
                            <asp:Label runat='server' ID='lblWidth' />
                            <asp:HiddenField runat='server' ID='hdnWidth' />
                          </td>
                        </tr>
                        <tr id="Tr7" runat='server'>
                          <td><asp:Label ID="lblDepthTxt" runat="server" /></td>
                          <td>
                            <asp:Label runat='server' ID='lblDepth' />
                            <asp:HiddenField runat='server' ID='hdnDepth' />
                          </td>
                        </tr>
                        <tr id="Tr8" runat='server'>
                          <td><asp:Label ID="lblGradeStageThicknessTxt" runat="server" /></td>
                          <td>
                            <asp:Label runat='server' ID='lblGradeStageThickness' />
                            <asp:HiddenField runat='server' ID='hdnGradeStageThickness' />
                          </td>
                        </tr>                         
                        <tr id="Tr9" runat='server'>
                          <td><asp:Label ID="lblExudateAmountTxt" runat="server" /></td>
                          <td>
                            <asp:Label runat='server' ID='lblExudateAmount' />
                            <asp:HiddenField runat='server' ID='hdnExudateAmount' />
                          </td>
                        </tr>
                        <tr id="Tr10" runat='server'>
                          <td><asp:Label ID="lblTunnelingTxt" runat="server" /></td>
                          <td>
                            <asp:Label runat='server' ID='lblTunneling' />
                            <asp:HiddenField runat='server' ID='hdnTunneling' />
                          </td>
                        </tr>
                        <tr id="Tr11" runat='server'>
                          <td><asp:Label ID="lblUnderminingTxt" runat="server" /></td>
                          <td>
                            <asp:Label runat='server' ID='lblUndermining' />
                            <asp:HiddenField runat='server' ID='hdnUndermining' />
                          </td>
                        </tr>
                        <tr id="Tr12" runat='server'>
                          <td><asp:Label ID="lblDebridementPerformedTxt" runat="server" /></td>
                          <td>
                            <asp:Label runat='server' ID='lblDebridementPerformed' />
                            <asp:HiddenField runat='server' ID='hdnDebridementPerformed' />
                          </td>
                        </tr>
                        <tr id="Tr13" runat='server'>
                          <td><asp:Label ID="lblDebridementTypeTxt" runat="server" /></td>
                          <td>
                            <asp:Label runat='server' ID='lblDebridementType' />
                            <asp:HiddenField runat='server' ID='hdnDebridementType' />
                          </td>
                        </tr>
                        <tr id="Tr14" runat='server'>
                          <td><asp:Label ID="lblDebridementDateTxt" runat="server" /></td>
                          <td>
                            <asp:Label runat='server' ID='lblDebridementDate' />
                            <asp:HiddenField runat='server' ID='hdnDebridementDate' />
                          </td>
                        </tr>                        
                      </table>
                    </td>
                  </tr>
                  </ItemTemplate>
                  <FooterTemplate>
                      <div class="PopUpFooter">
                        <tr style="text-align: center;">
                            <td>
                                <a href="javascript:void(null);" onclick="CloseCenteredDiv('divQVWoundInfo');" ><img src="../images/btn_close_large.gif" alt="Close" /></a>
                            </td>
                        </tr>
                      </div>
                    </table>
                  </FooterTemplate>
                </asp:Repeater>
              </WoundExpert:ContentGroup>
              
          </div>

          <asp:Repeater ID='rptQVWoundListDiv' runat='server' OnItemDataBound="rptQVWoundListDiv_ItemDataBound">
            <HeaderTemplate>
              <table id="tblWoundList" width="100%" style="table-layout:fixed" cellpadding="0" cellspacing="0"> 
                <tr valign="top">
            </HeaderTemplate>
            <ItemTemplate>
                  <%# Container.ItemIndex % 3 == 0 && Container.ItemIndex > 0 ? "</tr><tr valign=\"top\">" : string.Empty%>
                      <td id="Td1" style="text-align:left; vertical-align:top;padding-top:0px;" runat="server">
                          <input type='checkbox' ID='chkWound' runat='server'/>
                          <a href='javascript:void(null);' id='lnkShowWound' runat='server'><asp:Label ID='lblWound' runat="server"/></a>
                          <asp:Label ID='lblTheraSkinWound' runat="server"/>
                      </td>
            </ItemTemplate>  
            <FooterTemplate>
                </tr>
              </table>
            </FooterTemplate>    
          </asp:Repeater>
        </td>
      </tr>
    </table>
</div>

<!-- IV FORM STUFF STARTS HERE -->

<asp:HiddenField ID="hdnVendorName" runat="server" />
<asp:HiddenField ID="hdnProductName" runat="server" Value="" />

<a name="IVForm" id="lnkIVFormAnchor"></a>
<div id="divIVTitle" style="display:none;" runat="server">
  <h2 id="headerIVDocumentName" runat="server"></h2>   
  <div class="cgBodyNoBGNoPad"></div>
</div>

<div id="divIVForm" style="display:none; padding-left:10px; padding-right:10px;" runat="server">
<WoundExpert:ContentGroup ID="cgPatientInfo" runat="server" CollapsedState="expanded" Collapsible="true" CssClass="cg" BodyCSSClass="cgBodyNoBG" Title="Patient Information">
  <table class="tableWidth">
    <tr>
      <td style="vertical-align:top" class="TwoCells">
        <table class="tableWidth">
          <tr runat="server" id="trPatientName">
            <td><asp:Label ID="lblPatientNameText" runat="server" /></td>
            <td>
                <asp:TextBox ID="tbxPatientName" runat="server" />
                <asp:Label ID="lblPatientName" runat="server" /> 
            </td>
          </tr>
          <tr runat="server" id="trPatientDOB">
            <td><asp:Label ID="lblPatientDOBText" runat="server" /></td>
            <td>
                <asp:TextBox ID="dcPatientDOB" runat="server" Width="150" ValidationSummary="mainValidationSummary"/>
                <asp:Label ID="lblPatientDOB" runat="server" />
            </td>
          </tr>
          <tr runat="server" id="trPatientSex">
            <td class="tdLabel"><asp:Label ID="lblPatientSexText" runat="server" /></td>
            <td>
                <WoundExpert:DropDownList ID="ddlPatientSex" runat="server" >
                  <asp:ListItem Text="Male" Value="M"></asp:ListItem>
                  <asp:ListItem Text="Female" Value="F"></asp:ListItem>
                  <asp:ListItem Text="Unknown" Value="U"></asp:ListItem>
                </WoundExpert:DropDownList>
            </td>
          </tr>
          <tr runat="server" id="trPatientAddress1">
            <td><asp:Label ID="lblPatientAddress1Text" runat="server" /></td>
            <td><asp:TextBox ID="tbxPatientAddress1" runat="server" MaxLength="35" /></td>
          </tr>
          <tr runat="server" id="trPatientAddress2">
            <td><asp:Label ID="lblPatientAddress2Text" runat="server" /></td>
            <td><asp:TextBox ID="tbxPatientAddress2" runat="server" MaxLength="35" /></td>
          </tr>
          <tr runat="server" id="trPatientCity">
            <td><asp:Label ID="lblPatientCityText" runat="server" /></td>
            <td><asp:TextBox ID="tbxPatientCity" runat="server" MaxLength="25" /></td>
          </tr>
          <tr runat="server" id="trPatientState">
            <td><asp:Label ID="lblPatientStateText" runat="server" /></td>
            <td><WoundExpert:DropDownList ID="ddlPatientState" runat="server" /></td>
          </tr>
          <tr runat="server" id="trPatientZip" class="align-top">
            <td><asp:Label ID="lblPatientZipText" runat="server" /></td>
            <td>
                <asp:TextBox ID="tbxPatientZip" runat="server" Width="45" MaxLength="5"/>&nbsp;&nbsp;<asp:TextBox ID="tbxPatientZip2" runat="server" Width="30" MaxLength="4" />
                <asp:RegularExpressionValidator ID="valPatientZip" runat="server" Display="dynamic" ControlToValidate="tbxPatientZip"
                                    ValidationExpression="^\d{5}$" EnableClientScript="true" CssClass="CallOut" Text="*<br />Invalid ZIP Code"
                                    ErrorMessage="Patient Zip code must be in format 12345">
                                </asp:RegularExpressionValidator>
            </td>
          </tr>
          <tr runat="server" id="trPatientSSN">
            <td><asp:Label ID="lblPatientSSNText" runat="server" /></td>
            <td>
              <WoundExpert:SSN runat="server" ID="tbxPatientSSN" ValidationSummary="mainValidationSummary"/>
              <asp:Label ID="lblPatientSSN" runat="server" />     
            </td>
          </tr>
          <tr runat="server" id="trPatientPhone" class="align-top">
            <td><asp:Label ID="lblPatientPhoneText" runat="server"/></td>
                <td>(<asp:TextBox ID="tbxPatientPhone1" runat="server" MaxLength="3" Width="25" />)<asp:TextBox ID="tbxPatientPhone2" runat="server" MaxLength="3" Width="25" />-<asp:TextBox ID="tbxPatientPhone3" runat="server" MaxLength="4" Width="35" />                   
                <asp:CustomValidator ID="cstPhoneNumber" runat="server" CssClass="CallOut" ClientIDMode="Static" Display="dynamic" Enabled="true" ClientValidationFunction="PhoneNumberValidation" ErrorMessage="Patient Phone Number must be in a valid format: xxx-xxx-xxxx"  Text="*<br />Invalid Phone Number" ValidateEmptyText="true"/>
            </td>
          </tr>
          <tr runat="server" id="trPatientCellPhone" class="align-top">
            <td><asp:Label ID="lblPatientCellPhoneText" runat="server"/></td>
                <td>(<asp:TextBox ID="tbxPatientCellPhone1" runat="server" MaxLength="3" Width="25" />)<asp:TextBox ID="tbxPatientCellPhone2" runat="server" MaxLength="3" Width="25" />-<asp:TextBox ID="tbxPatientCellPhone3" runat="server" MaxLength="4" Width="35" />                   
                <asp:CustomValidator ID="cstCellPhoneNumber" runat="server" CssClass="CallOut" ClientIDMode="Static" Display="dynamic" Enabled="true" ClientValidationFunction="CellPhoneNumberValidation" ErrorMessage="Patient Cell Phone Number must be in a valid format: xxx-xxx-xxxx"  Text="*<br />Invalid Phone Number" ValidateEmptyText="true"/>
            </td>
          </tr>
          <tr runat="server" id="trPatientHeight">
            <td><asp:Label ID="lblPatientHeightText" runat="server" /></td>
            <td><asp:TextBox ID="tbxPatientHeight" runat="server" MaxLength="10" Width="40" /></td>
          </tr>
          <tr runat="server" id="trPatientWeight">
            <td><asp:Label ID="lblPatientWeightText" runat="server" /></td>
            <td><asp:TextBox ID="tbxPatientWeight" runat="server" MaxLength="10" Width="40" /></td>
          </tr>
          <tr runat="server" id="trPatientBP">
            <td><asp:Label ID="lblPatientBPText" runat="server" /></td>
            <td><asp:TextBox ID="tbxPatientBP" runat="server" MaxLength="10" Width="50" />
            </td>
          </tr>
          <tr runat="server" id="trPatientPulse">
            <td><asp:Label ID="lblPatientPulseText" runat="server" /></td>
            <td><asp:TextBox ID="tbxPatientPulse" runat="server" MaxLength="3" Width="40" /></td>
          </tr>
        </table>
      </td>
      <td class="vd">&nbsp;</td>
      <td style="vertical-align:top" class="TwoCells">
        <table class="tableWidth">
          <tr runat="server" id="trEmergencyContact">
            <td><asp:Label ID="lblEmergencyContactText" runat="server" /></td>
            <td><asp:TextBox ID="tbxEmergencyContact" runat="server" /></td>
          </tr>
          <tr runat="server" id="trEmergencyContactPhone">
            <td><asp:Label ID="lblEmergencyContactPhoneText" runat="server" /></td>
            <td>(<asp:TextBox ID="tbxEmergencyContactPhone1" runat="server" MaxLength="3" Width="25" />)<asp:TextBox ID="tbxEmergencyContactPhone2" runat="server" MaxLength="3" Width="25" />-<asp:TextBox ID="tbxEmergencyContactPhone3" runat="server" MaxLength="4" Width="35" />
                <asp:CustomValidator ID="cstEmergencyContactPhone" runat="server" CssClass="CallOut" ClientIDMode="Static" Enabled="true" ClientValidationFunction="EmergencyContactPhoneValidation" ErrorMessage="Emergency Contact Phone Number must be in a valid format: xxx-xxx-xxxx"  Text="*<br />Invalid Phone Number" ValidateEmptyText="true"/> 
            </td>
          </tr>
          <tr runat="server" id="trPowerOfAttorney">
            <td><asp:Label ID="lblPowerOfAttorneyText" runat="server" /></td>
            <td><asp:Checkbox ID="chkPowerOfAttorney" runat="server" /></td>
          </tr>
          <tr runat="server" id="trPowerOfAttorneyName">
            <td><asp:Label ID="lblPowerOfAttorneyNameText" runat="server" /></td>
            <td><asp:TextBox ID="tbxPowerOfAttorneyName" runat="server" /></td>
          </tr>
          <tr runat="server" id="trPowerOfAttorneyPhone">
            <td><asp:Label ID="lblPowerOfAttorneyPhoneText" runat="server" /></td>
            <td>(<asp:TextBox ID="tbxPowerOfAttorneyPhone1" runat="server" MaxLength="3" Width="25" />)<asp:TextBox ID="tbxPowerOfAttorneyPhone2" runat="server" MaxLength="3" Width="25" />-<asp:TextBox ID="tbxPowerOfAttorneyPhone3" runat="server" MaxLength="4" Width="35" />
                    <WoundExpert:PhoneNumberValidator ID="valPowerOfAttorneyPhone" runat="server" CssClass="CallOut"
                                 ControlsToValidate="tbxPowerOfAttorneyPhone1,tbxPowerOfAttorneyPhone2,tbxPowerOfAttorneyPhone3" Display="dynamic" ErrorMessage="Power of Attorney Phone Number is not in format aaa-eee-nnnn"
                                 Text="*<br />Invalid Phone Number"></WoundExpert:PhoneNumberValidator>
            </td>
          </tr>
          <tr runat="server" id="trPatientInNursingHome">
            <td><asp:Label ID="lblPatientInNursingHomeText" runat="server" /></td>
            <td><WoundExpert:DropDownList ID="ddlPatientInNursingHome" runat="server" /></td>
          </tr>
          <tr runat="server" id="trNursingHomePlaceOfService">
            <td><asp:Label ID="lblNursingHomePlaceOfServiceText" runat="server" /></td>
            <td><asp:TextBox ID="tbxNursingHomePlaceOfService" runat="server" /></td>
          </tr>
          <tr runat="server" id="trInNursingHomeOver100Days">
            <td><asp:Label ID="lblInNursingHomeOver100DaysText" runat="server" /></td>
            <td><asp:DropDownList ID="ddlInNursingHomeOver100Days" runat="server" /></td>
          </tr>
          <tr runat="server" id="trPatientInSurgicalGlobalPeriod">
            <td><asp:Label ID="lblPatientInSurgicalGlobalPeriodText" runat="server" /></td>
            <td><WoundExpert:DropDownList ID="ddlPatientInSurgicalGlobalPeriod" runat="server" /></td>
          </tr>
          <tr runat="server" id="trCaregiver">
            <td><asp:Label ID="lblCaregiverText" runat="server" /></td>
            <td><asp:TextBox ID="tbxCaregiver" runat="server" /></td>
          </tr>
          <tr runat="server" id="trCaregiverPhone">
            <td><asp:Label ID="lblCaregiverPhoneText" runat="server" /></td>
            <td>(<asp:TextBox ID="tbxCaregiverPhone1" runat="server" MaxLength="3" Width="25" />)<asp:TextBox ID="tbxCaregiverPhone2" runat="server" MaxLength="3" Width="25" />-<asp:TextBox ID="tbxCaregiverPhone3" runat="server" MaxLength="4" Width="35" />
                <asp:CustomValidator ID="cstCaregiverPhone" runat="server" CssClass="CallOut" ClientIDMode="Static" Enabled="true" ClientValidationFunction="CaregiverPhoneValidation" ErrorMessage="Caregiver Phone Number must be in a valid format: xxx-xxx-xxxx"  Text="*<br />Invalid Phone Number" ValidateEmptyText="true"/> 
            </td>
          </tr>
          <tr runat="server" id="trSNF">
            <td><asp:Label ID="lblSNFText" runat="server" /></td>
            <td><WoundExpert:DropDownList ID="ddlInSNF" runat="server" /></td>
          </tr>
          <tr runat="server" id="trNoOfDays">
            <td><asp:Label ID="lblNoOfDays" runat="server" /></td>            
            <td><asp:TextBox ID="tbxNoOfDays" runat="server" MaxLength="5" min="0" />
            <asp:RegularExpressionValidator ID="REVNoOfDays" ControlToValidate="tbxNoOfDays" Display="dynamic" runat="server" ErrorMessage="No. of Days must be a Number" Text="<br />No. of Days must be a Number"  CssClass="CallOut"
            ValidationExpression="^[0-9]*$">
            </asp:RegularExpressionValidator>
            </td>
          </tr>
          <tr runat="server" id="trNameOfSNF">
            <td><asp:Label ID="lblNameOfSNF" runat="server" /></td>
            <td><asp:TextBox ID="tbxNameOfSNF" runat="server" /></td>
          </tr>
          <tr runat="server" id="trPhoneOfSNF" class="align-top">
            <td><asp:Label ID="lblPhoneOfSNF" runat="server" /></td>
            <td>(<asp:TextBox ID="tbxSNFPhone1" runat="server" MaxLength="3" Width="25" />)<asp:TextBox ID="tbxSNFPhone2" runat="server" MaxLength="3" Width="25" />-<asp:TextBox ID="tbxSNFPhone3" runat="server" MaxLength="4" Width="35" />
                <asp:CustomValidator ID="cstSNFPhone" runat="server" CssClass="CallOut" ClientIDMode="Static" Display="dynamic" Enabled="true" ClientValidationFunction="SNFPhoneNumberValidation" ErrorMessage="SNF Phone Number must be in a valid format: xxx-xxx-xxxx"  Text="*<br />Invalid Phone Number" ValidateEmptyText="true"/> 
            </td>
          </tr>
          <tr runat="server" id="trProcedureInformation">
            <td><asp:Label ID="lblProcedureInformation" runat="server" /></td>
            <td><asp:DropDownList ID="ddlProcedureInformation" runat="server" /></td>
          </tr>
          <tr runat="server" id="trDermatologyPatient">
                <td><asp:Label ID="lblDermatologyPatientText" runat="server" /></td>
                <td><asp:DropDownList ID="ddlDermatologyPatient" runat="server" /></td>
          </tr>
          <tr runat="server" id="trNewYearReverification">
            <td><asp:Checkbox runat="server" id="chkNewYearReverification"></asp:Checkbox>
                <asp:Label runat="server" id="lblNewYearReverification"></asp:Label>                
            </td>
          </tr>
        </table>
        <table class="tableWidth" id="tblPriorAuthorizationServices">
           <tr runat="server" id="trPriorAuthorizationServices">
            <td><asp:Checkbox runat="server" id="chkPriorAuthorizationServices"></asp:Checkbox>
                <asp:Label runat="server" id="lblPriorAuthorizationServices"></asp:Label>
                
            </td>
          </tr>
          <tr runat="server" id="trPriorAuthorizationServicesMsg">
            <td>
                <asp:Label runat="server" id="lblPriorAuthorizationServicesMsg" CssClass="CallOut"></asp:Label>
            </td>
          </tr>
        </table>      
      </td>
    </tr>
  </table>
</WoundExpert:ContentGroup>
<WoundExpert:ContentGroup ID="cgInsuranceInfo" runat="server" CollapsedState="expanded" Collapsible="true" CssClass="cg" BodyCSSClass="cgBodyNoBG" Title="Insurance Information">
  <table id="tblPInsurance" runat="server" class="tableWidth">
    <tr>
      <td colspan="3">
        <asp:Label ID="lblPInsuranceText" runat="server" />
      </td>
    </tr>
    <tr runat="server" id="trPInsuranceInNetwork">
        <td colspan="2"><asp:Label ID="lblPInsuranceInNetwork" runat="server" CssClass="pad-1-Left"/> 
            <asp:DropDownList ID="ddlPInsuranceInNetwork" runat="server" CssClass="margin-10-Left"></asp:DropDownList>
        </td>
    </tr>
    <tr>
      <td style="vertical-align:top" class="TwoCells">
        <table class="tableWidth">
          <tr runat="server" id="trPInsuranceName">
            <td class="tdLabel"><asp:Label ID="lblPInsuranceNameText" runat="server" /></td>
            <td><asp:TextBox ID="tbxPInsuranceName" runat="server" maxlength="50"/></td>
          </tr>
          <tr runat="server" id="trPInsuranceID" class="align-top">
            <td class="tdLabel"><asp:Label ID="lblPInsuranceIDText" runat="server" /></td>
            <td><asp:TextBox ID="tbxPInsuranceID" runat="server" maxlength="20"/>
                <asp:RegularExpressionValidator ID="REVPInsuranceID" ControlToValidate="tbxPInsuranceID" Display="dynamic" runat="server" ErrorMessage="Primary Insurance ID - Only alphanumeric characters allowed" CssClass="CallOut"
                 ValidationExpression="^[a-zA-Z0-9]*$">
                </asp:RegularExpressionValidator>
            </td>
          </tr>
          <tr runat="server" id="trPInsuranceType">
            <td class="tdLabel"><asp:Label ID="lblPInsuranceTypeText" runat="server" /></td>
            <td><asp:TextBox ID="tbxPInsuranceType" runat="server" /></td>
          </tr>
          <tr runat="server" id="trPInsuranceAddress1">
            <td><asp:Label ID="lblPInsuranceAddress1Text" runat="server" /></td>
            <td><asp:TextBox ID="tbxPInsuranceAddress1" runat="server" /></td>
          </tr>
          <tr runat="server" id="trPInsuranceAddress2">
            <td><asp:Label ID="lblPInsuranceAddress2Text" runat="server" /></td>
            <td><asp:TextBox ID="tbxPInsuranceAddress2" runat="server" /></td>
          </tr>
          <tr runat="server" id="trPInsuranceCity">
            <td><asp:Label ID="lblPInsuranceCityText" runat="server" /></td>
            <td><asp:TextBox ID="tbxPInsuranceCity" runat="server" /></td>
          </tr>
          <tr runat="server" id="trPInsuranceState">
            <td><asp:Label ID="lblPInsuranceStateText" runat="server" /></td>
            <td><WoundExpert:DropDownList ID="ddlPInsuranceState" runat="server" /></td>
          </tr>
          <tr runat="server" id="trPInsuranceZip" class="align-top">
            <td><asp:Label ID="lblPInsuranceZipText" runat="server" /></td>
            <td><asp:TextBox ID="tbxPInsuranceZip" runat="server" Width="45" MaxLength="5"/>&nbsp;&nbsp;<asp:TextBox ID="tbxPInsuranceZip2" runat="server" Width="30" MaxLength="4" />
                <asp:RegularExpressionValidator ID="valPInsuranceZip" runat="server" Display="dynamic" ControlToValidate="tbxPInsuranceZip"
                    ValidationExpression="^\d{5}$" EnableClientScript="true" CssClass="CallOut" Text="*<br />Invalid ZIP Code"
                    ErrorMessage="Primary Insurance Zip code must be in format 12345">
                </asp:RegularExpressionValidator>
            </td>
          </tr>
          <tr runat="server" id="trPInsurancePhone">
            <td><asp:Label ID="lblPInsurancePhone" runat="server" /></td>
            <td>
                (<asp:TextBox ID="tbxPInsurancePhone1" runat="server" MaxLength="3" Width="25" />)<asp:TextBox ID="tbxPInsurancePhone2" runat="server" MaxLength="3" Width="25" />-<asp:TextBox ID="tbxPInsurancePhone3" runat="server" MaxLength="4" Width="35" />
                <asp:CustomValidator ID="cstPrimaryInsurancePhone" runat="server" CssClass="CallOut" ClientIDMode="Static" Enabled="true" ClientValidationFunction="PrimaryInsurancePhoneValidation" ErrorMessage="Primary Insured Phone Number must be in a valid format: xxx-xxx-xxxx"  Text="*<br />Invalid Phone Number" ValidateEmptyText="true"/>
            </td>
          </tr>
          <tr runat="server" id="trPInsurancePreferredProvider">
            <td><asp:Label ID="lblPInsurancePreferredProviderText" runat="server" /></td>
            <td><asp:DropDownList ID="ddlPInsurancePreferredProvider" runat="server"></asp:DropDownList></td>
          </tr>
          <tr runat="server" id="trPInsuranceParticipatingStatus">
            <td><asp:Label ID="lblPInsuranceParticipatingStatusText" runat="server" /></td>
            <td><asp:DropDownList ID="ddlPInsuranceParticipatingStatus" runat="server"></asp:DropDownList></td>
          </tr>
          <tr runat="server" id="trPInsurancePrimaryInsuranceMedicaid">
            <td><asp:Label ID="lblPInsurancePrimaryInsuranceMedicaidText" runat="server" /></td>
            <td><asp:DropDownList ID="ddlPInsurancePrimaryInsuranceMedicaid" runat="server"></asp:DropDownList></td>
          </tr>
          <tr runat="server" id="trPInsuranceMedicaidProviderNumber">
            <td><asp:Label ID="lblPInsuranceMedicaidProviderNumberText" runat="server" /></td>
            <td><asp:TextBox ID="tbxPInsuranceMedicaidProviderNumber" runat="server" /></td>
          </tr>
               <tr runat="server" id="trPInsurancePatientEmployer">
            <td><asp:Label ID="lblPInsurancePatientEmployerText" runat="server" /></td>
            <td><asp:TextBox ID="tbxPInsurancePatientEmployer" runat="server" /></td>
          </tr> 
        </table>
      </td>
      <td class="vd">&nbsp;</td>
      <td style="vertical-align:top" class="TwoCells">
        <table class="tableWidth" id="Table1">
          <tr runat="server" id="trPInsuranceNameOfPolicyHolder">
            <td class="tdLabel"><asp:Label ID="lblPInsuranceNameOfPolicyHolderText" runat="server" /></td>
            <td><asp:TextBox ID="tbxPInsuranceNameOfPolicyHolder" runat="server" /></td>
          </tr>
          <tr runat="server" id="trPInsurancePolicyHolderDOB">
            <td><asp:Label ID="lblPInsurancePolicyHolderDOBText" runat="server" /></td>
            <td><asp:TextBox ID="dcPInsurancePolicyHolderDOB" runat="server" Width="150" /></td>
          </tr>
          <tr runat="server" id="trPInsuranceRelationToPatient">
            <td><asp:Label ID="lblPInsuranceRelationToPatientText" runat="server" /></td>
            <td><asp:TextBox ID="tbxPInsuranceRelationToPatient" runat="server" /></td>
          </tr>
          <tr runat="server" id="trPInsuranceGroupName">
            <td><asp:Label ID="lblPInsuranceGroupNameText" runat="server" /></td>
            <td><asp:TextBox ID="tbxPInsuranceGroupName" runat="server" /></td>
          </tr>
               <tr runat="server" id="trPInsurancePolicyNumber">
            <td><asp:Label ID="lblPInsurancePolicyNumberText" runat="server" /></td>
            <td><asp:TextBox ID="tbxPInsurancePolicyNumber" runat="server" maxlength="50"/></td>
          </tr> 
          <tr runat="server" id="trPInsuranceGroupNumber">
            <td><asp:Label ID="lblPInsuranceGroupNumberText" runat="server" /></td>
            <td><asp:TextBox ID="tbxPInsuranceGroupNumber" runat="server" maxlength="50"/></td>
          </tr>
          <tr runat="server" id="trPSubscriberName">
            <td class="tdLabel"><asp:Label ID="lblPSubscriberNameText" runat="server" /></td>
            <td><asp:TextBox ID="tbxPSubscriberName" runat="server" /></td>
          </tr>		  			
          <tr runat="server" id="trPSubscriberDOB">
            <td class="tdLabel"><asp:Label ID="lblPSubscriberDOBText" runat="server" /></td>
            <td><asp:TextBox ID="dcPSubscriberDOB" runat="server" Width="150" onblur="ValidateDate(this.value, $('#spnPSubscriberDOB'));" />
                <span class="CallOut" id="spnPSubscriberDOB" style="display: none;"><br />* Invalid Date</span>
            </td>
          </tr>              
        </table>
      </td>
    </tr>
  </table>
  <table id="tblSInsurance" runat="server" class="tableWidth">
    <tr>
      <td colspan="3">
        <asp:Label ID="lblSInsuranceText" runat="server" />
      </td>
    </tr>
    <tr runat="server" id="trSInsuranceInNetwork">
        <td colspan="2"><asp:Label ID="lblSInsuranceInNetwork" runat="server"  CssClass="pad-1-Left"/> 
            <asp:DropDownList ID="ddlSInsuranceInNetwork" runat="server" CssClass="margin-10-Left"></asp:DropDownList>
        </td>
    </tr>
    <tr>
      <td style="vertical-align:top" class="TwoCells">
        <table class="tableWidth">
          <tr runat="server" id="trSInsuranceName">
            <td class="tdLabel"><asp:Label ID="lblSInsuranceNameText" runat="server" /></td>
            <td><asp:TextBox ID="tbxSInsuranceName" runat="server" maxlength="50"/></td>
          </tr>
         <tr runat="server" id="trSInsuranceID" class="align-top">
            <td class="tdLabel"><asp:Label ID="lblSInsuranceIDText" runat="server" /></td>
            <td><asp:TextBox ID="tbxSInsuranceID" runat="server" maxlength="20"/>
                <asp:RegularExpressionValidator ID="REVSInsuranceID" ControlToValidate="tbxSInsuranceID" Display="dynamic" runat="server" ErrorMessage="Secondary Insurance ID - Only alphanumeric characters allowed" 
                    CssClass="CallOut" ValidationExpression="^[a-zA-Z0-9]*$">
                </asp:RegularExpressionValidator>
            </td>
          </tr>
          <tr runat="server" id="trSInsuranceType">
            <td class="tdLabel"><asp:Label ID="lblSInsuranceTypeText" runat="server" /></td>
            <td><asp:TextBox ID="tbxSInsuranceType" runat="server" /></td>
          </tr>
          <tr runat="server" id="trSInsuranceAddress1">
            <td><asp:Label ID="lblSInsuranceAddress1Text" runat="server" /></td>
            <td><asp:TextBox ID="tbxSInsuranceAddress1" runat="server" /></td>
          </tr>
          <tr runat="server" id="trSInsuranceAddress2">
            <td><asp:Label ID="lblSInsuranceAddress2Text" runat="server" /></td>
            <td><asp:TextBox ID="tbxSInsuranceAddress2" runat="server" /></td>
          </tr>
          <tr runat="server" id="trSInsuranceCity">
            <td><asp:Label ID="lblSInsuranceCityText" runat="server" /></td>
            <td><asp:TextBox ID="tbxSInsuranceCity" runat="server" /></td>
          </tr>
          <tr runat="server" id="trSInsuranceState">
            <td><asp:Label ID="lblSInsuranceStateText" runat="server" /></td>
            <td><WoundExpert:DropDownList ID="ddlSInsuranceState" runat="server" /></td>
          </tr>
          <tr runat="server" id="trSInsuranceZip">
            <td><asp:Label ID="lblSInsuranceZipText" runat="server" /></td>
            <td><asp:TextBox ID="tbxSInsuranceZip" runat="server" Width="45" MaxLength="5" />&nbsp;&nbsp;<asp:TextBox ID="tbxSInsuranceZip2" runat="server" Width="30" MaxLength="4" /></td>
          </tr>
          <tr runat="server" id="trSInsurancePhone">
            <td><asp:Label ID="lblSInsurancePhone" runat="server" /></td>
            <td>
                (<asp:TextBox ID="tbxSInsurancePhone1" runat="server" MaxLength="3" Width="25" />)<asp:TextBox ID="tbxSInsurancePhone2" runat="server" MaxLength="3" Width="25" />-<asp:TextBox ID="tbxSInsurancePhone3" runat="server" MaxLength="4" Width="35" />
                <asp:CustomValidator ID="cstSecondaryInsurancePhone" runat="server" CssClass="CallOut" ClientIDMode="Static" Enabled="true" ClientValidationFunction="SecondaryInsurancePhoneValidation" ErrorMessage="Secondary Insured Phone Number must be in a valid format: xxx-xxx-xxxx"  Text="*<br />Invalid Phone Number" ValidateEmptyText="true"/> 
            </td>
          </tr>
          <tr runat="server" id="trSInsurancePreferredProvider">
            <td><asp:Label ID="lblSInsurancePreferredProviderText" runat="server" /></td>
            <td><asp:DropDownList ID="ddlSInsurancePreferredProvider" runat="server"></asp:DropDownList></td>
          </tr>
          <tr runat="server" id="trSInsuranceParticipatingStatus">
            <td><asp:Label ID="lblSInsuranceParticipatingStatusText" runat="server" /></td>
            <td><asp:DropDownList ID="ddlSInsuranceParticipatingStatus" runat="server"></asp:DropDownList></td>
          </tr>
           
          <tr runat="server" id="trSInsurancePatientEmployer">
            <td><asp:Label ID="lblSInsurancePatientEmployerText" runat="server" /></td>
            <td><asp:TextBox ID="tbxSInsurancePatientEmployer" runat="server" /></td>
          </tr>
        </table>
      </td>
      <td class="vd">&nbsp;</td>
      <td style="vertical-align:top" class="TwoCells">
        <table class="tableWidth" id="Table2">
          <tr runat="server" id="trSInsuranceNameOfPolicyHolder">
            <td class="tdLabel"><asp:Label ID="lblSInsuranceNameOfPolicyHolderText" runat="server" /></td>
            <td><asp:TextBox ID="tbxSInsuranceNameOfPolicyHolder" runat="server" /></td>
          </tr>
          <tr runat="server" id="trSInsurancePolicyHolderDOB">
            <td><asp:Label ID="lblSInsurancePolicyHolderDOBText" runat="server" /></td>
            <td><asp:TextBox ID="dcSInsurancePolicyHolderDOB" runat="server" Width="150" /></td>
          </tr>
          <tr runat="server" id="trSInsuranceRelationToPatient">
            <td><asp:Label ID="lblSInsuranceRelationToPatientText" runat="server" /></td>
            <td><asp:TextBox ID="tbxSInsuranceRelationToPatient" runat="server" /></td>
          </tr>
          <tr runat="server" id="trSInsuranceGroupName">
            <td><asp:Label ID="lblSInsuranceGroupNameText" runat="server" /></td>
            <td><asp:TextBox ID="tbxSInsuranceGroupName" runat="server" /></td>
          </tr>
              <tr runat="server" id="trSInsurancePolicyNumber">
            <td><asp:Label ID="lblSInsurancePolicyNumberText" runat="server" /></td>
            <td><asp:TextBox ID="tbxSInsurancePolicyNumber" runat="server" maxlength="50"/></td>
          </tr>
          <tr runat="server" id="trSInsuranceGroupNumber">
            <td><asp:Label ID="lblSInsuranceGroupNumberText" runat="server" /></td>
            <td><asp:TextBox ID="tbxSInsuranceGroupNumber" runat="server" maxlength="50"/></td>
          </tr>
          <tr runat="server" id="trSSubscriberName">
            <td class="tdLabel"><asp:Label ID="lblSSubscriberNameText" runat="server" /></td>
            <td><asp:TextBox ID="tbxSSubscriberName" runat="server" /></td>
          </tr>		  			
          <tr runat="server" id="trSSubscriberDOB">
            <td class="tdLabel"><asp:Label ID="lblSSubscriberDOBText" runat="server" /></td>
            <td><asp:TextBox ID="dcSSubscriberDOB" runat="server" Width="150" onblur="ValidateDate(this.value, $('#spnSSubscriberDOB'));" />
                 <span class="CallOut" id="spnSSubscriberDOB" style="display: none;"><br />* Invalid Date</span>
            </td>
          </tr>
            
        </table>
      </td>
    </tr>
  </table>          
   <table id="tblTInsurance" runat="server" class="tableWidth">
    <tr>
      <td colspan="3">
          <asp:Label runat="server" ID="lblTInsuranceText"></asp:Label>
      </td>
    </tr>
    <tr>
      <td style="vertical-align:top" class="TwoCells">
        <table class="tableWidth">
          <tr runat="server" id="trTInsuranceName">
            <td class="tdLabel"><asp:Label ID="lblTInsuranceNameText" runat="server" /></td>
            <td><asp:TextBox ID="tbxTInsuranceName" runat="server" /></td>
          </tr>
          <tr runat="server" id="trTInsuranceType">
            <td><asp:Label ID="lblTInsuranceTypeText" runat="server" /></td>
            <td><asp:TextBox ID="tbxTInsuranceType" runat="server" /></td>
          </tr>
          <tr runat="server" id="trTInsuranceAddress1">
            <td><asp:Label ID="lblTInsuranceAddress1Text" runat="server" /></td>
            <td><asp:TextBox ID="tbxTInsuranceAddress1" runat="server" /></td>
          </tr>
          <tr runat="server" id="trTInsuranceAddress2">
            <td><asp:Label ID="lblTInsuranceAddress2Text" runat="server" /></td>
            <td><asp:TextBox ID="tbxTInsuranceAddress2" runat="server" /></td>
          </tr>
          <tr runat="server" id="trTInsuranceCity">
            <td><asp:Label ID="lblTInsuranceCityText" runat="server" /></td>
            <td><asp:TextBox ID="tbxTInsuranceCity" runat="server" /></td>
          </tr>
          <tr runat="server" id="trTInsuranceState">
            <td><asp:Label ID="lblTInsuranceStateText" runat="server" /></td>
            <td><WoundExpert:DropDownList ID="ddlTInsuranceState" runat="server" /></td>
          </tr>
          <tr runat="server" id="trTInsuranceZip">
            <td><asp:Label ID="lblTInsuranceZipText" runat="server" /></td>
            <td><asp:TextBox ID="tbxTInsuranceZip" runat="server" Width="45" MaxLength="5" />&nbsp;&nbsp;<asp:TextBox ID="tbxTInsuranceZip2" runat="server" Width="30" MaxLength="4" /></td>
          </tr>
          <tr runat="server" id="trTInsurancePhone">
            <td><asp:Label ID="lblTInsurancePhone" runat="server" /></td>
            <td>
                (<asp:TextBox ID="tbxTInsurancePhone1" runat="server" MaxLength="3" Width="25" />)<asp:TextBox ID="tbxTInsurancePhone2" runat="server" MaxLength="3" Width="25" />-<asp:TextBox ID="tbxTInsurancePhone3" runat="server" MaxLength="4" Width="35" />
                <asp:CustomValidator ID="cstTertiaryInsurancePhone" runat="server" CssClass="CallOut" ClientIDMode="Static" Enabled="true" ClientValidationFunction="TertiaryInsurancePhoneValidation" ErrorMessage="Tertiary Insured Phone Number must be in a valid format: xxx-xxx-xxxx"  Text="*<br />Invalid Phone Number" ValidateEmptyText="true"/> 
            </td>
          </tr>
          <tr runat="server" id="trTInsurancePreferredProvider">
            <td><asp:Label ID="lblTInsurancePreferredProviderText" runat="server" /></td>
            <td><asp:DropDownList ID="ddlTInsurancePreferredProvider" runat="server"></asp:DropDownList></td>
          </tr>
          <tr runat="server" id="trTInsuranceParticipatingStatus">
            <td><asp:Label ID="lblTInsuranceParticipatingStatusText" runat="server" /></td>
            <td><asp:DropDownList ID="ddlTInsuranceParticipatingStatus" runat="server"></asp:DropDownList></td>
          </tr>
        </table>
      </td>
      <td class="vd">&nbsp;</td>
      <td style="vertical-align:top" class="TwoCells">
        <table class="tableWidth" id="Table3">
          <tr runat="server" id="trTInsuranceNameOfPolicyHolder">
            <td class="tdLabel"><asp:Label ID="lblTInsuranceNameOfPolicyHolderText" runat="server" /></td>
            <td><asp:TextBox ID="tbxTInsuranceNameOfPolicyHolder" runat="server" /></td>
          </tr>
          <tr runat="server" id="trTInsurancePolicyHolderDOB">
            <td><asp:Label ID="lblTInsurancePolicyHolderDOBText" runat="server" /></td>
            <td><asp:TextBox ID="dcTInsurancePolicyHolderDOB" runat="server" Width="150" /></td>
          </tr>
          <tr runat="server" id="trTInsuranceRelationToPatient">
            <td><asp:Label ID="lblTInsuranceRelationToPatientText" runat="server" /></td>
            <td><asp:TextBox ID="tbxTInsuranceRelationToPatient" runat="server" /></td>
          </tr>
          <tr runat="server" id="trTInsuranceGroupName">
            <td><asp:Label ID="lblTInsuranceGroupNameText" runat="server" /></td>
            <td><asp:TextBox ID="tbxTInsuranceGroupName" runat="server" /></td>
          </tr>
            <tr runat="server" id="trTInsurancePolicyNumber">
                <td><asp:Label ID="lblTInsurancePolicyNumberText" runat="server" /></td>
                <td>    <asp:TextBox ID="tbxTInsurancePolicyNumber" runat="server" /></td>
            </tr>
          <tr runat="server" id="trTInsuranceGroupNumber">
            <td><asp:Label ID="lblTInsuranceGroupNumberText" runat="server" /></td>
            <td><asp:TextBox ID="tbxTInsuranceGroupNumber" runat="server" /></td>
          </tr>
          <tr runat="server" id="trTInsurancePatientEmployer">
            <td><asp:Label ID="lblTInsurancePatientEmployerText" runat="server" /></td>
            <td><asp:TextBox ID="tbxTInsurancePatientEmployer" runat="server" /></td>
          </tr>
        </table>

      </td>
    </tr>
  </table>


</WoundExpert:ContentGroup>
<WoundExpert:ContentGroup ID="cgFacilityInfo" runat="server" CollapsedState="expanded" Collapsible="true" CssClass="cg" BodyCSSClass="cgBodyNoBG" Title="Facility Information">
  <table class="tableWidth">
    <tr>
      <td style="vertical-align:top" class="TwoCells">
        <table class="tableWidth">
          <tr runat="server" id="trFacilityName">
            <td class="tdLabel"><asp:Label ID="lblFacilityNameText" runat="server" /></td>
            <td><asp:TextBox ID="tbxFacilityName" runat="server" MaxLength="100"/></td>
          </tr>
              <tr runat="server" id="trFacilityComponentOfCare">
            <td><asp:Label ID="lblFacilityComponentOfCareText" runat="server" /></td>
            <td><asp:TextBox ID="tbxFacilityComponentOfCare" runat="server" /></td>
          </tr>

             <tr runat="server" id="trFacilityAddress1">
            <td><asp:Label ID="lblFacilityAddress1Text" runat="server" /></td>
            <td><asp:TextBox ID="tbxFacilityAddress1" runat="server" MaxLength="35"/></td>
          </tr>
          <tr runat="server" id="trFacilityAddress2">
            <td><asp:Label ID="lblFacilityAddress2Text" runat="server" /></td>
            <td><asp:TextBox ID="tbxFacilityAddress2" runat="server" MaxLength="35"/></td>
          </tr>
          <tr runat="server" id="trFacilityCity">
            <td><asp:Label ID="lblFacilityCityText" runat="server" /></td>
            <td><asp:TextBox ID="tbxFacilityCity" runat="server" MaxLength="25"/></td>
          </tr>
          <tr runat="server" id="trFacilityState">
            <td><asp:Label ID="lblFacilityStateText" runat="server" /></td>
            <td><WoundExpert:DropDownList ID="ddlFacilityState" runat="server" /></td>
          </tr>
          <tr runat="server" id="trFacilityZip" class="align-top">
            <td><asp:Label ID="lblFacilityZipText" runat="server" /></td>
            <td><asp:TextBox ID="tbxFacilityZip" runat="server" MaxLength="5" Width="45" />&nbsp;&nbsp;<asp:TextBox ID="tbxFacilityZip2" runat="server" MaxLength="4" Width="30" />
                <asp:RegularExpressionValidator ID="valFacilityZip" runat="server" Display="dynamic" ControlToValidate="tbxFacilityZip"
                    ValidationExpression="^\d{5}$" EnableClientScript="true" CssClass="CallOut" Text="*<br />Invalid ZIP Code"
                    ErrorMessage="Facility Zip code must be in format 12345">
                </asp:RegularExpressionValidator>                
           </td>
          </tr>
          <tr runat="server" id="trFacilityMedicaidProviderNumber">
            <td><asp:Label ID="lblFacilityMedicaidProviderNumberText" runat="server" /></td>
            <td><asp:TextBox ID="tbxFacilityMedicaidProviderNumber" runat="server" /></td>
          </tr>
          <tr runat="server" id="trFacilityPlaceOfService">
            <td><asp:Label ID="lblFacilityPlaceOfServiceText" runat="server" /></td>
            <td><asp:DropDownList ID="ddlFacilityPlaceOfService" runat="server" /></td>
          </tr>
          <tr runat="server" id="trFacilityMedicareContractor">
            <td><asp:Label ID="lblFacilityMedicareContractorText" runat="server" /></td>
            <td>
              <asp:TextBox ID="tbxFacilityMedicareContractor" runat="server" />
              <br />
              <asp:Label class="CallOut" ID="lblFacilityMedicareContractorWarning" runat="server" />
            </td>
          </tr>
        </table>
      </td>
      <td class="vd">&nbsp;</td>
      <td style="vertical-align:top" class="TwoCells">
        <table class="tableWidth">
            <tr runat="server" id="trFacilityPhone">
            <td class="tdLabel"><asp:Label ID="lblFacilityPhoneText" runat="server" /></td>
            <td>(<asp:TextBox ID="tbxFacilityPhone1" runat="server" MaxLength="3" Width="25" />)<asp:TextBox ID="tbxFacilityPhone2" runat="server" MaxLength="3" Width="25" />-<asp:TextBox ID="tbxFacilityPhone3" runat="server" MaxLength="4" Width="35" />
                <asp:CustomValidator ID="cstFacilityPhone" runat="server" CssClass="CallOut" ClientIDMode="Static" Enabled="true" ClientValidationFunction="FacilityPhoneValidation" ErrorMessage="Facility Phone Number must be in a valid format: xxx-xxx-xxxx"  Text="*<br />Invalid Phone Number" ValidateEmptyText="true"/> 
            </td>
          </tr>
          <tr runat="server" id="trFacilityFax">
            <td><asp:Label ID="lblFacilityFaxText" runat="server" /></td>
            <td>(<asp:TextBox ID="tbxFacilityFax1" runat="server" MaxLength="3" Width="25" />)<asp:TextBox ID="tbxFacilityFax2" runat="server" MaxLength="3" Width="25" />-<asp:TextBox ID="tbxFacilityFax3" runat="server" MaxLength="4" Width="35" />
                <asp:CustomValidator ID="cstFacilityFax" runat="server" CssClass="CallOut" ClientIDMode="Static" Enabled="true" ClientValidationFunction="FacilityFaxValidation" ErrorMessage="Facility Fax Number must be in a valid format: xxx-xxx-xxxx"  Text="*<br />Invalid Fax Number" ValidateEmptyText="true"/>
            </td>
          </tr>
              <tr runat="server" id="trFacilityNPI">
            <td class="validation-Text"><asp:Label ID="lblFacilityNPIText" runat="server" /></td>
            <td><asp:TextBox ID="tbxFacilityNPI" runat="server" maxlength="10" Width="140"/>
                <asp:CustomValidator ID="cstFacilityNPIVal" runat="server" CssClass="CallOut display-none" ClientIDMode="Static" Enabled="true" ClientValidationFunction="ValidateNPI" 
                                     ErrorMessage="The Facility NPI field must be numeric and exactly contain 10 digits" Text="*<br/>The Facility NPI field must be numeric and exactly contain 10 digits"  ValidateEmptyText="true"/>
                <asp:CustomValidator ID="cstFacilityNPIValidation" runat="server" CssClass="CallOut display-none" ClientIDMode="Static" Enabled="true" ClientValidationFunction="CheckFacilityNPI" 
                                     ErrorMessage="Invalid Facility NPI Number" Text="*<br/>Invalid Facility NPI Number"  ValidateEmptyText="false"/>
            </td>
          </tr>
              <tr runat="server" id="trFacilityTaxID" class="align-top">
            <td><asp:Label ID="lblFacilityTaxIDText" runat="server" /></td>
            <td><asp:TextBox ID="tbxFacilityTaxID" runat="server" MaxLength="50"/>
                 <asp:RegularExpressionValidator ID="REVFacilityTaxID" ControlToValidate="tbxFacilityTaxID" Display="dynamic" runat="server" ErrorMessage="Invalid Facility Tax ID" 
                     CssClass="CallOut" ValidationExpression="^\d+$" Text="<br />Invalid Facility Tax ID"  >
                </asp:RegularExpressionValidator>
            </td>
          </tr>
          <tr runat="server" id="trContactName">
            <td><asp:Label ID="lblContactNameText" runat="server" /></td>
            <td><asp:TextBox ID="tbxContactName" runat="server" /></td>
          </tr>
          <tr runat="server" id="trFacilityContactName">
            <td><asp:Label ID="lblFacilityContactNameText" runat="server" /></td>
            <td><asp:TextBox ID="tbxFacilityContactName" runat="server" /></td>
          </tr>
            <tr runat="server" id="trFacilityContactPhone">
            <td><asp:Label ID="lblFacilityContactPhoneText" runat="server" /></td>
            <td>(<asp:TextBox ID="tbxFacilityContactPhone1" runat="server" MaxLength="3" Width="25" />)<asp:TextBox ID="tbxFacilityContactPhone2" runat="server" MaxLength="3" Width="25" />-<asp:TextBox ID="tbxFacilityContactPhone3" runat="server" MaxLength="4" Width="35" />
                <asp:CustomValidator ID="cstFacilityContactPhone" runat="server" CssClass="CallOut" ClientIDMode="Static" Enabled="true" ClientValidationFunction="FacilityContactPhoneValidation" ErrorMessage="Facility Contact Phone Number must be in a valid format: xxx-xxx-xxxx"  Text="*<br />Invalid Phone Number" ValidateEmptyText="true"/>
            </td>
          </tr>
          <tr runat="server" id="trFacilityContactFax">
             <td><asp:Label ID="lblFacilityContactFaxText" runat="server" /></td>
             <td>(<asp:TextBox ID="tbxFacilityContactFax1" runat="server" MaxLength="3" Width="25" />)<asp:TextBox ID="tbxFacilityContactFax2" runat="server" MaxLength="3" Width="25" />-<asp:TextBox ID="tbxFacilityContactFax3" runat="server" MaxLength="4" Width="35" />
                  <asp:CustomValidator ID="cstFacilityContactFax" runat="server" CssClass="CallOut" ClientIDMode="Static" Enabled="true" ClientValidationFunction="FacilityContactFaxValidation" ErrorMessage="Facility Contact Fax Number must be in a valid format: xxx-xxx-xxxx"  Text="*<br />Invalid Fax Number" ValidateEmptyText="true"/>
             </td>
          </tr>
          <tr runat="server" id="trContactEmail">
            <td><asp:Label ID="lblContactEmailText" runat="server" /></td>
            <td><asp:TextBox ID="tbxContactEmail" runat="server" />
                <WoundExpert:EmailValidator ID="regexContactEmailAddress" runat="server" ControlToValidate="tbxContactEmail" CssClass="CallOut" Display="Dynamic" Text="Facility Contact Email must be a valid email" ErrorMessage="Facility Contact Email must be a valid email" />
            </td>
          </tr>
              <tr runat="server" id="trFacilityCustomerAccount">
            <td><asp:Label ID="lblFacilityCustomerAccountText" runat="server" /></td>
            <td><asp:TextBox ID="TbxFacilityCustomerAccount" runat="server" /></td>
          </tr>
          <tr runat="server" id="trFacilityTreatmentSetting">
            <td><asp:Label ID="lblFacilityTreatmentSettingText" runat="server" /></td>
            <td><WoundExpert:DropDownList ID="ddlFacilityTreatmentSetting" runat="server" style="width:145px"/></td>
          </tr>
            <tr runat="server" id="trFacilityTreatmentSettingOther">
                <td><asp:Label runat="server" id="lblFacilityTreatmentSettingOtherText"></asp:Label></td>
                <td><asp:TextBox runat="server" id="tbxFacilityTreatmentSettingOther"></asp:TextBox></td>
            </tr>
          <tr runat="server" id="trFacilityAdministrator">
            <td><asp:Label ID="lblFacilityAdministratorText" runat="server" /></td>
            <td><asp:TextBox ID="tbxFacilityAdministrator" runat="server" /></td>
          </tr>
           <tr runat="server" id="trFacilityPTAN" class="align-top">
            <td><asp:Label ID="lblFacilityPTANText" runat="server" /></td>
            <td><asp:TextBox ID="tbxFacilityPTAN" runat="server" maxlength="20"/>
                <asp:RegularExpressionValidator ID="REVFacilityPTAN" ControlToValidate="tbxFacilityPTAN" Display="dynamic" runat="server" ErrorMessage="Facility PTAN - Only alphanumeric characters allowed" 
                    CssClass="CallOut" ValidationExpression="^[a-zA-Z0-9]*$">
                </asp:RegularExpressionValidator>
            </td>
          </tr>
          <tr runat="server" id="trFacilityPreferredContactMethod">
            <td><asp:Label ID="lblFacilityPreferredContactMethod" runat="server" /></td>
            <td><asp:DropDownList ID="ddlFacilityPreferredContactMethod" runat="server" /></td>
          </tr>
        </table>
      </td>
    </tr>
  </table>
  <br />
  <asp:Label ID="lblAddressWarning" runat="server" class="CallOut"></asp:Label>
</WoundExpert:ContentGroup>
<WoundExpert:ContentGroup ID="cgPhysicianInfo" runat="server" CollapsedState="expanded" Collapsible="true" CssClass="cg" BodyCSSClass="cgBodyNoBG" Title="Physician Information">
  <table id="tblPhysician" class="tableWidth">
    <tr>
      <td style="vertical-align:top" class="TwoCells">
        <table class="tableWidth">
          <tr runat="server" id="trPhysicianTitle">
            <td class="tdLabel"><asp:Label ID="lblPhysicianTitleText" runat="server" /></td>
            <td><asp:TextBox ID="tbxPhysicianTitle" runat="server" /></td>
          </tr>
          <tr runat="server" id="trPhysicianName">
            <td class="tdLabel"><asp:Label ID="lblPhysicianNameText" runat="server" /></td>
            <td><asp:TextBox ID="tbxPhysicianName" runat="server" MaxLength="75"/></td>
          </tr>
          <tr runat="server" id="trPhysicianSpeciality">
            <td><asp:Label ID="lblPhysicianSpecialityText" runat="server" /></td>
            <td><asp:TextBox ID="tbxPhysicianSpeciality" runat="server" /></td>
          </tr>
          <tr runat="server" id="trPhysicianNPI">
            <td class="validation-Text"><asp:Label ID="lblPhysicianNPIText" runat="server" /></td>
            <td><asp:TextBox ID="tbxPhysicianNPI" runat="server" MaxLength="10" Width="140"/>
                 <asp:CustomValidator ID="cstPhysicianNPIVal" runat="server" CssClass="CallOut display-none" ClientIDMode="Static" Enabled="true" ClientValidationFunction="ValidatePhysicianNPI" 
                                     ErrorMessage="The Physician NPI field must be numeric and exactly contain 10 digits" Text="*<br/>The Physician NPI field must be numeric and exactly contain 10 digits"  ValidateEmptyText="true"/>
                <asp:CustomValidator ID="cstPhysicianNPIValidation" runat="server" CssClass="CallOut display-none" ClientIDMode="Static" Enabled="true" ClientValidationFunction="CheckPhysicianNPI" 
                                     ErrorMessage="Invalid Physician NPI Number" Text="*<br/>Invalid Physician NPI Number"  ValidateEmptyText="false"/>
                
            </td>
          </tr>
          <tr runat="server" id="trPhysicianTaxID" class="align-top">
            <td><asp:Label ID="lblPhysicianTaxIDText" runat="server" /></td>
            <td><asp:TextBox ID="tbxPhysicianTaxID" runat="server" />
                 <asp:RegularExpressionValidator ID="REVPhysicianTaxID" ControlToValidate="tbxPhysicianTaxID" Display="dynamic" runat="server" ErrorMessage="Invalid Physician Tax ID" 
                     CssClass="CallOut" ValidationExpression="^\d+$" Text="Invalid Physician Tax ID">
                </asp:RegularExpressionValidator>
            </td>
          </tr>
          <tr runat="server" id="trPhysicianPhone">
            <td><asp:Label ID="lblPhysicianPhoneText" runat="server" /></td>
            <td>(<asp:TextBox ID="tbxPhysicianPhone1" runat="server" MaxLength="3" Width="25" />)<asp:TextBox ID="tbxPhysicianPhone2" runat="server" MaxLength="3" Width="25" />-<asp:TextBox ID="tbxPhysicianPhone3" runat="server" MaxLength="4" Width="35" />
                <asp:CustomValidator ID="cstPhysicianPhone" runat="server" CssClass="CallOut" ClientIDMode="Static" Enabled="true" ClientValidationFunction="PhysicianPhoneValidation" ErrorMessage="Physician Phone Number must be in a valid format: xxx-xxx-xxxx"  Text="*<br />Invalid Phone Number" ValidateEmptyText="true"/> 
            </td>
          </tr>
          <tr runat="server" id="trPhysicianEmail">
            <td><asp:Label ID="lblPhysicianEmailText" runat="server" /></td>
            <td><asp:TextBox ID="tbxPhysicianEmail" runat="server" /></td>
          </tr>
          <tr runat="server" id="trPhysicianPTAN" class="align-top">
            <td><asp:Label ID="lblPhysicianPTANText" runat="server" /></td>
            <td><asp:TextBox ID="tbxPhysicianPTAN" runat="server" maxlength="20"/>
                 <asp:RegularExpressionValidator ID="REVPhysicianPTAN" ControlToValidate="tbxPhysicianPTAN" Display="dynamic" runat="server" ErrorMessage="Physician PTAN - Only alphanumeric characters allowed" 
                     CssClass="CallOut" ValidationExpression="^[a-zA-Z0-9]*$">
                </asp:RegularExpressionValidator>
            </td>
          </tr>
		   <tr runat="server" id="trMedicarePTAN" class="align-top">
            <td><asp:Label ID="lblMedicarePTANText" runat="server" /></td>
            <td><asp:TextBox ID="tbxMedicarePTAN" runat="server" maxlength="20"/>
                 <asp:RegularExpressionValidator ID="REVMedicarePTAN" ControlToValidate="tbxMedicarePTAN" Display="dynamic" runat="server" ErrorMessage="Medicare PTAN - Only alphanumeric characters allowed" 
                     CssClass="CallOut" ValidationExpression="^[a-zA-Z0-9]*$">
                </asp:RegularExpressionValidator>
            </td>
          </tr>
        </table>
      </td>
      <td class="vd" runat="server" id="tdPhysicianVD">&nbsp;</td>
      <td style="vertical-align:top" class="TwoCells">
        <table class="tableWidth">
          <tr runat="server" id="trPhysicianAddress1">
            <td class="tdLabel"><asp:Label ID="lblPhysicianAddress1Text" runat="server" /></td>
            <td><asp:TextBox ID="tbxPhysicianAddress1" runat="server" /></td>
          </tr>
          <tr runat="server" id="trPhysicianAddress2">
            <td><asp:Label ID="lblPhysicianAddress2Text" runat="server" /></td>
            <td><asp:TextBox ID="tbxPhysicianAddress2" runat="server" /></td>
          </tr>
          <tr runat="server" id="trPhysicianCity">
            <td><asp:Label ID="lblPhysicianCityText" runat="server" /></td>
            <td><asp:TextBox ID="tbxPhysicianCity" runat="server" /></td>
          </tr>
          <tr runat="server" id="trPhysicianState">
            <td><asp:Label ID="lblPhysicianStateText" runat="server" /></td>
            <td><WoundExpert:DropDownList ID="ddlPhysicianState" runat="server" /></td>
          </tr>
          <tr runat="server" id="trPhysicianZip" class="align-top">
            <td><asp:Label ID="lblPhysicianZipText" runat="server" /></td>
            <td><asp:TextBox ID="tbxPhysicianZip" runat="server" MaxLength="5" Width="45" />&nbsp;&nbsp;<asp:TextBox ID="tbxPhysicianZip2" runat="server" MaxLength="4" Width="30" />
                <asp:RegularExpressionValidator ID="valPhysicianZip" runat="server" Display="dynamic" ControlToValidate="tbxPhysicianZip"
                    ValidationExpression="^\d{5}$" EnableClientScript="true" CssClass="CallOut" Text="*<br />Invalid ZIP Code"
                    ErrorMessage="Physician Zip code must be in format 12345">
                </asp:RegularExpressionValidator>                
            </td>
          </tr>
          <tr runat="server" id="trPhysicianFax">
            <td class="tdLabel"><asp:Label ID="lblPhysicianFaxText" runat="server" /></td>
            <td>
                (<asp:TextBox ID="tbxPhysicianFax1" runat="server" MaxLength="3" Width="25" />)<asp:TextBox ID="tbxPhysicianFax2" runat="server" MaxLength="3" Width="25" />-<asp:TextBox ID="tbxPhysicianFax3" runat="server" MaxLength="4" Width="35" />
                <asp:CustomValidator ID="cstPhysicianFax" runat="server" CssClass="CallOut" ClientIDMode="Static" Enabled="true" ClientValidationFunction="PhysicianFaxValidation" ErrorMessage="Physician Fax Number must be in a valid format: xxx-xxx-xxxx"  Text="*<br />Invalid Fax Number" ValidateEmptyText="true"/> 
            </td>
          </tr>
          <tr runat="server" id="trPrimaryCarePhysicianName" visible="false">
            <td>
                <asp:Label ID="lblPrimaryCarePhysicianNameTxt" runat="server" />
            </td>
            <td>
                <asp:TextBox ID="TbxPrimaryCarePhysicianName" runat="server" />
            </td>
          </tr>
          <tr runat="server" id="trPrimaryCarePhysicianPhone" visible="false">
            <td class="display-inherit">
                <asp:Label ID="lblPrimaryCarePhysicianPhoneTxt" runat="server" />
            </td>
            <td>
                (<asp:TextBox ID="tbxPrimaryCarePhysicianPhone1" runat="server" MaxLength="3" Width="25" />)<asp:TextBox ID="tbxPrimaryCarePhysicianPhone2" runat="server" MaxLength="3" Width="25" />-<asp:TextBox ID="tbxPrimaryCarePhysicianPhone3" runat="server" MaxLength="4" Width="35" />
                <asp:CustomValidator ID="CustomValidator2" runat="server" CssClass="CallOut" ClientIDMode="Static" Enabled="true" ClientValidationFunction="PrimaryCarePhysicianPhoneValidation" ErrorMessage="Primary Care Physician Phone Number must be in a valid format: xxx-xxx-xxxx" Text="*<br />Invalid Phone Number" ValidateEmptyText="true" />
            </td>
          </tr>
           <tr runat="server" id="trPhysicianContactPerson">
            <td><asp:Label ID="lblPhysicianContactPersonText" runat="server" /></td>
            <td><asp:TextBox ID="tbxPhysicianContactPerson" runat="server" /></td>
          </tr>
		  <tr runat="server" id="trPhysicianContactEmail" class="align-top">
            <td><asp:Label ID="lblPhysicianContactEmailText" runat="server" /></td>
            <td><asp:TextBox ID="tbxPhysicianContactEmail" runat="server" />
                <WoundExpert:EmailValidator ID="regexEmailAddress" runat="server" ControlToValidate="tbxPhysicianContactEmail" CssClass="CallOut" Display="Dynamic" Text="Physician Contact Email must be a valid email" ErrorMessage="Physician Contact Email must be a valid email" />
            </td>
          </tr>
		  <tr runat="server" id="trPhysicianContactFax" class="align-top">
            <td><asp:Label ID="lblPhysicianContactFaxText" runat="server" /></td>
            <td>(<asp:TextBox ID="tbxPhysicianContactFax1" runat="server" MaxLength="3" Width="25" />)<asp:TextBox ID="tbxPhysicianContactFax2" runat="server" MaxLength="3" Width="25" />-<asp:TextBox ID="tbxPhysicianContactFax3" runat="server" MaxLength="4" Width="35" />
                <asp:CustomValidator ID="cstPhysicianContactFax" runat="server" CssClass="CallOut" ClientIDMode="Static" Enabled="true" ClientValidationFunction="PhysicianContactFaxValidation" ErrorMessage="Physician Contact Fax Number must be in a valid format: xxx-xxx-xxxx"  Text="*<br />Invalid Fax Number" ValidateEmptyText="true"/>
            </td>
          </tr>
        </table>
      </td>
    </tr>
  </table>
</WoundExpert:ContentGroup>

<WoundExpert:ContentGroup ID="cgResearchInformation" runat="server" CollapsedState="expanded" Collapsible="true" CssClass="cg" BodyCSSClass="cgBodyNoBG" Title="Research Information">
  <table id="tblResearchInformation" runat="server" class="tableWidth">
    <tr>
      <td style="vertical-align:top" class="TwoCells">
        <table class="tableWidth">
            <tr runat="server" id="trProductSelection">
                <td><asp:Label ID="lblProductSelectionText" runat="server" /></td>
                <td><WoundExpert:DropDownList ID="ddlProductSelection" runat="server" /></td>
            </tr>
            <tr runat="server" id="trDiagnosisCodes">
                <td><asp:Label ID="lblDiagnosisCodesText" runat="server" /></td>
                <td><WoundExpert:CheckBoxList runat="server" id="chkDiagnosisCodes" TextAlign="Right" ClientIDMode="Static" RepeatLayout="Table"></WoundExpert:CheckBoxList></td>
            </tr>
            <tr runat="server" id="trApplicationCodes">
                <td style="vertical-align:top;"><asp:Label ID="lblApplicationCodesText" runat="server" /></td>
                <td>
                    <table style="vertical-align:top;" >
                        <tr>
                            <td style="padding-right:10px;">
                                <asp:Checkbox runat="server" id="chkAppCode_15271"></asp:Checkbox><asp:Label runat="server" id="lblAppCode_15271Text"></asp:Label><br />
                                <asp:Checkbox runat="server" id="chkAppCode_15272"></asp:Checkbox><asp:Label runat="server" id="lblAppCode_15272Text"></asp:Label><br />
                                <asp:Checkbox runat="server" id="chkAppCode_15273"></asp:Checkbox><asp:Label runat="server" id="lblAppCode_15273Text"></asp:Label><br />
                                <asp:Checkbox runat="server" id="chkAppCode_15274"></asp:Checkbox><asp:Label runat="server" id="lblAppCode_15274Text"></asp:Label>
                            </td>
                            <td>
                                <asp:Checkbox runat="server" id="chkAppCode_15275"></asp:Checkbox><asp:Label runat="server" id="lblAppCode_15275Text"></asp:Label><br />
                                <asp:Checkbox runat="server" id="chkAppCode_15276"></asp:Checkbox><asp:Label runat="server" id="lblAppCode_15276Text"></asp:Label><br />
                                <asp:Checkbox runat="server" id="chkAppCode_15277"></asp:Checkbox><asp:Label runat="server" id="lblAppCode_15277Text"></asp:Label><br />
                                <asp:Checkbox runat="server" id="chkAppCode_15278"></asp:Checkbox><asp:Label runat="server" id="lblAppCode_15278Text"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
           
            </table>
        </td>
        <td class="vd">&nbsp;</td>
        <td style="vertical-align:top" class="TwoCells">
            <table class="tableWidth">
                <tr runat="server" id="trTreatmentStartDate">
                    <td><asp:Label ID="lblTreatmentStartDateText" runat="server" /></td>
                    <td>
                        <WoundExpert:Textbox ID="dcTreatmentStartDate" runat="server" Width="150" onblur="ValidateDate(this.value, $('#spnTreatmentStartDateError')); VerifyDateIsFutureDate(this.value, $('#spnTreatmentStartDateError'));" />
                        <span class="CallOut" id="spnTreatmentStartDateError" style="display: none;"><br />* Invalid Date</span>
                        <span class="CallOut" id="spnTreatmentStartDateFutureError" style="display:none;"><br />* Must be at least 1 day after the current visit date</span>
                    </td>
                </tr>
                <tr runat="server" id="trFrequency">
                    <td><asp:Label ID="lblFrequencyText" runat="server" /></td>
                    <td><WoundExpert:DropDownList ID="ddlFrequency" runat="server" /></td>
                </tr>
                <tr runat="server" id="trNumberOfApplications">
                    <td><asp:Label ID="lblNumberOfApplicationsText" runat="server" /></td>
                    <td><WoundExpert:DropDownList ID="ddlNumberOfApplications" runat="server" /></td>
                </tr>
            </table>
        </td>
        </tr>
    </table>
    <!--research section -->
<div id="divResearchWounds" runat="server">
    <div id="divResearchWoundsHeader" runat="server">
        <asp:Label runat="server" ID="ResearchWoundsQuickViewHeader"></asp:Label>
    </div>
    <table class="padLeft padTop" id="tblResearchWounds" runat="server">
      <tr id="trResearchWounds" runat="server">
        <td>
            <div id="divResearchWoundInfo" style="display: none; width: 600px; border: solid 2px #00238a;">
              <WoundExpert:ContentGroup ID="cgResearchWoundInfo" runat="server" Collapsible="false" Title="Wound Information" CssClass="cgSkinSub" BodyCSSClass="cgBodyNoBG">
                <asp:Repeater runat='server' id='rptResearchWoundInfo' OnItemDataBound="rptResearchWoundInfo_ItemDataBound">
                  <HeaderTemplate>
                    <table id="tblResearchWoundInfo" style="width: 580px; margin-left: auto; margin-right: auto;" cellpadding="0" cellspacing="0">
                  </HeaderTemplate>
                  <ItemTemplate>
                  <tr id='trResearchWound' runat='server'>
                    <td>
                      <table class="tableWidth" cellpadding="3" cellspacing="0">            
                        <asp:HiddenField runat='server' ID='hdnResearchWoundDocumentID' />
                        <asp:HiddenField runat="server" ID="hdnResearchWoundNumber" />
                        <asp:HiddenField runat="server" ID="hdnResearchWoundType" />
                        <asp:HiddenField runat="server" ID="hdnResearchWoundLocation" />
                        <tr>
                          <td colspan='2' width='100%'>
                            <br />
                            <h2 class="fakeContentGroupTitle"><asp:Label runat='server' ID='lblResearchWoundName' /></h2>
                          </td>
                        </tr>
                        <tr id="TrResearch0" runat='server'>
                          <td><asp:Label ID="lblDurationOfResearchWoundTxt" runat="server" /></td>
                          <td>
                            <asp:Label runat='server' ID='lblDurationOfResearchWound' />
                            <asp:HiddenField runat='server' ID='hdnDurationOfResearchWound' />
                          </td>
                        </tr>
                        <tr id="TrResearch1" runat='server'>
                          <td><asp:Label ID="lblResultOfResearchAccidentTxt" runat="server" /></td>
                          <td>
                            <asp:Label runat='server' ID='lblResultOfResearchAccident' />
                            <asp:HiddenField runat='server' ID='hdnResultOfResearchAccident' />
                          </td>
                        </tr>
                        <tr id="TrResearch2" runat='server'>
                          <td><asp:Label ID="lblDateOfResearchAccidentTxt" runat="server" /></td>
                          <td>
                            <asp:Label runat='server' ID='lblDateOfResearchAccident' />
                            <asp:HiddenField runat='server' ID='hdnDateOfResearchAccident' />
                          </td>
                        </tr>
                        <tr id="TrResearch3" runat='server'>
                          <td><asp:Label ID="lblResearchAccidentTypeTxt" runat="server" /></td>
                          <td>
                            <asp:Label runat='server' ID='lblResearchAccidentType' />
                            <asp:HiddenField runat='server' ID='hdnResearchAccidentType' />
                          </td>
                        </tr>
                        <tr id="TrResearch4" runat='server'>
                          <td><asp:Label ID="lblResearchResponsiblePartyTxt" runat="server" /></td>
                          <td>
                            <asp:Label runat='server' ID='lblResearchResponsibleParty' />
                            <asp:HiddenField runat='server' ID='hdnResearchResponsibleParty' />
                          </td>
                        </tr>
                       <tr id="TrResearch5" runat='server'>
                          <td><asp:Label ID="lblResearchLengthTxt" runat="server" /></td>
                          <td>
                            <asp:Label runat='server' ID='lblResearchLength' />
                              <asp:HiddenField runat='server' ID='hdnResearchLength' />
                          </td>
                        </tr>
                       <tr id="TrResearch6" runat='server'>
                          <td><asp:Label ID="lblResearchWidthTxt" runat="server" /></td>
                          <td>
                            <asp:Label runat='server' ID='lblResearchWidth' />
                              <asp:HiddenField runat='server' ID='hdnResearchWidth' />
                          </td>
                        </tr>
                       <tr id="TrResearch7" runat='server'>
                          <td><asp:Label ID="lblResearchDepthTxt" runat="server" /></td>
                          <td>
                            <asp:Label runat='server' ID='lblResearchDepth' />
                              <asp:HiddenField runat='server' ID='hdnResearchDepth' />
                          </td>
                        </tr>
                       <tr id="TrResearch8" runat='server'>
                          <td><asp:Label ID="lblResearchGradeStageThicknessTxt" runat="server" /></td>
                          <td>
                            <asp:Label runat='server' ID='lblResearchGradeStageThickness' />
                              <asp:HiddenField runat='server' ID='hdnResearchGradeStageThickness' />
                          </td>
                        </tr>
                        <tr id="TrResearch9" runat='server'>
                          <td><asp:Label ID="lblResearchExudateAmountTxt" runat="server" /></td>
                          <td>
                            <asp:Label runat='server' ID='lblResearchExudateAmount' />
                            <asp:HiddenField runat='server' ID='hdnResearchExudateAmount' />
                          </td>
                        </tr>
                        <tr id="TrResearch10" runat='server'>
                          <td><asp:Label ID="lblResearchTunnelingTxt" runat="server" /></td>
                          <td>
                            <asp:Label runat='server' ID='lblResearchTunneling' />
                            <asp:HiddenField runat='server' ID='hdnResearchTunneling' />
                          </td>
                        </tr>
                        <tr id="TrResearch11" runat='server'>
                          <td><asp:Label ID="lblResearchUnderminingTxt" runat="server" /></td>
                          <td>
                            <asp:Label runat='server' ID='lblResearchUndermining' />
                            <asp:HiddenField runat='server' ID='hdnResearchUndermining' />
                          </td>
                        </tr>
                        <tr id="TrResearch12" runat='server'>
                          <td><asp:Label ID="lblResearchDebridementPerformedTxt" runat="server" /></td>
                          <td>
                            <asp:Label runat='server' ID='lblResearchDebridementPerformed' />
                            <asp:HiddenField runat='server' ID='hdnResearchDebridementPerformed' />
                          </td>
                        </tr>
                        <tr id="TrResearch13" runat='server'>
                          <td><asp:Label ID="lblResearchDebridementTypeTxt" runat="server" /></td>
                          <td>
                            <asp:Label runat='server' ID='lblResearchDebridementType' />
                            <asp:HiddenField runat='server' ID='hdnResearchDebridementType' />
                          </td>
                        </tr>
                        <tr id="TrResearch14" runat='server'>
                          <td><asp:Label ID="lblResearchDebridementDateTxt" runat="server" /></td>
                          <td>
                            <asp:Label runat='server' ID='lblResearchDebridementDate' />
                            <asp:HiddenField runat='server' ID='hdnResearchDebridementDate' />
                          </td>
                        </tr>
                        <tr id="TrResearch15" runat='server'>
                          <td colspan="2">
                            <asp:HiddenField runat='server' ID='hdnResearchTunnelingList' />
                            <asp:HiddenField runat='server' ID='hdnResearchUnderminingList' />
                          </td>
                        </tr>
                      </table>
                    </td>
                  </tr>
                  </ItemTemplate>
                  <FooterTemplate>
                      <div class="PopUpFooter">
                        <tr style="text-align: center;">
                            <td>
                                <a href="javascript:void(null);" onclick="CloseCenteredDiv('divResearchWoundInfo');" ><img src="../images/btn_close_large.gif" alt="Close" /></a>
                            </td>
                        </tr>
                      </div>
                    </table>
                  </FooterTemplate>
                </asp:Repeater>
              </WoundExpert:ContentGroup>
              
          </div>

          <asp:Repeater ID='rptResearchWoundListDiv' runat='server' OnItemDataBound="rptResearchWoundListDiv_ItemDataBound">
            <HeaderTemplate>
              <table id="tblResearchWoundList" class="tableWidth" style="table-layout:fixed" cellpadding="0" cellspacing="0"> 
                
            </HeaderTemplate>
            <ItemTemplate>
                <tr valign="top">
                  <%# Container.ItemIndex % 3 == 0 && Container.ItemIndex > 0 ? "</tr><tr valign=\"top\">" : string.Empty%>
                      <td id="TdResearch1" style="text-align:left; vertical-align:top;padding-top:0px;" runat="server">
                          <input type='checkbox' ID='chkResearchWound' runat='server'/>
                          <a href='javascript:void(null);' id='lnkShowResearchWound' runat='server'><asp:Label ID='lblResearchWound' runat="server"/></a>
                          <asp:Label ID='lblTheraSkinResearchWound' runat="server"/>
                      </td>
                </tr>
            </ItemTemplate>  
            <FooterTemplate>
                
              </table>
            </FooterTemplate>    
          </asp:Repeater>
        </td>
      </tr>
    </table>
    <div id="divBreaktblResearchWounds" runat="server"><br /></div>
  <div runat="server" id="divICDResearchCodes">
  <asp:Label runat="server" id="lblICDResearchText"></asp:Label>
  <table id="tblICD9ResearchCodes" runat="Server" class="tableWidth" style="padding-left:25px;">
      <tr id="trICD9ResearchCodesHeaderRow2" runat="server" header="true" >
          <td width="15%" align="left">
              <b><u><asp:Label ID="lblICD9ResearchCode" runat="server" /></u></b>
          </td>
          <td width="75%" align="left">
              <b><u><asp:Label ID="lblICD9ResearchDescription" runat="server" /></u></b>
          </td>
      </tr>
  </table>
<div runat="server" id="divIC10CodeSelectAll">
    <br />
    <WoundExpert:CheckBox ID="chkICD10CodeSelectAll" runat="server" onclick="ChkUpdateSuggested(this);"></WoundExpert:CheckBox>
</div>
  <table id="tblICD10ResearchCodes" runat="Server" class="tableWidth" visible="false" style="padding-left:25px;">
      <tr id="trICD10ResearchCodesWarning" runat="server" visible="false">
        <td colspan="2">
          <asp:Label ID="lblICD10ResearchCodesWarning" runat="server" />
        </td>
      </tr>
      <tr id="trICD10ResearchCodesHeaderRow2" runat="server" header="true">
          <td width="15%" align="left">
              <b><u><asp:Label ID="lblICD10ResearchCode" runat="server" /></u></b>
          </td>
          <td width="75%" align="left">
              <b><u><asp:Label ID="lblICD10ResearchDescription" runat="server" /></u></b>
          </td>
      </tr>
  </table>
      <asp:CustomValidator ID="cstICD10Codes" ErrorMessage=""
         ClientValidationFunction="ValidateICD10CheckBoxList" runat="server" 
          CssClass="CallOut" ClientIDMode="Static" Enabled="false" />
</div>
</div>

</WoundExpert:ContentGroup>  

<WoundExpert:ContentGroup ID="cgWoundList" runat="server" Collapsible="true" Title="Wound Information" CssClass="cg" BodyCSSClass="cgBodyNoBG cgWoundList">


    <div id="divWoundInformationHeader" runat="server">
        <asp:Label runat="server" ID="lblWoundInformationHeader"></asp:Label>
    </div>
    <table class="padLeft padTop tableWidth" id="tblWoundInformationWound" runat="server">
      <tr id="trWoundInformationWound" runat="server">
        <td>
            <div id="divWoundInformationWoundList" style="display: none; width: 600px; border: solid 2px #00238a;">
                <WoundExpert:ContentGroup ID="ContentGroup1" runat="server" Collapsible="false" Title="Wound Information" CssClass="cgSkinSub" BodyCSSClass="cgBodyNoBG">
                    <asp:Repeater runat='server' id='rptWoundInformation' OnItemDataBound="rptWoundInformation_ItemDataBound">
                  <HeaderTemplate>
                    <table id="tblWoundInfo" style="width: 580px; margin-left: auto; margin-right: auto;" cellpadding="0" cellspacing="0">
                  </HeaderTemplate>
                  <ItemTemplate>
                  <tr id='trWound' runat='server'>
                    <td>
                      <table class="tableWidth" cellpadding="3" cellspacing="0">            
                        <asp:HiddenField runat='server' ID='hdnWoundDocumentID' />
                        <asp:HiddenField runat="server" ID="hdnWoundNumber" />
                        <asp:HiddenField runat="server" ID="hdnWoundType" />
                        <asp:HiddenField runat="server" ID="hdnWoundLocation" />
                        <tr>
                          <td colspan='2' width='100%'>
                            <br />
                            <h2 class="fakeContentGroupTitle"><asp:Label runat='server' ID='lblWoundName' /></h2>
                          </td>
                        </tr>
                        <tr id="Tr15" runat='server'>
                          <td><asp:Label ID="lblWoundlocationTxt" runat="server" /></td>
                          <td>
                            <asp:Label runat='server' ID='lblWoundlocation' />
                          </td>
                        </tr>
                        <tr id="Tr16" runat='server'>
                          <td><asp:Label ID="lblWoundTypeTxt" runat="server" /></td>
                          <td>
                            <asp:Label runat='server' ID='lblWoundType' />
                          </td>
                        </tr>
                        <tr id="Tr0" runat='server'>
                          <td><asp:Label ID="lblDateAcquiredTxt" runat="server" /></td>
                          <td>
                            <asp:Label runat='server' ID='lblDateAcquired' />
                            <asp:HiddenField runat="server" ID="hdnDateAcquired" />
                          </td>
                        </tr>
                        <tr id="Tr1" runat='server'>
                          <td><asp:Label ID="lblLengthTxt" runat="server" /></td>
                          <td>
                            <asp:Label runat='server' ID='lblLength' />
                            <asp:HiddenField runat='server' ID='hdnLength' />
                          </td>
                        </tr>
                        <tr id="Tr2" runat='server'>
                          <td><asp:Label ID="lblWidthTxt" runat="server" /></td>
                          <td>
                            <asp:Label runat='server' ID='lblWidth' /> 
                            <asp:HiddenField runat='server' ID='hdnWidth' />
                          </td>
                        </tr>
                        <tr id="Tr3" runat='server'>
                          <td><asp:Label ID="lblDepthTxt" runat="server" /></td>
                          <td>
                            <asp:Label runat='server' ID='lblDepth' />
                            <asp:HiddenField runat='server' ID='hdnDepth' />
                          </td>
                        </tr>
                        <tr id="Tr4" runat='server'>
                          <td><asp:Label ID="lblAreaTxt" runat="server" /></td>
                          <td>
                            <asp:Label runat='server' ID='lblArea' />
                            <asp:HiddenField runat='server' ID='hdnArea' />
                          </td>
                        </tr>
                        <tr id="Tr5" runat='server'>
                          <td><asp:Label ID="lblVolumeTxt" runat="server" /></td>
                          <td>
                            <asp:Label runat='server' ID='lblVolume' />
                            <asp:HiddenField runat='server' ID='hdnVolume' />
                          </td>
                        </tr>
                        <tr id="Tr18" runat='server'>
                          <td><asp:Label ID="lblGradeStageThicknessTxt" runat="server" /></td>
                          <td>
                            <asp:Label runat='server' ID='lblGradeStageThickness' />                            
                          </td>
                        </tr> 
                        <tr id="Tr17" runat='server'>
                          <td><asp:Label ID="lblWoundStatusTxt" runat="server" /></td>
                          <td>
                            <asp:Label runat='server' ID='lblWoundStatus' />                          
                          </td>
                        </tr>
                      </table>
                    </td>
                  </tr>
                  </ItemTemplate>
                  <FooterTemplate>
                      <div class="PopUpFooter">
                        <tr style="text-align: center;">
                            <td>
                                <a href="javascript:void(null);" onclick="CloseCenteredDiv('divWoundInformationWoundList');" ><img src="../images/btn_close_large.gif" alt="Close" /></a>
                            </td>
                        </tr>
                      </div>
                    </table>
                  </FooterTemplate>
                </asp:Repeater>
                </WoundExpert:ContentGroup>
            </div>

            <asp:Repeater ID="rptWoundInformationWoundList" runat="server" OnItemDataBound="rptWoundInformationWoundList_ItemDataBound">
                <HeaderTemplate>
                    <table id="tblWoundInformationWoundList" class="tableWidth" style="table-layout:fixed" cellpadding="0" cellspacing="0"> 
                        <tr valign="top">
                </HeaderTemplate>
                <ItemTemplate>
                <%# Container.ItemIndex % 1 == 0 && Container.ItemIndex > 0 ? "</tr><tr valign=\"top\">" : string.Empty%>
                    <td class="<%# Container.ItemIndex %>" id="TdWoundInformationWoundList" style="text-align:left; vertical-align:top;padding-top:0px;" runat="server">
                        <input type="checkbox" ID="chkWound" runat="server" onchange="ToggleWoundQuestions($(this));"  />
                        <a href="javascript:void(null);" id="lnkShowWound" runat="server">
                            <asp:Label ID="lblWound" runat="server" />
                        </a>
                        <asp:Label ID="lblTheraSkinWound" runat="server"/>
                    </td>
                    </tr>
                    <tr id="trWoundInformationWoundQuestion" runat="server" class='<%# ("WoundQuestion" + Container.ItemIndex.ToString()) %>' style="display: none;">
                        <td id="TdWoundInformationWoundQuestion" style="text-align: left; vertical-align: top;" runat="server">
                            <table id="tblWoundQuestionsList" style="padding-left: 25px;" runat="server" class="tableWidth">
                                
                                <tr runat="server" id="trWoundICD10PrimaryCode" class="trWoundICD10PrimaryCodecls">
                                    <td style="width:24%">
                                        
                                        <asp:Label ID="lblWoundICD10Primary" class="clslblWoundICD10Primary" Text="Primary Diagnosis" runat="server" ></asp:Label>
                                    </td>
                                    <td>
                                        <WoundExpert:ICD10TextBox ID="txtICD10MainSearch" runat="server" Columns="60" className="required clsTxtICD10MainSearch"  />
                                        <asp:DropDownList ID="ddlWoundICD10PrimaryCode" style="font-size: .8rem; font-family: Tahoma,Arial,sans-serif !important;" onchange="GetSelectedDiagnosisCode($(this))" AppendDataBoundItems="true" class="required clsddlWoundICD10PrimaryCode" DataValueField="Value" DataTextField="Text" runat="server">
                                            <asp:ListItem Text="" Value="" />
                                        </asp:DropDownList>
                                    </td>
                                    
                                </tr>
                                <tr>
                                    <td colspan="2" style="padding-left:3%">
                                        <asp:Label ID="lblWoundICD10Primaryshow" class="clslblWoundICD10Primaryshow" Width="500px" style="color:#7d7777; font-size: .8rem; font-family: Tahoma,Arial,sans-serif !important;" runat="server" ></asp:Label>
                                        <asp:HiddenField ID="hdnWoundICD10Primary" runat="server" />
                                </td>
                                    <td>
                                        <a href='javascript:void(null);' id="lnkWoundICD10PrimaryRemove" class="lnkWoundICD10PrimaryRemovecls" runat="server" style="display:none"><span style='color: Red; font-weight: bolder; vertical-align: bottom;'>x</span>&nbsp;<span style='vertical-align: bottom;'>Remove</span></a>
                                    </td>
                                </tr>
                                <tr runat="server" id="trWoundICD10SecondaryCode" class="trWoundICD10SecondaryCodecls">
                                    <td>
                                        <asp:Label ID="lblWoundICD10Secondary" class="clslblWoundICD10Secondary" text="Secondary Diagnosis" runat="server"></asp:Label></td>
                                    <td>
                                        <WoundExpert:ICD10TextBox ID="txtICD10SecondarySearch" runat="server" Columns="60" className="required clsTxtICD10SecondarySearch"  />
                                        <asp:DropDownList ID="ddlWoundICD10SecondaryCode"  style="font-size: 0.8rem; font-family: Tahoma,Arial,sans-serif !important;" AppendDataBoundItems="true" runat="server" onchange="GetSelectedDiagnosisCode($(this))" class="recommended clsddlWoundICD10SecondaryCode">
                                            <asp:ListItem Text="" Value="" />
                                        </asp:DropDownList>
                                    </td>
                                     
                                </tr>
                                <tr>
                                    <td colspan="2" style="padding-left:3%">
                                        <asp:Label ID="lblWoundICD10Secondaryshow" Width="500px" style="font-size: 0.8rem;color:#7d7777; font-family: Tahoma,Arial,sans-serif !important;" class="clslblWoundICD10Secondaryshow"  runat="server" ></asp:Label>
                                        <asp:HiddenField ID="hdnWoundICD10Secondary" runat="server" />
                                    </td>
                                    <td>
                                        <a href='javascript:void(null);' id="lnkWoundICD10SecondaryRemove" class="lnkWoundICD10SecondaryRemovecls" runat="server" style="display:none"><span style='color: Red; font-weight: bolder; vertical-align: bottom;'>x</span>&nbsp;<span style='vertical-align: bottom;'>Remove</span></a>
                                    </td>
                                </tr>
                                <tr id="trWoundTreatmentSkinSubstitute" style="clear:both; display:none;" runat="server" class="trWoundTreatmentSkinSubstitutecls">
                                    <td colspan="2">
                                      <asp:Label ID="lblWoundTreatmentSubstitute" class="clstrSkinSubstituteProducts" runat="server" CssClass="margin-10-Right" Text="Has wound been treated with any other skin substitute?" />
                                    <select style="width:10%" id="ddlWoundTreatmentSkinSubstitute" name="ddlWoundTreatmentSkinSubstitute" runat="server" class="required clsddlWoundTreatmentSkinSubstitute">
                                            <option value="" selected></option>
                                            <option value="Yes">Yes</option>      
                                            <option value="No">No</option>      
                                        </select>
                                    </td>
                                  </tr>
                                  <tr id="trSkinSubstituteProductsUsed" class="trSkinSubstituteProductsUsedcls" style="display:none;" runat="server">
                                    <td colspan="2">
                                      <span class="margin-10-Right">What skin substitute products have been used to treat this wound?</span>
                                      <input type="text" id="txtSkinSubstituteProductsUsed" class='<%# ("txtSkinSubstituteProductsUsed" + Container.ItemIndex.ToString()) %> clstxtSkinSubstituteProductsUsed' name='<%#Eval("WoundDocumentID") %>' style="width:12%;" runat="server" />                                        
                                    </td>
                                  </tr>
                                   <tr id="trNumberOfPreviousApplications" class="trNumberOfPreviousApplicationscls" style="display:none;">
                                    <td colspan="2">
                                      <span class="margin-10-Right">How many previous applications?</span>
                                      <input type="text" id="txtNumberOfPreviousApplications" class="clstxtNumberOfPreviousApplications" name="txtNumberOfPreviousApplications" style="width:12%;" runat="server" />
                                    </td>
                                  </tr>
                                  <tr id="trWoundOther" class="trWoundOthercls" style="display:none;">
                                    <td >
                                      <span>Other:</span></td>
                                      <td><input type="text" id="txtWoundOther" class="clstxtWoundOther" name="txtWoundOther" style="float:left;width:430px;" runat="server" maxlength="100"  />
                                    </td>
                                  </tr>
                                  <tr id="trWoundFreeOfInfection" style="clear:both; display:none;" runat="server" class="trWoundFreeOfInfectioncls" >
                                    <td>
                                      <asp:Label ID="lblWoundFreeOfInfection" class="clstrSkinSubstituteProducts" runat="server" Text="Is the Wound free of Infection?" />
                                      <td>
                                          <select id="ddlWoundFreeOfInfection" name="ddlWoundFreeOfInfection" runat="server" class="required clsddlWoundFreeOfInfection">
                                            <option value="" selected></option>
                                            <option value="Yes">Yes</option>      
                                            <option value="No">No</option>      
                                        </select>
                                      </td>
                                    </td>
                                  </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                </ItemTemplate>  
                <FooterTemplate>
                        </tr>
                    </table>
                </FooterTemplate>    
            </asp:Repeater>
        </td>
      </tr>
    </table>
    
    <table id="tblLabResults" runat="server" class="tableWidth">
        <tr><td><asp:Label ID="lblLabInformationSection" runat="server" /></td></tr>
        <tr>
            <td class="tdLabel">
                <table>
                    <tr runat="server" id="trHbA1C">
                        <td class="tdLabel"><asp:Label ID="lblHbA1C" runat="server" /></td>
                        <td>
                            <asp:TextBox ID="txtHbA1C" runat="server" style="width: 55%;">
                            </asp:TextBox> mmol/mol
                        </td>
                    </tr>
                    <tr runat="server" id="trABI">
                        <td class="tdLabel"><asp:Label ID="lblABI" runat="server" /></td>
                        <td>
                            <asp:TextBox ID="txtABI" runat="server" style="width: 55%;">
                            </asp:TextBox>
                        </td>
                    </tr>
                    <tr runat="server" id="trSerumCreatine">
                        <td class="tdLabel"><asp:Label ID="lblSerumCreatine" runat="server" /></td>
                        <td>
                            <asp:TextBox ID="txtSerumCreatine" runat="server" style="width: 55%;">
                            </asp:TextBox> mg/dL
                        </td>
                    </tr>
                    <tr runat="server" id="trAlbumin">
                        <td class="tdLabel"><asp:Label ID="lblAlbumin" runat="server" /></td>
                        <td>
                            <asp:TextBox ID="txtAlbumin" runat="server" style="width: 55%;">
                            </asp:TextBox> mg/dL
                        </td>
                    </tr    >
                </table>
            </td>
            <td  class="tdLabel lab-Dates-label" >
                <table  class="tableWidth">
                    <tr runat="server" id="trHbA1CDate">
                        <td class="tdLabel">
                        <asp:Label ID="lblHbA1CDate" runat="server" /></td>
                        <td>
                            <asp:TextBox ID="dcHbA1CDate" runat="server" />
                        </td>
                    </tr>
                    <tr runat="server" id="trABIDate">
                        <td class="tdLabel"><asp:Label ID="lblABIDate" runat="server" /></td>
                        <td>
                            <asp:TextBox ID="dcABIDate" runat="server" />
                        </td>
                    </tr>
                    <tr runat="server" id="trSerumCreatineDate">
                        <td class="tdLabel"><asp:Label ID="lblSerumCreatineDate" runat="server" /></td>
                        <td>
                            <asp:TextBox ID="dcSerumCreatineDate" runat="server" />
                        </td>
                    </tr>
                    <tr runat="server" id="trAlbuminDate">
                        <td class="tdLabel"><asp:Label ID="lblAlbuminDate" runat="server" /></td>
                        <td>
                            <asp:TextBox ID="dcAlbuminDate"  runat="server" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
   

    <table class="tableWidth" id="tblProcedureInformation" runat="server">
      <tr><td colspan="2"><u><asp:Label ID="lblProcedureInformationSection" runat="server" /></u></td></tr>
        <tr>
          <td>
           <table class="tableWidth" id="tblProcedureDates" runat="server">
            <tr runat="server" id="trProcedureDate">
             <td class="td-25-width"><asp:Label ID="lblProcedureDate" runat="server" /></td>
            <td>
              <asp:TextBox ID="dcProcedureDate0" CssClass="ProcedureDateControl" Width="150" runat="server" onblur="ValidateDate(this.value, $('#spnProcedureDateError0')); VerifyDateIsFutureDate(this.value, $('#spnProcedureDateFutureError0'));BuildProcedureDates();" />
                <span class="CallOut" id="spnProcedureDateError0" style="display: none;"><br />* Invalid Date</span>
                <span class="CallOut" id="spnProcedureDateFutureError0" style="display:none;"><br />* Must be at least 1 day after the current visit date</span>
                <asp:HiddenField ID="hdnProcedureDate" runat="server" Value="1" />
            </td>
            <td id="tdProcedureDateMessage"  runat="server" visible="false">
                <asp:Label ID="lblProcedureDateMessage" CssClass="CallOut" runat="server" />
            </td>
            <td class="td-25-width"></td>
          </tr>
          </table>
          <table  id="ProcedureDates" class="tableWidth" runat="server">
             <tr>
              <td class="td-25-width"></td>
              <td>
               <a href="javascript:void(null);" onclick="AddProcedureDateRow();" runat="server" id="addTunnelingLocationsLink">&nbsp;<img src="../images/btn_add.gif" class="vc" /> Add Procedure Date</a>
              </td>
           </tr>
        </table>
           <table style="display: none;">
            <tr id="ProcedureDateTemplate" class="fromTemplate" style="display: none;">
              <td></td>
              <td class="td-25-width">
                <asp:TextBox ID="dcProcedureDate1" class="fromTemplate ProcedureDateControl"  Width="150" runat="server" onblur="ValidateProcedureDate(this.id,this.value);ValidateFutureDate(this.id,this.value); BuildProcedureDates();" />
                <span class="fromTemplate CallOut" id="spnProcedureDateError1" style="display: none;"><br />* Invalid Date</span>
                <span class="fromTemplate CallOut" id="spnProcedureDateFutureError1" style="display:none;"><br />* Must be at least 1 day after the current visit date</span>
              </td>
              <td>
                <a href="javascript:void(null);" onclick='RemoveProcedureDateRow($(this));'
                 runat="server" id="removeProcedureDate0" class="fromTemplate CallOut"><span class="removeProcedureDate">
                 X</span> Remove Procedure Date</a>
              </td>
              <td></td>
            </tr>
        </table>
           <table class="tableWidth">
           <tr runat="server" id="trWorkRelated">
             <td class="td-25-width">
                <asp:Label ID="lblWorkRelated" runat="server" />
             </td>
             <td>
                <asp:DropDownList ID="ddlWorkRelated" runat="server" />
             </td>
               <td colspan="2"></td>
          </tr>
        </table>
         <table id="tblWorkerCompensationNotification" runat="server" class="tableWidth" visible="false">
           <tr runat="server" id="trWorkerCompensationNotification">
            <td colspan="2">
                <asp:Label ID="lblWorkerCompensationNotification" runat="server" />
            </td>
           </tr>
        </table>
        <table id="tblWorkerCompensationName"  runat="server" class="tableWidth" visible="false">
          <tr runat="server" id="trWorkerCompensationName">
            <td class="td-30-width">
                <asp:Label ID="lblWorkerCompensationName" CssClass="pad-13-left" runat="server" />
            </td>
            <td>
                <asp:TextBox ID="txtWorkerCompensationName" Width="150" runat="server" />
            </td>
            <td colspan="2"></td>
          </tr>
          <tr runat="server" id="trWorkerCompensationPhone">
            <td class="td-30-width">
                <asp:Label ID="lblWorkerCompensationPhone"  CssClass="pad-13-left" runat="server" />
            </td>
            <td>
                (<asp:TextBox ID="tbxWorkerCompensationPhone1" runat="server" MaxLength="3" Width="25" />)<asp:TextBox ID="tbxWorkerCompensationPhone2" runat="server" MaxLength="3" Width="25" />-<asp:TextBox ID="tbxWorkerCompensationPhone3" runat="server" MaxLength="4" Width="35" />
                <asp:CustomValidator ID="CustomValidator1" runat="server" CssClass="CallOut" ClientIDMode="Static" Enabled="true" ClientValidationFunction="WorkerCompensationPhoneValidation" ErrorMessage="Worker Compensation Phone Number must be in a valid format: xxx-xxx-xxxx" Text="*<br />Invalid Phone Number" ValidateEmptyText="true" />
            </td>
            <td colspan="2"></td>
          </tr>
       </table>    
         </td>
            <td></td>
        </tr>
        <tr>
           <td colspan="2">
            <table class="tableWidth">
             <tr id="trProcedureSettingWound">
               <td class="td-25-width">
                    <asp:Label ID="lblProcedureSettingWound" runat="server" />
              </td>
               <td class="td-25-width">
                     <asp:DropDownList ID="ddlProcedureSettingWound" class="required" onchange="Validate($(this))" DataValueField="Value" DataTextField="Text" runat="server" />
               </td>
               <td>
                     <asp:TextBox ID="txtProcedureSettingWoundOther" Width="150" runat="server" CssClass="required" data-error-message="Procedure Setting Other" data-parent-tr="" onchange="ValidateOther($(this))" MaxLength ="50"/>
                </td>
               <td></td>
              </tr>
             <tr id="trAnticipatedApplicationDate" runat="server">
                  <td class="td-25-width">
                    <asp:Label ID="lblAnticipatedDate" runat="server" />
                  </td>
                  <td class="td-25-width">
                <asp:TextBox ID="dcAnticipatedApplicationDate" Width="150" runat="server" />
                <span class="fromTemplate CallOut" id="spnAnticipatedApplicationDateError" style="display: none;"><br />* Invalid Date</span>
                <span class="fromTemplate CallOut" id="spnAnticipatedApplicationDateFutureError" style="display:none;"><br />* Must be at least 1 day after the current visit date</span>
              </td>
                 </tr>
            </table>
           </td>
       </tr>
    </table>
   
    <table id="tblProductInformation" runat="server">
        <tr><td> <u> <asp:Label ID="lblProductInformationSection" runat="server" /></u><asp:Label ID="lblProductInformationSectionRequired" runat="server" Text=" *" ForeColor="Red" Visible="false"/> </td></tr>
        <tr id="trProductAuthNotificationMsg" runat="server">
            <td>
                <asp:Label ID="lblProductAuthNotificationMsg" runat="server" class="CallOut" />
            </td>
        </tr>  
        <tr><td colspan="2">   
        <table>
            <tr>
                <td colspan="2">
                    <table id="tblPriorAuthorization" runat="server">
                        <tr runat="server" id="trPriorAuthorization">
                            <td colspan="2">
                                <asp:Checkbox runat="server" Checked="false" ID="chkPriorAuthorization"></asp:Checkbox>
                                <asp:Label runat="server" ID="lblPriorAuthorization"></asp:Label>
                            </td>
                        </tr>
                        <tr runat="server" id="trPriorAuthorizationProductSelectionLabel">
                            <td colspan="2">
                                <asp:Label ID="lblProductAuthorizationProductSelection" runat="server" />
                            </td>
                        </tr>
                        <tr runat="server" id="trPriorAuthorizationProductSelectionRBL">
                            <td>
                                <asp:RadioButtonList ID="rblProductAuthorizationProductSelection" CssClass="rblProductAuthorizationProductSelection custom-padding" runat="server" RepeatDirection="Vertical" style="width:110%;" RepeatColumns="3"/>
                                <asp:CustomValidator ID="cstProductAuthorizationProductSelection" ErrorMessage=""
                                 ClientValidationFunction="ValidateProductAuthorizationProductSelection" runat="server" 
                                  CssClass="CallOut" ClientIDMode="Static" Enabled="false" Display="Dynamic" />
                            </td>
                            <td></td>
                        </tr>
                        <tr runat="server" id="trProductRequestedSelection" class="trProductRequestedSelection">
                            <td class="product-Selection">
                                <asp:Checkbox runat="server" Checked="false" ID="chkEpiFix"></asp:Checkbox><asp:Label runat="server" id="lblEpiFixText"></asp:Label><br />
                                <asp:Checkbox runat="server" Checked="false" ID="chkEpiCord"></asp:Checkbox><asp:Label runat="server" id="lblEpiCordText"></asp:Label><br />
                                <asp:Checkbox runat="server" Checked="false" ID="chkAmnioFix"></asp:Checkbox><asp:Label runat="server" id="lblAmnioFixText"></asp:Label><br />
                                <asp:Checkbox runat="server" Checked="false" ID="chkEpiEffect"></asp:Checkbox><asp:Label runat="server" id="lblEpiEffectText"></asp:Label><br />
                                <asp:Checkbox runat="server" Checked="false" ID="chkCelera"></asp:Checkbox><asp:Label runat="server" id="lblCeleraText"></asp:Label><br />
                            </td>
                            <td></td>
                        </tr>
                        <tr runat="server" id="trProductSelected" class="trProductRequestedSelection">
                            <td class="product-Selection">
                                <asp:Checkbox runat="server" Checked="false" ID="chkTheraSkin"></asp:Checkbox><asp:Label runat="server" id="lblTheraSkinText"></asp:Label><br />
                                <asp:Checkbox runat="server" Checked="false" ID="chkMatrion"></asp:Checkbox><asp:Label runat="server" id="lblMatrionText"></asp:Label><br />
                                <asp:Checkbox runat="server" Checked="false" ID="chkDermacell"></asp:Checkbox><asp:Label runat="server" id="lblDermacellText"></asp:Label><br />
                            </td>
                            <td></td>
                        </tr>
                        <tr runat="server" id="trTidesProduct" class="trProductRequestedSelection">
                            <td class="product-Selection">
                                <asp:Checkbox runat="server" Checked="false" ID="chkArtacentAc"></asp:Checkbox><asp:Label runat="server" id="lblArtacentAcText"></asp:Label><br />
                                <asp:Checkbox runat="server" Checked="false" ID="chkBiovance"></asp:Checkbox><asp:Label runat="server" id="lblBiovanceText"></asp:Label><br />
                                <asp:Checkbox runat="server" Checked="false" ID="chkHelicoll"></asp:Checkbox><asp:Label runat="server" id="lblHelicollText"></asp:Label><br />
                                <asp:Checkbox runat="server" Checked="false" ID="chkMlgComplete"></asp:Checkbox><asp:Label runat="server" id="lblMlgCompleteText"></asp:Label><br />
                            </td>
                            <td></td>
                        </tr>
                        <tr runat="server" id="trGrafixPlPrimeandOasisWound" class="trProductRequestedSelection">
                            <td id="tdGrafixPlPrime" class="productRequested">
                                <asp:CheckBox runat="server" Checked="false" ID="chkGrafixPlPrime"></asp:CheckBox><asp:Label runat="server" ID="lblGrafixPlPrime"></asp:Label><br />
                            </td>
                            <td id="tdOasisWound" class="productRequested">
                                <asp:CheckBox runat="server" Checked="false" ID="chkOasisWound"></asp:CheckBox><asp:Label runat="server" ID="lblOasisWound"></asp:Label><br />
                            </td>
                        </tr>
                        <tr runat="server" id="trGrafixPlAndOasisWoundCptCodes">
                            <td class="cpt-codes-selection" id="tdGrafixPlPrimeGroup">
                                <div id="divGrafixPlPrimeGroup" class="padLeft" runat="server" style="display: none;">
                                    <asp:CheckBox runat="server" Checked="false" ID="chkGrafixPlPrimeTrunkAndSmallAreaCpt" data-cpt-code="15271/15272"></asp:CheckBox><asp:Label runat="server" ID="lblGrafixPlPrimeTrunkAndSmallAreaCpt"></asp:Label><br />
                                    <asp:CheckBox runat="server" Checked="false" ID="chkGrafixPlPrimeTrunkAndLargeAreaCpt" data-cpt-code="15273/15274"></asp:CheckBox><asp:Label runat="server" ID="lblGrafixPlPrimeTrunkAndLargeAreaCpt"></asp:Label><br />
                                    <asp:CheckBox runat="server" Checked="false" ID="chkGrafixPlPrimeHeadAndSmallAreaCpt" data-cpt-code="15275/15276"></asp:CheckBox><asp:Label runat="server" ID="lblGrafixPlPrimeHeadAndSmallAreaCpt"></asp:Label><br />
                                    <asp:CheckBox runat="server" Checked="false" ID="chkGrafixPlPrimeHeadAndLargeAreaCpt" data-cpt-code="15277/15278"></asp:CheckBox><asp:Label runat="server" ID="lblGrafixPlPrimeHeadAndLargeAreaCpt"></asp:Label><br />
                                </div>
                                <div class="cpt-code-validation">
                                    <asp:CustomValidator ID="cstProductGrafixPlPrime" ErrorMessage=""
                                        ClientValidationFunction="ValidateProductCptCodesSelection" runat="server"
                                        CssClass="CallOut" ClientIDMode="Static" Enabled="false" Display="Dynamic" />
                                </div>

                            </td>
                            <td class="cpt-codes-selection" id="tdOasisWoundGroup">
                                <div id="divOasisWoundGroup" class="padLeft" runat="server" style="display: none;">
                                    <asp:CheckBox runat="server" Checked="false" ID="chkOasisWoundTrunkAndSmallAreaCpt" data-cpt-code="15271/15272"></asp:CheckBox><asp:Label runat="server" ID="lblOasisWoundTrunkAndSmallAreaCpt"></asp:Label><br />
                                    <asp:CheckBox runat="server" Checked="false" ID="chkOasisWoundTrunkAndLargeAreaCpt" data-cpt-code="15273/15274"></asp:CheckBox><asp:Label runat="server" ID="lblOasisWoundTrunkAndLargeAreaCpt"></asp:Label><br />
                                    <asp:CheckBox runat="server" Checked="false" ID="chkOasisWoundHeadAndSmallAreaCpt" data-cpt-code="15275/15276"></asp:CheckBox><asp:Label runat="server" ID="lblOasisWoundHeadAndSmallAreaCpt"></asp:Label><br />
                                    <asp:CheckBox runat="server" Checked="false" ID="chkOasisWoundHeadAndLargeAreaCpt" data-cpt-code="15277/15278"></asp:CheckBox><asp:Label runat="server" ID="lblOasisWoundHeadAndLargeAreaCpt"></asp:Label><br />
                                </div>
                                <div class="cpt-code-validation">
                                    <asp:CustomValidator ID="cstProductOasisWound" ErrorMessage=""
                                        ClientValidationFunction="ValidateProductCptCodesSelection" runat="server"
                                        CssClass="CallOut" ClientIDMode="Static" Enabled="false" Display="Dynamic" />
                                </div>
                            </td>
                        </tr>
                        <tr runat="server" id="trGrafixPrimeandOasisBurn" class="trProductRequestedSelection">
                            <td id="tdGrafixPrime" class="productRequested">
                                <asp:CheckBox runat="server" Checked="false" ID="chkGrafixPrime"></asp:CheckBox><asp:Label runat="server" ID="lblGrafixPrime"></asp:Label><br />
                            </td>
                            <td id="tdOasisBurn" class="productRequested">
                                <asp:CheckBox runat="server" Checked="false" ID="chkOasisBurn"></asp:CheckBox><asp:Label runat="server" ID="lblOasisBurn"></asp:Label><br />
                            </td>

                        </tr>
                        <tr runat="server" id="trGrafixPrimeAndOasisBurnCptCodes">
                            <td class="cpt-codes-selection" id="tdGrafixPrimeGroup">
                                <div id="divGrafixPrimeGroup" class="padLeft" runat="server" style="display: none;">
                                    <asp:CheckBox runat="server" Checked="false" ID="chkGrafixPrimeTrunkAndSmallAreaCpt" data-cpt-code="15271/15272"></asp:CheckBox><asp:Label runat="server" ID="lblGrafixPrimeTrunkAndSmallAreaCpt"></asp:Label><br />
                                    <asp:CheckBox runat="server" Checked="false" ID="chkGrafixPrimeTrunkAndLargeAreaCpt" data-cpt-code="15273/15274"></asp:CheckBox><asp:Label runat="server" ID="lblGrafixPrimeTrunkAndLargeAreaCpt"></asp:Label><br />
                                    <asp:CheckBox runat="server" Checked="false" ID="chkGrafixPrimeHeadAndSmallAreaCpt" data-cpt-code="15275/15276"></asp:CheckBox><asp:Label runat="server" ID="lblGrafixPrimeHeadAndSmallAreaCpt"></asp:Label><br />
                                    <asp:CheckBox runat="server" Checked="false" ID="chkGrafixPrimeHeadAndLargeAreaCpt" data-cpt-code="15277/15278"></asp:CheckBox><asp:Label runat="server" ID="lblGrafixPrimeHeadAndLargeAreaCpt"></asp:Label><br />
                                </div>
                                <div class="cpt-code-validation">
                                    <asp:CustomValidator ID="cstProductGrafixPrime" ErrorMessage=""
                                        ClientValidationFunction="ValidateProductCptCodesSelection" runat="server"
                                        CssClass="CallOut" ClientIDMode="Static" Enabled="false" Display="Dynamic" />
                                </div>
                            </td>
                            <td class="cpt-codes-selection" id="tdOasisBurnGroup">
                                <div id="divOasisBurnGroup" class="padLeft" runat="server" style="display: none;">
                                    <asp:CheckBox runat="server" Checked="false" ID="chkOasisBurnTrunkAndSmallAreaCpt" data-cpt-code="15271/15272"></asp:CheckBox><asp:Label runat="server" ID="lblOasisBurnTrunkAndSmallAreaCpt"></asp:Label><br />
                                    <asp:CheckBox runat="server" Checked="false" ID="chkOasisBurnTrunkAndLargeAreaCpt" data-cpt-code="15273/15274"></asp:CheckBox><asp:Label runat="server" ID="lblOasisBurnTrunkAndLargeAreaCpt"></asp:Label><br />
                                    <asp:CheckBox runat="server" Checked="false" ID="chkOasisBurnHeadAndSmallAreaCpt" data-cpt-code="15275/15276"></asp:CheckBox><asp:Label runat="server" ID="lblOasisBurnHeadAndSmallAreaCpt"></asp:Label><br />
                                    <asp:CheckBox runat="server" Checked="false" ID="chkOasisBurnHeadAndLargeAreaCpt" data-cpt-code="15277/15278"></asp:CheckBox><asp:Label runat="server" ID="lblOasisBurnHeadAndLargeAreaCpt"></asp:Label><br />
                                </div>
                                <div class="cpt-code-validation">
                                    <asp:CustomValidator ID="cstProductOasisBurn" ErrorMessage=""
                                        ClientValidationFunction="ValidateProductCptCodesSelection" runat="server"
                                        CssClass="CallOut" ClientIDMode="Static" Enabled="false" Display="Dynamic" />
                                </div>
                            </td>
                        </tr>
                        <tr runat="server" id="trGrafixCoreandOasisUltra" class="trProductRequestedSelection">
                            <td id="tdGrafixCore" class="productRequested">
                                <asp:CheckBox runat="server" Checked="false" ID="chkGrafixCore"></asp:CheckBox><asp:Label runat="server" ID="lblGrafixCore"></asp:Label><br />
                            </td>
                            <td id="tdOasisUltra" class="productRequested">
                                <asp:CheckBox runat="server" Checked="false" ID="chkOasisUltra"></asp:CheckBox><asp:Label runat="server" ID="lblOasisUltra"></asp:Label><br />
                            </td>
                        </tr>
                        <tr runat="server" id="trGrafixCoreAndOasisUltraCptCodes">
                            <td class="cpt-codes-selection" id="tdGrafixCoreGroup">
                                <div id="divGrafixCoreGroup" class="padLeft" runat="server" style="display: none;">
                                    <asp:CheckBox runat="server" Checked="false" ID="chkGrafixCoreTrunkAndSmallAreaCpt" data-cpt-code="15271/15272"></asp:CheckBox><asp:Label runat="server" ID="lblGrafixCoreTrunkAndSmallAreaCpt"></asp:Label><br />
                                    <asp:CheckBox runat="server" Checked="false" ID="chkGrafixCoreTrunkAndLargeAreaCpt" data-cpt-code="15273/15274"></asp:CheckBox><asp:Label runat="server" ID="lblGrafixCoreTrunkAndLargeAreaCpt"></asp:Label><br />
                                    <asp:CheckBox runat="server" Checked="false" ID="chkGrafixCoreHeadAndSmallAreaCpt" data-cpt-code="15275/15276"></asp:CheckBox><asp:Label runat="server" ID="lblGrafixCoreHeadAndSmallAreaCpt"></asp:Label><br />
                                    <asp:CheckBox runat="server" Checked="false" ID="chkGrafixCoreHeadAndLargeAreaCpt" data-cpt-code="15277/15278"></asp:CheckBox><asp:Label runat="server" ID="lblGrafixCoreHeadAndLargeAreaCpt"></asp:Label><br />
                                </div>
                                <div class="cpt-code-validation">
                                    <asp:CustomValidator ID="cstProductGrafixCore" ErrorMessage=""
                                        ClientValidationFunction="ValidateProductCptCodesSelection" runat="server"
                                        CssClass="CallOut" ClientIDMode="Static" Enabled="false" Display="Dynamic" />
                                </div>
                            </td>
                            <td class="cpt-codes-selection" id="tdOasisUltraGroup">
                                <div id="divOasisUltraGroup" class="padLeft" runat="server" style="display: none;">
                                    <asp:CheckBox runat="server" Checked="false" ID="chkOasisUltraTrunkAndSmallAreaCpt" data-cpt-code="15271/15272"></asp:CheckBox><asp:Label runat="server" ID="lblOasisUltraTrunkAndSmallAreaCpt"></asp:Label><br />
                                    <asp:CheckBox runat="server" Checked="false" ID="chkOasisUltraTrunkAndLargeAreaCpt" data-cpt-code="15273/15274"></asp:CheckBox><asp:Label runat="server" ID="lblOasisUltraTrunkAndLargeAreaCpt"></asp:Label><br />
                                    <asp:CheckBox runat="server" Checked="false" ID="chkOasisUltraHeadAndSmallAreaCpt" data-cpt-code="15275/15276"></asp:CheckBox><asp:Label runat="server" ID="lblOasisUltraHeadAndSmallAreaCpt"></asp:Label><br />
                                    <asp:CheckBox runat="server" Checked="false" ID="chkOasisUltraHeadAndLargeAreaCpt" data-cpt-code="15277/15278"></asp:CheckBox><asp:Label runat="server" ID="lblOasisUltraHeadAndLargeAreaCpt"></asp:Label><br />
                                </div>
                                <div class="cpt-code-validation">
                                    <asp:CustomValidator ID="cstProductOasisUltra" ErrorMessage=""
                                        ClientValidationFunction="ValidateProductCptCodesSelection" runat="server"
                                        CssClass="CallOut" ClientIDMode="Static" Enabled="false" Display="Dynamic" />
                                </div>
                            </td>
                        </tr>
                        <tr runat="server" id="trGrafixPlus" class="trProductRequestedSelection">
                            <td id="tdGrafixPlus" class="productRequested">
                                <asp:CheckBox runat="server" Checked="false" ID="chkGrafixPlus"></asp:CheckBox><asp:Label runat="server" ID="lblGrafixPlus"></asp:Label><br />
                            </td>                            
                        </tr>
                        <tr runat="server" id="trGrafixPlusCptCodes">
                            <td class="cpt-codes-selection" id="tdGrafixPlusGroup">
                                <div id="divGrafixPlusGroup" class="padLeft" runat="server" style="display: none;">
                                    <asp:CheckBox runat="server" Checked="false" ID="chkGrafixPlusTrunkAndSmallAreaCpt" data-cpt-code="15271/15272"></asp:CheckBox><asp:Label runat="server" ID="lblGrafixPlusTrunkAndSmallAreaCpt"></asp:Label><br />
                                    <asp:CheckBox runat="server" Checked="false" ID="chkGrafixPlusTrunkAndLargeAreaCpt" data-cpt-code="15273/15274"></asp:CheckBox><asp:Label runat="server" ID="lblGrafixPlusTrunkAndLargeAreaCpt"></asp:Label><br />
                                    <asp:CheckBox runat="server" Checked="false" ID="chkGrafixPlusHeadAndSmallAreaCpt" data-cpt-code="15275/15276"></asp:CheckBox><asp:Label runat="server" ID="lblGrafixPlusHeadAndSmallAreaCpt"></asp:Label><br />
                                    <asp:CheckBox runat="server" Checked="false" ID="chkGrafixPlusHeadAndLargeAreaCpt" data-cpt-code="15277/15278"></asp:CheckBox><asp:Label runat="server" ID="lblGrafixPlusHeadAndLargeAreaCpt"></asp:Label><br />
                                </div>
                                <div class="cpt-code-validation">
                                    <asp:CustomValidator ID="cstProductGrafixPlus" ErrorMessage=""
                                        ClientValidationFunction="ValidateProductCptCodesSelection" runat="server"
                                        CssClass="CallOut" ClientIDMode="Static" Enabled="false" Display="Dynamic" />
                                </div>
                            </td>							
						</tr>
                    </table>
                         <asp:CustomValidator ID="cstProductSelection" ErrorMessage=""
                                 ClientValidationFunction="ValidateProductRequestedSelection" runat="server" 
                                  CssClass="CallOut" ClientIDMode="Static" Enabled="false" Display="Dynamic" />
                </td>
            </tr>
            <tr runat="server" id="trEstimatedNumberOfApplications">
                <td colspan="2"><asp:Label ID="lblEstimatedNumberOfApplications" runat="server" />
                <asp:TextBox ID="txtEstimatedNumberOfApplications" runat="server" MaxLength="200" /></td>
            </tr>
            <tr runat="server" id="trPotentialCostSharing">
                <td colspan="2"><asp:Checkbox ID="chkPotentialCostSharing" runat="server" />                
                <asp:Label runat="server" ID="lblPotentialCostOfSharing"></asp:Label></td>
            </tr>
        </table>
     </td></tr></table>
    <table id="tblAnticipatedCtp" runat="server">
         <tr><td> <u> <asp:Label ID="lblAnticipationCtpInfoSection" runat="server" /></u><asp:Label ID="lblAnticipationCtpInfoSectionRequired" runat="server" Text=" *" ForeColor="Red" Visible="false"/> </td></tr>
         <tr><td colspan="2">   
            <table id="tblAnticipationCtpInfo" runat="server" Visible="false">
                <tr runat="server" id="trAnticipatedCTPs" class="trAnticipatedCtpSelection">
                    <td id="tdTrunkArmsLegs" class="productRequested">
                        <asp:CheckBox runat="server" Checked="false" ID="chkTrunkArmsLegs"></asp:CheckBox><asp:Label runat="server" ID="lblTrunkArmsLegs"></asp:Label><br />
                    </td>
                    <td id="tdFaceHandsFeet" class="productRequested">
                        <asp:CheckBox runat="server" Checked="false" ID="chkFaceHandsFeet"></asp:CheckBox><asp:Label runat="server" ID="lblFaceHandsFeet"></asp:Label><br />
                    </td>
                </tr>
                <tr runat="server" id="trAnticipatedCptCodes">
             <td class="cpt-codes-selection" id="tdTrunkArmsLegsGroup">
                    <div id="divTrunkArmsLegsGroup" class="padLeft" runat="server" style="display: none;">
                        <asp:CheckBox runat="server" Checked="false" ID="chkTrunkArmsLegsOption1" data-cpt-code="15271"></asp:CheckBox><asp:Label runat="server" ID="lblTrunkArmsLegsOption1"></asp:Label><br />
                        <asp:CheckBox runat="server" Checked="false" ID="chkTrunkArmsLegsOption2" data-cpt-code="15272"></asp:CheckBox><asp:Label runat="server" ID="lblTrunkArmsLegsOption2"></asp:Label><br />
                        <asp:CheckBox runat="server" Checked="false" ID="chkTrunkArmsLegsOption3" data-cpt-code="15273"></asp:CheckBox><asp:Label runat="server" ID="lblTrunkArmsLegsOption3"></asp:Label><br />
                        <asp:CheckBox runat="server" Checked="false" ID="chkTrunkArmsLegsOption4" data-cpt-code="15274"></asp:CheckBox><asp:Label runat="server" ID="lblTrunkArmsLegsOption4"></asp:Label><br />
                    </div>
                    <div class="cpt-code-validation">
                        <asp:CustomValidator ID="cstTrunkArmsLegs" ErrorMessage=""
                            ClientValidationFunction="ValidateProductCptCodesSelection" runat="server"
                            CssClass="CallOut" ClientIDMode="Static" Enabled="false" Display="Dynamic" />
                    </div>
            </td>
            <td class="cpt-codes-selection" id="tdFaceHandsFeetGroup">
                    <div id="divFaceHandsFeetGroup" class="padLeft" runat="server" style="display: none;">
                <asp:CheckBox runat="server" Checked="false" ID="chkFaceHandsFeetOption1" data-cpt-code="15275"></asp:CheckBox><asp:Label runat="server" ID="lblFaceHandsFeetOption1"></asp:Label><br />
                <asp:CheckBox runat="server" Checked="false" ID="chkFaceHandsFeetOption2" data-cpt-code="15276"></asp:CheckBox><asp:Label runat="server" ID="lblFaceHandsFeetOption2"></asp:Label><br />
                <asp:CheckBox runat="server" Checked="false" ID="chkFaceHandsFeetOption3" data-cpt-code="15277"></asp:CheckBox><asp:Label runat="server" ID="lblFaceHandsFeetOption3"></asp:Label><br />
                <asp:CheckBox runat="server" Checked="false" ID="chkFaceHandsFeetOption4" data-cpt-code="15278"></asp:CheckBox><asp:Label runat="server" ID="lblFaceHandsFeetOption4"></asp:Label><br />
            </div>
                    <div class="cpt-code-validation">
                <asp:CustomValidator ID="cstFaceHandsFeet" ErrorMessage=""
                    ClientValidationFunction="ValidateProductCptCodesSelection" runat="server"
                    CssClass="CallOut" ClientIDMode="Static" Enabled="false" Display="Dynamic" />
            </div>
            </td>
         </tr>
        </table>
                 <asp:CustomValidator ID="cstAnticipationCtpSelection" ErrorMessage="" ClientValidationFunction="ValidateAnticipationCtpSelection" runat="server" 
                 CssClass="CallOut" ClientIDMode="Static" Enabled="false" Display="Dynamic" />
        </td></tr>
    </table>


    <tr id="trICD9CodesHeaderRow1" runat="server" header="true">
      <td colspan="2">
        <b><asp:Label ID="lblICD9Section" runat="server" /></b>
      </td>
    </tr>
    <h2 id="icd9Header" runat="server" style="width: 40%; border-bottom: 1px solid #00238A;" visible="false">  
        ICD-9
    </h2>
  <table id="tblICD9Codes" runat="Server" width="100%">

    <tr id="trICD9CodesHeaderRow2" runat="server" header="true">
        <td width="15%" align="center">
            <b><u><asp:Label ID="lblICD9" runat="server" /></u></b>
        </td>
        <td width="75%" align="left">
            <b><u><asp:Label ID="lblICD9Desc" runat="server" /></u></b>
        </td>
    </tr>
  </table>

    <h2 id="icd9ApligrafHeader" runat="server" style="width: 40%; border-bottom: 1px solid #00238A;" visible="false">  
        ICD-9
    </h2>

  <table id="tblICD9Codesddls" runat="server" visible="false" class="DefaultWidth">
    <tr id="trPrimaryICD9Code" runat="server">
      <td style="width:190px;">
        <asp:Label ID="lblPrimaryICD9Code" runat="server" Text="Primary ICD-9 Code:" />
      </td>
      <td>
        <WoundExpert:DropDownList ID="ddlPrimaryICD9Code" runat="server" />
      </td>
    </tr>
    <tr id="trSelectedPrimaryICD9Code" runat="server">
      <td>
        <asp:Label ID="lblSelectedPrimaryICD9CodeText" runat="server" Text="Selected Primary ICD-9 Code:" />
      </td>
      <td>
        <asp:Label ID="lblSelectedPrimaryICD9Code" runat="server" />
      </td>
    </tr>
    <tr id="trSecondaryICD9Code" runat="server">
      <td style="width:190px;">
        <asp:Label ID="lblSecondaryICD9Code" runat="server" Text="Secondary ICD-9 Code:" />
      </td>
      <td>
        <WoundExpert:DropDownList ID="ddlSecondaryICD9Code" runat="server" /><br />
        <asp:Label ID="lblDFUWarning" Text="If requesting for D.F.U., please indicate an appropriate diabetes code." CssClass="CallOut" style="display:none;" runat="server" />
      </td>
    </tr>
    <tr id="trSelectedSecondaryICD9Code" runat="server">
      <td>
        <asp:Label ID="lblSelectedSecondaryICD9CodeText" runat="server" Text="Selected Secondary ICD-9 Code:" />
      </td>
      <td>
        <asp:Label ID="lblSelectedSecondaryICD9Code" runat="server" />
      </td>
    </tr>
  </table>

    <h2 id="icd10Header" runat="server" style="width: 40%; border-bottom: 1px solid #00238A;" visible="false">  
        ICD-10
    </h2>
  <table id="tblICD10Codes" runat="Server" width="100%">
    <tr id="trICD10CodesHeaderRow1" runat="server" header="true">
      <td colspan="2">
        <b><asp:Label ID="lblICD10Section" runat="server" /></b>
      </td>
    </tr>
    <tr id="trICD10CodesHeaderRow2" runat="server" header="true">
        <td width="15%" align="center">
            <b><u><asp:Label ID="lblICD10" runat="server" /></u></b>
        </td>
        <td width="75%" align="left">
            <b><u><asp:Label ID="lblICD10Desc" runat="server" /></u></b>
        </td>
    </tr>
  </table>


    <h2 id="icd10ApligrafHeader" runat="server" style="width: 40%; border-bottom: 1px solid #00238A;" visible="false">  
        ICD-10
    </h2>

  <table id="tblICD10Codesddls" runat="server" visible="false" class="DefaultWidth">
    <tr id="trPrimaryICD10Code" runat="server">
      <td style="width:190px;">
        <asp:Label ID="lblPrimaryICD10Code" runat="server" Text="Primary ICD-10 Code:" />
      </td>
      <td>
        <WoundExpert:DropDownList ID="ddlPrimaryICD10Code" runat="server" />
      </td>
    </tr>
    <tr id="trSelectedPrimaryICD10Code" runat="server">
      <td>
        <asp:Label ID="lblSelectedPrimaryICD10CodeText" runat="server" Text="Selected Primary ICD-10 Code:" />
      </td>
      <td>
        <asp:Label ID="lblSelectedPrimaryICD10Code" runat="server" />
      </td>
    </tr>
    <tr id="trSecondaryICD10Code" runat="server">
      <td style="width:190px;">
        <asp:Label ID="lblSecondaryICD10Code" runat="server" Text="Secondary ICD-10 Code:" />
      </td>
      <td>
        <WoundExpert:DropDownList ID="ddlSecondaryICD10Code" runat="server" /><br />
        <asp:Label ID="lblICD10DFUWarning" Text="If requesting for D.F.U., please indicate an appropriate diabetes code." CssClass="CallOut" style="display:none;" runat="server" />
      </td>
    </tr>
    <tr id="trSelectedSecondaryICD10Code" runat="server">
      <td>
        <asp:Label ID="lblSelectedSecondaryICD10CodeText" runat="server" Text="Selected Secondary ICD-10 Code:" />
      </td>
      <td>
        <asp:Label ID="lblSelectedSecondaryICD10Code" runat="server" />
      </td>
    </tr>
  </table>

</WoundExpert:ContentGroup>
<WoundExpert:ContentGroup ID="cgProductOrdering" runat="server" CollapsedState="expanded" Collapsible="true" CssClass="cg" BodyCSSClass="cgBodyNoBG" Title="Order Information">
  <table>
    <tr>
      <td style="vertical-align:top" class="TwoCells">
        <table style="width:100%;">
          <tr runat="server" id="trProductRequested">
            <td><asp:Label ID="lblProductRequestedText" runat="server" /></td>
            <td>
              <asp:RadioButtonList ID="rblProductRequested" runat="server" />
              <asp:TextBox ID="tbxProductRequested" runat="server" Visible="false" />
            </td>
          </tr>
          <tr runat="server" id="trDateOfProcedure">
            <td><asp:Label ID="lblDateOfProcedureText" runat="server" /></td>
            <td>
              <asp:TextBox ID="dcDateOfProcedure" Width="150" runat="server" onblur="ValidateDate(this.value, $('#spnDateOfProcedureError')); VerifyDateIsFutureDate(this.value, $('#spnDateOfProcedureFutureError'));" />
                <span class="CallOut" id="spnDateOfProcedureError" style="display: none;"><br />* Invalid Date</span>
                <span class="CallOut" id="spnDateOfProcedureFutureError" style="display:none;"><br />* Must be at least 1 day after the current visit date</span>
            </td>
          </tr>
          <tr runat="server" id="trDateOfProcedureWarning">
            <td colspan="2">
              <asp:Label class="CallOut" ID="lblDateOfProcedureWarning" runat="server" />
            </td>
          </tr>
          <tr runat="server" id="trTreatedWithProductPreviously">
            <td><asp:Label ID="lblTreatedWithProductPreviouslyText" runat="server" /></td>
            <td><asp:DropDownList ID="ddlTreatedWithProductPreviously" runat="server"></asp:DropDownList></td>
          </tr>
        </table>
      </td>
      <td class="vd">&nbsp;</td>
      <td style="vertical-align:top" class="TwoCells">
        <table style="width:100%;">
          <tr runat="server" id="trProcedureSetting">
            <td><asp:Label ID="lblProcedureSettingText" runat="server" /></td>
            <td><asp:TextBox ID="tbxProcedureSetting" runat="server" /></td>
          </tr>
          <tr runat="server" id="trNumberOfUnits">
            <td><asp:Label ID="lblNumberOfUnitsText" runat="server" /></td>
            <td><asp:TextBox ID="tbxNumberOfUnits" runat="server" MaxLength="2" Width="25" /></td>
          </tr>
          <tr runat="server" id="trContactAboutCostSharing">
            <td><asp:Label ID="lblContactAboutCostSharingText" runat="server" /></td>
            <td><asp:DropDownList ID="ddlContactAboutCostSharing" runat="server"></asp:DropDownList></td>
          </tr>
        </table>
      </td>
    </tr>
  </table>
</WoundExpert:ContentGroup>

  
</div>
<br runat="server" id="brtag"/>
<!-- ORDER FORM STUFF STARTS HERE -->

<asp:HiddenField runat="server" ID="hdnVisitDate" Value="" />
<a name="OrderForm" id="lnkOrderFormAnchor"></a>
<div id="divOrderTitle" style="display:none;" runat="server">
  <h2 id="headerOrderDocumentName" runat="server"></h2>   
  <div class="cgBodyNoBGNoPad"></div>
</div>

<div id="divSkinSubstituteOrderFormContainer" style="display:none; padding-left:10px; padding-right:10px;" runat="server">
<WoundExpert:ContentGroup ID="cgOrderFacilityInfo" runat="server" CollapsedState="expanded" Collapsible="true" CssClass="cg" BodyCSSClass="cgBodyNoBG" Title="Facility Information">
  <table>
    <tr>
      <td style="vertical-align:top" class="TwoCells">
        <table style="width:100%;">
          <tr runat="server" id="trOrderFacilityName">
            <td><asp:Label ID="lblOrderFacilityNameText" runat="server" /></td>
            <td><asp:TextBox ID="tbxOrderFacilityName" runat="server" /></td>
          </tr>
          <tr runat="server" id="trOrderFacilityPhone">
            <td><asp:Label ID="lblOrderFacilityPhoneText" runat="server" /></td>
            <td>(<asp:TextBox ID="tbxOrderFacilityPhone1" runat="server" MaxLength="3" Width="25" />)<asp:TextBox ID="tbxOrderFacilityPhone2" runat="server" MaxLength="3" Width="25" />-<asp:TextBox ID="tbxOrderFacilityPhone3" runat="server" MaxLength="4" Width="35" /></td>
          </tr>
          <tr runat="server" id="trOrderFacilityFax">
            <td><asp:Label ID="lblOrderFacilityFaxText" runat="server" /></td>
            <td>
                (<asp:TextBox ID="tbxOrderFacilityFax1" runat="server" MaxLength="3" Width="25" />)<asp:TextBox ID="tbxOrderFacilityFax2" runat="server" MaxLength="3" Width="25" />-<asp:TextBox ID="tbxOrderFacilityFax3" runat="server" MaxLength="4" Width="35" />
            </td>
          </tr>
        </table>
      </td>
      <td class="vd">&nbsp;</td>
      <td style="vertical-align:top" class="TwoCells">
        <table style="width:100%;">
          <tr runat="server" id="trClinicianName">
            <td><asp:Label ID="lblClinicianNameText" runat="server" /></td>
            <td><WoundExpert:TextBox ID="tbxClinicianName" runat="server" /></td>
          </tr>
          <tr runat="server" id="trClinicianEmail">
            <td><asp:Label ID="lblClinicianEmailText" runat="server" /></td>
            <td><WoundExpert:TextBox ID="tbxClinicianEmail" runat="server" /></td>
          </tr>
          <tr runat="server" id="trOrderContactName">
            <td><asp:Label ID="lblOrderContactNameText" runat="server" /></td>
            <td><WoundExpert:TextBox ID="tbxOrderContactName" runat="server" /></td>
          </tr>
          <tr runat="server" id="trOrderContactEmail">
            <td><asp:Label ID="lblOrderContactEmailText" runat="server" /></td>
            <td><WoundExpert:TextBox ID="tbxOrderContactEmail" runat="server" /></td>
          </tr>
        </table>
      </td>
    </tr>
  </table>
</WoundExpert:ContentGroup>
<WoundExpert:ContentGroup ID="cgOrderInfo" runat="server" CollapsedState="expanded" Collapsible="true" CssClass="cg" BodyCSSClass="cgBodyNoBG" Title="Order Information">
  <table id="tblOasisOrder" class="grid black DefaultWidth" style="padding-left:10px;" cellpadding="0" cellspacing="0"  runat="server">
    <tr class="gridHeader gridRow">
      <td class="gridCell">Order</td>
      <td class="gridCell">Product Description</td>
      <td class="gridCell">Item #</td>
      <td class="gridCell">Cost</td>
      <td class="gridCell"># of Boxes Ordered</td>
    </tr>
    <tr class="even gridRow">
      <td class="gridCell"><WoundExpert:CheckBox ID="chkOasis3by3point5" runat="server" /></td>
      <td class="gridCell">OASIS Wound Matrix 3x3.5</td>
      <td class="gridCell">8213-1000-33</td>
      <td class="gridCell">$901.30 / box of 10</td>
      <td class="gridCell" style="text-align:center"><WoundExpert:DropDownList ID="ddlOasis3by3point5BoxesOrdered" runat="server" /></td>
    </tr>
    <tr class="odd gridRow">
      <td class="gridCell"><WoundExpert:CheckBox ID="chkOasis3by7" runat="server" /></td>
      <td class="gridCell">OASIS Wound Matrix 3x7</td>
      <td class="gridCell">8213-1000-37</td>
      <td class="gridCell">$1801.10 / box of 10</td>
      <td class="gridCell" style="text-align:center"><WoundExpert:DropDownList ID="ddlOasis3by7BoxesOrdered" runat="server" /></td>
    </tr>
    <tr class="even gridRow">
      <td class="gridCell"><WoundExpert:CheckBox ID="chkOasisUltra3by3point5" runat="server" /></td>
      <td class="gridCell">OASIS Ultra Tri-Layer Matrix 3x3.5</td>
      <td class="gridCell">8213-0000-16</td>
      <td class="gridCell">$787.50 / box of 5</td>
      <td class="gridCell" style="text-align:center"><WoundExpert:DropDownList ID="ddlOasisUltra3by3point5BoxesOrdered" runat="server" /></td>
    </tr>
    <tr class="odd gridRow">
      <td class="gridCell"><WoundExpert:CheckBox ID="chkOasisUltra3by7" runat="server" /></td>
      <td class="gridCell">OASIS Ultra Tri-Layer Matrix 3x7</td>
      <td class="gridCell">8213-0000-18</td>
      <td class="gridCell">$1,417.50 / box of 5</td>
      <td class="gridCell" style="text-align:center"><WoundExpert:DropDownList ID="ddlOasisUltra3by7BoxesOrdered" runat="server" /></td>
    </tr>
    <tr class="even gridRow">
      <td class="gridCell"><WoundExpert:CheckBox ID="chkOasis5by7" runat="server" /></td>
      <td class="gridCell">OASIS Ultra Tri-Layer Matrix 5x7</td>
      <td class="gridCell">8213-0000-13</td>
      <td class="gridCell">$1,559.40 / box of 5</td>
      <td class="gridCell" style="text-align:center"><WoundExpert:DropDownList ID="ddlOasis5by7BoxesOrdered" runat="server" /></td>
    </tr>
    <tr class="odd gridRow">
      <td class="gridCell"><WoundExpert:CheckBox ID="chkOasis7by10" runat="server" /></td>
      <td class="gridCell">OASIS Ultra Tri-Layer Matrix 7x10</td>
      <td class="gridCell">8213-0000-09</td>
      <td class="gridCell">$4,158.35 / box of 5</td>
      <td class="gridCell" style="text-align:center"><WoundExpert:DropDownList ID="ddlOasis7by10BoxesOrdered" runat="server" /></td>
    </tr>
    <tr class="even gridRow">
      <td class="gridCell"><WoundExpert:CheckBox ID="chkOasis7by20" runat="server" /></td>
      <td class="gridCell">OASIS Ultra Tri-Layer Matrix 7x20</td>
      <td class="gridCell">8213-0000-11</td>
      <td class="gridCell">$8,316.70 / box of 5</td>
      <td class="gridCell" style="text-align:center"><WoundExpert:DropDownList ID="ddlOasis7by20BoxesOrdered" runat="server" /></td>
    </tr>
      
  </table>
  <table id="tblNonOasisOrder" runat="server">
    <tr>
      <td style="vertical-align:top" class="TwoCells">
        <table style="width:100%;">
          <tr runat="server" id="trProductDescription">
            <td><asp:Label runat="server" ID="lblProductDescriptionText" /></td>
            <td><asp:RadioButtonList runat="server" ID="rblProductDescription" /></td>
          </tr>
          <tr runat="server" id="trOrderPONumber">
            <td><asp:Label ID="lblOrderPONumberText" runat="server" /></td>
            <td><asp:TextBox ID="tbxOrderPONumber" runat="server" MaxLength="25" /></td>
          </tr>
          <tr runat="server" id="trOrderQuantity">
            <td><asp:Label ID="lblOrderQuantityText" runat="server" /></td>
            <td><WoundExpert:TextBox ID="tbxOrderQuantity" runat="server" MaxLength="2" Width="25" /></td>
          </tr>
          <tr runat="server" id="trOrderPhysicianName">
            <td><asp:Label ID="lblOrderPhysicianNameText" runat="server" /></td>
            <td><WoundExpert:TextBox ID="tbxOrderPhysicianName" runat="server" /></td>
          </tr>
          <tr runat="server" id="trOrderPhysicianNPI">
            <td><asp:Label ID="lblOrderPhysicianNPIText" runat="server" /></td>
            <td><WoundExpert:TextBox ID="tbxOrderPhysicianNPI" runat="server" /></td>
          </tr>
        </table>
      </td>
      <td class="vd">&nbsp;</td>
      <td style="vertical-align:top" class="TwoCells">
        <table style="width:100%;">
          <tr runat="server" id="trRequestedDeliveryDate">
            <td><asp:Label ID="lblRequestedDeliveryDateText" runat="server" /></td>
            <td><asp:TextBox ID="tbxRequestedDeliveryDate" runat="server" onblur="ValidateDate(this.value, $('#spnRequestedDeliveryDateError')); VerifyDateIsFutureDate(this.value, $('#spnRequestedDeliveryDateFutureError'));" />
                <span class="CallOut" id="spnRequestedDeliveryDateError" style="display: none;"><br />* Invalid Date</span>
                <span class="CallOut" id="spnRequestedDeliveryDateFutureError" style="display:none;"><br />* Must be at least 1 day after the current visit date</span>
             </td>
          </tr>
          <tr runat="server" id="trRequestedDeliveryDateWarning" visible="false">
            <td colspan="2">
              <asp:Label runat="server" ID="lblRequestedDeliveryDateWarning" CssClass="CallOut" Text="Standard delivery time: 10:30 AM. For early AM delivery, please call SWAI at 866-233-1001." />
            </td>
          </tr>
          <tr runat="server" id="trOrderProcedureDate">
            <td><asp:Label ID="lblOrderProcedureDateText" runat="server" /></td>
            <td>
              <asp:TextBox ID="tbxOrderProcedureDate" runat="server"  onblur="ValidateDate(this.value, $('#spnOrderProcedureDateError')); VerifyDateIsFutureDate(this.value, $('#spnOrderProcedureDateFutureError'));" />
                <span class="CallOut" id="spnOrderProcedureDateError" style="display: none;"><br />* Invalid Date</span>
                <span class="CallOut" id="spnOrderProcedureDateFutureError" style="display:none;"><br />* Must be at least 1 day after the current visit date</span>
            </td>
          </tr>
          <tr runat="server" id="trOrderProcedureTime">
            <td><asp:Label ID="lblOrderProcedureTimeText" runat="server" /></td>
            <td>
              <WoundExpert:TextBox ID="tbxOrderProcedureTime" runat="server" />
              <span class="CallOut" id="valtbxOrderProcedureTime" style="display: none;"><br />* Invalid Time Format</span>
            </td>
          </tr>
            <tr runat="server" id="trOrderProjectedShipmentDate">
              <td><asp:Label runat="server" ID="lblOrderProjectedShipmentDateText" /></td>
              <td>
                <asp:Label runat="server" ID="lblOrderProjectedShipmentDate" />&nbsp;&nbsp;&nbsp;<asp:Label runat="server" ID="lblOrderProjectedShipmentDateWarning" CssClass="CallOut" style="display:none;" />
                <asp:HiddenField runat="server" ID="hdnOrderProjectedShipmentDate" />
              </td>
            </tr>
            <tr runat="server" id="trOrderProjectedDeliveryDate">
              <td><asp:Label runat="server" ID="lblOrderProjectedDeliveryDateText" /></td>
              <td>
                <asp:Label runat="server" ID="lblOrderProjectedDeliveryDate" />&nbsp;&nbsp;&nbsp;<asp:Label runat="server" ID="lblOrderProjectedDeliveryDateWarning" CssClass="CallOut" style="display:none;" />
                <asp:HiddenField runat="server" ID="hdnOrderProjectedDeliveryDate" />
              </td>
            </tr>
        </table>
      </td>
    </tr>
  </table>
</WoundExpert:ContentGroup>
<WoundExpert:ContentGroup ID="cgDeliveryInfo" runat="server" CollapsedState="expanded" Collapsible="true" CssClass="cg" BodyCSSClass="cgBodyNoBG" Title="Delivery Information">
  <table style="border-spacing:0px;">
    <tr>
      <td style="vertical-align:top; width:340px;" class="TwoCells">
        <table style="width:100%;">
          <tr runat="server" id="trShippingOption">
            <td style="width:173px;"><asp:Label ID="lblShippingOptionText" runat="server" /></td>
            <td><WoundExpert:DropDownList ID="ddlShippingOption" runat="server" /></td>
          </tr>
          <tr runat="server" id="trPaymentMethod">
            <td style="width:173px;"><asp:Label ID="lblPaymentMethodText" runat="server" /></td>
            <td><asp:RadioButtonList ID="rblPaymentMethod" runat="server" onclick="TogglePaymentMethod(this);" /></td>
          </tr>
        </table>
      </td>
      <td></td>
      <td style="vertical-align:top" class="TwoCells"></td>
    </tr>
  </table>

  <table>
    <tr>
      <td style="vertical-align:top; width:340px;">
        <table style="width:100%;">
          <tr runat="server" id="trPurchaserPONumber">
            <td style="width:175px;"><asp:Label ID="lblPurchaserPONumberText" runat="server" /></td>
            <td><WoundExpert:TextBox ID="tbxPurchaserPONumber" runat="server" MaxLength="50" /></td>
          </tr>
          <tr runat="server" id="trNameOfPurchasingOffice">
            <td><asp:Label ID="lblNameOfPurchasingOfficeText" runat="server" /></td>
            <td><WoundExpert:TextBox ID="tbxNameOfPurchasingOffice" runat="server" /></td>
          </tr>
          <tr runat="server" id="trNameOfPurchasingContact">
            <td><asp:Label ID="lblNameOfPurchasingContactText" runat="server" /></td>
            <td><asp:TextBox ID="tbxNameOfPurchasingContact" runat="server" /></td>
          </tr>
          <tr runat="server" id="trPurchasingPhysicianLicense">
            <td><asp:Label ID="lblPurchasingPhysicianLicenseText" runat="server" /></td>
            <td><WoundExpert:TextBox ID="tbxPurchasingPhysicianLicense" runat="server" /></td>
          </tr>
          <tr runat="server" id="trCreditCardWarning" visible="false">
            <td colspan="2">
              <asp:Label ID="lblCreditCardWarningText" runat="server"  CssClass="CallOut"  Text="Smith&Nephew customer support will follow up based on the facility phone # listed to collect credit card information" />
            </td>
          </tr>
        </table>
      </td>
      <td class="vd">&nbsp;</td>
      <td style="vertical-align:top; width:340px;" class="TwoCells">
        <table style="width:100%;">
          <tr runat="server" id="trDeliveryFacilityPhone">
            <td style="width:175px;"><asp:Label ID="lblDeliveryFacilityPhoneText" runat="server" /></td>
            <td>(<asp:TextBox ID="tbxDeliveryFacilityPhone1" runat="server" MaxLength="3" Width="25" />)<asp:TextBox ID="tbxDeliveryFacilityPhone2" runat="server" MaxLength="3" Width="25" />-<asp:TextBox ID="tbxDeliveryFacilityPhone3" runat="server" MaxLength="4" Width="35" /></td>
          </tr>
          <tr runat="server" id="trDeliveryFacilityFax">
            <td><asp:Label ID="lblDeliveryFacilityFaxText" runat="server" /></td>
            <td>(<asp:TextBox ID="tbxDeliveryFacilityFax1" runat="server" MaxLength="3" Width="25" />)<asp:TextBox ID="tbxDeliveryFacilityFax2" runat="server" MaxLength="3" Width="25" />-<asp:TextBox ID="tbxDeliveryFacilityFax3" runat="server" MaxLength="4" Width="35" /></td>
          </tr>
          <tr runat="server" id="trPurchasingPhysicianEmail">
            <td><asp:Label ID="lblPurchasingPhysicianEmailText" runat="server" /></td>
            <td><WoundExpert:TextBox ID="tbxPurchasingPhysicianEmail" runat="server" /></td>
          </tr>
          <tr runat="server" id="trPurchasingContactEmail">
            <td><asp:Label ID="lblPurchasingContactEmailText" runat="server" /></td>
            <td><WoundExpert:TextBox ID="tbxPurchasingContactEmail" runat="server" /></td>
          </tr>
        </table>
      </td>
    </tr>
  </table>
  <hr runat="server" id="hrDeliveryOasis" visible="false" />
  <table>
    <tr>
      <td style="vertical-align:top; width:340px;" class="TwoCells">
        <table style="width:100%;">
        <tr runat="server" id="trCarrier">
            <td><asp:Label ID="lblCarrierText" runat="server" /></td>
            <td><WoundExpert:DropDownList ID="ddlCarrier" runat="server" /></td>
          </tr>
          <tr runat="server" id="trShipTo">
            <td><asp:Label ID="lblShipToText" runat="server" /></td>
            <td><asp:RadioButtonList ID="rblShipTo" runat="server" /></td>
          </tr>
          <tr runat="server" id="trShippingAddress1">
            <td><asp:Label ID="lblShippingAddress1Text" runat="server" /></td>
            <td><asp:TextBox ID="tbxShippingAddress1" runat="server" /></td>
          </tr>
          <tr runat="server" id="trShippingAddress2">
            <td><asp:Label ID="lblShippingAddress2Text" runat="server" /></td>
            <td><WoundExpert:TextBox ID="tbxShippingAddress2" runat="server" /></td>
          </tr>
          <tr runat="server" id="trShippingAddressCity">
            <td><asp:Label ID="lblShippingAddressCityText" runat="server" /></td>
            <td><WoundExpert:TextBox ID="tbxShippingAddressCity" runat="server" /></td>
          </tr>
          <tr runat="server" id="trShippingAddressState">
            <td><asp:Label ID="lblShippingAddressStateText" runat="server" /></td>
            <td><WoundExpert:DropDownList ID="ddlShippingAddressState" runat="server" /></td>
          </tr>
          <tr runat="server" id="trShippingAddressZip" >
            <td><asp:Label ID="lblShippingAddressZipText" runat="server" /></td>
            <td><WoundExpert:TextBox ID="tbxShippingAddressZip" runat="server" MaxLength="5" Width="45" />&nbsp;&nbsp;<WoundExpert:TextBox ID="tbxShippingAddressZip2" runat="server" MaxLength="4" Width="30" />
                <asp:RegularExpressionValidator ID="valShippingAddressZip" runat="server" Display="dynamic" ControlToValidate="tbxShippingAddressZip"
                    ValidationExpression="^\d{5}$" EnableClientScript="true" CssClass="CallOut" Text="*<br />Invalid ZIP Code"
                    ErrorMessage="Shipping Zip code must be in format 12345">
                </asp:RegularExpressionValidator> 
            </td>
          </tr>
        </table>
      </td>
      <td class="vd">&nbsp;</td>
      <td style="vertical-align:top; width:340px;" class="TwoCells">
        <table style="width:100%;">
          <tr runat="server" id="trBillingSameAsShipping">
            <td colspan="2"><WoundExpert:CheckBox ID="chkBillingSameAsShipping" runat="server" /></td>
          </tr>
          <tr runat="server" id="trBillTo">
            <td><asp:Label ID="lblBillToText" runat="server" /></td>
            <td><asp:RadioButtonList ID="rblBillTo" runat="server" onclick="ToggleOasisBillTo(this);" /></td>
          </tr>
          <tr runat="server" id="trBillingAddress1">
            <td><asp:Label ID="lblBillingAddress1Text" runat="server" /></td>
            <td><asp:TextBox ID="tbxBillingAddress1" runat="server" /></td>
          </tr>
          <tr runat="server" id="trBillingAddress2">
            <td><asp:Label ID="lblBillingAddress2Text" runat="server" /></td>
            <td><WoundExpert:TextBox ID="tbxBillingAddress2" runat="server" /></td>
          </tr>
          <tr runat="server" id="trBillingAddressCity">
            <td><asp:Label ID="lblBillingAddressCityText" runat="server" /></td>
            <td><WoundExpert:TextBox ID="tbxBillingAddressCity" runat="server" /></td>
          </tr>
          <tr runat="server" id="trBillingAddressState">
            <td><asp:Label ID="lblBillingAddressStateText" runat="server" /></td>
            <td><WoundExpert:DropDownList ID="ddlBillingAddressState" runat="server" /></td>
          </tr>
          <tr runat="server" id="trBillingAddressZip">
            <td><asp:Label ID="lblBillingAddressZipText" runat="server" /></td>
            <td><WoundExpert:TextBox ID="tbxBillingAddressZip" runat="server" MaxLength="5" Width="45" />&nbsp;&nbsp;<WoundExpert:TextBox ID="tbxBillingAddressZip2" runat="server" MaxLength="4" Width="30" />
                <asp:RegularExpressionValidator ID="valBillingAddressZip" runat="server" Display="dynamic" ControlToValidate="tbxBillingAddressZip"
                    ValidationExpression="^\d{5}$" EnableClientScript="true" CssClass="CallOut" Text="*<br />Invalid ZIP Code"
                    ErrorMessage="Billing Zip code must be in format 12345">
                </asp:RegularExpressionValidator>
            </td>
          </tr>
        </table>
      </td>
    </tr>
  </table>
</WoundExpert:ContentGroup>
</div>

<!-- QV STUFF STARTS HERE -->

<div id="divSkinSubstituteQuickViewDataEntry" style="text-align:left;" runat="server">
    <div id="divIVQuickView" runat="server">
    <div class="cg">
      <h2 id="IVQuickViewHeader" runat="server"></h2>   
      <div class="cgBodyNoBGNoPad"></div>
    </div>
    <table id="tblEligibility" class="padLeft padTop">
      <tr>
        <td><WoundExpert:CheckBox runat="server" ID="chkEligibility" Checked="false" onclick="ToggleRows('tblEligibility', this.checked);" Text="Check the patient's eligibility to Apligraf procedure" /></td>
      </tr>
      <tr id="trEligibility" style="display: none;">
        <td class="padLeft">
          <table>
            <tr runat="server" id="trQVProductRequested">
              <td><asp:Label ID="lblQVProductRequestedText" runat="server" /></td>
              <td>
                <asp:RadioButtonList ID="rblQVProductRequested" runat="server"  />
                <asp:TextBox ID="tbxQVProductRequested" runat="server" Visible="false" />
              </td>
            </tr>
            <tr runat="server" id="trQVUnitsRequested">
              <td><asp:Label runat="server" ID="lblQVUnitsRequestedText" /></td>
              <td><asp:TextBox runat="server" ID="tbxQVUnitsRequested" MaxLength="2" Width="25" /></td>
            </tr>
            <tr runat="server" id="trQVProcedureSetting">
              <td><asp:Label runat="server" ID="lblQVProcedureSettingText" /></td>
              <td><asp:TextBox runat="server" ID="tbxQVProcedureSetting" /></td>
            </tr>
            <tr runat="server" id="trQVDesiredProcedureDate">
              <td><asp:Label runat="server" ID="lblQVDesiredProcedureDateText" /></td>
              <td>
                <asp:TextBox runat="server" ID="dtQVDesiredProcedureDate" onblur="ValidateDate(this.value, $('#spnQVDesiredProcedureDateError')); VerifyDateIsFutureDate(this.value, $('#spnQVDesiredProcedureDateFutureError'));" />
                <asp:Label class="CallOut" ID="lblQVDesiredProcedureDateWarning" runat="server" /><br />
                <span class="CallOut" id="spnQVDesiredProcedureDateError" style="display: none;">* Invalid Date <br /></span>
                <span class="CallOut" id="spnQVDesiredProcedureDateFutureError" style="display:none;">* Must be at least 1 day after the current visit date</span>
              </td>
            </tr>
            <tr runat="server" id="trQVFacilityPlaceOfService">
              <td><asp:Label ID="lblQVFacilityPlaceOfServiceText" runat="server" /></td>
              <td><asp:DropDownList ID="ddlQVFacilityPlaceOfService" runat="server" /></td>
            </tr>
            <tr runat="server" id="trQVPInsuranceParticipatingStatus">
              <td><asp:Label ID="lblQVPInsuranceParticipatingStatusText" runat="server" /></td>
              <td><asp:DropDownList ID="ddlQVPInsuranceParticipatingStatus" runat="server"></asp:DropDownList></td>
            </tr>
            <tr runat="server" id="trQVTreatedPreviously">
              <td><asp:Label runat="server" ID="lblQVTreatedPreviouslyText" /></td>
              <td><WoundExpert:DropDownList runat="server" ID="ddlQVTreatedPreviously" /></td>
            </tr>
            <tr runat="server" id="trQVContactAboutCostSharing">
              <td><asp:Label ID="lblQVContactAboutCostSharingText" runat="server" /></td>
              <td><asp:DropDownList ID="ddlQVContactAboutCostSharing" runat="server"></asp:DropDownList></td>
            </tr>
            <tr runat="server" id="trQVPInsurancePreferredProvider">
              <td><asp:Label ID="lblQVPInsurancePreferredProviderText" runat="server" /></td>
              <td><asp:DropDownList ID="ddlQVPInsurancePreferredProvider" runat="server" /></td>
            </tr>
          </table>
        </td>
      </tr>
      <tr style="display: none;">
        <td class="padLeft">
          <table id="tblRequiredFieldsCompleteIVForm" runat="server">
            <tr>
              <td class="CallOut"><span id="spnIVRequiredFieldsComplete"></span></td>
            </tr>
            <tr>
              <td><a href="#IVForm" id="lnkOpenFullIV">Click here to show full Insurance Verfication form for editing</a></td>
            </tr>
          </table>
        </td>
      </tr>
    </table>
  </div>
  <br />
  <div id="divOrderQuickView" runat="server">
  <div class="cg">
    <h2 id="OrderQuickViewHeader" runat="server"></h2>   
    <div class="cgBodyNoBGNoPad"></div>
  </div>
    <table id="tblOrder" class="padLeft padTop">
      <tr>
        <td><WoundExpert:CheckBox runat="server" ID="chkOrder" Checked="false" onclick="ToggleRows('tblOrder', this.checked);" /></td>
      </tr>
      <tr id="trOrder" style="display: none;">
        <td class="padLeft">
          <table>
            <tr runat="server" id="trQVProductDescription">
              <td><asp:Label runat="server" ID="lblQVProductDescriptionText" /></td>
              <td><asp:RadioButtonList runat="server" ID="rblQVProductDescription" /></td>
            </tr>
            <tr runat="server" id="trQVProcedureDate">
              <td><asp:Label runat="server" ID="lblQVProcedureDateText" /></td>
              <td>
                <asp:TextBox ID="dtQVProcedureDate" runat="server" onblur="ValidateDate(this.value, $('#spnQVProcedureDateError')); VerifyDateIsFutureDate(this.value, $('#spnQVProcedureDateFutureError'));" />
                <span class="CallOut" id="spnQVProcedureDateError" style="display: none;"><br />* Invalid Date</span>
                <span class="CallOut" id="spnQVProcedureDateFutureError" style="display:none;"><br />* Must be at least 1 day after the current visit date</span>
              </td>
            </tr>
            <tr runat="server" id="trQVProcedureTime">
              <td><asp:Label runat="server" ID="lblQVProcedureTimeText" /></td>
              <td>
                <asp:TextBox runat="server" ID="tbxQVProcedureTime" />
                <span class="CallOut" id="valtbxQVProcedureTime" style="display: none;"><br />* Invalid Time Format</span>
              </td>
            </tr>
            <tr runat="server" id="trQVProjectedShipmentDate">
              <td><asp:Label runat="server" ID="lblQVProjectedShipmentDateText" /></td>
              <td>
                <asp:Label runat="server" ID="lblQVProjectedShipmentDate" />&nbsp;&nbsp;&nbsp;<asp:Label runat="server" ID="lblQVProjectedShipmentDateWarning" CssClass="CallOut" style="display:none;" />
              </td>
            </tr>
            <tr runat="server" id="trQVProjectedDeliveryDate">
              <td><asp:Label runat="server" ID="lblQVProjectedDeliveryDateText" /></td>
              <td>
                <asp:Label runat="server" ID="lblQVProjectedDeliveryDate" />&nbsp;&nbsp;&nbsp;<asp:Label runat="server" ID="lblQVProjectedDeliveryDateWarning" CssClass="CallOut" style="display:none;" />
              </td>
            </tr>
            <tr runat="server" id="trQVQuantity">
              <td><asp:Label runat="server" ID="lblQVQuantityText" /></td>
              <td><asp:TextBox runat="server" ID="tbxQVQuantity" MaxLength="2" Width="25"/></td>
            </tr>
            <tr runat="server" id="trQVRequestedDeliveryDate">
              <td><asp:Label ID="lblQVRequestedDeliveryDateText" runat="server" /></td>
              <td><asp:TextBox ID="tbxQVRequestedDeliveryDate" runat="server" onblur="ValidateDate(this.value, $('#spnQVRequestedDeliveryDateError')); VerifyDateIsFutureDate(this.value, $('#spnQVRequestedDeliveryDateFutureError'));" />
                <span class="CallOut" id="spnQVRequestedDeliveryDateError" style="display: none;"><br />* Invalid Date</span>
                <span class="CallOut" id="spnQVRequestedDeliveryDateFutureError" style="display:none;"><br />* Must be at least 1 day after the current visit date</span>
              </td>
            </tr>
            <tr runat="server" id="trQVRequestedDeliveryDateWarning" visible="false">
              <td colspan="2">
                <asp:Label runat="server" ID="lblQVRequestedDeliveryDateWarning" CssClass="CallOut" Text="Standard delivery time: 10:30 AM. For early AM delivery, please call SWAI at 866-233-1001." />
              </td>
            </tr>
            <tr runat="server" id="trQVPONumber">
              <td><asp:Label runat="server" ID="lblQVPONumberText" /></td>
              <td><asp:TextBox runat="server" ID="tbxQVPONumber" MaxLength="25" /></td>
            </tr>
            <tr runat="server" id="trQVCarrierOption">
              <td><asp:Label runat="server" ID="lblQVCarrierOptionText" /></td>
              <td><WoundExpert:DropDownList runat="server" ID="ddlQVCarrierOption" /></td>
            </tr>
          <tr runat="server" id="trQVShipTo">
            <td><asp:Label ID="lblQVShipToText" runat="server" /></td>
            <td><asp:RadioButtonList ID="rblQVShipTo" runat="server" onclick="ToggleShipTo(this);" /></td>
          </tr>
          <tr runat="server" id="trQVShippingAddress1">
            <td><asp:Label ID="lblQVShippingAddress1Text" runat="server" /></td>
            <td><asp:TextBox ID="tbxQVShippingAddress1" runat="server" /></td>
          </tr>
          <tr runat="server" id="trQVShippingAddress2">
            <td><asp:Label ID="lblQVShippingAddress2Text" runat="server" /></td>
            <td><WoundExpert:TextBox ID="tbxQVShippingAddress2" runat="server" /></td>
          </tr>
          <tr runat="server" id="trQVShippingAddressCity">
            <td><asp:Label ID="lblQVShippingAddressCityText" runat="server" /></td>
            <td><WoundExpert:TextBox ID="tbxQVShippingAddressCity" runat="server" /></td>
          </tr>
          <tr runat="server" id="trQVShippingAddressState">
            <td><asp:Label ID="lblQVShippingAddressStateText" runat="server" /></td>
            <td><WoundExpert:DropDownList ID="ddlQVShippingAddressState" runat="server"  /></td>
          </tr>
          <tr runat="server" id="trQVShippingAddressZip">
            <td><asp:Label ID="lblQVShippingAddressZipText" runat="server" /></td>
            <td><WoundExpert:TextBox ID="tbxQVShippingAddressZip" runat="server" MaxLength="5" Width="45" />&nbsp;&nbsp;<WoundExpert:TextBox ID="tbxQVShippingAddressZip2" runat="server" MaxLength="4" Width="30" /></td>
          </tr>
          </table>
        </td>
      </tr>
      <tr style="display: none;">
        <td class="padLeft">
          <table id="tblRequiredFieldsCompleteOrderForm" runat="server">
            <tr>
              <td class="CallOut"><span id="spnOrderRequiredFieldsComplete"></span></td>
            </tr>
            <tr>
              <td><a href="#OrderForm" id="lnkOpenFullOrder">Click here to show full Order form for editing</a></td>
            </tr>
          </table>
        </td>
      </tr>
    </table>
  </div>
    <br />
    
  </div>

<div id="divQVSendPreliminaryOrder" runat="server" style="width:100%;text-align:center;">
  <input type='checkbox' ID='chkSendPreliminaryOrder_SkinSubstitute' runat='server' checked="checked"/>
  <asp:Label ID="lblQVSendFormText" runat="server" AssociatedControlID="chkSendPreliminaryOrder_SkinSubstitute"></asp:Label>
  <br />
  <br />
  <div runat="server" id="divQVFooter" visible="false">
    <asp:Label ID='lblQVFooter' runat='server' />
    <br />
    <br />
  </div>
</div>

<div id="divOasisWarning" runat="server" style="width:100%;" visible="false">
  <span style="font-weight:bold; text-decoration:underline;">Manufacturer's Notes:</span>
  <ul style="list-style:square outside;">
    <li>Purchases in complete box quantities only</li>
    <li>Prices may change at any time</li>
    <li>All accepted orders ship F.O.B. origin, freight included for ground delivery</li>
    <li>Orders must be received by 1:00pm Central to ship same day.</li>
    <li>By placing order, Purchaser agrees to the terms & conditions.</li>
    <li>If you have questions please call, 1-800-441-8227.</li>
  </ul>
</div>
<div id="divQVAttestationTitle" runat="server" style="width:100%; padding-left:25px; font-weight:bold;" visible="false">
     <asp:Label runat="server" id="lblAttestationTitle"></asp:Label>
</div>
<br />
<div id="divFooters" runat="server" class="Section centered Footer">
    <asp:Label runat="server" id="lblPhysicianFooter"></asp:Label>
</div>
<div id="divQVAcknowledgement" runat="server" class="QVAcknowledgementText" Visible="false">
    <asp:Checkbox runat="server" id="chkAcknowledgement" CssClass="AcceptedAgreement"></asp:Checkbox>
    <asp:Label ID="lblQVAcknowledgementText" runat="server" AssociatedControlID="chkAcknowledgement" CssClass="AcknowledgementText"></asp:Label>
</div>
<br />
<script type="text/javascript" src="../include/InitializeSupportingDocumentation.js" ></script>
<script type="text/javascript" src="../include/SkinSubstituteQuickView.js" ></script>
<script type="text/javascript" src="../include/TimeControlMethods.js" ></script>
<script language="javascript" type="text/javascript" src="../include/underscore.min.js"></script>

<script type ="text/javascript">
    _.templateSettings = {
        interpolate: /\{\{(.+?)\}\}/g,      // print value: {{ value_name }}
        evaluate: /\{%([\s\S]+?)%\}/g,   // excute code: {% code_to_execute %}
        escape: /\{%-([\s\S]+?)%\}/g
    }; // escape HTML: {%- <script> %} prints &lt;script&gt;

    var SelectedWounds = [];
    var ResetPrimary = false;
    var ResetSecondary = false;
    var isValidPhysicianSignature = true;

    $(document).ready(function () {        
        if (typeof (InitializeQuickViewForIV) === 'function')           
            InitializeQuickViewForIV();                 
        else
            IVRequiredFields = null;

        if ($("#<%= hdnIVDocumentType.ClientID %>").val() == "SkinSubstituteSmithNephewIVDocument") {
            SetPriorAuthorizationIVRequiredField();
            $("#<%= chkPriorAuthorizationServices.ClientID %>").on("click", function () {
                if ($(this).is(":checked")) {
                    $("#<%= chkPriorAuthorizationServices.ClientID %>").val('true');
                }
                else {
                        $("#<%= chkPriorAuthorizationServices.ClientID %>").val('');
                    }
                });
        }

        if (typeof (InitializeQuickViewForOrder) === 'function')
            InitializeQuickViewForOrder();
        else
            OrderRequiredFields = null;
        let checkboxes = $('#tblWoundInformationWoundList input[type=checkbox]:checked');

        $.each(checkboxes, function (i) {
            if (checkboxes[i].id.indexOf('chkWound') !== -1) {
                let chk = checkboxes[i];
                if (chk.checked) {
                    let trWoundInformationWoundQuestion = $(chk).parent().parent().next('tr');
                    let ddlwound = trWoundInformationWoundQuestion.find('select');
                    let lblspan = trWoundInformationWoundQuestion.find('span');
                    let PrimaryDiagnosisCodeObj = ddlwound.filter('.clsddlWoundICD10PrimaryCode');
                    let SecondaryDiagnosisCodeObj = ddlwound.filter('.clsddlWoundICD10SecondaryCode');                    

                    if (PrimaryDiagnosisCodeObj.attr('id') !== undefined) {

                        let woundLabel = $("#" + PrimaryDiagnosisCodeObj.attr('id').replace('ddlWoundICD10PrimaryCode', 'lblWound')).text();
                        let statusMessage = woundLabel.substring(0, woundLabel.indexOf('-'));

                        if (PrimaryDiagnosisCodeObj.prop('selectedIndex') === 0 || typeof PrimaryDiagnosisCodeObj.attr('id') === 'undefined') {
                            let lblPrimaryId = $('#' + PrimaryDiagnosisCodeObj.attr('id').replace('ddlWoundICD10PrimaryCode', 'lblWoundICD10Primary')).get(0).innerText;
                            PrimaryDiagnosisCodeObj.attr('statusmessage', statusMessage + ' - ' + lblPrimaryId);
                            IVRequiredFields.push(PrimaryDiagnosisCodeObj);
                        }
                        if (SecondaryDiagnosisCodeObj.prop('selectedIndex') === 0 || typeof SecondaryDiagnosisCodeObj.attr('id') === 'undefined') {
                            let lblSecondaryId = $('#' + SecondaryDiagnosisCodeObj.attr('id').replace('ddlWoundICD10SecondaryCode', 'lblWoundICD10Secondary')).get(0).innerText;
                            SecondaryDiagnosisCodeObj.attr('statusmessage', statusMessage + ' - ' + lblSecondaryId);
                            IVRecommendedFields.push(SecondaryDiagnosisCodeObj);
                        }
                    }

                    let txtICD10IDs = trWoundInformationWoundQuestion.find('input');
                    const woundLabel = $(chk).next().find('span').text();
                    const woundNo = woundLabel.substring(0, woundLabel.indexOf('-'));

                    $.each(txtICD10IDs, function (i) {                        
                        if (this.id.indexOf('txtICD10MainSearch_TxttxtICD10MainSearch') !== -1) {
                            $(this).addClass('required');
                            $(this).attr('statusmessage', woundNo + '- Primary Diagnosis');
                            IVRequiredFields.push($(this));
                        }
                        else if (this.id.indexOf('txtICD10SecondarySearch_TxttxtICD10SecondarySearch') !== -1) {
                            $(this).addClass('recommended');
                            $(this).attr('statusmessage', woundNo + '- Secondary Diagnosis');
                            IVRecommendedFields.push($(this));
                        }
                    });

                }
            }
        });
        if ($('#cstEmergencyContactPhone')[0]) {
            ValidatorEnable($('#cstEmergencyContactPhone')[0], true);
            $('#cstEmergencyContactPhone').hide();
        }
        if ($('#cstCaregiverPhone')[0]) {
            ValidatorEnable($('#cstCaregiverPhone')[0], true);
            $('#cstCaregiverPhone').hide();
        }
        if ($('#cstPrimaryInsurancePhone')[0]) {
            ValidatorEnable($('#cstPrimaryInsurancePhone')[0], true);
            $('#cstPrimaryInsurancePhone').hide();
        }
        if ($('#cstSecondaryInsurancePhone')[0]) {
            ValidatorEnable($('#cstSecondaryInsurancePhone')[0], true);
            $('#cstSecondaryInsurancePhone').hide();
        }
        if ($('#cstTertiaryInsurancePhone')[0]) {
            ValidatorEnable($('#cstTertiaryInsurancePhone')[0], true);
            $('#cstTertiaryInsurancePhone').hide();
        }
        if ($('#cstFacilityPhone')[0]) {
            ValidatorEnable($('#cstFacilityPhone')[0], true);
            $('#cstFacilityPhone').hide();
        }
        if ($('#cstPhysicianFax')[0]) {
            ValidatorEnable($('#cstPhysicianFax')[0], true);
            $('#cstPhysicianFax').hide();
        }
        if ($('#cstFacilityFax')[0]) {
            ValidatorEnable($('#cstFacilityFax')[0], true);
            $('#cstFacilityFax').hide();
        }
        if ($('#cstFacilityContactPhone')[0]) {
            ValidatorEnable($('#cstFacilityContactPhone')[0], true);
            $('#cstFacilityContactPhone').hide();
        }
        if ($('#cstPhysicianPhone')[0]) {
            ValidatorEnable($('#cstPhysicianPhone')[0], true);
            $('#cstPhysicianPhone').hide();
        }
        if ($('#cstFacilityContactFax')[0]) {
            ValidatorEnable($('#cstFacilityContactFax')[0], true);
            $('#cstFacilityContactFax').hide();
        }
        LoadTimeControls();
        SetPrePopulation();

        if (typeof fromIVEditor != 'undefined') {
            $('#lnkOpenFullOrder').click(function () { $('#<%= divIVQuickView.ClientID %>').insertBefore('#lnkOrderFormAnchor'); });
            $('#<%= divOrderQuickView.ClientID %>').css('background-color', '#ECEDEF');
            $('#<%= divOrderTitle.ClientID %>').css('background-color', '#ECEDEF');
            $('#<%= divSkinSubstituteOrderFormContainer.ClientID %>').css('background-color', '#ECEDEF');
        }

        if (typeof fromOrderEditor != 'undefined') {
            $('#<%= divIVQuickView.ClientID %>').insertAfter('#<%= divOrderQuickView.ClientID %>');
            $('#lnkIVFormAnchor').insertAfter('#<%= divIVQuickView.ClientID %>');
            $('#<%= divIVTitle.ClientID %>').insertAfter('#lnkIVFormAnchor');
            $('#<%= divIVForm.ClientID %>').insertAfter('#<%= divIVTitle.ClientID %>');
            $('#<%= divIVQuickView.ClientID %>').css('background-color', '#ECEDEF');
            $('#<%= divIVTitle.ClientID %>').css('background-color', '#ECEDEF');
            $('#<%= divIVForm.ClientID %>').css('background-color', '#ECEDEF');
        }

        $('#lnkOpenFullIV').click(function () { ToggleDiv($('#<%= divIVForm.ClientID %>'), true); ToggleDiv($('#<%= divIVTitle.ClientID %>'), true); ToggleDiv($('#<%= divIVQuickView.ClientID %>'), false); });
        $('#lnkOpenFullOrder').click(function () { ToggleDiv($('#<%= divSkinSubstituteOrderFormContainer.ClientID %>'), true); ToggleDiv($('#<%= divOrderTitle.ClientID %>'), true); ToggleDiv($('#<%= divOrderQuickView.ClientID %>'), false); });


        $('#<%= tbxPatientName.ClientID %>').attr('keepDisabled', 'true');



        if ($('#<%= hdnProductName.ClientID %>').val() != "Oasis Matrix" && ($('#<%= rblShipTo.ClientID %>').find('input:checked').val() == "Facility Address" || $('#<%= rblShipTo.ClientID %>').find('input:checked').val() == "Facility")) {
            $('#<%= tbxShippingAddress1.ClientID  %>').attr("keepDisabled", "true");
            $('#<%= tbxShippingAddress2.ClientID  %>').attr("keepDisabled", "true");
            $('#<%= tbxShippingAddressCity.ClientID  %>').attr("keepDisabled", "true");
            $('#<%= ddlShippingAddressState.ClientID  %>').attr("keepDisabled", "true");
            $('#<%= tbxShippingAddressZip.ClientID  %>').attr("keepDisabled", "true");
            $('#<%= tbxShippingAddressZip2.ClientID  %>').attr("keepDisabled", "true");
        }


        if ($('#<%= rblQVShipTo.ClientID %>').find('input:checked').val() == "Facility Address" || $('#<%= rblShipTo.ClientID %>').find('input:checked').val() == "Facility") {
            $('#<%= tbxQVShippingAddress1.ClientID  %>').attr("keepDisabled", "true");
            $('#<%= tbxQVShippingAddress2.ClientID  %>').attr("keepDisabled", "true");
            $('#<%= tbxQVShippingAddressCity.ClientID  %>').attr("keepDisabled", "true");
            $('#<%= ddlQVShippingAddressState.ClientID  %>').attr("keepDisabled", "true");
            $('#<%= tbxQVShippingAddressZip.ClientID  %>').attr("keepDisabled", "true");
            $('#<%= tbxQVShippingAddressZip2.ClientID  %>').attr("keepDisabled", "true");
        }

        LoadDateControls();

        ToggleRows('tblEligibility', $('#<%= chkEligibility.ClientID %>').is(':checked'));
        ToggleRows('tblOrder', $('#<%= chkOrder.ClientID %>').is(':checked'));
        ToggleRows('tblPriorAuthorization', $('#<%= chkPriorAuthorization.ClientID %>').is(':checked'));
        ToggleRows('tblPriorAuthorizationServices', $('#<%= chkPriorAuthorizationServices.ClientID %>').is(':checked'));

        $('#<%= tbxFacilityMedicareContractor.ClientID %>').blur(function () {
            if ($('#<%= tbxFacilityMedicareContractor.ClientID %>').val() == '') {
                $('#<%= lblFacilityMedicareContractorWarning.ClientID %>').show();
            }
            else {
                $('#<%= lblFacilityMedicareContractorWarning.ClientID %>').hide();
            }
        });

        $('#<%= tbxFacilityMedicareContractor.ClientID %>').blur();

        $('#<%= hdnOrderProjectedShipmentDate.ClientID %>').val($('#<%= lblOrderProjectedShipmentDate.ClientID %>').text());
        $('#<%= hdnOrderProjectedDeliveryDate.ClientID %>').val($('#<%= lblOrderProjectedDeliveryDate.ClientID %>').text());

        ValidateItem($('#<%= ddlInSNF.ClientID %>'), $('#<%= tbxNoOfDays.ClientID %>'));
        ValidateItem($('#<%= ddlPatientInNursingHome.ClientID %>'), $('#<%= ddlInNursingHomeOver100Days.ClientID %>'));
        checkIVRequiredFields();
        checkOrderRequiredFields();
        $('#<%= ddlFacilityTreatmentSetting.ClientID %>').change(function () {
            ToggleItemFromYesNoDDL($('#<%= ddlFacilityTreatmentSetting.ClientID %>'), $('#<%= trFacilityTreatmentSettingOther.ClientID %>'), 'Other')
            if ($('#<%= ddlFacilityTreatmentSetting.ClientID %>').val() != 'Other')
                $('#<%= tbxFacilityTreatmentSettingOther.ClientID%>').val('');
        });

        if (CheckMaxICD9Codes()) {
            $('#<%= tblICD9Codes.ClientID %> input:checkbox').filter(':not(:checked)').attr("keepDisabled", true);
        }

        if (CheckMaxICD10Codes()) {
            $('#<%= tblICD10Codes.ClientID %> input:checkbox').filter(':not(:checked)').attr("keepDisabled", true);
        }

        // submit stuff
        $("input.SubmitButton").bind('PostShowWorkingWindow', quickViewPostShowWorkingWindow);

        OverrideSupportingDocSubmit = function (jsonObject) {
            $("#<%= hdnSupportingDocumentationTO.ClientID %>").val(JSON.stringify(jsonObject));
            clearedSubmit();
        }

        //Acknowledgement Required field validation
        SetAcknowledgementIVRequiredFields();
        $("#<%= chkAcknowledgement.ClientID %>").on("click", function () {
            if ($(this).is(":checked")) {
                $("#<%= chkAcknowledgement.ClientID %>").val('true');
            }
            else {
                $("#<%= chkAcknowledgement.ClientID %>").val('');
            }
        });
    });

    function SetAcknowledgementIVRequiredFields() {

        let chkacknowledgeid = $("#<%= chkAcknowledgement.ClientID %>");
        if (chkacknowledgeid.length) {
            chkacknowledgeid.attr('statusmessage', 'Certification & Acknowledgement');
            IVRequiredFields.push(chkacknowledgeid);
        }

        if (chkacknowledgeid.get(0).checked) {
            chkacknowledgeid.val('true');
        }
        else {
            chkacknowledgeid.val('');
        }
    }

    function SetPriorAuthorizationIVRequiredField() {       
        let chkPriorAuthorizationServicesId = $("#<%= chkPriorAuthorizationServices.ClientID %>");      

        if ($(chkPriorAuthorizationServicesId).prop('checked')) {
            chkPriorAuthorizationServicesId.val('true');
        }
        else {
            chkPriorAuthorizationServicesId.val('');
        }
    }


    function TogglePriorAuthorization(checked) {

        if (checked) {
            $("#<%= trPriorAuthorizationProductSelectionLabel.ClientID %>").show();
            $("#<%= trPriorAuthorizationProductSelectionRBL.ClientID %>").show();
        }
        else {
            $("#<%= trPriorAuthorizationProductSelectionLabel.ClientID %>").hide();
            $("#<%= trPriorAuthorizationProductSelectionRBL.ClientID %>").hide();
        }
    }

    function ValidateFutureDate(id, value) {
        var idIndex = id.charAt(id.length - 1);
        VerifyDateIsFutureDate(value, $('#spnProcedureDateFutureError' + idIndex));
    }
    function ValidateProcedureDate(id, value) {
        var idIndex = id.charAt(id.length - 1);
        ValidateDate(value, $('#spnProcedureDateError' + idIndex));
    }

    function SelectedWoundsDataInModify(existingWoundsData) {
        for (existingWoundIndex = 0; existingWoundIndex < existingWoundsData.length; existingWoundIndex++) {
            let woundQuestionInit = { 'WoundDocumentID': existingWoundsData[existingWoundIndex].WoundDocumentID, 'WoundTreatedPreviouslyID': '', 'WoundTreatedPreviously': existingWoundsData[existingWoundIndex].WoundTreatedPreviously, 'ProductUsedToTreatWoundID': '', 'ProductUsedToTreatWound': existingWoundsData[existingWoundIndex].ProductUsedToTreatWound, 'NumberOfPreviousApplicationsID': '', 'NumberOfPreviousApplications': existingWoundsData[existingWoundIndex].NumberOfPreviousApplications, 'WoundOtherID': '', 'WoundOther': existingWoundsData[existingWoundIndex].WoundOther, 'WoundFreeOfInfection': existingWoundsData[existingWoundIndex].WoundFreeOfInfection }
            SelectedWounds.push(woundQuestionInit);
        }
    }

    function ToggleWoundTreatmentSkinSubstitute(ddl, woundDocumentID) {
        let id = ddl.attr('id');
        let skinSubstituteLabel = $("#" + id.replace("ddlWoundTreatmentSkinSubstitute", "lblWoundTreatmentSubstitute")).text();
        let woundData = SelectedWounds.filter(function (wound) { return wound.WoundDocumentID.toString() === woundDocumentID.toString() })[0] || {};

        let trSkinSubstituteProductsUsed = $('#' + id.replace('ddlWoundTreatmentSkinSubstitute', 'trSkinSubstituteProductsUsed'));
        let trNumberOfPreviousApplications = $('#' + id.replace('ddlWoundTreatmentSkinSubstitute', 'trNumberOfPreviousApplications'));

        if (ddl.val() === 'Yes') {
            if ($("#<%= hdnIVDocumentType.ClientID %>").val() !== "SkinSubstituteTidesMedicalIVDocument") {
                trSkinSubstituteProductsUsed.show();
                trNumberOfPreviousApplications.show();
            }
            woundData.WoundTreatedPreviously = true;
        }
        else {
            trSkinSubstituteProductsUsed.hide();
            trNumberOfPreviousApplications.hide();
            woundData.WoundTreatedPreviously = false;
            if (ddl.val() === "") {
                let woundLabel = $("#" + id.replace('ddlWoundTreatmentSkinSubstitute', 'lblWound')).text();
                let statusMessage = woundLabel.substring(0, woundLabel.indexOf('-'));
                ddl.attr('statusmessage', statusMessage + ' - ' + skinSubstituteLabel);
                IVRequiredFields.push(ddl);
            }
        }

        SelectedWounds.forEach(function (element, index) {
            if (element.WoundDocumentID == woundDocumentID) {
                SelectedWounds[index].WoundDocumentID = woundDocumentID;
                SelectedWounds[index].WoundTreatedPreviously = woundData.WoundTreatedPreviously;
            }
        })
    }
    function GetSelectedDiagnosisCode(ddlObject) {
        let selectedValue = ddlObject[0].value;
        let ddlId, lblId;
        let ddlDiagnosis = $('#' + ddlObject[0].id);
        if (ddlObject.attr('id').indexOf('ddlWoundICD10PrimaryCode') !== -1) {
            ddlId = ddlObject.attr('id').replace('ddlWoundICD10PrimaryCode', 'lblWoundICD10Primaryshow');
            lblId = $("#" + ddlObject.attr('id').replace('ddlWoundICD10PrimaryCode', 'lblWoundICD10Primary')).text();
            if (selectedValue === "") {
                let woundLabel = $("#" + ddlObject.attr('id').replace('ddlWoundICD10PrimaryCode', 'lblWound')).text();
                let statusMessage = woundLabel.substring(0, woundLabel.indexOf('-'));
                ddlDiagnosis.attr('statusmessage', statusMessage + ' - ' + lblId);
                IVRequiredFields.push(ddlDiagnosis);
            }
        }
        else {
            ddlId = ddlObject.attr('id').replace('ddlWoundICD10SecondaryCode', 'lblWoundICD10Secondaryshow');
            lblId = $("#" + ddlObject.attr('id').replace('ddlWoundICD10SecondaryCode', 'lblWoundICD10Secondary')).text();
            if (selectedValue === "") {
                let woundLabel = $("#" + ddlObject.attr('id').replace('ddlWoundICD10SecondaryCode', 'lblWound')).text();
                let statusMessage = woundLabel.substring(0, woundLabel.indexOf('-'));
                ddlDiagnosis.attr('statusmessage', statusMessage + ' - ' + lblId);
                IVRecommendedFields.push(ddlDiagnosis);
            }
        }
        $('#' + ddlId).text(selectedValue);
    }

    function ICD10Added(icd10Code) {
        var id = icd10Code.attr('id');
        var lnkId;
        if (id) {

            if (id.indexOf('txtICD10MainSearch_TxttxtICD10MainSearch') !== -1) {
                lnkId = id.replace('txtICD10MainSearch_TxttxtICD10MainSearch', 'lnkWoundICD10PrimaryRemove');
                let lblclientIdPrefix = id.split("txtICD10MainSearch_TxttxtICD10MainSearch");
                var lblid = lblclientIdPrefix + "lblWoundICD10Primaryshow";
                var lblICD10Code = lblid.replace(',', '');
                $("#" + lblICD10Code).text(icd10Code.context.value);
                let hdnPrimaryICD10ID = lblICD10Code.replace('lblWoundICD10Primaryshow', 'hdnWoundICD10Primary');
                $("#" + hdnPrimaryICD10ID).val(icd10Code.context.value);
                $('#' + lnkId).show();
            }
            else {
                lnkId = id.replace('txtICD10SecondarySearch_TxttxtICD10SecondarySearch', 'lnkWoundICD10SecondaryRemove');
                let lblclientIdPrefix = id.split("txtICD10SecondarySearch_TxttxtICD10SecondarySearch");
                var lblid = lblclientIdPrefix + "lblWoundICD10Secondaryshow";
                var lblICD10Code = lblid.replace(',', '');
                $("#" + lblICD10Code).text(icd10Code.context.value);
                let hdnSecondaryICD10ID = lblICD10Code.replace('lblWoundICD10Secondaryshow', 'hdnWoundICD10Secondary');
                $("#" + hdnSecondaryICD10ID).val(icd10Code.context.value);
                $('#' + lnkId).show();
            }
        }
    }

    function ToggleWoundQuestions(chkID) {
        let woundDocumentID = chkID.val();
        let trWoundInformationWoundQuestion = $(chkID).parent().parent().next('tr');

        let trWoundICD10PrimaryCode = trWoundInformationWoundQuestion.find('tr').filter('.trWoundICD10PrimaryCodecls');
        let lblWoundICD10PrimaryCode = trWoundInformationWoundQuestion.find('span').filter('.clslblWoundICD10Primaryshow');
        let trWoundICD10SecondaryCode = trWoundInformationWoundQuestion.find('tr').filter('.trWoundICD10SecondaryCodecls');
        let lblWoundICD10SecondaryCode = trWoundInformationWoundQuestion.find('span').filter('.clslblWoundICD10Secondaryshow');
        let trSkinSubstituteProductsUsed = trWoundInformationWoundQuestion.find('tr').filter('.trSkinSubstituteProductsUsedcls');
        let trNumberOfPreviousApplications = trWoundInformationWoundQuestion.find('tr').filter('.trNumberOfPreviousApplicationscls');
        let SkinSubstituteProductsUsedID = trWoundInformationWoundQuestion.find('input').filter('.clstxtSkinSubstituteProductsUsed').attr('id');
        let NumberOfPreviousApplicationsID = trWoundInformationWoundQuestion.find('input').filter('.clstxtNumberOfPreviousApplications').attr('id');
        let skinSubstituteProductUsed = trWoundInformationWoundQuestion.find('select').filter('.clsddlWoundTreatmentSkinSubstitute').attr('id');
        let lnkWoundICD10PrimaryRemove = trWoundInformationWoundQuestion.find('a').filter('.lnkWoundICD10PrimaryRemovecls');
        let lnkWoundICD10SecondaryRemove = trWoundInformationWoundQuestion.find('a').filter('.lnkWoundICD10SecondaryRemovecls');
        let skinSubstituteProductUsedelement = $('#' + skinSubstituteProductUsed);
        const trWoundOther = trWoundInformationWoundQuestion.find('tr').filter('.trWoundOthercls');
        const WoundOtherID = trWoundInformationWoundQuestion.find('input').filter('.clstxtWoundOther').attr('id');
        const trWoundFreeOfInfection = trWoundInformationWoundQuestion.find('tr').filter('.trWoundFreeOfInfectioncls');
        const WoundFreeOfInfectionID = trWoundInformationWoundQuestion.find('select').filter('.clsddlWoundFreeOfInfection').attr('id');
        const woundFreeOfInfectionelement = $('#' + WoundFreeOfInfectionID);
        const trWoundTreatmentSkinSubstitute = trWoundInformationWoundQuestion.find('tr').filter('.trWoundTreatmentSkinSubstitutecls');

        let WoundICD10PrimaryCodeID = trWoundInformationWoundQuestion.find('select').filter('.clsddlWoundICD10PrimaryCode');

        if (WoundICD10PrimaryCodeID.length === 0) {
            let txtICD10IDs = trWoundInformationWoundQuestion.find('input');

            $.each(txtICD10IDs, function (i) {

                let skinSubstituteProductUsedLabel = $('#' + this.id.replace('txtICD10MainSearch_TxttxtICD10MainSearch', 'lblWoundTreatmentSubstitute')).text();
                let woundLabel = $('#' + this.id.replace('txtICD10MainSearch_TxttxtICD10MainSearch', 'lblWound')).text();
                let woundSecondaryLabel = $('#' + this.id.replace('txtICD10SecondarySearch_TxttxtICD10SecondarySearch', 'lblWound')).text();
                let primaryDiagElementLabel = $('#' + this.id.replace('txtICD10MainSearch_TxttxtICD10MainSearch', 'lblWoundICD10Primary')).text();
                let secondaryDiagElementLabel = $('#' + this.id.replace('txtICD10SecondarySearch_TxttxtICD10SecondarySearch', 'lblWoundICD10Secondary')).text();
                let woundFreeOfInfectionLabel = $('#' + this.id.replace('txtICD10MainSearch_TxttxtICD10MainSearch', 'lblWoundFreeOfInfection')).text();

                if (this.id.indexOf('txtICD10MainSearch_TxttxtICD10MainSearch') !== -1) {
                    $(this.id).addClass('required');
                    let primaryICD10ID = this.id;
                    let addRequired = true;

                    if (chkID.prop('checked')) {
                        trWoundInformationWoundQuestion.show();
                        $.each(IVRequiredFields, function (i) {
                            if (IVRequiredFields[i] !== undefined) {
                                if ($("#<%= hdnIVDocumentType.ClientID %>").val() != "SkinSubstituteLifeNetIVDocument") {
                                    if (IVRequiredFields[i].attr('id') === skinSubstituteProductUsed || IVRequiredFields[i].attr('id') === primaryICD10ID) {
                                        addRequired = false;
                                    }
                                }
                                else if (IVRequiredFields[i].attr('id') === WoundFreeOfInfectionID || IVRequiredFields[i].attr('id') === primaryICD10ID) {
                                        addRequired = false;
                                    }                                
                            }
                        });

                        if (addRequired) {
                            let statusMessage = woundLabel.substring(0, woundLabel.indexOf('-'));
                            $(this).attr('statusmessage', statusMessage + ' - ' + primaryDiagElementLabel);
                            let primaryDiagnosisTypeAheadElement = $('#' + this.id);
                            IVRequiredFields.push(primaryDiagnosisTypeAheadElement);
                            if ($("#<%= hdnIVDocumentType.ClientID %>").val() != "SkinSubstituteLifeNetIVDocument") {
                                skinSubstituteProductUsedelement.attr('statusmessage', statusMessage + ' - ' + skinSubstituteProductUsedLabel);
                                IVRequiredFields.push(skinSubstituteProductUsedelement);
                                skinSubstituteProductUsedelement.attr("validate", "Required");
                                skinSubstituteProductUsedelement.css('background-color', 'rgb(255, 153, 153)');
                            }
                            else {
                                woundFreeOfInfectionelement.attr('statusmessage', statusMessage + ' - ' + woundFreeOfInfectionLabel);
                                IVRequiredFields.push(woundFreeOfInfectionelement);
                                woundFreeOfInfectionelement.attr("validate", "Required");
                                woundFreeOfInfectionelement.css('background-color', 'rgb(255, 153, 153)');
                            }
                        }                        

                        $(this).attr("validate", "Required");
                        $(this).css('background-color', 'rgb(255, 153, 153)');

                        if ($("#<%= hdnIVDocumentType.ClientID %>").val() == "SkinSubstituteLifeNetIVDocument") {                           
                            trWoundTreatmentSkinSubstitute.hide();
                            trWoundOther.show();
                            trWoundFreeOfInfection.show();
                        }
                        else {                           
                            trWoundTreatmentSkinSubstitute.show();
                            trWoundOther.hide();
                            trWoundFreeOfInfection.hide();
                        }
                    }
                    else {
                        skinSubstituteProductUsedelement.attr("validate", "None");
                        skinSubstituteProductUsedelement.css('background-color', '');
                        skinSubstituteProductUsedelement.val('');

                        $.each(IVRequiredFields, function (i) {
                            if (IVRequiredFields[i] !== undefined) {
                                if ($("#<%= hdnIVDocumentType.ClientID %>").val() != "SkinSubstituteLifeNetIVDocument") {
                                    if ((IVRequiredFields[i].attr('id') === skinSubstituteProductUsed) || (IVRequiredFields[i].attr('id') === primaryICD10ID)) {
                                        delete IVRequiredFields[i];
                                    }
                                }
                                else if ((IVRequiredFields[i].attr('id') === WoundFreeOfInfectionID) || (IVRequiredFields[i].attr('id') === primaryICD10ID)) {
                                        delete IVRequiredFields[i];
                                    }                                
                            }
                        });

                        $(this).attr("validate", "None");
                        $(this).css('background-color', '');
                        $(this).val('');
                        $(lblWoundICD10PrimaryCode).text("");
                        $(lnkWoundICD10PrimaryRemove).css('display', 'none');
                        $('#' + SkinSubstituteProductsUsedID).val('');
                        $('#' + NumberOfPreviousApplicationsID).val('');
                        $('#' + WoundOtherID).val('');
                        $('#' + WoundFreeOfInfectionID).val('');
                        trSkinSubstituteProductsUsed.hide();
                        trNumberOfPreviousApplications.hide();
                        trWoundInformationWoundQuestion.hide();
                        trWoundOther.hide();
                        trWoundFreeOfInfection.hide();
                    }
                }
                else if (this.id.indexOf('txtICD10SecondarySearch_TxttxtICD10SecondarySearch') !== -1) {
                    let secondaryICD10ID = this.id;

                    if (chkID.prop('checked')) {
                        $(this).css('background-color', 'rgb(255, 204, 153)');

                        let statusMessage = woundSecondaryLabel.substring(0, woundSecondaryLabel.indexOf('-'));
                        $('#' + this.id).attr('statusmessage', statusMessage + ' - ' + secondaryDiagElementLabel);                        
                        IVRecommendedFields.push($('#' + this.id));
                    }
                    else {
                        $.each(IVRecommendedFields, function (i) {
                            if (IVRecommendedFields[i] !== undefined) {

                                if ((IVRecommendedFields[i].attr('id') === secondaryICD10ID)) {
                                    delete IVRecommendedFields[i];
                                }
                            }
                        });
                        $(this).attr("validate", "None");
                        $(this).css('background-color', '');
                        $(this).val('');
                        $('#' + this.id.replace('txtICD10SecondarySearch_TxttxtICD10SecondarySearch', 'hdnWoundICD10Secondary')).val('');
                        $(lblWoundICD10SecondaryCode).text("");
                        $(lnkWoundICD10SecondaryRemove).css('display', 'none');
                    }
                }

            });
        }
        else {
            let WoundICD10PrimaryCodeID = trWoundInformationWoundQuestion.find('select').filter('.clsddlWoundICD10PrimaryCode').attr('id');
            let WoundICD10SecondaryCodeID = trWoundInformationWoundQuestion.find('select').filter('.clsddlWoundICD10SecondaryCode').attr('id');
            let primaryDiagElement = $('#' + WoundICD10PrimaryCodeID);

            if (chkID.get(0).checked) {
                trWoundInformationWoundQuestion.show();
                trWoundICD10PrimaryCode.show();
                trWoundICD10SecondaryCode.show();
                if ($("#<%= hdnIVDocumentType.ClientID %>").val() == "SkinSubstituteLifeNetIVDocument") {
                    trWoundOther.show();
                    trWoundFreeOfInfection.show();
                    trWoundTreatmentSkinSubstitute.hide(); 
                   
                }
                else {
                    trWoundFreeOfInfection.hide();
                    trWoundOther.hide();
                    trWoundTreatmentSkinSubstitute.show();                    
                }
                let skinSubstituteProductUsedLabel = $('#' + WoundICD10PrimaryCodeID.replace('ddlWoundICD10PrimaryCode', 'lblWoundTreatmentSubstitute')).text();
                let woundLabel = $('#' + WoundICD10PrimaryCodeID.replace('ddlWoundICD10PrimaryCode', 'lblWound')).text();
                let primaryDiagElementLabel = $('#' + WoundICD10PrimaryCodeID.replace('ddlWoundICD10PrimaryCode', 'lblWoundICD10Primary')).text();
                const woundFreeOfInfectionLabel = $('#' + WoundICD10PrimaryCodeID.replace('ddlWoundICD10PrimaryCode', 'lblWoundFreeOfInfection')).text();

                let addFlag = true;
                $.each(IVRequiredFields, function (i) {
                    if (IVRequiredFields[i] !== undefined) {

                        if (IVRequiredFields[i].attr('id') === skinSubstituteProductUsed || IVRequiredFields[i].attr('id') === WoundICD10PrimaryCodeID || IVRequiredFields[i].attr('id') === WoundICD10SecondaryCodeID) {
                            addFlag = false;
                        }
                    }
                });
                if (addFlag) {
                    let statusMessage = woundLabel.substring(0, woundLabel.indexOf('-'));
                    primaryDiagElement.attr('statusmessage', statusMessage + ' - ' + primaryDiagElementLabel);
                    IVRequiredFields.push(primaryDiagElement);
                    if ($("#<%= hdnIVDocumentType.ClientID %>").val() == "SkinSubstituteLifeNetIVDocument") {
                        woundFreeOfInfectionelement.attr('statusmessage', statusMessage + ' - ' + woundFreeOfInfectionLabel);
                        IVRequiredFields.push(woundFreeOfInfectionelement);
                    }
                    else {
                        skinSubstituteProductUsedelement.attr('statusmessage', statusMessage + ' - ' + skinSubstituteProductUsedLabel);
                        IVRequiredFields.push(skinSubstituteProductUsedelement);
                    }
                    

                }
                skinSubstituteProductUsedelement.attr("validate", "Required");
                skinSubstituteProductUsedelement.css('background-color', 'rgb(255, 153, 153)');
                primaryDiagElement.attr("validate", "Required");
                primaryDiagElement.css('background-color', 'rgb(255, 153, 153)');
                let secondaryIcd10Element = $('#' + WoundICD10SecondaryCodeID);
                let selectedValue = secondaryIcd10Element.value;
                if (selectedValue === "" || typeof selectedValue === 'undefined') {
                    let statusMessage = woundLabel.substring(0, woundLabel.indexOf('-'));
                    $(secondaryIcd10Element).attr('statusmessage', statusMessage + ' - ' + 'Secondary Diagnosis');
                    IVRecommendedFields.push(secondaryIcd10Element);

                }
            }
            else {

                trSkinSubstituteProductsUsed.hide();
                trNumberOfPreviousApplications.hide();
                trWoundICD10PrimaryCode.hide();
                trWoundInformationWoundQuestion.hide();
                trWoundICD10SecondaryCode.hide();
                $('#' + SkinSubstituteProductsUsedID).val('');
                $('#' + NumberOfPreviousApplicationsID).val('');
                $('#' + WoundICD10PrimaryCodeID).val("");
                $('#' + WoundICD10SecondaryCodeID).val("");
                $('#' + skinSubstituteProductUsed).val("");
                $('#' + WoundOtherID).val('');
                $('#' + WoundFreeOfInfectionID).val('');
                $(lblWoundICD10PrimaryCode).text("");
                $(lblWoundICD10SecondaryCode).text("");
                skinSubstituteProductUsedelement.attr("validate", "None");
                skinSubstituteProductUsedelement.css('background-color', '');
                skinSubstituteProductUsedelement.val('');
                primaryDiagElement.attr("validate", "None");
                primaryDiagElement.css('background-color', '');
                primaryDiagElement.val('');
                woundFreeOfInfectionelement.attr("validate", "None");
                woundFreeOfInfectionelement.css('background-color', '');
                woundFreeOfInfectionelement.val('');
                $.each(IVRequiredFields, function (i) {
                    if (IVRequiredFields[i] !== undefined) {

                        if ((IVRequiredFields[i].attr('id') === skinSubstituteProductUsed) || (IVRequiredFields[i].attr('id') === WoundICD10PrimaryCodeID) || (IVRequiredFields[i].attr('id') === WoundFreeOfInfectionID)) {
                            delete IVRequiredFields[i];
                        }
                    }
                });

                $.each(IVRecommendedFields, function (i) {
                    if (IVRecommendedFields[i] !== undefined) {

                        if (IVRecommendedFields[i].attr('id') === WoundICD10SecondaryCodeID) {
                            delete IVRecommendedFields[i];
                        }
                    }
                });
            }
        }
        let woundQuestionInit = { 'WoundDocumentID': woundDocumentID, 'WoundTreatedPreviouslyID': '', 'WoundTreatedPreviously': false, 'ProductUsedToTreatWoundID': '', 'ProductUsedToTreatWound': '', 'NumberOfPreviousApplicationsID': '', 'NumberOfPreviousApplications': '', 'WoundOtherID': '', 'WoundOther': '', 'WoundFreeOfInfectionID': '', 'WoundFreeOfInfectionID': '' }
        SelectedWounds.push(woundQuestionInit);
    }

    function SetQuestionsData(element, woundDocumentID, type) {
        let woundData = SelectedWounds.map(function (wound) {
            wound.WoundDocumentID == woundDocumentID;
        })
        if (type == 'SkinSubstituteProductsUsed') {

            woundData.ProductUsedToTreatWoundID = element.selector;
            woundData.ProductUsedToTreatWound = $('#' + element.selector + '').val();

            SelectedWounds.forEach(function (element, index) {
                if (element.WoundDocumentID == woundDocumentID) {
                    SelectedWounds[index].ProductUsedToTreatWoundID = woundData.ProductUsedToTreatWoundID;
                    SelectedWounds[index].ProductUsedToTreatWound = woundData.ProductUsedToTreatWound;
                }
            })
        }
        else if (type == 'NumberOfPreviousApplications') {            

            woundData.NumberOfPreviousApplicationsID = element.selector;
            woundData.NumberOfPreviousApplications = $('#' + element.selector + '').val();

            SelectedWounds.forEach(function (element, index) {
                if (element.WoundDocumentID == woundDocumentID) {
                    SelectedWounds[index].NumberOfPreviousApplicationsID = woundData.NumberOfPreviousApplicationsID;
                    SelectedWounds[index].NumberOfPreviousApplications = woundData.NumberOfPreviousApplications;
                }
            })
        }
        else if (type == 'WoundOther'){
           
            woundData.WoundOtherID = element.selector;
            woundData.WoundOther = $('#' + element.selector + '').val();

            SelectedWounds.forEach(function (element, index) {
                if (element.WoundDocumentID == woundDocumentID) {
                    SelectedWounds[index].WoundOtherID = woundData.WoundOtherID;
                    SelectedWounds[index].WoundOther = woundData.WoundOther;
                }
            })
        }
    }

    function BuildProcedureDates() {
        var dateControls = $('.ProcedureDateControl');
        var hdnProcedureDates = $('[id$="hdnProcedureDates"]');
        hdnProcedureDates.val('');
        procedureDatesList = [];
        distinctDates = [];
        if (dateControls && dateControls.length > 0) {
            dateControls
                .each(function () {
                    var dcProcedureDate = "#" + $(this).attr('id');

                    if (distinctDates.indexOf(dcProcedureDate) == -1) {

                        distinctDates.push(dcProcedureDate);

                        var tempDate = $(dcProcedureDate).val();
                        if (tempDate !== undefined && tempDate !== null && tempDate != "") {
                            procedureDatesList.push(new Date(tempDate).toLocaleDateString());
                        }
                    }

                });
        }
        hdnProcedureDates.val(JSON.stringify(procedureDatesList));
    }

    function LoadTimeControls() {
        var timeIDs = ['<%= tbxOrderProcedureTime.ClientID %>',
                   '<%= tbxQVProcedureTime.ClientID %>'];

        $.each(timeIDs, function () {
            if ("<%= SessionManager.TwentyFourHourTime %>" != "False") {
                $('#' + this).blur(function () {
                    if (TimeControl.Check24HourTime(this))
                        $(this).next('span.CallOut').hide();
                    else
                        $(this).next('span.CallOut').show();
                });
            }
            else {
                $('#' + this).blur(function () {
                    if (TimeControl.CheckTime(this))
                        $(this).next('span.CallOut').hide();
                    else
                        $(this).next('span.CallOut').show();
                });
            }
        });
    }

    // Type is a string for the tpe of location row that should be added
    //   The three location types rely on naming convnetions which allows me to reuse this method.
    //   valid types are "Tunneling", "SinusTract" or "Undermining"
    function AddProcedureDateRow() {
        var temp = $("#ProcedureDateTemplate").clone(true);
        temp.get(0).id = "ProcedureDate0";
        temp.attr("style", "")
            .insertBefore("#<%= ProcedureDates.ClientID %> tr:last");

        ReindexLocationIDs();
        LoadDateControls();
        $('#<%= hdnProcedureDate.ClientID %>').get(0).value++;
        BuildProcedureDates();
    }

    function RemoveProcedureDateRow(linkObject) {
        $(linkObject).parents('tr:first').remove();
        ReindexLocationIDs();
        if ($('#<%= hdnProcedureDate.ClientID %>').get(0).value > 1) {
            $('#<%= hdnProcedureDate.ClientID %>').get(0).value--;
        }
        BuildProcedureDates();
    }

    function ShowProcedureDates(procedureDates) {
        for (i = 1; i < procedureDates.length; i++) {
            AddProcedureDateRow();
        }

        var dateControls = $('.ProcedureDateControl');
        if (dateControls && dateControls.length > 0) {
            dateControls
                .each(function (index) {
                    if (procedureDates[index] != undefined) {
                        let convertedDate = new Date(parseInt(procedureDates[index].replace('/Date(', '')));
                        let dcProcedureDate = "#" + $(this).attr('id');
                        $(dcProcedureDate).val(getFormattedDate(convertedDate));
                    }
                });
        }
        BuildProcedureDates();
    }

    function getFormattedDate(date) {
        var year = date.getFullYear();

        var month = (1 + date.getMonth()).toString();
        month = month.length > 1 ? month : '0' + month;

        var day = date.getDate().toString();
        day = day.length > 1 ? day : '0' + day;

        return month + '/' + day + '/' + year;
    }

    function ReindexLocationIDs() {
        // This is a bit of a hack which allows me to iterate through a big list
        // of controls and update only the ones that belong to a given location set.
        var controlCount = 5;

        // reindex the row ids
        var i = 0;
        var j = 1;
        $("#<%= ProcedureDates.ClientID %> .fromTemplate").each(function () {
            var newId = $(this).get(0).id.replace(/[0-9]+$/, j);
            $(this).get(0).id = newId;
            $(this).get(0).name = newId;
            i++;
            if (i % controlCount == 0) {
                j++;
            }
        });

        //remove the 'remove link' from the top row
        $("#ProcedureDate0 tr:first td:last a").remove();
    }

    function LoadDateControls() {
        if (typeof (AjaxControlToolkit) == "undefined") {
            $.ajax({
                url: '../include/MSAJAXCode.js',
                dataType: "script",
                async: false,
                success: function () { },
                error: function () { alert('There was a problem loading MSAJAXCode.js'); }
            });
        }

        var dateIDs = ['<%= dtQVDesiredProcedureDate.ClientID %>',
                   '<%= dtQVProcedureDate.ClientID %>',
                   '<%= tbxQVRequestedDeliveryDate.ClientID %>',
                   '<%= dcPatientDOB.ClientID %>',
                   '<%= dcPInsurancePolicyHolderDOB.ClientID %>',
                   '<%= dcSInsurancePolicyHolderDOB.ClientID %>',
                   '<%= dcTInsurancePolicyHolderDOB.ClientID %>',
                   '<%= dcDateOfProcedure.ClientID %>',
                   '<%= tbxRequestedDeliveryDate.ClientID %>',
                   '<%= tbxOrderProcedureDate.ClientID %>',
                   '<%= dcTreatmentStartDate.ClientID %>',
                   '<%= dcProcedureDate0.ClientID %>',
                   '<%= dcHbA1CDate.ClientID %>',
                   '<%= dcABIDate.ClientID %>',
                   '<%= dcSerumCreatineDate.ClientID %>',
                   '<%= dcAlbuminDate.ClientID %>',
                   '<%= dcAnticipatedApplicationDate.ClientID %>',
                   '<%= dcPSubscriberDOB.ClientID %>',
                   '<%= dcSSubscriberDOB.ClientID %>',

        ];

        $('.ProcedureDateControl').each(function () {

            dateIDs.push(this.id);

        });

        $.each(dateIDs, function () {
            if ($get(this) != null) {
                if ($find(this + "cal") != null) {
                    $find(this + "cal").dispose();
                }

                $create(AjaxControlToolkit.CalendarBehavior, { "id": this + "cal", "format": "MM/dd/yyyy" }, null, null, $get(this));
            }
        });
    }

    function SetPrePopulation() {
        //IV Quick View Events
        $('#<%= rblQVProductRequested.ClientID %>').click(function () {
            UpdateFullFormRadioButton(this, '#<%= rblProductRequested.ClientID %>'); UpdateFullFormRadioButton(this, '#<%= rblQVProductDescription.ClientID %>');
            UpdateFullFormRadioButton(this, '#<%= rblProductDescription.ClientID %>'); checkIVRequiredFields(); checkOrderRequiredFields();
        });

        $('#<%= dcAnticipatedApplicationDate.ClientID %>').blur(function () {
            ValidateDate($('#<%= dcAnticipatedApplicationDate.ClientID %>').val(), $('#spnAnticipatedApplicationDateError')); VerifyDateIsFutureDate($('#<%= dcAnticipatedApplicationDate.ClientID %>').val(), $('#spnAnticipatedApplicationDateFutureError'));
        });

        $('#<%= tbxQVUnitsRequested.ClientID %>').blur(function () {
            UpdateFullFormControl(this, '#<%= tbxNumberOfUnits.ClientID %>'); checkIVRequiredFields(); checkOrderRequiredFields();
      });
        $('#<%= dtQVDesiredProcedureDate.ClientID %>').blur(function () {
            UpdateFullFormControl(this, '#<%= dcDateOfProcedure.ClientID %>'); UpdateFullFormControl(this, '#<%= dtQVProcedureDate.ClientID %>');
          UpdateFullFormControl(this, '#<%= tbxOrderProcedureDate.ClientID %>'); checkIVRequiredFields(); checkOrderRequiredFields();
          ValidateDate($('#<%= tbxOrderProcedureDate.ClientID %>').val(), $('#spnOrderProcedureDateError')); VerifyDateIsFutureDate($('#<%= tbxOrderProcedureDate.ClientID %>').val(), $('#spnOrderProcedureDateFutureError'));
          ValidateDate($('#<%= dtQVProcedureDate.ClientID %>').val(), $('#spnQVProcedureDateError')); VerifyDateIsFutureDate($('#<%= dtQVProcedureDate.ClientID %>').val(), $('#spnQVProcedureDateFutureError'));
          ValidateDate($('#<%= dcDateOfProcedure.ClientID %>').val(), $('#DateOfProcedureError')); VerifyDateIsFutureDate($('#<%= dcDateOfProcedure.ClientID %>').val(), $('#spnDateOfProcedureFutureError'));
          ValidateDate($('#<%= dcTreatmentStartDate.ClientID %>').val(), $('#TreatmentStartDateError')); VerifyDateIsFutureDate($('#<%= dcTreatmentStartDate.ClientID %>').val(), $('#spnTreatmentStartDateError'));          
      });
        $('#<%= ddlQVFacilityPlaceOfService.ClientID %>').change(function () { UpdateFullFormControl(this, '#<%= ddlFacilityPlaceOfService.ClientID %>'); checkIVRequiredFields(); });
        $('#<%= ddlQVPInsuranceParticipatingStatus.ClientID %>').change(function () { UpdateFullFormControl(this, '#<%= ddlPInsuranceParticipatingStatus.ClientID %>'); checkIVRequiredFields(); });
        $('#<%= ddlQVTreatedPreviously.ClientID %>').change(function () { UpdateFullFormControl(this, '#<%= ddlTreatedWithProductPreviously.ClientID %>'); checkIVRequiredFields(); });
        $('#<%= tbxQVProcedureSetting.ClientID %>').blur(function () { UpdateFullFormControl(this, '#<%= tbxProcedureSetting.ClientID %>'); checkIVRequiredFields(); });
        $('#<%= ddlQVContactAboutCostSharing.ClientID %>').change(function () { UpdateFullFormControl(this, '#<%= ddlContactAboutCostSharing.ClientID %>'); checkIVRequiredFields(); });
        $('#<%= tbxQVProductRequested.ClientID %>').blur(function () { UpdateFullFormControl(this, '#<%= tbxProductRequested.ClientID %>'); checkIVRequiredFields(); });
        $('#<%= ddlQVPInsurancePreferredProvider.ClientID %>').change(function () { UpdateFullFormControl(this, '#<%= ddlPInsurancePreferredProvider.ClientID %>'); checkIVRequiredFields(); });

        //Order Quick View Events
        $('#<%= rblQVProductDescription.ClientID %>').click(function () {
            UpdateFullFormRadioButton(this, '#<%= rblProductDescription.ClientID %>'); UpdateFullFormRadioButton(this, '#<%= rblProductRequested.ClientID %>');
          UpdateFullFormRadioButton(this, '#<%= rblQVProductRequested.ClientID %>'); checkIVRequiredFields(); checkOrderRequiredFields();
      });
        $('#<%= dtQVProcedureDate.ClientID %>').blur(function () {
            UpdateFullFormControl(this, '#<%= tbxOrderProcedureDate.ClientID %>'); UpdateFullFormControl(this, '#<%= dtQVDesiredProcedureDate.ClientID %>');
          UpdateFullFormControl(this, '#<%= dcDateOfProcedure.ClientID %>'); checkIVRequiredFields(); checkOrderRequiredFields();
          ValidateDate($('#<%= tbxOrderProcedureDate.ClientID %>').val(), $('#spnOrderProcedureDateError')); VerifyDateIsFutureDate($('#<%= tbxOrderProcedureDate.ClientID %>').val(), $('#spnOrderProcedureDateFutureError'));
          ValidateDate($('#<%= dtQVDesiredProcedureDate.ClientID %>').val(), $('#spnQVDesiredProcedureDateError')); VerifyDateIsFutureDate($('#<%= dtQVDesiredProcedureDate.ClientID %>').val(), $('#spnQVDesiredProcedureDateFutureError'));
          ValidateDate($('#<%= dcDateOfProcedure.ClientID %>').val(), $('#DateOfProcedureError')); VerifyDateIsFutureDate($('#<%= dcDateOfProcedure.ClientID %>').val(), $('#spnDateOfProcedureFutureError'));
          UpdateProjectedDates(true, $(this), $('#<%= tbxQVProcedureTime.ClientID %>'), $('#spnQVProcedureDateError'), $('#valtbxQVProcedureTime'), $('#spnQVProcedureDateFutureError'));
      });
        $('#<%= tbxQVProcedureTime.ClientID %>').blur(function () {
            UpdateFullFormControl(this, '#<%= tbxOrderProcedureTime.ClientID %>');
          ValidateTime($('#<%= tbxOrderProcedureTime.ClientID %>').val(), $('#valtbxOrderProcedureTime'), "<%= SessionManager.TwentyFourHourTime %>" == "True");
          checkOrderRequiredFields();
          UpdateProjectedDates(false, $(this), $('#<%= dtQVProcedureDate.ClientID %>'), $('#valtbxQVProcedureTime'), $('#spnQVProcedureDateError'), $('#spnQVProcedureDateFutureError'));
      });
        $('#<%= tbxQVQuantity.ClientID %>').blur(function () {
            UpdateFullFormControl(this, '#<%= tbxOrderQuantity.ClientID %>'); checkIVRequiredFields(); checkOrderRequiredFields();
      });
        $('#<%= tbxQVRequestedDeliveryDate.ClientID %>').blur(function () { UpdateFullFormControl(this, '#<%= tbxRequestedDeliveryDate.ClientID %>'); checkOrderRequiredFields(); });
        $('#<%= tbxQVPONumber.ClientID %>').blur(function () { UpdateFullFormControl(this, '#<%= tbxOrderPONumber.ClientID %>'); checkOrderRequiredFields(); });
        $('#<%= ddlQVCarrierOption.ClientID %>').change(function () { UpdateFullFormControl(this, '#<%= ddlCarrier.ClientID %>'); checkOrderRequiredFields(); });
        $('#<%= rblQVShipTo.ClientID %>').click(function () { UpdateFullFormRadioButton(this, '#<%= rblShipTo.ClientID %>'); checkOrderRequiredFields(); });
        $('#<%= tbxQVShippingAddress1.ClientID %>').blur(function () { UpdateFullFormControl(this, '#<%= tbxShippingAddress1.ClientID %>'); checkOrderRequiredFields(); });
        $('#<%= tbxQVShippingAddress2.ClientID %>').blur(function () { UpdateFullFormControl(this, '#<%= tbxShippingAddress2.ClientID %>'); checkOrderRequiredFields(); });
        $('#<%= tbxQVShippingAddressCity.ClientID %>').blur(function () { UpdateFullFormControl(this, '#<%= tbxShippingAddressCity.ClientID %>'); checkOrderRequiredFields(); });
        $('#<%= ddlQVShippingAddressState.ClientID %>').change(function () { UpdateFullFormControl(this, '#<%= ddlShippingAddressState.ClientID %>'); checkOrderRequiredFields(); });
        $('#<%= tbxQVShippingAddressZip.ClientID %>').blur(function () { UpdateFullFormControl(this, '#<%= tbxShippingAddressZip.ClientID %>'); checkOrderRequiredFields(); });
        $('#<%= tbxQVShippingAddressZip2.ClientID %>').blur(function () { UpdateFullFormControl(this, '#<%= tbxShippingAddressZip2.ClientID %>'); checkOrderRequiredFields(); });


        //IV Form Events
        $('#<%= rblProductRequested.ClientID %>').click(function () {
            UpdateFullFormRadioButton(this, '#<%= rblProductDescription.ClientID %>');
          UpdateFullFormRadioButton(this, '#<%= rblQVProductDescription.ClientID %>');
          checkOrderRequiredFields();
      });
        $('#<%= dcDateOfProcedure.ClientID %>').blur(function () {
            UpdateFullFormControl(this, '#<%= tbxOrderProcedureDate.ClientID %>');
          ValidateDate($('#<%= tbxOrderProcedureDate.ClientID %>').val(), $('#spnOrderProcedureDateError'));
          VerifyDateIsFutureDate($('#<%= tbxOrderProcedureDate.ClientID %>').val(), $('#spnOrderProcedureDateFutureError'));
          UpdateFullFormControl(this, '#<%= dtQVProcedureDate.ClientID %>');
          ValidateDate($('#<%= dtQVProcedureDate.ClientID %>').val(), $('#spnQVProcedureDateError'));
          VerifyDateIsFutureDate($('#<%= dtQVProcedureDate.ClientID %>').val(), $('#spnQVProcedureDateFutureError'));
          checkOrderRequiredFields();
      });

        //Order Form Events
        $('#<%= rblProductDescription.ClientID %>').click(function () {
            UpdateFullFormRadioButton(this, '#<%= rblProductRequested.ClientID %>');
          UpdateFullFormRadioButton(this, '#<%= rblQVProductRequested.ClientID %>');
          checkIVRequiredFields();
      });
        $('#<%= tbxOrderProcedureDate.ClientID %>').blur(function () {
            UpdateFullFormControl(this, '#<%= dcDateOfProcedure.ClientID %>');
          ValidateDate($('#<%= dcDateOfProcedure.ClientID %>').val(), $('#DateOfProcedureError'));
          VerifyDateIsFutureDate($('#<%= dcDateOfProcedure.ClientID %>').val(), $('#spnDateOfProcedureFutureError'));
          UpdateFullFormControl(this, '#<%= dtQVDesiredProcedureDate.ClientID %>');
          ValidateDate($('#<%= dtQVDesiredProcedureDate.ClientID %>').val(), $('#spnQVDesiredProcedureDateError'));
          VerifyDateIsFutureDate($('#<%= dtQVDesiredProcedureDate.ClientID %>').val(), $('#spnQVDesiredProcedureDateFutureError'));
          checkIVRequiredFields();
          UpdateProjectedDates(true, $(this), $('#<%= tbxOrderProcedureTime.ClientID %>'), $('#spnOrderProcedureDateError'), $('#valtbxOrderProcedureTime'), $('#spnOrderProcedureDateFutureError'));
      });
        $('#<%= tbxOrderProcedureTime.ClientID %>').blur(function () {
            UpdateProjectedDates(false, $(this), $('#<%= tbxOrderProcedureDate.ClientID %>'), $('#valtbxOrderProcedureTime'), $('#spnOrderProcedureDateError'), $('#spnOrderProcedureDateFutureError'));
      });

    }

    function UpdateProjectedDates(fromDate, $tbx, $othertbx, $error, $otherError, $futureError) {
        $lblOrderProjectedShipmentDate = $('#<%= lblOrderProjectedShipmentDate.ClientID %>');
        $lblQVProjectedShipmentDate = $('#<%= lblQVProjectedShipmentDate.ClientID %>');
        $lblOrderProjectedDeliveryDate = $('#<%= lblOrderProjectedDeliveryDate.ClientID %>');
        $lblQVProjectedDeliveryDate = $('#<%= lblQVProjectedDeliveryDate.ClientID %>');

        $lblOrderProjectedDeliveryDateWarning = $('#<%= lblOrderProjectedShipmentDateWarning.ClientID %>');
        $lblQVProjectedShipmentDateWarning = $('#<%= lblQVProjectedShipmentDateWarning.ClientID %>');
        $lblOrderProjectedDeliveryDateWarning = $('#<%= lblOrderProjectedDeliveryDateWarning.ClientID %>');
        $lblQVProjectedDeliveryDateWarning = $('#<%= lblQVProjectedDeliveryDateWarning.ClientID %>');

        if ($tbx.val() == '' || $othertbx.val() == '') {
            $lblOrderProjectedShipmentDate.text('You must enter both a procedure date and a time to get a projected shipment date');
            $lblQVProjectedShipmentDate.text('You must enter both a procedure date and a time to get a projected shipment date');
            $lblOrderProjectedDeliveryDate.text('You must enter both a procedure date and a time to get a projected delivery date');
            $lblQVProjectedDeliveryDate.text('You must enter both a procedure date and a time to get a projected delivery date');
        }
        else if (!$error.is(':visible') && !$otherError.is(':visible') && !$futureError.is(':visible')) {
            if (fromDate) {
                ProcessUpdatedDates($tbx, $othertbx)
            }
            else {
                ProcessUpdatedDates($othertbx, $tbx)
            }
        }

        if ($error.is(':visible') || $otherError.is(':visible') || $futureError.is(':visible')) {
            $lblQVProjectedDeliveryDateWarning.show();
            $lblQVProjectedShipmentDateWarning.show();
            $lblQVProjectedDeliveryDateWarning.text(' Warning - Invalid Date or Time Entered');
            $lblQVProjectedShipmentDateWarning.text(' Warning - Invalid Date or Time Entered');
            $lblOrderProjectedShipmentDate.text('N/A');
            $lblQVProjectedShipmentDate.text('N/A');

            $lblOrderProjectedDeliveryDateWarning.show();
            $lblQVProjectedDeliveryDateWarning.show();
            $lblOrderProjectedDeliveryDateWarning.text(' Warning - Invalid Date or Time Entered');
            $lblQVProjectedDeliveryDateWarning.text(' Warning - Invalid Date or Time Entered');
            $lblOrderProjectedDeliveryDate.text('N/A');
            $lblQVProjectedDeliveryDate.text('N/A');
        }
        else {
            $('#<%= hdnOrderProjectedShipmentDate.ClientID %>').val($lblOrderProjectedShipmentDate.text());
            $('#<%= hdnOrderProjectedDeliveryDate.ClientID %>').val($lblOrderProjectedDeliveryDate.text());
        }
    }

    function ProcessUpdatedDates($tbx, $othertbx) {
        $lblOrderProjectedShipmentDate = $('#<%= lblOrderProjectedShipmentDate.ClientID %>');
        $lblQVProjectedShipmentDate = $('#<%= lblQVProjectedShipmentDate.ClientID %>');
        $lblOrderProjectedDeliveryDate = $('#<%= lblOrderProjectedDeliveryDate.ClientID %>');
        $lblQVProjectedDeliveryDate = $('#<%= lblQVProjectedDeliveryDate.ClientID %>');

        $lblOrderProjectedDeliveryDateWarning = $('#<%= lblOrderProjectedShipmentDateWarning.ClientID %>');
        $lblQVProjectedShipmentDateWarning = $('#<%= lblQVProjectedShipmentDateWarning.ClientID %>');
        $lblOrderProjectedDeliveryDateWarning = $('#<%= lblOrderProjectedDeliveryDateWarning.ClientID %>');
        $lblQVProjectedDeliveryDateWarning = $('#<%= lblQVProjectedDeliveryDateWarning.ClientID %>');

        var now = new Date();
        var utc = now.getTime() + (now.getTimezoneOffset() * 60000);
        var nowEST = new Date(utc + (3600000 * -5));
        var noon = new Date('1/1/01 12:00 PM');

        var date = new Date($tbx.val());
        var twoDaysBeforeDate = new Date(date.getFullYear(), date.getMonth(), date.getDate() - 2);
        var time = new Date('1/1/01 ' + $othertbx.val());
        var daysUntilOrder = Math.ceil(((date - now) / (1000 * 60 * 60 * 24)))

        if (daysUntilOrder > 1 && date.getDay() != 1 && date.getDay() != 2 && !IsOrganoHoliday(twoDaysBeforeDate)) {
            date.setDate(date.getDate() - 2);
            $lblOrderProjectedShipmentDate.text(date.getMonth() + 1 + '/' + date.getDate() + '/' + date.getFullYear());
            $lblQVProjectedShipmentDate.text(date.getMonth() + 1 + '/' + date.getDate() + '/' + date.getFullYear());
            $lblOrderProjectedDeliveryDate.text($tbx.val());
            $lblQVProjectedDeliveryDate.text($tbx.val());

            $lblQVProjectedDeliveryDateWarning.hide();
            $lblQVProjectedShipmentDateWarning.hide();
            $lblOrderProjectedDeliveryDateWarning.hide();
            $lblQVProjectedDeliveryDateWarning.hide();
        }
        else if (daysUntilOrder < 1) {
            $lblQVProjectedDeliveryDateWarning.show();
            $lblQVProjectedShipmentDateWarning.show();
            $lblQVProjectedDeliveryDateWarning.text(' Error');
            $lblQVProjectedShipmentDateWarning.text(' Error');
            $lblOrderProjectedShipmentDate.text('N/A');
            $lblQVProjectedShipmentDate.text('N/A');

            $lblOrderProjectedDeliveryDateWarning.show();
            $lblQVProjectedDeliveryDateWarning.show();
            $lblOrderProjectedDeliveryDateWarning.text(' Error');
            $lblQVProjectedDeliveryDateWarning.text(' Error');
            $lblOrderProjectedDeliveryDate.text('N/A');
            $lblQVProjectedDeliveryDate.text('N/A');
        }
        else if (date.getDay() == 1) {
            if (daysUntilOrder > 4) {
                date.setDate(date.getDate() - 4);
                $lblOrderProjectedShipmentDate.text(date.getMonth() + 1 + '/' + date.getDate() + '/' + date.getFullYear());
                $lblQVProjectedShipmentDate.text(date.getMonth() + 1 + '/' + date.getDate() + '/' + date.getFullYear());
                $lblOrderProjectedDeliveryDate.text($tbx.val());
                $lblQVProjectedDeliveryDate.text($tbx.val());

                $lblQVProjectedDeliveryDateWarning.hide();
                $lblQVProjectedShipmentDateWarning.hide();
                $lblOrderProjectedDeliveryDateWarning.hide();
                $lblQVProjectedDeliveryDateWarning.hide();
            }
            else if (daysUntilOrder == 4) {
                if (nowEST.getHours() >= 18 && time >= noon) {
                    $lblQVProjectedDeliveryDateWarning.show();
                    $lblQVProjectedShipmentDateWarning.show();
                    $lblQVProjectedDeliveryDateWarning.text(' Error');
                    $lblQVProjectedShipmentDateWarning.text(' Error');
                    $lblOrderProjectedShipmentDate.text('N/A');
                    $lblQVProjectedShipmentDate.text('N/A');

                    $lblOrderProjectedDeliveryDateWarning.show();
                    $lblQVProjectedDeliveryDateWarning.show();
                    $lblOrderProjectedDeliveryDateWarning.text(' Error');
                    $lblQVProjectedDeliveryDateWarning.text(' Error');
                    $lblOrderProjectedDeliveryDate.text('N/A');
                    $lblQVProjectedDeliveryDate.text('N/A');
                }
                else if (nowEST.getHours() >= 18 && time < noon) {
                    date.setDate(date.getDate() - 3);
                    $lblOrderProjectedShipmentDate.text(date.getMonth() + 1 + '/' + date.getDate() + '/' + date.getFullYear());
                    $lblQVProjectedShipmentDate.text(date.getMonth() + 1 + '/' + date.getDate() + '/' + date.getFullYear());
                    $lblOrderProjectedDeliveryDate.text($tbx.val());
                    $lblQVProjectedDeliveryDate.text($tbx.val());

                    $lblQVProjectedDeliveryDateWarning.show();
                    $lblQVProjectedShipmentDateWarning.show();
                    $lblQVProjectedDeliveryDateWarning.text(' Warning - Can\'t guarantee delivery');
                    $lblQVProjectedShipmentDateWarning.text(' Warning - Can\'t guarantee delivery');

                    $lblOrderProjectedDeliveryDateWarning.show();
                    $lblQVProjectedDeliveryDateWarning.show();
                    $lblOrderProjectedDeliveryDateWarning.text(' Warning - Can\'t guarantee delivery');
                    $lblQVProjectedDeliveryDateWarning.text(' Warning - Can\'t guarantee delivery');
                }
                else {
                    date.setDate(date.getDate() - 4);
                    $lblOrderProjectedShipmentDate.text(date.getMonth() + 1 + '/' + date.getDate() + '/' + date.getFullYear());
                    $lblQVProjectedShipmentDate.text(date.getMonth() + 1 + '/' + date.getDate() + '/' + date.getFullYear());
                    $lblOrderProjectedDeliveryDate.text($tbx.val());
                    $lblQVProjectedDeliveryDate.text($tbx.val());

                    $lblQVProjectedDeliveryDateWarning.hide();
                    $lblQVProjectedShipmentDateWarning.hide();
                    $lblOrderProjectedDeliveryDateWarning.hide();
                    $lblQVProjectedDeliveryDateWarning.hide();
                }
            }
            else {
                $lblQVProjectedDeliveryDateWarning.show();
                $lblQVProjectedShipmentDateWarning.show();
                $lblQVProjectedDeliveryDateWarning.text(' Error');
                $lblQVProjectedShipmentDateWarning.text(' Error');
                $lblOrderProjectedShipmentDate.text('N/A');
                $lblQVProjectedShipmentDate.text('N/A');

                $lblOrderProjectedDeliveryDateWarning.show();
                $lblQVProjectedDeliveryDateWarning.show();
                $lblOrderProjectedDeliveryDateWarning.text(' Error');
                $lblQVProjectedDeliveryDateWarning.text(' Error');
                $lblOrderProjectedDeliveryDate.text('N/A');
                $lblQVProjectedDeliveryDate.text('N/A');
            }
        }
        else if (date.getDay() == 2) {
            date.setDate(date.getDate() - 5);
            $lblOrderProjectedShipmentDate.text(date.getMonth() + 1 + '/' + date.getDate() + '/' + date.getFullYear());
            $lblQVProjectedShipmentDate.text(date.getMonth() + 1 + '/' + date.getDate() + '/' + date.getFullYear());
            $lblOrderProjectedDeliveryDate.text($tbx.val());
            $lblQVProjectedDeliveryDate.text($tbx.val());

            $lblQVProjectedDeliveryDateWarning.hide();
            $lblQVProjectedShipmentDateWarning.hide();
            $lblOrderProjectedDeliveryDateWarning.hide();
            $lblQVProjectedDeliveryDateWarning.hide();
        }
        else if (IsOrganoHoliday(twoDaysBeforeDate)) {
            var threeDaysBeforeDate = new Date(date.getFullYear(), date.getMonth(), date.getDate() - 3);
            if (IsOrganoHoliday(threeDaysBeforeDate) && daysUntilOrder > 3) {
                date.setDate(date.getDate() - 4);
                $lblOrderProjectedShipmentDate.text(date.getMonth() + 1 + '/' + date.getDate() + '/' + date.getFullYear());
                $lblQVProjectedShipmentDate.text(date.getMonth() + 1 + '/' + date.getDate() + '/' + date.getFullYear());
                $lblOrderProjectedDeliveryDate.text($tbx.val());
                $lblQVProjectedDeliveryDate.text($tbx.val());

                $lblQVProjectedDeliveryDateWarning.show();
                $lblQVProjectedShipmentDateWarning.show();
                $lblQVProjectedDeliveryDateWarning.text(threeDaysBeforeDate.getMonth() + 1 + '/' + threeDaysBeforeDate.getDate() + '/' + threeDaysBeforeDate.getFullYear() + ', '
                    + (twoDaysBeforeDate.getMonth() + 1) + '/' + twoDaysBeforeDate.getDate() + '/' + twoDaysBeforeDate.getFullYear() + ' are non shipping dates');
                $lblQVProjectedShipmentDateWarning.text(threeDaysBeforeDate.getMonth() + 1 + '/' + threeDaysBeforeDate.getDate() + '/' + threeDaysBeforeDate.getFullYear() + ', '
                    + (twoDaysBeforeDate.getMonth() + 1) + '/' + twoDaysBeforeDate.getDate() + '/' + twoDaysBeforeDate.getFullYear() + ' are non shipping dates');

                $lblOrderProjectedDeliveryDateWarning.show();
                $lblQVProjectedDeliveryDateWarning.show();
                $lblOrderProjectedDeliveryDateWarning.text(threeDaysBeforeDate.getMonth() + 1 + '/' + threeDaysBeforeDate.getDate() + '/' + threeDaysBeforeDate.getFullYear() + ', '
                    + (twoDaysBeforeDate.getMonth() + 1) + '/' + twoDaysBeforeDate.getDate() + '/' + twoDaysBeforeDate.getFullYear() + ' are non shipping dates');
                $lblQVProjectedDeliveryDateWarning.text(threeDaysBeforeDate.getMonth() + 1 + '/' + threeDaysBeforeDate.getDate() + '/' + threeDaysBeforeDate.getFullYear() + ', '
                    + (twoDaysBeforeDate.getMonth() + 1) + '/' + twoDaysBeforeDate.getDate() + '/' + twoDaysBeforeDate.getFullYear() + ' are non shipping dates');
            }
            else if (IsOrganoHoliday(threeDaysBeforeDate) && daysUntilOrder <= 3) {
                $lblQVProjectedDeliveryDateWarning.show();
                $lblQVProjectedShipmentDateWarning.show();
                $lblQVProjectedDeliveryDateWarning.text(' Error');
                $lblQVProjectedShipmentDateWarning.text(' Error');
                $lblOrderProjectedShipmentDate.text('N/A');
                $lblQVProjectedShipmentDate.text('N/A');

                $lblOrderProjectedDeliveryDateWarning.show();
                $lblQVProjectedDeliveryDateWarning.show();
                $lblOrderProjectedDeliveryDateWarning.text(' Error');
                $lblQVProjectedDeliveryDateWarning.text(' Error');
                $lblOrderProjectedDeliveryDate.text('N/A');
                $lblQVProjectedDeliveryDate.text('N/A');
            }
            else if (!IsOrganoHoliday(threeDaysBeforeDate) && daysUntilOrder > 2) {
                date.setDate(date.getDate() - 3);
                $lblOrderProjectedShipmentDate.text(date.getMonth() + 1 + '/' + date.getDate() + '/' + date.getFullYear());
                $lblQVProjectedShipmentDate.text(date.getMonth() + 1 + '/' + date.getDate() + '/' + date.getFullYear());
                $lblOrderProjectedDeliveryDate.text($tbx.val());
                $lblQVProjectedDeliveryDate.text($tbx.val());

                $lblQVProjectedDeliveryDateWarning.show();
                $lblQVProjectedShipmentDateWarning.show();
                $lblQVProjectedDeliveryDateWarning.text(twoDaysBeforeDate.getMonth() + 1 + '/' + twoDaysBeforeDate.getDate() + '/' + twoDaysBeforeDate.getFullYear() + ' is a non shipping date');
                $lblQVProjectedShipmentDateWarning.text(twoDaysBeforeDate.getMonth() + 1 + '/' + twoDaysBeforeDate.getDate() + '/' + twoDaysBeforeDate.getFullYear() + ' is a non shipping date');

                $lblOrderProjectedDeliveryDateWarning.show();
                $lblQVProjectedDeliveryDateWarning.show();
                $lblOrderProjectedDeliveryDateWarning.text(twoDaysBeforeDate.getMonth() + 1 + '/' + twoDaysBeforeDate.getDate() + '/' + twoDaysBeforeDate.getFullYear() + ' is a non shipping date');
                $lblQVProjectedDeliveryDateWarning.text(twoDaysBeforeDate.getMonth() + 1 + '/' + twoDaysBeforeDate.getDate() + '/' + twoDaysBeforeDate.getFullYear() + ' is a non shipping date');
            }
            else {
                $lblQVProjectedDeliveryDateWarning.show();
                $lblQVProjectedShipmentDateWarning.show();
                $lblQVProjectedDeliveryDateWarning.text(' Error');
                $lblQVProjectedShipmentDateWarning.text(' Error');
                $lblOrderProjectedShipmentDate.text('N/A');
                $lblQVProjectedShipmentDate.text('N/A');

                $lblOrderProjectedDeliveryDateWarning.show();
                $lblQVProjectedDeliveryDateWarning.show();
                $lblOrderProjectedDeliveryDateWarning.text(' Error');
                $lblQVProjectedDeliveryDateWarning.text(' Error');
                $lblOrderProjectedDeliveryDate.text('N/A');
                $lblQVProjectedDeliveryDate.text('N/A');
            }
        }
        else {
            if (nowEST.getHours() >= 18) {
                $lblQVProjectedDeliveryDateWarning.show();
                $lblQVProjectedShipmentDateWarning.show();
                $lblQVProjectedDeliveryDateWarning.text(' Error');
                $lblQVProjectedShipmentDateWarning.text(' Error');
                $lblOrderProjectedShipmentDate.text('N/A');
                $lblQVProjectedShipmentDate.text('N/A');

                $lblOrderProjectedDeliveryDateWarning.show();
                $lblQVProjectedDeliveryDateWarning.show();
                $lblOrderProjectedDeliveryDateWarning.text(' Error');
                $lblQVProjectedDeliveryDateWarning.text(' Error');
                $lblOrderProjectedDeliveryDate.text('N/A');
                $lblQVProjectedDeliveryDate.text('N/A');
            }
            else {
                if (time >= noon) {
                    date.setDate(date.getDate() - 1);
                    $lblQVProjectedDeliveryDateWarning.show();
                    $lblQVProjectedShipmentDateWarning.show();
                    $lblQVProjectedDeliveryDateWarning.text(' Warning - Can\'t guarantee delivery');
                    $lblQVProjectedShipmentDateWarning.text(' Warning - Can\'t guarantee delivery');

                    $lblOrderProjectedDeliveryDateWarning.show();
                    $lblQVProjectedDeliveryDateWarning.show();
                    $lblOrderProjectedDeliveryDateWarning.text(' Warning - Can\'t guarantee delivery');
                    $lblQVProjectedDeliveryDateWarning.text(' Warning - Can\'t guarantee delivery');

                    $lblOrderProjectedShipmentDate.text(date.getMonth() + 1 + '/' + date.getDate() + '/' + date.getFullYear());
                    $lblQVProjectedShipmentDate.text(date.getMonth() + 1 + '/' + date.getDate() + '/' + date.getFullYear());
                    $lblOrderProjectedDeliveryDate.text($tbx.val());
                    $lblQVProjectedDeliveryDate.text($tbx.val());
                }
                else {
                    $lblQVProjectedDeliveryDateWarning.show();
                    $lblQVProjectedShipmentDateWarning.show();
                    $lblQVProjectedDeliveryDateWarning.text(' Error - Please call CS');
                    $lblQVProjectedShipmentDateWarning.text(' Error - Please call CS');
                    $lblOrderProjectedShipmentDate.text('N/A');
                    $lblQVProjectedShipmentDate.text('N/A');

                    $lblOrderProjectedDeliveryDateWarning.show();
                    $lblQVProjectedDeliveryDateWarning.show();
                    $lblOrderProjectedDeliveryDateWarning.text(' Error - Please call CS');
                    $lblQVProjectedDeliveryDateWarning.text(' Error - Please call CS');
                    $lblOrderProjectedDeliveryDate.text('N/A');
                    $lblQVProjectedDeliveryDate.text('N/A');
                }
            }
        }
    }

    function IsOrganoHoliday(date) {
        var dateString = date.toLocaleDateString();
        if (dateString == '12/25/2013' || dateString == '12/26/2013')
            return true;
        else
            return false;
    }

    function ToggleItemFromCheckbox($chk, $itemToToggle, $itemToEmpty) {
        if ($chk && $itemToToggle) {
            if ($chk.is(':checked'))
                $itemToToggle.show();
            else {
                $itemToToggle.hide();
                if ($itemToEmpty)
                    $itemToEmpty.val('');
            }
        }
    }

    function ToggleCheckboxGroupFromItem($chk, $itemToToggle) {
        if ($chk && $itemToToggle) {
            if ($chk.is(':checked')) {
                $itemToToggle.show();
            }
            else {
                var checkboxes = $itemToToggle.find(':checkbox');
                checkboxes.each(ele => {
                    checkboxes[ele].checked = false;
                });
                $itemToToggle.hide();
            }
        }
    }

    function ToggleItemFromNoneCheckbox($chk, $itemToToggle, $itemToEmpty) {
        if ($chk && $itemToToggle) {
            if ($chk.is(':checked')) {
                $itemToToggle.hide();
                if ($itemToEmpty)
                    $itemToEmpty.val('');
            }
            else {
                $itemToToggle.show();
            }
        }
    }

    function ToggleItemFromYesNoDDL($ddl, $itemToToggle, value) {
        if ($ddl && $itemToToggle) {
            if ($ddl.find('option:selected').val() == value) {
                $itemToToggle.show();
            }
            else {
                $itemToToggle.hide();
            }
        }
    }

    function ValidateItem($ddl, $itemToValidate) {
        if (!IVRequiredFields) return;
        if ($ddl && $itemToValidate && $itemToValidate.get(0))
        {
            var clientID = $itemToValidate.get(0).id;
            var $element = $('#' + clientID);

            if ($ddl.find('option:selected').val() == "Yes") {
                var addFlag = true;
                $.each(IVRequiredFields, function (i) {
                    if (IVRequiredFields[i].attr('id') == clientID) {
                        addFlag = false;
                    }
                });
                if (addFlag) {
                    IVRequiredFields.unshift($element);
                }
                $element.attr("validate", "Required");
                $element.css('background-color', 'rgb(255, 153, 153)');

            }
            else {
                $.each(IVRequiredFields, function (i) {
                    if (IVRequiredFields[i].attr('id') == clientID) {
                        IVRequiredFields.shift($element);
                        return false;
                    }
                });

                $element.attr("validate", "None");
                $element.css('background-color', '');
                $element.val('');
            }
        }
    }

    function ClinicianChanged(ddl) {
        var jqDDL = $(ddl);
        var val = jqDDL.val();

        if (val == "Add New") {
            // do nothing
        }
        else if (val == "") {
            ResetClinician();
        }
        else {
            var url = "../Connections/SkinSubstitute/GetClinician?encclinicianID=" + val;
            $.getJSON(url, UpdateClinician);
        }
    }
    function ResetClinician() {
        $('#<%= tbxContactName.ClientID %>').val('');
        $('#<%= tbxContactEmail.ClientID %>').val('');
        $('#<%= tbxFacilityContactFax1.ClientID %>').val('');
        $('#<%= tbxFacilityContactFax2.ClientID %>').val('');
        $('#<%= tbxFacilityContactFax3.ClientID %>').val('');
        $('#<%= tbxFacilityContactPhone1.ClientID %>').val('');
        $('#<%= tbxFacilityContactPhone2.ClientID %>').val('');
        $('#<%= tbxFacilityContactPhone3.ClientID %>').val('');
        $('#<%= tbxClinicianName.ClientID %>').val('');
        $('#<%= tbxClinicianEmail.ClientID %>').val('');
        checkIVRequiredFields();
        checkOrderRequiredFields();
    }
    function UpdateClinician(data) {
        if (data) {
            $('#<%= tbxContactName.ClientID %>').val(data.Name);
            $('#<%= tbxContactEmail.ClientID %>').val(data.EmailAddress);
            $('#<%= tbxFacilityContactFax1.ClientID %>').val(data.FaxNumber.AreaCode);
            $('#<%= tbxFacilityContactFax2.ClientID %>').val(data.FaxNumber.Prefix);
            $('#<%= tbxFacilityContactFax3.ClientID %>').val(data.FaxNumber.Suffix);
            $('#<%= tbxFacilityContactPhone1.ClientID %>').val(data.PhoneNumber.AreaCode);
            $('#<%= tbxFacilityContactPhone2.ClientID %>').val(data.PhoneNumber.Prefix);
            $('#<%= tbxFacilityContactPhone3.ClientID %>').val(data.PhoneNumber.Suffix);
            $('#<%= tbxClinicianName.ClientID %>').val(data.Name);
            $('#<%= tbxClinicianEmail.ClientID %>').val(data.EmailAddress);
            checkIVRequiredFields();
            checkOrderRequiredFields();
        }
    }

    function PhysicianChanged(ddl) {
        var jqDDL = $(ddl);
        var val = jqDDL.val();

        if (val == "Add New") {
            // do nothing
        }
        else if (val == "") {
            ResetPhysician();
        }
        else {
            var url = "../Connections/SkinSubstitute/GetPhysician?encphysicianID=" + val;
            $.getJSON(url, UpdatePhysician);
        }
    }
    function ResetPhysician() {
        $('input[id*=tbxPhysician]', $('#tblPhysician')).each(function () {
            $(this).val('');
        });

        $('select[id*=ddlPhysician]', $('#tblPhysician')).each(function () {
            $(this).val('');
        });

        $('#<%= tbxOrderPhysicianName.ClientID %>').val('');
        $('#<%= tbxOrderPhysicianNPI.ClientID %>').val('');
        $('#<%= tbxPurchasingPhysicianEmail.ClientID %>').val('');
        $('#<%= tbxNameOfPurchasingContact.ClientID %>').val('');
        $('#<%= tbxPurchasingPhysicianLicense.ClientID %>').val('');
        $('#<%= tbxMedicarePTAN.ClientID %>').val('');
        $('#<%= tbxPhysicianPTAN.ClientID %>').val('');
        $('#<%= tbxPhysicianContactPerson.ClientID %>').val('');
        $('#<%= tbxPhysicianContactEmail.ClientID %>').val(''); 
        $('#<%= tbxPhysicianContactFax1.ClientID %>').val('');
        $('#<%= tbxPhysicianContactFax2.ClientID %>').val('');
        $('#<%= tbxPhysicianContactFax3.ClientID %>').val('');
       
        checkIVRequiredFields();
        checkOrderRequiredFields();
    }
    function UpdatePhysician(data) {
        if ($("#<%= hdnIVDocumentType.ClientID %>").val() == "SkinSubstituteSmithNephewIVDocument") {
            $('#<%= tbxPhysicianName.ClientID %>').val(data.FullName);
            $('#<%= tbxPhysicianTitle.ClientID %>').val(data.ProfessionalTitle);
        }
        else {
            $('#<%= tbxPhysicianName.ClientID %>').val(data.Name);
        }
        $('#<%= tbxPhysicianAddress1.ClientID %>').val(data.Address.AddressLine1);
        $('#<%= tbxPhysicianAddress2.ClientID %>').val(data.Address.AddressLine2);
        $('#<%= tbxPhysicianCity.ClientID %>').val(data.Address.City);
        $('#<%= ddlPhysicianState.ClientID %>').val(data.Address.State);
        $('#<%= tbxPhysicianZip.ClientID %>').val(data.Address.PostalCode);
        $('#<%= tbxPhysicianZip2.ClientID %>').val(data.Address.PostalCode4);
        $('#<%= tbxPhysicianPhone1.ClientID %>').val(data.PhoneNumber.AreaCode);
        $('#<%= tbxPhysicianPhone2.ClientID %>').val(data.PhoneNumber.Prefix);
        $('#<%= tbxPhysicianPhone3.ClientID %>').val(data.PhoneNumber.Suffix);
        $('#<%= tbxPhysicianFax1.ClientID %>').val(data.FaxNumber.AreaCode);
        $('#<%= tbxPhysicianFax2.ClientID %>').val(data.FaxNumber.Prefix);
        $('#<%= tbxPhysicianFax3.ClientID %>').val(data.FaxNumber.Suffix);
        $('#<%= tbxPhysicianNPI.ClientID %>').val(data.NPI);
        $('#<%= tbxPhysicianEmail.ClientID %>').val(data.EmailAddress);
        $('#<%= hdnPhysicianID.ClientID %>').val(data.PhysicianUserID);
    $('#<%= tbxOrderPhysicianName.ClientID %>').val(data.Name);
        $('#<%= tbxOrderPhysicianNPI.ClientID %>').val(data.NPI);
        $('#<%= tbxPhysicianTaxID.ClientID %>').val(data.TIN);
    $('#<%= tbxPhysicianSpeciality.ClientID %>').val(data.SpecialtyText);

    $('#<%= tbxPurchasingPhysicianEmail.ClientID %>').val(data.EmailAddress);
    $('#<%= tbxNameOfPurchasingContact.ClientID %>').val(data.Name);
    $('#<%= tbxPurchasingPhysicianLicense.ClientID %>').val(data.NPI);
    checkIVRequiredFields();
    checkOrderRequiredFields();
  }

    function HandleShowQVWoundClicked(WoundId) {
    $('tr[id$="trWound"]').css("display", "none");

    var $wound = $('tr[id$="trWound"]').filter('tr[wndid="' + WoundId + '"]');
    if ($wound) {
      $wound.css('display', '');
      $('div[id$="divNoWoundMessage"]').css('display', 'none');
    } else {
      $('div[id$="divNoWoundMessage"]').css('display', '');
    }
    ShowCenteredDiv('divQVWoundInfo', false, 0, 0, true, false, false);
  }

    function HandleShowWoundInformationWoundClicked(WoundId) {
    $('tr[id$="trWound"]').css("display", "none");

    var $wound = $('tr[id$="trWound"]').filter('tr[wndid="' + WoundId + '"]');
    if ($wound) {
      $wound.css('display', '');
      $('div[id$="divNoWoundMessage"]').css('display', 'none');
    } else {
      $('div[id$="divNoWoundMessage"]').css('display', '');
    }
    ShowCenteredDiv('divWoundInformationWoundList', false, 0, 0, true, false, false);
  }

    function HandleShowResearchWoundClicked(WoundId) {
      $('tr[id$="trResearchWound"]').css("display", "none");

      var $wound = $('tr[id$="trResearchWound"]').filter('tr[wndid="' + WoundId + '"]');
      if ($wound) {
          $wound.css('display', '');
          $('div[id$="divNoWoundMessage"]').css('display', 'none');
      } else {
          $('div[id$="divNoWoundMessage"]').css('display', '');
      }
      ShowCenteredDiv('divResearchWoundInfo', false, 0, 0, true, false, false);
  }

  function UpdateFullFormControl(ctrl1, ctrl2) {
    $(ctrl2).val($(ctrl1).val());
  }

  function UpdateFullFormRadioButton(rbl1, rbl2) {
    var valChecked = $(rbl1).find('input:checked').val();
    $(rbl2).find('input').each(function () {
      if ($(this).val() == valChecked) {
        $(this).prop('checked', true);
      }
      else {
        $(this).prop('checked', false);
      }
    });
  }

  function CheckMaxICD9Codes() {
      var checkboxes = $('#<%= tblICD9Codes.ClientID %> input:checkbox')
      if (checkboxes.filter(':checked').length > 3) {
          checkboxes.filter(':not(:checked)').attr("disabled", true);
          return true;
      }
      else {
          checkboxes.removeAttr("disabled");
          return false;
      }
  }

    function CheckMaxICD10Codes() {
      var checkboxes = $('#<%= tblICD10Codes.ClientID %> input:checkbox')
      if (checkboxes.filter(':checked').length > 3) {
          checkboxes.filter(':not(:checked)').attr("disabled", true);
          return true;
      }
      else {
          checkboxes.removeAttr("disabled");
          return false;
      }
  }

  function SetICD9Code($ddl, $lbl) {
    var icd9text = $ddl.val().replace("||", " - ");
    $lbl.text(icd9text);
  }

    function SetICD10Code($ddl, $lbl) {
      var icd10text = $ddl.val().replace("||", " - ");
      $lbl.text(icd10text);
  }

  function ToggleShipTo(rbl) {
    if ($(rbl).find('input:checked').val() == "Facility Address" || $(rbl).find('input:checked').val() == "Facility") {
      $('#<%= tbxShippingAddress1.ClientID  %>').val(FacilityAddress.AddressLine1);
      $('#<%= tbxShippingAddress2.ClientID  %>').val(FacilityAddress.AddressLine2);
      $('#<%= tbxShippingAddressCity.ClientID  %>').val(FacilityAddress.City);
      $('#<%= ddlShippingAddressState.ClientID  %>').val(FacilityAddress.State);
      $('#<%= tbxShippingAddressZip.ClientID  %>').val(FacilityAddress.PostalCode);
      $('#<%= tbxShippingAddressZip2.ClientID  %>').val(FacilityAddress.PostalCodeFour);

      $('#<%= tbxShippingAddress1.ClientID  %>').attr("disabled", "disabled");
      $('#<%= tbxShippingAddress2.ClientID  %>').attr("disabled", "disabled");
      $('#<%= tbxShippingAddressCity.ClientID  %>').attr("disabled", "disabled");
      $('#<%= ddlShippingAddressState.ClientID  %>').attr("disabled", "disabled");
      $('#<%= tbxShippingAddressZip.ClientID  %>').attr("disabled", "disabled");
      $('#<%= tbxShippingAddressZip2.ClientID  %>').attr("disabled", "disabled");


      $('#<%= tbxQVShippingAddress1.ClientID  %>').val(FacilityAddress.AddressLine1);
      $('#<%= tbxQVShippingAddress2.ClientID  %>').val(FacilityAddress.AddressLine2);
      $('#<%= tbxQVShippingAddressCity.ClientID  %>').val(FacilityAddress.City);
      $('#<%= ddlQVShippingAddressState.ClientID  %>').val(FacilityAddress.State);
      $('#<%= tbxQVShippingAddressZip.ClientID  %>').val(FacilityAddress.PostalCode);
      $('#<%= tbxQVShippingAddressZip2.ClientID  %>').val(FacilityAddress.PostalCodeFour);

      $('#<%= tbxQVShippingAddress1.ClientID  %>').attr("disabled", "disabled");
      $('#<%= tbxQVShippingAddress2.ClientID  %>').attr("disabled", "disabled");
      $('#<%= tbxQVShippingAddressCity.ClientID  %>').attr("disabled", "disabled");
      $('#<%= ddlQVShippingAddressState.ClientID  %>').attr("disabled", "disabled");
      $('#<%= tbxQVShippingAddressZip.ClientID  %>').attr("disabled", "disabled");
      $('#<%= tbxQVShippingAddressZip2.ClientID  %>').attr("disabled", "disabled");

      if ($('#<%= hdnProductName.ClientID %>').val() == 'Apligraf') {
        $('#<%= tbxShippingAddress1.ClientID  %>').attr("validate", "None");
        $('#<%= tbxShippingAddress2.ClientID  %>').attr("validate", "None");
        $('#<%= tbxShippingAddressCity.ClientID  %>').attr("validate", "None");
        $('#<%= ddlShippingAddressState.ClientID  %>').attr("validate", "None");
        $('#<%= tbxShippingAddressZip.ClientID  %>').attr("validate", "None");
        $('#<%= tbxShippingAddressZip2.ClientID  %>').attr("validate", "None");

        $('#<%= tbxShippingAddress1.ClientID  %>').css('background-color', '');
        $('#<%= tbxShippingAddress2.ClientID  %>').css('background-color', '');
        $('#<%= tbxShippingAddressCity.ClientID  %>').css('background-color', '');
        $('#<%= ddlShippingAddressState.ClientID  %>').css('background-color', '');
        $('#<%= tbxShippingAddressZip.ClientID  %>').css('background-color', '');
        $('#<%= tbxShippingAddressZip2.ClientID  %>').css('background-color', '');

        $('#<%= tbxQVShippingAddress1.ClientID  %>').attr("validate", "None");
        $('#<%= tbxQVShippingAddress2.ClientID  %>').attr("validate", "None");
        $('#<%= tbxQVShippingAddressCity.ClientID  %>').attr("validate", "None");
        $('#<%= ddlQVShippingAddressState.ClientID  %>').attr("validate", "None");
        $('#<%= tbxQVShippingAddressZip.ClientID  %>').attr("validate", "None");
        $('#<%= tbxQVShippingAddressZip2.ClientID  %>').attr("validate", "None");

        $('#<%= tbxQVShippingAddress1.ClientID  %>').css('background-color', '');
        $('#<%= tbxQVShippingAddress2.ClientID  %>').css('background-color', '');
        $('#<%= tbxQVShippingAddressCity.ClientID  %>').css('background-color', '');
        $('#<%= ddlQVShippingAddressState.ClientID  %>').css('background-color', '');
        $('#<%= tbxQVShippingAddressZip.ClientID  %>').css('background-color', '');
        $('#<%= tbxQVShippingAddressZip2.ClientID  %>').css('background-color', '');

        $.each(OrderRequiredFields, function (i) { if (OrderRequiredFields[i].attr('id') == '<%= tbxShippingAddress1.ClientID  %>') { OrderRequiredFields.splice(i, 1); return false; } });
        $.each(OrderRequiredFields, function (i) { if (OrderRequiredFields[i].attr('id') == '<%= tbxShippingAddress2.ClientID  %>') { OrderRequiredFields.splice(i, 1); return false; } });
        $.each(OrderRequiredFields, function (i) { if (OrderRequiredFields[i].attr('id') == '<%= tbxShippingAddressCity.ClientID  %>') { OrderRequiredFields.splice(i, 1); return false; } });
        $.each(OrderRequiredFields, function (i) { if (OrderRequiredFields[i].attr('id') == '<%= ddlShippingAddressState.ClientID  %>') { OrderRequiredFields.splice(i, 1); return false; } });
        $.each(OrderRequiredFields, function (i) { if (OrderRequiredFields[i].attr('id') == '<%= tbxShippingAddressZip.ClientID  %>') { OrderRequiredFields.splice(i, 1); return false; } });
      }
    }
    else {
      $('#<%= tbxShippingAddress1.ClientID  %>').val('');
      $('#<%= tbxShippingAddress2.ClientID  %>').val('');
      $('#<%= tbxShippingAddressCity.ClientID  %>').val('');
      $('#<%= ddlShippingAddressState.ClientID  %>')[0].selectedIndex = 0;
      $('#<%= tbxShippingAddressZip.ClientID  %>').val('');
      $('#<%= tbxShippingAddressZip2.ClientID  %>').val('');

      $('#<%= tbxShippingAddress1.ClientID  %>').removeAttr("disabled");
      $('#<%= tbxShippingAddress2.ClientID  %>').removeAttr("disabled");
      $('#<%= tbxShippingAddressCity.ClientID  %>').removeAttr("disabled");
      $('#<%= ddlShippingAddressState.ClientID  %>').removeAttr("disabled");
      $('#<%= tbxShippingAddressZip.ClientID  %>').removeAttr("disabled");
      $('#<%= tbxShippingAddressZip2.ClientID  %>').removeAttr("disabled");

      $('#<%= tbxQVShippingAddress1.ClientID  %>').val('');
      $('#<%= tbxQVShippingAddress2.ClientID  %>').val('');
      $('#<%= tbxQVShippingAddressCity.ClientID  %>').val('');
      $('#<%= ddlQVShippingAddressState.ClientID  %>')[0].selectedIndex = 0;
      $('#<%= tbxQVShippingAddressZip.ClientID  %>').val('');
      $('#<%= tbxQVShippingAddressZip2.ClientID  %>').val('');

      $('#<%= tbxQVShippingAddress1.ClientID  %>').removeAttr("disabled");
      $('#<%= tbxQVShippingAddress2.ClientID  %>').removeAttr("disabled");
      $('#<%= tbxQVShippingAddressCity.ClientID  %>').removeAttr("disabled");
      $('#<%= ddlQVShippingAddressState.ClientID  %>').removeAttr("disabled");
      $('#<%= tbxQVShippingAddressZip.ClientID  %>').removeAttr("disabled");
      $('#<%= tbxQVShippingAddressZip2.ClientID  %>').removeAttr("disabled");

      if ($('#<%= hdnProductName.ClientID %>').val() == 'Apligraf') {
        $('#<%= tbxShippingAddress1.ClientID  %>').attr("validate", "Required");
        $('#<%= tbxShippingAddress2.ClientID  %>').attr("validate", "Required");
        $('#<%= tbxShippingAddressCity.ClientID  %>').attr("validate", "Required");
        $('#<%= ddlShippingAddressState.ClientID  %>').attr("validate", "Required");
        $('#<%= tbxShippingAddressZip.ClientID  %>').attr("validate", "Required");

        $('#<%= tbxShippingAddress1.ClientID  %>').css('background-color', 'rgb(255, 153, 153)');
        $('#<%= tbxShippingAddress2.ClientID  %>').css('background-color', 'rgb(255, 153, 153)');
        $('#<%= tbxShippingAddressCity.ClientID  %>').css('background-color', 'rgb(255, 153, 153)');
        $('#<%= ddlShippingAddressState.ClientID  %>').css('background-color', 'rgb(255, 153, 153)');
        $('#<%= tbxShippingAddressZip.ClientID  %>').css('background-color', 'rgb(255, 153, 153)');

        $('#<%= tbxQVShippingAddress1.ClientID  %>').attr("validate", "Required");
        $('#<%= tbxQVShippingAddress2.ClientID  %>').attr("validate", "Required");
        $('#<%= tbxQVShippingAddressCity.ClientID  %>').attr("validate", "Required");
        $('#<%= ddlQVShippingAddressState.ClientID  %>').attr("validate", "Required");
        $('#<%= tbxQVShippingAddressZip.ClientID  %>').attr("validate", "Required");
                   
        $('#<%= tbxQVShippingAddress1.ClientID  %>').css('background-color', 'rgb(255, 153, 153)');
        $('#<%= tbxQVShippingAddress2.ClientID  %>').css('background-color', 'rgb(255, 153, 153)');
        $('#<%= tbxQVShippingAddressCity.ClientID  %>').css('background-color', 'rgb(255, 153, 153)');
        $('#<%= ddlQVShippingAddressState.ClientID  %>').css('background-color', 'rgb(255, 153, 153)');
        $('#<%= tbxQVShippingAddressZip.ClientID  %>').css('background-color', 'rgb(255, 153, 153)');

        var addFlag = true;
        $.each(OrderRequiredFields, function (i) { if (OrderRequiredFields[i].attr('id') == '<%= tbxShippingAddress1.ClientID  %>') { addFlag = false; } });
        if (addFlag) { OrderRequiredFields.push($('#<%= tbxShippingAddress1.ClientID  %>')); }
        addFlag = true;
        $.each(OrderRequiredFields, function (i) { if (OrderRequiredFields[i].attr('id') == '<%= tbxShippingAddress2.ClientID  %>') { addFlag = false; } });
        if (addFlag) { OrderRequiredFields.push($('#<%= tbxShippingAddress2.ClientID  %>')); }
        addFlag = true;
        $.each(OrderRequiredFields, function (i) { if (OrderRequiredFields[i].attr('id') == '<%= tbxShippingAddressCity.ClientID  %>') { addFlag = false; } });
        if (addFlag) { OrderRequiredFields.push($('#<%= tbxShippingAddressCity.ClientID  %>')); }
        addFlag = true;
        $.each(OrderRequiredFields, function (i) { if (OrderRequiredFields[i].attr('id') == '<%= ddlShippingAddressState.ClientID  %>') { addFlag = false; } });
        if (addFlag) { OrderRequiredFields.push($('#<%= ddlShippingAddressState.ClientID  %>')); }
        addFlag = true;
        $.each(OrderRequiredFields, function (i) { if (OrderRequiredFields[i].attr('id') == '<%= tbxShippingAddressZip.ClientID  %>') { addFlag = false; } });
        if (addFlag) { OrderRequiredFields.push($('#<%= tbxShippingAddressZip.ClientID  %>')); }
      }
    }
  }

  function ToggleOasisShipTo(rbl, $tbxShippingAddress1, $tbxShippingAddress2, $tbxShippingCity, $ddlShippingState, $tbxShippingZip, $tbxShippingZip2) {
    if ($(rbl).find('input:checked').val() == "Facility") {
      $tbxShippingAddress1.val(FacilityAddress.AddressLine1);
      $tbxShippingAddress2.val(FacilityAddress.AddressLine2);
      $tbxShippingCity.val(FacilityAddress.City);
      $ddlShippingState.val(FacilityAddress.State);
      $tbxShippingZip.val(FacilityAddress.PostalCode);
      $tbxShippingZip2.val(FacilityAddress.PostalCodeFour);
    }
    else {
      $tbxShippingAddress1.val('');
      $tbxShippingAddress2.val('');
      $tbxShippingCity.val('');
      $ddlShippingState[0].selectedIndex = 0;
      $tbxShippingZip.val('');
      $tbxShippingZip2.val('');
    }
  }

  function SkinSubstituteOasisOrderIsChosen() {
    if ($('#<%= tblOasisOrder.ClientID  %>').size() == 0)
      return true;
    else if ($('#<%= tblOasisOrder.ClientID  %> input:checked').size() > 0)
      return true;
    else
      return false;
  }

    function UpdateIVRequiredField(isRequired, clientID) {
    if (typeof (IVRequiredFields) == 'undefined')
      return;

    var $element = $('#' + clientID);
    
    if (isRequired) {
      var addFlag = true;
      $.each(IVRequiredFields, function (i) { if (IVRequiredFields[i].attr('id') == clientID) { addFlag = false; } });
      if (addFlag) { IVRequiredFields.push($element); }

      $element.attr("validate", "Required");
    }
    else {
      $.each(IVRequiredFields, function (i) { if (IVRequiredFields[i].attr('id') == clientID) { IVRequiredFields.splice(i, 1); return false; } });

      $element.attr("validate", "None");
    }
  }

    function UpdateOrderRequiredField(isRequired, clientID, toggleBackgroundColor) {
    if (typeof (OrderRequiredFields) == 'undefined')
      return;

    var $element = $('#' + clientID);

    if (isRequired) {
      var addFlag = true;
      $.each(OrderRequiredFields, function (i) { if (OrderRequiredFields[i].attr('id') == clientID) { addFlag = false; } });
      if (addFlag) { OrderRequiredFields.push($element); }

      $element.attr("validate", "Required");

      if (toggleBackgroundColor)
        $element.css('background-color', 'rgb(255, 153, 153)');
    }
    else {
      $.each(OrderRequiredFields, function (i) { if (OrderRequiredFields[i].attr('id') == clientID) { OrderRequiredFields.splice(i, 1); return false; } });

      $element.attr("validate", "None");

      if(toggleBackgroundColor)
        $element.css('background-color', '');
    }
  }

  function TogglePaymentMethod(rbl) {
    if ($(rbl).find('input:checked').val() == "Purchase Order #") {
      UpdateOrderRequiredField(true, '<%= tbxPurchaserPONumber.ClientID  %>', true);
      $('#<%= trPurchasingContactEmail.ClientID  %>').hide();
      $('#<%= trCreditCardWarning.ClientID  %>').hide();

      $('#<%= trNameOfPurchasingOffice.ClientID  %>').show();
      $('#<%= trNameOfPurchasingContact.ClientID  %>').show();
      $('#<%= trPurchasingPhysicianLicense.ClientID  %>').show();
      $('#<%= trPurchasingPhysicianEmail.ClientID  %>').show();
    }
    else {
      UpdateOrderRequiredField(false, '<%= tbxPurchaserPONumber.ClientID  %>', true);
      $('#<%= trNameOfPurchasingOffice.ClientID  %>').hide();
      $('#<%= trNameOfPurchasingContact.ClientID  %>').hide();
      $('#<%= trPurchasingPhysicianLicense.ClientID  %>').hide();
      $('#<%= trPurchasingPhysicianEmail.ClientID  %>').hide();

      $('#<%= trCreditCardWarning.ClientID  %>').show();
      $('#<%= trPurchasingContactEmail.ClientID  %>').show();
    }
  }

    function ToggleDiv($div, showDiv) {
    if (showDiv) {
      $div.show();
    }
    else {
      $div.hide();
    }
  }

    function checkIVRequiredFields() {
    if (IVRequiredFields != null) {
      for (var i = 0; i < IVRequiredFields.length; i++) {
        if (IVRequiredFields[i].val().trim() == '') {
          $('#spnIVRequiredFieldsComplete').text('Required Fields are missing on the Insurance Verification Form');
          return;
        }
      }
      $('#spnIVRequiredFieldsComplete').text('');
    }
    else {
      $('#spnIVRequiredFieldsComplete').text('');
    }
  }

    function checkOrderRequiredFields() {
    if (OrderRequiredFields != null) {
      for (var i = 0; i < OrderRequiredFields.length; i++) {
        if (OrderRequiredFields[i].val().trim() == '') {
          $('#spnOrderRequiredFieldsComplete').text('Required Fields are missing on the Order Form');
          return;
        }
      }
      $('#spnOrderRequiredFieldsComplete').text('');
    }
    else {
      $('#spnOrderRequiredFieldsComplete').text('');
    }
  }

  // Required Field and Submit Logic

    function checkIVRequiredFieldsOnSubmit($reqFieldsList, avoidDuplicateStatusMessages) {
        var statusMessages = new Array();
        if (IVRequiredFields != null) {
            for (var i = 0; i < IVRequiredFields.length; i++) {
                if (IVRequiredFields[i] !== undefined) {

                    if (IVRequiredFields[i].selector.indexOf("txtICD10MainSearch_TxttxtICD10MainSearch") > 0) {
                        let lblPrimaryID = IVRequiredFields[i].selector.replace('txtICD10MainSearch_TxttxtICD10MainSearch', 'lblWoundICD10Primaryshow'); 
                        let lblPrimaryValue = $(lblPrimaryID).text();

                        if (lblPrimaryValue === "" && IVRequiredFields[i].val().trim() !== "" ) {
                            let statusMessage = $(IVRequiredFields[i]).attr('statusmessage') + '- Enter valid ICD-10';
                            if (avoidDuplicateStatusMessages[statusMessage] == null) {
                                statusMessages.push(statusMessage);
                                avoidDuplicateStatusMessages[statusMessage] = true;
                                $reqFieldsList.val($reqFieldsList.val() + statusMessage + ",");
                            }
                        }
                        if (lblPrimaryValue !== "") {
                            IVRequiredFields[i].val(lblPrimaryValue)
                        }
                    }

                    if (IVRequiredFields[i].val().trim() == '') {
                        var statusMessage = $(IVRequiredFields[i]).attr('statusmessage');
                        if (avoidDuplicateStatusMessages[statusMessage] == null) {
                            statusMessages.push(statusMessage);
                            avoidDuplicateStatusMessages[statusMessage] = true;
                            $reqFieldsList.val($reqFieldsList.val() + statusMessage + ",");
                        }
                    }
                }
            }
        }

        var reqFieldLength = $reqFieldsList.val().length;
        if (reqFieldLength > 0) {
            $reqFieldsList.val($reqFieldsList.val().substr(0, reqFieldLength - 1));
        }

        return statusMessages;
    }

    function checkOrderRequiredFieldsOnSubmit($reqFieldsList, avoidDuplicateStatusMessages) {
    var statusMessages = new Array();
    if (OrderRequiredFields != null) {
      for (var i = 0; i < OrderRequiredFields.length; i++) {
        if ($(OrderRequiredFields[i]).is(':visible') && OrderRequiredFields[i].val().trim() == '') {
          var statusMessage = $(OrderRequiredFields[i]).attr('statusmessage');
          if (avoidDuplicateStatusMessages[statusMessage] == null) {
            statusMessages.push(statusMessage);
            avoidDuplicateStatusMessages[statusMessage] = true;
            $reqFieldsList.val($reqFieldsList.val() + statusMessage + ",");
          }
        }
      }
    }

    var reqFieldLength = $reqFieldsList.val().length;
    if (reqFieldLength > 0) {
      $reqFieldsList.val($reqFieldsList.val().substr(0, reqFieldLength - 1));
    }

    return statusMessages;
  }

    function CheckPhysicianSignature() {
        var physicianID = $('[id$=ddlPhysician]').val();
        var clinicianID = $('[id$=ddlClinician]').val()
        var userName = $('[id$=txtUserName]').val();
        var password = $('[id$=txtPassword]').val();

        if ($.trim(userName) !== '' && $.trim(password) !== '' && ($.trim(physicianID) !== '' || $.trim(clinicianID) !== '')) {

            $.ajax({
                url: "../Connections/SkinSubstitute/ValidateSignature",
                data: { physicianID: physicianID, clinicianID: clinicianID, username: userName, password: password },
                type: 'POST',
                async: false,
                dataType: 'json',
                success: function (data) {
                    isValidPhysicianSignature = data;
                }
            });
        }
        else {
            isValidPhysicianSignature = true;
        }
        }

    function checkIVRecommendedFieldsOnSubmit($recFieldsList, avoidDuplicateStatusMessages) {
        var statusMessages = new Array();
        if (IVRecommendedFields != null) {
            for (var i = 0; i < IVRecommendedFields.length; i++) {
                if (IVRecommendedFields[i] !== undefined) {

                    if (IVRecommendedFields[i].selector.indexOf("txtICD10SecondarySearch_TxttxtICD10SecondarySearch") > 0) {
                        let lblSecondaryID = IVRecommendedFields[i].selector.replace('txtICD10SecondarySearch_TxttxtICD10SecondarySearch', 'lblWoundICD10Secondaryshow');
                        let lblSecondaryValue = $(lblSecondaryID).text();

                        if (lblSecondaryValue === "" && IVRecommendedFields[i].val().trim() !== "") {
                            let statusMessage = $(IVRecommendedFields[i]).attr('statusmessage') + '- Enter valid ICD-10';
                            if (avoidDuplicateStatusMessages[statusMessage] == null) {
                                statusMessages.push(statusMessage);
                                avoidDuplicateStatusMessages[statusMessage] = true;
                                $recFieldsList.val($recFieldsList.val() + statusMessage + ",");
                            }
                        }
                        if (lblSecondaryValue !== "") {
                            IVRecommendedFields[i].val(lblSecondaryValue)
                        }
                    }


                    if (IVRecommendedFields[i].val().trim() == '') {
                        var statusMessage = $(IVRecommendedFields[i]).attr('statusmessage');
                        if (avoidDuplicateStatusMessages[statusMessage] == null) {
                            statusMessages.push(statusMessage);
                            avoidDuplicateStatusMessages[statusMessage] = true;
                            $recFieldsList.val($recFieldsList.val() + statusMessage + ",");
                        }
                    }
                }
            }
        }

        recFieldLength = $recFieldsList.val().length;
        if (recFieldLength > 0) {
            $recFieldsList.val($recFieldsList.val().substr(0, recFieldLength - 1));
        }

         if ($("#<%= hdnIVDocumentType.ClientID %>").val() === "SkinSubstituteOrganogenesisIVDocument") {
            CheckPhysicianSignature();
            var signatureMsg = "The username or password used to sign the form does not match the Clinician or Physician selected on the form";
            if (!isValidPhysicianSignature) {
                statusMessages.push(signatureMsg);
            }
            else {
                var index = statusMessages.indexOf(signatureMsg);
                if (index > 0) {
                    statusMessages.splice(index,1);
                    }
                }
            }

        return statusMessages;
    }

    function checkOrderRecommendedFieldsOnSubmit($recFieldsList, avoidDuplicateStatusMessages) {
    var statusMessages = new Array();

    if (OrderRecommendedFields != null) {
      for (var i = 0; i < OrderRecommendedFields.length; i++) {
        if ($(OrderRecommendedFields[i]).is(':visible') && $(OrderRecommendedFields[i]).val().trim() == '') {
          var statusMessage = $(OrderRecommendedFields[i]).attr('statusmessage');
          if (avoidDuplicateStatusMessages[statusMessage] == null) {
            statusMessages.push(statusMessage);
            avoidDuplicateStatusMessages[statusMessage] = true;
            $recFieldsList.val($recFieldsList.val() + statusMessage + ",");
          }
        }
      }
    }

    recFieldLength = $recFieldsList.val().length;
    if (recFieldLength > 0) {
      $recFieldsList.val($recFieldsList.val().substr(0, recFieldLength - 1));
    }
    return statusMessages;
  }

    function checkRequiredFields_SkinSubstitute(checkForIVForm, checkForOrderForm) {
    var $reqFieldsListIV = $('#<%= hdnReqFieldsListIV.ClientID %>');
    var $reqFieldsListOrder = $('#<%= hdnReqFieldsListOrder.ClientID %>');
    var avoidDuplicateStatusMessages = {};

    $reqFieldsListIV.val('');
    $reqFieldsListOrder.val('');

    var ivRequiredFieldsMissing = new Array();
    if (checkForIVForm) {
      ivRequiredFieldsMissing = checkIVRequiredFieldsOnSubmit($reqFieldsListIV, avoidDuplicateStatusMessages);
      if (ivRequiredFieldsMissing.length) {
          $('#<%= hdnAllRequiredFieldsCompleteForIV.ClientID %>').val('false');
      }
      else {
          $('#<%= hdnAllRequiredFieldsCompleteForIV.ClientID %>').val('true');
      }
    }

    var orderRequiredFieldsMissing = new Array();
    if (checkForOrderForm || $('#<%= hdnProductName.ClientID %>').val() == 'Oasis Matrix') {
      orderRequiredFieldsMissing = checkOrderRequiredFieldsOnSubmit($reqFieldsListOrder, avoidDuplicateStatusMessages);
      if (orderRequiredFieldsMissing.length)
        $('#<%= hdnAllRequiredFieldsCompleteForOrder.ClientID %>').val('false');
      else
        $('#<%= hdnAllRequiredFieldsCompleteForOrder.ClientID %>').val('true');
    }

    return ivRequiredFieldsMissing.concat(orderRequiredFieldsMissing);
  }

    function checkRecommendedFields_SkinSubstitute(checkForIVForm, checkForOrderForm) {
    var $recFieldsListIV = $('#<%= hdnRecFieldsListIV.ClientID %>');
    var $recFieldsListOrder = $('#<%= hdnRecFieldsListOrder.ClientID %>');
    var avoidDuplicateStatusMessages = {};

    $recFieldsListIV.val('');
    $recFieldsListOrder.val('');

    var ivRecommendedFieldsMissing = new Array();
    if (checkForIVForm) {
      ivRecommendedFieldsMissing = checkIVRecommendedFieldsOnSubmit($recFieldsListIV, avoidDuplicateStatusMessages);
    }
    var orderRecommendedFieldsMissing = new Array();
    if (checkForOrderForm || $('#<%= hdnProductName.ClientID %>').val() == 'Oasis Matrix') {
      orderRecommendedFieldsMissing = checkOrderRecommendedFieldsOnSubmit($recFieldsListOrder, avoidDuplicateStatusMessages);
    }

    return ivRecommendedFieldsMissing.concat(orderRecommendedFieldsMissing);
  }

    function skinSubstituteCheckWoundIsChosen() {
    if ($('#tblWoundList').size() == 0)
      return true;
    else
      return $('input[id*=chkWound]:checked', $('#tblWoundList')).length;
    }

    function skinSubstituteCheckWoundInformationWoundIsChosen() {
        if ($('#tblWoundInformationWoundList').size() == 0)
          return true;
        else
          return $('input[id*=chkWound]:checked', $('#tblWoundInformationWoundList')).length;
    }

    function skinSubstituteCheckResearchWoundIsChosen() {
      if ($('#tblResearchWoundList').size() == 0)
          return true;
      else
          return $('input[id*=chkResearchWound]:checked', $('#tblResearchWoundList')).length;
  }

    function skinSubstituteFormIsChosen() {
    if ($('#<%= hdnProductName.ClientID %>').val() == 'Oasis Matrix')
      return true;
    else
      return $('#<%= chkEligibility.ClientID %>').is(':checked') || $('#<%= chkOrder.ClientID %>').is(':checked');
  }

    function skinSubstituteGetInvalidFields() {
    var submitIVForm = $('#<%= chkEligibility.ClientID %>').is(':checked');
    var submitOrderForm = $('#<%= chkOrder.ClientID %>').is(':checked');
    var validTime = true;
    var validDate = true;
    var invalidFields = new Array();

    if (submitIVForm) {

      if ('<%= dcDateOfProcedure.Visible %>' != 'False' && !ValidateDate($('#<%= dcDateOfProcedure.ClientID %>').val(), $('#spnDateOfProcedureError'))) {
        invalidFields.push('Procedure Date must be in format mm/dd/yyyy.');
        validDate = false;
      }

      if ('<%= dcDateOfProcedure.Visible %>' != 'False' && !VerifyDateIsFutureDate($('#<%= dcDateOfProcedure.ClientID %>').val(), $('#spnDateOfProcedureFutureError'))) {
        invalidFields.push('Procedure Date must be at least 1 day after the current visit date');
        validDate = false;
      } 

      if ('<%= dcAnticipatedApplicationDate.Visible %>' != 'False' && !ValidateDate($('#<%= dcAnticipatedApplicationDate.ClientID %>').val(), $('#spnAnticipatedApplicationDateError'))) {
            invalidFields.push('Anticipated Application Date must be in format mm/dd/yyyy.');
            validDate = false;
      }

        var dateControls = $('.ProcedureDateControl').filter(':visible');
        if (dateControls && dateControls.length > 0) {
            dateControls.each(function (index) {
                let dcProcedureDate = "#" + $(this).attr('id');
                if (!ValidateDate($(dcProcedureDate).val(), $('#spnDateOfProcedureError' + index))) {
                    invalidFields.push('Procedure Date must be in format mm/dd/yyyy.');
                    validDate = false;
                }
            });
        }

    }

    if (submitOrderForm) {
      var twentyFourHourTime = "<%= SessionManager.TwentyFourHourTime %>" != "False";
      if ('<%= tbxOrderProcedureTime.Visible %>' != 'False' && !TimeControl.RunTimeValidator(document.getElementById('<%= tbxOrderProcedureTime.ClientID %>'), twentyFourHourTime)) {
        // invalid time.. do not clear for submit.. add message
        var errorMessage = "";
        if(twentyFourHourTime)
          errorMessage = "Procedure Time must be in format:  \"HH:MM\"";
        else
          errorMessage = "Procedure Time must be in format:  \"HH:MM AM/PM\"";

        invalidFields.push(errorMessage);
        validTime = false;
      }
      if (validDate) {
        if ('<%= tbxOrderProcedureDate.Visible %>' != 'False' && !ValidateDate($('#<%= tbxOrderProcedureDate.ClientID %>').val(), $('#spnOrderProcedureDateError'))) {
          // invalid date.. do not clear for submit.. add message
          $('#ulInvalidFields').append('Procedure Date must be in format mm/dd/yyyy');
          validDate = false;
        }

        if ('<%= tbxOrderProcedureDate.Visible %>' != 'False' && !VerifyDateIsFutureDate($('#<%= tbxOrderProcedureDate.ClientID %>').val(), $('#spnOrderProcedureDateFutureError'))) {
          invalidFields.push('Procedure Date must be at least 1 day after the current visit date');
          validDate = false;
        }

        if ('<%= tbxRequestedDeliveryDate.Visible %>' != 'False' && !ValidateDate($('#<%= tbxRequestedDeliveryDate.ClientID %>').val(), $('#spnRequestedDeliveryDateError'))) {
          // invalid date.. do not clear for submit.. add message
          invalidFields.push('Requested Delivery Date must be in format mm/dd/yyyy');
          validDate = false;
        }

        if ('<%= tbxRequestedDeliveryDate.Visible %>' != 'False' && !VerifyDateIsFutureDate($('#<%= tbxRequestedDeliveryDate.ClientID %>').val(), $('#spnRequestedDeliveryDateFutureError'))) {
          invalidFields.push('Requested Delivery Date must be at least 1 day after the current visit date');
          validDate = false;
        }
      }
    }

    return invalidFields;
  }

    function skinSubstituteGetMissingRequiredFields() {
    var submitIVForm = $('#<%= chkEligibility.ClientID %>').is(':checked');
    var submitOrderForm = $('#<%= chkOrder.ClientID %>').is(':checked');

    return checkRequiredFields_SkinSubstitute(submitIVForm, submitOrderForm);
  }

    function skinSubstituteGetMissingRecommendedFields() {
    var submitIVForm = $('#<%= chkEligibility.ClientID %>').is(':checked');
    var submitOrderForm = $('#<%= chkOrder.ClientID %>').is(':checked');

    return checkRecommendedFields_SkinSubstitute(submitIVForm, submitOrderForm);
  }
  
    function quickViewPostShowWorkingWindow() {
    $('#<%= tbxPatientName.ClientID %>').removeAttr('disabled');
    $('#<%= ddlPatientSex.ClientID %>').removeAttr('disabled');

    $('#<%= tbxShippingAddress1.ClientID  %>').removeAttr("disabled");
    $('#<%= tbxShippingAddress2.ClientID  %>').removeAttr("disabled");
    $('#<%= tbxShippingAddressCity.ClientID  %>').removeAttr("disabled");
    $('#<%= ddlShippingAddressState.ClientID  %>').removeAttr("disabled");
    $('#<%= tbxShippingAddressZip.ClientID  %>').removeAttr("disabled");
    $('#<%= tbxShippingAddressZip2.ClientID  %>').removeAttr("disabled");

    $('#<%= tbxQVShippingAddress1.ClientID  %>').removeAttr("disabled");
    $('#<%= tbxQVShippingAddress2.ClientID  %>').removeAttr("disabled");
    $('#<%= tbxQVShippingAddressCity.ClientID  %>').removeAttr("disabled");
    $('#<%= ddlQVShippingAddressState.ClientID  %>').removeAttr("disabled");
    $('#<%= tbxQVShippingAddressZip.ClientID  %>').removeAttr("disabled");
    $('#<%= tbxQVShippingAddressZip2.ClientID  %>').removeAttr("disabled");

    if ($('#<%= lblPatientSSN.ClientID %>').text() != '') {
      $('#<%= tbxPatientSSN.ClientID %>').val($('#<%= lblPatientSSN.ClientID %>').html());
    }

    if ($('#<%= lblPatientDOB.ClientID %>').text() != '') {
        $('#<%= dcPatientDOB.ClientID %>').val($('#<%= lblPatientDOB.ClientID %>').html());
    }

    var woundIDs = [];
    
    $('input[id*=chkWound]:checked', $('#tblWoundList')).each(function () { woundIDs.push($(this).val()); });
    $('input[id*=chkWound]:checked', $('#tblWoundInformationWoundList')).each(function () { woundIDs.push($(this).val()); });
        
    $('#<%= hdnWounds.ClientID %>').val(woundIDs);
    $('#<%= hdnSelectedWoundInformation.ClientID %>').val(JSON.stringify(SelectedWounds))

    //buildWoundQuestions();

    var $woundInfo = $('#tblWoundInfo');
    $('input[id$=hdnResultOfAccident]', $woundInfo).val($('span[id$=lblResultOfAccident]', $woundInfo).html());
    $('input[id$=hdnDateOfAccident]', $woundInfo).val($('span[id$=lblDateOfAccident]', $woundInfo).html());
    $('input[id$=hdnAccidentType]', $woundInfo).val($('span[id$=lblAccidentType]', $woundInfo).html());
    $('input[id$=hdnResponsibleParty]', $woundInfo).val($('span[id$=lblResponsibleParty]', $woundInfo).html());

    //research section
    var woundResearchIDs = [];
    $('input[id*=chkResearchWound]:checked', $('#tblResearchWoundList')).each(function () { woundResearchIDs.push($(this).val()); });
    $('#<%= hdnResearchWounds.ClientID %>').val(woundResearchIDs);

    var $researchWoundInfo = $('#tblResearchWoundInfo');
    $('input[id$=hdnResultOfResearchAccident]', $researchWoundInfo).val($('span[id$=lblResultOfResearchAccident]', $researchWoundInfo).html());
    $('input[id$=hdnDateOfResearchAccident]', $researchWoundInfo).val($('span[id$=lblDateOfResearchAccident]', $researchWoundInfo).html());
    $('input[id$=hdnResearchAccidentType]', $researchWoundInfo).val($('span[id$=lblResearchAccidentType]', $researchWoundInfo).html());
    $('input[id$=hdnResearchResponsibleParty]', $researchWoundInfo).val($('span[id$=lblResearchResponsibleParty]', $researchWoundInfo).html());
    //research section
    var template = _.template($('#hdnICD9CodeTemplate-template').html());

    var ICD9Codes = [];
    var count = 1;
    $('span[id*=ICD9Code]', $('#<%= tblICD9Codes.ClientID %>')).each(function () {
      if (!$('#hdnICD9Code' + count).length) {
        $(template(index = count, value = $(this).text())).insertAfter('#<%= tblICD9Codes.ClientID %> tr:last');
        count++;
      }
    });

    var template2 = _.template($('#hdnICD9DescriptionTemplate-template').html());

    var ICD9Descriptions = [];
    count = 1;
    $('span[id*=ICD9Description]', $('#<%= tblICD9Codes.ClientID %>')).each(function () {
      if (!$('#hdnICD9Description' + count).length) {
        $(template2(index = count, value = $(this).text())).insertAfter('#<%= tblICD9Codes.ClientID %> tr:last');
        count++;
      }
    });

    var template3 = _.template($('#hdnICD10CodeTemplate-template').html());

    var ICD10Codes = [];
    var count = 1;
    $('span[id*=ICD10Code]', $('#<%= tblICD10Codes.ClientID %>')).each(function () {
        if (!$('#hdnICD10Code' + count).length) {
            $(template3(index = count, value = $(this).text())).insertAfter('#<%= tblICD10Codes.ClientID %> tr:last');
            count++;
        }
    });

    var template4 = _.template($('#hdnICD10DescriptionTemplate-template').html());

    var ICD10Descriptions = [];
    count = 1;
    $('span[id*=ICD10Description]', $('#<%= tblICD10Codes.ClientID %>')).each(function () {
        if (!$('#hdnICD10Description' + count).length) {
            $(template4(index = count, value = $(this).text())).insertAfter('#<%= tblICD10Codes.ClientID %> tr:last');
            count++;
        }
    });
  }

    function ValidateNPI(sender, args) {
        if ($("#<%= hdnIVDocumentType.ClientID %>").val() != "SkinSubstituteOrganogenesisIVDocument") {
            var input = $('#<%= tbxFacilityNPI.ClientID %>');
            if (input.val().length > 0) {
                args.IsValid = IsValidPhoneNumber(sender, false, IsValidFormNPINumber(input.val()));
                return args.IsValid;
            }
            else {
                $('#cstFacilityNPIVal').css('display', 'none');
                return true;
            }
        }
      }

    function ValidatePhysicianNPI(sender, args) {
        if ($("#<%= hdnIVDocumentType.ClientID %>").val() != "SkinSubstituteOrganogenesisIVDocument") {
            var input = $('#<%= tbxPhysicianNPI.ClientID %>');
            if (input.val().length > 0) {
                args.IsValid = IsValidPhoneNumber(sender, false, IsValidFormNPINumber(input.val()));
                return args.IsValid;
            }
            else {
                $('#cstPhysicianNPIVal').css('display', 'none');
                return true;
            }
        }
    }
    function IsValidFormNPINumber(val) {
        var regex = /^[0-9]{10,10}$/;
        return regex.test(val);
    }

    function DoSupportingDocumentation() {
        var endDate = $('#<%= hdnEndDate.ClientID %>').val();
        var strAdmissionDate = $('#<%= hdnAdmissionDate.ClientID %>').val();
        var dtAdmissionDate = null;
        if (strAdmissionDate != '')
            dtAdmissionDate = new Date(strAdmissionDate);

        var startDate = new Date(endDate);
        startDate.setMonth(startDate.getMonth() - 1);

        if (dtAdmissionDate != null && dtAdmissionDate > startDate)
            startDate = dtAdmissionDate;

        var strStartDate = startDate.getMonth() + 1 + '/' + startDate.getDate() + '/' + startDate.getFullYear();
        InitializeSDControl("ctp", $('#<%= hdnEncPatientID.ClientID %>').val(), strStartDate, strStartDate, $('#<%= hdnEndDate.ClientID %>').val(), $('#<%= hdnEndDate.ClientID %>').val(), null, '', $('#<%= hdnVendorName.ClientID %>').val(), $('#<%= hdnEncUserID.ClientID %>').val());
    }



    var FormattedPhoneNumber = '';
    function IsValidFormPhoneNumber(txtPhoneOneID, txtPhoneTwoID, txtPhoneThreeID) {
        FormattedPhoneNumber = '';
        var regex = /^[0-9]{10,10}$/;
        FormattedPhoneNumber = $(txtPhoneOneID).val() + $(txtPhoneTwoID).val() + $(txtPhoneThreeID).val();
        if (regex.test(FormattedPhoneNumber))
            return true;
        else
            return false;
    }

    function IsValidPhoneNumber(sender, IsRequiredPhone, IsPhoneNumberValid) {
        var isvalid = true;
        if (IsRequiredPhone) {
            if (IsPhoneNumberValid) {
                $('#' + sender.id).hide();
                isvalid = true;
            }
            else if (FormattedPhoneNumber != '') {
                isvalid = false;
                $('#' + sender.id).show();
            }
            else {
                $('#' + sender.id).show();
                isvalid = false;
            }
        }
        else if (FormattedPhoneNumber != '') {
            if (IsPhoneNumberValid) {
                $('#' + sender.id).hide();
                isvalid = true;
            }
            else {
                isvalid = false;
                $('#' + sender.id).show();
            }
        }
        else {
            $('#' + sender.id).hide();
            isvalid = true;
        }
        return isvalid;
    }


    function PhoneNumberValidation(sender, args) {
        args.IsValid = IsValidPhoneNumber(sender, false, IsValidFormPhoneNumber('#<%= tbxPatientPhone1.ClientID %>', '#<%= tbxPatientPhone2.ClientID %>', '#<%= tbxPatientPhone3.ClientID %>'));
    }

    function CellPhoneNumberValidation(sender, args) {
        args.IsValid = IsValidPhoneNumber(sender, false, IsValidFormPhoneNumber('#<%= tbxPatientCellPhone1.ClientID %>', '#<%= tbxPatientCellPhone2.ClientID %>', '#<%= tbxPatientCellPhone3.ClientID %>'));
    }

    function SNFPhoneNumberValidation(sender, args) {
        args.IsValid = IsValidPhoneNumber(sender, false, IsValidFormPhoneNumber('#<%= tbxSNFPhone1.ClientID %>', '#<%= tbxSNFPhone2.ClientID %>', '#<%= tbxSNFPhone3.ClientID %>'));
    }

    function EmergencyContactPhoneValidation(sender, args) {
        args.IsValid = IsValidPhoneNumber(sender, false, IsValidFormPhoneNumber('#<%= tbxEmergencyContactPhone1.ClientID %>', '#<%= tbxEmergencyContactPhone2.ClientID %>', '#<%= tbxEmergencyContactPhone3.ClientID %>'));
    }

    function CaregiverPhoneValidation(sender, args) {
        args.IsValid = IsValidPhoneNumber(sender, false, IsValidFormPhoneNumber('#<%= tbxCaregiverPhone1.ClientID %>', '#<%= tbxCaregiverPhone2.ClientID %>', '#<%= tbxCaregiverPhone3.ClientID %>'));
    }

    function PrimaryInsurancePhoneValidation(sender, args) {
        args.IsValid = IsValidPhoneNumber(sender, false, IsValidFormPhoneNumber('#<%= tbxPInsurancePhone1.ClientID %>', '#<%= tbxPInsurancePhone2.ClientID %>', '#<%= tbxPInsurancePhone3.ClientID %>'));
    }

    function SecondaryInsurancePhoneValidation(sender, args) {
        args.IsValid = IsValidPhoneNumber(sender, false, IsValidFormPhoneNumber('#<%= tbxSInsurancePhone1.ClientID %>', '#<%= tbxSInsurancePhone2.ClientID %>', '#<%= tbxSInsurancePhone3.ClientID %>'));
    }

    function TertiaryInsurancePhoneValidation(sender, args) {
        args.IsValid = IsValidPhoneNumber(sender, false, IsValidFormPhoneNumber('#<%= tbxTInsurancePhone1.ClientID %>', '#<%= tbxTInsurancePhone2.ClientID %>', '#<%= tbxTInsurancePhone3.ClientID %>'));
    }

    function FacilityPhoneValidation(sender, args) {
        args.IsValid = IsValidPhoneNumber(sender, false, IsValidFormPhoneNumber('#<%= tbxFacilityPhone1.ClientID %>', '#<%= tbxFacilityPhone2.ClientID %>', '#<%= tbxFacilityPhone3.ClientID %>'));
    }

    function PhysicianPhoneValidation(sender, args) {
        args.IsValid = IsValidPhoneNumber(sender, false, IsValidFormPhoneNumber('#<%= tbxPhysicianPhone1.ClientID %>', '#<%= tbxPhysicianPhone2.ClientID %>', '#<%= tbxPhysicianPhone3.ClientID %>'));
    }
    
    function PhysicianFaxValidation(sender, args) {
        args.IsValid = IsValidPhoneNumber(sender, false, IsValidFormPhoneNumber('#<%= tbxPhysicianFax1.ClientID %>', '#<%= tbxPhysicianFax2.ClientID %>', '#<%= tbxPhysicianFax3.ClientID %>'));
    }

    function FacilityFaxValidation(sender, args) {
        args.IsValid = IsValidPhoneNumber(sender, false, IsValidFormPhoneNumber('#<%= tbxFacilityFax1.ClientID %>', '#<%= tbxFacilityFax2.ClientID %>', '#<%= tbxFacilityFax3.ClientID %>'));
    }

    function FacilityContactPhoneValidation(sender, args) {
        args.IsValid = IsValidPhoneNumber(sender, false, IsValidFormPhoneNumber('#<%= tbxFacilityContactPhone1.ClientID %>', '#<%= tbxFacilityContactPhone2.ClientID %>', '#<%= tbxFacilityContactPhone3.ClientID %>'));
    }

    function WorkerCompensationPhoneValidation(sender, args) {
        args.IsValid = IsValidPhoneNumber(sender, false, IsValidFormPhoneNumber('#<%= tbxWorkerCompensationPhone1.ClientID %>', '#<%= tbxWorkerCompensationPhone2.ClientID %>', '#<%= tbxWorkerCompensationPhone3.ClientID %>'));
    }

     function PrimaryCarePhysicianPhoneValidation(sender, args) {
        args.IsValid = IsValidPhoneNumber(sender, false, IsValidFormPhoneNumber('#<%= tbxPrimaryCarePhysicianPhone1.ClientID %>', '#<%= tbxPrimaryCarePhysicianPhone2.ClientID %>', '#<%= tbxPrimaryCarePhysicianPhone3.ClientID %>'));
    }

    function ChkUpdateSuggested(chk) {
        let isChecked = chk.checked;
        let lstChks = document.querySelectorAll(".chkICD10ResearchCode input[type='checkbox']");
        for (var i = 0; i < lstChks.length; i++) {
            lstChks[i].checked=isChecked;
            }
    }
    function ChkUpdate(chk) {
        let isChecked = chk.checked;
        let selectAllCheckbox = document.getElementById('<%= chkICD10CodeSelectAll.ClientID %>');
        let countIsChecked = document.querySelectorAll(".chkICD10ResearchCode input[type='checkbox']:checked").length;
        let countCheckox = document.querySelectorAll(".chkICD10ResearchCode input[type='checkbox']").length
        selectAllCheckbox.checked = isChecked && (countIsChecked === countCheckox);
    } 
    function ValidateICD10CheckBoxList(sender, args) {
        let countIsChecked = document.querySelectorAll(".chkICD10ResearchCode input[type='checkbox']:checked").length;
        let countCheckox = document.querySelectorAll(".chkICD10ResearchCode input[type='checkbox']").length
        args.IsValid = (countIsChecked > 0 || countCheckox === 0);
    }
    function ValidateProductAuthorizationProductSelection(sender, args) {
        let countIsChecked = document.querySelectorAll(".rblProductAuthorizationProductSelection input[type='radio']:checked").length;
        args.IsValid = document.getElementById('<%= chkPriorAuthorization.ClientID %>').checked ? countIsChecked > 0 : true;
    }
    function ValidateProductRequestedSelection(sender, args) {
        let countIsChecked = document.querySelectorAll(".trProductRequestedSelection input[type=checkbox]:checked").length;        
        args.IsValid = countIsChecked > 0;
        if (args.IsValid) {
            document.querySelectorAll(".trProductRequestedSelection span").forEach(element => {
                element.classList.remove('validationText');
            });      
        } else {
            document.querySelectorAll(".trProductRequestedSelection span").forEach(element => {
                element.classList.add('validationText');
            });      
        }
    }
    function ValidateAnticipationCtpSelection(sender, args) {
        const countIsChecked = document.querySelectorAll(".trAnticipatedCtpSelection input[type=checkbox]:checked").length;
        args.IsValid = countIsChecked > 0;
        if (args.IsValid) {
            document.querySelectorAll(".trAnticipatedCtpSelection span").forEach(element => {
                element.classList.remove('validationText');
            });
        } else {
            document.querySelectorAll(".trAnticipatedCtpSelection span").forEach(element => {
                element.classList.add('validationText');
            });
        }
    }

    function ValidateProductCptCodesSelection(sender, args) {
        if (sender.id == 'cstProductGrafixPlPrime' && $('#<%= tdGrafixPlPrime.ClientID %> input[type=checkbox]:checked').length > 0) {
            let countIsChecked = $('#<%= tdGrafixPlPrimeGroup.ClientID %> input[type=checkbox]:checked').length
            args.IsValid = countIsChecked > 0;
            let childElements = $('#<%= tdGrafixPlPrimeGroup.ClientID %> span');
            ApplyValidationToCheckboxGroup(childElements, args.IsValid);
        }
        if (sender.id == 'cstProductOasisWound' && $('#<%= tdOasisWound.ClientID %> input[type=checkbox]:checked').length > 0) {
            let countIsChecked = $('#<%= tdOasisWoundGroup.ClientID %> input[type=checkbox]:checked').length
            args.IsValid = countIsChecked > 0;
            let childElements = $('#<%= tdOasisWoundGroup.ClientID %> span');
            ApplyValidationToCheckboxGroup(childElements, args.IsValid);
        }
        if (sender.id == 'cstProductGrafixPrime' && $('#<%= tdGrafixPrime.ClientID %> input[type=checkbox]:checked').length > 0) {
            let countIsChecked = $('#<%= tdGrafixPrimeGroup.ClientID %> input[type=checkbox]:checked').length
            args.IsValid = countIsChecked > 0;
            let childElements = $('#<%= tdGrafixPrimeGroup.ClientID %> span');
            ApplyValidationToCheckboxGroup(childElements, args.IsValid);
        }
        if (sender.id == 'cstProductOasisBurn' && $('#<%= tdOasisBurn.ClientID %> input[type=checkbox]:checked').length > 0) {
            let countIsChecked = $('#<%= tdOasisBurnGroup.ClientID %> input[type=checkbox]:checked').length
            args.IsValid = countIsChecked > 0;
            let childElements = $('#<%= tdOasisBurnGroup.ClientID %> span');
            ApplyValidationToCheckboxGroup(childElements, args.IsValid);
        }
        if (sender.id == 'cstProductGrafixCore' && $('#<%= tdGrafixCore.ClientID %> input[type=checkbox]:checked').length > 0) {
            let countIsChecked = $('#<%= tdGrafixCoreGroup.ClientID %> input[type=checkbox]:checked').length
            args.IsValid = countIsChecked > 0;
            let childElements = $('#<%= tdGrafixCoreGroup.ClientID %> span');
            ApplyValidationToCheckboxGroup(childElements, args.IsValid);
        }
        if (sender.id == 'cstProductOasisUltra' && $('#<%= tdOasisUltra.ClientID %> input[type=checkbox]:checked').length > 0) {
            let countIsChecked = $('#<%= tdOasisUltraGroup.ClientID %> input[type=checkbox]:checked').length
            args.IsValid = countIsChecked > 0;
            let childElements = $('#<%= tdOasisUltraGroup.ClientID %> span');
            ApplyValidationToCheckboxGroup(childElements, args.IsValid);
        }
        if (sender.id == 'cstProductGrafixPlus' && $('#<%= tdGrafixPlus.ClientID %> input[type=checkbox]:checked').length > 0) {
            let countIsChecked = $('#<%= tdGrafixPlusGroup.ClientID %> input[type=checkbox]:checked').length
            args.IsValid = countIsChecked > 0;
            let childElements = $('#<%= tdGrafixPlusGroup.ClientID %> span');
            ApplyValidationToCheckboxGroup(childElements, args.IsValid);
        }
        if (sender.id == 'cstTrunkArmsLegs' && $('#<%= tdTrunkArmsLegs.ClientID %> input[type=checkbox]:checked').length > 0) {
            let countIsChecked = $('#<%= tdTrunkArmsLegsGroup.ClientID %> input[type=checkbox]:checked').length
            args.IsValid = countIsChecked > 0;
            let childElements = $('#<%= tdTrunkArmsLegsGroup.ClientID %> span');
            ApplyValidationToCheckboxGroup(childElements, args.IsValid);
        }
        if (sender.id == 'cstFaceHandsFeet' && $('#<%= tdFaceHandsFeet.ClientID %> input[type=checkbox]:checked').length > 0) {
            let countIsChecked = $('#<%= tdFaceHandsFeetGroup.ClientID %> input[type=checkbox]:checked').length
            args.IsValid = countIsChecked > 0;
            let childElements = $('#<%= tdFaceHandsFeetGroup.ClientID %> span');
            ApplyValidationToCheckboxGroup(childElements, args.IsValid);
        }
    }

    function ApplyValidationToCheckboxGroup(childElements, isValid) {
        if (isValid) {
            childElements.each(index => {
                childElements[index].classList.remove('validationText');
            });
        } else {
            childElements.each(index => {
                childElements[index].classList.add('validationText');
            });
        }
    }

    function Validate(procedureSetting) {
        if (procedureSetting[0].value && procedureSetting[0].value === "Other") {
            document.getElementById('<%= txtProcedureSettingWoundOther.ClientID %>').style.visibility = 'visible';
            IVRequiredFields.push($('#<%= txtProcedureSettingWoundOther.ClientID %>'));


            var lastSavedValue = document.getElementById('<%= hdnProcedureSettingOther.ClientID %>').value;
            if (lastSavedValue)
                document.getElementById('<%= txtProcedureSettingWoundOther.ClientID %>').value = lastSavedValue;
        }
        else {
            document.getElementById('<%= txtProcedureSettingWoundOther.ClientID %>').style.visibility = 'hidden';
            const index = IVRequiredFields.findIndex(x => x[0].id === '<%= txtProcedureSettingWoundOther.ClientID %>');

            if (index>0)
                IVRequiredFields.splice(index,1);

            document.getElementById('<%= txtProcedureSettingWoundOther.ClientID %>').value = "";

            let ddlprocedureSetting = $('#' + procedureSetting[0].id);
            if (ddlprocedureSetting[0].options.selectedIndex == 0) {
                IVRequiredFields.push(procedureSetting)

            }
        }
    }

    function ValidateOther(procedureSettingOther) {
        if (procedureSettingOther[0] && procedureSettingOther[0].value.trim() === "") {
            const index = IVRequiredFields.findIndex(x => x[0].id === '<%= txtProcedureSettingWoundOther.ClientID %>');

            if (index < 0) {
                IVRequiredFields.push($('#<%= txtProcedureSettingWoundOther.ClientID %>'));
            }
        }       
    }

    function ClearWoundLabel(id, diagnosisType) {
        let inputId, lblId, statuslblId, hdnICD10ID;

        if (diagnosisType == 'Primary') {
            inputId = id.attr('id').replace('lnkWoundICD10PrimaryRemove', 'txtICD10MainSearch_TxttxtICD10MainSearch');
            lblId = id.attr('id').replace('lnkWoundICD10PrimaryRemove', 'lblWoundICD10Primaryshow');
            let ddlDiagnosis = $('#' + inputId);
            let woundLabel = $("#" + id.attr('id').replace('lnkWoundICD10PrimaryRemove', 'lblWound')).text();
            hdnICD10ID = id.attr('id').replace('lnkWoundICD10PrimaryRemove', 'hdnWoundICD10Primary');
            let statusMessage = woundLabel.substring(0, woundLabel.indexOf('-'));
            statuslblId = $("#" + id.attr('id').replace('lnkWoundICD10PrimaryRemove', 'lblWoundICD10Primary')).text();
            ddlDiagnosis.attr('statusmessage', statusMessage + ' - ' + statuslblId);
            IVRequiredFields.push(ddlDiagnosis);
        }
        if (diagnosisType == 'Secondary') {
            inputId = id.attr('id').replace('lnkWoundICD10SecondaryRemove', 'txtICD10SecondarySearch_TxttxtICD10SecondarySearch');
            lblId = id.attr('id').replace('lnkWoundICD10SecondaryRemove', 'lblWoundICD10Secondaryshow');
            let ddlDiagnosis = $('#' + inputId);
            let woundLabel = $("#" + id.attr('id').replace('lnkWoundICD10SecondaryRemove', 'lblWound')).text();
            hdnICD10ID = id.attr('id').replace('lnkWoundICD10SecondaryRemove', 'hdnWoundICD10Secondary');
            let statusMessage = woundLabel.substring(0, woundLabel.indexOf('-'));
            statuslblId = $("#" + id.attr('id').replace('lnkWoundICD10SecondaryRemove', 'lblWoundICD10Secondary')).text();
            ddlDiagnosis.attr('statusmessage', statusMessage + ' - ' + statuslblId);
            IVRecommendedFields.push(ddlDiagnosis);
        }
        $('#' + inputId).val('');
        $('#' + lblId).text('');
        $("#" + hdnICD10ID).val('');
        $('#' + id.attr('id')).hide();
    }


    function CheckPhysicianNPI(sender, args) {
        if ($("#<%= hdnIVDocumentType.ClientID %>").val() == "SkinSubstituteOrganogenesisIVDocument") {
            args.IsValid = CheckNPI(sender, $('#<%= tbxPhysicianNPI.ClientID %>').val().replace(/ /g, ''));
        }
    }

    function CheckFacilityNPI(sender, args) {
        if ($("#<%= hdnIVDocumentType.ClientID %>").val() == "SkinSubstituteOrganogenesisIVDocument") {
            args.IsValid = CheckNPI(sender, $('#<%= tbxFacilityNPI.ClientID %>').val().replace(/ /g, ''));
        }
    }

    function CheckNPI(sender, npi) {
        var isValid = true;
        if (npi.length > 0) {
            isValid = isValidNPI(npi);
            if (isValid) {
                $('#' + sender.id).hide();
            }
            else {
                $('#' + sender.id).show();
            }
        }
        return isValid;
    }   

    function PhysicianContactFaxValidation(sender, args) {
        args.IsValid = IsValidPhoneNumber(sender, false, IsValidFormPhoneNumber('#<%= tbxPhysicianContactFax1.ClientID %>', '#<%= tbxPhysicianContactFax2.ClientID %>', '#<%= tbxPhysicianContactFax3.ClientID %>'));
     }

    function ToggleWoundFreeOfInfection(ddl, woundDocumentID) {
        let id = ddl.attr('id');
        const skinSubstituteLabel = $("#" + id.replace("ddlWoundFreeOfInfection", "lblWoundFreeOfInfection")).text();
        let woundData = SelectedWounds.filter(function (wound) { return wound.WoundDocumentID.toString() === woundDocumentID.toString() })[0] || {};       

        if (ddl.val() === 'Yes') {
            
            woundData.WoundFreeOfInfection = true;
        }
        else {           
            woundData.WoundFreeOfInfection = false;
            if (ddl.val() === "") {
                let woundLabel = $("#" + id.replace('ddlWoundFreeOfInfection', 'lblWound')).text();
                let statusMessage = woundLabel.substring(0, woundLabel.indexOf('-'));
                ddl.attr('statusmessage', statusMessage + ' - ' + skinSubstituteLabel);
                IVRequiredFields.push(ddl);
            }
        }

        SelectedWounds.forEach(function (element, index) {
            if (element.WoundDocumentID == woundDocumentID) {
                SelectedWounds[index].WoundDocumentID = woundDocumentID;
                SelectedWounds[index].WoundFreeOfInfection = woundData.WoundFreeOfInfection;
            }
        })
    }
    
    function FacilityContactFaxValidation(sender, args) {
        args.IsValid = IsValidPhoneNumber(sender, false, IsValidFormPhoneNumber('#<%= tbxFacilityContactFax1.ClientID %>', '#<%= tbxFacilityContactFax2.ClientID %>', '#<%= tbxFacilityContactFax3.ClientID %>'));
    }
</script>

<script type="text/template" id="hdnICD9CodeTemplate-template">  
  <input type="hidden" id="hdnICD9Code{{ index }}" name="hdnICD9Code{{ index }}" value="{{ value }}" />
</script>

<script type="text/template" id="hdnICD9DescriptionTemplate-template">  
  <input type="hidden" id="hdnICD9Description{{ index }}" name="hdnICD9Description{{ index }}" value="{{ value }}" />
</script>

<script type="text/template" id="hdnICD10CodeTemplate-template">  
  <input type="hidden" id="hdnICD10Code{{ index }}" name="hdnICD10Code{{ index }}" value="{{ value }}" />
</script>

<script type="text/template" id="hdnICD10DescriptionTemplate-template">  
  <input type="hidden" id="hdnICD10Description{{ index }}" name="hdnICD10Description{{ index }}" value="{{ value }}" />
</script>
