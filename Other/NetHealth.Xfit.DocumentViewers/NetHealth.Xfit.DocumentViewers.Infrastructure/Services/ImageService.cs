using NetHealth.WoundExpert.Collections;
using NetHealth.Xfit.DocumentViewers.Domain;
using NetHealth.Xfit.DocumentViewers.Domain.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure
{
    public class ImageService: IImageService
    {
        private readonly ILogService _logger;
		private readonly IHttpClientFactory _factory;
        public ImageService(ILogService logger, IHttpClientFactory factory)
        {
            _logger = logger;
			_factory = factory;
        }
        private string getPath(string basePath, string path)
        {
            return $"{basePath}{(basePath.EndsWith("/") ? string.Empty : "/")}{path}";
        }

        public async Task<string> GetDocumentImage(int facilityId, WoundExpertFileType imageType, string fileName)
		{
			var folder = WoundExpertFileTypeMethods.GetImageFolderName(imageType);
			try
			{
				var client = _factory.CreateClient("BlobFunctionsClient");

                var filepath = getPath(folder, fileName);
                var url = $"{getPath(client.BaseAddress.ToString(), $"api/BlobResource/GetResourceUrlRead?container={facilityId.ToString("000")}&resource={filepath}")}";
                return await client.GetStringAsync(url);
            }
			catch (HttpRequestException y)
			{
				if (y.StatusCode != System.Net.HttpStatusCode.NotFound)
					_logger.LogError(y, $"Error getting documenttype: {folder}  for facility:{facilityId}; error: {y.Message}", "GetDocumentImage");

			}
			catch (Exception x)
			{
				var msg = $"Error getting documenttype: {folder}  for facility:{facilityId}; error: {x.Message}";
				_logger.LogError(x, msg, "GetDocumentImage");
			}
			return null;
		}

		public async Task<string> GetFacilityBanner(int facilityId, int? componentofCareId)
        {
            var cocfileName = $"{facilityId}{(componentofCareId.HasValue ? $"-{componentofCareId}" : string.Empty)}";
            var url = string.Empty;
            if (componentofCareId.HasValue)
            {
                try
                {
                    var folder = WoundExpertFileTypeMethods.GetImageFolderName(WoundExpertFileType.FacilityBanner);
                    var client = _factory.CreateClient("BlobFunctionsClient");

                    var filepath = getPath(folder, cocfileName);
                    var bloburl = $"{getPath(client.BaseAddress.ToString(), $"api/BlobResource/GetResourceUrlRead?container={facilityId.ToString("000")}&resource={filepath}")}";
                    url= await client.GetStringAsync(bloburl);


                   // url = await _azureClient.GetResourceUrlAsync(facilityId.ToString("000"), folder, cocfileName);

                }
                catch (HttpRequestException y)
                {
                    if (y.StatusCode != System.Net.HttpStatusCode.NotFound)
                        _logger.LogInfo($"Error getting facilityBanner for facility:{facilityId}; ComponentofCareId:{componentofCareId}; error: {y.Message}");

                }
                catch (Exception x)
                {
                    var msg = $"Error getting facilityheader for facility:{facilityId};; ComponentofCareId:{componentofCareId}; error: {x.Message}";
                    _logger.LogError(x, msg, "GetFacilityHeader" );
                }
            }

            if (string.IsNullOrWhiteSpace(url))
            {
                url = await GetFacilityHeader(facilityId);
            }
            return url;
        }

        public async Task<string> GetFacilityHeader(int facilityId)
        {
            try
            {
                var folder = WoundExpertFileTypeMethods.GetImageFolderName(WoundExpertFileType.FacilityHeader);
                var client = _factory.CreateClient("BlobFunctionsClient");

                var filepath = getPath(folder, facilityId.ToString());
                var bloburl = $"{getPath(client.BaseAddress.ToString(), $"api/BlobResource/GetResourceUrlRead?container={facilityId.ToString("000")}&resource={filepath}")}";
                var url = await client.GetStringAsync(bloburl);


               return url;
            }
            catch (HttpRequestException y)
            {
                if (y.StatusCode != System.Net.HttpStatusCode.NotFound)
                    _logger.LogInfo($"Error getting facilityheader for facility:{facilityId}; error: {y.Message}");

            }
            catch (Exception x)
            {
                var msg= $"Error getting facilityheader for facility:{facilityId}; error: {x.Message}";
                _logger.LogError(x, msg,"GetFacilityHeader");
            }
            return null;
        }

		public async Task<List<ImageModel>> GetDocumentImages(int facilityId, WoundExpertFileType photoType, List<string> photoKeys)
		{
			var models = new List<ImageModel>();

			try
			{
				var imagePath = WoundExpertFileTypeMethods.GetImageFolderName(photoType);
				var thumbnailPath = GetThumbnailImagePath(imagePath);


                var urls= await GetMultipleUrls(facilityId, imagePath, photoKeys);
                var thumbnailurls = await GetMultipleUrls(facilityId, thumbnailPath, photoKeys);

                foreach (var imageId in photoKeys)
				{
					var url = urls.FirstOrDefault(u => !string.IsNullOrWhiteSpace(u) && u.Contains(imageId));
					var thumbUrl = thumbnailurls.FirstOrDefault(u => !string.IsNullOrWhiteSpace(u) && u.Contains(imageId));
					models.Add(new ImageModel()
					{
						ImageId = imageId,
						Source = url,
						ThumbnailSource = thumbUrl
					});
				}
			}
			catch (HttpRequestException y)
			{
				if (y.StatusCode != System.Net.HttpStatusCode.NotFound)
					_logger.LogInfo($"Error in ImageUrlService GetImageUrlModels for facilityId: {facilityId}; error: {y.Message}");
			}
			catch (Exception x)
			{
				var msg = $"Error in ImageUrlService GetImageUrlModels for facilityId: {facilityId}; error: {x.Message}";
				_logger.LogError(x, msg, "GetImageUrlModels");
			}
			return models;
		}

		public string GetThumbnailImagePath(string basePath)
		{
			return Path.Combine(basePath, "Thumbnail") + Path.DirectorySeparatorChar;
		}


        private async Task<List<string>> GetMultipleUrls(int facilityId, string folder, List<string> fileNames)
        {
            var client = _factory.CreateClient("BlobFunctionsClient");
            dynamic d = new ExpandoObject();
            d.Container = facilityId.ToString("000");
            d.ResourcePath = folder;
            d.Resources = fileNames;

            var content = JsonConvert.SerializeObject(d);
            var body = new StringContent(content, Encoding.UTF8, "application/json");

            var url = $"{getPath(client.BaseAddress.ToString(), $"api/BlobResource/GenerateResourcesUrlsRead")}";
            var response = await client.PostAsync(url, body);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<List<string>>();
            }
            else
            {
                _logger.LogError(null,$"BlobFunctions GetFolderResourcesUrlsRead returned {response.StatusCode} for {url}", "BlobFunctions GetFolderReadResourceUrlsAsync");
            }
            return new List<string>();
        }
	}
}
