<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_PhysicianCommunicationDocumentViewer" Codebehind="PhysicianCommunicationDocumentViewer.ascx.cs" %>
<style>
    
     .mainTable {
         width: 100%;
     }

    .mainTable th {
        text-align: left;
        color: #505050;
    }

    .mainTable tr td:nth-child(1) {
        text-align: left;
        width: 80%;
        padding-left: 20px;
    }

    .mainTable tr td:nth-child(2) {
        text-align: left;
        width: 20%;
        padding-left: 7px;
    }

    .signatureLabel {
        padding-top: -3px;
    }

    .hr {
        padding-top: 2px;
    }
</style>
<br />
<div id="divPhysician" runat="server">
    <div class="bold">To: <asp:Label runat="server" ID="lblToPhysician"></asp:Label></div>
</div>

<div id="divDiagnosisHeader" runat="server" >
    <table class="mainTable">
        <tr>
            <th>Diagnosis Description</th>
            <th id="thOnsetDate" runat="server">Onset Date</th>
        </tr>
        <asp:Repeater runat="server" ID="rptDiagnoses" OnItemDataBound="rptDiagnoses_OnItemDataBound">
            <ItemTemplate>
                <tr>
                    <td>
                        <b><asp:Label runat="server" ID="lblCode"></asp:Label></b><asp:Label runat="server" ID="lblDescription"></asp:Label>
                    </td>
                    <td>
                        <asp:Label runat="server" ID="lblOnsetDate"></asp:Label>
                    </td>
                </tr>
            </ItemTemplate>
        </asp:Repeater>
    </table>
</div>
<br />

<div id="divCommunicationMessage" runat="server">
    <div class="bold">Message</div>
    <div><asp:Label runat="server" ID="lblPhysicianCommunicationMessage"></asp:Label></div>
</div>
