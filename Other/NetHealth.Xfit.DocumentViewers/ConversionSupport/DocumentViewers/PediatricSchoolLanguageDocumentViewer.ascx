<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_PediatricSchoolLanguageDocumentViewer" Codebehind="PediatricSchoolLanguageDocumentViewer.ascx.cs" %>
<%@ Register Src="~/UserControls/StandardizedTestsViewer.ascx" TagPrefix="WoundExpert" TagName="StandardizedTestsViewer" %>

<style>
    div.answer{
        padding-left: 20px;
    }
    .title {
        font-weight: bold;
        display: block;
    }
</style>

<div id='divPediatricSchoolLanguage' runat=server>
    
    <h2>Preschool/School Age Language</h2>
    <h3>Expressive Communication Skills</h3>
    <div id="divExpressiveReportObservations" runat="server">
        <h3>Subjective Report/Observations</h3>
    </div>

    <div id="divReporter" style="padding-bottom:10px;" runat="server">
        <span class="bold">
            Reporter
        </span>
        <div class="answer">
                <asp:Label ID='lblReporter' runat='server'></asp:Label>
        </div>
    </div>

    <div id='divPrimaryMeansOfCommunication' runat='server'>
        <table>
            <tr>
                <td class="bold">
                    Primary Means of Communication
                </td>
            </tr>
           <asp:Repeater runat="server" ID="rptPrimaryMeansOfCommunication" OnItemDataBound="rptPrimaryMeansOfCommunication_OnItemDataBound">
                <ItemTemplate>
                    <tr>
                        <td style="padding-left:20px;">
                            <span>&#149;&nbsp;&nbsp;&nbsp;</span>
                            <asp:Label runat="server" ID="lblPrimaryMeansOfCommunicationText"></asp:Label>
                        </td>
                    </tr>
                </ItemTemplate>
            </asp:Repeater>
        </table>
    </div>  

   
    <div id='divPrimaryMeansOfCommunicationComment' runat='server'>
        <span class="bold">
                    Primary Means of Communication Comments
        </span>
        <div class="answer">
            <asp:Label ID='lblPrimaryMeansOfCommunicationComment' runat='server'></asp:Label>
        </div>   
    </div>   
    <br />

    <div id='divAugmentativeCommunication' runat='server'>
        <table style="width: 100%;">
            <tr>
                <td class="bold">
                    Augmentative Communication
                </td>
            </tr>
            <asp:Repeater runat="server" ID="rptAugmentativeCommunication" OnItemDataBound="rptAugmentativeCommunication_OnItemDataBound">
                <ItemTemplate>
                    <tr>
                        <td style="padding-left:20px;">
                            <span>&#149;&nbsp;&nbsp;&nbsp;</span>
                            <asp:Label runat="server" ID="lblAugmentativeCommunicationText"></asp:Label>
                        </td>
                    </tr>
                </ItemTemplate>
            </asp:Repeater>
        </table>
    </div>   
    
    <div id='divAugmentativeCommunicationComment' runat='server'>
        <span class="bold">Augmentative Communication Comments</span> 
        <div class="answer">
            <asp:Label ID='lblAugmentativeCommunicationComment' runat='server'></asp:Label>
        </div>  
    </div>
    <br />

    <div id='divPlayStageObservedReported' runat='server'>
        <table style="width: 100%;">
            <tr>
                <td class="bold">
                   Play Stage Observed/Reported
                </td>
            </tr>
            <asp:Repeater runat="server" ID="rptPlayStageObservedReported" OnItemDataBound="rptPlayStageObservedReported_OnItemDataBound">
                <ItemTemplate>
                    <tr>
                        <td style="padding-left:20px;">
                            <span>&#149;&nbsp;&nbsp;&nbsp;</span>
                           <asp:Label ID='lblPlayStageObservedReportedText' runat='server'></asp:Label>
                        </td>
                    </tr>
                </ItemTemplate>
            </asp:Repeater>
        </table>       
    </div>   
    
    <div id='divPlayStageObservedReportedComment' runat='server'>
         <span class="bold">Play Stage Observed/Reported Comments</span> 
        <div class="answer">
            <asp:Label ID='lblPlayStageObservedReportedComment' runat='server'></asp:Label>
        </div>
    </div> 

    
    <div id="divExpressiveObjective" runat="server">
        <h3>Objective</h3>
    </div>


 <div id="divEarlySoundMeetAndNotMeet" runat="server"><br />
     <span class="bold">Early Sound Development Observed</span> 
     <div class="answer">
     <table id="EarlySoundMeetAndNotMeet" runat="server" width="100%">
         
        <tr>
        <td id="tdMeets" style="width: 50%; vertical-align: bottom;" runat="server">
            <span class="title">Meets Developmental Expectation
            </span>
        </td>
        <td id="tdDoesNotMeets" style="width: 50%; vertical-align: bottom;" runat="server">
            <span class="title">Does Not Meet Developmental Expectations
            </span>
        </td>

        </tr>
         
         <tr>
             <td>
                                         
                <asp:Repeater runat="server" ID="rptEarlySoundMeetsDevelopmentalExpectations" OnItemDataBound="rptEarlySoundMeetsDevelopmentalExpectations_OnItemDataBound">
                    <HeaderTemplate>
                        <div class="cg">
                            <table style="width: 100%" class="details cgBodyNoBG vtAllTD">
                    </HeaderTemplate>
                    <ItemTemplate>                        
                        <tr id="trEarlySoundMeets" runat="server">
                            <td>
                                <span>&#149;&nbsp;&nbsp;&nbsp;</span>
                            </td>
                            <td>
                                <span>
                                    <asp:Label ID="lblEarlySoundMeetsDevelopmentalExpectationsText" runat="server"></asp:Label></span>                                
                            </td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate>
                        </table>
                    </div>
                    </FooterTemplate>
                </asp:Repeater>                 
                 
             </td>
             
             <td>
                                         
                <asp:Repeater runat="server" ID="rptEarlySoundDoesNotMeetDevelopmentalExpectations" OnItemDataBound="rptEarlySoundDoesNotMeetDevelopmentalExpectations_OnItemDataBound">
                    <HeaderTemplate>
                        <div class="cg">
                            <table style="width: 100%" class="details cgBodyNoBG vtAllTD">
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr id="trEarlySoundDoesNotMeet" runat="server">
                            <td>
                                <span>&#149;&nbsp;&nbsp;&nbsp;</span>
                            </td>
                            <td>
                                <span>
                                    <asp:Label ID="lblEarlySoundDoesNotMeetDevelopmentalExpectationsText" runat="server"></asp:Label></span>                                
                            </td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate>
                        </table>
                    </div>
                    </FooterTemplate>
                </asp:Repeater>                 
                 
             </td>
         </tr>
     </table>
     </div>
 </div>    

