<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_PatientProfileDocumentViewer" Codebehind="PatientProfileDocumentViewer.ascx.cs" %>

<style>
    .borderTable td {
        border-collapse: collapse;
    }
</style>

<div id="divRfR" runat="server" style="padding-left:3px;" >
    <br />
        <asp:Repeater runat="server" ID="rptRfR" OnItemDataBound="rptRfR_OnItemDataBound">
            <HeaderTemplate>
                <table class="borderTable" style="border-collapse: collapse; width: 100%;">
                    <tr>
                        <td style="width: 100%;">
                            <b>Reason for Referral</b>
                        </td>
                    </tr>
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td style="width: 100%; padding-left: 10px;">
                        <asp:Label runat="server" ID="lblRfR"></asp:Label>
                    </td>
                </tr>
            </ItemTemplate>
            <AlternatingItemTemplate>
                <tr>
                    <td style="width: 100%; padding-left: 10px;">
                        <asp:Label runat="server" ID="lblRfR"></asp:Label>
                    </td>
                </tr>
            </AlternatingItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>        
    </div>
<br />
<table>
    <tr id="trPreferredLanguageHeader" runat="server" style="font-weight: bold">
        <td>
            Preferred Language
        </td>
    </tr>
    <tr id="trPrefSpokenLang" runat="server">
        <td style="padding-left: 10px; padding-right: 40px;">Spoken
        </td>
        <td id="tdPrefSpokenLang" runat="server">
            <asp:Label ID="lblPrefSpokenLang" runat="server"></asp:Label>
        </td>
        <td id="tdSpokenLanguageOther" runat="server">
            <asp:Label ID="lblSpokenLanguageOther" runat="server"></asp:Label>
        </td>
    </tr>
    <tr id="trPrefWrittenLang" runat="server">
        <td style="padding-left: 10px; padding-right: 40px;">Written
        </td>
        <td id="tdPrefWrittenLang" runat="server">
            <asp:Label ID="lblPrefWrittenLang" runat="server"></asp:Label>
        </td>
        <td id="tdWrittenLanguageOther" runat="server">
            <asp:Label ID="lblWrittenLanguageOther" runat="server"></asp:Label>
        </td>
    </tr>
    <tr id="trPrefHealthCareLang" runat="server">
        <td style="padding-left: 10px; padding-right: 40px;">Health Care Discussions
        </td>
        <td id="tdPrefHealthCareLang" runat="server">
            <asp:Label ID="lblPrefHealthCareLang" runat="server"></asp:Label>
        </td>
        <td id="tdHealthCareLanguageOther" runat="server">
            <asp:Label ID="lblHealthCareLanguageOther" runat="server"></asp:Label>
        </td>
    </tr>
    
    <tr>

    </tr>
    <tr id="trPriorFunctionalStatus" runat="server" style="font-weight: bold">
        <td>
            <br />
            Prior Functional Status
        </td>
        <td></td><td></td>
    </tr>
     <tr id="trSelfCare" runat="server">
        <td style="padding-left: 10px; padding-right: 40px;">Self Care
        </td>
        <td id="tdSelfCare" runat="server">
            <asp:Label ID="lblSelfCare" runat="server"></asp:Label>
        </td><td></td>        
    </tr>
     <tr id="trFunctionalMobility" runat="server">
        <td style="padding-left: 10px; padding-right: 40px;">Functional Mobility
        </td>
        <td id="tdFunctionalMobility" runat="server">
            <asp:Label ID="lblFunctionalMobility" runat="server"></asp:Label>
        </td><td></td>        
    </tr>

    <tr id="trHandDominance" runat="server">
        <td style="font-weight: bold; padding-right: 40px;"><br />Hand Dominance
        </td>
        <td style="vertical-align: bottom;">
            <asp:Label ID="lblHandDominance" runat="server"></asp:Label>
        </td><td></td>
    </tr>
    <tr>

    </tr>
    
    <tr id="trBarriers" runat="server">
        <td style="font-weight: bold;"><br />Barriers to Learning
        </td>
    </tr>
    <tr id="trBarriersText" runat="server">
        <td colspan="2" style="padding-left: 10px;">
            <asp:Label ID="lblBarriersComments" runat="server"></asp:Label>
        </td>
    </tr>

    <tr>

    </tr>

    <tr id="trHLOE" runat="server">
        <td style="font-weight: bold"><br />Highest Level of Education
        </td>
        <td id="tdHLOE" runat="server" style="vertical-align: bottom;">
            <asp:Label ID="lblHLOE" runat="server"></asp:Label>
        </td>
        <td id="tdHLOEOther" runat="server" style="vertical-align: bottom;">
            <asp:Label ID="lblHLOEOther" runat="server"></asp:Label>
        </td>
    </tr>
    <tr>

    </tr>
    <tr id="trCSS" runat="server">
        <td style="font-weight: bold"><br />Current School Setting
        </td>
        <td id="tdCSS" runat="server" style="vertical-align: bottom;">
            <asp:Label ID="lblCSS" runat="server"></asp:Label>
        </td>
        <td id="tdCSSOther" runat="server" style="vertical-align: bottom;">
            <asp:Label ID="lblCSSOther" runat="server"></asp:Label>
        </td>
    </tr>
    </table>

