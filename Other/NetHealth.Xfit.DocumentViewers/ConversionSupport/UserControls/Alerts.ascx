<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_Alerts" Codebehind="Alerts.ascx.cs" %>
<script language="javascript" type="text/javascript">
    $(function()
    {
        Alerts.Init();
        $('input.SubmitButton').bind('PreCheckPageValidity', function() { Alerts.AlertsAreSynced = false; });
        $('input.SubmitButton').bind('PostCheckPageValidity', Alerts.CheckForAlerts);
    });
</script>

<div id="alertsContainer" style="display:none;">    
    <div id="alertPad">&nbsp;</div>
    <div id="alertList">
        <div id="alertListTable">            
            <span class="header">Alerts</span>            
        </div>
    </div>
    <div id="alertToggle">
        <ul>
            <li>
                <div>
                    <img id="drawerClose" src="../images/DrawerClose.gif" style="display:none;" />
                    <img id="drawerOpen" src="../images/DrawerOpen.gif" style="display:none;" />
                    Alerts
                </div>
            </li>
        </ul>
    </div>
</div>

<asp:CustomValidator ID="alertsValidation" runat="server" ClientValidationFunction="Alerts.ValidateResponses" Display="None" ErrorMessage="All alerts must have a response." />