<div id='divEarlySoundObservedComment' runat='server'>
    <span class="bold">Early Sound Development Observed Comments</span>
    <div class="answer">
        <asp:Label ID='lblEarlySoundObservedComment' runat='server'></asp:Label>
    </div>
</div>
 <div id="divVocabularyDevelopmentalExpectationsMeetAndNotMeet" runat="server"><br />
     <span class="bold">Expressive Vocabulary Observed</span> 
     <div class="answer">
     <table id="VocabularyMeetAndNotMeet" runat="server" width="100%">
         
        <tr>
        <td id="td2" style="width: 50%; vertical-align: bottom;" runat="server">
            <span class="title">Meets Developmental Expectation
            </span>
        </td>
        <td id="td3" style="width: 50%; vertical-align: bottom;" runat="server">
            <span class="title">Does Not Meet Developmental Expectations
            </span>
        </td>

        </tr>
         
         <tr>
             <td>
                                         
                <asp:Repeater runat="server" ID="rptVocabularyMeetsDevelopmentalExpectations" OnItemDataBound="rptVocabularyMeetsDevelopmentalExpectations_OnItemDataBound">
                    <HeaderTemplate>
                        <div class="cg">
                            <table style="width: 100%" class="details cgBodyNoBG vtAllTD">
                    </HeaderTemplate>
                    <ItemTemplate>                        
                        <tr id="trVocabularyMeets" runat="server">
                            <td>
                                <span>&#149;&nbsp;&nbsp;&nbsp;</span>
                            </td>
                            <td>
                                <span>
                                    <asp:Label ID="lblVocabularyMeetsDevelopmentalExpectationsText" runat="server"></asp:Label></span>                                
                            </td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate>
                        </table>
                    </div>
                    </FooterTemplate>
                </asp:Repeater>                 
                 
             </td>
             
             <td>
                                         
                <asp:Repeater runat="server" ID="rptVocabularyDoesNotMeetDevelopmentalExpectations" OnItemDataBound="rptVocabularyDoesNotMeetDevelopmentalExpectations_OnItemDataBound">
                    <HeaderTemplate>
                        <div class="cg">
                            <table style="width: 100%" class="details cgBodyNoBG vtAllTD">
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr id="trVocabularyDoesNotMeet" runat="server">
                            <td>
                                <span>&#149;&nbsp;&nbsp;&nbsp;</span>
                            </td>
                            <td>
                                <span>
                                    <asp:Label ID="lblVocabularyDoesNotMeetDevelopmentalExpectationsText" runat="server"></asp:Label></span>                                
                            </td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate>
                        </table>
                    </div>
                    </FooterTemplate>
                </asp:Repeater>                 
                 
             </td>
         </tr>
     </table>
     </div>
 </div>    
    

<div id='divVocabularyObservedComment' runat='server'>
    <span class="bold">Expressive Vocabulary Observed Comments</span>
    <div class="answer">
        <asp:Label ID='lblVocabularyObservedComment' runat='server'></asp:Label>
    </div>
</div>
    
  <div id="divEarlyGrammarDevelopmentalExpectationsMeetAndNotMeet" runat="server"><br />
     <span class="bold">Early Grammar/Morphology Observed</span> 
     <div class="answer">
     <table id="EarlyGrammarMeetAndNotMeet" runat="server" width="100%">
         
        <tr>
        <td id="td4" style="width: 50%; vertical-align: bottom;" runat="server">
            <span class="title">Meets Developmental Expectation
            </span>
        </td>
        <td id="td5" style="width: 50%; vertical-align: bottom;" runat="server">
            <span class="title">Does Not Meet Developmental Expectations
            </span>
        </td>

        </tr>
         
         <tr>
             <td>
                                         
                <asp:Repeater runat="server" ID="rptEarlyGrammarMeetsDevelopmentalExpectations" OnItemDataBound="rptEarlyGrammarMeetsDevelopmentalExpectations_OnItemDataBound">
                    <HeaderTemplate>
                        <div class="cg">
                            <table style="width: 100%" class="details cgBodyNoBG vtAllTD">
                    </HeaderTemplate>
                    <ItemTemplate>                        
                        <tr id="trEarlyGrammarMeets" runat="server">
                            <td>
                                <span>&#149;&nbsp;&nbsp;&nbsp;</span>
                            </td>
                            <td>
                                <span>
                                    <asp:Label ID="lblEarlyGrammarMeetsDevelopmentalExpectationsText" runat="server"></asp:Label></span>                                
                            </td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate>
                        </table>
                    </div>
                    </FooterTemplate>
                </asp:Repeater>                 
                 
             </td>
             
             <td>
                                         
                <asp:Repeater runat="server" ID="rptEarlyGrammarDoesNotMeetDevelopmentalExpectations" OnItemDataBound="rptEarlyGrammarDoesNotMeetDevelopmentalExpectations_OnItemDataBound">
                    <HeaderTemplate>
                        <div class="cg">
                            <table style="width: 100%" class="details cgBodyNoBG vtAllTD">
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr id="trEarlyGrammarDoesNotMeet" runat="server">
                            <td>
                                <span>&#149;&nbsp;&nbsp;&nbsp;</span>
                            </td>
                            <td>
                                <span>
                                    <asp:Label ID="lblEarlyGrammarDoesNotMeetDevelopmentalExpectationsText" runat="server"></asp:Label></span>                                
                            </td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate>
                        </table>
                    </div>
                    </FooterTemplate>
                </asp:Repeater>                 
                 
             </td>
         </tr>
     </table>
     </div>
 </div>    

    <div id='divMLU' runat='server'>
        <span class="bold">MLU</span>
        <div class="answer">
            <asp:Label ID='LabelMLU' runat='server'></asp:Label>
    </div>
    </div>
    

