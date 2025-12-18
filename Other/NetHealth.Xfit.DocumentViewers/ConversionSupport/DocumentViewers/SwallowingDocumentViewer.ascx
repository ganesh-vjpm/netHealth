<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_SwallowingDocumentViewer" Codebehind="SwallowingDocumentViewer.ascx.cs" %>

<style>
    .viewerSwallowing .testedTable th {
        padding: 5px !important;
        text-align: center;
        background-color: #dcdcdc;
    }

    .viewerSwallowing .testedTable td {
        padding: 5px !important;
    }

    .viewerSwallowing .commentsDiv {
        padding-top: 5px !important;
        padding-bottom: 10px !important;
    }

    .viewerSwallowing .answerDiv {
        padding-top: 5px !important;
        padding-bottom: 5px !important;
    }

    .viewerSwallowing .subHeaderDiv {
        padding-top: 15px !important;
        font-weight: bold !important;
        font-size: 1.2em !important;
    }

    .viewerSwallowing .subDiv {
        padding: 0 1px 5px 15px !important;
    }
</style>

<div class="viewerSwallowing">
    <div id="divEvaluationType" runat="server">
        <h3>Swallowing Evaluation Type</h3>
        <div id="divClinicialDysphagiaEvaluation" runat="server">
            <span class="bold">Clinical Dysphagia Evaluation</span><br />
            <div id="divPositionExam" runat="server">
                <asp:Label ID="spnPositionExam" runat="server"></asp:Label>
            </div>
            <br />
        </div>
        <div id="divVideofluoroscopic" runat="server">
            <span class="bold">Videofluoroscopic Swallowing Study (MBSS)</span><br />
            <div id="divVideofluoroscopicTimeOut" runat="server">
                Was a time-out for an invasive procedure completed prior to the procedure?
            <asp:Label ID="lblVideofluoroscopicTimeOut" runat="server"></asp:Label>
            </div>
            <div id="divVideofluoroscopicProceduralPain" runat="server">
                Procedural Pain: 
            <asp:Label ID="lblVideofluoroscopicProceduralPain" runat="server"></asp:Label>
            </div>
            <div id="divVideofluoroscopicPostProceduralPain" runat="server">
                Post Procedural Pain: 
            <asp:Label ID="lblVideofluoroscopicPostProceduralPain" runat="server"></asp:Label>
            </div>
            <div id="divVideofluoroscopicTolerated" runat="server">
                Procedure was  
            <asp:Label ID="lblVideofluoroscopicTolerated" runat="server"></asp:Label>
            </div>
            <div id="divVideofluoroscopicTimeOutComments" runat="server">
                <span class="bold">Time-out Comments</span><br />
                <asp:Label ID="lblVideofluoroscopicTimeOutComments" runat="server"></asp:Label>
            </div>
            <div id="divPositionStudy" runat="server">
                <asp:Label ID="spnPositionStudy" runat="server"></asp:Label>
            </div>
        </div>
        <div id="divFlexibleEndoscopic" runat="server">
            <span class="bold">Flexible Endoscopic Evaluation of Swallowing (FEES)</span><br />
            <div id="divFlexibleEndoscopicTimeOut" runat="server">
                Was a time-out for an invasive procedure completed prior to the procedure?
            <asp:Label ID="lblFlexibleEndoscopicTimeOut" runat="server"></asp:Label>
            </div>
            <div id="divFlexibleEndoscopicProceduralPain" runat="server">
                Procedural Pain: 
            <asp:Label ID="lblFlexibleEndoscopicProceduralPain" runat="server"></asp:Label>
            </div>
            <div id="divFlexibleEndoscopicPostProceduralPain" runat="server">
                Post Procedural Pain: 
            <asp:Label ID="lblFlexibleEndoscopicPostProceduralPain" runat="server"></asp:Label>
            </div>
            <div id="divFlexibleEndoscopicTolerated" runat="server">
                Procedure was  
            <asp:Label ID="lblFlexibleEndoscopicTolerated" runat="server"></asp:Label>
            </div>
            <div id="divFlexibleEndoscopicTimeOutComments" runat="server">
                <span class="bold">Time-out Comments</span><br />
                <asp:Label ID="lblFlexibleEndoscopicTimeOutComments" runat="server"></asp:Label>
            </div>
            <div id="divScope" runat="server">
                Scope passed through 
            <asp:Label ID="lblScope" runat="server"></asp:Label>
            </div>
            <div id="divAnesthesia" runat="server">
                Anesthesia: 
            <asp:Label ID="lblAnesthesia" runat="server"></asp:Label>
                <div id="divAnesthesiaDetails" runat="server">
                    <div id="divAnesthesiaType" runat="server">
                        Type: 
                    <asp:Label ID="lblAnesthesiaType" runat="server"></asp:Label>
                    </div>
                    <div id="divAnesthesiaAdministered" runat="server">
                        Administered: 
                    <asp:Label ID="lblAnesthesiaAdministered" runat="server"></asp:Label>
                    </div>
                    <div id="divAnesthesiaNasalPassage" runat="server">
                        Nasal passage: 
                    <asp:Label ID="lblAnesthesiaNasalPassage" runat="server"></asp:Label>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <div id="divLiquids" runat="server">
        <h3>Liquids</h3>
    <div id="divLiquidsTbl" runat="server">
        <table class="testedTable" runat="server" id="tblLiquidTest">
            <tr>
                <th>Consistency</th>
                <th>Method</th>
                <th>Amount</th>
                <th>Scale Score</th>
                <th>Laryngeal</th>
                <th>Aspiration</th>
            </tr>
            <tr>
                <td>THIN</td>
                <td>
                    <asp:Label runat="server" ID="lblLiquidThinMethod"></asp:Label></td>
                <td>
                    <asp:Label runat="server" ID="lblLiquidThinAmount"></asp:Label></td>
                <td>
                    <asp:Label runat="server" ID="lblLiquidThinScore"></asp:Label></td>
                <td>
                    <asp:Label runat="server" ID="lblLiquidThinLaryngeal"></asp:Label></td>
                <td>
                    <asp:Label runat="server" ID="lblLiquidThinAspiration"></asp:Label></td>
            </tr>
            <tr>
                <td>NECTAR</td>
                <td>
                    <asp:Label runat="server" ID="lblLiquidNectarMethod"></asp:Label></td>
                <td>
                    <asp:Label runat="server" ID="lblLiquidNectarAmount"></asp:Label></td>
                <td>
                    <asp:Label runat="server" ID="lblLiquidNectarScore"></asp:Label></td>
                <td>
                    <asp:Label runat="server" ID="lblLiquidNectarLaryngeal"></asp:Label></td>
                <td>
                    <asp:Label runat="server" ID="lblLiquidNectarAspiration"></asp:Label></td>
            </tr>
            <tr>
                <td>HONEY</td>
                <td>
                    <asp:Label runat="server" ID="lblLiquidHoneyMethod"></asp:Label></td>
                <td>
                    <asp:Label runat="server" ID="lblLiquidHoneyAmount"></asp:Label></td>
                <td>
                    <asp:Label runat="server" ID="lblLiquidHoneyScore"></asp:Label></td>
                <td>
                    <asp:Label runat="server" ID="lblLiquidHoneyLaryngeal"></asp:Label></td>
                <td>
                    <asp:Label runat="server" ID="lblLiquidHoneyAspiration"></asp:Label></td>
            </tr>
            <tr>
                <td>PUDDING</td>
                <td>
                    <asp:Label runat="server" ID="lblLiquidPuddingMethod"></asp:Label></td>
                <td>
                    <asp:Label runat="server" ID="lblLiquidPuddingAmount"></asp:Label></td>
                <td>
                    <asp:Label runat="server" ID="lblLiquidPuddingScore"></asp:Label></td>
                <td>
                    <asp:Label runat="server" ID="lblLiquidPuddingLaryngeal"></asp:Label></td>
                <td>
                    <asp:Label runat="server" ID="lblLiquidPuddingAspiration"></asp:Label></td>
            </tr>
            <tr>
                <td>OTHER</td>
                <td>
                    <asp:Label runat="server" ID="lblLiquidOtherMethod"></asp:Label></td>
                <td>
                    <asp:Label runat="server" ID="lblLiquidOtherAmount"></asp:Label></td>
                <td>
                    <asp:Label runat="server" ID="lblLiquidOtherScore"></asp:Label></td>
                <td>
                    <asp:Label runat="server" ID="lblLiquidOtherLaryngeal"></asp:Label></td>
                <td>
                    <asp:Label runat="server" ID="lblLiquidOtherAspiration"></asp:Label></td>
            </tr>
        </table>
    </div>

    <div class="commentsDiv" id="divLiquidBehavioralReponseComments" runat="server">
        <span class="bold">Behavioral Response Comments</span><br />
        <asp:Label ID="lblLiquidBehavioralReponseComments" runat="server"></asp:Label>
    </div>

    <div id="divLiquidStrategiesAttemptedHdr" runat="server">
        <div class="subHeaderDiv">Strategies Attempted</div>
        <div class="subDiv">
        <div class="answerDiv" id="divLiquidStrategiesAttempted" runat="server">
            <span class="bold">Strategies Attempted: </span>
            <asp:Label ID="lblLiquidStrategiesAttempted" runat="server"></asp:Label>
        </div>
        <div class="commentsDiv" id="divLiquidStrategiesAttemptedComments" runat="server">
            <span class="bold">Strategies Attempted Comments</span><br />
            <asp:Label ID="lblLiquidStrategiesAttemptedComments" runat="server"></asp:Label>
        </div>
    </div>
    </div>

    <div id="divLiquidClinicalFindings" runat="server">
        <div class="subHeaderDiv">Clinical Findings</div>
        <div class="subDiv">
    <div id="divLiquidOralPhaseSection" runat="server">
        <div class="subHeaderDiv">Oral Phase</div>
        <div class="subDiv">
            <div class="answerDiv" id="divLiquidImpairmentsNoted" runat="server">
                <span class="bold">Impairments Noted: </span>
                <asp:Label ID="lblLiquidImpairmentsNoted" runat="server"></asp:Label>
            </div>

            <div class="answerDiv" id="divLiquidObservations" runat="server">
                <span class="bold">Observations: </span>
                <asp:Label ID="lblLiquidObservations" runat="server"></asp:Label>
            </div>
            <div class="commentsDiv" id="divLiquidOralPhaseComments" runat="server">
                <span class="bold">Oral Phase Comments</span><br />
                <asp:Label ID="lblLiquidOralPhaseComments" runat="server"></asp:Label>
            </div>
        </div>

    </div>

    <div id="divLiquidPharyngealPhaseSection" runat="server">
        <div class="subHeaderDiv">Pharyngeal Phase</div>
        <div class="subDiv">
            <div class="answerDiv" id="divLiquidInitiationofSwallow" runat="server">
                <span class="bold">Initiation of Swallow: </span>
                <asp:Label ID="lblLiquidInitiationofSwallow" runat="server"></asp:Label>
            </div>

            <div id="divLiquidLaryngealExcursion" runat="server">
                <span class="bold">Laryngeal Excursion: </span>
                <asp:Label ID="lblLiquidLaryngealExcursion" runat="server"></asp:Label>
                <br />
            </div>
            <div id="divLiquidVelopharyngealClosure" runat="server">
                <span class="bold">Velopharyngeal Closure/Coordination: </span>
                <asp:Label ID="lblLiquidVelopharyngealClosure" runat="server"></asp:Label>
                <br />
            </div>
            <div id="divLiquidVallecular" runat="server">
                <span class="bold">Vallecular: </span>
                <asp:Label ID="lblLiquidVallecular" runat="server"></asp:Label>
                <br />
            </div>
            <div id="divLiquidPyriformSinus" runat="server">
                <span class="bold">Pyriform Sinus: </span>
                <asp:Label ID="lblLiquidPyriformSinus" runat="server"></asp:Label>
                <br />
            </div>
            <div id="divLiquidCricopharyngealOpening" runat="server">
                <span class="bold">Cricopharyngeal Opening: </span>
                <asp:Label ID="lblLiquidCricopharyngealOpening" runat="server"></asp:Label>
                <br />
            </div>
            <div id="divLiquidPharyngealSqueeze" runat="server">
                <span class="bold">Pharyngeal Squeeze: </span>
                <asp:Label ID="lblLiquidPharyngealSqueeze" runat="server"></asp:Label>
                <br />
            </div>
            <div class="commentsDiv" id="divLiquidPharyngealPhaseComments" runat="server">
                <span class="bold">Initiation of Swallow Comments</span><br />
                <asp:Label ID="lblLiquidPharyngealPhaseComments" runat="server"></asp:Label>
            </div>
        </div>
    </div>

    <div id="divLiquidUpperEsophagealPhaseSection" runat="server">
        <div class="subHeaderDiv">Upper Esophageal Phase</div>
        <div class="subDiv">
            <div class="answerDiv" id="divLiquidUpperEsophagealPhase" runat="server">
                <span class="bold">Upper Esophageal Phase: </span>
                <asp:Label ID="lblLiquidUpperEsophagealPhase" runat="server"></asp:Label>
                <br />
            </div>
            <div id="divLiquidReflux" runat="server">
                <span class="bold">Reflux: </span>
                <asp:Label ID="lblLiquidReflux" runat="server"></asp:Label>
            </div>
            <div class="commentsDiv" id="divLiquidUpperEsophagealPhaseComments" runat="server">
                <span class="bold">Upper Esophageal Phase Comments</span><br />
                <asp:Label ID="lblLiquidUpperEsophagealPhaseComments" runat="server"></asp:Label>
            </div>
        </div>

    </div>
            </div>
    </div>

    <div class="commentsDiv" id="divSwallowingLiquidsComments" runat="server">
        <span class="bold">Swallowing Liquids Comments</span><br />
        <asp:Label ID="lblSwallowingLiquidsComments" runat="server"></asp:Label>
    </div>
    </div>


    <div id="divSolids" runat="server">
    <h3>Solids</h3>
    <div id="divSolidsTbl" runat="server">
        
        <table class="testedTable" runat="server" id="tblSolidTest">
            <tr>
                <th>Consistency</th>
                <th>Method</th>
                <th>Amount</th>
                <th>Scale Score</th>
                <th>Laryngeal</th>
                <th>Aspiration</th>
            </tr>
            <tr>
                <td>REGULAR</td>
                <td>
                    <asp:Label runat="server" ID="lblSolidRegularMethod"></asp:Label></td>
                <td>
                    <asp:Label runat="server" ID="lblSolidRegularAmount"></asp:Label></td>
                <td>
                    <asp:Label runat="server" ID="lblSolidRegularScore"></asp:Label></td>
                <td>
                    <asp:Label runat="server" ID="lblSolidRegularLaryngeal"></asp:Label></td>
                <td>
                    <asp:Label runat="server" ID="lblSolidRegularAspiration"></asp:Label></td>
            </tr>
            <tr>
                <td>MECHANICAL</td>
                <td>
                    <asp:Label runat="server" ID="lblSolidMechanicalMethod"></asp:Label></td>
                <td>
                    <asp:Label runat="server" ID="lblSolidMechanicalAmount"></asp:Label></td>
                <td>
                    <asp:Label runat="server" ID="lblSolidMechanicalScore"></asp:Label></td>
                <td>
                    <asp:Label runat="server" ID="lblSolidMechanicalLaryngeal"></asp:Label></td>
                <td>
                    <asp:Label runat="server" ID="lblSolidMechanicalAspiration"></asp:Label></td>
            </tr>
            <tr>
                <td>MECHANICAL SOFT</td>
                <td>
                    <asp:Label runat="server" ID="lblSolidMechanicalSoftMethod"></asp:Label></td>
                <td>
                    <asp:Label runat="server" ID="lblSolidMechanicalSoftAmount"></asp:Label></td>
                <td>
                    <asp:Label runat="server" ID="lblSolidMechanicalSoftScore"></asp:Label></td>
                <td>
                    <asp:Label runat="server" ID="lblSolidMechanicalSoftLaryngeal"></asp:Label></td>
                <td>
                    <asp:Label runat="server" ID="lblSolidMechanicalSoftAspiration"></asp:Label></td>
            </tr>
            <tr>
                <td>CHOPPED</td>
                <td>
                    <asp:Label runat="server" ID="lblSolidChoppedMethod"></asp:Label></td>
                <td>
                    <asp:Label runat="server" ID="lblSolidChoppedAmount"></asp:Label></td>
                <td>
                    <asp:Label runat="server" ID="lblSolidChoppedScore"></asp:Label></td>
                <td>
                    <asp:Label runat="server" ID="lblSolidChoppedLaryngeal"></asp:Label></td>
                <td>
                    <asp:Label runat="server" ID="lblSolidChoppedAspiration"></asp:Label></td>
            </tr>
            <tr>
                <td>MINCED</td>
                <td>
                    <asp:Label runat="server" ID="lblSolidMincedMethod"></asp:Label></td>
                <td>
                    <asp:Label runat="server" ID="lblSolidMincedAmount"></asp:Label></td>
                <td>
                    <asp:Label runat="server" ID="lblSolidMincedScore"></asp:Label></td>
                <td>
                    <asp:Label runat="server" ID="lblSolidMincedLaryngeal"></asp:Label></td>
                <td>
                    <asp:Label runat="server" ID="lblSolidMincedAspiration"></asp:Label></td>
            </tr>
            <tr>
                <td>PUREED</td>
                <td>
                    <asp:Label runat="server" ID="lblSolidPureedMethod"></asp:Label></td>
                <td>
                    <asp:Label runat="server" ID="lblSolidPureedAmount"></asp:Label></td>
                <td>
                    <asp:Label runat="server" ID="lblSolidPureedScore"></asp:Label></td>
                <td>
                    <asp:Label runat="server" ID="lblSolidPureedLaryngeal"></asp:Label></td>
                <td>
                    <asp:Label runat="server" ID="lblSolidPureedAspiration"></asp:Label></td>
            </tr>
            <tr>
                <td>OTHER</td>
                <td>
                    <asp:Label runat="server" ID="lblSolidOtherMethod"></asp:Label></td>
                <td>
                    <asp:Label runat="server" ID="lblSolidOtherAmount"></asp:Label></td>
                <td>
                    <asp:Label runat="server" ID="lblSolidOtherScore"></asp:Label></td>
                <td>
                    <asp:Label runat="server" ID="lblSolidOtherLaryngeal"></asp:Label></td>
                <td>
                    <asp:Label runat="server" ID="lblSolidOtherAspiration"></asp:Label></td>
            </tr>
        </table>
    </div>

    <div class="commentsDiv" id="divSolidBehavioralReponseComments" runat="server">
        <span class="bold">Behavioral Response Comments</span><br />
        <asp:Label ID="lblSolidBehavioralReponseComments" runat="server"></asp:Label>
    </div>

    <div id="divSolidStrategiesAttemptedHdr" runat="server">
        <div class="subHeaderDiv">Strategies Attempted</div>
        <div class="subDiv">
            <div class="answerDiv" id="divSolidStrategiesAttempted" runat="server">
            <span class="bold">Strategies Attempted: </span>
            <asp:Label ID="lblSolidStrategiesAttempted" runat="server"></asp:Label>
        </div>
        <div class="commentsDiv" id="divSolidStrategiesAttemptedComments" runat="server">
            <span class="bold">Strategies Attempted Comments</span><br />
            <asp:Label ID="lblSolidStrategiesAttemptedComments" runat="server"></asp:Label>
        </div>
        </div>
    </div>

    <div id="divSolidClinicalFindings" runat="server">
        <div class="subHeaderDiv">Clinical Findings</div>
        <div class="subDiv">
    <div id="divSolidOralPhaseSection" runat="server">
        <div class="subHeaderDiv">Oral Phase</div>
        <div class="subDiv">
            <div class="answerDiv" id="divSolidImpairmentsNoted" runat="server">
                <span class="bold">Impairments Noted: </span>
                <asp:Label ID="lblSolidImpairmentsNoted" runat="server"></asp:Label>
            </div>


            <div class="answerDiv" id="divSolidObservations" runat="server">
                <span class="bold">Observations: </span>
                <asp:Label ID="lblSolidObservations" runat="server"></asp:Label>
            </div>


            <div class="commentsDiv" id="divSolidOralPhaseComments" runat="server">
                <span class="bold">Oral Phase Comments</span><br />
                <asp:Label ID="lblSolidOralPhaseComments" runat="server"></asp:Label>
            </div>

        </div>

    </div>

    <div id="divSolidPharyngealPhaseSection" runat="server">
        <div class="subHeaderDiv">Pharyngeal Phase</div>
        <div class="subDiv">
            <div class="answerDiv" id="divSolidInitiationofSwallow" runat="server">
                <span class="bold">Initiation of Swallow: </span>
                <asp:Label ID="lblSolidInitiationofSwallow" runat="server"></asp:Label>
            </div>
            <div id="divSolidLaryngealExcursion" runat="server">
                <span class="bold">Laryngeal Excursion: </span>
                <asp:Label ID="lblSolidLaryngealExcursion" runat="server"></asp:Label>
                <br />
            </div>
            <div id="divSolidVelopharyngealClosure" runat="server">
                <span class="bold">Velopharyngeal Closure/Coordination: </span>
                <asp:Label ID="lblSolidVelopharyngealClosure" runat="server"></asp:Label>
                <br />
            </div>
            <div id="divSolidVallecular" runat="server">
                <span class="bold">Vallecular: </span>
                <asp:Label ID="lblSolidVallecular" runat="server"></asp:Label>
                <br />
            </div>
            <div id="divSolidPyriformSinus" runat="server">
                <span class="bold">Pyriform Sinus: </span>
                <asp:Label ID="lblSolidPyriformSinus" runat="server"></asp:Label>
                <br />
            </div>
            <div id="divSolidCricopharyngealOpening" runat="server">
                <span class="bold">Cricopharyngeal Opening: </span>
                <asp:Label ID="lblSolidCricopharyngealOpening" runat="server"></asp:Label>
                <br />
            </div>
            <div id="divSolidPharyngealSqueeze" runat="server">
                <span class="bold">Pharyngeal Squeeze: </span>
                <asp:Label ID="lblSolidPharyngealSqueeze" runat="server"></asp:Label>
                <br />
            </div>
            <div class="commentsDiv" id="divSolidPharyngealPhaseComments" runat="server">
                <span class="bold">Initiation of Swallow Comments</span><br />
                <asp:Label ID="lblSolidPharyngealPhaseComments" runat="server"></asp:Label>
            </div>

        </div>
    </div>


    <div id="divSolidUpperEsophagealPhaseSection" runat="server">
        <div class="subHeaderDiv">Upper Esophageal Phase</div>
        <div class="subDiv">
            <div class="answerDiv" id="divSolidUpperEsophagealPhase" runat="server">
                <span class="bold">Upper Esophageal Phase: </span>
                <asp:Label ID="lblSolidUpperEsophagealPhase" runat="server"></asp:Label>
                <br />
            </div>
            <div id="divSolidReflux" runat="server">
                <span class="bold">Reflux: </span>
                <asp:Label ID="lblSolidReflux" runat="server"></asp:Label>
            </div>
            <div class="commentsDiv" id="divSolidUpperEsophagealPhaseComments" runat="server">
                <span class="bold">Upper Esophageal Phase Comments</span><br />
                <asp:Label ID="lblSolidUpperEsophagealPhaseComments" runat="server"></asp:Label>
            </div>

        </div>
    </div>
            </div>
    </div>

    <div class="commentsDiv" id="divSwallowingSolidsComments" runat="server">
        <span class="bold">Swallowing Solids Comments</span><br />
        <asp:Label ID="lblSwallowingSolidsComments" runat="server"></asp:Label>
    </div>
    </div>

</div>
