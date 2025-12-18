<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_PediatricArticulationAndPhonologyDocumentViewer" Codebehind="PediatricArticulationAndPhonologyDocumentViewer.ascx.cs" %>
<style>
    div.answer{
        padding-left: 20px;
    }

    .tdBorder{
        border-top:1px solid !important;
        border-right:1px solid !important;
        text-align:left !important;
    }
</style>

<div id='divPediatricArticulationAndPhonology' runat=server>
    <div id="divArticulationFormalAssessment" runat="server">
        <h3 style="border-bottom: 1px solid #000000;">Articulation</h3>
        <div id="divFormalAssessment" runat="server">
            <table>
                <tr>
                    <td>
                        <b>Formal Assessment</b>
                    </td>
                </tr>
                <tr>
                    <td>
                        The <asp:Label ID="lblFormalAssessmentText" runat="server"></asp:Label> was administered to assess articulation of all English phonemes and determine the presence or absence of an underlying phonological disorder.
                    </td>
                </tr>
            </table>                       
        </div>
        <div id="divScoreSummary" runat="server">
            <br />
             <table class="oneuiFullWidth" style="border:1px solid;table-layout:fixed;border-collapse:collapse;" id="tblArticulationScoreSummary">
                <thead>
                    <tr>
                        <th class="alignC" colspan="2">Score Summary</th>
                    </tr>
                </thead>
                <tbody>
                    <tr id="trRawScore" runat="server">
                        <td style="border-top:1px solid;border-right:1px solid;">
                            <div>Raw Score</div>
                        </td>
                        <td style="border-top:1px solid;">
                            <asp:Label ID="lblRawScore" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trStandardScore" runat="server">
                        <td style="border-top:1px solid;border-right:1px solid;">
                            <div>Standard Score</div>
                        </td>
                        <td style="border-top:1px solid;">
                            <asp:Label ID="lblStandardScore" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trSSConfidenceLevel" runat="server">
                        <td style="border-top:1px solid;border-right:1px solid;">
                            <div>SS Confidence Level (95% Level)</div>
                        </td>
                        <td style="border-top:1px solid;">
                            <asp:Label ID="lblSSConfidenceLevel" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr id="trPercentile" runat="server">
                        <td style="border-top:1px solid;border-right:1px solid;">
                            <div>Percentile</div>
                        </td>
                        <td style="border-top:1px solid;">
                            <asp:Label ID="lblPercentile" runat="server"></asp:Label>
                        </td>
                    </tr>
                </tbody>
            </table>
        </div>
    </div>

    <div id="divErrorAnalysis" runat="server">
        <h3 style="border-bottom: 1px solid #000000;">Error Analysis</h3>
        <div id="divDevelopmentallyAppropriateErrorPatterns" runat="server">
            <div style="margin-top:10px !important;"><b>Developmentally Appropriate Error Patterns</b></div>
            <table class="oneuiFullWidth" style="border:1px solid;table-layout:fixed;border-collapse:collapse;padding-top:10px !important;"> 
                <tr>
                    <th class="tdBorder">
                        Word Position
                    </th>
                    <th class="tdBorder">
                        Production Error
                    </th>
                    <th class="tdBorder">
                        Target  Word    
                    </th>   
                    <th class="tdBorder">
                        Expected Age of Acquisition
                    </th>
                </tr>
                 <asp:Repeater runat="server" ID="rptDevelopmentallyAppropriateErrorPatterns" OnItemDataBound="rptDevelopmentallyAppropriateErrorPatterns_OnItemDataBound">
                    <ItemTemplate>
                        <tr>
                            <td class="tdBorder">
                                <asp:Label ID="lblWordPosition" runat="server"></asp:Label>
                            </td>
                            <td class="tdBorder">
                                <asp:Label ID="lblProductionError" runat="server"></asp:Label>
                            </td>
                            <td class="tdBorder">
                                <asp:Label ID="lblTargetWord" runat="server"></asp:Label>
                            </td>
                            <td class="tdBorder">
                                <asp:Label ID="lblExpectedAgeOfAcquisition" runat="server"></asp:Label>
                            </td>
                        </tr>
                    </ItemTemplate>
                </asp:Repeater>                  
            </table>
        </div>
        <div runat="server" id="divDevelopmentallyAppropriateComments"><br />
            <b>Developmentally Appropriate Error Patterns Comments</b><br />
            <asp:Label ID="lblDevelopmentallyAppropriateComments" runat="server"></asp:Label>
        </div>
        <div id="divDialecticallyAppropriatePatterns" runat="server">
            <div style="margin-top:10px !important;"><b>Dialectically Appropriate Articulation Patterns</b></div>
            <table class="oneuiFullWidth" style="border:1px solid;table-layout:fixed;border-collapse:collapse;padding-top:10px !important;"> 
                <tr>
                    <th class="tdBorder">
                        Word Position
                    </th>
                    <th class="tdBorder">
                        Production Pattern
                    </th>
                    <th class="tdBorder">
                        Target  Word    
                    </th>   
                </tr>
                 <asp:Repeater runat="server" ID="rptDialecticallyAppropriatePatterns" OnItemDataBound="rptDialecticallyAppropriatePatterns_OnItemDataBound">
                    <ItemTemplate>
                        <tr>
                            <td class="tdBorder">
                                <asp:Label ID="lblWordPosition" runat="server"></asp:Label>
                            </td>
                            <td class="tdBorder">
                                <asp:Label ID="lblProductionPattern" runat="server"></asp:Label>
                            </td>
                            <td class="tdBorder">
                                <asp:Label ID="lblTargetWord" runat="server"></asp:Label>
                            </td>
                        </tr>
                    </ItemTemplate>
                </asp:Repeater>                  
            </table>
        </div>
        <div runat="server" id="divDialecticallyAppropriateComments"><br />
            <b>Dialectically Appropriate Articulation Patterns Comments</b><br />
            <asp:Label ID="lblDialecticallyAppropriateComments" runat="server"></asp:Label>
        </div>
        <div id="divDevelopmentallyInappropriatePatterns" runat="server">
            <div style="margin-top:10px !important;"><b>Developmentally Inappropriate Error Patterns</b></div>
            <table class="oneuiFullWidth" style="border:1px solid;table-layout:fixed;border-collapse:collapse;padding-top:10px !important;"> 
                <tr>
                    <th class="tdBorder">
                        Word Position
                    </th>
                    <th class="tdBorder">
                        Production Error
                    </th>
                    <th class="tdBorder">
                        Target  Word    
                    </th>   
                     <th class="tdBorder">
                       Expected Age of Acquisition  
                    </th> 
                     <th class="tdBorder">
                        Stimulability  
                    </th> 
                </tr>
                 <asp:Repeater runat="server" ID="rptDevelopmentallyInappropriatePatterns" OnItemDataBound="rptDevelopmentallyInappropriatePatterns_OnItemDataBound">
                    <ItemTemplate>
                        <tr>
                            <td class="tdBorder">
                                <asp:Label ID="lblWordPosition" runat="server"></asp:Label>
                            </td>
                            <td class="tdBorder">
                                <asp:Label ID="lblProductionError" runat="server"></asp:Label>
                            </td>
                            <td class="tdBorder">
                                <asp:Label ID="lblTargetWord" runat="server"></asp:Label>
                            </td>
                            <td class="tdBorder">
                                <asp:Label ID="lblExpectedAgeOfAcquisition" runat="server"></asp:Label>
                            </td>
                            <td class="tdBorder">
                                <asp:Label ID="lblStimulability" runat="server"></asp:Label>
                            </td>
                        </tr>
                    </ItemTemplate>
                </asp:Repeater>                  
            </table>
        </div>
        <div runat="server" id="divDevelopmentallyInappropriateComments"><br />
            <b>Developmentally Inappropriate Error Patterns Comments</b><br />
            <asp:Label ID="lblDevelopmentallyInappropriateComments" runat="server"></asp:Label>
        </div>
         <div id="divPhoneticInventory" runat="server">
            <div style="margin-top:10px !important;"><b>Phonetic Inventory</b></div>
            <table class="oneuiFullWidth" style="border:1px solid;table-layout:fixed;border-collapse:collapse;padding-top:10px !important;"> 
                <tr>
                    <th class="tdBorder">
                        Word Position
                    </th>
                    <th class="tdBorder">
                        Phoneme
                    </th> 
                </tr>
                <tr>
                    <td class="tdBorder">
                        Initial
                    </td>
                    <td class="tdBorder">
                        <asp:Label ID="lblPhoneticInventoryInitial" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td class="tdBorder">
                        Medial
                    </td>
                    <td class="tdBorder">
                        <asp:Label ID="lblPhoneticInventoryMedial" runat="server"></asp:Label>
                    </td>
                </tr>  
                <tr>
                    <td class="tdBorder">
                        Final
                    </td>
                    <td class="tdBorder">
                        <asp:Label ID="lblPhoneticInventoryFinal" runat="server"></asp:Label>
                    </td>
                </tr>                   
            </table>
        </div>
        <div runat="server" id="divPhoneticInventoryComments"><br />
            <b>Phonetic Inventory Comments</b><br />
            <asp:Label ID="lblPhoneticInventoryComments" runat="server"></asp:Label>
        </div>
        <div id="divPhonologicalProcesses" runat="server">
            <div style="margin-top:10px !important;"><b>Phonological Processes Present</b></div>
            <table class="oneuiFullWidth" style="border:1px solid;table-layout:fixed;border-collapse:collapse;padding-top:10px !important;"> 
                <tr>
                    <th class="tdBorder">
                        Typical Phonological Processes Characteristic of Normal Speech Development Present
                    </th>
                    <th class="tdBorder">
                        Phonological Process Persists Beyond Expected Age of Resolution
                    </th> 
                </tr>
                 <asp:Repeater runat="server" ID="rptPhonologicalProcessesPresent" OnItemDataBound="rptPhonologicalProcessesPresent_OnItemDataBound">
                    <ItemTemplate>
                        <tr>
                            <td class="tdBorder">
                                <asp:Label ID="lblPhonologicalProcessesNormalSpeechDevelopment" runat="server"></asp:Label>
                            </td>
                            <td class="tdBorder">
                                <asp:Label ID="lblPhonologicalProcessesPersistsBeyondExpectedAge" runat="server"></asp:Label>
                            </td>
                        </tr>
                    </ItemTemplate>
                </asp:Repeater>                  
            </table>
        </div>
        <div id="divAtypicalPhonologicalProcesses" runat="server"><br />
            <table class="oneuiFullWidth" style="border:1px solid;table-layout:fixed;border-collapse:collapse;padding-top:10px !important;">
                <tr>
                    <th colspan="3">
                        Atypical Phonological Processes Not Characteristic of Normal Speech Development Present
                    </th>
                </tr>
                <tr>
                    <td class="tdBorder" colspan="2">
                        Deletion of Initial Consonants
                    </td>
                    <td class="tdBorder">
                        <asp:Label ID="lblDeletionOfInitialConsonants" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td class="tdBorder" colspan="2">
                        Glottal Replacement
                    </td>
                    <td class="tdBorder">
                        <asp:Label ID="lblGlottalReplacement" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td class="tdBorder" colspan="2">
                        Backing (to Velars)
                    </td>
                    <td class="tdBorder">
                        <asp:Label ID="lblBackingToVelars" runat="server"></asp:Label>
                    </td>
                </tr>
            </table>
        </div>
        <div runat="server" id="divPhonologicalProcessesComments"><br />
             <b>Phonological Processes Present Comments</b><br />
        <asp:Label ID="lblPhonologicalProcessesComments" runat="server"></asp:Label>
        </div>
    </div><!-- end second section -->

    <div id="divImpactCompensationsReducedSpeechIntelligibilityMain" runat="server"><br />
        <h3 style="border-bottom: 1px solid #000000;">Impact of/Compensations for Reduced Speech Intelligibility</h3>
        <div id="divImpactCompensationsReducedSpeechIntelligibility" runat="server">       
            <table>
                <asp:Repeater runat="server" ID="rptImpactCompensationsReducedSpeechIntelligibility" OnItemDataBound="rptImpactCompensationsReducedSpeechIntelligibility_OnItemDataBound">
                    <ItemTemplate>
                        <tr>
                            <td style="padding-left:20px;">
                                <asp:Label runat="server" ID="lblImpactCompensationsReducedSpeechIntelligibilityText"></asp:Label>
                            </td>
                        </tr>
                    </ItemTemplate>
                </asp:Repeater>
            </table>  
        </div>
         <div id='divImpactCompensationsReducedSpeechIntelligibilityComment' runat='server'><br />
            <span class="bold">
                Impact of/Compensations for Reduced Speech Intelligibility Comments
            </span>
            <div class="answer">
                <asp:Label ID='lblImpactCompensationsReducedSpeechIntelligibilityComment' runat='server'></asp:Label>
            </div>   
        </div>      
    </div>
    
</div>