<div id='divMeetsDevelopmentalExpectations' runat='server'>
        <span class="bold">Meets Developmental Expectations</span>
        <div class="answer">
    <asp:Label ID='lblMeetsDevelopmentalExpectations' runat='server'></asp:Label>
    </div>
    </div>
    
   
    <div id='divEarlyGrammarObservedComment' runat='server'>
        <span class="bold">Early Grammar/Morphology Observed Comments</span>
        <div class="answer">
            <asp:Label ID='lblEarlyGrammarObservedComment' runat='server'></asp:Label>
    </div>
    </div>


 <div id="divGrammarSyntaxDevelopmentalExpectationsMeetAndNotMeet" runat="server"><br />
     <span class="bold">Grammar/Syntax</span> 
     <div class="answer">
     <table id="GrammarSyntaxMeetAndNotMeet" runat="server" width="100%">
         
        <tr>
        <td id="td6" style="width: 50%; vertical-align: bottom;" runat="server">
            <span class="title">Meets Developmental Expectation
            </span>
        </td>
        <td id="td7" style="width: 50%; vertical-align: bottom;" runat="server">
            <span class="title">Does Not Meet Developmental Expectations
            </span>
        </td>

        </tr>
         
         <tr>
             <td>
                                         
                <asp:Repeater runat="server" ID="rptGrammarSyntaxMeetsDevelopmentalExpectations" OnItemDataBound="rptGrammarSyntaxMeetsDevelopmentalExpectations_OnItemDataBound">
                    <HeaderTemplate>
                        <div class="cg">
                            <table style="width: 100%" class="details cgBodyNoBG vtAllTD">
                    </HeaderTemplate>
                    <ItemTemplate>                        
                        <tr id="trGrammarSyntaxMeets" runat="server">
                            <td>
                                <span>&#149;&nbsp;&nbsp;&nbsp;</span>
                            </td>
                            <td>
                                <span>
                                    <asp:Label ID="lblGrammarSyntaxMeetsDevelopmentalExpectationsText" runat="server"></asp:Label></span>                                
                            </td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate>
                        </table>
                    </div>
                    </FooterTemplate>
                </asp:Repeater>                 
                 
             </td>
             
             <td>
                                         
                <asp:Repeater runat="server" ID="rptGrammarSyntaxDoesNotMeetDevelopmentalExpectations" OnItemDataBound="rptGrammarSyntaxDoesNotMeetDevelopmentalExpectations_OnItemDataBound">
                    <HeaderTemplate>
                        <div class="cg">
                            <table style="width: 100%" class="details cgBodyNoBG vtAllTD">
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr id="trGrammarSyntaxDoesNotMeet" runat="server">
                            <td>
                                <span>&#149;&nbsp;&nbsp;&nbsp;</span>
                            </td>
                            <td>
                                <span>
                                    <asp:Label ID="lblGrammarSyntaxDoesNotMeetDevelopmentalExpectationsText" runat="server"></asp:Label></span>                                
                            </td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate>
                        </table>
                    </div>
                    </FooterTemplate>
                </asp:Repeater>                 
                 
             </td>
         </tr>
     </table>
     </div>
 </div>    

     <div id='divGrammarSyntaxObservedComment' runat='server'>
        <span class="bold">Grammar/Syntax Comments</span>
        <div class="answer">
                <asp:Label ID='lblGrammarSyntaxObservedComment' runat='server'></asp:Label>
        </div>
     </div>
   


 <div id="divPragmaticsProductionDevelopmentalExpectationsMeetAndNotMeet" runat="server"><br />
     <span class="bold">Pragmatics Production Observed</span> 
     <div class="answer">
     <table id="PragmaticsProductionMeetAndNotMeet" runat="server" width="100%">
         
        <tr>
        <td id="td1" style="width: 50%; vertical-align: bottom;" runat="server">
            <span class="title">Meets Developmental Expectation
            </span>
        </td>
        <td id="td8" style="width: 50%; vertical-align: bottom;" runat="server">
            <span class="title">Does Not Meet Developmental Expectations
            </span>
        </td>

        </tr>
         
         <tr>
             <td>
                                         
                <asp:Repeater runat="server" ID="rptPragmaticsProductionMeetsDevelopmentalExpectations" OnItemDataBound="rptPragmaticsProductionMeetsDevelopmentalExpectations_OnItemDataBound">
                    <HeaderTemplate>
                        <div class="cg">
                            <table style="width: 100%" class="details cgBodyNoBG vtAllTD">
                    </HeaderTemplate>
                    <ItemTemplate>                        
                        <tr id="trPragmaticsProductionMeets" runat="server">
                            <td>
                                <span>&#149;&nbsp;&nbsp;&nbsp;</span>
                            </td>
                            <td>
                                <span>
                                    <asp:Label ID="lblPragmaticsProductionMeetsDevelopmentalExpectationsText" runat="server"></asp:Label></span>                                
                            </td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate>
                        </table>
                    </div>
                    </FooterTemplate>
                </asp:Repeater>                 
                 
             </td>
             
             <td>
                                         
                <asp:Repeater runat="server" ID="rptPragmaticsProductionDoesNotMeetDevelopmentalExpectations" OnItemDataBound="rptPragmaticsProductionDoesNotMeetDevelopmentalExpectations_OnItemDataBound">
                    <HeaderTemplate>
                        <div class="cg">
                            <table style="width: 100%" class="details cgBodyNoBG vtAllTD">
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr id="trPragmaticsProductionDoesNotMeet" runat="server">
                            <td>
                                <span>&#149;&nbsp;&nbsp;&nbsp;</span>
                            </td>
                            <td>
                                <span>
                                    <asp:Label ID="lblPragmaticsProductionDoesNotMeetDevelopmentalExpectationsText" runat="server"></asp:Label></span>                                
                            </td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate>
                        </table>
                    </div>
                    </FooterTemplate>
                </asp:Repeater>                 
                 
             </td>
         </tr>
     </table>
     </div>
 </div>    
     <div id='divPragmaticsProductionObservedComment' runat='server'>
        <span class="bold">Pragmatics Production Observed Comments</span>
        <div class="answer">
                <asp:Label ID='lblPragmaticsProductionObservedComment' runat='server'></asp:Label>
        </div>
     </div>


 <div id="divVerbalExpressionObservedDevelopmentalExpectationsMeetAndNotMeet" runat="server"><br />
     <span class="bold">Verbal Expression Observed</span> 
     <div class="answer">
     <table id="VerbalExpressionObservedMeetAndNotMeet" runat="server" width="100%">
         
        <tr>
        <td id="td9" style="width: 50%; vertical-align: bottom;" runat="server">
            <span class="title">Meets Developmental Expectation
            </span>
        </td>
        <td id="td10" style="width: 50%; vertical-align: bottom;" runat="server">
            <span class="title">Does Not Meet Developmental Expectations
            </span>
        </td>

        </tr>
         
         <tr>
             <td>
                                         
                <asp:Repeater runat="server" ID="rptVerbalExpressionObservedMeetsDevelopmentalExpectations" OnItemDataBound="rptVerbalExpressionObservedMeetsDevelopmentalExpectations_OnItemDataBound">
                    <HeaderTemplate>
                        <div class="cg">
                            <table style="width: 100%" class="details cgBodyNoBG vtAllTD">
                    </HeaderTemplate>
                    <ItemTemplate>                        
                        <tr id="trVerbalExpressionObservedMeets" runat="server">
                            <td>
                                <span>&#149;&nbsp;&nbsp;&nbsp;</span>
                            </td>
                            <td>
                                <span>
                                    <asp:Label ID="lblVerbalExpressionObservedMeetsDevelopmentalExpectationsText" runat="server"></asp:Label></span>                                
                            </td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate>
                        </table>
                    </div>
                    </FooterTemplate>
                </asp:Repeater>                 
                 
             </td>
             
             <td>
                                         
                <asp:Repeater runat="server" ID="rptVerbalExpressionObservedDoesNotMeetDevelopmentalExpectations" OnItemDataBound="rptVerbalExpressionObservedDoesNotMeetDevelopmentalExpectations_OnItemDataBound">
                    <HeaderTemplate>
                        <div class="cg">
                            <table style="width: 100%" class="details cgBodyNoBG vtAllTD">
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr id="trVerbalExpressionObservedDoesNotMeet" runat="server">
                            <td>
                                <span>&#149;&nbsp;&nbsp;&nbsp;</span>
                            </td>
                            <td>
                                <span>
                                    <asp:Label ID="lblVerbalExpressionObservedDoesNotMeetDevelopmentalExpectationsText" runat="server"></asp:Label></span>                                
                            </td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate>
                        </table>
                    </div>
                    </FooterTemplate>
                </asp:Repeater>                 
                 
             </td>
         </tr>
     </table>
     </div>
 </div>    
     <div id='divVerbalExpressionObservedComment' runat='server'>
        <span class="bold">Verbal Expression Observed Comments</span>
        <div class="answer">
                <asp:Label ID='lblVerbalExpressionObservedComment' runat='server'></asp:Label>
        </div>
     </div>


 <div id="divWrittenMechanicsDevelopmentalExpectationsMeetAndNotMeet" runat="server"><br />
     <span class="bold">Written Mechanics</span> 
     <div class="answer">
     <table id="WrittenMechanicsMeetAndNotMeet" runat="server" width="100%">
         
        <tr>
        <td id="td11" style="width: 50%; vertical-align: bottom;" runat="server">
            <span class="title">Meets Developmental Expectation
            </span>
        </td>
        <td id="td12" style="width: 50%; vertical-align: bottom;" runat="server">
            <span class="title">Does Not Meet Developmental Expectations
            </span>
        </td>

        </tr>
         
         <tr>
             <td>
                                         
                <asp:Repeater runat="server" ID="rptWrittenMechanicsMeetsDevelopmentalExpectations" OnItemDataBound="rptWrittenMechanicsMeetsDevelopmentalExpectations_OnItemDataBound">
                    <HeaderTemplate>
                        <div class="cg">
                            <table style="width: 100%" class="details cgBodyNoBG vtAllTD">
                    </HeaderTemplate>
                    <ItemTemplate>                        
                        <tr id="trWrittenMechanicsMeets" runat="server">
                            <td>
                                <span>&#149;&nbsp;&nbsp;&nbsp;</span>
                            </td>
                            <td>
                                <span>
                                    <asp:Label ID="lblWrittenMechanicsMeetsDevelopmentalExpectationsText" runat="server"></asp:Label></span>                                
                            </td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate>
                        </table>
                    </div>
                    </FooterTemplate>
                </asp:Repeater>                 
                 
             </td>
             
             <td>
                                         
                <asp:Repeater runat="server" ID="rptWrittenMechanicsDoesNotMeetDevelopmentalExpectations" OnItemDataBound="rptWrittenMechanicsDoesNotMeetDevelopmentalExpectations_OnItemDataBound">
                    <HeaderTemplate>
                        <div class="cg">
                            <table style="width: 100%" class="details cgBodyNoBG vtAllTD">
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr id="trWrittenMechanicsDoesNotMeet" runat="server">
                            <td>
                                <span>&#149;&nbsp;&nbsp;&nbsp;</span>
                            </td>
                            <td>
                                <span>
                                    <asp:Label ID="lblWrittenMechanicsDoesNotMeetDevelopmentalExpectationsText" runat="server"></asp:Label></span>                                
                            </td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate>
                        </table>
                    </div>
                    </FooterTemplate>
                </asp:Repeater>                 
                 
             </td>
         </tr>
     </table>
     </div>
 </div>    

