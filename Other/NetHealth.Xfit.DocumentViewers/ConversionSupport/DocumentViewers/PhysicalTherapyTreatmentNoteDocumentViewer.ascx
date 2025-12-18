<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_PhysicalTherapyTreatmentNoteDocumentViewer" Codebehind="PhysicalTherapyTreatmentNoteDocumentViewer.ascx.cs" %>
<WoundExpert:ContentGroup ID="cgItems" runat="server">
    <table id="tblMain" runat="server" class="WholePage">
        <tr id="trTreatmentModality" runat="server">
            <td>
                Treatment Modality:
            </td>
            <td>
               <asp:Label ID="lblTreatmentModality" runat="server"></asp:Label> 
            </td>
        </tr>                  
        <tr id="trStartTime" runat="server">
            <td>
                Start Time:
            </td>
            <td>
                <asp:Label ID="lblStartTime" runat="server"></asp:Label>
            </td>
        </tr>
        <tr id="trStopTime" runat="server">
            <td>
                Stop Time:
            </td>
            <td>
                <asp:Label ID="lblStopTime" runat="server"></asp:Label>
            </td>
        </tr>
        <tr id="trExercise" runat="server">
            <td>
                Exercise:
            </td>
            <td>
                <asp:Label ID="lblExercise" runat="server"></asp:Label>
            </td>
        </tr>
        <tr id="trLocation" runat="server">
            <td>
                Location:
            </td>
            <td>
                <asp:Label ID="lblLocation" runat="server"></asp:Label>
            </td>
        </tr>
        <tr id="trSet" runat="server">
            <td>
                Set:
            </td>
            <td>
                <asp:Label ID="lblSet" runat="server"></asp:Label>
            </td>
        </tr>
        <tr id="trReps" runat="server">
            <td>
                Reps:
            </td>
            <td>
                <asp:Label ID="lblReps" runat="server"></asp:Label>
            </td>
        </tr>
        <tr id="trWeight" runat="server">
            <td>
                Weight:
            </td>
            <td>
                <asp:Label ID="lblWeight" runat="server"></asp:Label>
            </td>
        </tr>
    </table>
</WoundExpert:ContentGroup>