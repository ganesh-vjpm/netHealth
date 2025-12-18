<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_AdminCustomFormsAdd" Codebehind="AdminCustomFormsAdd.ascx.cs" %>
<script language="javascript" type="text/javascript">
	var deleteButtonID;
	var minValues = new Array();
	var maxValues = new Array();
	var inp;
	var temp;
	var arIndex = -1;
	var rowAddAnotherOption;
	var rowStartOptions;
	var cntRemoveClick = 0;
	var showChkIncludeInProgressNote = null;

	function ConfirmDeleteGroup(id) {
		deleteButtonID = id;
		ShowCenteredDiv('confirmDeleteGroupWindow', true, 0, 100, true, true);
	}


	function DeleteItem() {
		var frm = SetEventTarget(deleteButtonID);
		frm.submit();
	}

	function CancelDeleteGroup() {
		CloseCenteredDiv('confirmDeleteGroupWindow');
	}

	function CancelDeleteAssessmentItem() {
		CloseCenteredDiv('confirmDeleteItemWindow');
	}

	function CheckOptionsCompleted(source, arguments) {
		var val = document.getElementById('<% Response.Write(txtImportedOptionText1.ClientID); %>').value;
	  var rbAssessmentType = document.getElementById('<% Response.Write(rbAssessmentType.ClientID); %>').getElementsByTagName('input')[1];
	if (val == "" && rbAssessmentType.checked == true)
		arguments.IsValid = false;
	}
	function SetOptionsVisible(state) {
		var tbl = document.getElementById('<% Response.Write(tblAddAssessmentItem.ClientID); %>').getElementsByTagName('tbody')[0];
	  var tds = tbl.getElementsByTagName('td');
	  var cgOptions1 = document.getElementById('<% Response.Write(cgOptions.ClientID); %>').getElementsByTagName('div')[0];
	var cgH2 = cgOptions1.previousSibling;
	var cgOptions2 = document.getElementById('<% Response.Write(cgOptions.ClientID); %>').getElementsByTagName('div')[1];
	var ddl = cgOptions1.getElementsByTagName('select')[0];
	var $validators = $("span.OptionValidator");

	if (state == '0') {
		cgOptions1.style.display = 'none';
		cgOptions2.style.display = 'none';
		cgH2.style.display = 'none';
		if (ddl != undefined) {
			ddl.style.display = 'none';
		}

		$validators.each(function (i) {
			this.style.display = 'none';
			ValidatorEnable(this, false);
		});
	}

	if (state == '1') {
		cgH2.style.display = '';
		cgOptions1.style.display = '';
		cgOptions2.style.display = '';
		if (ddl != undefined) {
			ddl.style.display = '';
		}

		$validators.each(function (i) {
			this.style.display = '';
			ValidatorEnable(this, true);
		});
	}
	}

	function SetDependentVisible(state) {

		var ckDepAss = document.getElementById('<% Response.Write(ckShowDependentAssessment.ClientID); %>')
	  var cgDep1 = document.getElementById('<% Response.Write(cgDependentAssessment.ClientID); %>').getElementsByTagName('div')[0];
	var cgH2 = cgDep1.previousSibling;
	var validatorControl1 = document.getElementById('<% Response.Write(valDdlItemValues.ClientID); %>');
	var cgDep2 = document.getElementById('<% Response.Write(cgDependentAssessment.ClientID); %>').getElementsByTagName('div')[1];
	var ddl1 = cgDep1.getElementsByTagName('select')[0];
	var ddl2 = cgDep1.getElementsByTagName('select')[1];
	if (!ckDepAss) {
		cgDep1.style.display = 'none';
		cgDep2.style.display = 'none';
		cgH2.style.display = 'none';
		// Set dependent ddlItems selected value and clear data
		document.getElementById('<% Response.Write(ddlItems.ClientID); %>').value = '999';
	  document.getElementById('<% Response.Write(ddlItemValues.ClientID); %>').value = '999';

	  ValidatorEnable(validatorControl1, false);
	  return;

	}

	if (ckDepAss.checked == false) {
		cgDep1.style.display = 'none';
		cgDep2.style.display = 'none';
		cgH2.style.display = 'none';
		ddl1.style.display = 'none';
		ddl2.style.display = 'none';
		// Set dependent ddlItems selected value and clear data
		document.getElementById('<% Response.Write(ddlItems.ClientID); %>').value = '999';
	  document.getElementById('<% Response.Write(ddlItemValues.ClientID); %>').value = '999';
	  ValidatorEnable(validatorControl1, false);
	}
	if (ckDepAss.checked == true) {
		cgDep1.style.display = '';
		cgDep2.style.display = '';
		cgH2.style.display = '';
		ddl1.style.display = '';
		ddl2.style.display = '';

	}
	}

	function SetDynamicValidators() {
		return;
		var rbAssessmentType = document.getElementById('<% Response.Write(rbAssessmentType.ClientID); %>')
	var ckYesNo = rbAssessmentType.getElementsByTagName('input')[0];
	var validatorDisableText = document.getElementById('<% Response.Write(valDdlItemValues.ClientID); %>')

	var ckDepAss = document.getElementById('<% Response.Write(ckShowDependentAssessment.ClientID); %>')
	if (!ckDepAss) {
		return;
	}
	if (ckDepAss.checked == false) {
		ValidatorEnable(validatorDisableText, false);
	}
	if (ckDepAss.checked == true) {
		ValidatorEnable(validatorDisableText, true);
	}
	}


	function AddOptionsRow() {
		//          if (!$('[id*=trImportedItem1]').is(':visible')) {
		//              $('[id*=trImportedItem1]').show();
		//          }
		//else {
		var rw;
		var tblOptions = document.getElementById('<% Response.Write(tblImportedItem.ClientID); %>').getElementsByTagName('tbody')[0];
	var copyRow = document.getElementById('<% Response.Write(trImportedItem1.ClientID); %>').cloneNode(true);
	var rowCount = tblOptions.getElementsByTagName('tr').length;
	copyRow.style.display = '';
	rowCount++;
	copyRow = FormatNewOptionsRow(copyRow, rowCount);
	tblOptions.appendChild(copyRow);
	InitializeValidators(document.getElementById(copyRow.id), rowCount);


	rowCount = tblOptions.getElementsByTagName('tr').length;
	rowCount++;
	var copyRow2 = document.getElementById('<% Response.Write(trImportedItemVal1.ClientID); %>').cloneNode(true);
	copyRow2 = FormatNewOptionsRow(copyRow2, rowCount);
	tblOptions.appendChild(copyRow2);
	InitializeValidators(document.getElementById(copyRow2.id), rowCount);
		//}
	}

	function RemoveOptionsRow(rowIndex) {
		var tblOptions = document.getElementById('<% Response.Write(tblImportedItem.ClientID); %>').getElementsByTagName('tbody')[0];;
	  var arrOptionRows = tblOptions.getElementsByTagName('tr');
	  var lastRow = arrOptionRows[arrOptionRows.length - 1];
	  var arrSpans = lastRow.getElementsByTagName('span');
	  var validatorRow = rowIndex + 1;


	  if (arrOptionRows.length) {
		  var node = arrOptionRows[rowIndex];
		  if (rowIndex > 0) {
			  node.style.display = 'none';
			  inputs = arrOptionRows[rowIndex].getElementsByTagName('Input');
			  for (n = 0; n < inputs.length; n++) {
				  var hdnDelete = inputs[n];
				  if (hdnDelete.type == 'hidden') {
					  hdnDelete.value = 'Y';
					  break;
				  }
			  }
		  }
		  if (rowIndex == 0) {
			  $('[id*=trImportedItem1]').hide();
			  inputs = arrOptionRows[rowIndex].getElementsByTagName('Input');
			  for (n = 0; n < inputs.length; n++) {
				  var hdnDelete = inputs[n];
				  if (hdnDelete.type == 'hidden') {
					  hdnDelete.value = 'Y';
				  }
				  else {
					  inputs[n].value = '';
				  }
			  }

		  }
	  }

	  if (rowIndex > 0) {

		  // Remove the validator that was on second row. 
		  var tblOptions2 = document.getElementById('<% Response.Write(tblImportedItem.ClientID); %>').getElementsByTagName('tbody')[0];;
		var arrOptionRows2 = tblOptions2.getElementsByTagName('tr');
		var lastRow2 = arrOptionRows2[validatorRow];
		var arrSpans2 = lastRow2.getElementsByTagName('span');
		RemoveDynamicValidator(arrSpans2[0].id);
		lastRow2.style.display = 'none';
	}

	}

	function FormatNewOptionsRow(optionsRow, rowIndex) {
		var arrInputs;
		var arrSelects;
		var arrSpans;
		var arrTDs;
		var arrDivs;
		var arrHref;
		var ctrlID;
		var ctrlName;
		var namePrefix;
		var idPrefix;
		var ctrlToValidateID;
		var ctrlToValidatePrefix;
		var newctrlToValidateID;
		var i, j, k, m, n;
		var spnValidator;


		arrInputs = optionsRow.getElementsByTagName('input');

		for (i = 0; i < arrInputs.length; i++) {
			ctrlID = GetControlID(arrInputs[i].id);
			idPrefix = GetControlIDPrefix(arrInputs[i].id);
			ctrlName = GetControlName(arrInputs[i].name);
			namePrefix = GetControlNamePrefix(arrInputs[i].name);
			arrInputs[i].id = idPrefix + ctrlID.substring(0, ctrlID.length - 1) + rowIndex;
			arrInputs[i].name = namePrefix + ctrlName.substring(0, ctrlName.length - 1) + rowIndex;
			arrInputs[i].value = "";
			//        if (ctrlName == "txtImportedOptionValue1") {
			//          arrInputs[i].value = "0"
			//        }
		}


		arrSpans = optionsRow.getElementsByTagName('span');

		for (k = 0; k < arrSpans.length; k++) {
			spnValidator = CopyASPNETValidator(arrSpans[k].id);
			ctrlID = GetControlID(arrSpans[k].id);
			idPrefix = GetControlIDPrefix(arrSpans[k].id);
			arrSpans[k].id = idPrefix + ctrlID.substring(0, ctrlID.length - 1) + rowIndex;
		}

		arrTDs = optionsRow.getElementsByTagName('td');

		for (m = 0; m < arrTDs.length; m++) {
			if (!isBlank(arrTDs[m].id)) {
				ctrlID = GetControlID(arrTDs[m].id);
				idPrefix = GetControlIDPrefix(arrTDs[m].id);
				arrTDs[m].id = idPrefix + ctrlID.substring(0, ctrlID.length - 1) + rowIndex;
			}
		}

		arrDivs = optionsRow.getElementsByTagName('div');
		for (n = 0; n < arrDivs.length; n++) {
			if (!isBlank(arrDivs[n].id)) {
				ctrlID = GetControlID(arrDivs[n].id);
				idPrefix = GetControlIDPrefix(arrDivs[n].id);
				arrDivs[n].id = idPrefix + ctrlID.substring(0, ctrlID.length - 1) + rowIndex;
			}
		}

		arrHref = optionsRow.getElementsByTagName('A');
		for (n = 0; n < arrHref.length; n++) {
			if (!isBlank(arrHref[n].id)) {
				ctrlID = GetControlID(arrHref[n].id);
				idPrefix = GetControlIDPrefix(arrHref[n].id);
				arrHref[n].id = idPrefix + ctrlID.substring(0, ctrlID.length - 1) + rowIndex;
				var trueRow = rowIndex - 1;
				arrHref[n].href = 'javascript:RemoveOptionsRow(' + trueRow + ');';
			}
		}

		ctrlID = GetControlID(optionsRow.id);
		idPrefix = GetControlIDPrefix(optionsRow.id);
		optionsRow.id = idPrefix + ctrlID.substring(0, ctrlID.length - 1) + rowIndex;

		return optionsRow;
	}

	function InitializeValidators(optionsRow, rowIndex) {
		var arrSpans;
		var ctrlID;
		var idPrefix;
		var ctrlToValidateID;
		var ctrlToValidatePrefix;
		var newctrlToValidateID;
		var k;
		var spnValidator;
		var ctrlBaseID;
		var key;

		arrSpans = optionsRow.getElementsByTagName('span');

		for (k = 0; k < arrSpans.length; k++) {
			ctrlID = GetControlID(arrSpans[k].id);

			idPrefix = GetControlIDPrefix(arrSpans[k].id);
			ctrlBaseID = CheckIfValidator(ctrlID);

			if (ctrlBaseID) {
				spnValidator = CopyASPNETValidator(idPrefix + ctrlBaseID + "1");


				if (spnValidator) {
					var trueRow = rowIndex - 1;
					ctrlToValidateID = GetControlID(spnValidator.controltovalidate);
					ctrlToValidatePrefix = GetControlIDPrefix(spnValidator.controltovalidate);
					newctrlToValidateID = ctrlToValidatePrefix + ctrlToValidateID.substring(0, ctrlToValidateID.length - 1) + trueRow;
					spnValidator.id = arrSpans[k].id;
					spnValidator.controltovalidate = newctrlToValidateID;
					ValidatorValidate($("#" + spnValidator.id)[0]);
					AddDynamicValidator(spnValidator.id, spnValidator.controltovalidate, spnValidator.errormessage, spnValidator.validationexpression);
				}
			}
		}
	}
	function CheckIfValidator(ctrlID) {
		var valOptionValueID = "valOptionValue";
		var valOptionTextID = "valOptionText"
		var returnID = null;

		if (ctrlID.substring(0, valOptionValueID.length) == valOptionValueID) {
			returnID = valOptionValueID;

		}
		if (ctrlID.substring(0, valOptionTextID.length) == valOptionTextID) {
			returnID = valOptionTextID;

		}
		return returnID;
	}

	function GetDependentValues() {
		var assessmentID = document.getElementById('<% Response.Write(ddlItems.ClientID); %>');
		if (assessmentID.value != "") {
			var getID = assessmentID.value;
			makeAjaxRequest("AjaxGetCustomFormItemDisableValues.aspx?ItemID=" + getID, BuildValueList);
		}
	}
	function BuildValueList(xmldoc) {

		var ddl = document.getElementById('itemsDDLID')
		var xmldoc = http_request.responseXML;
		if (http_request.readyState == 4) {
			if (http_request.status == 200) {
				PopulateDropDown('<% Response.Write(ddlItemValues.ClientID); %>', xmldoc);
		}
	}
	}

	function ValidateOptionsBlank(sender, args) {
		//if ($('[id*=rbAssessmentType_2]').is(':checked'))
		var cgOptions1 = document.getElementById('<% Response.Write(cgOptions.ClientID); %>').getElementsByTagName('div')[0];
		if ($(cgOptions1).is(":visible")) {
			var textboxes = $('[id*=txtImportedOptionText]').filter(function () { return $(this).val() == "" && $(this).is(':visible'); });
			if (textboxes.length > 0)
				args.IsValid = false;
			else
				args.IsValid = true;
		}
		else
			args.isValid = true;

	}

	function ValidateOptionsDuplicate(sender, args) {
		//if ($('[id*=rbAssessmentType_2]').is(':checked'))
		var cgOptions1 = document.getElementById('<% Response.Write(cgOptions.ClientID); %>').getElementsByTagName('div')[0];
		if ($(cgOptions1).is(":visible")) {
			var isValid = true;
			$('[id*=txtImportedOptionText]').each(function () {
				var curText = $(this).val();
				var matches = $('[id*=txtImportedOptionText]').filter(function () { return $(this).val() == curText && $(this).is(':visible'); });
				if (matches.length > 1)
					isValid = false;
			});
			args.IsValid = isValid;
		}
		else
			args.isValid = true;
	}

	function ValidateNoCommasInAnswerText(sender, args) {
		var valid = true;
		var cgOptions1 = document.getElementById('<% Response.Write(cgOptions.ClientID); %>').getElementsByTagName('div')[0];
	if ($(cgOptions1).is(":visible")) {
		$('input[id*="txtImportedOptionText"]').each(function () {
			if ($(this).is(':visible') && $(this).val().indexOf(',') != -1) {
				valid = false;
				return false;
			}
		});
	}
	args.IsValid = valid;
	}

	function ShowShowInProgressNote(show) {
		$("input[id$=ckIncludeInProgressNote], label[for$=ckIncludeInProgressNote]").toggle(show);
	}

	function ShowAssessmentTypes(show) {
		$("tr[id$=trAddAssessment2], div[id$=cgOptions]").toggle(show);
		ValidatorEnable($("[id$=vldAssessmentType]")[0], show);
		$(".CallOut").hide();
	}

	function ShowDependentAssessment(show) {
		$("input[id$=ckShowDependentAssessment], label[for$=ckShowDependentAssessment], div[id$=cgDependentAssessment]").toggle(show);
	}

	function ShowItemText(show) {
		$("[id$=trItemText]").closest("tr").toggle(show);
		ValidatorEnable($("[id$='valItemText']")[0], show);

		$(".CallOut").hide();

		var valItemLength = $("[id$='valItemLength']")[0];
		ValidatorEnable(valItemLength, show);
		valItemLength.style.display = show ? "" : "none";
	}

	function ShowFillInTheBlank(show) {
		$("[id$=trTextWrap1], [id$=trTextWrap2]").toggle(show);
		ValidatorEnable($("[id$=RequiredFieldValidator1]")[0], show);
		$(".CallOut").hide();

		var LengthValidator1 = $("[id$='LengthValidator1']")[0];
		ValidatorEnable(LengthValidator1, show);
		LengthValidator1.style.display = show ? "" : "none";

		var LengthValidator2 = $("[id$='LengthValidator2']")[0];
		ValidatorEnable(LengthValidator2, show);
		LengthValidator2.style.display = show ? "" : "none";
	}

	function QuestionTypeViewToggle(flag) {
		switch (flag) {
			case "Question":
				ShowDependentAssessment(true);
				ShowShowInProgressNote(false);
				ShowAssessmentTypes(true);
				ShowFillInTheBlank(false);
				ShowItemText(true);
				break;
			case "TextOnly":
				ShowDependentAssessment(false);
				ShowShowInProgressNote(showChkIncludeInProgressNote);
				ShowAssessmentTypes(false);
				ShowFillInTheBlank(false);
				ShowItemText(true);
				break;

			case "FillInTheBlank":
				ShowItemText(false);
				ShowDependentAssessment(false);
				ShowShowInProgressNote(false);
				ShowAssessmentTypes(false);
				ShowFillInTheBlank(true);
				break;
		}
	}

	$(function () {
		if ($("input[id$=rbLayoutType_0]").attr("checked"))
			QuestionTypeViewToggle("Question");

		// if Text Only is selected show Show In Progress Note checkbox
		if ($("input[id$=rbLayoutType_1]").attr("checked"))
			QuestionTypeViewToggle("TextOnly");

		if ($("input[id$=rbLayoutType_2]").attr("checked"))
			QuestionTypeViewToggle("FillInTheBlank");



		//Initial check for hide checkbox option
		if ($('#<%= rbDependentEnableDisableToggle.ClientID %>').find("input[value=true]:checked").val()) {
		  $("span#dependent-item-toggle-prefix").text('en');
		  $("[id$=chkHideQuestion]").next('label').text('Hide question until an answer is provided');
	  }
	  else {
		  $("[id$=chkHideQuestion]").next('label').text('Show question until an answer is provided');
	  }

	  // toggles text for dependent items from enabled to disabled
	  $('#<%= rbDependentEnableDisableToggle.ClientID %>').on("click", function (e) {
		  var prefix = "dis";

		  $("[id$=chkHideQuestion]").attr('checked', false); // Unchecks it
		  $("[id$=chkHideQuestion]").next('label').text('Show question until an answer is provided');

		  if ($(e.target).val() === "true") {
			  prefix = "en";
			  $("[id$=chkHideQuestion]").next('label').text('Hide question until an answer is provided');
		  }

		  $("span#dependent-item-toggle-prefix").text(prefix);
	  });
	});
