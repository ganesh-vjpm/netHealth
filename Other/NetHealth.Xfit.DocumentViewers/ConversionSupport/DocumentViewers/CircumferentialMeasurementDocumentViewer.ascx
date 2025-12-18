<%@ Control Language="C#" AutoEventWireup="true"
  Inherits="DocumentViewers_CircumferentialMeasurementDocumentViewer" Codebehind="CircumferentialMeasurementDocumentViewer.ascx.cs" %>
<%@ Register TagPrefix="WoundExpert" TagName="CustomQuestionsViewer" Src="~/DocumentLibrary/CustomQuestionsViewer.ascx" %>
<table id="tblGodTable" border="0" runat="server">
  <tr>
    <td>
      <WoundExpert:ContentGroup runat="server" BodyCSSClass="LowerExtremityMeasurements"
        ID="cgLowerExtremityMeasurements" Visible="False">
        <table class="SectionTable" border="0" style="width: 100%;">
          <tr>
            <th colspan="2" style="text-align: left">
              Lower Extremity Measurements
            </th>
          </tr>
          <tr>
            <td width="50%">
              <table border="0">
                <tr runat="server" id="TRpreMetatarsalHeads" visible="false">
                  <td class="FieldLabel"><span>(L) Metatarsal Heads (Before):</span></td>
                  <td class="FieldInput">
                    <asp:Label runat="server" ID="lblPreMetatarsalHeads"></asp:Label>
                  </td>
                </tr>
                <tr runat="server" id="TRpostMetatarsalHeads" visible="false">
                  <td class="FieldLabel"><span>(L) Metatarsal Heads (After):</span></td>
                  <td class="FieldInput">
                    <asp:Label runat="server" ID="lblPostMetatarsalHeads"></asp:Label>
                  </td>
                </tr>
                <tr runat="server" id="TRpreArch" visible="false">
                  <td class="FieldLabel"><span>(L) Arch (Before):</span></td>
                  <td class="FieldInput">
                    <asp:Label runat="server" ID="lblPreArch"></asp:Label>
                  </td>
                </tr>
                <tr runat="server" id="TRpostArch" visible="false">
                  <td class="FieldLabel"><span>(L) Arch (After):</span></td>
                  <td class="FieldInput">
                    <asp:Label runat="server" ID="lblPostArch"></asp:Label>
                  </td>
                </tr>
                <tr runat="server" id="TRpreAnkle" visible="false">
                  <td class="FieldLabel"><span>(L) Ankle (Before):</span></td>
                  <td class="FieldInput">
                    <asp:Label runat="server" ID="lblPreAnkle"></asp:Label>
                  </td>
                </tr>
                <tr runat="server" id="TRpostAnkle" visible="false">
                  <td class="FieldLabel"><span>(L) Ankle (After):</span></td>
                  <td class="FieldInput">
                    <asp:Label runat="server" ID="lblPostAnkle"></asp:Label>
                  </td>
                </tr>
                <tr runat="server" id="TRpre10MedialMalleolus" visible="false">
                  <td class="FieldLabel"><span>(L) 10 cm above Medial Malleolus (Before):</span></td>
                  <td class="FieldInput">
                    <asp:Label runat="server" ID="lblPre10MedialMalleolus"></asp:Label>
                  </td>
                </tr>
                <tr runat="server" id="TRpost10MedialMalleolus" visible="false">
                  <td class="FieldLabel"><span>(L) 10 cm above Medial Malleolus (After):</span></td>
                  <td class="FieldInput">
                    <asp:Label runat="server" ID="lblPost10MedialMalleolus"></asp:Label>
                  </td>
                </tr>
                <tr runat="server" id="TRpre20MedialMalleolus" visible="false">
                  <td class="FieldLabel"><span>(L) 20 cm above Medial Malleolus (Before):</span></td>
                  <td class="FieldInput">
                    <asp:Label runat="server" ID="lblPre20MedialMalleolus"></asp:Label>
                  </td>
                </tr>
                <tr runat="server" id="TRpost20MedialMalleolus" visible="false">
                  <td class="FieldLabel"><span>(L) 20 cm above Medial Malleolus (After):</span></td>
                  <td class="FieldInput">
                    <asp:Label runat="server" ID="lblPost20MedialMalleolus"></asp:Label>
                  </td>
                </tr>
                <tr runat="server" id="TRpreKnee" visible="false">
                  <td class="FieldLabel"><span>(L) Knee, 30 cm above Medial Malleolus (Before):</span>
                  </td>
                  <td class="FieldInput">
                    <asp:Label runat="server" ID="lblPreKnee"></asp:Label>
                  </td>
                </tr>
                <tr runat="server" id="TRpostKnee" visible="false">
                  <td class="FieldLabel"><span>(L) Knee, 30 cm above Medial Malleolus (After):</span>
                  </td>
                  <td class="FieldInput">
                    <asp:Label runat="server" ID="lblPostKnee"></asp:Label>
                  </td>
                </tr>
                <tr runat="server" id="TRpreThigh" visible="false">
                  <td class="FieldLabel"><span>(L) Thigh (Before):</span></td>
                  <td class="FieldInput">
                    <asp:Label runat="server" ID="lblPreThigh"></asp:Label>
                  </td>
                </tr>
                <tr runat="server" id="TRpostThigh" visible="false">
                  <td class="FieldLabel"><span>(L) Thigh (After):</span></td>
                  <td class="FieldInput">
                    <asp:Label runat="server" ID="lblPostThigh"></asp:Label>
                  </td>
                </tr>
                <tr runat="server" id="TRpreGroin" visible="false">
                  <td class="FieldLabel"><span>(L) Groin (Before):</span></td>
                  <td class="FieldInput">
                    <asp:Label runat="server" ID="lblPreGroin"></asp:Label>
                  </td>
                </tr>
                <tr runat="server" id="TRpostGroin" visible="false">
                  <td class="FieldLabel"><span>(L) Groin (After):</span></td>
                  <td class="FieldInput">
                    <asp:Label runat="server" ID="lblPostGroin"></asp:Label>
                  </td>
                </tr>
              </table>
            </td>
            <td width="50%">
              <table border="0">
                <tr runat="server" id="TRpreRightMetatarsalHeads" visible="false">
                  <td class="FieldLabel"><span>(R) Metatarsal Heads (Before):</span></td>
                  <td class="FieldInput">
                    <asp:Label runat="server" ID="lblPreRightMetatarsalHeads"></asp:Label>
                  </td>
                </tr>
                <tr runat="server" id="TRpostRightMetatarsalHeads" visible="false">
                  <td class="FieldLabel"><span>(R) Metatarsal Heads (After):</span></td>
                  <td class="FieldInput">
                    <asp:Label runat="server" ID="lblPostRightMetatarsalHeads"></asp:Label>
                  </td>
                </tr>
                <tr runat="server" id="TRpreRightArch" visible="false">
                  <td class="FieldLabel"><span>(R) Arch (Before):</span></td>
                  <td class="FieldInput">
                    <asp:Label runat="server" ID="lblPreRightArch"></asp:Label>
                  </td>
                </tr>
                <tr runat="server" id="TRpostRightArch" visible="false">
                  <td class="FieldLabel"><span>(R) Arch (After):</span></td>
                  <td class="FieldInput">
                    <asp:Label runat="server" ID="lblPostRightArch"></asp:Label>
                  </td>
                </tr>
                <tr runat="server" id="TRpreRightAnkle" visible="false">
                  <td class="FieldLabel"><span>(R) Ankle (Before):</span></td>
                  <td class="FieldInput">
                    <asp:Label runat="server" ID="lblPreRightAnkle"></asp:Label>
                  </td>
                </tr>
                <tr runat="server" id="TRpostRightAnkle" visible="false">
                  <td class="FieldLabel"><span>(R) Ankle (After):</span></td>
                  <td class="FieldInput">
                    <asp:Label runat="server" ID="lblPostRightAnkle"></asp:Label>
                  </td>
                </tr>
                <tr runat="server" id="TRpreRight10MedialMalleolus" visible="false">
                  <td class="FieldLabel"><span>(R) 10 cm above Medial Malleolus (Before):</span></td>
                  <td class="FieldInput">
                    <asp:Label runat="server" ID="lblPreRight10MedialMalleolus"></asp:Label>
                  </td>
                </tr>
                <tr runat="server" id="TRpostRight10MedialMalleolus" visible="false">
                  <td class="FieldLabel"><span>(R) 10 cm above Medial Malleolus (After):</span></td>
                  <td class="FieldInput">
                    <asp:Label runat="server" ID="lblPostRight10MedialMalleolus"></asp:Label>
                  </td>
                </tr>
                <tr runat="server" id="TRpreRight20MedialMalleolus" visible="false">
                  <td class="FieldLabel"><span>(R) 20 cm above Medial Malleolus (Before):</span></td>
                  <td class="FieldInput">
                    <asp:Label runat="server" ID="lblPreRight20MedialMalleolus"></asp:Label>
                  </td>
                </tr>
                <tr runat="server" id="TRpostRight20MedialMalleolus" visible="false">
                  <td class="FieldLabel"><span>(R) 20 cm above Medial Malleolus (After):</span></td>
                  <td class="FieldInput">
                    <asp:Label runat="server" ID="lblPostRight20MedialMalleolus"></asp:Label>
                  </td>
                </tr>
                <tr runat="server" id="TRpreRightKnee" visible="false">
                  <td class="FieldLabel"><span>(R) Knee, 30 cm above Medial Malleolus (Before):</span>
                  </td>
                  <td class="FieldInput">
                    <asp:Label runat="server" ID="lblPreRightKnee"></asp:Label>
                  </td>
                </tr>
                <tr runat="server" id="TRpostRightKnee" visible="false">
                  <td class="FieldLabel"><span>(R) Knee, 30 cm above Medial Malleolus (After):</span>
                  </td>
                  <td class="FieldInput">
                    <asp:Label runat="server" ID="lblPostRightKnee"></asp:Label>
                  </td>
                </tr>
                <tr runat="server" id="TRpreRightThigh" visible="false">
                  <td class="FieldLabel"><span>(R) Thigh (Before):</span></td>
                  <td class="FieldInput">
                    <asp:Label runat="server" ID="lblPreRightThigh"></asp:Label>
                  </td>
                </tr>
                <tr runat="server" id="TRpostRightThigh" visible="false">
                  <td class="FieldLabel"><span>(R) Thigh (After):</span></td>
                  <td class="FieldInput">
                    <asp:Label runat="server" ID="lblPostRightThigh"></asp:Label>
                  </td>
                </tr>
                <tr runat="server" id="TRpreRightGroin" visible="false">
                  <td class="FieldLabel"><span>(R) Groin (Before):</span></td>
                  <td class="FieldInput">
                    <asp:Label runat="server" ID="lblPreRightGroin"></asp:Label>
                  </td>
                </tr>
                <tr runat="server" id="TRpostRightGroin" visible="false">
                  <td class="FieldLabel"><span>(R) Groin (After):</span></td>
                  <td class="FieldInput">
                    <asp:Label runat="server" ID="lblPostRightGroin"></asp:Label>
                  </td>
                </tr>
              </table>
            </td>
          </tr>
        </table>
      </WoundExpert:ContentGroup>
    </td>
  </tr>
  <tr>
    <td>
      <WoundExpert:ContentGroup runat="server" BodyCSSClass="UpperExtremityMeasurements"
        ID="cgUpperExtremityMeasurements" Visible="False">
        <table class="SectionTable" border="0" style="width: 100%;">
          <tr>
            <th colspan="2" style="text-align: left">
              Upper Extremity Measurements
            </th>
          </tr>
          <tr>
            <td width="50%">
              <table border="0">
                <tr runat="server" id="TRpreMetacarpalHeads" visible="false">
                  <td class="FieldLabel"><span>(L) Metacarpal Heads (Before):</span></td>
                  <td class="FieldInput">
                    <asp:Label runat="server" ID="lblPreMetacarpalHeads"></asp:Label>
                  </td>
                </tr>
                <tr runat="server" id="TRpostMetacarpalHeads" visible="false">
                  <td class="FieldLabel"><span>(L) Metacarpal Heads (After):</span></td>
                  <td class="FieldInput">
                    <asp:Label runat="server" ID="lblPostMetacarpalHeads"></asp:Label>
                  </td>
                </tr>
                <tr runat="server" id="TRprePalm" visible="false">
                  <td class="FieldLabel"><span>(L) Palm (Before):</span></td>
                  <td class="FieldInput">
                    <asp:Label runat="server" ID="lblPrePalm"></asp:Label>
                  </td>
                </tr>
                <tr runat="server" id="TRpostPalm" visible="false">
                  <td class="FieldLabel"><span>(L) Palm (After):</span></td>
                  <td class="FieldInput">
                    <asp:Label runat="server" ID="lblPostPalm"></asp:Label>
                  </td>
                </tr>
                <tr runat="server" id="TRpreWrist" visible="false">
                  <td class="FieldLabel"><span>(L) Wrist (Before):</span></td>
                  <td class="FieldInput">
                    <asp:Label runat="server" ID="lblPreWrist"></asp:Label>
                  </td>
                </tr>
                <tr runat="server" id="TRpostWrist" visible="false">
                  <td class="FieldLabel"><span>(L) Wrist (Post):</span></td>
                  <td class="FieldInput">
                    <asp:Label runat="server" ID="lblPostWrist"></asp:Label>
                  </td>
                </tr>
                <tr runat="server" id="TRpre10Ulnar" visible="false">
                  <td class="FieldLabel"><span>(L) 10 cm above Ulnar Styloid (Before):</span></td>
                  <td class="FieldInput">
                    <asp:Label runat="server" ID="lblPre10Ulnar"></asp:Label>
                  </td>
                </tr>
                <tr runat="server" id="TRpost10Ulnar" visible="false">
                  <td class="FieldLabel"><span>(L) 10 cm above Ulnar Styloid (After):</span></td>
                  <td class="FieldInput">
                    <asp:Label runat="server" ID="lblPost10Ulnar"></asp:Label>
                  </td>
                </tr>
                <tr runat="server" id="TRpre20Ulnar" visible="false">
                  <td class="FieldLabel"><span>(L) 20 cm above Ulnar Styloid (Before):</span></td>
                  <td class="FieldInput">
                    <asp:Label runat="server" ID="lblPre20Ulnar"></asp:Label>
                  </td>
                </tr>
                <tr runat="server" id="TRpost20Ulnar" visible="false">
                  <td class="FieldLabel"><span>(L) 20 cm above Ulnar Styloid (After):</span></td>
                  <td class="FieldInput">
                    <asp:Label runat="server" ID="lblPost20Ulnar"></asp:Label>
                  </td>
                </tr>
                <tr runat="server" id="TRpreElbow" visible="false">
                  <td class="FieldLabel"><span>(L) Elbow (Before):</span></td>
                  <td class="FieldInput">
                    <asp:Label runat="server" ID="lblPreElbow"></asp:Label>
                  </td>
                </tr>
                <tr runat="server" id="TRpostElbow" visible="false">
                  <td class="FieldLabel"><span>(L) Elbow (After):</span></td>
                  <td class="FieldInput">
                    <asp:Label runat="server" ID="lblPostElbow"></asp:Label>
                  </td>
                </tr>
              </table>
            </td>
            <td width="50%">
              <table border="0">
                <tr runat="server" id="TRpreRightMetacarpalHeads" visible="false">
                  <td class="FieldLabel"><span>(R) Metacarpal Heads (Before):</span></td>
                  <td class="FieldInput">
                    <asp:Label runat="server" ID="lblPreRightMetacarpalHeads"></asp:Label>
                  </td>
                </tr>
                <tr runat="server" id="TRpostRightMetacarpalHeads" visible="false">
                  <td class="FieldLabel"><span>(R) Metacarpal Heads (After):</span></td>
                  <td class="FieldInput">
                    <asp:Label runat="server" ID="lblPostRightMetacarpalHeads"></asp:Label>
                  </td>
                </tr>
                <tr runat="server" id="TRpreRightPalm" visible="false">
                  <td class="FieldLabel"><span>(R) Palm (Before):</span></td>
                  <td class="FieldInput">
                    <asp:Label runat="server" ID="lblPreRightPalm"></asp:Label>
                  </td>
                </tr>
                <tr runat="server" id="TRpostRightPalm" visible="false">
                  <td class="FieldLabel"><span>(R) Palm (After):</span></td>
                  <td class="FieldInput">
                    <asp:Label runat="server" ID="lblPostRightPalm"></asp:Label>
                  </td>
                </tr>
                <tr runat="server" id="TRpreRightWrist" visible="false">
                  <td class="FieldLabel"><span>(R) Wrist (Before):</span></td>
                  <td class="FieldInput">
                    <asp:Label runat="server" ID="lblPreRightWrist"></asp:Label>
                  </td>
                </tr>
                <tr runat="server" id="TRpostRightWrist" visible="false">
                  <td class="FieldLabel"><span>(R) Wrist (Post):</span></td>
                  <td class="FieldInput">
                    <asp:Label runat="server" ID="lblPostRightWrist"></asp:Label>
                  </td>
                </tr>
                <tr runat="server" id="TRpreRight10Ulnar" visible="false">
                  <td class="FieldLabel"><span>(R) 10 cm above Ulnar Styloid (Before):</span></td>
                  <td class="FieldInput">
                    <asp:Label runat="server" ID="lblPreRight10Ulnar"></asp:Label>
                  </td>
                </tr>
                <tr runat="server" id="TRpostRight10Ulnar" visible="false">
                  <td class="FieldLabel"><span>(R) 10 cm above Ulnar Styloid (After):</span></td>
                  <td class="FieldInput">
                    <asp:Label runat="server" ID="lblPostRight10Ulnar"></asp:Label>
                  </td>
                </tr>
                <tr runat="server" id="TRpreRight20Ulnar" visible="false">
                  <td class="FieldLabel"><span>(R) 20 cm above Ulnar Styloid (Before):</span></td>
                  <td class="FieldInput">
                    <asp:Label runat="server" ID="lblPreRight20Ulnar"></asp:Label>
                  </td>
                </tr>
                <tr runat="server" id="TRpostRight20Ulnar" visible="false">
                  <td class="FieldLabel"><span>(R) 20 cm above Ulnar Styloid (After):</span></td>
                  <td class="FieldInput">
                    <asp:Label runat="server" ID="lblPostRight20Ulnar"></asp:Label>
                  </td>
                </tr>
                <tr runat="server" id="TRpreRightElbow" visible="false">
                  <td class="FieldLabel"><span>(R) Elbow (Before):</span></td>
                  <td class="FieldInput">
                    <asp:Label runat="server" ID="lblPreRightElbow"></asp:Label>
                  </td>
                </tr>
                <tr runat="server" id="TRpostRightElbow" visible="false">
                  <td class="FieldLabel"><span>(R) Elbow (After):</span></td>
                  <td class="FieldInput">
                    <asp:Label runat="server" ID="lblPostRightElbow"></asp:Label>
                  </td>
                </tr>
              </table>
            </td>
          </tr>
        </table>
      </WoundExpert:ContentGroup>
    </td>
  </tr>
</table>
<div id="divCustomQuestions">
    <WoundExpert:CustomQuestionsViewer runat="server" ID="customQuestionsViewer" />
</div>
<div class="cg" id="divNotes" runat="Server" visible=false>
    <h2>
        Notes
    </h2>
    <div class="FullPage cgBodyNoBG">
        <asp:Label ID="lblNotes" runat="server"></asp:Label>
    </div>
</div>
