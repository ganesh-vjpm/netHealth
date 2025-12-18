using NetHealth.Xfit.DocumentViewers.Domain;
using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure
{
    public class BarcodeGeneratorService : IBarcodeGeneratorService
    {
        private readonly ILogService _logger;
        public string Pdf417=>"Pdf417";
        private readonly IHttpClientFactory _factory;
        public BarcodeGeneratorService(ILogService logger, IHttpClientFactory factory)
        {
            _logger = logger;
            _factory = factory;
        }

        public async Task<string> GetBarcode(BarCodeModel model)
        {

            if (string.IsNullOrWhiteSpace(model.Type)) return null;

            try
            {
                if (model.Type == Pdf417)
                    return await GetBarcodeforPDF147(model.Number, model.Orientation);

                var barcodeHeight = model.Height.HasValue ? model.Height : 100;
                var client = _factory.CreateClient("BlobFunctionsClient");

                var bloburl = $"{getPath(client.BaseAddress.ToString(), $"api/Barcode/GenerateLinearBarcode?type={model.Type}&data={model.Number}&height={barcodeHeight}&width={215}")}";
                return await client.GetStringAsync(bloburl);
            }
            catch (Exception x)
            {
                var msg = $"Error generating Barcode for type: {model.Type} and number: {model.Number}; Exception: {x.Message}";
                _logger.LogError(x, msg, "GetBarcode");
            }

            return null;
        }
       
        private async Task<string> GetBarcodeforPDF147(string number, Int16? orientation)
        {
            try
            {
                var barheight = 50;
                var width = 215;
                if (orientation != null && orientation == 90 || orientation == 270)
                {
                    barheight = 125;
                    width = 50;
                }

                var client = _factory.CreateClient("BlobFunctionsClient");

                var bloburl = $"{getPath(client.BaseAddress.ToString(), $"api/Barcode/GeneratePdf417Barcode?data={number}&height={barheight}&width={width}&&orientation={orientation}")}";
                return await client.GetStringAsync(bloburl);

               // return await _azureClient.GeneratePdf417Barcode(number, barheight, width, orientation);
            }
            catch (Exception x)
            {
                var msg = $"Error generating PDF417 Barcode for number: {number}; Exception: {x.Message}";
                _logger.LogError(x, msg, "GetBarcodeforPDF147");
            }
            return null;
        }
        private string getPath(string basePath, string path)
        {
            return $"{basePath}{(basePath.EndsWith("/") ? string.Empty : "/")}{path}";
        }
    }
}
