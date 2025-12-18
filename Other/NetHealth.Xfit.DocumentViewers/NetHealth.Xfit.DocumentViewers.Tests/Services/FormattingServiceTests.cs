using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

using NetHealth.Xfit.DocumentViewers.Domain;
using NetHealth.Xfit.DocumentViewers.Infrastructure;
using Moq;


namespace NetHealth.Xfit.DocumentViewers.Tests.Services
{
    [TestClass]
    public class FormattingServiceTests
    {
        Mock<IFormattingService> _formattingService;
        Mock<ILogService> _loggingClient;
        FormattingService formattingService;

        [TestInitialize]
        public void Initialize()
        {
            _loggingClient = new Mock<ILogService>();
            _formattingService = new Mock<IFormattingService>();

            formattingService = new FormattingService(_loggingClient.Object);
        }

        [DataTestMethod]
        [DataRow("04/17/2023 08:30:19 (SAWST)", "sa western standard time")]
        [DataRow("04/17/2023 08:30:19", null)]
        [DataRow("04/17/2023 08:30:19", "")]
        public void FormatDateString_Not_Valid_Timezone_Test(string expectedResult, string timezoneID)
        {
            string result = formattingService.GetFormattedDateString(new DateTime(2023, 4, 17, 8, 30, 19), true, timezoneID);

            Assert.AreEqual(expectedResult, result);
        }
     
    }
}
