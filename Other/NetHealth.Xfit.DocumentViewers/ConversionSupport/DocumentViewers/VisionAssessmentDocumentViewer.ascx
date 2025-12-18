<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_VisionAssessmentDocumentViewer" Codebehind="VisionAssessmentDocumentViewer.ascx.cs" %>
<style>
    .borderTable td {
        border: 1px solid black;
        border-collapse: collapse;
    }
</style>

<div id="divVisionHistory" runat="server">
    <hr />
    <span class="bold" id="hdrVH" runat="server">Vision History</span>
    
    <div id="divVisionHistoryList" runat="server" style="padding-left: 25px;"><br />
        <asp:Repeater runat="server" ID="rptVisionHistory" OnItemDataBound="rptVisionHistory_OnItemDataBound">
            <HeaderTemplate>
                <table class="borderTable" style="border-collapse: collapse; width: 100%;">
                    <tr>
                        <td style="width: 50%; padding-left: 10px;">
                            <b>Vision History</b>
                        </td>
                        <td style="width: 50%; padding-left: 10px;"></td>
                    </tr>
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td style="width: 50%; padding-left: 10px;">
                        <asp:Label runat="server" ID="lblVisionHistory"></asp:Label>
                    </td>
                    <td style="width: 50%; padding-left: 10px;">
                        <asp:Label runat="server" ID="lblVisionHistoryCustomOption"></asp:Label>
                    </td>
                </tr>
            </ItemTemplate>
            <AlternatingItemTemplate>
                <tr>
                    <td style="width: 50%; padding-left: 10px;">
                        <asp:Label runat="server" ID="lblVisionHistory"></asp:Label>
                    </td>
                    <td style="width: 50%; padding-left: 10px;">
                        <asp:Label runat="server" ID="lblVisionHistoryCustomOption"></asp:Label>
                    </td>
                </tr>
            </AlternatingItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>
        <br />
    </div>

    <div id="divVisionHistoryComments" runat="server" style="padding-left: 25px;">
        <label>
            <span><strong>Vision History Comments</strong></span><br />
            <asp:Label runat="server" ID="lblVisionHistoryComments"></asp:Label>
        </label>
        <br />
    </div>

    <div id="divVisionComplaints" runat="server" style="padding-left: 25px; padding-top: 15px;">
        <asp:Repeater runat="server" ID="rptVisionComplaint" OnItemDataBound="rptVisionComplaint_OnItemDataBound">
            <HeaderTemplate>
                <table class="borderTable" style="border-collapse: collapse; width: 100%;">
                    <tr>
                        <td style="width: 100%; padding-left: 10px;">
                            <b>Vision Complaint(s)</b>
                        </td>
                    </tr>
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td style="width: 100%; padding-left: 10px;">
                        <asp:Label runat="server" ID="lblVisionComplaint"></asp:Label>
                    </td>
                </tr>
            </ItemTemplate>
            <AlternatingItemTemplate>
                <tr>
                    <td style="width: 100%; padding-left: 10px;">
                        <asp:Label runat="server" ID="lblVisionComplaint"></asp:Label>
                    </td>
                </tr>
            </AlternatingItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>
        <br />
    </div>
</div>

<div id="divVisionDemands" runat="server">
    <hr />
    <span class="bold" id="spVisionDemands" runat="server">Vision Demands</span>
    <br /><br />
    <div id="divVDNearVision" runat="server" style="padding-left: 25px;">
        <table runat="server">
                <tr runat="server">
                    <td style="width: 150px;"><span style="font-weight: bold;">Near Vision</span></td>
                    <td>
                        <asp:Label runat="server" ID="lblNearVision"></asp:Label></td>
                </tr>
         </table>        
    </div>
    <div id="divVDDistanceVision" runat="server" style="padding-left: 25px;">
        <table runat="server">
                <tr runat="server">
                    <td style="width: 150px;"><span style="font-weight: bold;">Distance Vision</span></td>
                    <td>
                        <asp:Label runat="server" ID="lblDistanceVision"></asp:Label></td>
                </tr>
         </table>        
    </div>
    <div id="divVDNightTimeVision" runat="server" style="padding-left: 25px;">
        <table runat="server">
                <tr runat="server">
                    <td style="width: 150px;"><span style="font-weight: bold;">Night Time Vision</span></td>
                    <td>
                        <asp:Label runat="server" ID="lblNightTimeVision"></asp:Label></td>
                </tr>
         </table>                
    </div>

    <div id="divVDComments" runat="server" style="padding-left: 25px; padding-top: 15px;">
        <label>
            <span><strong>Visual Demands Comments</strong></span><br />
            <asp:Label runat="server" ID="lblvdComments"></asp:Label>
        </label>
        <br />
    </div>

