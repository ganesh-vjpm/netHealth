<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_PhysicalFindingDocumentViewer" Codebehind="PhysicalFindingDocumentViewer.ascx.cs" %>
<style>
     .borderTable td {
         border: 1px solid black;
         border-collapse: collapse;
     }
</style>

<div id="divMTE" runat="server">
    <br />
    <span class="bold" id="hdrMTE" runat="server">Muscle Tension Evaluation</span>
     <br />
    <div id="divMTEUnremarkable" runat="server" style="padding-left: 15px;">
        <label>
            <span>Muscle Tension Evaluation is Unremarkable 
            </span>
        </label>
        <br />
    </div>


    <div id="divMuscleTensionObserved" runat="server" style="padding-left: 15px;">
        <asp:Repeater runat="server" ID="rptMuscleTensionObserved" OnItemDataBound="rptMuscleTensionObserved_OnItemDataBound">
            <HeaderTemplate>
                <table class="borderTable" style="border-collapse: collapse; width: 100%;">
                    <tr>
                        <td style="width: 100%; padding-left: 10px;">
                            <b>Muscle Tension Observed:</b>
                        </td>
                    </tr>
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td style="width: 100%; padding-left: 10px;">
                        <asp:Label runat="server" ID="lblMuscleTensionObserved"></asp:Label>
                    </td>
                </tr>
            </ItemTemplate>
            <AlternatingItemTemplate>
                <tr>
                    <td style="width: 100%; padding-left: 10px;">
                        <asp:Label runat="server" ID="lblMuscleTensionObserved"></asp:Label>
                    </td>
                </tr>
            </AlternatingItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>
        <br />
    </div>



    <div id="divMTEComments" runat="server" style="padding-left: 15px;">
        <label>
            <span><strong>Muscle Tension Comments</strong></span><br />
            <asp:Label runat="server" ID="lblMTEComments"></asp:Label>
        </label>
        <br />
    </div>

    <div id="divMTELaryngealCarriageRest" runat="server" style="padding-left: 15px;">
        <label>
            <br />
            <span>Laryngeal carriage is
            <asp:Label  Font-Bold="true" runat="server" ID="lblMTELaryngealCarriageRest"></asp:Label>
                At Rest
            </span>

        </label>
        <br />
    </div>

    <div id="divMTELaryngealPalpationFindingsComments" runat="server" style="padding-left: 15px;">
        <label>
            <br />
            <span><strong>Laryngeal Palpation Findings</strong></span><br />
            <asp:Label runat="server" ID="lblMTELaryngealPalpationFindingsComments"></asp:Label>
        </label>
        <br />
    </div>
    <br />
</div>