<div id='divWrittenMechanicsComment' runat='server'>
        <span class="bold">Written Mechanics Comments</span>
        <div class="answer">
        <asp:Label ID='lblWrittenMechanicsComment' runat='server'></asp:Label>
    </div>
</div>
    
 <div id="divWrittenExpressionDevelopmentalExpectationsMeetAndNotMeet" runat="server"><br />
     <span class="bold">Written Expression</span> 
     <div class="answer">
     <table id="WrittenExpressionMeetAndNotMeet" runat="server" width="100%">
         
        <tr>
        <td id="td13" style="width: 50%; vertical-align: bottom;" runat="server">
            <span class="title">Meets Developmental Expectation
            </span>
        </td>
        <td id="td14" style="width: 50%; vertical-align: bottom;" runat="server">
            <span class="title">Does Not Meet Developmental Expectations
            </span>
        </td>

        </tr>
         
         <tr>
             <td>
                                         
                <asp:Repeater runat="server" ID="rptWrittenExpressionMeetsDevelopmentalExpectations" OnItemDataBound="rptWrittenExpressionMeetsDevelopmentalExpectations_OnItemDataBound">
                    <HeaderTemplate>
                        <div class="cg">
                            <table style="width: 100%" class="details cgBodyNoBG vtAllTD">
                    </HeaderTemplate>
                    <ItemTemplate>                        
                        <tr id="trWrittenExpressionMeets" runat="server">
                            <td>
                                <span>&#149;&nbsp;&nbsp;&nbsp;</span>
                            </td>
                            <td>
                                <span>
                                    <asp:Label ID="lblWrittenExpressionMeetsDevelopmentalExpectationsText" runat="server"></asp:Label></span>                                
                            </td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate>
                        </table>
                    </div>
                    </FooterTemplate>
                </asp:Repeater>                 
                 
             </td>
             
             <td>
                                         
                <asp:Repeater runat="server" ID="rptWrittenExpressionDoesNotMeetDevelopmentalExpectations" OnItemDataBound="rptWrittenExpressionDoesNotMeetDevelopmentalExpectations_OnItemDataBound">
                    <HeaderTemplate>
                        <div class="cg">
                            <table style="width: 100%" class="details cgBodyNoBG vtAllTD">
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr id="trWrittenExpressionDoesNotMeet" runat="server">
                            <td>
                                <span>&#149;&nbsp;&nbsp;&nbsp;</span>
                            </td>
                            <td>
                                <span>
                                    <asp:Label ID="lblWrittenExpressionDoesNotMeetDevelopmentalExpectationsText" runat="server"></asp:Label></span>                                
                            </td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate>
                        </table>
                    </div>
                    </FooterTemplate>
                </asp:Repeater>                 
                 
             </td>
         </tr>
     </table>
     </div>
 </div>    
