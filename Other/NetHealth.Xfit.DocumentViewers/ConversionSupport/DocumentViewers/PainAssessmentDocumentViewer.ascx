<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_PainAssessmentDocumentViewer" Codebehind="PainAssessmentDocumentViewer.ascx.cs" %>
<%@ Register Src="~/UserControls/MedicationsViewer.ascx" TagName="Medications" TagPrefix="WoundExpert" %>
<%@ Register TagPrefix="WoundExpert" TagName="CustomQuestionsViewer" Src="~/DocumentLibrary/CustomQuestionsViewer.ascx" %>
<%@ Register Src="~/DocumentLibrary/NotesViewer.ascx" TagPrefix="WoundExpert" TagName="NotesViewer" %>

<div id="divPainAssessment" runat="server">
    <table id="tblEligibile" runat="server">
        <tr>
            <td>
                Patient is not eligible for Pain Assessment&nbsp;&nbsp;<asp:Label runat="server" ID="lblNotEligible" />
                &nbsp;&nbsp;<asp:Label runat="server" ID="lblNotEligibleOther" />
            </td>
        </tr>
    </table>
    <br />
    <table>
        <tr>
            <td>
                <table id="tblImgLocations" runat="server">
                    <tr>
                        <td>
                            <img runat="server" src="" id="imgSiteLocations" alt="pain locations" />
                        </td>
                    </tr>
                </table>
            </td>
            <td style="vertical-align:top;">
                <table>
                    <tr id="trPatientPain" runat="server">
                        <td>
                            Patient has Pain?&nbsp;&nbsp;
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblPatientHasPain" />
                        </td>
                    </tr>
                    <tr>
                        <td><br /></td>
                    </tr>
                    <asp:Repeater runat="server" ID="rptLocationNames" OnItemDataBound="rptLocationNames_OnItemDataBound">
                            <ItemTemplate>
                                <tr>
                                    <td>
                                        <asp:Label runat="server" ID="lblLocationNumber" />
                                    </td>
                                    <td>
                                        <asp:Label runat="server" ID="lblLocationName" />
                                    </td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                </table>
            </td>
        </tr>
    </table>
    <asp:Repeater runat="server" ID="rptPainLocations" OnItemDataBound="rptPainLocations_OnItemDataBound">
        <HeaderTemplate>
        </HeaderTemplate>
        <ItemTemplate>
            <div runat="server" id="divPainLocationItem">
                <h3 runat="server" id="hdrLocationText"></h3>
                <h4 runat="server" id="hdrPainLevel">Pain Level</h4>
                <table style="width: 100%;">
                    <tr>
                        <td class="TwoCells" style="vertical-align: top;">
                            <table id="tblPainMeasurement" runat="server" style="width: 100%;">
                                <tr runat="server" id="trPainMeasured">
                                    <td>How was pain measured?</td>
                                    <td>
                                        <asp:Label runat="server" ID="lblPainMeasuredText" />
                                    </td>
                                </tr>
                                <tr runat="server" id="trDurationOfPain">
                                    <td>Duration of Pain</td>
                                    <td>
                                        <asp:Label runat="server" ID="lblDurationOfPainText" />
                                    </td>
                                </tr>
                                <tr runat="server" id="trPainLevelatRest">
                                    <td>At Rest</td>
                                    <td>
                                        <asp:Label runat="server" ID="lblPainLevelatRestText" />
                                    </td>
                                </tr>
                                <tr runat="server" id="trPainLevelWithActivity">
                                    <td>With Activity</td>
                                    <td>
                                        <asp:Label runat="server" ID="lblPainLevelWithActivityText" />
                                    </td>
                                </tr>
                                <tr runat="server" id="trWorstPainLevel">
                                    <td>Worst Pain Level</td>
                                    <td>
                                        <asp:Label runat="server" ID="lblWorstPainLevelText" />
                                    </td>
                                </tr>
                                <tr runat="server" id="trLeastPainLevel">
                                    <td>Least Pain Level</td>
                                    <td>
                                        <asp:Label runat="server" ID="lblLeastPainLevelText" />
                                    </td>
                                </tr>
                            </table>
                        </td>
                        <td class="vd" id="tdPainMeasurementDivider" runat="server" style="width: 10px;">&nbsp;
                        </td>
                        <td class="TwoCells" style="vertical-align: top;">
                            <div runat="server" id="divCharacterOfPain">
                                <div>
                                    Character of Pain
                                </div>
                                <div>
                                    <asp:Label runat="server" ID="lblCharacterOfPain"></asp:Label>
                                </div>
                            </div>
                        </td>
                    </tr>
                </table>

                <h4 runat="server" id="hdrExacerbatingFactors">Exacerbating Factors</h4>
                <table id="tblExacerbatingFactors" runat="server" style="width: 100%;">
                    <tr>
                        <td class="TwoCells" style="vertical-align: top;">
                            <asp:DataList runat="server" ID="dlExacerbatingFactorsLeft" OnItemDataBound="dlExacerbatingFactors_OnItemDataBound">
                                <HeaderTemplate>
                                    <table>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <tr id="trFactor" runat="server">
                                        <td style="width: 160px;">
                                            <asp:Label runat="server" ID="lblFactorText"></asp:Label>
                                        </td>
                                        <td style="width: 160px;">
                                            <asp:Label runat="server" ID="lblFactorYesNo"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr id="trFactorAdditionalValue" runat="server">
                                        <td style="padding-left: 5px; width: 160px;">
                                            <asp:Label runat="server" ID="lblAdditionalValue"></asp:Label>
                                        </td>
                                        <td style="padding-left: 5px; width: 160px;">
                                            <asp:Label runat="server" ID="lblAdditionalValueText"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr id="trFactorComments" runat="server">
                                        <td style="padding-left: 5px; width: 160px;">Comments
                                        </td>
                                        <td style="padding-left: 5px; width: 160px;">
                                            <asp:Label runat="server" ID="lblFactorCommentsText"></asp:Label>
                                        </td>
                                    </tr>
                                </ItemTemplate>
                                <FooterTemplate>
                                    </table>
                                </FooterTemplate>
                            </asp:DataList>
                        </td>
                        <td class="vd" id="tdExacerbatingFactorsDivider" runat="server" style="width: 10px;">&nbsp;
                        </td>
                        <td class="TwoCells" style="vertical-align: top;">
                            <asp:DataList runat="server" ID="dlExacerbatingFactorsRight" OnItemDataBound="dlExacerbatingFactors_OnItemDataBound">
                                <HeaderTemplate>
                                    <table>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <tr id="trFactor" runat="server">
                                        <td style="width: 160px;">
                                            <asp:Label runat="server" ID="lblFactorText"></asp:Label>
                                        </td>
                                        <td style="width: 160px;">
                                            <asp:Label runat="server" ID="lblFactorYesNo"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr id="trFactorAdditionalValue" runat="server">
                                        <td style="padding-left: 5px; width: 160px;">
                                            <asp:Label runat="server" ID="lblAdditionalValue"></asp:Label>
                                        </td>
                                        <td style="padding-left: 5px; width: 160px;">
                                            <asp:Label runat="server" ID="lblAdditionalValueText"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr id="trFactorComments" runat="server">
                                        <td style="padding-left: 5px; width: 160px;">Comments
                                        </td>
                                        <td style="padding-left: 5px; width: 160px;">
                                            <asp:Label runat="server" ID="lblFactorCommentsText"></asp:Label>
                                        </td>
                                    </tr>
                                </ItemTemplate>
                                <FooterTemplate>
                                    </table>
                                </FooterTemplate>
                            </asp:DataList>
                        </td>
                    </tr>
                </table>

                <div runat="server" id="divExacerbatingFactorComments">
                    <span class="bold">Exacerbating Factor Comments</span><br />
                    <asp:Label runat="server" ID="lblExacerbatingFactorComments" />
                </div>

                <h4 runat="server" id="hdrRelievingFactors">Relieving Factors</h4>
                <table id="tblRelievingFactors" runat="server" style="width: 100%;">
                    <tr>
                        <td class="TwoCells" style="vertical-align: top;">
                            <asp:DataList runat="server" ID="dlRelievingFactorsLeft" OnItemDataBound="dlRelievingFactors_OnItemDataBound">
                                <HeaderTemplate>
                                    <table>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <tr id="trFactor" runat="server">
                                        <td style="width: 160px;">
                                            <asp:Label runat="server" ID="lblFactorText"></asp:Label>
                                        </td>
                                        <td style="width: 160px;">
                                            <asp:Label runat="server" ID="lblFactorYesNo"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr id="trFactorComments" runat="server">
                                        <td style="padding-left: 5px; width: 160px;">Comments
                                        </td>
                                        <td style="padding-left: 5px; width: 160px;">
                                            <asp:Label runat="server" ID="lblFactorCommentsText"></asp:Label>
                                        </td>
                                    </tr>
                                </ItemTemplate>
                                <FooterTemplate>
                                    </table>
                                </FooterTemplate>
                            </asp:DataList>
                        </td>
                        <td class="vd" id="tdRelievingFactorsDivider" runat="server" style="width: 10px;">&nbsp;
                        </td>
                        <td class="TwoCells" style="vertical-align: top;">
                            <asp:DataList runat="server" ID="dlRelievingFactorsRight" OnItemDataBound="dlRelievingFactors_OnItemDataBound">
                                <HeaderTemplate>
                                    <table>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <tr id="trFactor" runat="server">
                                        <td style="width: 160px;">
                                            <asp:Label runat="server" ID="lblFactorText"></asp:Label>
                                        </td>
                                        <td style="width: 160px;">
                                            <asp:Label runat="server" ID="lblFactorYesNo"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr id="trFactorComments" runat="server">
                                        <td style="padding-left: 5px; width: 160px;">Comments
                                        </td>
                                        <td style="padding-left: 5px; width: 160px;">
                                            <asp:Label runat="server" ID="lblFactorCommentsText"></asp:Label>
                                        </td>
                                    </tr>
                                </ItemTemplate>
                                <FooterTemplate>
                                    </table>
                                </FooterTemplate>
                            </asp:DataList>
                        </td>
                    </tr>
                </table>
            

                <table runat="server" id="tblPainManagementAdequate">
                    <tr>
                        <td>Is current pain management adequate?
                        </td>
                        <td>
                            <asp:Label runat="server" ID="lblPainManagementAdequate"></asp:Label>
                        </td>
                    </tr>
                </table>
                <div runat="server" id="divRelievingFactorComments">
                    <span class="bold">Relieving Factor Comments</span><br />
                    <asp:Label runat="server" ID="lblRelievingFactorComments" />
                </div>
                <br />
                <hr />
            </div>
        </ItemTemplate>
        <FooterTemplate>
            <br/>
        </FooterTemplate>
    </asp:Repeater>

    <div id="divCustomQuestionsKO">
            <WoundExpert:CustomQuestionsViewer runat="server" ID="customQuestionsViewerKO" />
    </div>
    <WoundExpert:NotesViewer runat="server" ID="NotesViewer" />