<div id="divRS" runat="server">
    <span class="bold" id="hdrRS" runat="server">Respiratory System</span>

    <div id="divRSSufficienttoSupport" runat="server" style="padding-left: 15px;">
        <label>
            <span>Sufficient to Support Audible Speech:  
            <asp:Label runat="server" ID="lblRSSufficienttoSupport"></asp:Label>
            </span>
        </label>
        <br />
    </div>

    <div id="divRSObservedbreathingpatterns" runat="server" style="padding-left: 15px;">        
        <asp:Repeater runat="server" ID="rptRSObservedbreathingpatterns" OnItemDataBound="rptRSObservedbreathingpatterns_OnItemDataBound" >
            <HeaderTemplate>
                <table class="borderTable" style="border-collapse: collapse; width: 100%;">
                    <tr>
                        <td style="width: 30%; padding-right: 10px; padding-left: 10px; ">
                            <b>Observed Breathing Patterns</b>
                        </td>
                        <td style="width: 10%; padding-right: 10px; padding-left: 10px; ">
                            <b>At Rest</b>
                        </td>
                        <td style="width: 15%; padding-right: 10px; padding-left: 10px; ">
                            <b>Sustained Phonation</b>
                        </td>
                        <td style="width: 10%; padding-right: 10px; padding-left: 10px; ">
                            <b>Conversation</b>
                        </td>
                        <td style="width: 45%; padding-right: 10px; padding-left: 10px; ">
                            <b>Comments</b>
                        </td>
                    </tr>
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td style="width: 30%; padding-right: 10px; padding-left: 10px; ">
                        <asp:Label runat="server" ID="lblRSOBPValue"></asp:Label>
                    </td>
                    <td style="width: 10%; padding-right: 10px; padding-left: 10px; ">
                        <asp:Label runat="server" ID="lblRSOBPAtRest"></asp:Label>
                    </td>
                    <td style="width: 15%; padding-right: 10px; padding-left: 10px;">
                        <asp:Label runat="server" ID="lblRSOBPSustainedPhonation"></asp:Label>
                    </td>
                    <td style="width: 10%; padding-right: 10px; padding-left: 10px;">
                        <asp:Label runat="server" ID="lblRSOBPConversation"></asp:Label>
                    </td>
                    <td style="width: 45%; padding-right: 10px; padding-left: 10px;">
                        <asp:Label runat="server" ID="lblRSOBPComments"></asp:Label>
                    </td>
                </tr>
            </ItemTemplate>
            <AlternatingItemTemplate>
                <tr>
                    <td style="width: 30%; padding-right: 10px; padding-left: 10px; ">
                        <asp:Label runat="server" ID="lblRSOBPValue"></asp:Label>
                    </td>
                    <td style="width: 10%; padding-right: 10px; padding-left: 10px; ">
                        <asp:Label runat="server" ID="lblRSOBPAtRest"></asp:Label>
                    </td>
                    <td style="width: 15%; padding-right: 10px; padding-left: 10px; ">
                        <asp:Label runat="server" ID="lblRSOBPSustainedPhonation"></asp:Label>
                    </td>
                    <td style="width: 10%; padding-right: 10px; padding-left: 10px; ">
                        <asp:Label runat="server" ID="lblRSOBPConversation"></asp:Label>
                    </td>
                    <td style="width: 45%; padding-right: 10px; padding-left: 10px; ">
                        <asp:Label runat="server" ID="lblRSOBPComments"></asp:Label>
                    </td>
                </tr>
            </AlternatingItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>
        <br />
    </div>
    
    <div id="divRSSpeaksonResidualAir" runat="server" style="padding-left: 15px;">
        <label>
            <span>Speaks on Residual Air:  
            <asp:Label Font-Bold="true" runat="server" ID="lblRSSpeaksonResidualAir"></asp:Label>
            </span>
        </label>
       
    </div>
    <div id="divRSInspiratoryStridor" runat="server" style="padding-left: 15px;">
        <label>
            <span>Inspiratory Stridor: 
            <asp:Label Font-Bold="true" runat="server" ID="lblRSInspiratoryStridor"></asp:Label>
            </span>
        </label>
    </div>
    <div id="divRSExpiratoryStridor" runat="server" style="padding-left: 15px;">
        <label>
            <span>Expiratory Stridor:  
            <asp:Label  Font-Bold="true" runat="server" ID="lblRSExpiratoryStridor"></asp:Label>
            </span>
        </label>
    </div>
    <div id="divRSShortPhrasing" runat="server" style="padding-left: 15px;">
        <label>
            <span>Short Phrasing:  
            <asp:Label  Font-Bold="true" runat="server" ID="lblRSShortPhrasing"></asp:Label>
            </span>
        </label>
    </div>

    <div id="divRSComments" runat="server" style="padding-left: 15px;">
        <br />
        <label>
            <span><strong>Respiratory System Comments</strong></span><br />
            <asp:Label runat="server" ID="lblRSComments"></asp:Label>
        </label>
    </div>
    <br />
</div>

<div id="divPA" runat="server">
    <span class="bold" id="hdrPA" runat="server">Postural Alignment</span>

    <div id="divPAPosturalDeviations" runat="server" style="padding-left: 15px;">
        <asp:Label runat="server" ID="lblPANoPosturalDeviations" Text="No postural deviations identified."></asp:Label>
        <asp:Repeater runat="server" ID="rptPosturalDeviations" OnItemDataBound="rptPosturalDeviations_OnItemDataBound" >
            <HeaderTemplate>
                <table class="borderTable" style="border-collapse: collapse; width: 100%;">
                    <tr>
                        <td style="width: 30%; padding-right: 20px; padding-left: 10px;">
                            <b>Postural Deviations</b>
                        </td>
                        <td style="width: 70%; padding-right: 20px; padding-left: 10px;">
                            <b>Comments</b>
                        </td>                        
                    </tr>
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td style="width: 30%; padding-right: 20px; padding-left: 10px;">
                        <asp:Label runat="server" ID="lblPAPosturalDeviations"></asp:Label>
                    </td>
                    <td style="width: 70%; padding-right: 20px; padding-left: 10px;">
                        <asp:Label runat="server" ID="lblPAPosturalDeviationsComments"></asp:Label>
                    </td>                    
                </tr>
            </ItemTemplate>
            <AlternatingItemTemplate>
                <tr>
                    <td style="width: 30%; padding-right: 20px; padding-left: 10px;">
                        <asp:Label runat="server" ID="lblPAPosturalDeviations"></asp:Label>
                    </td>
                    <td style="width: 70%; padding-right: 20px; padding-left: 10px;">
                        <asp:Label runat="server" ID="lblPAPosturalDeviationsComments"></asp:Label>
                    </td>                    
                </tr>
            </AlternatingItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>
        <br />
    </div>

    <div id="divPAComments" runat="server" style="padding-left: 15px;">
        <label>
            <span><strong>Postural Alignment Comments</strong></span><br />
            <asp:Label runat="server" ID="lblPAComments"></asp:Label>
        </label>
    </div>
</div>