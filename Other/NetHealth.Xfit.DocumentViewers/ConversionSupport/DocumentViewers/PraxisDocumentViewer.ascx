<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_PraxisDocumentViewer" Codebehind="PraxisDocumentViewer.ascx.cs" %>

<style>
    .borderTable td {
        border: 1px solid black;
        border-collapse: collapse;
    }
</style>

<div id="divNPADomain" runat="server">
    <br />
    <span class="bold" id="Span1" runat="server">Praxis</span><br />
    <span id="hdrNPADomain" runat="server">Normal Praxis across Domain</span>
</div>

<div id="divSpeech" runat="server">
    <br />
    <span class="bold" id="hdrSpeech" runat="server">Speech</span><br /><br />

    <div id="divSpeechPF" runat="server" style="padding-left: 15px;">
        <asp:Repeater runat="server" ID="rptSpeechPF" OnItemDataBound="rptSpeechPF_OnItemDataBound">
            <HeaderTemplate>
                <table class="borderTable" style="border-collapse: collapse; width: 100%;">
                    <tr>
                        <td style="width: 100%; padding-left: 10px;">
                            <b>Positive Findings:</b>
                        </td>
                    </tr>
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td style="width: 100%; padding-left: 10px;">
                        <asp:Label runat="server" ID="lblSpeechPF"></asp:Label>
                    </td>
                </tr>
            </ItemTemplate>
            <AlternatingItemTemplate>
                <tr>
                    <td style="width: 100%; padding-left: 10px;">
                        <asp:Label runat="server" ID="lblSpeechPF"></asp:Label>
                    </td>
                </tr>
            </AlternatingItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>
        <br />
    </div>

    <div id="divSpeechNF" runat="server" style="padding-left: 15px;">
        <asp:Repeater runat="server" ID="rptSpeechNF" OnItemDataBound="rptSpeechNF_OnItemDataBound">
            <HeaderTemplate>
                <table class="borderTable" style="border-collapse: collapse; width: 100%;">
                    <tr>
                        <td style="width: 100%; padding-left: 10px;">
                            <b>Negative Findings:</b>
                        </td>
                    </tr>
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td style="width: 100%; padding-left: 10px;">
                        <asp:Label runat="server" ID="lblSpeechNF"></asp:Label>
                    </td>
                </tr>
            </ItemTemplate>
            <AlternatingItemTemplate>
                <tr>
                    <td style="width: 100%; padding-left: 10px;">
                        <asp:Label runat="server" ID="lblSpeechNF"></asp:Label>
                    </td>
                </tr>
            </AlternatingItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>
        <br />
    </div>


    <div id="divSpeechComments" runat="server" style="padding-left: 15px;">
        <label>
            <span><strong>Speech Comments</strong></span><br /><br />
            <asp:Label runat="server" ID="lblSpeechComments"></asp:Label>
        </label>        
    </div>    
</div>