<div id="divILD" runat="server" style="padding-left: 3px;">
    <br />
    <asp:Repeater runat="server" ID="rptILD" OnItemDataBound="rptILD_OnItemDataBound">
        <HeaderTemplate>
            <table class="borderTable" style="border-collapse: collapse; width: 100%;">
                <tr>
                    <td style="width: 100%;">
                        <b>Identified Learning Disabilities</b>
                    </td>
                </tr>
        </HeaderTemplate>
        <ItemTemplate>
            <tr>
                <td style="width: 100%; padding-left: 10px;">
                    <asp:Label runat="server" ID="lblILD"></asp:Label>
                </td>
            </tr>
        </ItemTemplate>
        <AlternatingItemTemplate>
            <tr>
                <td style="width: 100%; padding-left: 10px;">
                    <asp:Label runat="server" ID="lblILD"></asp:Label>
                </td>
            </tr>
        </AlternatingItemTemplate>
        <FooterTemplate>
            </table>
        </FooterTemplate>
    </asp:Repeater>
</div>

<div id="divTS" runat="server" style="padding-left: 3px;">
    <br />
    <asp:Repeater runat="server" ID="rptTS" OnItemDataBound="rptTS_OnItemDataBound">
        <HeaderTemplate>
            <table class="borderTable" style="border-collapse: collapse; width: 100%;">
                <tr>
                    <td style="width: 100%;">
                        <b>Tutoring Services</b>
                    </td>
                </tr>
        </HeaderTemplate>
        <ItemTemplate>
            <tr>
                <td style="width: 100%; padding-left: 10px;">
                    <asp:Label runat="server" ID="lblTS"></asp:Label>
                </td>
            </tr>
        </ItemTemplate>
        <AlternatingItemTemplate>
            <tr>
                <td style="width: 100%; padding-left: 10px;">
                    <asp:Label runat="server" ID="lblTS"></asp:Label>
                </td>
            </tr>
        </AlternatingItemTemplate>
        <FooterTemplate>
            </table>
        </FooterTemplate>
    </asp:Repeater>
</div>

<div id="divCVS" runat="server" style="padding-left:3px;" >
    <br />
        <asp:Repeater runat="server" ID="rptCVS" OnItemDataBound="rptCVS_OnItemDataBound">
            <HeaderTemplate>
                <table class="borderTable" style="border-collapse: collapse; width: 100%;">
                    <tr>
                        <td style="width: 100%;">
                            <b>Current Vocational Setting</b>
                        </td>
                    </tr>
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td style="width: 100%; padding-left: 10px;">
                        <asp:Label runat="server" ID="lblCVS"></asp:Label>
                    </td>
                </tr>
            </ItemTemplate>
            <AlternatingItemTemplate>
                <tr>
                    <td style="width: 100%; padding-left: 10px;">
                        <asp:Label runat="server" ID="lblCVS"></asp:Label>
                    </td>
                </tr>
            </AlternatingItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>
       
    </div>

<div id="divCC" runat="server" style="padding-left:3px;" >
    <br />
        <asp:Repeater runat="server" ID="rptCC" OnItemDataBound="rptCC_OnItemDataBound">
            <HeaderTemplate>
                <table class="borderTable" style="border-collapse: collapse; width: 100%;">
                    <tr>
                        <td style="width: 100%;">
                            <b>Cultural Considerations</b>
                        </td>
                    </tr>
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td style="width: 100%; padding-left: 10px;">
                        <asp:Label runat="server" ID="lblCC"></asp:Label>
                    </td>
                </tr>
            </ItemTemplate>
            <AlternatingItemTemplate>
                <tr>
                    <td style="width: 100%; padding-left: 10px;">
                        <asp:Label runat="server" ID="lblCC"></asp:Label>
                    </td>
                </tr>
            </AlternatingItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>
        
    </div>

