<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_Messages" Codebehind="Messages.ascx.cs" %>

<div class="cg system-messages">
    <span class="cgCmd">
        <asp:LinkButton ID="btnShowActive" runat="server" OnClick="btnShowActive_Click" Text="Back to Normal View" />
        <asp:LinkButton ID="btnShowAll" runat="server" OnClick="btnShowAll_Click" Text="Include Inactive Messages" />
        &nbsp;&nbsp;&nbsp;
        <asp:LinkButton ID="btnAdd" runat="server" OnClick="btnAdd_Click"><img style="vertical-align: middle;" src="../images/btn_add.gif" /> Add Message</asp:LinkButton>
    </span>
    <h2>
        System Messages
    </h2>
    <div class="cgBodyNoBG">
        <div style="margin: 0 auto; text-align: center; width: 30%;" class="system-message-nav">
            <asp:Label ID="lblPageCount" runat="server"></asp:Label><br />
            <asp:LinkButton ID="headerlnkPrev" runat="server" OnClick="MovePrev" ForeColor="black"
                Text="Previous Page &lt;"></asp:LinkButton>
            <asp:LinkButton ID="headerlnkNext" runat="server" OnClick="MoveNext" ForeColor="black"
                Text="&gt; Next Page"></asp:LinkButton>
        </div>
        <div class="standardList">
            <input type="hidden" id="hdnSelectedFacilities" class="hdnSelectedFacilities" runat="server" />
            <asp:DataList ID="listMessages" runat="server" ExtractTemplateRows="True" DataKeyField="Idnumber"
                HorizontalAlign="center" CssClass="noBorders cen" ShowFooter="true" ShowHeader="true"
                OnEditCommand="listMessages_EditCommand" OnCancelCommand="listMessages_CancelCommand" OnItemCreated="listMessages_ItemCreated"
                OnItemDataBound="DataListBinding" OnUpdateCommand="listMessages_UpdateCommand">
                <ItemTemplate>
                    <asp:Table ID="tblItemDetails" runat="server" CssClass="cen">
                        <asp:TableRow>
                            <asp:TableCell>
                                <div class="cg ThreeCells">
                                    <span class="cgCmd">
                                        <asp:LinkButton ID="lnkEdit" runat="server" CausesValidation="false" CommandName="Edit" Text="Edit"></asp:LinkButton>
                                    </span>
                                    <h2>
                                        <%# Eval("Subject") %>
                                    </h2>
                                    <div class="cgBody ThreeCells bb" id="divMessage" runat="server" />
                                </div>
                                <div class="cl">
                                </div>
                            </asp:TableCell>
                        </asp:TableRow>
                    </asp:Table>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:Table ID="tblEditMessage" runat="server">
                        <asp:TableRow>
                            <asp:TableCell>
                                <div class="cg ThreeCells">
                                    <h2>
                                        Edit Message Details:
                                    </h2>
                                    <div class="cgBody ThreeCells bb">
                                        <table style="width: 100%;">
                                            <tr>
                                                <td style="width: 140px;">
                                                    <asp:Label ID="lblSubject" AssociatedControlID="txtSubject" runat="server">Title:</asp:Label>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtSubject" runat="server" Width="100%" Text='<%# Eval("Subject") %>'></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblDate" AssociatedControlID="txtDate" runat="server">Date:</asp:Label>
                                                </td>
                                                <td>
                                                    <WoundExpert:DateControl ID="txtDate" runat="server" Text='<%# Eval("Date", "{0:d}") %>'></WoundExpert:DateControl>
                                                    <asp:RequiredFieldValidator ID="valDate" runat="server" ControlToValidate="txtDate" CssClass="CallOut"
                                                        Display="dynamic" ErrorMessage="*<br />Date must be selected"></asp:RequiredFieldValidator>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblTime" runat="server" Text="Time Posted:"></asp:Label>
                                                </td>
                                                <td>
                                                    <WoundExpert:TimeControl ID="txtTime" runat="server"></WoundExpert:TimeControl>
                                                    <asp:RequiredFieldValidator ID="valTime" runat="server" ControlToValidate="txtTime" CssClass="CallOut"
                                                        Display="dynamic" ErrorMessage="*<br />Time must be selected">
                                                    </asp:RequiredFieldValidator>
                                                    <WoundExpert:TimeValidator ID="valTxtTime" runat="server" Display="dynamic"
                                                        CssClass="CallOut" ControlToValidate="txtTime" EnableClientScript="true">
                                                    </WoundExpert:TimeValidator>
                                                </td>
                                            </tr>
                                            <tr id="trSystemMessage" runat="server">
                                                <td>
                                                    <asp:Label ID="lblSystemMessage" AssociatedControlID="chkSystemMessage" runat="server">System Message:</asp:Label>
                                                </td>
                                                <td>
                                                    <asp:CheckBox ID="chkSystemMessage" runat="server" CssClass="SystemMessage" Checked='<%# Eval("FlagAsSystemMessage") %>'>
                                                    </asp:CheckBox>
                                                </td>
                                            </tr>
                                            <tr id="trProductVersion" runat="server" class="SystemMessage">
                                                <td style="vertical-align: top;">
                                                    Product Version:
                                                </td>
                                                <td>
                                                    <asp:CheckBox ID="chkWoundExpert" runat="server" ClientIDMode="Static" Text="WoundExpert" Checked="true" CssClass="ProductVersion" ViewStateMode="Disabled" /><br />
                                                    <asp:CheckBox ID="chkAccelecareAWC" runat="server" ClientIDMode="Static" Text="Accelecare AWC" CssClass="ProductVersion" /><br />
                                                    <asp:CheckBox ID="chkAccelecareAWP" runat="server" ClientIDMode="Static" Text="Accelecare AWP" CssClass="ProductVersion" /><br />
                                                    <asp:CheckBox ID="chkRestorix" runat="server" ClientIDMode="Static" Text="Restorix" CssClass="ProductVersion" /><br />
                                                    <asp:CheckBox ID="chkCandescent" runat="server" ClientIDMode="Static" Text="Candescent" CssClass="ProductVersion" />
                                                    <br />
                                                    <asp:CustomValidator ID="valProductVersion" runat="server" CssClass="callOut" ClientValidationFunction="ValidateProductVersion" 
                                                      ErrorMessage="At least one Product Version must be selected." Text="* Product Version must be selected." EnableClientScript="true"></asp:CustomValidator>
                                                </td>
                                            </tr>
                                            <tr id="trFacilityTypes" runat="server" class="SystemMessage">
                                                <td style="vertical-align: top;">
                                                    Facility Type:
                                                </td>
                                                <td>
                                                    <table class="SystemMessageFacType">
                                                        <tr>
                                                            <td width="45%" >
                                                              <asp:ListBox ID="lbAvailableFacilityTypes" runat="server" ClientIDMode="Static" SelectionMode="Multiple" Width="150" Rows="10"></asp:ListBox>
                                                            </td>
                                                            <td width="10%">                                                                
                                                                <input type="button" id="btnAddAllFacilityTypes" value="All &gt;&gt;" />
                                                                <br /><br />
                                                                <input type="button" id="btnAddFacilityTypes" value="&gt;&gt;" />
                                                                <br /><br />
                                                                <input type="button" id="btnRemoveFacilityTypes" value="&lt;&lt;" />
                                                                <br /><br />
                                                                <input type="button" id="btnRemoveAllFacilityTypes" value="&lt;&lt All" />
                                                            </td>
                                                            <td width="45%">
                                                                <asp:ListBox ID="lbSelectedFacilityTypes" ClientIDMode="Static" runat="server" CssClass="FacilityTypes" SelectionMode="Multiple" Width="150" Rows="10"></asp:ListBox>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                    <asp:CustomValidator ID="vldFacilityTypes" runat="server" CssClass="CallOut" ClientValidationFunction="ValidateFacilityTypes"
                                                      EnableClientScript="true" ErrorMessage="At least one Facility Type must be selected." Text="* At least one Facility Type must be selected."></asp:CustomValidator>
                                                </td> 
                                            </tr>
                                            <tr id="trFacility" class="SystemMessage">
                                               <td style="vertical-align: top;">
                                                    <asp:Label ID="lblFacility" runat="server" Text="Facility:"></asp:Label>
                                                </td>
                                                <td style="vertical-align: top;">
                                                    <asp:CheckBox ID="chkFacilityCriteria" CssClass="FacilityCriteria" runat="server" ClientIDMode="Static" Checked="true" Text="All Facilities meeting above criteria" /><br />
                                                </td>
                                            </tr>
                                            <tr id="trFacilitySelector" class="FacilitySelector" style="display: none;">
                                                <td id="tdAllFacilitiesSelector" colspan="2">
                                                    <table class="SystemMessageFacType">
                                                        <tr>
                                                            <td width="45%" >
                                                              <asp:ListBox ID="lbAvailableFacilities" runat="server" ClientIDMode="Static" SelectionMode="Multiple" Width="230" Rows="10"></asp:ListBox>
                                                            </td>
                                                            <td width="10%">
                                                                <input type="button" id="btnAddFacilities" value="&gt;&gt;" />
                                                                <br /><br />
                                                                <input type="button" id="btnRemoveFacilities" value="&lt;&lt;" />
                                                            </td>
                                                            <td width="45%">
                                                                <asp:ListBox ID="lbSelectedFacilities" ClientIDMode="Static" runat="server" CssClass="FacilityTypes" SelectionMode="Multiple" Width="230" Rows="10"></asp:ListBox>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                    <asp:CustomValidator ID="vldFacilities" runat="server" CssClass="CallOut" ClientValidationFunction="ValidateFacilities"
                                                      EnableClientScript="true" ErrorMessage="At least one Facility must be selected." Text="* At least one Facility must be selected."></asp:CustomValidator>
                                                </td>
                                            </tr>
                                            <tr id="trDisplay" runat="server">
                                                <td style="vertical-align: top;">
                                                    <asp:Label ID="lblDisplay" runat="server" Text="Display:"></asp:Label>
                                                </td>
                                                <td style="vertical-align: top;">
                                                    <asp:CheckBox ID="chkInboxMessage" runat="server" ClientIDMode="Static" CssClass="InboxMessage" Text="Inbox" /><br />
                                                    <asp:CheckBox ID="chkPostLoginAlert" runat="server" ClientIDMode="Static" CssClass="LoginAlert" Text="Post User Login Alert" />
                                                    <br />
                                                    <asp:CustomValidator ID="valDisplay" runat="server" CssClass="CallOut" ClientValidationFunction="ValidateDisplay"
                                                      EnableClientScript="true" ErrorMessage="At least one Display option must be selected." Text="* At least one Display option must be selected"></asp:CustomValidator>
                                                </td>
                                            </tr>
                                            <tr class="LoginAlert">
                                                <td>
                                                    <asp:Label ID="lblActive" runat="server" AssociatedControlID="chkActive" Text="Active"></asp:Label>
                                                </td>
                                                <td>
                                                    <WoundExpert:CheckBox ID="chkActive" runat="server" Checked='<%# Eval("IsActiveBool") %>' />
                                                </td>
                                            </tr>
                                            <tr class="LoginAlert">
                                                <td>
                                                    <asp:Label ID="lblStartDate" AssociatedControlID="txtStartDate" runat="server">Message Active From:</asp:Label>
                                                </td>
                                                <td>
                                                    <WoundExpert:DateControl ID="txtStartDate" runat="server" Text='<%# Eval("StartDate", "{0:d}") %>'></WoundExpert:DateControl>
                                                    <asp:RequiredFieldValidator ID="valTxtStartDate" runat="server" ControlToValidate="txtStartDate" CssClass="CallOut"
                                                        Display="dynamic" ErrorMessage="*<br />Start date must be selected."></asp:RequiredFieldValidator>
                                                </td>
                                            </tr>
                                            <tr class="LoginAlert">
                                                <td>
                                                    <asp:Label ID="lblStartTime" runat="server" Text="Start Time:" AssociatedControlID="txtStartTime"></asp:Label>
                                                </td>
                                                <td>
                                                    <WoundExpert:TimeControl ID="txtStartTime" runat="server"></WoundExpert:TimeControl>
                                                    <asp:RequiredFieldValidator ID="valTxtStartTimeRequired" runat="server" ControlToValidate="txtStartTime" CssClass="CallOut"
                                                        Display="dynamic" ErrorMessage="*<br />Start time must be selected"></asp:RequiredFieldValidator>
                                                    <WoundExpert:TimeValidator ID="valTxtStartTime" runat="server" Display="dynamic"
                                                        CssClass="CallOut" ControlToValidate="txtStartTime" EnableClientScript="true">
                                                    </WoundExpert:TimeValidator>
                                                </td>
                                            </tr>
                                            <tr class="LoginAlert">
                                                <td>
                                                    <asp:Label ID="lblEndDate" AssociatedControlID="txtEndDate" runat="server">Message Active To:</asp:Label>
                                                </td>
                                                <td>
                                                    <WoundExpert:DateControl ID="txtEndDate" runat="server" Text='<%# Eval("EndDate", "{0:d}") %>'></WoundExpert:DateControl>
                                                    <asp:RequiredFieldValidator ID="valTxtEndDate" runat="server" ControlToValidate="txtEndDate" CssClass="CallOut"
                                                        Display="dynamic" ErrorMessage="*<br />End date must be selected."></asp:RequiredFieldValidator>
                                                </td>
                                            </tr>
                                            <tr class="LoginAlert">
                                                <td>
                                                    <asp:Label ID="lbl" runat="server" Text="End Time:" AssociatedControlID="txtEndTime"></asp:Label>
                                                </td>
                                                <td>
                                                    <WoundExpert:TimeControl ID="txtEndTime" runat="server" Text='<%# Eval("EndDate", "{0:hh:mm tt}") %>'></WoundExpert:TimeControl>
                                                    <asp:RequiredFieldValidator ID="valTxtEndTimeRequired" runat="server" ControlToValidate="txtEndTime" CssClass="CallOut"
                                                        Display="dynamic" ErrorMessage="*<br />End time must be selected"></asp:RequiredFieldValidator>
                                                    <WoundExpert:TimeValidator ID="valTxtEndTime" runat="server" Display="dynamic"
                                                        CssClass="CallOut" ControlToValidate="txtEndTime" EnableClientScript="true">
                                                    </WoundExpert:TimeValidator>
                                                </td>
                                            </tr>

                                            <tr>
                                                <td colspan="2" class="SystemMessageTextbox">
                                                    <asp:Label ID="lblMessage" AssociatedControlID="txtMessage" runat="server">Message:</asp:Label>
                                                    <asp:TextBox ID="txtMessage" runat="server" TextMode="MultiLine" Width="100%" Rows="5"
                                                        Text='<%# Eval("Message") %>'></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr id="trRecipientCount" clientidmode="Static" runat="server">
                                                <td colspan="2">
                                                  Message will be sent to <span id="spnUserCount"></span> users from <span id="spnFacilityCount"></span> <a href="javascript:void(null);" onclick="ShowFacilities();">facilities</a>.
                                                </td>
                                            </tr>                                            
                                        </table>
                                        <br />
                                        <div class="center cen">
                                            <asp:Button ID="btnSave" runat="server" Text="Save" OnClientClick="Update()" CommandName="Update" />
                                            &nbsp;
                                            <asp:Button ID="btnCancel" runat="server" CausesValidation="false" Text="Cancel" CommandName="Cancel" />
                                        </div>
                                    </div>
                                </div>
                                <div class="cl">
                                </div>
                            </asp:TableCell>
                        </asp:TableRow>
                    </asp:Table>
                </EditItemTemplate>
                <HeaderTemplate>
                    <asp:Table ID="listTableHeader" runat="server">
                        <asp:TableRow>
                            <asp:TableCell>
                            </asp:TableCell>
                        </asp:TableRow>
                    </asp:Table>
                </HeaderTemplate>
                <FooterTemplate>
                    <asp:Table ID="listTableFooter" runat="server">
                        <asp:TableRow>
                            <asp:TableCell>                                
                            </asp:TableCell>
                        </asp:TableRow>
                    </asp:Table>
                </FooterTemplate>
            </asp:DataList>
        </div>
    </div>
