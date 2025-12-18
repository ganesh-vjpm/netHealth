<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_VideostroboscopyDocumentViewer" Codebehind="VideostroboscopyDocumentViewer.ascx.cs" %>
<style>
    .borderTable td {
        border: 1px solid black;
        border-collapse: collapse;
    }
</style>

<div id="divVideostroboscopy" runat="server">
    <span class="bold" id="hdrVH" runat="server">Videostroboscopy</span>
    <hr />
    <div id="divExamDetails" runat="server" style="padding-left: 25px;">
        <span><strong>Time-Out for Invasive Procedure</strong></span>
        <br />
        <div id="divTimeOut" runat="server" style="padding-left: 25px;">
            <table runat="server">
                <tr id="trTimeOut" runat="server">
                    <td><span>Was a time-out for an invasive procedure completed prior to the procedure: </span></td>
                    <td style="padding-left: 15px;">
                        <asp:Label runat="server" ID="lblTimeOut"></asp:Label></td>
                </tr>
            </table>
            <table runat="server">
                <tr id="trProceduralPain" runat="server">
                    <td><span style="font-weight: bold;">Procedural Pain</span></td>
                    <td style="padding-left: 15px;">
                        <asp:Label runat="server" ID="lblProceduralPain"></asp:Label></td>
                </tr>
                <tr id="trPostProceduralPain" runat="server">
                    <td><span style="font-weight: bold;">Post Procedural Pain</span></td>
                    <td style="padding-left: 15px;">
                        <asp:Label runat="server" ID="lblPostProceduralPain"></asp:Label></td>
                </tr>
                <tr id="trProcedurewas" runat="server">
                    <td><span style="font-weight: bold;">Procedure was</span></td>
                    <td style="padding-left: 15px;">
                        <asp:Label runat="server" ID="lblProcedurewas"></asp:Label></td>
                </tr>
            </table>
            <table runat="server">
                <tr id="trTimeOutComments" runat="server">
                    <td><span style="font-weight: bold;">Time-out Comments</span>
                        <br />
                        <asp:Label runat="server" ID="lblTimeOutComments"></asp:Label></td>
                </tr>
            </table>
        </div>
        <hr />
    </div>

    <div id="divVSHdr" style="padding-left: 25px;" runat="server">
        <span><strong>Videostroboscopy Summary</strong></span><br />
        <br />
    </div>

    <div id="divVocalFoldEdge" runat="server" style="padding-left: 45px;">
        <span><strong>Vocal Fold Edge</strong></span>
        <br />
        <div id="div2" runat="server" style="padding-left: 25px;">
            <table class="borderTable" style="border-collapse: collapse; width: 80%; text-align: center;" runat="server">
                <tr id="trVFEHdr" runat="server">
                    <td style="width: 40px;">&nbsp;</td>
                    <td style="width: 40px; font-weight: bold;">Smooth</td>
                    <td style="width: 40px; font-weight: bold;">Rough</td>
                    <td style="width: 40px; font-weight: bold;">Straight</td>
                    <td style="width: 40px; font-weight: bold;">Irregular</td>
                    <td style="width: 40px; font-weight: bold;">Thinning</td>
                </tr>
                <tr id="trVFERight" runat="server">
                    <td style="font-weight: bold;">Right</td>
                    <td>
                        <asp:Label runat="server" ID="lblVFERightSmooth"></asp:Label></td>
                    <td>
                        <asp:Label runat="server" ID="lblVFERightRough"></asp:Label></td>
                    <td>
                        <asp:Label runat="server" ID="lblVFERightStraight"></asp:Label></td>
                    <td>
                        <asp:Label runat="server" ID="lblVFERightIrregular"></asp:Label></td>
                    <td>
                        <asp:Label runat="server" ID="lblVFERightThinning"></asp:Label></td>
                </tr>
                <tr id="trVFELeft" runat="server">
                    <td style="font-weight: bold;">Left</td>
                    <td>
                        <asp:Label runat="server" ID="lblVFELeftSmooth"></asp:Label></td>
                    <td>
                        <asp:Label runat="server" ID="lblVFELeftRough"></asp:Label></td>
                    <td>
                        <asp:Label runat="server" ID="lblVFELeftStraight"></asp:Label></td>
                    <td>
                        <asp:Label runat="server" ID="lblVFELeftIrregular"></asp:Label></td>
                    <td>
                        <asp:Label runat="server" ID="lblVFELeftThinning"></asp:Label></td>
                </tr>
            </table>
            <table runat="server">
                <tr id="trVFEComments" runat="server">
                    <td>
                        <br />
                        <span style="font-weight: bold;">Vocal Fold Edge Comments</span>
                        <br />
                        <asp:Label runat="server" ID="lblVFEComments"></asp:Label></td>
                </tr>
            </table>
        </div>
        <hr />
    </div>

    <div id="divGlotticClosure" runat="server" style="padding-left: 45px;">
        <span><strong>Glottic Closure</strong></span>
        <br />
        <div id="div3" runat="server" style="padding-left: 25px;">
            <table id="tblGlotticClosure" class="borderTable" style="border-collapse: collapse; width: 80%; text-align: center;" runat="server">
                <tr id="trGCHdr" runat="server">
                    <td style="width: 40px;">&nbsp;</td>
                    <td style="width: 40px; font-weight: bold;">Complete</td>
                    <td style="width: 40px; font-weight: bold;">Incomplete</td>
                    <td style="width: 40px; font-weight: bold;">Bowing</td>                    
                </tr>
                <tr id="trGCObservations" runat="server">
                    <td style="font-weight: bold;">Glottic Closure Observations</td>
                    <td>
                        <asp:Label runat="server" ID="lblGCComplete"></asp:Label></td>
                    <td>
                        <asp:Label runat="server" ID="lblGCIncomplete"></asp:Label></td>
                    <td>
                        <asp:Label runat="server" ID="lblGCBowing"></asp:Label></td>                    
                </tr>                
            </table>            
            <table id="tblGlotticClosureComments" runat="server">
                <tr runat="server">
                    <td>
                        <br />
                        <span style="font-weight: bold;">Glottic Closure Comments</span>
                        <br />
                        <asp:Label runat="server" ID="lblGlotticClosureComments"></asp:Label></td>
                </tr>
            </table>
        </div>
        <hr />
    </div>

    <div id="divAmplitude" runat="server" style="padding-left: 45px;">
        <span><strong>Amplitude</strong></span>
        <br />
        <div id="div4" runat="server" style="padding-left: 25px;">
            <table id="tblAmplitude" runat="server">
                <tr id="trAmplitudeRight" runat="server">
                    <td style="font-weight: bold;">Right</td>
                    <td style="padding-left: 15px;">
                        <asp:Label runat="server" ID="lblAmplitudeRight"></asp:Label></td>
                </tr>
                <tr id="trAmplitudeLeft" runat="server">
                    <td style="font-weight: bold;">Left</td>
                    <td style="padding-left: 15px;">
                        <asp:Label runat="server" ID="lblAmplitudeLeft"></asp:Label></td>
                </tr>
            </table>
            <table id="tblAmplitudeComments" runat="server">
                <tr runat="server">
                    <td>
                        <br />
                        <span style="font-weight: bold;">Amplitude Comments</span>
                        <br />
                        <asp:Label runat="server" ID="lblAmplitudeComments"></asp:Label></td>
                </tr>
            </table>
        </div>
        <hr />
    </div>

    <div id="divPhaseClosure" runat="server" style="padding-left: 45px;">
        <span><strong>Phase Closure</strong></span>
        <br />
        <div id="div5" runat="server" style="padding-left: 25px;">
            <table id="tblPhaseClosure" runat="server">
                <tr runat="server">
                    <td style="font-weight: bold;">Predominate Phase</td>
                    <td style="padding-left: 15px;">
                        <asp:Label runat="server" ID="lblPCPredominatePhase"></asp:Label></td>
                </tr>
            </table>
            <table id="tblPhaseClosureComments" runat="server">
                <tr runat="server">
                    <td>
                        <br />
                        <span style="font-weight: bold;">Phase Closure Comments</span>
                        <br />
                        <asp:Label runat="server" ID="lblPhaseClosureComments"></asp:Label></td>
                </tr>
            </table>
        </div>
        <hr />
    </div>

    <div id="divMucosalWave" runat="server" style="padding-left: 45px;">
        <span><strong>Mucosal Wave</strong></span>
        <br />
        <div id="div6" runat="server" style="padding-left: 25px;">
            <table id="tblMucosalWave" runat="server">
                <tr id="trMWRight" runat="server">
                    <td style="font-weight: bold;">Right</td>
                    <td style="padding-left: 15px;">
                        <asp:Label runat="server" ID="lblMwRight"></asp:Label></td>
                </tr>
                <tr id="trMWLeft" runat="server">
                    <td style="font-weight: bold;">Left</td>
                    <td style="padding-left: 15px;">
                        <asp:Label runat="server" ID="lblMwLeft"></asp:Label></td>
                </tr>
            </table>
            <table id="tblMucosalWaveComments" runat="server">
                <tr runat="server">
                    <td>
                        <br />
                        <span style="font-weight: bold;">Mucosal Wave Comments</span>
                        <br />
                        <asp:Label runat="server" ID="lblMucosalWaveComments"></asp:Label></td>
                </tr>
            </table>
        </div>
        <hr />
    </div>

    <div id="divVerticalLevelofApproximation" runat="server" style="padding-left: 45px;">
        <span><strong>Vertical Level of Approximation</strong></span>
        <br />
        <div id="div7" runat="server" style="padding-left: 25px;">
            <table id="tblVerticalLevelofApproximation" runat="server">
                <tr id="trVloaRight" runat="server">
                    <td style="font-weight: bold;">Right</td>
                    <td style="padding-left: 15px;">
                        <asp:Label runat="server" ID="lblVloaRight"></asp:Label></td>
                </tr>
                <tr id="trVloaLeft" runat="server">
                    <td style="font-weight: bold;">Left</td>
                    <td style="padding-left: 15px;">
                        <asp:Label runat="server" ID="lblVloaLeft"></asp:Label></td>
                </tr>
            </table>
            <table id="tblVerticalLevelofApproximationComments" runat="server">
                <tr runat="server">
                    <td>
                        <br />
                        <span style="font-weight: bold;">Vertical Level of Approximation Comments</span>
                        <br />
                        <asp:Label runat="server" ID="lblVerticalLevelofApproximationComments"></asp:Label></td>
                </tr>
            </table>
        </div>
        <hr />
    </div>

    <div id="divVibratoryBehavior" runat="server" style="padding-left: 45px;">
        <span><strong>Vibratory Behavior</strong></span>
        <br />
        <div id="div8" runat="server" style="padding-left: 25px;">
            <table id="tblVibratoryBehavior" class="borderTable" style="border-collapse: collapse; width: 80%; text-align: center;" runat="server">
                <tr id="trVBHeader" runat="server">
                    <td style="width: 40px;">&nbsp;</td>
                    <td style="width: 40px; font-weight: bold;">Consistent</td>
                    <td style="width: 40px; font-weight: bold;">Inconsistent</td>
                    <td style="width: 60px; font-weight: bold;">Absent at times</td>
                </tr>
                <tr id="trVBRight" runat="server">
                    <td style="font-weight: bold;">Right</td>
                    <td>
                        <asp:Label runat="server" ID="lblVBRightConsistent"></asp:Label></td>
                    <td>
                        <asp:Label runat="server" ID="lblVBRightInconsistent"></asp:Label></td>
                    <td>
                        <asp:Label runat="server" ID="lblVBRightAbsent"></asp:Label></td>
                </tr>
                <tr id="trVBLeft" runat="server">
                    <td style="font-weight: bold;">Left</td>
                    <td>
                        <asp:Label runat="server" ID="lblVBLeftConsistent"></asp:Label></td>
                    <td>
                        <asp:Label runat="server" ID="lblVBLeftInconsistent"></asp:Label></td>
                    <td>
                        <asp:Label runat="server" ID="lblVBLeftAbsent"></asp:Label></td>
                </tr>
            </table>
            <table id="tblVibratoryBehaviorComments" runat="server">
                <tr runat="server">
                    <td>
                        <br />
                        <span style="font-weight: bold;">Vibratory Behavior Comments</span>
                        <br />
                        <asp:Label runat="server" ID="lblVibratoryBehaviorComments"></asp:Label></td>
                </tr>
            </table>
        </div>
        <hr />
    </div>


    <div id="divPhaseSymmetry" runat="server" style="padding-left: 45px;">
        <span><strong>Phase Symmetry</strong></span>
        <br />
        <div id="div9" runat="server" style="padding-left: 25px;">
            <table id="tblPhaseSymmetry" runat="server">
                <tr runat="server">
                    <td>
                        <span style="font-weight: bold;">Phase Symmetry Observation</span>
                    </td>
                    <td style="padding-left: 15px;">
                        <asp:Label runat="server" ID="lblPhaseSymmetry"></asp:Label>
                    </td>
                </tr>
            </table>
            <table id="tblPhaseSymmetryComments" runat="server">
                <tr runat="server">
                    <td>
                        <br />
                        <span style="font-weight: bold;">Phase Symmetry Comments</span>
                        <br />
                        <asp:Label runat="server" ID="lblPhaseSymmetryComments"></asp:Label></td>
                </tr>
            </table>
        </div>
        <hr />
    </div>

    <div id="divVentricularFolds" runat="server" style="padding-left: 45px;">
        <span><strong>Ventricular Folds</strong></span>
        <br />
        <div id="div11" runat="server" style="padding-left: 25px;">
            <table id="tblVentricularFolds" runat="server">
                <tr id="trVFSymmetry" runat="server">
                    <td style="font-weight: bold;">Symmetry</td>
                    <td style="padding-left: 15px;">
                        <asp:Label runat="server" ID="lblVFSymmetry"></asp:Label></td>
                </tr>
                <tr id="trVFMovement" runat="server">
                    <td style="font-weight: bold;">Movement</td>
                    <td style="padding-left: 15px;">
                        <asp:Label runat="server" ID="lblVFMovement"></asp:Label></td>
                </tr>
            </table>
            <table id="tblVentricularFoldsComments" runat="server">
                <tr runat="server">
                    <td>
                        <br />
                        <span style="font-weight: bold;">Ventricular Folds Comments</span>
                        <br />
                        <asp:Label runat="server" ID="lblVentricularFoldsComments"></asp:Label></td>
                </tr>
            </table>
        </div>
        <hr />
    </div>

    <div id="divPeriodicity" runat="server" style="padding-left: 45px;">
        <span><strong>Periodicity</strong></span>
        <br />
        <div id="div10" runat="server" style="padding-left: 25px;">
            <table id="tblPeriodicity" runat="server">
                <tr runat="server">
                    <td>
                        <span style="font-weight: bold;">Periodicity Observation</span>
                    </td>
                    <td style="padding-left: 15px;">
                        <asp:Label runat="server" ID="lblPeriodicity"></asp:Label>
                    </td>
                </tr>
            </table>
            <table id="tblPeriodicityComments" runat="server">
                <tr runat="server">
                    <td>
                        <br />
                        <span style="font-weight: bold;">Periodicity Comments</span>
                        <br />
                        <asp:Label runat="server" ID="lblPeriodicityComments"></asp:Label></td>
                </tr>
            </table>
        </div>
        <hr />
    </div>

    <div id="divArytenoids" runat="server" style="padding-left: 45px;">
        <span><strong>Arytenoids</strong></span>
        <br />
        <div id="div12" runat="server" style="padding-left: 25px;">
            <table id="tblArytenoids" runat="server">
                <tr id="trAryAppearance" runat="server">
                    <td style="width: 100px; font-weight: bold">Appearance</td>
                    <td id="lblAryNormal" style="width: 150px;">
                        <asp:Label runat="server" Text="Normal"></asp:Label></td>
                    <td id="lblAryRedIrritated" style="width: 150px;">
                        <asp:Label runat="server" Text="Red/Irritated"></asp:Label></td>
                    <td id="lblAryCollapsed" style="width: 50px;">
                        <asp:Label runat="server" Text="Collapsed"></asp:Label></td>
                </tr>
                <tr id="trAryMovement" runat="server">
                    <td style="width: 100px; font-weight: bold">Movement</td>
                    <td id="lblAryLeftParalysis" style="width: 150px;">
                        <asp:Label runat="server" Text="Left Paralysis"></asp:Label></td>
                    <td id="lblAryRightParalysis" style="width: 150px;">
                        <asp:Label runat="server" Text="Right Paralysis"></asp:Label></td>
                </tr>
            </table>
            <table id="tblArytenoidsComments" runat="server">
                <tr runat="server">
                    <td>
                        <br />
                        <span style="font-weight: bold;">Arytenoids Comments</span>
                        <br />
                        <asp:Label runat="server" ID="lblArytenoidsComments"></asp:Label></td>
                </tr>
            </table>
        </div>
        <hr />
    </div>

    <div id="divVideostroboscopyComments" runat="server" style="padding-left: 45px;">
        <table runat="server">
            <tr>
                <td><span style="font-weight: bold;">Videostroboscopy Comments</span>
                    <br />
                    <asp:Label runat="server" ID="lblVideostroboscopyComments"></asp:Label></td>
            </tr>
        </table>
    </div>

</div>
