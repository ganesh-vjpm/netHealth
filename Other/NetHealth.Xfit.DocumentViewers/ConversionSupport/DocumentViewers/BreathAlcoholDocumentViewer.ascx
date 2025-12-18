<%@ Control Language="C#" AutoEventWireup="true" Inherits="DocumentViewers_BreathAlcoholDocumentViewer" Codebehind="BreathAlcoholDocumentViewer.ascx.cs" %>
<div class="document_BreathAlcohol editor-inline">
    <h3 class="ContentGroupTitle">
        General
    </h3>
    <hr/>

    <div class="row">
        <div class="small-4 columns" style="font-weight: bold;">
            Test Date:
        </div>
        <div class="small-2 columns end">
            <asp:Label runat="server" ID="lblTestDate"></asp:Label>
        </div>
    </div>
    <br />

    <div class="row">
        <div class="small-4 columns" style="font-weight: bold;">
           Test Time:
        </div>
        <div class="small-2 columns end">
            <asp:Label runat="server" ID="lblTestTime"></asp:Label>
        </div>
    </div>
    <br />

    <div class="row">
        <div class="small-4 columns" style="font-weight: bold;">
           Testing Reason:
        </div>
        <div class="small-3 columns end">
            <asp:Label runat="server" ID="lblTestReason"></asp:Label>
        </div>
    </div>
    <br />

    <div class="row">
        <div class="small-4 columns" style="font-weight: bold;">
           Test Result:
        </div>
        <div class="small-3 columns end">
            <asp:Label runat="server" ID="lblTestResult"></asp:Label>
        </div>
    </div>
    <br />

    <div class="row">
        <div class="small-4 columns" style="font-weight: bold;">
           DOT Category:
        </div>
        <div class="small-6 columns end">
            <asp:Label runat="server" ID="lblDotCategory"></asp:Label>
        </div>
    </div>
    <br />

    <div class="row">
        <div class="small-4 columns" style="font-weight: bold;">
           Examiner:
        </div>
        <div class="small-3 columns end">
            <asp:Label runat="server" ID="lblExaminer"></asp:Label>
        </div>
    </div>
    <br />

    <div class="row">
        <div class="small-4 columns" style="font-weight: bold;">
           This is a confirmation test:
        </div>
        <div class="small-2 columns end">
            <asp:Label runat="server" ID="lblConfirmationTest"></asp:Label>
        </div>
    </div>
    <br />

    <h3 class="ContentGroupTitle">
        Results
    </h3>
    <hr/>

    <div class="row">
        <div class="small-4 columns" style="font-weight: bold;">
           Results:
        </div>
        <div class="small-6 columns end">
            <asp:Label runat="server" ID="lblResults"></asp:Label>
        </div>
    </div>
    <br />

    <div class="row">
        <div class="small-4 columns" style="font-weight: bold;">
           Next Due:
        </div>
        <div class="small-2 columns end">
            <asp:Label runat="server" ID="lblNextDue"></asp:Label>
        </div>
    </div>
</div>