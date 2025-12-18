using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Server.Kestrel.Core.Features;
using Microsoft.Extensions.Configuration;
using NetHealth.Client;
using NetHealth.Services.EPrescriptionMessages.Models.TransferObjects;
using NetHealth.Xfit.DocumentViewers.Domain;
using NetHealth.Xfit.DocumentViewers.Domain.Interfaces.Contracts;
using NSoup.Parse;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure.Services
{
    public class PharmacyService : IPharmacyService
    {
        private readonly DocViewersConfig _config;
        private readonly ICustomPharmacyRepository _customPharmacyRepository;
        private readonly ILogService _logger;
        private readonly IRestClientHelper _restClientHelper;
        private readonly IMapper _mapper;

        public PharmacyService(DocViewersConfig config, ICustomPharmacyRepository customPharmacyRepository, ILogService logger, IRestClientHelper restClientHelper, IMapper mapper)
        {
            _customPharmacyRepository = customPharmacyRepository;
            _config = config;
            _logger = logger;
            _restClientHelper = restClientHelper;
            _mapper = mapper;
        }

        public async Task<PharmacyModel> GetPharmacy(string ncpdpId, int? pharmacyId)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(ncpdpId))
                {
                    var querys = new Dictionary<string, string>() { { "Ncpdpid", ncpdpId.ToString() } };
                    var url = _config.EprescriptionServiceUrl;
                    var route = "Pharmacy/GetPharmacy";
                    var finalUrl = $"{url}{(!url.EndsWith("/") ? "/" : string.Empty)}{route}";

                    var pharmacySerachModel = await _restClientHelper.Get<PharmacySearch>(finalUrl, querys);

                    if (pharmacySerachModel != null)
                    {
                        return _mapper.Map<PharmacySearch, PharmacyModel>(pharmacySerachModel);
                    }
                }
                else if (pharmacyId.HasValue)
                {
                    var customPharmacyModel = await _customPharmacyRepository.GetCustomPharmacy(pharmacyId.Value);
                    if (customPharmacyModel != null)
                    {
                        return _mapper.Map<CustomPharmacy, PharmacyModel>(customPharmacyModel);
                    }
                }                
            }
            catch (Exception x)
            {
                _logger.LogError(x, $"Error getting Pharmacy for NCPDPID: {ncpdpId}; error: {x.Message}", "GetPharmacy");
            }
            return null;
        }
    }
}