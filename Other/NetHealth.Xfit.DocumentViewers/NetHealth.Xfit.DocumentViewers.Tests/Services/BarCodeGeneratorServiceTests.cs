using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Moq.Protected;
using NetHealth.DocumentEntities;
using NetHealth.Xfit.DocumentViewers.Domain;
using NetHealth.Xfit.DocumentViewers.Infrastructure;
using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace NetHealth.Xfit.DocumentViewers.Tests.Services
{[TestClass]
    public class BarCodeGeneratorServiceTests
    {
        private IBarcodeGeneratorService _barcodeSvc;
        private Mock<ILogService> _logger;
        private Mock<IHttpClientFactory> _factory;

        [TestInitialize]
        public void Setup()
        {
            _logger = new Mock<ILogService>();
            _factory = new Mock<IHttpClientFactory>();
            var httpResponse = new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent("test")
            };
            var handlerMock = new Mock<HttpMessageHandler>();
            handlerMock
                .Protected()
                .Setup<Task<HttpResponseMessage>>(
                      "SendAsync",
            ItExpr.IsAny<HttpRequestMessage>(),
                      ItExpr.IsAny<CancellationToken>())
               .ReturnsAsync(httpResponse);
            var client = new HttpClient(handlerMock.Object) { BaseAddress = new Uri("http://www.google.com") };
            _factory.Setup(c => c.CreateClient(It.IsAny<string>())).Returns(client);

       _barcodeSvc = new BarcodeGeneratorService(_logger.Object, _factory.Object);
            

        }

        [TestMethod]
        public async Task GetBarcode_should_return_Barcode()
        {
            var model = new BarCodeModel()
            {
                Number = "1235",
                Orientation = 90,
                Height = 200,
                Type = "testtype"
            };

              var result = await _barcodeSvc.GetBarcode(model);

            Assert.IsNotNull(result);
            Assert.AreEqual("test", result);
                  }

        [DataTestMethod]
        [DataRow("")]
        [DataRow(" ")]
        [DataRow(null)]
        public async Task GetBarcode_should_return_null_for_empty_type(string type)
        {
            var model = new BarCodeModel()
            {
                Number = "hello1235",
                Orientation = 90,
                Height = 200,
                Type = type
            };
           
            var result = await _barcodeSvc.GetBarcode(model);

            Assert.IsNull(result);
        }

        [TestMethod]
        public async Task GetBarcode_should_return_pdf417()
        {
            var model = new BarCodeModel()
            {
                Number = "Hello",
                Orientation = 90,
                Height = 200,
                Type = _barcodeSvc.Pdf417
            };

            var result = await _barcodeSvc.GetBarcode(model);

            Assert.IsNotNull(result);
       
            Assert.AreEqual("test", result);
          }
    }
}
