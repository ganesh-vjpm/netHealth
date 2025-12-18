using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using NetHealth.Xfit.DocumentViewers.Domain;
using NetHealth.Xfit.DocumentViewers.Domain.Interfaces.Contracts;
using NetHealth.Xfit.DocumentViewers.Domain.Interfaces.Repositories;
using NetHealth.Xfit.DocumentViewers.Domain.Models;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure.Services
{
    public class PatientService : IPatientService
    {
        private readonly IHomeHealthCompanyRepository _homeHealthCompanyRepository;
        private readonly IPatientProtectedInformationRepository _patientProtectedInformationRepository;
        private readonly IMapper _mapper;
        private readonly ICodeTablesService _codeTablesService;

        public PatientService(IHomeHealthCompanyRepository homeHealthCompanyRepository, IPatientProtectedInformationRepository patientProtectedInformationRepository, IMapper mapper, ICodeTablesService codeTablesService)
        {
            _homeHealthCompanyRepository = homeHealthCompanyRepository;
            _patientProtectedInformationRepository = patientProtectedInformationRepository;
            _mapper = mapper;
            _codeTablesService = codeTablesService;
        }

        public async Task<HomeHealthCompanyModel> GetHomeHealthCompany(int homeHealthCompanyId)
        {
            var homeHealthCompany = await _homeHealthCompanyRepository.GetHomeHealthCompany(homeHealthCompanyId);
            if(homeHealthCompany != null)
            {
                var homeHealthCompanyModel = _mapper.Map<HomeHealthCompanyModel>(homeHealthCompany);
                return homeHealthCompanyModel;
            }
            return null;
        }

        public async Task<string> GetPatientSSN(int patientDocumentId)
        {
            var ssn = await _patientProtectedInformationRepository.GetPatientSSN(patientDocumentId);
            return ssn; 
        }

        public async Task<string> GetPrimaryPayer(int? primaryPayerId)
        {
            var payer = await _codeTablesService.GetPrimaryPayer(primaryPayerId);
            return payer;
        }
    }
}