<div id='divWrittenExpressionComment' runat='server'>
        <span class="bold">Written Expression Comments</span>
        <div class="answer">
    <asp:Label ID='lblWrittenExpressionComment' runat='server'></asp:Label>
    </div>
    </div>

<div>
    <WoundExpert:StandardizedTestsViewer ID="standardizedTestsViewer" runat="server" />
</div>  


<h3>Receptive Communication Skills</h3>
<div id="divReceptiveReportObservations" runat="server">
    <h3>Subjective Report/Observations</h3>
</div>

<div id='divSubjectiveReporter' runat='server'>
        <span class="bold">Reporter</span>
        <div class="answer">
    <asp:Label ID='lblSubjectiveReporter' runat='server'></asp:Label>
    </div>
</div>

<div id="divSchoolLanguageVocabularyObjective" runat="server">
    <h3>Objective</h3>
</div>

 <div id="divReceptiveVocabularyDevelopmentalExpectationsMeetAndNotMeet" runat="server"><br />
     <span class="bold">Receptive Vocabulary</span> 
     <div class="answer">
     <table id="ReceptiveVocabularyMeetAndNotMeet" runat="server" width="100%">
         
        <tr>
        <td id="td15" style="width: 50%; vertical-align: bottom;" runat="server">
            <span class="title">Meets Developmental Expectation
            </span>
        </td>
        <td id="td16" style="width: 50%; vertical-align: bottom;" runat="server">
            <span class="title">Does Not Meet Developmental Expectations
            </span>
        </td>

        </tr>
         
         <tr>
             <td>
                                         
                <asp:Repeater runat="server" ID="rptReceptiveVocabularyMeetsDevelopmentalExpectations" OnItemDataBound="rptReceptiveVocabularyMeetsDevelopmentalExpectations_OnItemDataBound">
                    <HeaderTemplate>
                        <div class="cg">
                            <table style="width: 100%" class="details cgBodyNoBG vtAllTD">
                    </HeaderTemplate>
                    <ItemTemplate>                        
                        <tr id="trReceptiveVocabularyMeets" runat="server">
                            <td>
                                <span>&#149;&nbsp;&nbsp;&nbsp;</span>
                            </td>
                            <td>
                                <span>
                                    <asp:Label ID="lblReceptiveVocabularyMeetsDevelopmentalExpectationsText" runat="server"></asp:Label></span>                                
                            </td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate>
                        </table>
                    </div>
                    </FooterTemplate>
                </asp:Repeater>                 
                 
             </td>
             
             <td>
                                         
                <asp:Repeater runat="server" ID="rptReceptiveVocabularyDoesNotMeetDevelopmentalExpectations" OnItemDataBound="rptReceptiveVocabularyDoesNotMeetDevelopmentalExpectations_OnItemDataBound">
                    <HeaderTemplate>
                        <div class="cg">
                            <table style="width: 100%" class="details cgBodyNoBG vtAllTD">
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr id="trReceptiveVocabularyDoesNotMeet" runat="server">
                            <td>
                                <span>&#149;&nbsp;&nbsp;&nbsp;</span>
                            </td>
                            <td>
                                <span>
                                    <asp:Label ID="lblReceptiveVocabularyDoesNotMeetDevelopmentalExpectationsText" runat="server"></asp:Label></span>                                
                            </td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate>
                        </table>
                    </div>
                    </FooterTemplate>
                </asp:Repeater>                 
                 
             </td>
         </tr>
     </table>
     </div>
 </div>    
    