</div>

<div id="divLegacyPainAssessment" runat="server" visible="false">
    <div id="divNoPain" runat="server">
        Patient has no pain management issues.
    </div>
    <div id="divPainEligible">
        <table width="100%">
            <tr>
                <td class="TwoCells">
                    <div id="divPainEligibleContent" runat="server" class="cg">
                        <h2>Pain Assessment Eligibility
                        </h2>
                        <div>
                            <asp:Label ID="lblPainAssessment" runat="server"></asp:Label>
                        </div>
                    </div>
                </td>
            </tr>
        </table>
    </div>
    <div id="divPainDetails" runat="server">
        <table width="100%">
            <tr>
                <td class="TwoCells">
                    <div id="divPainLocation" runat="server" class="cg">
                        <h2>Location of Pain
                        </h2>
                        <div class="cgBodyNoBG">
                            <div style="font-family: Sans-Serif; font-size: medium; margin: 5px 0px 5px 0px;">Site Locations</div>
                            <img runat="server" src="" id="imgPainLocations" alt="pain locations" />
                        </div>
                    </div>
                    <div id="divSiteLocationText" runat="server">
                    </div>
                </td>
                <td>&nbsp;</td>
                <td class="TwoCells">
                    <div id="divSeverityAndTemporal" runat="server" class="cg">
                        <h2>Severity and Temporal Description of Pain
                        </h2>
                        <div class="cgBodyNoBG">
                            <table style="width: 100%;" class="vtAllTD">
                                <tr>
                                    <td class="RightColumn">
                                        <table width="100%">
                                            <tr id="trHasPain" runat="server">
                                                <td>Patient Has Pain?
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblHasPain" runat="server">
                                                    </asp:Label>
                                                </td>
                                            </tr>
                                            <tr id="trDurationHeader" runat="server">
                                                <td colspan="2">
                                                    <br />
                                                    <b>Duration of the Pain.</b>
                                                </td>
                                            </tr>
                                            <tr id="trConstantIntermittent" runat="server">
                                                <td>Constant / Intermittent?
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblConstantIntermittent" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr id="trDuration1" runat="server">
                                                <td colspan="2">
                                                    <br />
                                                    <b>How Long Does it Last?</b>
                                                </td>
                                            </tr>
                                            <tr id="trDuration2" runat="server">
                                                <td id="tdDurationHours" runat="server">Hours:
                                                    <asp:Label ID="lblPainLengthHours" runat="server"></asp:Label>
                                                </td>
                                                <td id="tdDurationMinutes" runat="server">Minutes:
                                                    <asp:Label ID="lblPainLengthMinutes" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr id="trRateThePainHeader" runat="server">
                                                <td colspan="2">
                                                    <br />
                                                    <b>Rate the pain.</b>
                                                </td>
                                            </tr>
                                            <tr id="trCurrentPain" runat="server">
                                                <td>Current Pain Level:
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblCurrentPainLevel" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr id="trWorstPain" runat="server">
                                                <td>Worst Pain Level:
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblWorstPainLevel" runat="server">
                                                    </asp:Label>
                                                </td>
                                            </tr>
                                            <tr id="trLeastPain" runat="server">
                                                <td>Least Pain Level:
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblLeastPainLevel" runat="server" />
                                                </td>
                                            </tr>
                                            <tr id="trTolerablePain" runat="server">
                                                <td>Tolerable Pain Level:
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblTolerablePainLevel" runat="server">
                                                    </asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>
                        </div>
                    </div>
                </td>
            </tr>
        </table>
        <div id="divCharacterOfPain" runat="server" class="cg">
            <h2>Character of Pain
            </h2>
            <div id="divPainDescription" runat="server" class="FullPage cgBodyNoBG">
                <table width="100%">
                    <tr>
                        <td>
                            <b>Describe the Pain: &nbsp;</b>
                            <asp:Label ID="lblPainDescription" runat="server" />
                        </td>
                    </tr>
                </table>
            </div>
            <div class="cg" id="divCarePlanningAssistance" runat="server">
                <h2>Care Planning Assistance</h2>
                <table style="width: 100%" class="cgBodyNoBG vtAllTD">
                    <tr>
                        <td class="TwoCells">
                            <table>
                                <tr id="trClaudication" runat="server">
                                    <td>Pain in the legs after walking a short time (claudication):
                                    </td>
                                    <td>
                                        <asp:Label ID="lblClaudication" runat="server">
                                        </asp:Label>
                                    </td>
                                </tr>
                                <tr id="trDependantPain" runat="server">
                                    <td>Pain when legs are hanging down (dependant pain):
                                    </td>
                                    <td>
                                        <asp:Label ID="lblDependantPain" runat="server">
                                        </asp:Label>
                                    </td>
                                </tr>
                                <tr id="trLegElevationPain" runat="server">
                                    <td>Pain when legs are elevated:
                                    </td>
                                    <td>
                                        <asp:Label ID="lblPainWhenElevated" runat="server"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                        <td class="vd">&nbsp;</td>
                        <td class="TwoCells">
                            <table>
                                <tr id="trPainDuringNight" runat="server">
                                    <td>Pain during the night when you are in bed sleeping:
                                    </td>
                                    <td>
                                        <asp:Label ID="lblPainDuringSleep" runat="server">
                                        </asp:Label>
                                    </td>
                                </tr>
                                <tr id="trPainWakeUp" runat="server">
                                    <td>Does the pain wake you up during the night:
                                    </td>
                                    <td>
                                        <asp:Label ID="lblWakeupPain" runat="server">
                                        </asp:Label>
                                    </td>
                                </tr>
                                <tr id="trPainDressingChangesOnly" runat="server">
                                    <td>Pain with dressing changes only:
                                    </td>
                                    <td>
                                        <asp:Label ID="lblDressingChange" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr id="trPainWithMovement" runat="server">
                                    <td>Pain with movement:
                                    </td>
                                    <td>
                                        <asp:Label ID="lblMovementPain" runat="server">
                                        </asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </div>
        </div>
        <div class="cg" id="divPainManagementAndMedication" runat="server">
            <h2>Pain Management and Medication
            </h2>
            <div class="FullPage cgBodyNoBG">
                <table style="width: 100%;" class="vtAllTD">
                    <tr>
                        <td colspan="3" style="border-bottom: 1px solid #000;" class="cgH2Mimick">Current Pain Management:
                        </td>
                    </tr>
                    <tr>
                        <td class="TwoCells">
                            <table style="width: 100%;">
                                <tr id="trMedication" runat="server">
                                    <td>Medication:
                                    </td>
                                    <td>
                                        <asp:Label ID="rbMedication" runat="server">
                                        </asp:Label>
                                    </td>
                                </tr>
                                <tr id="trRest" runat="server">
                                    <td>Rest:
                                    </td>
                                    <td>
                                        <asp:Label ID="rbRest" runat="server">
                                        </asp:Label>
                                    </td>
                                </tr>
                                <tr id="trActivity" runat="server">
                                    <td>Activity:
                                    </td>
                                    <td>
                                        <asp:Label ID="rbActivity" runat="server">
                                        </asp:Label>
                                    </td>
                                </tr>
                                <tr id="trHeatApplication" runat="server">
                                    <td>Heat Application:
                                    </td>
                                    <td>
                                        <asp:Label ID="rbHeatApplication" runat="server">
                                        </asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                        <td class="vd">&nbsp;</td>
                        <td class="TwoCells">
                            <table style="width: 100%;">
                                <tr id="trColdApplication" runat="server">
                                    <td>Cold Application:
                                    </td>
                                    <td>
                                        <asp:Label ID="rbColdApplication" runat="server">
                                        </asp:Label>
                                    </td>
                                </tr>
                                <tr id="trMassage" runat="server">
                                    <td>Massage:
                                    </td>
                                    <td>
                                        <asp:Label ID="rbMassage" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr id="trTENS" runat="server">
                                    <td>T.E.N.S.:
                                    </td>
                                    <td>
                                        <asp:Label ID="rbTENS" runat="server">
                                        </asp:Label>
                                    </td>
                                </tr>
                                <tr id="trOther" runat="Server">
                                    <td>Other:
                                    </td>
                                    <td>
                                        <asp:Label ID="lblOther" runat="Server"></asp:Label>&nbsp;
                                    </td>
                                </tr>
                                <tr id="trCurrentPainManagementAdequate" runat="server">
                                    <td>Is the Current Pain Management Adequate:
                                    </td>
                                    <td>
                                        <asp:Label ID="lblAdequateManagement" runat="server" />
                                    </td>
                                </tr>
                                <tr id="trModifyPainPlan" runat="server">
                                    <td>Modify pain management plan as noted:</td>
                                    <td>
                                        <asp:Label ID="lblModifyPainManagement" runat="server"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
                <div id="divMeds" runat="server">
                    <WoundExpert:ContentGroup ID="cgOldMedications" runat="server" Title="Medications From Old System"
                        Visible="False">
                        <asp:Label ID="lblOldMedications" runat="server"></asp:Label>
                    </WoundExpert:ContentGroup>
                    <WoundExpert:ContentGroup ID="cgMedications" runat="server" Title="Patient Medications" BodyCSSClass="cgBodyNoBGNoPad">
                    </WoundExpert:ContentGroup>
                </div>
            </div>
        </div>
        <div class="cg" id="divFunctionalCap" runat="server">
            <h2>Daily Activities Impact
            </h2>
            <div class="FullPage cgBodyNoBG">
                <table width="100%">
                    <tr>
                        <td class="TwoCells">
                            <table style="width: 100%;">
                                <tr id="trSleepAdequate" runat="server">
                                    <td>Sleep:
                                    </td>
                                    <td>
                                        <asp:Label ID="lblSleepAdequate" runat="server" />
                                    </td>
                                </tr>
                                <tr id="trAppetiteAdequate" runat="server">
                                    <td>Appetite:
                                    </td>
                                    <td>
                                        <asp:Label ID="lblAppetiteAdequate" runat="server" />
                                    </td>
                                </tr>
                                <tr id="trBladderContinence" runat="server">
                                    <td>Bladder Continence:
                                    </td>
                                    <td>
                                        <asp:Label ID="lblBladderContinence" runat="server" />
                                    </td>
                                </tr>
                                <tr id="trBowelContinence" runat="Server">
                                    <td>Bowel Continence:
                                    </td>
                                    <td>
                                        <asp:Label ID="lblBowelContinence" runat="server" />
                                    </td>
                                </tr>
                                <tr id="trToileting" runat="server">
                                    <td>Toileting:
                                    </td>
                                    <td>
                                        <asp:Label ID="lblToileting" runat="server" />
                                    </td>
                                </tr>
                                <tr id="trDressing" runat="server">
                                    <td>Dressing:
                                    </td>
                                    <td>
                                        <asp:Label ID="lblDressingDependence" runat="server" />
                                    </td>
                                </tr>
                            </table>
                        </td>
                        <td class="vd">&nbsp;</td>
                        <td class="TwoCells">
                            <table style="width: 100%;">
                                <tr id="trBathing" runat="server">
                                    <td>Bathing:
                                    </td>
                                    <td>
                                        <asp:Label ID="lblBathing" runat="server" />
                                    </td>
                                </tr>
                                <tr id="trRelationships" runat="server">
                                    <td>Relationship With Others:
                                    </td>
                                    <td>
                                        <asp:Label ID="lblRelationshipWithOthers" runat="server" />
                                    </td>
                                </tr>
                                <tr id="trEmotions" runat="server">
                                    <td>Emotions:
                                    </td>
                                    <td>
                                        <asp:Label ID="lblEmotions" runat="server" />
                                    </td>
                                </tr>
                                <tr id="trWorkCapacity" runat="server">
                                    <td>Work:
                                    </td>
                                    <td>
                                        <asp:Label ID="lblWork" runat="server" />
                                    </td>
                                </tr>
                                <tr id="trDrive" runat="server">
                                    <td>Drive:
                                    </td>
                                    <td>
                                        <asp:Label ID="lblDrive" runat="server" />
                                    </td>
                                </tr>
                                <tr id="trHobbies" runat="server">
                                    <td>Hobbies:
                                    </td>
                                    <td>
                                        <asp:Label ID="lblHobbies" runat="server" />
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </div>
        </div>
        <div class="cg" id="divGoals" runat="server">
            <h2>Goals for Pain Management
            </h2>
            <div class="FullPage cgBodyNoBG">
                <asp:Label ID="lblGoals" runat="server"></asp:Label>
            </div>
        </div>
        <div id="divCustomQuestions">
            <WoundExpert:CustomQuestionsViewer runat="server" ID="customQuestionsViewer" />
        </div>
        <div class="cg" id="divNotes" runat="Server">
            <h2>Notes
            </h2>
            <div class="FullPage cgBodyNoBG">
                <asp:Label ID="lblNotes" runat="server"></asp:Label>
            </div>
        </div>
    </div>

</div>
