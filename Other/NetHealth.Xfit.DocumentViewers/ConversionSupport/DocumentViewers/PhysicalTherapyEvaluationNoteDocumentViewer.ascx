<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_PhysicalTherapyEvaluationNoteDocumentViewer" Codebehind="PhysicalTherapyEvaluationNoteDocumentViewer.ascx.cs" %>
<WoundExpert:ContentGroup ID="cgItems" runat="server">
    <table id="tblMain" runat="server" class="WholePage">
        <tr id="trEvaluationType" runat="server">
            <td width="190px">
                <b>Evaluation Type</b>:
            </td>
            <td align="left">
                <asp:Label ID="lblEvaluationType" runat="server" />
            </td>
        </tr>
        <tr  id="trLivingArrangement" runat="server">
            <td style="padding-top: 10px;">
                <b>Living Arrangement</b>:
            </td>
            <td style="padding-top: 10px;">
                <asp:Label ID="lblLivingArrangement" runat="server" />
            </td>
        </tr>
        <tr id="trLivingArrangementNote" runat="server">
            <td valign="top">
                Living Arrangement Notes:
            </td>
            <td align="left">
                <asp:Label ID="lblLivingArrangementNote" runat="server"></asp:Label>
            </td>
        </tr>       
        <tr id="trHomeStructureElements" runat="server" valign="top">
            <td style="padding-top: 10px;">
                <b>Home Structure Elements</b>:
            </td>
            <td style="padding-top: 10px;">
                <asp:Label ID="lblHomeStructureElements" runat="server" />
            </td>
        </tr>
        <tr id="trHomeStructureElementsNote" runat="server">
            <td valign="top">
                Home Structure Elements Notes:
            </td>
            <td align="left">
                <asp:Label ID="lblHomeStructureElementsNote" runat="server"></asp:Label>
            </td>
        </tr>                    
        <tr id="trIndependenceLevel" runat="server" valign="top">
            <td style="padding-top: 10px;">
                <b>Level of Independence</b>:
            </td>
            <td style="padding-top: 10px;">
                <asp:Label ID="lblIndependenceLevel" runat="server" />
            </td>
        </tr>
        <tr id="trIndependenceLevelNote" runat="server">
          <td valign="top">
              Level of Independence Notes:
          </td>
          <td align="left">
              <asp:Label ID="lblINdependenceLevelNote" runat="server"></asp:Label>
          </td>
        </tr>
        <tr id="trSleepingArrangement" runat="server">
            <td style="padding-top: 10px;">
                <b>Sleeping Arrangement</b>:
            </td>
            <td style="padding-top: 10px;">
                <asp:Label ID="lblSleepingArrangement" runat="server" />
            </td>
        </tr>
        <tr id="trSleepingArrangementNote" runat="server">
            <td valign="top">
                Sleeping Arrangement Notes:
            </td>
            <td align="left">
                <asp:Label ID="lblSleepingArrangementNote" runat="server"></asp:Label>
            </td>
        </tr>
        <tr id="trUpperRightExtremity" runat="server">
            <td colspan="2" style="padding-top: 10px;">
                <table width="100%" cellpadding="0" cellspacing="0">
                    <tr>
                        <td colspan="2" align="left">
                            <b>Upper Right Extremity</b>
                        </td>
                    </tr>
                    <tr id="trUpperRightExtremityStrength" runat="server">
                        <td width="194px">
                            Strength:
                        </td>
                        <td align="left">
                            <asp:Label ID="lblUpperRightExtremityStrength" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trUpperRightExtremityROM" runat="server">
                        <td width="194px">
                            ROM:
                        </td>
                        <td align="left">
                            <asp:Label ID="lblUpperRightExtremityROM" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trUpperRightExtremityNote" runat="server">
                        <td width="194px" valign="top">
                            Notes:
                        </td>
                        <td align="left">
                            <asp:Label ID="lblUpperRightExtremityNote" runat="server"></asp:Label>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr id="trLowerRightExtremity" runat="server">
            <td colspan="2" style="padding-top: 10px;">
                <table width="100%" cellpadding="0" cellspacing="0">
                    <tr>
                        <td colspan="2" align="left">
                            <b>Lower Right Extremity</b>
                        </td>
                    </tr>
                    <tr id="trLowerRightExtremityStrength" runat="server">
                        <td width="194px">
                            Strength:
                        </td>
                        <td align="left">
                            <asp:Label ID="lblLowerRightExtremityStrength" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trLowerRightExtremityROM" runat="server">
                        <td width="194px">
                            ROM:
                        </td>
                        <td align="left">
                            <asp:Label ID="lblLowerRightExtremityROM" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trLowerRightExtremityNote" runat="server">
                        <td width="194px" valign="top">
                            Notes:
                        </td>
                        <td align="left">
                            <asp:Label ID="lblLowerRightExtremityNote" runat="server"></asp:Label>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr id="trUpperLeftExtremity" runat="server">
            <td colspan="2" style="padding-top: 10px;">
                <table width="100%" cellpadding="0" cellspacing="0">
                    <tr>
                        <td colspan="2" align="left">
                            <b>Upper Left Extremity</b>
                        </td>
                    </tr>
                    <tr id="trUpperLeftExtremityStrength" runat="server">
                        <td width="194px">
                            Strength:
                        </td>
                        <td align="left">
                            <asp:Label ID="lblUpperLeftExtremityStrength" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trUpperLeftExtremityROM" runat="server">
                        <td width="194px">
                            ROM:
                        </td>
                        <td align="left">
                            <asp:Label ID="lblUpperLeftExtremityROM" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trUpperLeftExtremityNote" runat="server">
                        <td width="194px" valign="top">
                            Notes:
                        </td>
                        <td align="left">
                            <asp:Label ID="lblUpperLeftExtremityNote" runat="server"></asp:Label>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr id="trLowerLeftExtremity" runat="server">
            <td colspan="2" style="padding-top: 10px;">
                <table width="100%" cellpadding="0" cellspacing="0">
                    <tr>
                        <td colspan="2" align="left">
                            <b>Lower Left Extremity</b>
                        </td>
                    </tr>
                    <tr id="trLowerLeftExtremityStrength" runat="server">
                        <td width="194px">
                            Strength:
                        </td>
                        <td align="left">
                            <asp:Label ID="lblLowerLeftExtremityStrength" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trLowerLeftExtremityROM" runat="server">
                        <td width="194px" valign="top">
                            ROM:
                        </td>
                        <td align="left">
                            <asp:Label ID="lblLowerLeftExtremityROM" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trLowerLeftExtremityNote" runat="server">
                        <td width="194px">
                            Notes:
                        </td>
                        <td align="left">
                            <asp:Label ID="lblLowerLeftExtremityNote" runat="server"></asp:Label>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr id="trPosture" runat="server">
            <td style="padding-top: 10px;">
                <b>Posture</b>:
            </td>
            <td style="padding-top: 10px;">
                <asp:Label ID="lblPosture" runat="server"></asp:Label>
            </td>
        </tr>
        <tr id="trPostureNote" runat="server">
            <td valign="top">
                Posture Notes:
            </td>
            <td align="left">
                <asp:Label ID="lblPostureNote" runat="server"></asp:Label>
            </td>
        </tr>
        <tr id="trTransfers" runat="server">
            <td style="padding-top: 10px;" colspan="2">
                <table width="100%" cellpadding="0" cellspacing="0">
                <tr>
                    <td colspan="2">
                        <b>Transfers</b>
                    </td>
                </tr>
                    <tr id="trTransferSupineToSit" runat="server">
                        <td width="194px">
                            Supine to Sit:
                        </td>
                        <td align="left">
                            <asp:Label ID="lblTransferSupineToSit" runat="server" />
                        </td>
                    </tr>
                    <tr  id="trTransferSitToStand" runat="server">
                        <td width="194px">
                            Sit to Stand:
                        </td>
                        <td align="left">
                            <asp:Label ID="lblTransferSitToStand" runat="server" />
                        </td>
                    </tr>
                      <tr  id="trTransferSitToSupine" runat="server">
                        <td width="194px">
                            Sit to Supine:
                        </td>
                        <td align="left">
                            <asp:Label ID="lblTransferSitToSupine" runat="server" />
                        </td>
                    </tr>
                    <tr id="trTransferNote" runat="server">
                        <td width="194px" valign="top">
                            Transfer Notes:
                        </td>
                        <td align="left">
                            <asp:Label ID="lblTransferNote" runat="server"></asp:Label>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>      
        <tr id="trBalance" runat="server">
            <td style="padding-top: 10px;" colspan="2">
                <table width="100%" cellpadding="0" cellspacing="0">
                    <tr>
                        <td colspan="2">
                            <b>Balance</b>
                        </td>
                    </tr>
                    <tr  id="trSittingBalance" runat="server">
                        <td width="194px">
                            Sitting Balance:
                        </td>
                        <td align="left">
                            <asp:Label ID="lblSittingBalance" runat="server" />
                        </td>
                    </tr>
                    <tr id="trSittingBalanceNote" runat="server">
                        <td width="194px" valign="top">
                            Sitting Balance Notes:
                        </td>
                        <td align="left">
                            <asp:Label ID="lblSittingBalanceNote" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr  id="trStandingBalance" runat="server">
                        <td width="194px">
                            Standing Balance:
                        </td>
                        <td align="left">
                            <asp:Label ID="lblStandingBalance" runat="server" />
                        </td>
                    </tr>
                    <tr id="trStandingBalanceNote" runat="server">
                        <td width="194px" valign="top">
                            Standing Balance Notes:
                        </td>
                        <td align="left">
                            <asp:Label ID="lblStandingBalanceNote" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr  id="trAmbulatoryBalance" runat="server">
                        <td width="194px">
                            Ambulatory Balance:
                        </td>
                        <td align="left">
                            <asp:Label ID="lblAmbulatoryBalance" runat="server" />
                        </td>
                    </tr>
                    <tr id="trAmbulatoryBalanceNote" runat="server">
                        <td width="194px" valign="top">
                            Ambulatory Balance Notes:
                        </td>
                        <td align="left">
                            <asp:Label ID="lblAmbulatoryBalanceNote" runat="server"></asp:Label>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr id="trWeightBearing" runat="server">
            <td style="padding-top: 10px;">
                <b>Weight Bearing</b>:
            </td>
            <td style="padding-top: 10px;">
                <asp:Label ID="lblWeightBearing" runat="server"></asp:Label>
            </td>
        </tr>
        <tr id="trWeightBearingNote" runat="server">
            <td valign="top">
                Weight Bearing Notes:
            </td>
            <td align="left">                
                <asp:Label ID="lblWeightBearingNote" runat="server"></asp:Label>
            </td>
        </tr>
        <tr id="trGait" runat="server">
            <td style="padding-top: 10px;">
                <b>Gait</b>:
            </td>
            <td style="padding-top: 10px;">
                <asp:Label ID="lblGait" runat="server"></asp:Label>
            </td>
        </tr>
        <tr id="trWalkingDistance" runat="server">
            <td style="padding-top: 10px;">
                Walking Distance:
            </td>
            <td style="padding-top: 10px;">
                <asp:Label ID="lblWalkingDistance" runat="server"></asp:Label>
            </td>
        </tr>
        <tr id="trAssistiveDevice" runat="server" valign="top">
            <td style="padding-top: 10px;">
                Assistive Device(s):
            </td>
            <td style="padding-top: 10px;">
                <asp:Label ID="lblGaitAssistiveDevice" runat="server"></asp:Label>
            </td>
        </tr>
        <tr id="trGaitNote" runat="server">
            <td valign="top">
                Gait Notes:
            </td>
            <td align="left">
                <asp:Label ID="lblGaitNote" runat="server"></asp:Label>
            </td>
        </tr>   
        <tr id="trStairClimbing" runat="server">
            <td style="padding-top: 10px;">
                <b>Stair Climbing</b>:
            </td>
            <td style="padding-top: 10px;">
                <asp:Label ID="lblStairClimbing" runat="server"></asp:Label>
            </td>
        </tr>
        <tr id="trWithRails" runat="server">
            <td style="padding-top: 10px;">
                # Stairs With Rails:
            </td>
            <td style="padding-top: 10px;">
                <asp:Label ID="lblStairsWithRails" runat="server"></asp:Label>
            </td>
        </tr>
        <tr id="trWithoutRails" runat="server">
            <td style="padding-top: 10px;">
                # Stairs Without Rails:
            </td>
            <td style="padding-top: 10px;">
                <asp:Label ID="lblStairsWithoutRails" runat="server"></asp:Label>
            </td>
        </tr>
        <tr id="trStairClimbingNote" runat="server">
            <td valign="top">
                Stair Climbing Notes:
            </td>
            <td align="left">
                <asp:Label ID="lblStairClimbingNote" runat="server"></asp:Label>
            </td>
        </tr>
        <tr id="trADLs" runat="server">
            <td colspan="2" style="padding-top: 10px;">
                <table width="100%" cellpadding="0" cellspacing="0">
                    <tr>
                        <td colspan="2">
                            <b>Activities of Daily Living</b>
                        </td>
                    </tr>
                    <tr id="trFeeding" runat="server">
                        <td width="194px">
                            Feeding:
                        </td>
                        <td align="left">
                            <asp:Label ID="lblFeeding" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trDressing" runat="server">
                        <td width="194px">
                            Dressing:
                        </td>
                        <td align="left">
                            <asp:Label ID="lblDressing" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trBathing" runat="server">
                        <td width="194px">
                            Bathing:
                        </td>
                        <td align="left">
                            <asp:Label ID="lblBathing" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trGrooming" runat="server">
                        <td width="194px">
                            Grooming:
                        </td>
                        <td align="left">
                            <asp:Label ID="lblGrooming" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trToileting" runat="server">
                        <td width="194px">
                            Toileting:
                        </td>
                        <td align="left">
                            <asp:Label ID="lblToileting" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trAmbulation" runat="server">
                        <td width="194px">
                            Ambulation:
                        </td>
                        <td align="left">
                            <asp:Label ID="lblAmbulation" runat="server"></asp:Label>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr id="trADLNote" runat="server">
            <td valign="top">
                ADL Notes:
            </td>
            <td align="left">
                <asp:Label ID="lblADLNote" runat="server"></asp:Label>
            </td>
        </tr>  
        <tr id="trAbleToWorkAttendSchool" runat="server">
            <td style="padding-top: 10px;">
                <b>Able to Work/Attend School</b>:
            </td>
            <td style="padding-top: 10px;">
                <asp:Label ID="lblAbleToWorkAttendSchool" runat="server"></asp:Label>
            </td>
        </tr>
        <tr id="trAbleToWorkNote" runat="server">
            <td valign="top">
                Able to Work/Attend School Notes:
            </td>
            <td align="left">
                <asp:Label ID="lblAbleToWorkNote" runat="server"></asp:Label>
            </td>
        </tr>
        <tr id="trRehabPotential" runat="server">
            <td style="padding-top: 10px;">
                <b>Rehab Potential</b>:
            </td>
            <td style="padding-top: 10px;">
                <asp:Label ID="lblRehabPotential" runat="server"></asp:Label>
            </td>
        </tr>
        <tr id="trRehabPotentialNote" runat="server">
            <td valign="top">
                Rehab Potential Notes:
            </td>
            <td align="left">
                <asp:Label ID="lblRehabPotentialNote" runat="server"></asp:Label>
            </td>
        </tr>                  
    </table>
</WoundExpert:ContentGroup>