<div id='divReceptiveVocabularyComment' runat='server'>
        <span class="bold">Receptive Vocabulary Comments</span>
        <div class="answer">
    <asp:Label ID='lblReceptiveVocabularyComment' runat='server'></asp:Label>
    </div>
    </div>
    
 <div id="divAuditoryComprehensionDevelopmentalExpectationsMeetAndNotMeet" runat="server"><br />
     <span class="bold">Auditory Comprehension</span> 
     <div class="answer">
     <table id="AuditoryComprehensionMeetAndNotMeet" runat="server" width="100%">
         
        <tr>
        <td id="td17" style="width: 50%; vertical-align: bottom;" runat="server">
            <span class="title">Meets Developmental Expectation
            </span>
        </td>
        <td id="td18" style="width: 50%; vertical-align: bottom;" runat="server">
            <span class="title">Does Not Meet Developmental Expectations
            </span>
        </td>

        </tr>
         
         <tr>
             <td>
                                         
                <asp:Repeater runat="server" ID="rptAuditoryComprehensionMeetsDevelopmentalExpectations" OnItemDataBound="rptAuditoryComprehensionMeetsDevelopmentalExpectations_OnItemDataBound">
                    <HeaderTemplate>
                        <div class="cg">
                            <table style="width: 100%" class="details cgBodyNoBG vtAllTD">
                    </HeaderTemplate>
                    <ItemTemplate>                        
                        <tr id="trAuditoryComprehensionMeets" runat="server">
                            <td>
                                <span>&#149;&nbsp;&nbsp;&nbsp;</span>
                            </td>
                            <td>
                                <span>
                                    <asp:Label ID="lblAuditoryComprehensionMeetsDevelopmentalExpectationsText" runat="server"></asp:Label></span>                                
                            </td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate>
                        </table>
                    </div>
                    </FooterTemplate>
                </asp:Repeater>                 
                 
             </td>
             
             <td>
                                         
                <asp:Repeater runat="server" ID="rptAuditoryComprehensionDoesNotMeetDevelopmentalExpectations" OnItemDataBound="rptAuditoryComprehensionDoesNotMeetDevelopmentalExpectations_OnItemDataBound">
                    <HeaderTemplate>
                        <div class="cg">
                            <table style="width: 100%" class="details cgBodyNoBG vtAllTD">
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr id="trAuditoryComprehensionDoesNotMeet" runat="server">
                            <td>
                                <span>&#149;&nbsp;&nbsp;&nbsp;</span>
                            </td>
                            <td>
                                <span>
                                    <asp:Label ID="lblAuditoryComprehensionDoesNotMeetDevelopmentalExpectationsText" runat="server"></asp:Label></span>                                
                            </td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate>
                        </table>
                    </div>
                    </FooterTemplate>
                </asp:Repeater>                 
                 
             </td>
         </tr>
     </table>
     </div>
 </div>    
    

