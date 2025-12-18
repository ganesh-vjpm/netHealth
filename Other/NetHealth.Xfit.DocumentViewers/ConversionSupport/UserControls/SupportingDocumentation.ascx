<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_SupportingDocumentation" Codebehind="SupportingDocumentation.ascx.cs" %>
<style type="text/css">
  .vd /* vertical divider */
  {
	    background-repeat: repeat-y; 
	    background-position:center; 
	    background-image:url(../images/vertical_rule.gif);
  }
  .cenx {text-align: center;}
  .bxcen {margin-left: auto; margin-right: auto; border: none; padding: 0;}
  .PopUpBodyNoBg h2
  {
      text-indent: 18px;
      margin: 0;
      margin-bottom: 20px;
      background-color: #00238a;
      color: #fff;
      font-size: 13px;
      font-weight: bold;
      text-align: center;
      vertical-align: top;
      line-height: 20px;
  }

  .PopUpBodyNoBg
  {
      border: 2px solid #00238a;
  }

  .PopUpFooter
  {
      text-align: center;
      margin-top: 10px;
      margin-bottom: 10px;
  }

  .PopUpFooter *
  {
      vertical-align: top;
  }
  input:disabled {
	zoom: 1;
	filter: alpha(opacity=50);
	opacity: 0.5;
  }
  /**********************************************************************************************************************************
  /* Date Control styles */
  /**********************************************************************************************************************************/
  .ajax__calendar_container {padding:4px;cursor:default;width:170px;font-size:11px;text-align:center;font-family:tahoma,verdana,helvetica;}
  .ajax__calendar_body {height:139px;width:170px;position:relative;overflow:hidden;margin:auto;}
  .ajax__calendar_days, .ajax__calendar_months, .ajax__calendar_years {top:0px;left:0px;height:139px;width:170px;position:absolute;text-align:center;margin:auto;}
  .ajax__calendar_container TABLE {padding:0px;margin:0px;font-size:11px;}
  .ajax__calendar_container TD {padding:0px;margin:0px;font-size:11px;}
  .ajax__calendar_header {height:20px;width:100%;}
  .ajax__calendar_prev {cursor:pointer;width:15px;height:15px;float:left;background-repeat:no-repeat;background-position:50% 50%;background-image:url(../images/MSAJAXCalendarLeftArrow.gif);}
  .ajax__calendar_next {cursor:pointer;width:15px;height:15px;float:right;background-repeat:no-repeat;background-position:50% 50%;background-image:url(../images/MSAJAXCalendarRightArrow.gif);}
  .ajax__calendar_title {cursor:pointer;font-weight:bold; margin-left:15px; margin-right:15px;}
  .ajax__calendar_footer {height:15px;}
  .ajax__calendar_today {cursor:pointer;padding-top:3px;}
  .ajax__calendar_dayname {height:17px;width:17px;text-align:right;padding:0 2px;}
  .ajax__calendar_day {height:17px;width:18px;text-align:right;padding:0 2px;cursor:pointer;}
  .ajax__calendar_month {height:44px;width:40px;text-align:center;cursor:pointer;overflow:hidden;}
  .ajax__calendar_year {height:44px;width:40px;text-align:center;cursor:pointer;overflow:hidden;}

  .ajax__calendar .ajax__calendar_container {border:1px solid #646464;background-color:#ffffff;color:#000000;}
  .ajax__calendar .ajax__calendar_footer {border-top:1px solid #f5f5f5;}
  .ajax__calendar .ajax__calendar_dayname {border-bottom:1px solid #f5f5f5;}
  .ajax__calendar .ajax__calendar_day {border:1px solid #ffffff;}
  .ajax__calendar .ajax__calendar_month {border:1px solid #ffffff;}
  .ajax__calendar .ajax__calendar_year {border:1px solid #ffffff;}

  .ajax__calendar .ajax__calendar_active .ajax__calendar_day {background-color:#edf9ff;border-color:#0066cc;color:#0066cc;}
  .ajax__calendar .ajax__calendar_active .ajax__calendar_month {background-color:#edf9ff;border-color:#0066cc;color:#0066cc;}
  .ajax__calendar .ajax__calendar_active .ajax__calendar_year {background-color:#edf9ff;border-color:#0066cc;color:#0066cc;}

  .ajax__calendar .ajax__calendar_other .ajax__calendar_day {background-color:#ffffff;border-color:#ffffff;color:#646464;}
  .ajax__calendar .ajax__calendar_other .ajax__calendar_year {background-color:#ffffff;border-color:#ffffff;color:#646464;}

  .ajax__calendar .ajax__calendar_hover .ajax__calendar_day {background-color:#edf9ff;border-color:#daf2fc;color:#0066cc;}
  .ajax__calendar .ajax__calendar_hover .ajax__calendar_month {background-color:#edf9ff;border-color:#daf2fc;color:#0066cc;}
  .ajax__calendar .ajax__calendar_hover .ajax__calendar_year {background-color:#edf9ff;border-color:#daf2fc;color:#0066cc;}

  .ajax__calendar .ajax__calendar_hover .ajax__calendar_today {color:#0066cc;}
</style>
<script language="javascript" type="text/javascript" src="../include/underscore.min.js"></script>
<script language="javascript" type="text/javascript" src="../include/SupportingDocumentation.js"></script>
<script type="text/template" id="tblDoc-OneCellDocumentationTemplate">
  <td colspan="5" align="center" valign="top">
    <div id="divSuggestedDocumentation" style="padding-top: 15px;">
    </div>
  </td>
</script>
<script type="text/template" id="tblDoc-TwoCellDocumentationTemplate">
  <td colspan="2" align="center" valign="top" width="49%">
    <div id="divSuggestedDocumentation">
    </div>
  </td>
  <td class="vd">
  </td>
  <td colspan="2" align="center" valign="top">
    <div id="divOptionalDocumentation">
    </div>
  </td>
</script>
<script type="text/template" id="tblDoc-HeaderTemplate">
  <table {% if(type == "Suggested" || type == "Optional") { %} style="width:340px;"{% } %}>
    <tr>
      {% if(type == "Suggested") {
            if(len > 0) { %}
      <td style="float:right; text-align:left;">
            {% } else { %}
      <td style="text-align:center;">
            {% } %}
      {% } else { %}
      <td style="text-align:left;">
      {% } %}
        <ul id="ul{{type}}" style="list-style-type: none; padding-left:0; margin-top:0px;">
          <li>
            <input id="chk{{type}}Documentation" type="checkbox" onclick="ChkUpdate{{type}}(this);" checked="checked" disabled="disabled" />
            <label for="chk{{type}}Documentation" style="text-decoration:underline;">{{alias}} Documentation</label>
          </li>
          <li>&nbsp;</li>
        </ul>
      </td>
    </tr>
  </table>
</script>

<script type="text/template" id="tblDoc-ItemTemplate">
  <li>
    {% if(enabled) { %}
      <input type="checkbox" id="chkDocumentType" onclick="ChkUpdate(this);" />
    {% } else { %}
      <input type="checkbox" id="chkDocumentType" onclick="ChkUpdate(this);" disabled="disabled" />
    {% } %}
    <label for="chkDocumentType">{{ documentName }}</label>
  </li>
  <li style="padding-left: 20px;" runat="server" id="liDocumentDetails">
    {% if (count == 0) { %}
      0 documents available.
    {% 
    } else if (count == 1)
    {
      if (signed) { %}
        1 document available. 1 selected.
      {% }
      else { %}
        1 document available. 0 selected.
      {% }
    }
    else
    {
      if (signed) { %}
        {{ count }} documents available. {{ count }} selected.
      {% }
      else { %}
        {{ count }} documents available. 0 selected.";
      {% }
    } %}
  </li>
</script>
<script type="text/template" id="tblPreviewDoc-HeaderTemplate">
  <table id="tblPreviewDocuments" style="width:100%">
    
  </table>
</script>
<script type="text/template" id="tblPreviewDoc-ItemTemplate-Left">

  {% if (index % 2 != 0) { %}
    <tr style="background-color: #E1EEFA; vertical-align:text-top;">
  {% } else { %}
    <tr style="vertical-align:text-top;">
  {% } %}
    <td style="padding-right:15px; text-align:justify;">
      <input id="{{ index }}chkPreviewVisit" name="{{ index }}chkPreviewVisit" type="checkbox" onclick="ChkUpdatePreviewDocumentsForVisit(this);" disabled="disabled" />
      <label for="{{ index }}chkPreviewVisit" id="{{ index }}lblPreviewVisit" style="text-decoration:underline;">{{ visitDate }}</label>
    </td>
    <td style="text-align:left; width:50%;">
      <ul id="{{ index }}ulPreviewDocuments" style="list-style-type: none; padding-left:0;">
      </ul>
    </td>
  </tr>
</script>
<script type="text/template" id="tblPreviewDoc-ItemTemplate-Right">
  <li>
    <span docname="{{ documentName }}">
      <input type="checkbox" id="{{ index }}chkPreviewDocumentType" name="{{ index }}chkPreviewDocumentType" onclick="ChkUpdatePreviewDocumentType(this);" {% if(checked) { %} checked="checked" {% } %} {% if(disabled) { %} disabled="disabled" {% } %} />
      <label for="{{ index }}chkPreviewDocumentType"><a href="#" onclick="CreateFullScreenModal('<%= ResolveUrl("~/DocumentLibrary/ViewDocument.aspx") %>?DocumentID={{ documentID }}'); return false;">{{ documentName }}</a></label>
    </span>
    <input type="hidden" id="{{ index }}hdnDocumentType" name="{{ index }}hdnDocumentType" value="{{ documentType }}">
    <input type="hidden" id="{{ index }}hdnDocumentID" name="{{ index }}hdnDocumentID" value="{{ documentID }}">
     <input type="hidden" id="{{ index }}hdnDocumentSigned" name="{{ index }}hdnDocumentSigned" value="{{ signed }}">
  </li>
  {% if(disabled) { %}
  <li runat="server" id="liSignatureRequirement">
    <span class="CallOut">
      Does not meet signature requirements
    </span>
  </li>
  {% } %}
</script>

<div id="divSupportingDocumentation" class="PopUpBodyNoBg bxcen cenx" style="width:700px;" >
<asp:PlaceHolder ID="plcScriptManager" runat="server"></asp:PlaceHolder>
  <input type="hidden" id="hdnSDBaseDocumentIDEnc" />
  <input type="hidden" id="hdnSDPatientIDEnc" />
  <input type="hidden" id="hdnSDUserID" />
  <span style="float: right; margin-right: 3px;">
      <a href="javascript:void(null);" onclick="CancelSupportingDocumentation();">
          <img src="../images/btn_close.gif" alt="Close Button" />
      </a>
  </span>
  <h2>Supporting Documentation</h2>
  <br />
  <div id="divSDTable">
    <table width="100%">
      <tr>
        <td colspan="5" class="CallOut">
          <div id="divLimitWarning">
            Available documents will be limited to the patient's current admission period. 
            Selected documents will not be sent to the vendor until the signature requirements have been met.
          </div>
        </td>
      </tr>
      <tr id="trDates" style="vertical-align:top;">
        <td style="text-align:right;width:150px;">
          Start Date:
        </td>
        <td style="width:200px;">
          <WoundExpert:TextBox ID="txtStartDate" runat="server" onfocus="txtStartDate_Focus();" style="width:80px;" />
          
          <span id="spnStartDateStar" class="CallOut" style="display:none;">*</span>
          <br />
          <div id="spnStartDateTooNew" class="CallOut" style="display:none;">Start date must be less than or equal to end date</div>
          <div id="spnStartDateTooOld" class="CallOut" style="display:none;"></div>
        </td>
        <td>
        &nbsp;
        </td>
        <td style="width:150px;">
        End Date:
        </td>
        <td style="text-align:left; width:200px;">
          <WoundExpert:TextBox ID="txtEndDate" runat="server" onfocus="txtEndDate_Focus();" style="width:80px;" />
          
          <span id="spnEndDateStar" class="CallOut" style="display:none;">*</span>
          <br />
          <div id="spnEndDateTooOld" class="CallOut" style="display:none;">End date must be greater than or equal to start date</div>
          <div id="spnEndDateTooNew" class="CallOut" style="display:none;"></div>
        </td>
      </tr>
      <tr>
        <td colspan="5">
          <a href="javascript:void(null);" onclick="UpdateDateRange();">
            <img src="../images/Update.gif" alt="Update Button" style="padding-bottom:5px;" />
          </a>
        </td>
      </tr>
      <tr>
      <td colspan="5">
          <div id="divWarningMessage">
            The Suggested Documentation may be needed for confirmation of insurance coverage. If not provided, <span id="spnSDVendorName"></span>&nbsp;may contact the facility to provide this information before the order is released.
          </div>
        </td>
      </tr>
      <tr>
        <td colspan="5">
          Date Range in use:
          <span id="startDateInUse"></span>
          &nbsp;-&nbsp;
          <span id="endDateInUse"></span>
        </td>
      </tr>
      <tr id="trDocumentation"> 
      </tr>
      <tr>
        <td>
          <br />
        </td>
      </tr>
      <tr>
        <td colspan="5">
          <a href="javascript:void(null);" onclick="$('#divSupportingDocumentation').hide(); $('#divPreview').show(); PreviewSaveState(); $('#divPreview').height($('#divSupportingDocumentation').height()); UpdatePreviewHeight(); ">
            <img src="../images/btn_preview_selected_documents.gif" alt="Preview Button" style="padding-bottom:5px;" />
          </a>
        </td>
      </tr>
      <tr>
        <td colspan="5" style="padding-top:5px;">
          <a href="javascript:void(null);" onclick="SubmitSupportingDocumentation();">
            <img src="../images/btn_submit.gif" alt="Submit Button" style="padding-bottom:5px;" />
          </a>
          &nbsp;&nbsp;
          <a href="javascript:void(null);" onclick="CancelSupportingDocumentation();">
            <img src="../images/cancel.gif" alt="Cancel Button" style="padding-bottom:5px;" />
          </a>
        </td>
      </tr>
      <tr style="display:none;" id="trSubmitWarning">
        <td colspan="5" style="text-align:center; padding-top:5px;" class="CallOut">
          Nothing to submit
        </td>
      </tr>  
    </table>
  </div>
</div>
<div id="divPreview" class="PopUpBodyNoBg bxcen" style="width:700px; display:none;">
            <span style="float: right; margin-right: 3px;">
                <a href="javascript:void(null);" onclick="$('#divPreview').hide(); $('#divSupportingDocumentation').show(); CancelSupportingDocumentation();">
                    <img src="../images/btn_close.gif" alt="Close Button" />
                </a>
            </span>
            <h2>Preview Selected Documents</h2>
  <table style="width:680px; margin-left:10px;">

    <tr id="trGroupBy">
        <td style="text-align:right;">
          <b>Group By:</b>
          &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
          <asp:RadioButton ID="rbVisitDate" runat="server" Checked="true" Text="Visit Date" onclick="GroupByVisit(this); $(this).attr('disabled','disabled');$('input[id$=rbDocType]', $('#trGroupBy')).removeAttr('disabled');" />
        </td>
        <td style="padding-left:15px; text-align:left;">
          <asp:RadioButton ID="rbDocType" runat="server" Checked="false" Text="Document Type" onclick="GroupByDocumentType(this);$(this).attr('disabled','disabled'); $('input[id$=rbVisitDate]', $('#trGroupBy')).removeAttr('disabled'); " />
        </td>
    </tr>
    <tr>
        <td colspan="2">&nbsp;</td>
    </tr>
    <tr>
        <td colspan="2">
          <div id="divPreviewDocuments" style="overflow-y:scroll; overflow-x:hidden; width:680px;">
            <table id="tblPreviewDocuments" style="width:100%">
            </table>
          </div>
        </td>
    </tr>
    <tr>
        <td colspan="2">&nbsp;</td>
    </tr>
    <tr id="trConfirmCancel"> 
        <td width="50%" style="text-align:right; padding-right:5px;">
          <a href="javascript:void(null);" onclick="ConfirmSelection();">
            <img src="../images/btn_confirm_selection.gif" alt="Confirm Button" style="padding-bottom:5px;" />
          </a>
        </td>
        <td width="50%" style="text-align:left;">
          <a href="javascript:void(null);" onclick="PreviewRestoreState(); $('#divPreview').hide(); $('#divSupportingDocumentation').show();">
            <img src="../images/cancel.gif" alt="Cancel Button" style="padding-bottom:5px;" />
          </a>
        </td>
    </tr>
  </table>             
</div>