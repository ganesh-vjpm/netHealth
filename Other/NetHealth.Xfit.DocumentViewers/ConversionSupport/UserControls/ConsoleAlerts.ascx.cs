using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.BasePages;
using NetHealth.WoundExpert.Alerts;
using NetHealth.EHR.Domain.Contracts.Alerts;
using NetHealth.EHR.Domain.Models.Alert;
using NetHealth.WoundExpert.ExtensionMethods;
using NetHealth.WoundExpert.Collections;
using NetHealth.WoundExpert.Security;
using NetHealth.WoundExpert.Tasks;

public partial class ConsoleAlerts : NetHealthUserControl, IAlertsEditor
{
    #region Control Events  

    protected override void OnPreRender(EventArgs e)
    {
        this.RegisterApplicationClientScriptInclude("ConsoleAlerts.js");
        this.RegisterApplicationStyleSheet("ConsoleAlerts.css");
        base.OnPreRender(e);
    }

    #endregion

    #region IAlertsEditor Members

    public bool ShouldCheck
    {
        get { return Request.Form["alerts.CheckForAlerts"].HasValue(); }
    }

    public bool ShouldProcess
    {
        get { return Request.Form["alerts.ProcessAlertResponses"].HasValue(); }
    }

    public List<ActionTestResults> TestResults(ApplicationContext context, object testData)
    {
        var facilityAlerts = AlertRepository.GetAll(CurrentFacility.FacilityID);
        ActionTestResults result;
        var results = new List<ActionTestResults>();
        var engine = new ActionEngine<ITestableAction>(context, new AlertRepository(), testData, CurrentFacility.Settings);
        engine.Run();

        foreach (var action in engine.Actions)
        {
            result = action.TestInvoke(context);
            result.Type = action.GetType().Name;

            var facAlert = facilityAlerts.Where(a => a.AlertType == result.Type).FirstOrDefault();

            if (!AlertRepository.GetAlertByVisit(context.UserID, context.VisitID, result.Type, context.PatientID))
            {
                if (facAlert != null)
                {
                    //If there are no roles, or the user has one of the roles associated  with alert, show it
                    if (facAlert.Roles.Count == 0 || WoundExpertUser.IsInRole(facAlert.Roles))
                    {
                        result.ForRoles = facAlert.Roles;
                        result.ReferenceInformation = facAlert.ReferenceInformation;
                        result.SourceAttribute = facAlert.SourceAttribute;
                        result.DeveloperIntervention = facAlert.DeveloperIntervention;
                        result.FundingSource = facAlert.FundingSource;
                        result.ReleaseRevisionDates = facAlert.ReleaseRevisionDates;
                        results.Add(result);
                    }
                }
                else
                    results.Add(result);
            }
        }

        //Check if there were actions tha trigger, but none added to the results because the current user shouldn't see them for some reason
        //In this case, add a dummy alert so that 'ProcessResults' could still be triggered to do any processing that is needed there for the
        //alerts that were triggered but not seen by the user
        if (engine.Actions.Count > 0 && results.Count == 0)
        {
            results.Add(new ActionTestResults { Type = "FakeAlert" });
        }

        return results;
    }

  public void ProcessResponses(ApplicationContext context, object testData)
  {
    Dictionary<string, List<ActionTestResponse>> responses = new Dictionary<string,List<ActionTestResponse>>();
    var engine = new ActionEngine<ITestableAction>(context, new AlertRepository(), testData, CurrentFacility.Settings);
    ActionTestResponse testResponse;    
    string type;
    string ID;
    string response;
    string responseReason;
    List<AlertMetaData> facilityAlerts = new List<AlertMetaData>();

    foreach(string item in Request.Form)
    {
      if(item.StartsWith("alerts.typedef"))
      {
        var typeParts = Request.Form[item].Split('.');
        type = typeParts[0];
        ID = typeParts[1];
        response = Request.Form[String.Format("alerts.{0}.{1}.Response", type, ID)];
        responseReason = Request.Form[String.Format("alerts.{0}.{1}.ResponseReason", type, ID)];
        testResponse = new ActionTestResponse { TestResultID = ID, Response = response, ResponseReason = responseReason };

        if (response.ToLower() != "ack")
        {
            var wasAlertLogged = AlertRepository.GetAlertByVisit(context.UserID, context.VisitID, type, context.PatientID);//If the alert was already logged w.r.t to an alert type and visit id for a patient.
            var wasAlertLoggedAndDeleted = AlertRepository.GetDeletedAlertByVisit(context.UserID, context.VisitID, type, context.PatientID);//if Alert was not previously was logged and then deleted                                                                                                                                            
            if (!wasAlertLoggedAndDeleted && !wasAlertLogged) //if Alert was not previously was logged and then deleted
                AlertRepository.LogAlertByVisitAdd(context.UserID, context.VisitID, type, context.PatientID); //Add it
            else
                AlertRepository.LogAlertByVisitUpdate(context.UserID, context.VisitID, type, context.PatientID); //update it
        }

        if(responses.ContainsKey(type))
          responses[type].Add(testResponse);
        else
          responses.Add(type, new List<ActionTestResponse>{testResponse});
      }
    }    
    
    engine.Run();

    if (engine.Actions.Count > 0)
      facilityAlerts = AlertRepository.GetAll(CurrentFacility.FacilityID);

    foreach (var action in engine.Actions)
    {
      //If there is a response, treat it as normal
      if (responses.ContainsKey(action.GetType().Name))
        action.Invoke(context, responses[action.GetType().Name],CurrentFacility.Settings);
      else
      {
        //No response.  Check to see if there was an alert that wasn't shown to the user because they didn't have the right role.
        AlertMetaData facAlert = (AlertMetaData)facilityAlerts.Where(a => a.AlertType == action.GetType().Name).FirstOrDefault();

        if (facAlert != null && facAlert.Roles.Count > 0 && !WoundExpertUser.IsInRole(facAlert.Roles))
        {
          //User doesn't have the right users roles to see the alert.  Add a task.
          var alert = (IAlert)action;
          alert.GenerateTask(context, facAlert,CurrentFacility.Settings);
        }
      }
    }
  }