</div>
<div id="divFacilityList" class="PopUp" style="width: 450; height: 390px; display: none;">
  <div style="text-align: center;">
      <h2>Selected Facilities</h2>
  </div>  
  <div id="divInnerFacilityList" style=" border: 1px; padding-bottom: 10px; width: 425px; height: 325px; overflow: auto;">
    <table id="tblFacilityList" style="width: 100%;">
    </table>
  </div>
  <div style="text-align: center; padding-top: 10px;">
  <a href="javascript:void(null);" onclick="CloseCenteredDiv('divFacilityList');" style="text-align: center;">
      <img src="../images/btn_close_large.gif"/>
  </a>
  </div>
</div>
<div id="divWorkingWindow" style="display: none; width: 333px;" class="PopUp">
    <h2>
        Working
    </h2>
    <div style="text-align: center;">
        Please wait while your data is retrieved.
        <br />
        <br />
        <img src="../images/WorkingAnimation.gif" style="width: 32px; height: 32px;" alt="Page Working Animation" />
    </div>
</div>
<asp:ObjectDataSource ID="odsAllMessages" runat="server" SelectMethod="GetAllSystemMessages"
    TypeName="NetHealth.WoundExpert.Business.SystemMessage">
    <SelectParameters>
        <asp:SessionParameter Name="FacList" SessionField="FacilityList" Type="String" />
    </SelectParameters>
</asp:ObjectDataSource>
<asp:ObjectDataSource ID="odsActiveMessages" runat="server" SelectMethod="GetActiveSystemMessagesOnly"
    TypeName="NetHealth.WoundExpert.Business.SystemMessage">
    <SelectParameters>
        <asp:SessionParameter Name="FacList" SessionField="FacilityList" Type="String" />
    </SelectParameters>
</asp:ObjectDataSource>