<div id="divCF" runat="server" style="padding-left:3px;" >
    <br />
        <asp:Repeater runat="server" ID="rptCF" OnItemDataBound="rptCF_OnItemDataBound">
            <HeaderTemplate>
                <table class="borderTable" style="border-collapse: collapse; width: 100%;" >
                    <tr>
                        <td style="width: 50%; ">
                            <b>Concomitant Factors</b>
                        </td>
                        <td style="width: 5%; padding-left: 3px;" >
                            <b><asp:Label runat="server" ID="lblHdrLeft"></asp:Label></b>
                        </td>
                        <td style="width: 5%;  padding-left: 3px;" >
                            <b><asp:Label runat="server" ID="lblHdrright"></asp:Label></b>
                        </td>
                        <td style="width: 30%;  padding-left: 3px;">
                            <b><asp:Label runat="server" ID="lblHdrComments"></asp:Label></b>
                        </td>
                    </tr>
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td style="width: 50%; padding-left: 10px;">
                        <asp:Label runat="server" ID="lblCF"></asp:Label>
                    </td>
                    <td style="width: 5%; padding-left: 10px;" >
                        <asp:Label runat="server" ID="lblLeft"></asp:Label>
                    </td>
                    <td style="width: 5%; padding-left: 10px;" >
                        <asp:Label runat="server" ID="lblRight"></asp:Label>
                    </td>
                    <td style="width: 30%; padding-left: 10px;" >
                        <asp:Label runat="server" ID="lblComments"></asp:Label>
                    </td>
                </tr>
            </ItemTemplate>
            <AlternatingItemTemplate>
                <tr>
                    <td style="width: 50%; padding-left: 10px;" >
                        <asp:Label runat="server" ID="lblCF"></asp:Label>
                    </td>
                    <td style="width: 5%; padding-left: 10px;"  >
                        <asp:Label runat="server" ID="lblLeft"></asp:Label>
                    </td>
                    <td style="width: 5%; padding-left: 10px;" >
                        <asp:Label runat="server" ID="lblRight"></asp:Label>
                    </td>
                    <td style="width: 30%; padding-left: 10px;" >
                        <asp:Label runat="server" ID="lblComments"></asp:Label>
                    </td>
                </tr>
            </AlternatingItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>
        
    </div>

<br />
    <table>
   
    
  
    <tr id="trLifeStyle" runat="server">
        <td style="font-weight: bold;"><br />Lifestyle and Context
        </td>
    </tr>
    <tr id="trLifestyleText" runat="server">
        <td colspan="2" style="padding-left: 10px;">
            <asp:Label ID="lblLifeStyleComments" runat="server"></asp:Label>
        </td>
    </tr>
</table>

<table id="tblHE" runat="server" style="width: 80%;">
    <tr>
        <td style="font-weight: bold; width: 45%;"><br />Home Environment
        </td>
        <td></td>
    </tr>
    <tr id="trLives" runat="server">
        <td style="padding-left: 10px;">Lives
            <asp:Label ID="lblHELives" runat="server"></asp:Label>
        </td>
    </tr>
    <tr id="trHEHomeis" runat="server">
        <td style="padding-left: 10px;">Home is
            <asp:Label ID="lblHEHomeis" runat="server"></asp:Label>
        </td>
    </tr>
    <tr id="trHEEntrance" runat="server">
        <td style="padding-left: 10px;">Entrance to home -
            <asp:Label ID="lblHEEntrance" runat="server"></asp:Label>
        </td>
    </tr>
    <tr id="trHEHandrailEntrance" runat="server">
        <td style="padding-left: 10px;">Handrails at entrance -
            <asp:Label ID="lblHEHandrailEntrance" runat="server"></asp:Label>
        </td>
    </tr>
    <tr id="trInsideHome" runat="server">
        <td style="padding-left: 10px;">Inside home -
            <asp:Label ID="lblInsideHome" runat="server"></asp:Label>
        </td>
    </tr>
    <tr id="trHandRailsInsideHome" runat="server">
        <td style="padding-left: 10px;">Handrails inside home -
            <asp:Label ID="lblHandRailsInsideHome" runat="server"></asp:Label>
        </td>
    </tr>
    <tr id="trBedroom" runat="server">
        <td style="padding-left: 10px;">Bedroom Accessibility -
            <asp:Label ID="lblBedroom" runat="server"></asp:Label>
        </td>
    </tr>
    <tr id="trBathroom" runat="server">
        <td style="padding-left: 10px;">Bathroom Accessibility -
            <asp:Label ID="lblBathroom" runat="server"></asp:Label>
        </td>
    </tr>
    <tr id="trKitchen" runat="server">
        <td style="padding-left: 10px;">Kitchen Accessibility -
            <asp:Label ID="lblKitchen" runat="server"></asp:Label>
        </td>
    </tr>
    <tr id="trBathSafety" runat="server">
        <td style="padding-left: 10px;">Bath Safety -
            <asp:Label ID="lblBathSafety" runat="server"></asp:Label>
        </td>
    </tr>
    <tr id="trHECommentshdr" runat="server">
        <td style="font-weight: bold;"><br />Home Environment Comments
        </td>
    </tr>
    <tr id="trHEComments" runat="server">
        <td colspan="2" style="padding-left: 10px;">
            <asp:Label ID="lblHEComments" runat="server"></asp:Label>
        </td>
    </tr>
