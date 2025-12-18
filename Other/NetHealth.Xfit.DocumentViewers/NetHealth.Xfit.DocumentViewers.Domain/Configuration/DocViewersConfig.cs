
namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class DocViewersConfig
    {
        public string ApplicationName { get; set; }
        public string RedocConnection { get; set; }
        public string WoundExpertConnection { get; set; }
        public string ImageUrl { get; set; }
        public string ViewPath { get; set; }
        
        public string ClinicianLabel { get; set; }
        public string SecondClinicianLabel { get; set; }
        public string ComponentOfCareLabel { get; set; } 
        public string CacheName { get; set; }
        public string RedisUrl { get; set; }
        public string ExternalUrl { get; set; }
        public string EprescriptionServiceUrl { get; set; }
    }
}
