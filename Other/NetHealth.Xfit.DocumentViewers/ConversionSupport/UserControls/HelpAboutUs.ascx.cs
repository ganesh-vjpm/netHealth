using System;
using NetHealth.WoundExpert.BasePages;
using NetHealth.WoundExpert.Business;
using NetHealth.WoundExpert.ExtensionMethods;
using System.Text;
using System.Text.RegularExpressions;
using NetHealth.WoundExpert.Legacy.ExtensionMethods;

public partial class UserControls_HelpAboutUs : NetHealthUserControl
{

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            var appBrand = ApplicationBrandingInformation.GetBrandingInformationFromURL(Request.Url.Host);
            var supportHoursStart = new DateTime(1970, 1, 1, 8, 0, 0);
            var weekdaySupportHoursEnd = new DateTime(1970, 1, 1, 21, 0, 0);
            var weekendSupportHoursEnd = new DateTime(1970, 1, 1, 18, 0, 0);

            //Contact Us
            litClientServicesPhone.Text = appBrand.SupportPhoneNumber.FormattedNumber;

            litWeekdayClientServicesHours.Text =
                $"Monday-Friday, {getTimeString(supportHoursStart)} - {getTimeString(weekdaySupportHoursEnd)} ET";

            litWeekendClientServicesHours.Text =
                $"Saturday-Sunday, {getTimeString(supportHoursStart)} - {getTimeString(weekendSupportHoursEnd)} ET (On-Call)";

            //Provide a local time if we can
            if (CurrentFacility.HourDifferenceBetweenPittsburgh != 0)
            {
                litWeekdayClientServicesHoursLocal.Text = "&nbsp;&nbsp;&nbsp;<em>("
                          + getTimeString(supportHoursStart.AddHours(CurrentFacility.HourDifferenceBetweenPittsburgh)) + " - "
                          + getTimeString(weekdaySupportHoursEnd.AddHours(CurrentFacility.HourDifferenceBetweenPittsburgh)) + ")</em>";

                litWeekendClientServicesHoursLocal.Text = "&nbsp;&nbsp;&nbsp;<em>("
                          + getTimeString(supportHoursStart.AddHours(CurrentFacility.HourDifferenceBetweenPittsburgh)) + " - "
                          + getTimeString(weekendSupportHoursEnd.AddHours(CurrentFacility.HourDifferenceBetweenPittsburgh)) + ")</em>";
            }

            //Troubleshooting
            if (CurrentFacility.Settings.HasSetting("ReDoc"))
            {
                lblSupportEmail.Text = "Client Support Emails:";
                litSupportEmail.Text = "acutetherapy-support@nethealth.com" + "<br />" + "outpatienttherapy-support@nethealth.com" + "<br />" + "privatepracticetherapy-support@nethealth.com";
            }
            else
            {
                litSupportEmail.Text = "woundcare-support@nethealth.com";
            }
              

            litApplicationName.Text = appBrand.ApplicationName;
            litApplicationVersion.Text = appBrand.Version;
            litIPAddress.Text = Request.ClientIPAddress();

            string serverName = Environment.MachineName;
            litServer.Text = "Server " + Regex.Replace(serverName, "[a-zA-Z]", String.Empty);

            litBroswerType.Text = Request.Browser.Browser + " " + Request.Browser.Version;
            litUserAgent.Text = Request.UserAgent;

            //Meaningful Use
            if (appBrand.MUCertificateNumber.HasValue() && appBrand.MUCertificationDate.HasValue)
            {
                if (CurrentFacility.Settings.HasSetting("MUReports"))  //Facility is MU configured
                    litFacilityIsMU.Text = "<span style='color:green;font-weight:bold;'>This facility is set up for 2015 Edition Cures Update Health IT Certification.</span>";
                else
                    litFacilityIsMU.Text = "<span style='color:red;font-weight:bold;'>This facility is not set up for 2015 Edition Cures Update Health IT Certification.</span>";

                StringBuilder sbCertMessage = new StringBuilder();
                sbCertMessage.Append(appBrand.ApplicationName);
                sbCertMessage.Append(" ");
                sbCertMessage.Append(appBrand.Version);
                sbCertMessage.Append(" was certified on ");
                sbCertMessage.Append(appBrand.MUCertificationDate.Value.ToShortDateString());
                sbCertMessage.Append(" by Drummond Group.  The following information depicts the certification information:");
                litMUCertMessage.Text = sbCertMessage.ToString();

                litMUCertificateNumber.Text = appBrand.MUCertificateNumber;

                if (appBrand.MUCertificateID.HasValue())
                {
                    trMUCertificateID.Visible = true;
                    litMUCertificateID.Text = appBrand.MUCertificateID;
                }
            }
            else
            {
                cgMeaningfulUse.Visible = false;
            }
        }
    }

    private string getTimeString(DateTime dt)
    {
        return $"{dt.ToString("%h")} {(dt.Hour > 11 ? "p.m." : "a.m.")}";
    }
}