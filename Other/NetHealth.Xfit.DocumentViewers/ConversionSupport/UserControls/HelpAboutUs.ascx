<%@ Control Language="C#" AutoEventWireup="true" Inherits="UserControls_HelpAboutUs" Codebehind="HelpAboutUs.ascx.cs" %>

<WoundExpert:ContentGroup runat="server" id="cgContactUs" Collapsible="false" Title="Contact Us">
    

    <script type="text/javascript">
        var startPingTime, endPingTime, startDownload, endDownload, startUpload, endUpload, totalPingTime, totalDownloadTime, totalUploadTime;
        var imageAddr = "../images/download_test.jpg"; 
        
        function startTimer()
        {
            $('#btnPingTest').prop('disabled', true);
            clearLabels();
            $('#imgSpinner').show();
            startPingTime = performance.now();
            
            $.ajax({
                url: "../Test/TestRoundTrip",
                type: 'GET',
                success: function (e, data) {
                    if (e === 'testString') {
                        endPingTime = performance.now();
                        totalPingTime = Math.round(endPingTime - startPingTime);

                        var download = new Image();
                                download.onload = function () {
                                    endDownload = performance.now();
                                    totalDownloadTime = Math.round(endDownload - startDownload);
                                    var testString = getRandomString(50 * 1024);
                                    startUpload = performance.now();
                                    $.ajax({
                                        url: "../Test/UploadTest?randomizer=" + startUpload,
                                        type: 'POST',
                                        data: { testString: testString },
                                        success: function (e, data) {
                                            endUpload = performance.now();
                                            totalUploadTime = Math.round(endUpload - startUpload);
                                            $('#btnPingTest').prop('disabled', false);
                                            $('#imgSpinner').hide();
                                            setLabels();
                                            $.ajax({
                                                url: "../Test/LogPingTest",
                                                type: 'POST',
                                                data: { pingTime: totalPingTime, downloadTime: totalDownloadTime, uploadTime: totalUploadTime },
                                                dataType: "json",
                                                success: function (e, data) {
                                                }
                                            });
                                        },
                                        error: function (error) {
                                            $('#btnPingTest').prop('disabled', false);
                                            $('#imgSpinner').hide();
                                        }
                                    });

                                }
    
                                download.onerror = function (err, msg) {
                                    $('#btnPingTest').prop('disabled', false);
                                    $('#imgSpinner').hide();
                                }
    
                                startDownload = performance.now();
                                download.src = imageAddr + "?randomizer=" + startDownload;
                    }
                    else {
                        $('#spnPingTime').text('Ping unsuccessful, please try again.');
                    }
                },
                error: function (error) {
                    $('#btnPingTest').prop('disabled', false);
                    $('#imgSpinner').hide();
                }
            })
        }

        function getRandomString(length)
        {
            var s = '';
            do { s += Math.random().toString(36).substr(2); } while (s.length < length);
            s = s.substr(0, length);

            return s;
        }

        function setLabels()
        {
            $('#spnPingTime').text('Test 1: ' + totalPingTime + ' ms.');
            $('#spnDownloadTime').text('Test 2: ' + totalDownloadTime + ' ms.');
            $('#spnUploadTime').text('Test 3: ' + totalUploadTime + ' ms.');
        }

        function clearLabels()
        {
            $('#spnPingTime').text('');
            $('#spnPingTime').css('color', 'black');
            $('#spnDownloadTime').text('');
            $('#spnUploadTime').text('');
        }

    </script>

  <table class="vtAllTD">
    <tr>
      <td class="bold" style="width:210px;">Client Support Phone Number:</td>
      <td><asp:Literal runat="server" ID="litClientServicesPhone"></asp:Literal></td>
    </tr>
    <tr>
      <td class="bold">Client Support Hours:</td>
      <td>
        <asp:Literal runat="server" ID="litWeekdayClientServicesHours"></asp:Literal>
        <asp:Literal runat="server" ID="litWeekdayClientServicesHoursLocal"></asp:Literal>
        <br />
        <asp:Literal runat="server" ID="litWeekendClientServicesHours"></asp:Literal>
        <asp:Literal runat="server" ID="litWeekendClientServicesHoursLocal"></asp:Literal>
      </td>
    </tr>
    <tr>
     <td class="bold">
      <asp:Label ID="lblSupportEmail" runat="server" Text="Label"> Client Support Email: </asp:Label>
     </td>
     <td><asp:Literal runat="server" ID="litSupportEmail"></asp:Literal></td>
    </tr>
    <tr>
      <td class="bold">Feedback:</td>
      <td><a href="javascript:void(null);" onclick="CreateFullScreenModal('<%=ResolveUrl("~/Misc/feedback.aspx")%>');">Submit Feedback</a></td>
    </tr>
  </table>
