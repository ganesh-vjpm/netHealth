<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_VisionExamDocumentViewer" Codebehind="VisionExamDocumentViewer.ascx.cs" %>
<style>
    div.sectionHeader{
        font-weight:bold;
        padding-top:4px;
    }

    .tableSpacing {
        width:100%;
    }

    .tableSpacing tr td{
        padding-left:20px;
        text-align:left;
    }
    .tableSpacing tr td div{
        padding-bottom:1px;
    }
</style>
<div>
    <h3>Vision Exam</h3>
        <!--General-->
            <div style="padding-left: 25px;">
                <table class="tableSpacing">
                    <tr>
                        <td>
                            <div>
                                Test Date: <asp:Label ID="lblTestDate" runat="server" />
                            </div>
                        </td>
                        <td>
                            <div>
                                Patient Age: <asp:Label ID="lblPatientAge" runat="server" />
                            </div>
                         </td>
                    </tr>
                    <tr>
                        <td>
                            <div>
                                Examiner: <asp:Label ID="lblExaminer" runat="server" />
                            </div>
                        </td>
                        <td>
                            <div>
                                Change Rx: <asp:Label runat="server" ID="lblChangeRx"></asp:Label>
                            </div>
                        </td>
                        <td>
                            <div>
                                Patient Referred: <asp:Label runat="server" ID="lblPatientReferred"></asp:Label>
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="3">
                            <div>
                                Baseline Test: <asp:Label runat="server" ID="lblBaselineTest"></asp:Label>
                            </div>
                        </td>
                    </tr>
                </table>
            </div>
        <!--Vision Test Results (Uncorrected)-->
           <div class="sectionHeader">Vision Test Results (Uncorrected)</div>
            <div style="padding-left: 25px;"> 
                    <table class="tableSpacing">
                        <tr>
                            <td>Far Point</td>
                            <td>
                                <div>
                                    Both Eyes: 20 / <asp:Label ID="lblFarPointUncorrectedBothEyes" runat="server" />
                                </div>
                                <div>    
                                    Depth: <asp:Label ID="lblFarPointUncorrectedDepth" runat="server" />
                                </div>
                            </td>
                            <td>
                                <div>
                                    Left: 20 / <asp:Label ID="lblFarPointUncorrectedLeft" runat="server" />
                                </div>
                                <div>
                                    Vertical: <asp:Label ID="lblFarPointUncorrectedVertical" runat="server" />
                                </div>
                            </td>
                            <td>
                                <div>
                                    Right: 20 / <asp:Label ID="lblFarPointUncorrectedRight" runat="server" />
                                </div>
                                <div>
                                    Lateral: <asp:Label ID="lblFarPointUncorrectedLateral" runat="server" />
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td>Near Point</td>
                            <td>
                                <div>
                                    Both Eyes: <asp:Label ID="lblVisualAcuityUncorrectedBothEyes" runat="server" /> / <asp:Label ID="lblNearPointUncorrectedBothEyes" runat="server" />
                                </div>
                                <div>
                                    Lateral: <asp:Label ID="lblNearPointUncorrectedLateral" runat="server" />
                                </div>
                            </td>
                            <td>
                                <div>
                                    Left: <asp:Label ID="lblVisualAcuityUncorrectedLeft" runat="server" /> / <asp:Label ID="lblNearPointUncorrectedLeft" runat="server" />
                                </div>
                            </td>
                            <td>
                                <div>
                                    Right: <asp:Label ID="lblVisualAcuityUncorrectedRight" runat="server" /> / <asp:Label ID="lblNearPointUncorrectedRight" runat="server" />
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td>Peripheral</td>
                            <td>
                                <div>
                                    Left: <asp:Label ID="lblPeripheralUncorrectedLeft" runat="server" />
                                </div>
                                <div>
                                    Right: <asp:Label ID="lblPeripheralUncorrectedRight" runat="server" />
                                </div>
                            </td>
                            <td colspan="2">
                                <div>
                                    Nasal: <asp:Label ID="lblPeripheralUncorrectedNasalLeft" runat="server" />
                                </div>
                                <div>
                                    Nasal: <asp:Label ID="lblPeripheralUncorrectedNasalRight" runat="server" />
                                </div>
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
        <!--Glasses-->
        <div class="sectionHeader">Glasses</div>
        <div style="padding-left: 25px;">
            <table class="tableSpacing">
                <tr>
                    <td>
                        <div>
                            Type: <asp:Label ID="lblType" runat="server" />
                        </div>
                    </td>
                </tr>
                <tr>
                    <td>
                        <div>
                            Wearing Glasses: <asp:Label runat="server" ID="lblWearingGlasses"></asp:Label>
                        </div>
                    </td>
                </tr>
                <tr>
                    <td>
                        <div>
                            Wearing Contacts: <asp:Label runat="server" ID="lblWearingContacts"></asp:Label>
                        </div>
                    </td>
                </tr>
                </table>
            </div>
        <!--Vision Test Results (Corrected)-->
            <div class="sectionHeader">Vision Test Results (Corrected)</div>
            <div style="padding-left: 25px;"> 
                <table class="tableSpacing">
                    <tr>
                        <td>Far Point</td>
                        <td>
                            <div>
                                Both Eyes: 20 / <asp:Label ID="lblFarPointCorrectedBothEyes" runat="server" />
                            </div>
                            <div>
                                Depth: <asp:Label ID="lblFarPointCorrectedDepth" runat="server" />
                            </div>
                        </td>
                        <td>
                            <div>
                                Left: 20 / <asp:Label ID="lblFarPointCorrectedLeft" runat="server" />
                            </div>
                            <div>
                                Vertical: <asp:Label ID="lblFarPointCorrectedVertical" runat="server" />
                            </div>
                        </td>
                        <td>
                            <div>
                                Right: 20 / <asp:Label ID="lblFarPointCorrectedRight" runat="server" />
                            </div>
                            <div>
                                Lateral: <asp:Label ID="lblFarPointCorrectedLateral" runat="server" />
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td>Near Point</td>
                        <td>
                            <div>
                                Both Eyes: <asp:Label ID="lblVisualAcuityCorrectedBothEyes" runat="server" /> / <asp:Label ID="lblNearPointCorrectedBothEyes" runat="server" />
                            </div>
                            <div>
                                Lateral: <asp:Label ID="lblNearPointCorrectedLateral" runat="server" />
                            </div>
                        </td>
                        <td>
                            <div>
                                Left: <asp:Label ID="lblVisualAcuityCorrectedLeft" runat="server" /> / <asp:Label ID="lblNearPointCorrectedLeft" runat="server" />
                            </div>
                        </td>
                        <td>
                            <div>
                                Right: <asp:Label ID="lblVisualAcuityCorrectedRight" runat="server" /> / <asp:Label ID="lblNearPointCorrectedRight" runat="server" />
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td>Peripheral</td>
                        <td>
                            <div>
                                Left: <asp:Label ID="lblPeripheralCorrectedLeft" runat="server" />
                            </div>
                            <div>
                                Right: <asp:Label ID="lblPeripheralCorrectedRight" runat="server" />
                            </div>
                        </td>
                        <td>
                            <div>
                                Nasal: <asp:Label ID="lblPeripheralCorrectedNasalLeft" runat="server" />
                            </div>
                            <div>
                                Nasal: <asp:Label ID="lblPeripheralCorrectedNasalRight" runat="server" />
                            </div>
                        </td>
                    </tr>
                </table>
            </div>
        <!--Color Blindness-->
            <div class="sectionHeader">
                Color Blindness
            </div>
            <div style="padding-left: 25px;">
                <table class="tableSpacing">
                    <tr>
                        <td colspan="7">
                            <div>
                                Color Test Used: <asp:Label id="lblColorTestUsed" runat="server"></asp:Label>
                            </div>
                        </td>
                    </tr>
                    <tr runat="server" id="trColorPlatesMissed" visible="false">
                        <td>
                            Color Plates Missed
                        </td>
                        <td>
                            A: <asp:Label runat="server" ID="lblColorPlatesMissedA"></asp:Label>
                        </td>
                        <td>
                            B: <asp:Label runat="server" ID="lblColorPlatesMissedB"></asp:Label>
                        </td>
                        <td>
                            C: <asp:Label runat="server" ID="lblColorPlatesMissedC"></asp:Label>
                        </td>
                        <td>
                            D: <asp:Label runat="server" ID="lblColorPlatesMissedD"></asp:Label>
                        </td>
                        <td>
                            E: <asp:Label runat="server" ID="lblColorPlatesMissedE"></asp:Label>
                        </td>
                        <td>
                            F: <asp:Label runat="server" ID="lblColorPlatesMissedF"></asp:Label>
                        </td>
                    </tr>
                    <tr runat="server" id="trIshiharaColorTest" visible="false">
                        <td colspan="7">
                            <div>
                                Passed 
                                <asp:Label id="lblIshiharaColorTestNumerator" runat="server"></asp:Label> 
                                out of
                                <asp:Label id="lblIshiharaColorTestDenominator" runat="server"></asp:Label> 
                                plates tested
                            </div>
                        </td>
                    </tr>
                    <tr runat="server" id="trFamsworthMunsell100HueTestTotalErrorScore" visible="false">
                        <td>
                            <div>
                                Total error score: <asp:Label id="lblFamsworthMunsell100HueTestTotalErrorScore" runat="server"></asp:Label>
                            </div>
                        </td>
                    </tr>
                    <tr runat="server" id="trFamsworthMunsellDichotomousD15TestTotalErrorScore" visible="false">
                        <td>
                            <div>
                                Total error score: <asp:Label id="lblFamsworthMunsellDichotomousD15TestTotalErrorScore" runat="server"></asp:Label>
                            </div>
                        </td>
                    </tr>
                </table>
            </div>
        <!--Results-->
            <div class="sectionHeader">
                Results
            </div>
            <div style="padding-left: 25px;">
            <table class="tableSpacing">
                <tr>
                    <td>
                        <div>
                            Results: <asp:Label id="lblResults" runat="server"></asp:Label>
                        </div>
                    </td>
                </tr>
                <tr>
                    <td>
                        <div>
                            Next Due: <asp:Label id="lblNextDue" runat="server"></asp:Label>
                        </div>
                    </td>
                </tr>
            </table>
</div>