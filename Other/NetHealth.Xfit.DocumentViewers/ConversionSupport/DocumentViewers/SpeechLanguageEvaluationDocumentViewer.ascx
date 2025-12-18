<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="SpeechLanguageEvaluationDocumentViewer.ascx.cs" Inherits="WebApplication.DocumentViewers.SpeechLanguageEvaluationDocumentViewer" %>
<style type="text/css">
    dt.sectionTitle {
        border-bottom: 1px solid #DDD;
        margin-top: 15px;
        margin-bottom: 5px;
        font-size: 16px;
    }

    .speechLanguageEvaluation dt {
        font-weight: bold;
    }
</style>

<div class="speechLanguageEvaluation">
    <dl>
        <!------------------------------------Oral Mech Old---------------------------------------------------->
        <dt id="divOralMechExam" class="sectionTitle" runat="server">Oral Mech Exam</dt>

        <dt id="divOEUnremarkable" runat="server">Oral Exam is Unremarkable</dt>
        <dd>
            <asp:Label ID="lblOEUnremarkable" runat="server"></asp:Label>
        </dd>

        <dt id="divLabialROMStrCoord" runat="server">Labial ROM/Strength/Coordination</dt>
        <dd>
            <asp:Label ID="lblLabialROMStrCoord" runat="server"></asp:Label>
        </dd>

        <dt id="divLingualROMStrCoord" runat="server">Lingual ROM/Strength/Coordination</dt>
        <dd>
            <asp:Label ID="lblLingualROMStrCoord" runat="server"></asp:Label>
        </dd>

        <dt id="divVelarROMStrCoord" runat="server">Velar ROM/Strength/Coordination</dt>
        <dd>
            <asp:Label ID="lblVelarROMStrCoord" runat="server"></asp:Label>
        </dd>

        <%--   Oral Mech Exam - NEW--%>
         <dt id="DtOralMechExamIsUnremarkable" runat="server">Oral mech exam is unremarkable.</dt>
        <dd>
            <asp:Label ID="lblOralMechExamIsUnremarkable" runat="server"></asp:Label>
        </dd>
       
       <dt id="trFacialSymmetry" runat="server">Facial Symmetry</dt>
        <dd><asp:Label ID="lblFacialSymmetry" runat="server"></asp:Label>        </dd>
        
        <dt id="trLabialIntact" runat="server">Labial ROM/Strength/Coordination intact.</dt>
        <dd><asp:Label ID="lblLabialIntact" runat="server"></asp:Label></dd>
        
        <dt id="trLabialRom" runat="server">Labial ROM</dt>
        <dd><asp:Label ID="lblLabialRom" runat="server"></asp:Label></dd>
    
        <dt id="trLabialStrength" runat="server">Labial Strength</dt>
        <dd><asp:Label ID="lblLabialStrength" runat="server"></asp:Label></dd>
       
        <dt id="trLabialCoordination" runat="server">Labial Coordination</dt>
        <dd><asp:Label ID="lblLabialCoordination" runat="server"></asp:Label></dd>
      
         <dt id="trNaturalDentitionIntact" runat="server">Natural Dentition Intact</dt>
         <dd><asp:Label ID="lblNaturalDentitionIntact" runat="server"></asp:Label></dd>
        
         <dt id="trNaturalDentition" runat="server">Natural Dentition</dt>
         <dd><asp:Label ID="lblNaturalDentiton" runat="server"></asp:Label></dd>
         <dt id="trLingualIntact" runat="server">Lingual ROM/Strength/Coordination intact.</dt>
         <dd> <asp:Label ID="lblLingualIntact" runat="server"></asp:Label></dd>
        
         <dt id="trLingualRom" runat="server">Lingual ROM</dt>
         <dd> <asp:Label ID="lblLingualRom" runat="server"></asp:Label></dd>
        
        <dt id="trLingualStrength" runat="server">Lingual Strength</dt>
        <dd><asp:Label ID="lblLingualStrength" runat="server"></asp:Label></dd>
        
        <dt id="trLingualCoordination" runat="server">Lingual Coordination</dt>
        <dd><asp:Label ID="lblLingualCoordination" runat="server"></asp:Label></dd>
        
        <dt id="trVelarFunctionIntact" runat="server">Velar function intact. </dt>
        <dd> <asp:Label ID="lblVelarFunctionIntact" runat="server"></asp:Label></dd>
       
        <dt id="trVelarElevation" runat="server">Velar Elevation</dt>
        <dd> <asp:Label ID="lblVelarElevation" runat="server"></asp:Label></dd>
      
        <dt id="trVocalQualityWFL" runat="server">Vocal Quality is WFL</dt>
        <dd><asp:Label ID="lblVocalQualityWFL" runat="server"></asp:Label></dd>
        
        <dt id="trVocalQuality" runat="server">Vocal Quality</dt>  
        <dd><asp:Label ID="lblVocalQuality" runat="server"></asp:Label></dd>
                     
       <dt id="divOralMechComments" runat="server">Oral Mech Exam Comments</dt>
        <dd>
            <asp:Label ID="lblOralMechComments" runat="server"></asp:Label>
        </dd>

        <!------------------------------------Motor Speech---------------------------------------------------->
        <dt id="divMotorSpeechExam" class="sectionTitle" runat="server">Motor Speech Exam</dt>
        <dt id="divIntelligibilityNormal" runat="server">Motor speech exam and intelligibility are WFL.</dt>

        <dd>
            <asp:Label ID="lblIntelligibilityNormal" runat="server"></asp:Label>
        </dd>

        <dt id="divRespirationWFL" runat="server">Respiration WFL</dt>
        <dd>
            <asp:Label ID="lblRespirationWFL" runat="server"></asp:Label>
            <asp:Label ID="lblRespirationComments" runat="server"></asp:Label>
        </dd>

        <dt id="divPhonationWFL" runat="server">Phonation: WFL</dt>
        <dd>
            <asp:Label ID="lblPhonationWFL" runat="server"></asp:Label>
            <asp:Label ID="lblPhonationComments" runat="server"></asp:Label>
        </dd>

        <dt id="divResonanceWFL" runat="server">Resonance: WFL</dt>
        <dd>
            <asp:Label ID="lblResonanceWFL" runat="server"></asp:Label>
            <asp:Label ID="lblResonanceComments" runat="server"></asp:Label>
        </dd>

        <dt id="divArticulationWFL" runat="server">Articulation: WFL</dt>
        <dd>
            <asp:Label ID="lblArticulationWFL" runat="server"></asp:Label>
            <asp:Label ID="lblArticulationComments" runat="server"></asp:Label>
        </dd>

        <dt id="divProsodyWFL" runat="server">Prosody: WFL</dt>
        <dd>
            <asp:Label ID="lblProsodyWFL" runat="server"></asp:Label>
            <asp:Label ID="lblProsodyComments" runat="server"></asp:Label>
        </dd>

        <dt id="divSpeechIntelligibilityWFL" runat="server">Speech Intelligibility: WFL</dt>
        <dd>
            <asp:Label ID="lblSpeechIntelligibilityWFL" runat="server"></asp:Label>
            <asp:Label ID="lblSpeechIntelligibilityComments" runat="server"></asp:Label>
        </dd>

        <dt id="divDysarthriaType" runat="server">Dysarthria Type </dt>
        <dd>
            <asp:Label ID="lblDysarthriaType" runat="server"></asp:Label>
        </dd>

        <dt id="divApraxiaCharacterizedBy" runat="server">Apraxia characterized by </dt>
        <dd>
            <asp:Label ID="lblApraxiaCharacterizedBy" runat="server"></asp:Label>
        </dd>

        <dt id="divOralAgility" runat="server">Oral Agility: Diadochokinetic Rates</dt>
        <dd>
            <asp:Label ID="lblOralAgility" runat="server"></asp:Label>
        </dd>
        <dt id="DtOralAgilityComments" runat="server">Oral Agility Comments</dt>
        <dd>
            <asp:Label ID="lblOralAgilityComments" runat="server"></asp:Label>
        </dd>
        <dt id="divMotorSpeechExamComments" runat="server">Motor Speech Exam comments </dt>
        <dd>
            <asp:Label ID="lblMotorSpeechExamComments" runat="server"></asp:Label>
        </dd>

        <!------------------------------------Expressive Language---------------------------------------------------->
        <dt id="divExpressiveLanguage" class="sectionTitle" runat="server">Expressive Language</dt>
        <dt id="divVerbalExpressionWFL" runat="server">Verbal Expression is WFL.</dt>
        <dd>
            <asp:Label ID="lblVerbalExpressionWFL" runat="server"></asp:Label>
            <asp:Label ID="lblVerbalExpressionWFLComments" runat="server"></asp:Label>
        </dd>
        <dt id="divExpressiveLanguageImpaimentRating" runat="server">Impairment Rating </dt>
        <dd>
            <asp:Label ID="lblExpressiveLanguageImpairmentRating" runat="server"></asp:Label>
        </dd>

        <dt id="divVerbalExpressionStrengths" runat="server">Verbal Expression Strengths </dt>
        <dd>
            <asp:Label ID="lblVerbalExpressionStrengths" runat="server"></asp:Label>
        </dd>

        <dt id="divVerbalExpressionWeaknesses" runat="server">Verbal Expression Weaknesses </dt>
        <dd>
            <asp:Label ID="lblVerbalExpressionWeaknesses" runat="server"></asp:Label>
        </dd>

        <dt id="divExpressivePointOfBreakdown" runat="server">Point of breakdown </dt>
        <dd>
            <asp:Label ID="lblExpressivePointOfBreakdown" runat="server"></asp:Label>
        </dd>

        <dt id="divParaphasicErrors" runat="server">Paraphasic Errors </dt>
        <dd>
            <asp:Label ID="lblParaphasicErrors" runat="server"></asp:Label>
        </dd>

        <dt id="divExpressiveResponseToCues" runat="server">Responsive to cues </dt>
        <dd>
            <asp:Label ID="lblExpressiveResponseToCues" runat="server"></asp:Label>
            <asp:Label ID="lblExpressiveResponseToCuesComments" runat="server"></asp:Label>
        </dd>

        <dt id="divCommunicativeEffectiveness" runat="server">Communicative Effectiveness </dt>
        <dd>
            <asp:Label ID="lblCommunicativeEffectiveness" runat="server"></asp:Label>
        </dd>

        <dt id="divWrittenExpressionWFL" runat="server">Written Expression is WFL.</dt>
        <dd>
            <asp:Label ID="lblWrittenExpressionWFL" runat="server"></asp:Label>
            <asp:Label ID="lblWrittenExpressionWFLComments" runat="server"></asp:Label>
        </dd>
         <dt id="DtWrittenImpairmentRating" runat="server">Impairment Rating </dt>
        <dd>
            <asp:Label ID="lblWrittenImpairmentRating" runat="server"></asp:Label>
        </dd>

        <dt id="DtWrittenExpressionStrength" runat="server">Written Expression Strengths</dt>
        <dd>
            <asp:Label ID="lblWrittenExpressionStrength" runat="server"></asp:Label>
        </dd>

        <dt id="DtWrittenExpressionWeakness" runat="server">Written Expression Weaknesses </dt>
        <dd>
            <asp:Label ID="lblWrittenExpressionWeakness" runat="server"></asp:Label>
        </dd>

        <dt id="DtWrittenParaphasicErrors" runat="server">Paraphasic Errors </dt>
        <dd>
            <asp:Label ID="lblWrittenParaphasicErrors" runat="server"></asp:Label>
        </dd>

        <dt id="DtWrittenResponsiveToCues" runat="server">Responsive to cues </dt>
        <dd>
            <asp:Label ID="lblWrittenResponsiveToCues" runat="server"></asp:Label>
            <asp:Label ID="lblWrittenResponsiveToCuesComments" runat="server"></asp:Label>
        </dd>

        <dt id="DtWrittenCommunicationEffectiveness" runat="server">Communicative Effectiveness </dt>
        <dd>
            <asp:Label ID="lblWrittenCommunicationEffectiveness" runat="server"></asp:Label>
        </dd>
        <dt id="DtPrimaryMeansExpressiveCommunication" runat="server">Primary Means of Expressive Communication </dt>
        <dd>
            <asp:Label ID="lblPrimaryMeansExpressiveCommunication" runat="server"></asp:Label>
        </dd>

        <dt id="divExpressiveLanguageComments" runat="server">Expressive Language Comments </dt>
        <dd>
            <asp:Label ID="lblExpressiveLanguageComments" runat="server"></asp:Label>
        </dd>


        <!------------------------------------Receptive Language---------------------------------------------------->
        <dt id="divReceptiveLanguage" class="sectionTitle" runat="server">Receptive Language</dt>
        <dt id="divAuditoryComprehensionWFL" runat="server">Auditory Comprehension is WFL.</dt>
        <dd>
            <asp:Label ID="lblAuditoryComprehensionWFL" runat="server"></asp:Label>
        </dd>
        <%--Audible--%>
        <dt id="divReceptiveLanguageImpairmentRating" runat="server">Impairment Rating </dt>
        <dd>
            <asp:Label ID="lblReceptiveLanguageImpairmentRating" runat="server"></asp:Label>
        </dd>

        <dt id="divAuditoryCompStrengths" runat="server">Auditory Comprehension strengths </dt>
        <dd>
            <asp:Label ID="lblAuditoryCompStrengths" runat="server"></asp:Label>
        </dd>

        <dt id="divAuditoryCompWeaknesses" runat="server">Auditory Comprehension weaknesses </dt>
        <dd>
            <asp:Label ID="lblAuditoryCompWeaknesses" runat="server"></asp:Label>
        </dd>

        <dt id="divReceptivePointOfBreakdown" runat="server">Point of Breakdown </dt>
        <dd>
            <asp:Label ID="lblReceptivePointOfBreakdown" runat="server"></asp:Label>
        </dd>

        <dt id="divReceptiveResponsiveToCues" runat="server">Responsive to cues </dt>
        <dd>
            <asp:Label ID="lblReceptiveResponsiveToCues" runat="server"></asp:Label>
            <asp:Label ID="lblReceptiveResponseToCuesComments" runat="server"></asp:Label>
        </dd>

        <dt id="divReadingComprehension" runat="server">Reading Comprehension is WFL. </dt>
        <dd>
            <asp:Label ID="lblReadingComprehension" runat="server"></asp:Label>
            <asp:Label ID="lblReadingComprehensionComments" runat="server"></asp:Label>
        </dd>
        <!--Reading comprehension -->
        <dt id="DtReadingImpairmentRating" runat="server">Impairment Rating </dt>
        <dd>
            <asp:Label ID="lblReadingImpairmentRating" runat="server"></asp:Label>
        </dd>

        <dt id="DtReadingStrength" runat="server">Reading Comprehension strengths </dt>
        <dd>
            <asp:Label ID="lblReadingStrength" runat="server"></asp:Label>
        </dd>

        <dt id="DtReadingWeakness" runat="server">Reading Comprehension weaknesses </dt>
        <dd>
            <asp:Label ID="lblReadingWeakness" runat="server"></asp:Label>
        </dd>
        <dt id="DtReadingResponsiveToCues" runat="server">Responsive to cues </dt>
        <dd>
            <asp:Label ID="lblReadingResponsiveToCues" runat="server"></asp:Label>
            <asp:Label ID="lblReadingResponsiveToCuesComments" runat="server"></asp:Label>
        </dd>
        <dt id="divReceptiveLanguageComments" runat="server">Receptive Language Comments </dt>
        <dd>
            <asp:Label ID="lblReceptiveLanguageComments" runat="server"></asp:Label>
        </dd>


        <!------------------------------------Notes---------------------------------------------------->
        <dt id="divNotes" runat="server"></dt>
        <dd>
            <asp:Label ID="lblNotes" runat="server"></asp:Label>
        </dd>

    </dl>
</div>