</WoundExpert:ContentGroup>
<WoundExpert:ContentGroup runat="server" ID="cgAppAndTroubleshooting" Collapsible="false" Title="Application and Troubleshooting Information">
  <table class="vtAllTD">
    <tr>
      <td class="bold" style="width:210px;">Application Name:</td>
      <td><asp:Literal runat="server" ID="litApplicationName"></asp:Literal></td>
    </tr>
    <tr>
      <td class="bold">Application Version:</td>
      <td><asp:Literal runat="server" ID="litApplicationVersion"></asp:Literal></td>
    </tr>
    <tr>
      <td class="bold">IP Address:</td>
      <td><asp:Literal runat="server" ID="litIPAddress"></asp:Literal></td>
    </tr>
    <tr>
      <td class="bold">Server:</td>
      <td><asp:Literal runat="server" ID="litServer"></asp:Literal></td>
    </tr>
    <tr>
      <td class="bold">Browser Type/Version:</td>
      <td><asp:Literal runat="server" ID="litBroswerType"></asp:Literal></td>
    </tr>
    <tr>
      <td class="bold">Useragent:</td>
      <td><asp:Literal runat="server" ID="litUserAgent"></asp:Literal></td>
    </tr>
      <tr>
          <td class="bold">Ping Test: <img id="imgInfoButton" src='../images/infobutton.jpg' title="This can be used when trying to troubleshoot latency issues with Customer Support" /></td>
          <td>
              <button type="button" id="btnPingTest" onclick="startTimer();">Start</button>
              <img id="imgSpinner" src="../images/WorkingAnimation.gif" style="display:none; max-height: 20px; max-width: 20px;" /> &nbsp;&nbsp; 
              <span class="bold" id="spnPingTime"></span>&nbsp;&nbsp;&nbsp;
              <span class="bold" id="spnDownloadTime"></span>&nbsp;&nbsp;&nbsp;
              <span class="bold" id="spnUploadTime"></span>
          </td>
      </tr>
  </table>
</WoundExpert:ContentGroup>

<WoundExpert:ContentGroup runat="server" ID="cgMeaningfulUse" Collapsible="false" Title="Meaningful Use">
  <table class="vtAllTD">
    <tr>
      <td><asp:Literal runat="server" ID="litFacilityIsMU"></asp:Literal></td>
    </tr>
    <tr><td>&nbsp;</td></tr>
    <tr>
      <td>
        The PI Grid and CQM grid use aggregate data, which is run multiple times a week, overnight. Requests for more frequent delivery may be accommodated. (170.315.g.1 and 170.315.g.2)
      </td>
    </tr>
    <tr><td>&nbsp;</td></tr>
    <tr>
      <td>
        This Complete EHR is 2015 Edition compliant and has been certified by an ONC-ACB in accordance with the applicable certification criteria 
        adopted by the Secretary of the U.S. Department of Health and Human Services. This certification does not represent an endorsement by the 
        U.S. Department of Health and Human Services or guarantee the receipt of incentive payments.
      </td>
    </tr>
    <tr><td>&nbsp;</td></tr>
    <tr>
      <td class="bold"><asp:Literal runat="server" ID="litMUCertMessage"></asp:Literal></td>
    </tr>
    <tr>
      <td>
        <table class="vtAllTD">
          <tr>
            <td class="bold" style="width:210px;">Certificate Number:</td>
            <td><asp:Literal runat="server" ID="litMUCertificateNumber"></asp:Literal></td>
          </tr>
          <tr id="trMUCertificateID" runat="server" visible="false">
            <td class="bold" style="width:210px;">Certificate ID: <img id="imgInfoButtonCertID" src='../images/infobutton.jpg' title="The Certification ID is required when reporting your year-end data to CMS" /></td>
            <td><asp:Literal runat="server" ID="litMUCertificateID"></asp:Literal></td>
          </tr>
          <tr id="trg10">
            <td class="bold">Modules Tested:</td>
            <td>170.315 (a)(1-5, 9-10, 12-14); (b)(1-3, 6); (c)(1-3); (d)(1-9, 11); (e)(1-3); (g)(2-10); (h)(1); (b)(10); (b)(11)</td>
          </tr>
          <tr>
            <td class="bold">Clinical Quality Measures Tested:</td>
            <td>50v12; 68v13; 122v12; 138v12; 139v12; 156v12; 165v12</td>
          </tr>
          <tr>
            <td class="bold">Additional Software Used:</td>
            <td>Secure Exchange Solutions SES HISP, Secure Exchange Solutions SES Direct, Surescripts ePrescribing, MedlinePlus Connect, Swagger, Identity Server 4, First DataBank, NLM API, Net Health Patient Portal v1.0</td>
          </tr>
        </table>
      </td>
    </tr>
    <tr>
      <td class="bold">The following information discloses possible associated costs:</td>
    </tr>
    <tr>
      <td>
        <ul class='ShowBullet'>
            <li>This certified product-version requires an ongoing annual fee for Stage 2 exchange of secure messages and medical record files via a Direct account with third-party vendor, Secure Exchange Solutions (170.315.b.1 and 170.315.b.2).</li>
            <li>This certified product-version requires an ongoing annual fee to electronically prescribe controlled substances (EPCS), if elected for use by clients, via an account with third-party vendor, DrFirst (170.315.b.3).</li>
        </ul>
      </td>
    </tr>
  </table>
</WoundExpert:ContentGroup>