<div id='divAuditoryComprehensionComment' runat='server'>
        <span class="bold">Auditory Comprehension Comments</span>
            <div class="answer">
    <asp:Label ID='lblAuditoryComprehensionComment' runat='server'></asp:Label>
    </div>
    </div>
    
 <div id="divPragmaticsComprehensionDevelopmentalExpectationsMeetAndNotMeet" runat="server"><br />
     <span class="bold">Pragmatics Comprehension</span> 
     <div class="answer">
     <table id="PragmaticsComprehensionMeetAndNotMeet" runat="server" width="100%">
         
        <tr>
        <td id="td19" style="width: 50%; vertical-align: bottom;" runat="server">
            <span class="title">Meets Developmental Expectation
            </span>
        </td>
        <td id="td20" style="width: 50%; vertical-align: bottom;" runat="server">
            <span class="title">Does Not Meet Developmental Expectations
            </span>
        </td>

        </tr>
         
         <tr>
             <td>
                                         
                <asp:Repeater runat="server" ID="rptPragmaticsComprehensionMeetsDevelopmentalExpectations" OnItemDataBound="rptPragmaticsComprehensionMeetsDevelopmentalExpectations_OnItemDataBound">
                    <HeaderTemplate>
                        <div class="cg">
                            <table style="width: 100%" class="details cgBodyNoBG vtAllTD">
                    </HeaderTemplate>
                    <ItemTemplate>                        
                        <tr id="trPragmaticsComprehensionMeets" runat="server">
                            <td>
                                <span>&#149;&nbsp;&nbsp;&nbsp;</span>
                            </td>
                            <td>
                                <span>
                                    <asp:Label ID="lblPragmaticsComprehensionMeetsDevelopmentalExpectationsText" runat="server"></asp:Label></span>                                
                            </td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate>
                        </table>
                    </div>
                    </FooterTemplate>
                </asp:Repeater>                 
                 
             </td>
             
             <td>
                                         
                <asp:Repeater runat="server" ID="rptPragmaticsComprehensionDoesNotMeetDevelopmentalExpectations" OnItemDataBound="rptPragmaticsComprehensionDoesNotMeetDevelopmentalExpectations_OnItemDataBound">
                    <HeaderTemplate>
                        <div class="cg">
                            <table style="width: 100%" class="details cgBodyNoBG vtAllTD">
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr id="trPragmaticsComprehensionDoesNotMeet" runat="server">
                            <td>
                                <span>&#149;&nbsp;&nbsp;&nbsp;</span>
                            </td>
                            <td>
                                <span>
                                    <asp:Label ID="lblPragmaticsComprehensionDoesNotMeetDevelopmentalExpectationsText" runat="server"></asp:Label></span>                                
                            </td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate>
                        </table>
                    </div>
                    </FooterTemplate>
                </asp:Repeater>                 
                 
             </td>
         </tr>
     </table>
     </div>
 </div>    
    

<div id='divPragmaticsComprehensionComment' runat='server'>
    <span class="bold">Pragmatics Comprehension Comments</span>
    <div class="answer">
    <asp:Label ID='lblPragmaticsComprehensionComment' runat='server'></asp:Label>
    </div>