</div>

<div id="divBasicVisualSkils" runat="server">
    <hr />
    <span class="bold" id="Span2" runat="server">Basic Visual Skills</span>
    <div id="divVisualInputSkills" style="padding-left: 25px;" runat="server">
        <br />
        <span class="bold" id="spVisualInputSkills" runat="server">Visual Input Skills</span>

        <div id="divReadingAcuity" runat="server" style="padding-left: 25px;">
            <br />
            <span class="bold" id="Span8" runat="server">Reading Acuity</span>
            <table id="tblReadingAcuity" class="borderTable" style="border-collapse: collapse; width: 100%;" runat="server" >
                <thead>
                    <tr>
                        <td></td>
                        <td style="font-weight: bold;">Corrected</td>
                        <td style="font-weight: bold;">Not Corrected</td>
                        <td style="font-weight: bold;">Not Tested</td>
                    </tr>
                </thead>
                <tbody>
                    <tr id="trRARightEye" runat="server">
                        <td style="font-weight: bold;">Right Eye</td>
                        <td style="padding-left: 10px;">
                            <asp:Label runat="server" ID="lblRARightEyeCorrected"></asp:Label>
                        </td>
                        <td style="padding-left: 10px;">
                            <asp:Label runat="server" ID="lblRARightEyeNotCorrected"></asp:Label>
                        </td>
                        <td style="padding-left: 10px;">
                            <asp:Label runat="server" ID="lblRARightEyeNotTested"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trRALeftEye" runat="server">
                        <td style="font-weight: bold;">Left Eye</td>
                        <td style="padding-left: 10px;">
                            <asp:Label runat="server" ID="lblRALeftEyeCorrected"></asp:Label>
                        </td>
                        <td style="padding-left: 10px;">
                            <asp:Label runat="server" ID="lblRALeftEyeNotCorrected"></asp:Label>
                        </td>
                        <td style="padding-left: 10px;">
                            <asp:Label runat="server" ID="lblRALeftEyeNotTested"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trRABothtEye" runat="server">
                        <td style="font-weight: bold;">Both</td>
                        <td style="padding-left: 10px;">
                            <asp:Label runat="server" ID="lblRABothEyeCorrected"></asp:Label>
                        </td>
                        <td style="padding-left: 10px;">
                            <asp:Label runat="server" ID="lblRABothEyeNotCorrected"></asp:Label>
                        </td>
                        <td style="padding-left: 10px;">
                            <asp:Label runat="server" ID="lblRABothEyeNotTested"></asp:Label>
                        </td>
                    </tr>
                </tbody>
            </table>
        </div>
        

        <div id="divDistanceAcuity" runat="server" style="padding-left: 25px;">
            <br />
            <span class="bold" id="Span9" runat="server">Distance Acuity</span>
            <table id="tblDistanceAcuity" runat="server" class="borderTable" style="border-collapse: collapse; width: 100%;">
                <thead>
                    <tr>
                        <td></td>
                        <td style="font-weight: bold;">Corrected</td>
                        <td style="font-weight: bold;">Not Corrected</td>
                        <td style="font-weight: bold;">Not Tested</td>
                    </tr>
                </thead>
                <tbody>
                    <tr id="trDARightEye" runat="server">
                        <td style="font-weight: bold;">Right Eye</td>
                        <td style="padding-left: 10px;">
                            <asp:Label runat="server" ID="lblDARightEyeCorrected"></asp:Label>
                        </td>
                        <td style="padding-left: 10px;">
                            <asp:Label runat="server" ID="lblDARightEyeNotCorrected"></asp:Label>
                        </td>
                        <td style="padding-left: 10px;">
                            <asp:Label runat="server" ID="lblDARightEyeNotTested"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trDALeftEye" runat="server">
                        <td style="font-weight: bold;">Left Eye</td>
                        <td style="padding-left: 10px;">
                            <asp:Label runat="server" ID="lblDALeftEyeCorrected"></asp:Label>
                        </td>
                        <td style="padding-left: 10px;">
                            <asp:Label runat="server" ID="lblDALeftEyeNotCorrected"></asp:Label>
                        </td>
                        <td style="padding-left: 10px;">
                            <asp:Label runat="server" ID="lblDALeftEyeNotTested"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trDABothEye" runat="server">
                        <td style="font-weight: bold;">Both</td>
                        <td style="padding-left: 10px;">
                            <asp:Label runat="server" ID="lblDABothEyeCorrected"></asp:Label>
                        </td>
                        <td style="padding-left: 10px;">
                            <asp:Label runat="server" ID="lblDABothEyeNotCorrected"></asp:Label>
                        </td>
                        <td style="padding-left: 10px;">
                            <asp:Label runat="server" ID="lblDABothEyeNotTested"></asp:Label>
                        </td>
                    </tr>
                </tbody>
            </table>
        </div>
        

        <div id="divNightTimeAcuity" runat="server" style="padding-left: 25px;">
            <br />
            <span class="bold" id="Span10" runat="server">Night Time Acuity</span>
            <table id="tblNightTimeAcuity" runat="server" class="borderTable" style="border-collapse: collapse; width: 100%;">
                <thead>
                    <tr>
                        <td></td>
                        <td style="font-weight: bold;">Corrected</td>
                        <td style="font-weight: bold;">Not Corrected</td>
                        <td style="font-weight: bold;">Not Tested</td>
                    </tr>
                </thead>
                <tbody>
                    <tr id="trNTARightEye" runat="server">
                        <td style="font-weight: bold;">Right Eye</td>
                        <td style="padding-left: 10px;">
                            <asp:Label runat="server" ID="lblNTARightEyeCorrected"></asp:Label>
                        </td>
                        <td style="padding-left: 10px;">
                            <asp:Label runat="server" ID="lblNTARightEyeNotCorrected"></asp:Label>
                        </td>
                        <td style="padding-left: 10px;">
                            <asp:Label runat="server" ID="lblNTARightEyeNotTested"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trNTALeftEye" runat="server">
                        <td style="font-weight: bold;">Left Eye</td>
                        <td style="padding-left: 10px;">
                            <asp:Label runat="server" ID="lblNTALeftEyeCorrected"></asp:Label>
                        </td>
                        <td style="padding-left: 10px;">
                            <asp:Label runat="server" ID="lblNTALeftEyeNotCorrected"></asp:Label>
                        </td>
                        <td style="padding-left: 10px;">
                            <asp:Label runat="server" ID="lblNTALeftEyeNotTested"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trNTABothEye" runat="server">
                        <td style="font-weight: bold;">Both</td>
                        <td style="padding-left: 10px;">
                            <asp:Label runat="server" ID="lblNTABothEyeCorrected"></asp:Label>
                        </td>
                        <td style="padding-left: 10px;">
                            <asp:Label runat="server" ID="lblNTABothEyeNotCorrected"></asp:Label>
                        </td>
                        <td style="padding-left: 10px;">
                            <asp:Label runat="server" ID="lblNTABothEyeNotTested"></asp:Label>
                        </td>
                    </tr>
                </tbody>
            </table>
        </div>
        

        <div id="divContrastSensitivity" runat="server" style="padding-left: 25px;">
            <br />
            <span class="bold" id="Span" runat="server">Contrast Sensitivity</span>
            <table id="tblContrastSensitivity" runat="server">
                <tr id="trLowContrast" runat="server">
                    <td><span style="font-weight: bold; width: 170px;">Low Contrast</span></td>
                    <td style="padding-left:25px;">
                        <asp:Label runat="server" ID="lblLowContrast"></asp:Label></td>
                </tr>
                <tr id="trIntermediateContrast" runat="server">
                    <td><span style="font-weight: bold; width: 170px;">Intermediate Contrast</span></td>
                    <td style="padding-left:25px;">
                        <asp:Label runat="server" ID="lblIntermediateContrast"></asp:Label></td>
                </tr>
                <tr id="trHighContrast" runat="server">
                    <td><span style="font-weight: bold; width: 170px;">High Contrast</span></td>
                    <td style="padding-left:25px;">
                        <asp:Label runat="server" ID="lblHighContrast"></asp:Label></td>
                </tr>
            </table>
        </div>
        
        
        <div id="divGlareAcuity" runat="server" style="padding-left: 25px;">
            <br />
            <span class="bold" id="SpanGA" runat="server">Glare Acuity</span>
            <table id="tblGlareAcuity" runat="server" class="borderTable" style="border-collapse: collapse; width: 100%;">
                <thead>
                    <tr>
                        <td></td>
                        <td style="font-weight: bold;">Corrected</td>
                        <td style="font-weight: bold;">Not Corrected</td>
                        <td style="font-weight: bold;">Not Tested</td>
                    </tr>
                </thead>
                <tbody>
                    <tr id="trGARightEye" runat="server">
                        <td style="font-weight: bold;">Right Eye</td>
                        <td style="padding-left: 10px;">
                            <asp:Label runat="server" ID="lblGARightEyeCorrected"></asp:Label>
                        </td>
                        <td style="padding-left: 10px;">
                            <asp:Label runat="server" ID="lblGARightEyeNotCorrected"></asp:Label>
                        </td>
                        <td style="padding-left: 10px;">
                            <asp:Label runat="server" ID="lblGARightEyeNotTested"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trGALeftEye" runat="server">
                        <td style="font-weight: bold;">Left Eye</td>
                        <td style="padding-left: 10px;">
                            <asp:Label runat="server" ID="lblGALeftEyeCorrected"></asp:Label>
                        </td>
                        <td style="padding-left: 10px;">
                            <asp:Label runat="server" ID="lblGALeftEyeNotCorrected"></asp:Label>
                        </td>
                        <td style="padding-left: 10px;">
                            <asp:Label runat="server" ID="lblGALeftEyeNotTested"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trGABothEye" runat="server">
                        <td style="font-weight: bold;">Both</td>
                        <td style="padding-left: 10px;">
                            <asp:Label runat="server" ID="lblGABothEyeCorrected"></asp:Label>
                        </td>
                        <td style="padding-left: 10px;">
                            <asp:Label runat="server" ID="lblGABothEyeNotCorrected"></asp:Label>
                        </td>
                        <td style="padding-left: 10px;">
                            <asp:Label runat="server" ID="lblGABothEyeNotTested"></asp:Label>
                        </td>
                    </tr>
                </tbody>
            </table>
        </div>
        
        
    </div>
    <div id="divBasicVisualSkillsComments" runat="server" style="padding-left: 25px; padding-top: 15px;">
        <label>
            <span><strong>Basic Visual Skills Comments</strong></span><br />
            <asp:Label runat="server" ID="lblBasicVisualSkillsComments"></asp:Label><br />
        </label>
        
    </div>