<div id="divIdeational" runat="server">
    <br />
    <br />
    <span class="bold" id="hdrIdeational" runat="server">Ideational</span><br /><br />

    <div id="divIdeationalPF" runat="server" style="padding-left: 15px;">
        <asp:Repeater runat="server" ID="rptIdeationalPF" OnItemDataBound="rptIdeationalPF_OnItemDataBound">
            <HeaderTemplate>
                <table class="borderTable" style="border-collapse: collapse; width: 100%;">
                    <tr>
                        <td style="width: 100%; padding-left: 10px;">
                            <b>Positive Findings:</b>
                        </td>
                    </tr>
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td style="width: 100%; padding-left: 10px;">
                        <asp:Label runat="server" ID="lblIdeationalPF"></asp:Label>
                    </td>
                </tr>
            </ItemTemplate>
            <AlternatingItemTemplate>
                <tr>
                    <td style="width: 100%; padding-left: 10px;">
                        <asp:Label runat="server" ID="lblIdeationalPF"></asp:Label>
                    </td>
                </tr>
            </AlternatingItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>
        <br />
    </div>

    <div id="divIdeationalNF" runat="server" style="padding-left: 15px;">
        <asp:Repeater runat="server" ID="rptIdeationalNF" OnItemDataBound="rptIdeationalNF_OnItemDataBound">
            <HeaderTemplate>
                <table class="borderTable" style="border-collapse: collapse; width: 100%;">
                    <tr>
                        <td style="width: 100%; padding-left: 10px;">
                            <b>Negative Findings:</b>
                        </td>
                    </tr>
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td style="width: 100%; padding-left: 10px;">
                        <asp:Label runat="server" ID="lblIdeationalNF"></asp:Label>
                    </td>
                </tr>
            </ItemTemplate>
            <AlternatingItemTemplate>
                <tr>
                    <td style="width: 100%; padding-left: 10px;">
                        <asp:Label runat="server" ID="lblIdeationalNF"></asp:Label>
                    </td>
                </tr>
            </AlternatingItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>
        <br />
    </div>


    <div id="divIdeationalComments" runat="server" style="padding-left: 15px;">
        <label>
            <span><strong>Ideational Comments</strong></span><br /><br />
            <asp:Label runat="server" ID="lblIdeationalComments"></asp:Label>
        </label>        
    </div>    
</div>


<div id="divIdeomotorLimb" runat="server">
    <br /><br />
    <span class="bold" id="hdrIdeomotorLimb" runat="server">Ideomotor/Limb</span><br /><br />

    <div id="divIdeomotorLimbPF" runat="server" style="padding-left: 15px;">
        <asp:Repeater runat="server" ID="rptIdeomotorLimbPF" OnItemDataBound="rptIdeomotorLimbPF_OnItemDataBound">
            <HeaderTemplate>
                <table class="borderTable" style="border-collapse: collapse; width: 100%;">
                    <tr>
                        <td style="width: 100%; padding-left: 10px;">
                            <b>Positive Findings:</b>
                        </td>
                    </tr>
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td style="width: 100%; padding-left: 10px;">
                        <asp:Label runat="server" ID="lblIdeomotorLimbPF"></asp:Label>
                    </td>
                </tr>
            </ItemTemplate>
            <AlternatingItemTemplate>
                <tr>
                    <td style="width: 100%; padding-left: 10px;">
                        <asp:Label runat="server" ID="lblIdeomotorLimbPF"></asp:Label>
                    </td>
                </tr>
            </AlternatingItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>
        <br />
    </div>

    <div id="divIdeomotorLimbNF" runat="server" style="padding-left: 15px;">
        <asp:Repeater runat="server" ID="rptIdeomotorLimbNF" OnItemDataBound="rptIdeomotorLimbNF_OnItemDataBound">
            <HeaderTemplate>
                <table class="borderTable" style="border-collapse: collapse; width: 100%;">
                    <tr>
                        <td style="width: 100%; padding-left: 10px;">
                            <b>Negative Findings:</b>
                        </td>
                    </tr>
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td style="width: 100%; padding-left: 10px;">
                        <asp:Label runat="server" ID="lblIdeomotorLimbNF"></asp:Label>
                    </td>
                </tr>
            </ItemTemplate>
            <AlternatingItemTemplate>
                <tr>
                    <td style="width: 100%; padding-left: 10px;">
                        <asp:Label runat="server" ID="lblIdeomotorLimbNF"></asp:Label>
                    </td>
                </tr>
            </AlternatingItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>
        <br />
    </div>


    <div id="divIdeomotorLimbComments" runat="server" style="padding-left: 15px;">
        <label>
            <span><strong>Ideomotor/Limb Comments</strong></span><br /><br />
            <asp:Label runat="server" ID="lblIdeomotorLimbComments"></asp:Label>
        </label>        
    </div>    
</div>

<div id="divPraxisComments" runat="server">
    <label>
        <br />
        <br />
        <span><strong>Praxis Comments</strong></span><br /><br />
        <asp:Label runat="server" ID="lblPraxisComments"></asp:Label>
    </label>
    <br />
</div>
