<%@ Control Language="C#" AutoEventWireup="true" Inherits="ConsoleAlerts" Codebehind="ConsoleAlerts.ascx.cs" %>
<script type="text/javascript">

  var consoleAlerts;  

    $(function () {
    var $MainContent = $("#MainContent");
    if ($MainContent.length == 0)
        $MainContent = $("#WoundMainContent");
    if ($MainContent.length == 0)
        $MainContent = $("#MainContentTabPage");
    consoleAlerts = new AlertsEngine($MainContent);
    $('input.SubmitButton').bind('PreCheckPageValidity', function () { consoleAlerts.AlertsAreSynced = false; });
    $('input.SubmitButton').bind('PostCheckPageValidity', consoleAlerts.CheckForAlerts);
      $('.DoneWithMeds').bind('PreCheckPageValidity', function () { consoleAlerts.AlertsAreSynced = false; });
      $('.DoneWithMeds').bind('click', consoleAlerts.CheckForAlerts);
  });
</script>

<asp:CustomValidator ID="alertsValidation" runat="server" ClientValidationFunction="consoleAlerts.ValidateResponses" Display="None" ErrorMessage="All alerts must have a response." />