</div>

<div id="divVisualFields" runat="server">
    <hr />
    <span class="bold" id="Span3" runat="server">Visual Fields</span>
    <br /><br />
    <div id="divMethodOfTesting" runat="server" style="padding-left: 25px;">
        <br />
        <asp:Repeater runat="server" ID="rptMethodOfTesting" OnItemDataBound="rptMethodOfTesting_OnItemDataBound">
            <HeaderTemplate>
                <table class="borderTable" style="border-collapse: collapse; width: 100%;">
                    <tr>
                        <td style="width: 100%; padding-left: 10px;">
                            <b>Method Of Testing</b>
                        </td>
                    </tr>
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td style="width: 100%; padding-left: 10px;">
                        <asp:Label runat="server" ID="lblMethodOfTesting"></asp:Label>
                    </td>
                </tr>
            </ItemTemplate>
            <AlternatingItemTemplate>
                <tr>
                    <td style="width: 100%; padding-left: 10px;">
                        <asp:Label runat="server" ID="lblMethodOfTesting"></asp:Label>
                    </td>
                </tr>
            </AlternatingItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>
        
    </div>

    <div id="divObservations" runat="server" style="padding-left: 25px;">
        <br />
        <asp:Repeater runat="server" ID="rptObservations" OnItemDataBound="rptObservations_OnItemDataBound">
            <HeaderTemplate>
                <table class="borderTable" style="border-collapse: collapse; width: 100%;">
                    <tr>
                        <td style="width: 100%; padding-left: 10px;">
                            <b>Observations</b>
                        </td>
                    </tr>
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td style="width: 100%; padding-left: 10px;">
                        <asp:Label runat="server" ID="lblObservations"></asp:Label>
                    </td>
                </tr>
            </ItemTemplate>
            <AlternatingItemTemplate>
                <tr>
                    <td style="width: 100%; padding-left: 10px;">
                        <asp:Label runat="server" ID="lblObservations"></asp:Label>
                    </td>
                </tr>
            </AlternatingItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>
        
    </div>

    <div id="divVFRightEye" runat="server" style="padding-left: 25px;">
        <br />
        <span class="bold" id="spRightEye" runat="server">Right Eye</span>
        <br />
        <table id="tblRightEye" runat="server" style="padding-left:25px;">
            <tr id="trRSawTarget" runat="server">
                <td><span style="font-weight: bold; width: 170px;">Saw Target</span></td>
                <td style="padding-left:25px;">
                    <asp:Label runat="server" ID="lblRightSawTarget"></asp:Label></td>
            </tr>
            <tr id="trRDidNotSeeTarget" runat="server">
                <td><span style="font-weight: bold; width: 170px;">Did Not See Target</span></td>
                <td style="padding-left:25px;">
                    <asp:Label runat="server" ID="lblRightDidNotSeeTarget"></asp:Label></td>
            </tr>
        </table>
    </div>

    <div id="divVFLeftEye" runat="server" style="padding-left: 25px;">
        <br />
        <span class="bold">Left Eye</span>
        <br />
        <table id="tblLeftEye" runat="server" style="padding-left:25px;">
            <tr id="trLSawTarget">
                <td><span style="font-weight: bold; width: 170px;">Saw Target</span></td>
                <td style="padding-left:25px;">
                    <asp:Label runat="server" ID="lblLeftSawTarget"></asp:Label></td>
            </tr>
            <tr id="trLDidNotSeeTarget">
                <td><span style="font-weight: bold; width: 170px;">Did Not See Target</span></td>
                <td style="padding-left:25px;">
                    <asp:Label runat="server" ID="lblLeftDidNotSeeTarget"></asp:Label></td>
            </tr>
        </table>
    </div>
    <br />
