<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_LowerExtremityDocumentViewer" Codebehind="LowerExtremityDocumentViewer.ascx.cs" %>


    <div id="divAssessmentNotPerformed" runat="server" style="padding-top:10px;">
         <asp:Image ID="imgAssessmentNotPerformed" runat="server" CssClass="imgCheck" ImageUrl="~/images/checkbox_unchecked.gif" />
         <asp:Label ID="lblAssessmentNotPerformed" runat="server" Text="Assessment not performed for documented reasons"></asp:Label>
    </div>
    <WoundExpert:ContentGroup ID="cgEdemaAssessment" runat="server" Title="Edema Assessment"
        Collapsible="false" CollapsedState="Expanded" BodyCSSClass="FullPage cgBodyNoBG">
        <table width="100%">
            <tr>
                <td>
                    <table style="width: 100%">
                        <tr>
                            <td style="width: 350px;">
                                &nbsp;
                            </td>
                            <th style="width: 165px; max-width: 165px;">Left:</th>
                            <th style="width: 165px; max-width: 165px;">Right:</th>
                        </tr>
                        <tr id="trEdema" runat="server">
                            <td>
                                Edema:
                            </td>
                            <td>
                                <asp:Label ID="lblEdemaLeft" runat="server">
                                </asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblEdemaRight" runat="server">
                                </asp:Label></td>
                        </tr>
                        <tr id="trCompressionDeviceInUse" runat="server">
                            <td>
                                Compression Device In Use:
                            </td>
                            <td>
                                <asp:Label ID="lblCompressionDeviceInUseLeft" runat="server">
                                </asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblCompressionDeviceInUseRight" runat="server">
                                </asp:Label></td>
                        </tr>
                        <tr id="trCompressionDeviceUsedCorrectly" runat="server">
                            <td>
                                Device Used Correctly:
                            </td>
                            <td>
                                <asp:Label ID="lblDeviceUsedCorrectlyLeft" runat="server">
                                </asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblDeviceUsedCorrectlyRight" runat="server">
                                </asp:Label></td>
                        </tr>
                        <tr id="trCompressionDeviceUsed" runat="server">
                            <td>
                                Compression Device Used:
                            </td>
                            <td>
                                <asp:Label ID="lblCompressionDeviceUsedLeft" runat="server">
                                </asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblCompressionDeviceUsedRight" runat="server">
                                </asp:Label></td>
                        </tr>
                        <tr id="trCalfPoint" runat="server">
                            <td colspan="3">
                                <div class="scg" style="margin-left: 0;">
                                    <h2>
                                        Calf</h2>
                                    <table style="width: 100%;" class="cgBodyNoBG">
                                        <tr id="trCalfMeasurementHeader" runat="server">
                                            <td colspan="2">&nbsp</td>
                                            <td><b>Left</b></td>
                                            <td><b>Right</b></td>
                                        </tr>     
                                        <tr>
                                            <td id="tdCalfPoint" runat="server">
                                                Point of Measurement:
                                                <asp:Label ID="lblCalfPointOfMeasurementDistance" runat="server"></asp:Label>
                                                <% Response.Write(MeasurementUnit); %>
                                            </td>
                                            <td id="tdCalfReference" runat="server">
                                                From:
                                                <asp:Label ID="lblCalfPointOfMeasurementReference" runat="server"></asp:Label>
                                            </td>
                                            <td id="tdCalfNoReference" runat="server" colspan="2">
                                                &nbsp;
                                            </td>
                                            <td style="width: 160px;">
                                                <asp:Label ID="lblLeftCalfMeasurement" runat="server"></asp:Label>
                                                <% Response.Write(MeasurementUnit); %>
                                            </td>
                                            <td style="width: 150px;">
                                                <asp:Label ID="lblRightCalfMeasurement" runat="server"></asp:Label>
                                                <% Response.Write(MeasurementUnit); %>
                                            </td>
                                        </tr>
                                    </table>
                                </div>
                            </td>
                        </tr>
                        <tr id="trAnklePoint" runat="server">
                            <td colspan="3">
                                <div class="scg" style="margin-left: 0;">
                                    <h2>
                                        Ankle</h2>
                                    <table style="width: 100%;" class="cgBodyNoBG">
                                        <tr id="trAnkleMeasurementHeader" runat="server">
                                            <td colspan="2">&nbsp</td>
                                            <td><b>Left</b></td>
                                            <td><b>Right</b></td>
                                        </tr>     
                                        <tr>
                                            <td id="tdAnklePoint" runat="server">
                                                Point of Measurement:
                                                <asp:Label ID="lblAnklePointOfMeasurementDistance" runat="server"></asp:Label>
                                                <% Response.Write(MeasurementUnit); %>
                                            </td>
                                            <td id="tdAnkleReference" runat="server">
                                                From:
                                                <asp:Label ID="lblAnklePointOfMeasurementReference" runat="server"></asp:Label>
                                            </td>
                                            <td id="tdAnkleNoReference" runat="server" colspan="2">
                                                &nbsp;
                                            </td>
                                            <td style="width: 160px;">
                                                <asp:Label ID="lblLeftAnkleMeasurement" runat="server"></asp:Label>
                                                <% Response.Write(MeasurementUnit); %>
                                            </td>
                                            <td style="width: 150px;">
                                                <asp:Label ID="lblRightAnkleMeasurement" runat="server"></asp:Label>
                                                <% Response.Write(MeasurementUnit); %>
                                            </td>
                                        </tr>
                                    </table>
                                </div>
                            </td>
                        </tr>
                        <tr id="trFootPoint" runat="server">
                            <td colspan="3">
                                <div class="scg" style="margin-left: 0;">
                                    <h2>
                                        Foot</h2>
                                    <table style="width: 100%;" class="cgBodyNoBG">
                                        <tr>
                                            <td id="tdFootPoint" runat="server">
                                                Point of Measurement:
                                                <asp:Label ID="lblFootPointOfMeasurementDistance" runat="server"></asp:Label>
                                                <% Response.Write(MeasurementUnit); %>
                                            </td>
                                            <td id="tdFootReference" runat="server">
                                                From:
                                                <asp:Label ID="lblFootPointOfMeasurementReference" runat="server"></asp:Label>
                                            </td>
                                            <td id="tdFootNoReference" runat="server" colspan="2">
                                                &nbsp;
                                            </td>
                                            <td style="width: 160px;">
                                                <asp:Label ID="lblLeftFootMeasurement" runat="server"></asp:Label>
                                                <% Response.Write(MeasurementUnit); %>
                                            </td>
                                            <td style="width: 150px;">
                                                <asp:Label ID="lblRightFootMeasurement" runat="server"></asp:Label>
                                                <% Response.Write(MeasurementUnit); %>
                                            </td>
                                        </tr>
                                    </table>
                                </div>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
    </WoundExpert:ContentGroup>
    <WoundExpert:ContentGroup ID="cgNeurologicalRiskAssessment" runat="server" Title="Neurological Risk Assessment"
        Collapsible="false" CollapsedState="Expanded" BodyCSSClass="FullPage cgBodyNoBG">
        <table width="100%">
            <tr>
                <td class="FullPage">
                    <table style="width: 100%">
                        <tr>
                            <td>
                                &nbsp;
                            </td>
                            <th style="width: 160px;">Left: </th>
                            <th style="width: 160px;">Right: </th>
                        </tr>
                        <tr id="trSensation" runat="server">
                            <td>
                                Sensation:
                            </td>
                            <td>
                                <asp:Label ID="lblSensationLeft" runat="server">
                                </asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblSensationRight" runat="server">
                                </asp:Label></td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
    </WoundExpert:ContentGroup>
    <WoundExpert:ContentGroup ID="cgVascularAssessment" runat="server" Title="Vascular Assessment"
        Collapsible="false" CollapsedState="Expanded" BodyCSSClass="FullPage cgBodyNoBG">
        <table id="tblLastVascularStudy" width="100%" runat="server">
            <tr style="height:5px;"/>
            <tr>
                <td id="tdLastVascularStudyLabel" runat="server" style="text-align:right;width:30%;">
                    Last Vascular Study:
                </td>
                <td  id="tdLastVascularStudy" runat="server" style="width:20%;">
                    <asp:Label ID="lblLastVascularStudy" runat="server" />
                </td>
                <td id="tdSurgicalCandidateLabel" runat="server" style="text-align:right;width:20%;">
                    Surgical Candidate:
                </td>
                <td id="tdSurgicalCandidate" runat="server" style="width:30%;">
                    <asp:Label ID="lblSurgicalCandidate" runat="server" />
                </td>
            </tr>
            <tr style="height:5px;"/>
        </table>
        <table width="100%">
            <tr>
                <td class="FullPage">
                    <table style="width: 100%">
                        <tr>
                            <td>
                                &nbsp;
                            </td>
                            <th style="width: 160px;">Left: </th>
                            <th style="width: 160px;">Right: </th>
                        </tr>
                        <tr id="trPulses" runat="server">
                            <td>
                                <b>Pulses: </b>
                            </td>
                            <td>
                                &nbsp;</td>
                            <td>
                                &nbsp;</td>
                        </tr>
                        <tr id="trPopliteal" runat="server">
                            <td class="subItem">
                                Popliteal:
                            </td>
                            <td>
                                <asp:Label ID="lblPoplitealLeft" runat="server">
                                </asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblPoplitealRight" runat="server">
                                </asp:Label>
                            </td>
                        </tr>
                        <tr id="trPosteriorTibial" runat="server">
                            <td class="subItem">
                                Posterior Tibial:
                            </td>
                            <td>
                                <asp:Label ID="lblPosteriorTibialLeft" runat="server">
                                </asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblPosteriorTibialRight" runat="server">
                                </asp:Label>
                            </td>
                        </tr>
                        <tr id="trDorsalisPedis" runat="server">
                            <td class="subItem">
                                Dorsalis Pedis:
                            </td>
                            <td>
                                <asp:Label ID="lblDorsalisPedisLeft" runat="server">
                                </asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblDorsalisPedisRight" runat="server">
                                </asp:Label>
                            </td>
                        </tr>
                        <tr id="trBloodPressures" runat="server">
                            <td>
                                <b>Blood Pressures:</b>
                            </td>
                            <td>
                                &nbsp;</td>
                            <td>
                                &nbsp;</td>
                        </tr>
                        <tr id="trBrachialPressure" runat="server">
                            <td class="subItem">
                                Brachial:
                            </td>
                            <td>
                                <asp:Label ID="lblBrachialPressureLeft" runat="server"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblBrachialPressureRight" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr id="trAnklePressure" runat="server">
                            <td class="subItem">
                                Ankle:
                            </td>
                            <td>
                                <asp:Label ID="lblAnklePressureLeft" runat="server"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblAnklePressureRight" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr id="trABI" runat="server">
                            <td class="subItem">
                                ABI:
                            </td>
                            <td>
                                <asp:Label ID="lblABILeft" runat="server"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblABIRight" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr id="trToe" runat="server">
                            <td class="subItem">
                                Toe:
                            </td>
                            <td>
                                <asp:Label ID="lblToePressureLeft" runat="server"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblToePressureRight" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr id="trTBI" runat="server">
                            <td class="subItem">
                                TBI:
                            </td>
                            <td>
                                <asp:Label ID="lblTBILeft" runat="server"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblTBIRight" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr id="trHandheldDoppler" runat="server">
                            <td><b>Handheld Doppler:</b></td>
                            <td>
                                &nbsp;</td>
                            <td>
                                &nbsp;</td>                            
                        </tr>
                        <tr id="trDopplerPosteriorTibial" runat="server">
                            <td class="subItem">Posterior Tibial:</td>
                            <td><asp:Label ID="lblDopplerPosteriorTibialLeft" runat="server"></asp:Label></td>
                            <td><asp:Label ID="lblDopplerPosteriorTibialRight" runat="server"></asp:Label></td>
                        </tr>
                        <tr id="trDopplerDorsalisPedis" runat="server">
                            <td class="subItem">Dorsalis Pedis:</td>
                            <td><asp:Label ID="lblDopplerDorsalisPedisLeft" runat="server"></asp:Label></td>
                            <td><asp:Label ID="lblDopplerDorsalisPedisRight" runat="server"></asp:Label></td>
                        </tr>
                        <tr>
                            <td></td>
                        </tr>
                        <tr id="trExtremityColors" runat="server">
                            <td>
                                <b>Extremity colors, hair growth, and conditions:</b>
                            </td>
                            <td>
                                &nbsp;</td>
                            <td>
                                &nbsp;</td>
                        </tr>
                        <tr id="trExtremityColor" runat="server">
                            <td class="subItem">
                                Extremity Color:
                            </td>
                            <td>
                                <asp:Label ID="lblExtremetyColorLeft" runat="server">
                                </asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblExtremetyColorRight" runat="server">
                                </asp:Label>
                            </td>
                        </tr>
                        <tr id="trHairGrowth" runat="server">
                            <td class="subItem">
                                Hair Growth on Extremity:
                            </td>
                            <td>
                                <asp:Label ID="lblHairGrowthLeft" runat="server">
                                </asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblHairGrowthRight" runat="server">
                                </asp:Label>
                            </td>
                        </tr>
                        <tr id="trTemperatureOfExtremity" runat="server">
                            <td class="subItem">
                                Temperature of Extremity:
                            </td>
                            <td>
                                <asp:Label ID="lblTemperatureOfExtremityLeft" runat="server">
                                </asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblTemperatureOfExtremityRight" runat="server">
                                </asp:Label>
                            </td>
                        </tr>
                        <tr id="trCapillaryRefill" runat="server">
                            <td class="subItem">
                                Capillary Refill:
                            </td>
                            <td>
                                <asp:Label ID="lblCapillaryRefillLeft" runat="server">
                                </asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblCapillaryRefillRight" runat="server">
                                </asp:Label>
                            </td>
                        </tr>
                        <tr id="trErythema" runat="server">
                            <td class="subItem">
                                Erythema:
                            </td>
                            <td>
                                <asp:Label ID="lblErythemaLeft" runat="server">
                                </asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblErythemaRight" runat="server">
                                </asp:Label>
                            </td>
                        </tr>
                        <tr id="trDependentRubor" runat="server">
                            <td class="subItem">
                                Dependent Rubor:
                            </td>
                            <td>
                                <asp:Label ID="lblDependentRuborLeft" runat="server">
                                </asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblDependentRuborRight" runat="server">
                                </asp:Label>
                            </td>
                        </tr>
                        <tr id="trHyperpigmentation" runat="server">
                            <td class="subItem">
                                Hyperpigmentation:
                            </td>
                            <td>
                                <asp:Label ID="lblHyperpigmentationLeft" runat="server">
                                </asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblHyperpigmentationRight" runat="server">
                                </asp:Label>
                            </td>
                        </tr>
                        <tr id="trLipodermatosclerosis" runat="server">
                            <td class="subItem">
                                Lipodermatosclerosis:
                            </td>
                            <td>
                                <asp:Label ID="lblLipodermatosclerosisLeft" runat="server">
                                </asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblLipodermatosclerosisRight" runat="server">
                                </asp:Label>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
    </WoundExpert:ContentGroup>
    <WoundExpert:ContentGroup ID="cgOffLoading" runat="server" Title="Off-Loading" Collapsible="false"
        CollapsedState="Expanded" BodyCSSClass="FullPage cgBodyNoBG">
        <table width="100%">
            <tr>
                <td class="FullPage">
                    <table style="width: 100%">
                        <tr>
                            <td>
                                &nbsp;
                            </td>
                            <th style="width: 160px;">Left: </th>
                            <th style="width: 160px;">Right: </th>
                        </tr>
                        <tr id="trOffLoadingDeviceInUse" runat="server">
                            <td>
                                Off-Loading Device in Use:
                            </td>
                            <td>
                                <asp:Label ID="lblOffLoadingDeviceInUseLeft" runat="server">
                                </asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblOffLoadingDeviceInUseRight" runat="server">
                                </asp:Label></td>
                        </tr>
                        <tr id="trOffloadingDeviceUsedCorrectly" runat="server">
                            <td>
                                Device Used Correctly:
                            </td>
                            <td>
                                <asp:Label ID="lblOffLoadingDeviceUsedCorrectlyLeft" runat="server">
                                </asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblOffLoadingDeviceUsedCorrectlyRight" runat="server">
                                </asp:Label></td>
                        </tr>
                        <tr id="trOffloadingDeviceUsed" runat="server">
                            <td>
                                Off-Loading Device Used:
                            </td>
                            <td>
                                <asp:Label ID="lblOffLoadingDeviceUsedLeft" runat="server">
                                </asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblOffLoadingDeviceUsedRight" runat="server">
                                </asp:Label></td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
    </WoundExpert:ContentGroup>