</div>
    

 <div id="divPhonologicalAwarenessDevelopmentalExpectationsMeetAndNotMeet" runat="server"><br />
     <span class="bold">Phonological Awareness</span> 
     <div class="answer">
     <table id="PhonologicalAwarenessMeetAndNotMeet" runat="server" width="100%">
         
        <tr>
        <td id="td21" style="width: 50%; vertical-align: bottom;" runat="server">
            <span class="title">Meets Developmental Expectation
            </span>
        </td>
        <td id="td22" style="width: 50%; vertical-align: bottom;" runat="server">
            <span class="title">Does Not Meet Developmental Expectations
            </span>
        </td>

        </tr>
         
         <tr>
             <td>
                                         
                <asp:Repeater runat="server" ID="rptPhonologicalAwarenessMeetsDevelopmentalExpectations" OnItemDataBound="rptPhonologicalAwarenessMeetsDevelopmentalExpectations_OnItemDataBound">
                    <HeaderTemplate>
                        <div class="cg">
                            <table style="width: 100%" class="details cgBodyNoBG vtAllTD">
                    </HeaderTemplate>
                    <ItemTemplate>                        
                        <tr id="trPhonologicalAwarenessMeets" runat="server">
                            <td>
                                <span>&#149;&nbsp;&nbsp;&nbsp;</span>
                            </td>
                            <td>
                                <span>
                                    <asp:Label ID="lblPhonologicalAwarenessMeetsDevelopmentalExpectationsText" runat="server"></asp:Label></span>                                
                            </td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate>
                        </table>
                    </div>
                    </FooterTemplate>
                </asp:Repeater>                 
                 
             </td>
             
             <td>
                                         
                <asp:Repeater runat="server" ID="rptPhonologicalAwarenessDoesNotMeetDevelopmentalExpectations" OnItemDataBound="rptPhonologicalAwarenessDoesNotMeetDevelopmentalExpectations_OnItemDataBound">
                    <HeaderTemplate>
                        <div class="cg">
                            <table style="width: 100%" class="details cgBodyNoBG vtAllTD">
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr id="trPhonologicalAwarenessDoesNotMeet" runat="server">
                            <td>
                                <span>&#149;&nbsp;&nbsp;&nbsp;</span>
                            </td>
                            <td>
                                <span>
                                    <asp:Label ID="lblPhonologicalAwarenessDoesNotMeetDevelopmentalExpectationsText" runat="server"></asp:Label></span>                                
                            </td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate>
                        </table>
                    </div>
                    </FooterTemplate>
                </asp:Repeater>                 
                 
             </td>
         </tr>
     </table>
     </div>
 </div>    
    <div id='divPhonologicalAwarenessComment' runat='server'>
        <span class="bold">Phonological Awareness Comments</span>
        <div class="answer">
            <asp:Label ID='lblPhonologicalAwarenessComment' runat='server'></asp:Label>
        </div>
    </div>
    
 <div id="divPreLiteracySkillsDevelopmentalExpectationsMeetAndNotMeet" runat="server"><br />
     <span class="bold">Pre-Literacy Skills</span> 
     <div class="answer">
     <table id="PreLiteracySkillsMeetAndNotMeet" runat="server" width="100%">
         
        <tr>
        <td id="td23" style="width: 50%; vertical-align: bottom;" runat="server">
            <span class="title">Meets Developmental Expectation
            </span>
        </td>
        <td id="td24" style="width: 50%; vertical-align: bottom;" runat="server">
            <span class="title">Does Not Meet Developmental Expectations
            </span>
        </td>

        </tr>
         
         <tr>
             <td>
                                         
                <asp:Repeater runat="server" ID="rptPreLiteracySkillsMeetsDevelopmentalExpectations" OnItemDataBound="rptPreLiteracySkillsMeetsDevelopmentalExpectations_OnItemDataBound">
                    <HeaderTemplate>
                        <div class="cg">
                            <table style="width: 100%" class="details cgBodyNoBG vtAllTD">
                    </HeaderTemplate>
                    <ItemTemplate>                        
                        <tr id="trPreLiteracySkillsMeets" runat="server">
                            <td>
                                <span>&#149;&nbsp;&nbsp;&nbsp;</span>
                            </td>
                            <td>
                                <span>
                                    <asp:Label ID="lblPreLiteracySkillsMeetsDevelopmentalExpectationsText" runat="server"></asp:Label></span>                                
                            </td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate>
                        </table>
                    </div>
                    </FooterTemplate>
                </asp:Repeater>                 
                 
             </td>
             
             <td>
                                         
                <asp:Repeater runat="server" ID="rptPreLiteracySkillsDoesNotMeetDevelopmentalExpectations" OnItemDataBound="rptPreLiteracySkillsDoesNotMeetDevelopmentalExpectations_OnItemDataBound">
                    <HeaderTemplate>
                        <div class="cg">
                            <table style="width: 100%" class="details cgBodyNoBG vtAllTD">
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr id="trPreLiteracySkillsDoesNotMeet" runat="server">
                            <td>
                                <span>&#149;&nbsp;&nbsp;&nbsp;</span>
                            </td>
                            <td>
                                <span>
                                    <asp:Label ID="lblPreLiteracySkillsDoesNotMeetDevelopmentalExpectationsText" runat="server"></asp:Label></span>                                
                            </td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate>
                        </table>
                    </div>
                    </FooterTemplate>
                </asp:Repeater>                 
                 
             </td>
         </tr>
     </table>
     </div>
 </div>    
    <div id='divPreLiteracySkillsComment' runat='server'>
        <span class="bold">Pre-Literacy Skills Comments</span>
        <div class="answer">
            <asp:Label ID='lblPreLiteracySkillsComment' runat='server'></asp:Label>
        </div>
    </div>
    

   

  <div id="divReadingComprehensionMeetAndNotMeet" runat="server"><br />
     <span class="bold">Reading Comprehension</span> 
     <div class="answer">
     <table id="ReadingComprehensionMeetAndNotMeet" runat="server" width="100%">
         
        <tr>
        <td id="td25" style="width: 50%; vertical-align: bottom;" runat="server">
            <span class="title">Meets Developmental Expectation
            </span>
        </td>
        <td id="td26" style="width: 50%; vertical-align: bottom;" runat="server">
            <span class="title">Does Not Meet Developmental Expectations
            </span>
        </td>

        </tr>
         
         <tr>
             <td>
                                         
                <asp:Repeater runat="server" ID="rptReadingComprehensionMeetsDevelopmentalExpectations" OnItemDataBound="rptReadingComprehensionMeetsDevelopmentalExpectations_OnItemDataBound">
                    <HeaderTemplate>
                        <div class="cg">
                            <table style="width: 100%" class="details cgBodyNoBG vtAllTD">
                    </HeaderTemplate>
                    <ItemTemplate>                        
                        <tr id="trReadingComprehensionMeets" runat="server">
                            <td>
                                <span>&#149;&nbsp;&nbsp;&nbsp;</span>
                            </td>
                            <td>
                                <span>
                                    <asp:Label ID="lblReadingComprehensionMeetsDevelopmentalExpectationsText" runat="server"></asp:Label></span>                                
                            </td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate>
                        </table>
                    </div>
                    </FooterTemplate>
                </asp:Repeater>                 
                 
             </td>
             
             <td>
                                         
                <asp:Repeater runat="server" ID="rptReadingComprehensionDoesNotMeetDevelopmentalExpectations" OnItemDataBound="rptReadingComprehensionDoesNotMeetDevelopmentalExpectations_OnItemDataBound">
                    <HeaderTemplate>
                        <div class="cg">
                            <table style="width: 100%" class="details cgBodyNoBG vtAllTD">
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr id="trReadingComprehensionDoesNotMeet" runat="server">
                            <td>
                                <span>&#149;&nbsp;&nbsp;&nbsp;</span>
                            </td>
                            <td>
                                <span>
                                    <asp:Label ID="lblReadingComprehensionDoesNotMeetDevelopmentalExpectationsText" runat="server"></asp:Label></span>                                
                            </td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate>
                        </table>
                    </div>
                    </FooterTemplate>
                </asp:Repeater>                 
                 
             </td>
         </tr>
     </table>
     </div>
 </div>    

<div id='divReadingComprehensionComment' runat='server'>
    <span class="bold">Reading Comprehension</span>
    <div class="answer">
    <asp:Label ID='lblReadingComprehensionComment' runat='server'></asp:Label>
</div>
    </div>

    <div>
    <WoundExpert:StandardizedTestsViewer ID="receptiveStandardizedTestsViewer" runat="server" />
    </div>
</div>