</div>

<div id="divOculomotorScreening" runat="server">
    <hr />
    <span class="bold" id="Span4" runat="server">Oculomotor Screening</span>
    <br /><br />
    <table id="tblOculomotorScreening" runat="server" style="padding-left: 25px;">
        <tr id="trOculomotorScreening">
            <td><span style="font-weight: bold; width: 170px;">Eye Alignment</span></td>
            <td>
                <asp:Label runat="server" ID="lblEyeAlignment"></asp:Label></td>
        </tr>
    </table>

    <div id="divOcularPursuits" runat="server" style="padding-left: 25px;">
        
        
        <table id="tblOcularPursuits" runat="server">
            <tr id="trOcularPursuits">
                <td><span style="font-weight: bold; width: 170px;">Ocular Pursuits</span></td>
            </tr>
            <tr >
                <td>
                    <asp:Label runat="server" ID="lblSmooth"></asp:Label></td>
            </tr>
            <tr >
                <td>
                    <asp:Label runat="server" ID="lblJerky"></asp:Label></td>
            </tr>
            <tr>
                <td>
                    <asp:Label runat="server" ID="lblNystagmus"></asp:Label></td>
            </tr>
        </table>
    </div>
    <div id="divOcularPursuitsComments" runat="server" style="padding-left: 25px; padding-top: 15px;">
        <label>
            <span><strong>Ocular Pursuits Comments</strong></span><br />
            <asp:Label runat="server" ID="lblOcularPursuitsComments"></asp:Label>
        </label>
        
    </div>

    <div id="divPointofConvergence" runat="server" style="padding-left: 25px; padding-top: 15px;">
                
        <label>
            <span><strong>Point of Convergence</strong></span>
            <asp:Label runat="server" ID="lblPointofConvergence"></asp:Label>
        </label>
        
    </div>

    <div id="divConvergenceComments" runat="server" style="padding-left: 25px; padding-top: 15px;">
        <label>
            <span><strong>Convergence Comments</strong></span><br />
            <asp:Label runat="server" ID="lblConvergenceComments"></asp:Label><br />
        </label>
        
    </div>
    
    
    <table id="tblOculomotorScreeningOptions" runat="server" style="padding-left: 25px;">
        <tr id="trOculomotorScreeningOptions" runat="server">
            <td><span style="font-weight: bold; width: 170px;">Stereopsis/Depth Perception</span></td>
            <td style="padding-left:25px;">
                <asp:Label runat="server" ID="lblStereopsisDepthPerception"></asp:Label></td>
        </tr>
        <tr id="trRangeofMotion" runat="server">
            <td><span style="font-weight: bold; width: 170px;">Range of Motion</span></td>
            <td style="padding-left:25px;">
                <asp:Label runat="server" ID="lblRangeofMotion"></asp:Label></td>
        </tr>
        <tr id="trLocalizationFixation" runat="server">
            <td><span style="font-weight: bold; width: 170px;">Localization/Fixation</span></td>
            <td style="padding-left:25px;">
                <asp:Label runat="server" ID="lblLocalizationFixation"></asp:Label></td>
        </tr>
        <tr id="trLateralPhoria" runat="server">
            <td><span style="font-weight: bold; width: 170px;">Lateral Phoria</span></td>
            <td style="padding-left:25px;">
                <asp:Label runat="server" ID="lblLateralPhoria"></asp:Label></td>
        </tr>
        <tr id="trVerticalPhoria" runat="server">
            <td><span style="font-weight: bold; width: 170px;">Vertical Phoria</span></td>
            <td style="padding-left:25px;">
                <asp:Label runat="server" ID="lblVerticalPhoria"></asp:Label></td>
        </tr>
    </table>