</table>

<br />
<table id="tblRiskFactos" runat="server" style="width: 100%;">
    <tr>
        <td style="font-weight: bold;">Self-Reported Risk Factors/Behaviors
        </td>
    </tr>
    <tr id="trNoneReported" runat="server">
        <td style="padding-left: 10px;">None reported
        </td>
    </tr>
    <tr id="tdAlcohol" runat="server">
        <td style="padding-left: 10px;">Alcohol use
            <asp:Label ID="lblAlcoholuse" runat="server"></asp:Label>
        </td>
    </tr>
    <tr id="tdEduLimit" runat="server">
        <td style="padding-left: 10px;">Educational limitations
            <asp:Label ID="lblEducationalLimit" runat="server"></asp:Label>
        </td>
    </tr>
    <tr id="tdHighRisk" runat="server">
        <td style="padding-left: 10px;">High risk athletic/recreational activities
            <asp:Label ID="lblAthletic" runat="server"></asp:Label>
        </td>
    </tr>
    <tr id="tdHEFactor" runat="server">
        <td style="padding-left: 10px;">Home environment
            <asp:Label ID="lblHEFactorComments" runat="server"></asp:Label>
        </td>
    </tr>
    <tr id="tdIllicitDrug" runat="server">
        <td style="padding-left: 10px;">Illicit drug use
            <asp:Label ID="lblDrugUsecomments" runat="server"></asp:Label>
        </td>
    </tr>
    <tr id="tdMarijuana" runat="server">
        <td style="padding-left: 10px;">Marijuana use
            <asp:Label ID="lblMarijuanaUse" runat="server"></asp:Label>
        </td>
    </tr>
    <tr id="tdNutrition" runat="server">
        <td style="padding-left: 10px;">Nutrition/Hydration issues
            <asp:Label ID="lblNutrition" runat="server"></asp:Label>
        </td>
    </tr>
    <tr id="tdPsycho" runat="server">
        <td style="padding-left: 10px;">Psychosocial challenges
            <asp:Label ID="lblPsychoChallenge" runat="server"></asp:Label>
        </td>
    </tr>
    <tr id="tdsedentary" runat="server">
        <td style="padding-left: 10px;">Sits most of the day or sedentary job
            <asp:Label ID="lblSitsMostofDaycomments" runat="server"></asp:Label>
        </td>
    </tr>
    <tr id="tdTobacco" runat="server">
        <td style="padding-left: 10px;">Tobacco use
            <asp:Label ID="lblTobaccoComments" runat="server"></asp:Label>
        </td>
    </tr>
    <tr id="tdOther" runat="server">
        <td style="padding-left: 10px;">Other -
            <asp:Label ID="lblOtherComments" runat="server"></asp:Label>
        </td>
    </tr>
</table>

<br />
<table id="tblPrecautions" runat="server" style="width: 80%;">
    <tr>
        <td style="font-weight: bold; width: 45%;">Precautions
        </td>
        <td></td>
    </tr>
      
    <tr id="trPrecautions" runat="server">
        <td colspan="2" style="padding-left: 10px;">
            <asp:Label ID="lblPrecautions" runat="server"></asp:Label>
        </td>
    </tr>
</table>

<br />
<table>
    <tr id="trAdvancedD" runat="server">
        <td style="font-weight: bold;">Advanced Directives
        </td>
        <td style="padding-left: 30px;">
            <asp:Label ID="lblAdvancedDirectives" runat="server"></asp:Label>
        </td>
    </tr>
    <tr id="trAdvancedDComments" runat="server">
        <td colspan="2" style="padding-left: 10px;">
            <asp:Label ID="lblAdvancedDirectivesComments" runat="server"></asp:Label>
        </td>
    </tr>

</table>
