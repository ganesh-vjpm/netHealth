<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_SpecialtyDevices" Codebehind="SpecialtyDevices.ascx.cs" %>
    
    <script language="Javascript" type="text/javascript">
        var ProductTextBoxID;
        var ProductTextBoxSpanID;        
        var ProductTextBoxDivID;
                
        var ProductTextBox;
        var ProductTextBoxSpan;        
        var ProductTextBoxDiv;

        var ProductSearchPageURL;
        var ProductTextBoxSearchingTimeOut;
        var ProductTextBoxProductLinkCount = 0;
        var ProductTextBoxRowIndex = 0;
        var ProductShowList = false;
        var ProductTextBoxBaseID;

        var ddlTypesToUpdate;
        
        var typesAndProducts = new Array(); //will hold type and product IDs and Names

        function UpdateProducts(ddlType) {
            var ddlProd = document.getElementById(ddlType.id.replace('ddlTypes', 'ddlProducts'));
            var i;
            var prods;

            for (i = 0; i < typesAndProducts.length; i++) {
                if (ddlType.selectedIndex == -1) {
                    ddlProd.options.length = 0;
                }
                else {
                    if (typesAndProducts[i][0] == ddlType.options[ddlType.selectedIndex].value) {
                        prods = typesAndProducts[i][2];
                        ddlProd.options.length = 0;
                        for (var prodsCtr = 0; prodsCtr < prods.length; prodsCtr++) {
                            var prod = prods[prodsCtr];

                            var elOptNew = document.createElement('option');
                            elOptNew.text = prod[1];
                            elOptNew.value = prod[0];

                            try {
                                ddlProd.add(elOptNew, null); // standards compliant; doesn't work in IE
                            }
                            catch (ex) {
                                ddlProd.add(elOptNew); // IE only
                            }
                        }
                        break;
                    }
                }
            }
        }

        function ProductTextBoxSetCurrentProductTextBox(txtElement, baseID) {
          var ctrlPrefix;
          var rowIndex;
          var ctrlID;

          ProductTextBoxHideList();

          ProductTextBoxID = txtElement.id;
          ProductTextBoxBaseID = baseID;

          ctrlID = GetControlID(ProductTextBoxID);
          ctrlPrefix = GetControlIDPrefix(ProductTextBoxID);

          ProductTextBoxSpanID = ctrlPrefix + 'spn' + ctrlID;
          ProductTextBoxDivID = 'div' + ProductTextBoxID;

          ProductTextBox = document.getElementById(ProductTextBoxID);
          ProductTextBoxSpan = document.getElementById(ProductTextBoxSpanID);

          if (ctrlID.length == baseID.length)
            rowIndex = 0;
          else
            rowIndex = ctrlID.substring(baseID.length);

          ProductTextBoxRowIndex = rowIndex;
        }

        function ProductTextBoxShowProducts(e) {
          var keyPressed = e.keyCode;

          StopEvent(e);

          if (keyPressed == 13) {
            ProductTextBoxSetSelection();
          }
          else {
            ProductTextBoxHighlightedLink = 0;
            ProductTextBoxProductLinkCount = 0;
            if (isBlank(ProductTextBox.value))
              CloseDiv(ProblemTextBoxDivID);
          }
        }

        function ProductTextBoxCheckForTab(e) {
          if ((e.keyCode == 9) || (e.keyCode == 13)) {
            if (e.keyCode == 13)
              StopEvent(e);

            ProductShowList = false;
            ProductTextBoxHideList();
          }
        }

        function ProductTextBoxHideList(e) {
          if (e) {
            var clickedEl = GetElementClicked(e);
            var divProductsList = document.getElementById(ProductTextBoxDivID);

            if ((divProductsList) && (clickedEl != divProductsList)) {
              CloseDiv(divProductsList.id);
              ProductTextBoxHighlightedLink = 0;
              ProductTextBoxProductLinkCount = 0;
            }
          }
          else {
            CloseDiv(ProductTextBoxDivID);
            ProductTextBoxHighlightedLink = 0;
            ProductTextBoxProductLinkCount = 0;
          }
        }
    </script>
    
    <script language="javascript" type="text/javascript">
    //Adding, Deleting etc.. functions
    
        var tblActiveProductsID;
        var tblActiveProducts;
        var ProductFirstRowID;
        var ProductRowTemplate;
        var ProductsRowCount; 
        var validators = "vldTxtStartDate,vldTxtEndDate,vldRqTxtStartDate,vldLenTxtNotes,vldRqDdlTypes";
        var prodCalStartDate;
        var prodCalEndDate;
        //var vldHiddenID;

        function InitProducts() {
          ProductRowTemplate = document.getElementById(ProductFirstRowID).cloneNode(true);
          if (ProductRowTemplate.style.display == 'none') {
            ProductRowTemplate.style.display = '';
          }
          tblActiveProducts = document.getElementById(tblActiveProductsID);
        }

        function AddActiveProduct() {
          //if (document.getElementById(ProductFirstRowID).style.display == 'none') {
          //  document.getElementById(ProductFirstRowID).style.display = '';
          //  alert(vldHiddenID);
          //  ValidatorEnable(vldHiddenID, true);
          //} else {
            var tblProducts = tblActiveProducts.getElementsByTagName('tbody')[0];
            var newProductRow = ProductRowTemplate.cloneNode(true);
            var newSearchTxtBox;
            var actualRowCount;
            var ctrlPrefix;

            ProductsRowCount++;

            actualRowCount = tblActiveProducts.getElementsByTagName('tr').length;

            newProductRow = FormatProductRow(newProductRow, ProductsRowCount, actualRowCount);
            tblProducts.appendChild(newProductRow);
            UpdateProducts(ddlTypesToUpdate);

            ctrlPrefix = GetControlIDPrefix(tblActiveProductsID);

            //IE keeps events with elements when using cloneNode, so for the meds search we dont have to add the events again
            //But for the datecontrols we need to remove the events
            if (!IE) {
              addEvent(document.getElementById(ctrlPrefix + 'txtMedication' + tblPatientMedicationsRowCount), 'keyup', PatientMedsShowMedications, false); 
              addEvent(document.getElementById(ctrlPrefix + 'txtMedication' + tblPatientMedicationsRowCount), 'keydown', PatientMedsCheckForTab, false); 
            }
            
            var rawDateControlID = ctrlPrefix + 'txtStartDate' + ProductsRowCount;
            var $tstCalendar = $("#" + rawDateControlID);
            if ($find($tstCalendar.attr("id") + "cld"))
                $find($tstCalendar.attr("id") + "cld").dispose();            
            $create(AjaxControlToolkit.CalendarBehavior, { "id": $tstCalendar.attr("id") + "cld" }, null, null, $get($tstCalendar.attr("id")));

            var rawEndDateControlID = ctrlPrefix + 'txtEndDate' + ProductsRowCount;
            var $tstEndCalendar = $("#" + rawEndDateControlID);
            if ($find($tstEndCalendar.attr("id") + "cld"))
                $find($tstEndCalendar.attr("id") + "cld").dispose();
            $create(AjaxControlToolkit.CalendarBehavior, { "id": $tstEndCalendar.attr("id") + "cld" }, null, null, $get($tstEndCalendar.attr("id")));

//            prodCalStartDate = new CalendarPopup('divCal' + ctrlPrefix + 'txtStartDate' + ProductsRowCount, ctrlPrefix + 'txtStartDate' + ProductsRowCount, 'cal' + ctrlPrefix + 'txtStartDate' + ProductsRowCount, 'divCalIFrm' + ctrlPrefix + 'txtStartDate' + ProductsRowCount);
//            prodCalEndDate = new CalendarPopup('divCal' + ctrlPrefix + 'txtEndDate' + ProductsRowCount, ctrlPrefix + 'txtEndDate' + ProductsRowCount, 'cal' + ctrlPrefix + 'txtEndDate' + ProductsRowCount, 'divCalIFrm' + ctrlPrefix + 'txtEndDate' + ProductsRowCount);

            InitializeValidators(document.getElementById(newProductRow.id), ProductsRowCount);
          //}
        }

        function InitializeValidators(prodsRow, rowIndex) {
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

          arrSpans = prodsRow.getElementsByTagName('span');

          for (k = 0; k < arrSpans.length; k++) {
            ctrlID = GetControlID(arrSpans[k].id);
            idPrefix = GetControlIDPrefix(arrSpans[k].id);

            ctrlBaseID = CheckIfValidator(ctrlID);

            if (ctrlBaseID) {
              spnValidator = CopyASPNETValidator(idPrefix + ctrlBaseID + "1");

              if (spnValidator) {
                ctrlToValidateID = GetControlID(spnValidator.controltovalidate);
                ctrlToValidatePrefix = GetControlIDPrefix(spnValidator.controltovalidate);
                newctrlToValidateID = ctrlToValidatePrefix + ctrlToValidateID.substring(0, ctrlToValidateID.length - 1) + rowIndex;
                spnValidator.id = arrSpans[k].id;
                spnValidator.controltovalidate = newctrlToValidateID;
                if (ctrlBaseID == 'vldRqTxtStartDate')
                    spnValidator.enabled = true;
                AddDynamicValidator(spnValidator.id, spnValidator.controltovalidate, spnValidator.errormessage, spnValidator.validationexpression);
              }
            }
          }
        }

        function RemoveValidators(prodsRow) {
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

          arrSpans = prodsRow.getElementsByTagName('span');

          for (k = 0; k < arrSpans.length; k++) {
            ctrlID = GetControlID(arrSpans[k].id);
            idPrefix = GetControlIDPrefix(arrSpans[k].id);

            ctrlBaseID = CheckIfValidator(ctrlID);

            if (ctrlBaseID) {
              RemoveDynamicValidator(arrSpans[k].id);
            }
          }
        }

        function CheckIfValidator(ctrlID, arrValidators) {
          var returnID = null;
          //var validators = patientMedsValidators;
          var i;

          if (!arrValidators)
            arrValidators = validators.split(',');

          for (i = 0; i < arrValidators.length; i++) {
            if (ctrlID.substring(0, arrValidators[i].length) == arrValidators[i]) {
              returnID = arrValidators[i];
              break;
            }
          }
          return returnID;
        }

        function FormatProductRow(productRow, rowIndex, rowCount) {
          var arrElements;
          var ctrlID;
          var ctrlName;
          var namePrefix;
          var idPrefix;
          var zIndex;
          var associatedHiddenFieldID;
          var associatedLabelID;
          var i;

          arrElements = productRow.getElementsByTagName('input');

          for (i = 0; i < arrElements.length; i++) {
            ctrlID = GetControlID(arrElements[i].id);
            idPrefix = GetControlIDPrefix(arrElements[i].id);
            ctrlName = GetControlName(arrElements[i].name);
            namePrefix = GetControlNamePrefix(arrElements[i].name);
            arrElements[i].id = idPrefix + ctrlID.substring(0, ctrlID.length - 1) + rowIndex;
            arrElements[i].name = namePrefix + ctrlName.substring(0, ctrlName.length - 1) + rowIndex;
            arrElements[i].disabled = false;
            arrElements[i].value = "";
          }

          arrElements = productRow.getElementsByTagName('select');

          for (i = 0; i < arrElements.length; i++) {
            ctrlID = GetControlID(arrElements[i].id);
            idPrefix = GetControlIDPrefix(arrElements[i].id);
            ctrlName = GetControlName(arrElements[i].name);
            namePrefix = GetControlNamePrefix(arrElements[i].name);
            arrElements[i].id = idPrefix + ctrlID.substring(0, ctrlID.length - 1) + rowIndex;
            arrElements[i].name = namePrefix + ctrlName.substring(0, ctrlName.length - 1) + rowIndex;
            arrElements[i].disabled = false;
            arrElements[i].value = "";
            if (arrElements[i].id.indexOf('ddlTypes') > 0)
              ddlTypesToUpdate = arrElements[i];
          }

          arrElements = productRow.getElementsByTagName('span');

          for (i = 0; i < arrElements.length; i++) {
            ctrlID = GetControlID(arrElements[i].id);
            idPrefix = GetControlIDPrefix(arrElements[i].id);
            zIndex = arrElements[i].style.zIndex;
            arrElements[i].id = idPrefix + ctrlID.substring(0, ctrlID.length - 1) + rowIndex;
            var k = arrElements[i].style.zIndex;
            if (parseInt(k) > 10000)
              arrElements[i].style.zIndex = parseInt(k) - (2 * rowIndex);
          }

          arrElements = productRow.getElementsByTagName('tr');

          for (i = 0; i < arrElements.length; i++) {
            if (!isBlank(arrElements[i].id)) {
              ctrlID = GetControlID(arrElements[i].id);
              idPrefix = GetControlIDPrefix(arrElements[i].id);
              arrElements[i].id = idPrefix + ctrlID.substring(0, ctrlID.length - 1) + rowIndex;
              arrElements[i].style.display = 'none';
            }
          }

          arrElements = productRow.getElementsByTagName('td');

          for (i = 0; i < arrElements.length; i++) {
            if (!isBlank(arrElements[i].id)) {
              ctrlID = GetControlID(arrElements[i].id);
              idPrefix = GetControlIDPrefix(arrElements[i].id);
              arrElements[i].id = idPrefix + ctrlID.substring(0, ctrlID.length - 1) + rowIndex;
            }
          }

          arrElements = productRow.getElementsByTagName('div');

          for (i = 0; i < arrElements.length; i++) {
            if (!isBlank(arrElements[i].id)) {
              ctrlID = GetControlID(arrElements[i].id);
              idPrefix = GetControlIDPrefix(arrElements[i].id);
              arrElements[i].id = idPrefix + ctrlID.substring(0, ctrlID.length - 1) + rowIndex;
            }
          }

          arrElements = productRow.getElementsByTagName('iframe');

          for (i = 0; i < arrElements.length; i++) {
            if (!isBlank(arrElements[i].id)) {
              ctrlID = GetControlID(arrElements[i].id);
              idPrefix = GetControlIDPrefix(arrElements[i].id);
              arrElements[i].id = idPrefix + ctrlID.substring(0, ctrlID.length - 1) + rowIndex;
            }
          }

          arrElements = productRow.getElementsByTagName('a');

          for (i = 0; i < arrElements.length; i++) {
            if (!isBlank(arrElements[i].id)) {
              ctrlID = GetControlID(arrElements[i].id);
              idPrefix = GetControlIDPrefix(arrElements[i].id);
              arrElements[i].id = idPrefix + ctrlID.substring(0, ctrlID.length - 1) + rowIndex;

              if (arrElements[i].innerHTML.toLowerCase() == 'collapse details')
                arrElements[i].innerHTML = 'Expand Details';
            }
          }

          ctrlID = GetControlID(productRow.id);
          idPrefix = GetControlIDPrefix(productRow.id);
          productRow.id = idPrefix + ctrlID.substring(0, ctrlID.length - 1) + rowIndex;

          return productRow;
        }

        function RemoveProduct(lnkElement) {
          //removelink.removecell.firstrow.producttable.maincell.mainrow
          var rowToRemove = lnkElement.parentNode.parentNode.parentNode.parentNode.parentNode;
          RemoveValidators(rowToRemove);
          var parentNode = document.getElementById(rowToRemove.parentNode.id);
          //maintable.remomoveChild(mainrow)
          rowToRemove.parentNode.removeChild(rowToRemove);
        }

        function RemoveInactiveProduct(patientItemID) {
          var list = document.getElementById('<% Response.Write(hdnRemoveInactiveList.ClientID); %>');
          if (list.value == '')
            list.value = patientItemID;
          else
            list.value += ',' + patientItemID;

          var rowToRemove = document.getElementById('inactive' + patientItemID);
          rowToRemove.parentNode.removeChild(rowToRemove);
        }
    </script>
    
    <WoundExpert:ContentGroup ID="cgActiveProducts" runat="server" Title="Active Products">    
        <table id="tblActiveProducts" runat="server" width="100%" />
        <table width="100%" runat="server" id="tblAddNewProduct">
            <tr>
                <td align="center">
                    <a href="javascript:void(null);" onclick="AddActiveProduct();" runat='server' id='lnkAddSpecialtyDevice'>
                        <img style="vertical-align:middle;" src="../images/btn_add.gif" />&nbsp;<span runat='server' id='spnAddDevice' style="vertical-align:middle;"></span>
                    </a>  
                </td>
            </tr>
        </table>
    </WoundExpert:ContentGroup>
    <WoundExpert:ContentGroup ID="cgInactiveProducts" runat="server" Title="Inactive Products">    
        <asp:Repeater ID="rptInactiveProducts" runat="server">
            <HeaderTemplate>
                <table id="tblInactiveProducts" width="100%">
            </HeaderTemplate>
            <ItemTemplate>
                <tr id="inactive<%#Eval("PatientItemID")%>">
                    <td>
                        <table width="100%">
                            <tr>
                                <td align='right' style="border-bottom: 2px solid #00238A;">
                                    &nbsp;<br /><a id="lnkRemoveSpecialtyDevice" visible="<%# !IsReadOnly() %>" href='javascript:void(null);' onClick='RemoveInactiveProduct(<%#Eval("PatientItemID")%>);'><span style='color: Red; font-weight: bolder; vertical-align: bottom;'>x</span>&nbsp;<span style='vertical-align: bottom;'>Remove</span></a><br />
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <%#Eval("Product.ProductName")%> (<%#Eval("Product.TypeName")%>)
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    Used for  <%#Eval("DaysUsed")%> days between <%#Eval("StartDate", "{0:d}")%> and <%#Eval("EndDate", "{0:d}")%>
                                </td>
                            </tr>
                            <tr style='<%# (Eval("Notes").ToString() == "" ? "display:none;" : "") %>'>
                                <td>
                                    Notes: <%#Eval("Notes") %>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>

            </ItemTemplate>
            <SeparatorTemplate>
            </SeparatorTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>
    </WoundExpert:ContentGroup>
    
    <WoundExpert:ContentGroup ID="cgNotes" runat="server" Title="Notes">
        <asp:HiddenField runat="server" ID="hdnPatientInstanceID" />
        <asp:HiddenField runat="server" ID="hdnIDList" />
        <asp:HiddenField runat="server" ID="hdnRemoveInactiveList" />
        <WoundExpert:TextBox ID="txtNotes" runat="server" TextMode="multiline" Rows="5" Columns="84"></WoundExpert:TextBox>
        <br />
        <WoundExpert:LengthValidator ID="lngTxtNotes" runat="server" ControlToValidate="txtNotes" MaximumLength="2000" Text=" * Notes are limited to a length of 2000 characters." ErrorMessage="Notes are limited to a length of 2000 characters." Display="Dynamic" />
    </WoundExpert:ContentGroup>
    <div class="DataEntryErrors" id="divDataEntryErrors">
            <div class="valSummary">
                <asp:ValidationSummary ID="mainValidationSummary" runat="server" CssClass="CallOut"
                    HeaderText="<b>The Form could not be saved because of the following errors.  Please correct these errors before continuing:</b><br />"
                    Width="100%" DisplayMode="bulletList" EnableClientScript="True" />
            </div>
    </div>                    

    <div class="Submit">          
        <WoundExpert:SubmitButton ID="btnSubmit" runat="server" OnClick="btnSubmit_Click" CausesValidation="true" />        
        <asp:ImageButton ID="btnCancel" runat="server" ImageUrl="../Images/cancel.gif" OnClick="btnCancel_Click" CausesValidation="false" />
    </div>      