</div>

<div id="divIntermediateVisualSkills" runat="server">
    <hr />
    <span class="bold" id="Span5" runat="server">Intermediate Visual Skills</span>
    <br /><br />
    <div id="divVisualAttentionandScanning" runat="server" style="padding-left: 25px;">
        <span class="bold" id="Span13" runat="server">Visual Attention and Scanning</span>
        <table style="padding-left: 25px;">
            <tr id="trEvidenceofneglecthemiinattention" runat="server">
                <td><strong>Evidence of neglect/hemi-inattention</strong></td>
                <td style="padding-left:25px;">
                    <asp:Label runat="server" ID="lblEvidenceofneglecthemiinattention"></asp:Label></td>
            </tr>
            <tr>
            <tr id="trSaccades" runat="server">
                <td><span><strong>Saccades</strong></span>
                </td>
                <td style="padding-left:25px;">
                    <asp:Label runat="server" ID="lblSaccades"></asp:Label></td>
            </tr>
        </table>
    </div>
    

    <div id="divStructuredTasks" runat="server" style="padding-left: 25px; padding-top: 15px;">
        <span class="bold">Structured Tasks</span>

        <table style="padding-left: 25px;">
            <tr id="trCancellationsTasks" runat="server">
                <td><span><strong>Cancellations Tasks</strong></span></td>
                <td style="padding-left:25px;">
                    <asp:Label runat="server" ID="lblCancellationsTasks"></asp:Label></td>
            </tr>
            <tr id="trLineBisectionTasks" runat="server">
                <td><span><strong>Line Bisection Tasks</strong></span></td>
                <td style="padding-left:25px;">
                    <asp:Label runat="server" ID="lblLineBisectionTasks"></asp:Label></td>
            </tr>
            <tr id="trOther" runat="server">
                <td><span><strong>Other</strong></span></td>
                <td style="padding-left:25px;">
                    <asp:Label runat="server" ID="lblOther"></asp:Label></td>
            </tr>
        </table>
    </div>

    <div id="divUnstructuredTasks" runat="server" style="padding-left: 25px; padding-top: 15px;">
        <span class="bold">Unstructured Tasks</span>

        <table style="padding-left: 25px;">
            <tr id="trVisualSearchPattern" runat="server">
                <td><span><strong>Visual Search Pattern</strong></span></td>
                <td style="padding-left:25px;">
                    <asp:Label runat="server" ID="lblVisualSearchPattern"></asp:Label></td>
            </tr>
        </table>
    </div>
    

    <div id="divIntermediateVisualSkillsComments" runat="server" style="padding-left: 25px;">
        <br />
        <label>
            <span><strong>Intermediate Visual Skills Comments</strong></span><br />
            <asp:Label runat="server" ID="lblIntermediateVisualSkillsComments"></asp:Label>
        </label>
        <br/><br />
    </div>
    
    