  public void InvokeAlerts(ApplicationContext context, object newData)
  {    
    var engine = new ActionEngine(context, new AlertRepository(), newData, CurrentFacility.Settings);
    engine.Run();
    engine.Actions.ForEach(action => action.Invoke(context));    
  }

  public void CompleteAlerts(ApplicationContext context, object newData)
  {
    var alertRepo = new AlertRepository();
    var prevfilters = alertRepo.GetFilters(CurrentFacility.FacilityID)
                  .Where(filter => filter.TypeListeners.Contains(newData.GetType()))
                  .ToList();
    var currentFilters = alertRepo.GetFilters(CurrentFacility.FacilityID)
                  .Where(filter => filter.TypeListeners.Contains(newData.GetType()))
                  .ToList();

    var preStateEngine = new FilterEngine(prevfilters, context);
    preStateEngine.Run(newData.GetType(), CurrentFacility.Settings);

    var currentStateEngine = new FilterEngine(currentFilters, context);
    currentStateEngine.Run(newData, CurrentFacility.Settings);

    var prevTrueFilters = preStateEngine.SuccesfulFilters;
    var currentTrueFilters = currentStateEngine.SuccesfulFilters;    

    foreach (var filter in prevTrueFilters.Except(currentTrueFilters, new IFilterComparer()))
    {      
      foreach (var action in alertRepo.GetActions(CurrentFacility.FacilityID, filter))
      {
        action.DecisionData = filter.DecisionData;
        action.Complete(context);
      }
    }
  }

  public void CompleteAlerts(ApplicationContext context, object currentData, object newData)
  {    
    var alertRepo = new AlertRepository();
    var prevfilters = alertRepo.GetFilters(CurrentFacility.FacilityID)
                  .Where(filter => filter.TypeListeners.Contains(newData.GetType()))
                  .ToList();
    var currentFilters = alertRepo.GetFilters(CurrentFacility.FacilityID)
                  .Where(filter => filter.TypeListeners.Contains(newData.GetType()))
                  .ToList();

    var preStateEngine = new FilterEngine(prevfilters, context);
    preStateEngine.Run(currentData, CurrentFacility.Settings);
    
    var currentStateEngine = new FilterEngine(currentFilters, context);    
    currentStateEngine.Run(newData, CurrentFacility.Settings);    

    var prevTrueFilters = preStateEngine.SuccesfulFilters;
    var currentTrueFilters = currentStateEngine.SuccesfulFilters;    

    foreach (var filter in prevTrueFilters.Except(currentTrueFilters, new IFilterComparer()))
    {      
      foreach (var action in alertRepo.GetActions(CurrentFacility.FacilityID, filter))
      {
        action.DecisionData = filter.DecisionData;
        action.Complete(context);
      }
    }
  }

  public void RemoveAlerts(ApplicationContext context, object removedData)
  {
    var alertRepo = new AlertRepository();
    var filters = alertRepo.GetFilters(CurrentFacility.FacilityID)
                  .Where(filter => filter.TypeListeners.Contains(removedData.GetType()))
                  .ToList();
    
    foreach (var filter in filters)    
      foreach (var action in alertRepo.GetActions(CurrentFacility.FacilityID, filter))
      
        action.Remove(context, removedData);      
    
  }

  public void DeleteAlerts(ApplicationContext context, object removedData)
  {
      var alertRepo = new AlertRepository();
      var filters = alertRepo.GetFilters(context.FacilityID)
                    .Where(filter => filter.TypeListeners.Contains(removedData.GetType()))
                    .ToList();

      foreach (var filter in filters)
          foreach (var action in alertRepo.GetActions(context.FacilityID, filter))
              AlertRepository.DeleteAlertLogByVisit(context.VisitID, action.GetType().Name, context.PatientID);
  }
  #endregion    
}