</script>
<WoundExpert:ContentGroup ID="cgHeader1" runat="server" Title="Add Custom Form 1 Item To Group" CommandImageSrc="~/images/btn_add.gif">
	<asp:RadioButtonList ID="rbLayoutType" runat="server" RepeatDirection="Vertical">
	</asp:RadioButtonList>
	<asp:Table ID="tblAddAssessmentItem" Width="100%" runat="server" Style="padding-bottom: 10px; padding-top: 10px;">
		<asp:TableRow HorizontalAlign="left" Width="100%" Height="40px">
			<asp:TableCell ID="trItemText" HorizontalAlign="left" Width="100%" ColumnSpan="5">
				<asp:Label ID="lblItemText" runat="server"></asp:Label><WoundExpert:TextBox Width="525" ID="txtItemText" runat="server" />
				<asp:RequiredFieldValidator ID="valItemText" runat="server" Display="Dynamic" CssClass="CallOut" ControlToValidate="txtItemText"
					Text="<br />* Item Text Must Be Filled Out." ErrorMessage="Item Text Must Be Filled Out.">   
				</asp:RequiredFieldValidator>
				<WoundExpert:LengthValidator ID="valItemLength" runat="server" CssClass="CallOut" MaximumLength="300" ControlToValidate="txtItemText"
					Text="<br />* Item Text cannot have more than 300 characters." ErrorMessage="Item Text cannot have more than 300 characters."
					Display="Static">
				</WoundExpert:LengthValidator>
				<asp:Label ID="lblGroupID" runat="server" Visible="false" Text='<%# Eval("GroupID") %>'></asp:Label>
			</asp:TableCell>
		</asp:TableRow>
		<asp:TableRow ID="trTextWrap1" HorizontalAlign="left" Width="100%" Height="40px">
			<asp:TableCell HorizontalAlign="left" Width="100%" ColumnSpan="5">
				<asp:Label ID="Label3" Text="Text before blank: " runat="server"></asp:Label><WoundExpert:TextBox Width="525" ID="txtTextBeforeBlank" runat="server" />
				<asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" Display="Dynamic" CssClass="CallOut" ControlToValidate="txtTextBeforeBlank"
					Text="<br />* Item Text Must Be Filled Out." ErrorMessage="Item Text Must Be Filled Out.">   
				</asp:RequiredFieldValidator>
				<WoundExpert:LengthValidator ID="LengthValidator1" runat="server" CssClass="CallOut" MaximumLength="300" ControlToValidate="txtTextBeforeBlank"
					Text="<br />* Item Text cannot have more than 300 characters." ErrorMessage="Item Text cannot have more than 300 characters."
					Display="Static">
				</WoundExpert:LengthValidator>
				<asp:Label ID="Label4" runat="server" Visible="false" Text='<%# Eval("GroupID") %>'></asp:Label>
			</asp:TableCell>
		</asp:TableRow>
		<asp:TableRow ID="trTextWrap2" HorizontalAlign="left" Width="100%" Height="40px">
			<asp:TableCell HorizontalAlign="left" Width="100%" ColumnSpan="5">
				<asp:Label ID="Label1" Text="Text after blank: " runat="server"></asp:Label><WoundExpert:TextBox Width="525" ID="txtTextAfterBlank" runat="server" />

				<WoundExpert:LengthValidator ID="LengthValidator2" runat="server" CssClass="CallOut" MaximumLength="300" ControlToValidate="txtTextAfterBlank"
					Text="<br />* Item Text cannot have more than 300 characters." ErrorMessage="Item Text cannot have more than 300 characters."
					Display="Static">
				</WoundExpert:LengthValidator>
				<asp:Label ID="Label2" runat="server" Visible="false" Text='<%# Eval("GroupID") %>'></asp:Label>
			</asp:TableCell>
		</asp:TableRow>
		<asp:TableRow ID="trAddAssessment2" runat="server" Height="40px" VerticalAlign="Middle">
			<asp:TableCell ID="tcItemScore" CssClass="csItemScore" Width="20%" runat="server" HorizontalAlign="Left" VerticalAlign="Middle">
			</asp:TableCell>
			<asp:TableCell HorizontalAlign="left" Width="80%" VerticalAlign="Middle">
				<asp:RadioButtonList ID="rbAssessmentType" runat="server" RepeatDirection="Vertical">
				</asp:RadioButtonList>
				<asp:RequiredFieldValidator runat="server" ID="vldAssessmentType" Display="Dynamic" CssClass="CallOut" ControlToValidate="rbAssessmentType"
					Text="* Item Type is Required" ErrorMessage="Item type must be selected"></asp:RequiredFieldValidator>
			</asp:TableCell>
		</asp:TableRow>
		<asp:TableRow>
			<asp:TableCell ID="TableCell1" CssClass="csOptionTextCell" HorizontalAlign="Left" VerticalAlign="middle">
				<br />
				<asp:CheckBox ID="ckIncludeInProgressNote" runat="server" Text="Include in Progress Note" />
				<asp:CheckBox ID="ckShowDependentAssessment" runat="server" Text="Dependent Item" />
			</asp:TableCell>
		</asp:TableRow>
	</asp:Table>
	<WoundExpert:ContentGroup ID="cgOptions" runat="server" Title="Add Item Pick List">
		<asp:Table ID="tblAsssessmentOptions" runat="server" Width="100%">
			<asp:TableRow ID="trSelectImportItem" runat="server" Height="55px" VerticalAlign="Middle">
				<asp:TableCell ID="TableCell4" HorizontalAlign="Center">
					Use Options From Item:
          <asp:DropDownList ID="ddlExistingItemsForOptions" runat="server" Width="51%" AppendDataBoundItems="true" OnSelectedIndexChanged="SelectedImportOptions"
			  AutoPostBack="true">
		  </asp:DropDownList>
				</asp:TableCell>
			</asp:TableRow>
		</asp:Table>
		<table id="tblImportedItem" runat="server" width="100%">
			<tr id="trImportedItem1" runat="server" style="text-align: left; padding-left: 0px;">
				<td id="tcOptionText1" runat="server" style="text-align: left; vertical-align: text-top;">Option Text:
          <asp:TextBox ID="txtImportedOptionText1" runat="server" Width="80%" />
					<asp:HiddenField ID="clientDelete1" runat="server" Value="N" />
				</td>
				<td id="tcRemoveOption1" runat="server" colspan="1" style="text-align: left; width: 8%; vertical-align: text-top;">
					<a href="javascript:RemoveOptionsRow(0);" id="hrRemoveOption" class="hrRemoveOption0"><span style="color: Red; font-weight: bolder;">x</span> Remove</a>
				</td>
			</tr>
			<tr id="trImportedItemVal1" runat="server" style="text-align: left; height: 20px;">
				<td id="tdValOptionText" runat="server" style="text-align: left; width: 45%;" colspan="2">
					<WoundExpert:LengthValidator ID="valOptionText1" runat="server" CssClass="CallOut OptionValidator" ControlToValidate="txtImportedOptionText1"
						MaximumLength="100" Text="* Option cannot have more than 100 characters." ErrorMessage="Option cannot have more than 100 characters."
						Display="Static" />
				</td>
			</tr>
		</table>
		<asp:Table ID="tblAddAnotherOption" runat="server" HorizontalAlign="center">
			<asp:TableRow ID="trAddOptionRow" runat="server" HorizontalAlign="center" Height="35px">
				<asp:TableCell ID="tcAddAnother" runat="server" ColumnSpan="2" HorizontalAlign="center">
          <span id="spnAddRemoveOptionsRow">
          <a href="javascript:void(null);" onclick="javascript:AddOptionsRow();" >
            <img style="vertical-align: middle;" src="../images/btn_add.gif" alt="Add another option" />&nbsp;<span style="vertical-align: middle;">Add Another Option</span>
          </a></span>
				</asp:TableCell>
			</asp:TableRow>
			<asp:TableRow ID="trOptionValidation" runat="server">
				<asp:TableCell ID="tcOptionValidation" runat="server" ColumnSpan="2" HorizontalAlign="Center">
					<asp:CustomValidator ID="cvOptionsBlank" runat="server" ClientValidationFunction="ValidateOptionsBlank" CssClass="Callout"
						ErrorMessage="* Option Text cannot be empty. <br />"></asp:CustomValidator>
					<asp:CustomValidator ID="cvOptionsDuplicate" runat="server" ClientValidationFunction="ValidateOptionsDuplicate" CssClass="Callout"
						ErrorMessage="* Item cannot have options with the same values. <br />"></asp:CustomValidator>
					<asp:CustomValidator runat="server" ID="cvNoCommas" ClientValidationFunction="ValidateNoCommasInAnswerText" CssClass="CallOut"
						Text="* Options cannot contain commas." ErrorMessage="Options cannot contain commas." Display="dynamic" />
				</asp:TableCell>
			</asp:TableRow>
		</asp:Table>
	</WoundExpert:ContentGroup>
	<WoundExpert:ContentGroup ID="cgDependentAssessment" runat="server" Title="Setup Item Dependancy" CommandImageSrc="~/images/btn_add.gif">
		<asp:Table ID="tblDependentAssessment" runat="server" Width="100%">
			<asp:TableRow runat="server" HorizontalAlign="Left">
				<asp:TableCell ColumnSpan="5" Width="100%">
					<asp:RadioButtonList ID="rbDependentEnableDisableToggle" runat="server" RepeatDirection="Vertical">
						<asp:ListItem Text="Disable" Value="false"></asp:ListItem>
						<asp:ListItem Text="Enable" Value="true"></asp:ListItem>
					</asp:RadioButtonList>
				</asp:TableCell>
			</asp:TableRow>
			<asp:TableRow ID="trHideQuestion" runat="server" HorizontalAlign="Left">
				<asp:TableCell ColumnSpan="5" Width="100%">
					<asp:CheckBox ID="chkHideQuestion" runat="server" Style="padding-left: 4px" Text="Hide question until an answer is provided" />
				</asp:TableCell>
			</asp:TableRow>
			<asp:TableRow ID="trEditItem4" runat="server" HorizontalAlign="Left" Height="40px">
				<asp:TableCell ColumnSpan="5" Width="100%">
					When&nbsp;&nbsp;<asp:DropDownList ID="ddlItems" runat="server" Width="45%" AppendDataBoundItems="true">
					</asp:DropDownList>
				</asp:TableCell>
			</asp:TableRow>
			<asp:TableRow ID="TableRow2" runat="server" HorizontalAlign="Left" Height="40px">
				<asp:TableCell ColumnSpan="5" Width="100%">
					equals
          <asp:DropDownList ID="ddlItemValues" runat="server" Width="45%" AppendDataBoundItems="true">
		  </asp:DropDownList>
					this item is <span id="dependent-item-toggle-prefix">dis</span>abled.
          <asp:RequiredFieldValidator ID="valDdlItemValues" runat="server" Display="Static" Enabled="false" CssClass="CallOut" ControlToValidate="ddlItemValues"
			  Text="<br />* Dependent Disable Value Must Be Filled Out." ErrorMessage="Dependent Disable Value Must Be Filled Out.">   
		  </asp:RequiredFieldValidator>
				</asp:TableCell>
			</asp:TableRow>
		</asp:Table>
	</WoundExpert:ContentGroup>
	<asp:Table runat="server" ID="tblSubmitNewAssessment" HorizontalAlign="center">
		<asp:TableRow ID="trSubmitNewAssessment" runat="server" Width="100%" HorizontalAlign="Center">
			<asp:TableCell ColumnSpan="6" Width="100%">
				<asp:ImageButton ID="btnSubmitNewItem" runat="server" ImageUrl="~/images/btn_submit.gif" OnClientClick="SetDynamicValidators()"
					OnClick="btnSubmitNewAssessment_Click" />&nbsp;&nbsp;
        <asp:ImageButton ID="btnCancelNewItem" runat="server" ImageUrl="~/images/Cancel.gif" OnClick="btnCancelNewAssessment_Click"
			CausesValidation="false" />
			</asp:TableCell>
		</asp:TableRow>
	</asp:Table>
</WoundExpert:ContentGroup>
<div id="confirmDeleteItemWindow" style="display: none; width: 350px;" class="PopUp">
	<div class="modalControls">
		<a href="javascript:void(null);" onclick="CloseCenteredDiv('confirmDeleteItemWindow');">
			<img src="../../images/btn_close.gif" alt="close" />
		</a>
	</div>
	<h2>Delete Item
	</h2>
	<div style="text-align: center;">
		Are you sure you want to delete this item?
	</div>
	<br />
	<div class="PopUpFooter">
		<input type="image" value="Yes" onclick="DeleteItem();" class="yesNo" src="../../images/btn_yes.gif" />
		&nbsp
    <input type="image" value="No" onclick="CancelDeleteItem();" class="yesNo" src="../../images/btn_no.gif" />
	</div>
</div>