</div>

<div id="divHighLevelVisualSkills" runat="server">
    <hr />
    <span class="bold" id="Span6" runat="server">High Level Visual Skills</span>
    <br /><br />
    <div id="divVisualMemory" runat="server" style="padding-left: 25px;">
        <span class="bold" id="spnVisualMemory" runat="server">Visual Memory</span>
        <table id="tblVisualMemory" runat="server" style="padding-left: 25px;">
            <tr id="trImmediate" runat="server">
                <td>
                    <span><strong>Immediate</strong></span>
                </td>
                <td style="padding-left:25px;">
                    <asp:Label runat="server" ID="lblImmediate"></asp:Label>
                </td>
            </tr>
            <tr id="trStorage" runat="server">
                <td>
                    <span><strong>Storage</strong></span>
                </td>
                <td style="padding-left:25px;">
                    <asp:Label runat="server" ID="lblStorage"></asp:Label>
                </td>
            </tr>
            <tr id="trRetrieval" runat="server">
                <td>
                    <span><strong>Retrieval</strong></span>
                </td>
                <td style="padding-left:25px;">
                    <asp:Label runat="server" ID="lblRetrieval"></asp:Label>
                </td>
            </tr>
        </table>
        <br />
        <table id="tblHighLevelVisualSkills" runat="server">
            <tr id="trFigureGround" runat="server">
                <td>
                    <span><strong>Figure Ground</strong></span>
                </td>
                <td style="padding-left:25px;">
                    <asp:Label runat="server" ID="lblFigureGround"></asp:Label>
                </td>
            </tr>
            <tr id="trVisualClosure" runat="server">
                <td>
                    <span><strong>Visual Closure</strong></span>
                </td>
                <td style="padding-left:25px;">
                    <asp:Label runat="server" ID="lblVisualClosure"></asp:Label>
                </td>
            </tr>
            <tr id="trVisuoconstructionalSkill" runat="server">
                <td>
                    <span><strong>Visuoconstructional </strong></span>
                    
                </td>
                <td style="padding-left:25px;">
                    <asp:Label runat="server" ID="lblVisuoconstructionalSkill"></asp:Label>
                </td>
            </tr>
            <tr id="trVisuospatialAnalysis" runat="server">
                <td>
                    <span><strong>Visuospatial Analysis</strong></span>
                </td>
                <td style="padding-left:25px;">
                    <asp:Label runat="server" ID="lblVisuospatialAnalysis"></asp:Label>
                </td>
            </tr>
            <tr id="trVisualMotorIntegration" runat="server">
                <td>
                    <span><strong>Visual Motor Integration</strong></span>
                </td>
                <td style="padding-left:25px;">
                    <asp:Label runat="server" ID="lblVisualMotorIntegration"></asp:Label>
                </td>
            </tr>
        </table>
        
        <div id="divHighLevelVisualSkillComments" runat="server">
            <br />
            <label>
                <span><strong>High Level Visual Skill Comments</strong></span><br />
                <asp:Label runat="server" ID="lblHighLevelVisualSkillComments"></asp:Label>
            </label>
            <br /><br />
        </div>
        
        
    </div>

</div>

<div id="divVisionAssessmentComments" runat="server">
    <hr />
    <label>
        <span><strong>Vision Assessment Comments</strong></span>
        <br /><br />
        <asp:Label runat="server" ID="lblVisionAssessmentComments"></asp:Label>
    </label>
    
</div>
