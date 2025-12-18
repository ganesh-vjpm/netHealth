<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_Tasks" Codebehind="Tasks.ascx.cs" %>

<div id="tasksContainer" style="display:none;">    
    <div id="taskPad">&nbsp;</div>
    <div id="taskList">
        <div id="taskListTable">
            <asp:Repeater ID="rptVisitTasks" runat="server" OnItemDataBound="rptTasks_ItemDataBound">
                <HeaderTemplate>
                    <table>  
                      <tr>
                        <td colspan="2">
                          <span>Visit <asp:Literal runat="server" ID="litAlertsLabel" /></span>
                        </td>
                        <td class="completeBy">
                          <u>Complete By</u>
                        </td>
                      </tr>                      
                </HeaderTemplate>
                <ItemTemplate>
                    <tr>
                        <td class='description'>
                        <asp:HyperLink id="lnkDescription" runat="server">
                        <%# Eval("Description")%>                                   
                        </asp:HyperLink>               
                            <input type="hidden" value='<%# Eval("TaskID") %>' />
                        </td>
                        <td class='override'>
                            <a id="lnkOverride" runat="server" visible='<%# Eval("AllowUserOverride") %>' href="javascript:void(null);">Override</a>                            
                        </td>
                        <td class="completeBy">
                          <asp:Label ID="lblCompleteBy" runat="server" CssClass="completeBy"></asp:Label>
                        </td>
                        <td class='complete'>
                            <a id="lnkComplete" runat="server" visible='<%# Eval("AllowUserComplete") %>' href="javascript:void(null);">Complete</a>
                        </td>
                    </tr>
                    <tr class="extraInformation">
                      <td colspan='4' style="padding-left:15px;">
                        <div class='CDSExtraInformation' style='display:none;'>
                             <asp:Literal runat="server" ID="litReferenceInformation"></asp:Literal>
                             <asp:Literal runat="server" ID="litSourceAttribute"></asp:Literal>
                             <asp:Literal runat="server" ID="litDeveloperIntervention"></asp:Literal>
                             <asp:Literal runat="server" ID="litFundingSource"></asp:Literal>
                             <asp:Literal runat="server" ID="litReleaseRevisionDates"></asp:Literal>
                        </div>
                      </td>
                    </tr>
                    <tr id="trOverrideOptions" runat="server" visible='<%# Eval("AllowUserOverride") %>' class="overrideOptions" style="display:none;">
                        <td class="overrideReason" colspan="4">
                            <table>
                                <tr class='overrideOptions'>
                                    <td>
                                        Reason: <br />
                                        <select>
                                            <option value=""></option>
                                            <option value="OrderedElsewhere">Ordered Elsewhere</option>
                                            <option value="PatientRefusal">Patient Refusal</option>
                                            <option value="PhysicianDecision">Physician Decision</option>
                                            <option value="Other">Other</option>
                                        </select>        
                                    </td>
                                    <td>
                                        Details: <br />
                                        <input type="text" />                                                
                                        &nbsp;
                                        <a href="javascript:void(null);">Submit</a>                            
                                        <a href="javascript:void(null);">Cancel</a>                                        
                                    </td>
                                </tr>
                            </table>                            
                        </td>
                    </tr>
                </ItemTemplate>
                <FooterTemplate>
                    </table>
                </FooterTemplate>
            </asp:Repeater>
            <asp:Repeater ID="rptPatientTasks" runat="server" OnItemDataBound="rptTasks_ItemDataBound">
                <HeaderTemplate>
                    <table>  
                      <tr>
                        <td colspan="2">
                          <span>Patient <asp:Literal runat="server" ID="litAlertsLabel" /></span>
                        </td>
                        <td class="completeBy">
                          <u>Complete By</u>
                        </td>
                      </tr>                      
                </HeaderTemplate>
                <ItemTemplate>
                    <tr>
                        <td class='description'>
                        <asp:HyperLink id="lnkDescription" runat="server">
                        <%# Eval("Description")%>                                   
                        </asp:HyperLink>               
                            <input type="hidden" value='<%# Eval("TaskID") %>' />
                            &nbsp;&nbsp;&nbsp;
                            <asp:HyperLink runat="server" ID="lnkExtraInfo" Visible="false" onclick="Tasks.ToggleExtraAlertInformation(this)" ImageUrl="~/images/i.jpg" NavigateUrl="javascript:void(null);" style='vertical-align:top;' ></asp:HyperLink>
                        </td>
                        <td class='override'>
                            <a id="lnkOverride" runat="server" visible='<%# Eval("AllowUserOverride") %>' href="javascript:void(null);">Override</a>                            
                        </td>
                        <td class="completeBy">
                          <asp:Label ID="lblCompleteBy" runat="server" CssClass="completeBy"></asp:Label>
                        </td>
                        <td class='complete'>
                            <a id="lnkComplete" runat="server" visible='<%# Eval("AllowUserComplete") %>' href="javascript:void(null);">Complete</a>
                        </td>
                    </tr>
                    <tr class="extraInformation">
                      <td colspan='4' style="padding-left:15px;">
                        <div class='CDSExtraInformation' style='display:none;'>
                          <asp:Literal runat="server" ID="litReferenceInformation"></asp:Literal>
                          <asp:Literal runat="server" ID="litSourceAttribute"></asp:Literal>
                              <asp:Literal runat="server" ID="litDeveloperIntervention"></asp:Literal>
                              <asp:Literal runat="server" ID="litFundingSource"></asp:Literal>
                              <asp:Literal runat="server" ID="litReleaseRevisionDates"></asp:Literal>
                        </div>
                      </td>
                    </tr>
                    <tr id="trOverrideOptions" runat="server" visible='<%# Eval("AllowUserOverride") %>' class="overrideOptions" style="display:none;">
                        <td class="overrideReason" colspan="4">
                            <table>
                                <tr class='overrideOptions'>
                                    <td>
                                        Reason: <br />
                                        <select>
                                            <option value=""></option>
                                            <option value="OrderedElsewhere">Ordered Elsewhere</option>
                                            <option value="PatientRefusal">Patient Refusal</option>
                                            <option value="PhysicianDecision">Physician Decision</option>
                                            <option value="Other">Other</option>
                                        </select>        
                                    </td>
                                    <td>
                                        Details: <br />
                                        <input type="text" />                                                
                                        &nbsp;
                                        <a href="javascript:void(null);">Submit</a>                            
                                        <a href="javascript:void(null);">Cancel</a>                                        
                                    </td>
                                </tr>
                            </table>                            
                        </td>
                    </tr>
                </ItemTemplate>
                <FooterTemplate>
                    </table>
                </FooterTemplate>
            </asp:Repeater>
            <asp:Repeater ID="rptUserTasks" runat="server" OnItemDataBound="rptTasks_ItemDataBound">
                <HeaderTemplate>
                    <table>  
                      <tr>
                        <td colspan="2">
                          <span>User <asp:Literal runat="server" ID="litAlertsLabel" /></span>
                        </td>
                        <td class="completeBy">
                          <u>Complete By</u>
                        </td>
                      </tr>                      
                </HeaderTemplate>
                <ItemTemplate>
                    <tr>
                        <td class='description'>
                        <asp:HyperLink id="lnkDescription" runat="server">
                        <%# Eval("Description")%>                                   
                        </asp:HyperLink>               
                            <input type="hidden" value='<%# Eval("TaskID") %>' />
                        </td>
                        <td class='override'>
                            <a id="lnkOverride" runat="server" visible='<%# Eval("AllowUserOverride") %>' href="javascript:void(null);">Override</a>                            
                        </td>
                        <td class="completeBy">
                          <asp:Label ID="lblCompleteBy" runat="server" CssClass="completeBy"></asp:Label>
                        </td>
                        <td class='complete'>
                            <a id="lnkComplete" runat="server" visible='<%# Eval("AllowUserComplete") %>' href="javascript:void(null);">Complete</a>
                        </td>
                    </tr>
                    <tr class="extraInformation">
                      <td colspan='4' style="padding-left:15px;">
                        <div class='CDSExtraInformation' style='display:none;'>
                          <asp:Literal runat="server" ID="litReferenceInformation"></asp:Literal>
                          <asp:Literal runat="server" ID="litSourceAttribute"></asp:Literal>
                          <asp:Literal runat="server" ID="litDeveloperIntervention"></asp:Literal>
                          <asp:Literal runat="server" ID="litFundingSource"></asp:Literal>
                          <asp:Literal runat="server" ID="litReleaseRevisionDates"></asp:Literal>
                        </div>
                      </td>
                    </tr>
                    <tr id="trOverrideOptions" runat="server" visible='<%# Eval("AllowUserOverride") %>' class="overrideOptions" style="display:none;">
                        <td class="overrideReason" colspan="4">
                            <table>
                                <tr class='overrideOptions'>
                                    <td>
                                        Reason: <br />
                                        <select>
                                            <option value=""></option>
                                            <option value="OrderedElsewhere">Ordered Elsewhere</option>
                                            <option value="PatientRefusal">Patient Refusal</option>
                                            <option value="PhysicianDecision">Physician Decision</option>
                                            <option value="Other">Other</option>
                                        </select>        
                                    </td>
                                    <td>
                                        Details: <br />
                                        <input type="text" />                                                
                                        &nbsp;
                                        <a href="javascript:void(null);">Submit</a>                            
                                        <a href="javascript:void(null);">Cancel</a>                                        
                                    </td>
                                </tr>
                            </table>                            
                        </td>
                    </tr>
                </ItemTemplate>
                <FooterTemplate>
                    </table>
                </FooterTemplate>
            </asp:Repeater>
            <asp:Repeater ID="rptFacilityTasks" runat="server" OnItemDataBound="rptTasks_ItemDataBound">
                <HeaderTemplate>
                    <table>  
                      <tr>
                        <td colspan="2">
                          <span>Facility <asp:Literal runat="server" ID="litAlertsLabel" /></span>
                        </td>
                        <td class="completeBy">
                          <u>Complete By</u>
                        </td>
                      </tr>                      
                </HeaderTemplate>
                <ItemTemplate>
                    <tr>
                        <td class='description'>
                        <asp:HyperLink id="lnkDescription" runat="server">
                        <%# Eval("Description")%>                                   
                        </asp:HyperLink>               
                            <input type="hidden" value='<%# Eval("TaskID") %>' />
                        </td>
                        <td class='override'>
                            <a id="lnkOverride" runat="server" visible='<%# Eval("AllowUserOverride") %>' href="javascript:void(null);">Override</a>                            
                        </td>
                        <td class="completeBy">
                          <asp:Label ID="lblCompleteBy" runat="server" CssClass="completeBy"></asp:Label>
                        </td>
                        <td class='complete'>
                            <a id="lnkComplete" runat="server" visible='<%# Eval("AllowUserComplete") %>' href="javascript:void(null);">Complete</a>
                        </td>
                    </tr>
                    <tr class="extraInformation" style="padding-left:15px;">
                      <td colspan='4'>
                        <div class='CDSExtraInformation' style='display:none;'>
                          <asp:Literal runat="server" ID="litReferenceInformation"></asp:Literal>
                          <asp:Literal runat="server" ID="litSourceAttribute"></asp:Literal>
                              <asp:Literal runat="server" ID="litDeveloperIntervention"></asp:Literal>
                              <asp:Literal runat="server" ID="litFundingSource"></asp:Literal>
                              <asp:Literal runat="server" ID="litReleaseRevisionDates"></asp:Literal>
                        </div>
                      </td>
                    </tr>
                    <tr id="trOverrideOptions" runat="server" visible='<%# Eval("AllowUserOverride") %>' class="overrideOptions" style="display:none;">
                        <td class="overrideReason" colspan="4">
                            <table>
                                <tr class='overrideOptions'>
                                    <td>
                                        Reason: <br />
                                        <select>
                                            <option value=""></option>
                                            <option value="OrderedElsewhere">Ordered Elsewhere</option>
                                            <option value="PatientRefusal">Patient Refusal</option>
                                            <option value="PhysicianDecision">Physician Decision</option>
                                            <option value="Other">Other</option>
                                        </select>        
                                    </td>
                                    <td>
                                        Details: <br />
                                        <input type="text" />                                                
                                        &nbsp;
                                        <a href="javascript:void(null);">Submit</a>                            
                                        <a href="javascript:void(null);">Cancel</a>                                        
                                    </td>
                                </tr>
                            </table>                            
                        </td>
                    </tr>
                </ItemTemplate>
                <FooterTemplate>
                    </table>
                </FooterTemplate>
            </asp:Repeater>
        </div>
    </div>
    <div id="taskToggle">
        <ul>
            <li>
                <div id="taskToggleTest">
                <span>
                     <img id="imgTaskDrawerClose"   src="../images/DrawerClose.gif" alt="Close" style="display:none;" />
                     <img id="imgTaskDrawerOpen"   src="../images/DrawerOpen.gif" alt="Open" style="display:none;" />
</span> <span>Tasks</span>
                    <input id="test" name="address" type="text" style="visibility:hidden" />
                </div>
            </li>
        </ul>
    </div>
</div> 