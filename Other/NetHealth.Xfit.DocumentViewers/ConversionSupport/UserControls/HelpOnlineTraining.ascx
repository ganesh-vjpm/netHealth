<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_HelpOnlineTraining" Codebehind="HelpOnlineTraining.ascx.cs" %>
<div id="onlineTrainingContainer">
    <WoundExpert:ContentGroup ID="cgGoToMeeting" runat="server" Title="GoToMeeting" Collapsible="true" CollapsedState="Collapsed">
        <div id="goToMeetingContainer">
            <div id="meetingIDContatiner">
              <%--<img src="../images/meetNowTopWh.gif" alt="Enter Meeting ID" />--%>
              <span class="enterMeetingID">Enter Meeting ID</span>
              <asp:TextBox ID="txtMeetingID" runat="server" />
            </div>
            <asp:ImageButton ID="btnGoToMeeting" runat="server" ImageUrl="../images/meetNowBotWh.gif" OnClick="btnGoToMeeting_Click" CausesValidation="false" />
        </div>
    </WoundExpert:ContentGroup>            
    <WoundExpert:ContentGroup ID="cgWebinars" runat="server" Title="Webinar Training" Collapsible="false">
        <div id="webinarContainer">
            <h3>GoToMeeting Webinar System Requirements</h3>
            <p>
                PC-based attendees: Windows® 2000, XP Home, XP Pro, 2003 Server, or Vista<br />
                Macintosh®-based attendees: Mac OS® X 10.4 (Tiger®) or newer<br />
            </p>        
            <p>Register for a session now by clicking a date below:</p>            
            <asp:Repeater runat="server" ID="rptWebinarSections" OnItemDataBound="rptWebinarSections_ItemDataBound">
                <HeaderTemplate>                                
                    <div class="webinarSections">
                </HeaderTemplate>
                <ItemTemplate>
                    <div class="webinarSection left">
                        <h4><%#Eval("Name")%></h4>
                        <p><%#Eval("Description")%></p>
                        <asp:Repeater runat="server" ID="rptWebinars">
                            <HeaderTemplate>                
                                <div class="webinars">
                                    <ul>
                            </HeaderTemplate>
                            <ItemTemplate>
                                        <li><a href='<%#Eval("WebinarLink")%>' target="_blank"><%#Eval("WebinarDescription")%></a></li>
                            </ItemTemplate>                    
                            <FooterTemplate>
                                    </ul>
                                </div>                        
                            </FooterTemplate>
                        </asp:Repeater>
                        <asp:PlaceHolder runat="server" ID="phNoWebinarsAvailable">
                            <p class="noWebinarsAvailable">There are no webinars currently scheduled</p>
                        </asp:PlaceHolder>                
                    </div>
                </ItemTemplate>
                <AlternatingItemTemplate>
                    <div class="webinarSection right">
                        <h4><%#Eval("Name")%></h4>
                        <p><%#Eval("Description")%></p>
                        <asp:Repeater runat="server" ID="rptWebinars">
                            <HeaderTemplate>                
                                <div class="webinars">
                                    <ul>
                            </HeaderTemplate>
                            <ItemTemplate>
                                    <li><a href='<%#Eval("WebinarLink")%>' target="_blank"><%#Eval("WebinarDescription")%></a></li>
                            </ItemTemplate>                    
                            <FooterTemplate>
                                    </ul>
                                </div>                        
                            </FooterTemplate>
                        </asp:Repeater>
                        <asp:PlaceHolder runat="server" ID="phNoWebinarsAvailable">
                            <p class="noWebinarsAvailable">There are no webinars currently scheduled</p>
                        </asp:PlaceHolder>                
                    </div>   
                    <div class="clear"></div>             
                </AlternatingItemTemplate>
                <FooterTemplate>                          
                        <div class="clear"></div>                       
                    </div>
                </FooterTemplate>
            </asp:Repeater>
        </div>            
    </WoundExpert:ContentGroup>
</div>