<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_NavigationMenu" Codebehind="NavigationMenu.ascx.cs" %>
<div id="navMenuContainer">
                <div id="divPatients" class="NoPrint" style="margin-bottom: 5px; float: right;">
                    <span id="spnPatientSearch" style="position:relative"> 
                        <WoundExpert:TextBox ID="txtPatientSearch" runat="server" CssClass="fadeTextBoxText" Text="Patient Search"></WoundExpert:TextBox>
                        <asp:ImageButton ID="btnSearch" runat="server" ImageUrl="../images/btn_Search.gif"
                        AlternateText="Start Search" OnClick="btnSearch_Click" CssClass="vb"
                         CausesValidation='false' Visible="False" />
                        <a href="#" onclick="SendSearch();">
                            <asp:Image ID="imgSearch" runat="server" AlternateText="Start Search" CssClass="vb" />
                        </a>
                    </span>
                </div>    
                <div id="TabNav" style="float: left;">
                    <asp:Repeater ID="rptTabs" runat="server" OnItemDataBound="TabBound">
                                <ItemTemplate>                                
                                        <asp:HyperLink ID="hlTabLink" runat="server" />
                                </ItemTemplate>
                    </asp:Repeater>   
                </div>
        <div class="cl menuContent">
                <asp:Menu ID="navMenu" runat="server" Orientation="Horizontal"
                 DisappearAfter="750" OnMenuItemDataBound="NavMenu_ItemDataBound"
                 StaticEnableDefaultPopOutImage="False" DynamicEnableDefaultPopOutImage="False"
                 StaticDisplayLevels="1" StaticBottomSeparatorImageUrl="../images/subMenuVR.gif"
                 >
                 <LevelSubMenuStyles>
                    <asp:SubMenuStyle CssClass="subMenu" />
                 </LevelSubMenuStyles>
                 <StaticMenuItemStyle CssClass="staticMenuItem" />
                 <StaticHoverStyle CssClass="staticMenuItemHover" />
                 <DynamicMenuItemStyle CssClass="dynamicMenuItem" />
                 <DynamicHoverStyle CssClass="hoverMenuItem" />
                 <StaticSelectedStyle CssClass="selectedMenuItem" />             
                 </asp:Menu>
       </div>
</div>