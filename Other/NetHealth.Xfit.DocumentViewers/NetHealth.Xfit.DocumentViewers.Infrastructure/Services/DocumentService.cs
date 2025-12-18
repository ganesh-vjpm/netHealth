using AutoMapper;
using Microsoft.AspNetCore.Hosting;
using NetHealth.DocumentEntities;
using NetHealth.DocumentEntities.Contracts;
using NetHealth.Xfit.DocumentViewers.Domain;
using NetHealth.Xfit.DocumentViewers.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure
{
    /// <summary>
    /// Service for Loading Base Document Model data
    /// Do not add Document Specific functionality here - instead inject a service into the View
    /// </summary>
    public class DocumentService : ServiceBase, IDocumentService
    {
        private Microsoft.AspNetCore.Hosting.IWebHostEnvironment _host { get; set; }

        private readonly IFacilitySettingsInstanceRepository _facilitySettingsInstanceRepository;
        private readonly IMasterDocumentOptionRepository _masterDocRepo;
        private readonly IDocumentFacilityOptionsRepository _docFacilityOptionRepo;
        private readonly IVisitService _visitService;
        private readonly IFacilityRepository _facilityRepository;
        private readonly IDocumentEntityService _docEntityService;
        private readonly IElectronicSignatureRepository _electronicSignatureRepository;
        private readonly IFormattingService _formattingService;
        private readonly IHeaderFooterLayoutService _layoutSvc;
        private readonly IDocumentLibraryService _documentLibraryService;
        private readonly IAddendumRepository _addendumRepository;
        private readonly IReDocLegacyClinicalDocumentService _reDocLegacyClinicalDocumentService;
		private readonly DocViewersConfig _config;

        public DocumentService(IMapper mapper, ILogService logger, IFacilitySettingsInstanceRepository facilitySettingsrepo, 
            IDocumentFacilityOptionsRepository docOptionRepo, IMasterDocumentOptionRepository masterDocRepo, IFacilityRepository facilityRepo,
            IWebHostEnvironment host, DocViewersConfig config, 
            IElectronicSignatureRepository electronicSignatureRepo, IDocumentEntityService docEntityService, IFormattingService formattingSvc, 
            IHeaderFooterLayoutService layoutSvc, IDocumentLibraryService documentLibraryService, 
            IAddendumRepository addendumRepo, IReDocLegacyClinicalDocumentService reDocLegacyClinicalDocumentService,
            IVisitService visitSvc) : base(mapper, logger)
        {
            _facilitySettingsInstanceRepository = facilitySettingsrepo;
            _masterDocRepo = masterDocRepo;
            _docFacilityOptionRepo = docOptionRepo;
            _facilityRepository = facilityRepo;
            _electronicSignatureRepository = electronicSignatureRepo;
            _host = host;
            _config = config;
            _docEntityService = docEntityService;
            _layoutSvc = layoutSvc;
            _formattingService = formattingSvc;
            _documentLibraryService = documentLibraryService;
            _addendumRepository = addendumRepo;
            _reDocLegacyClinicalDocumentService = reDocLegacyClinicalDocumentService;
            _visitService = visitSvc;
		}


        public async Task<BaseDocumentModel> GetDocument(string docType, int documentId, int facilityId, bool showAddendums = false, bool isClinicalReport = false)
        {
            var document = await _docEntityService.GetDocument(documentId, docType, facilityId);
            if (document == null) return null;

            try
            {
                var sourceType = Type.GetType($"NetHealth.DocumentEntities.{document.DocumentType}, NetHealth.DocumentEntities");
                Type desttype = null;
                if (document.DocumentType.Contains("CustomForm"))
                {
                    desttype = typeof(CustomFormDocumentBaseModel);
                }
                else
                {
                    desttype = Type.GetType($"NetHealth.Xfit.DocumentViewers.Domain.{document.DocumentType}Model, NetHealth.Xfit.DocumentViewers.Domain");
                }

				BaseDocumentModel model;
				if (document.DocumentType == "ReDocLegacyClinicalDocument")
				{
					var reDocModel = (ReDocLegacyClinicalDocumentModel)Mapper.Map(document, sourceType, typeof(ReDocLegacyClinicalDocumentModel));
					reDocModel.ClinicalXml = await _reDocLegacyClinicalDocumentService.GetClinicalXml(reDocModel.ReDocLegacyClinicalId);
					model = reDocModel;
				}
				else
				{
					model = Mapper.Map(document, sourceType, desttype) as BaseDocumentModel;
				}


				model.BaseImageUrl = _config.ImageUrl;
                model.Properties.Settings = await PopulateSettings(model.Properties.FacilitySettingsInstanceID);

                var option = await GetDocumentFacilityOptions(model.DocumentType, model.Properties.FacilityID);

                var facility = await _facilityRepository.GetFacility(model.Properties.FacilityID);

                facility.CurrentFacilitySettingsInstance = await _facilitySettingsInstanceRepository.GetCurrentSettings(model.Properties.FacilityID);
                var visit = await _visitService.GetVisit(model.Properties.VisitID, model.Properties.Patient.ID);

                await PopulateHeaderModel(visit, model.HeaderModel, model.Properties, option);
				await SetCurrentFacilityProperties(visit, model, facility.CurrentFacilitySettingsInstance.Settings);
				SetPropertiesFromConfig(model);
				var cocId = isClinicalReport ? visit.ComponentOfCareId : (int?)null;
				await _layoutSvc.SetHeaderFooterProperties(model, option, facility.CurrentFacilitySettingsInstance.Settings, visit?.AccountNumber, cocId);
				model.DocumentName = option.DocumentName;
				model.Discipline = visit?.TreatmentCycle?.Discipline;
				model.ExternalUrl = _config.ExternalUrl;
				model.Is24HourTime = facility.TwentyFourHourTime.HasValue && facility.TwentyFourHourTime.Value == 1;
				model.EnteredBy = GetEnteredBy(model, facility);

				if (document.DocumentType == "ReDocLegacyClinicalDocument")
                {
                    return model;
                }

				model.IsInitialVisit = visit?.VisitType == "Initial Evaluation";
                model.CurrentFacilitySettings = getdictionary<FacilitySettingsItem>(facility.CurrentFacilitySettingsInstance.Settings);
                model.Signatures = await GetElectronicSignatures(documentId, facility.TwentyFourHourTime);
                model.ShowAddendums = showAddendums && (model.Properties.HasSetting(FacilitySettingsKeys.DocumentLocking) || model.HasCurrentFacilitySetting(FacilitySettingsKeys.DocumentLocking)); 

                if (model.ShowAddendums)
                {
                    model.Addendums = await GetAddendums(documentId);
                }
                //Only show modified version if the latest version is signed
                if (model.Signatures.Any())
                {
                    model.DocumentTrailWithSignatures = await GetDocumentTrailWithSignatures(model.CurrentFacilitySettings, documentId, facility.TwentyFourHourTime);
                }
                if (isClinicalReport)
                {
                    model.HeaderModel.PatientHeader.PatientHeaderType = PatientHeaderType.Therapy;
                    model.ShowHeaderFooter = false;
                }

                return model;

            }
            catch (Exception x)
            {
                LogError(x, $"Error setting documentProperties for documenttyye: {docType}, id:{documentId}, message:{x.Message}", "GetDocument");
                return null;
            }
        }

        private async Task PopulateHeaderModel(VisitModel visit, HeaderModel model, DocumentPropertiesModel properties, DocumentFacilityOptionModel options)
        {
            model.Title = GetDocumentTitle(options);
            model.PatientHeader.Patient = properties.Patient;
            model.PatientHeader.AccountNumber = properties.AccountNumber;
            model.PatientHeader.Clinician = properties.Clinician;
            model.PatientHeader.SecondClinician = properties.SecondClinician;
            model.PatientHeader.Company = properties.Company;
            model.PatientHeader.Department = properties.Department;
            model.PatientHeader.Division = properties.Division;
            model.PatientHeader.DocumentDate = properties.DocumentDate;
            model.PatientHeader.Location = properties.Location;
            model.PatientHeader.ThirdProvider = properties.ThirdProvider;
            model.PatientHeader.SupervisingPhysician = properties.SupervisingPhysician;
            model.PatientHeader.Physician = properties.Physician;

            if (visit?.TreatmentCycle?.ReferringPhysicianId != null)
                model.PatientHeader.ReferringPhysician = await _visitService.GetPhysician(visit.TreatmentCycle.ReferringPhysicianId);

            if (visit?.TreatmentCycle?.ReasonForTreatment != null)
                model.PatientHeader.ReasonForTreatment = visit.TreatmentCycle.ReasonForTreatment;
        }

        public string GetBaseDocumentHeader(string title)
        {
            var header = $"<title>{title}</title><style>";
       
            var s = GetFileContents("/lib/bootstrap/dist/css/bootstrap.min.css");
            var a = GetFileContents("/css/site.css");
       
   
            header += s;
            header += a;

            header += "</style>";

            return header;
        }

        public string GetViewPath(string docType, bool isSimpleHtml)
        {
            if (isSimpleHtml)
            {
                var simplepath = $"~/Views/Document/Simple/{docType}.cshtml";
                if (File.Exists($"{_host.ContentRootPath}{simplepath}"))
                {
                    return $"{simplepath}";
                }
            }

            var viewpath = "/Views/Document/";
            var fileExists = false;

            if (!string.IsNullOrWhiteSpace(_config.ViewPath) && _config.ViewPath != viewpath)
            {
                var path = $"{_config.ViewPath}/{docType}.cshtml";

                LogInfo($"Full Path is: '{_host.ContentRootPath}{ path}'");

                if (File.Exists($"{_host.ContentRootPath}{path}"))
                {
                    fileExists = true;
                    LogInfo($"Path is: {path} for doctype: {docType}; config path:{_config.ViewPath}; exists:{fileExists}; rootpath {_host.ContentRootPath} ");

                    return $"~{path}";

                }
            }


            LogInfo($"Path is: {viewpath}{docType}.cshtml for doctype: {docType}; config path:{_config.ViewPath}; exists:{fileExists}; rootpath {_host.ContentRootPath} ");

            return $"~{viewpath}{docType}.cshtml";
        }


        private string GetFileContents(string path)
        {
            return File.ReadAllText($"{_host.WebRootPath}{path}");
        }

        private async Task SetCurrentFacilityProperties(VisitModel visit, BaseDocumentModel doc, ICollection<FacilitySettingsItem> settings)
        {
            var currentSettings = getdictionary(settings);

            if (currentSettings.ContainsKey(FacilitySettingsKeys.AccountNumber))
            {
                if (currentSettings.ContainsKey(FacilitySettingsKeys.AutoUpdateAccountNumber) && visit != null)
                {
                    doc.Properties.AccountNumber = visit.AccountNumber;
                    doc.HeaderModel.PatientHeader.AccountNumber = visit.AccountNumber;
                }
            }
            else doc.HeaderModel.PatientHeader.ShowAccountNumber = false;

            if (doc.Properties.Clinician != null)
                doc.HeaderModel.PatientHeader.Clinician.ShowNameWithCredentials = true;

            if (doc.Properties.SecondClinician != null)
                doc.HeaderModel.PatientHeader.SecondClinician.ShowNameWithCredentials = true;

            if (doc.Properties.ThirdProvider != null)
                doc.HeaderModel.PatientHeader.ThirdProvider.NameLabel = doc.Properties.GetSetting(FacilitySettingsKeys.ThirdProviderDescription, "Third Provider");

            if (currentSettings.ContainsKey(FacilitySettingsKeys.ComponentOfCare) && visit != null)
                doc.HeaderModel.PatientHeader.ComponentOfCare = visit.ComponentOfCare;
        }

        // setting labels based on config
        private void SetPropertiesFromConfig(BaseDocumentModel doc)
        {
            if (doc.Properties.Clinician != null)
                doc.HeaderModel.PatientHeader.Clinician.NameLabel = doc.Properties.GetSetting(FacilitySettingsKeys.ClinicianDescription, _config.ClinicianLabel);
            if (doc.Properties.SecondClinician != null)
                doc.HeaderModel.PatientHeader.SecondClinician.NameLabel = doc.Properties.GetSetting(FacilitySettingsKeys.SecondClinicianDescription, _config.SecondClinicianLabel);

            if (doc.HeaderModel.PatientHeader.ComponentOfCare != null)
                doc.HeaderModel.PatientHeader.ComponentOfCareLabel = doc.Properties.GetSetting(FacilitySettingsKeys.ComponentOfCareLabel, _config.ComponentOfCareLabel);
        }

        private async Task<DocumentFacilityOptionModel> GetDocumentFacilityOptions(string documentType, int facilityId)
        {
            var options = new List<DocumentFacilityOptionModel>();
            var masterOption = await _masterDocRepo.GetMasterDocumentOptions(documentType);
            var docOption = await _docFacilityOptionRepo.GetDocumentFacilityOptions(facilityId, documentType);

            var option = new DocumentFacilityOptionModel()
            {
                Signable = masterOption.Signable,
                AllowInheritInfo = masterOption.AllowInheritInfo,
                CustomQuestionsAdminURL = masterOption.CustomQuestionsAdminURL,
                AllowCustomQuestions = masterOption.AllowCustomQuestions,
                DocumentLabel = docOption?.DocumentLabel,
                PrintPatientSignatureLine = docOption?.ShowPatientSignatureLine,
                RemotePhysicianEditable = docOption?.RemotePhysicianEditable,
                InheritInformation = docOption?.InheritInformation,
                AllowedAddendums = docOption?.AllowedAddendums
            };
            option.DocumentName = string.IsNullOrEmpty(docOption?.DocumentName) ? masterOption.DocumentName : docOption.DocumentName;

            return option;
        }

        private string GetDocumentTitle(DocumentFacilityOptionModel docOption)
        {
            return $"{docOption.DocumentName} Details"; 
        }

        private async Task<Dictionary<string, string>> PopulateSettings(int facilityInstanceId)
        {
            var _settings = new Dictionary<string, string>();

            var facSettings = await _facilitySettingsInstanceRepository.GetSettings(facilityInstanceId);

            if (facSettings?.Settings == null)
                return _settings;
            _settings = getdictionary<FacilitySettingsItem>(facSettings.Settings);

            return _settings;
        }

        private Dictionary<string, string> getdictionary<T>(ICollection<T> col)
        {
            var dict = new Dictionary<string, string>();
            foreach (var setting in col)
            {
                var item = setting as IDictionaryItem;
                if (!dict.ContainsKey(item.Name))
                    dict.Add(item.Name, item.Value);
                else
                {
                    LogError(message: $"Duplicate facility setting found: {item.Name}");
                }
            }
            return dict;
        }

        private async Task<List<ElectronicSignatureModel>> GetElectronicSignatures(int documentId, int? twentyFourHourTime)
        {
            var signatures = new List<ElectronicSignatureModel>();
            var twentyFourHourTimeEnabled = twentyFourHourTime.HasValue && twentyFourHourTime.Value == 1;
            var signaturesForDocument = await _electronicSignatureRepository.GetSignatures(documentId);

            foreach (var sig in signaturesForDocument)
            {
                signatures.Add(new ElectronicSignatureModel()
                {
                    DocumentID = sig.DocumentID,
                    UserNameSignedFirstName = sig.UserNameSignedFirstName,
                    UserNameSignedLastName = sig.UserNameSignedLastName,
                    UserNameSignedCredentials = sig.UserNameSignedCredentials,
                    DateSigned = sig.DateSigned,
                    LicenseNumber = sig.LicenseNumber,
                    NPI = sig.NPI,
                    DateSignedWithTimeZone = _formattingService.GetFormattedDateString(sig.DateSigned, twentyFourHourTimeEnabled, sig.TimeZone)
                });
            }
            return signatures;
        }

        private async Task<List<DocumentTrailWithSignaturesModel>> GetDocumentTrailWithSignatures(Dictionary<string, string> facilitySettings, int documentId, int? twentyFourHourTime)
        {
            var modificationList = new List<DocumentTrailWithSignaturesModel>();
            if (!facilitySettings.ContainsKey(FacilitySettingsKeys.ShowSignaturesForAllVersions))
            {
                return modificationList;
            }
            var previousDocuments = await _documentLibraryService.GetAllPreviousDocuments(documentId);
            if (previousDocuments != null && previousDocuments.Any())
            {
                foreach (var document in previousDocuments)
                {
                    var signaturesForDocument = await GetElectronicSignatures(document.DocumentID, twentyFourHourTime);
                    if (signaturesForDocument != null && signaturesForDocument.Any())
                    {
                        var modfication = new DocumentTrailWithSignaturesModel();
                        modfication.SubmittedDate = document.DateAdded.Value;
                        modfication.Signatures = signaturesForDocument;
                        modificationList.Add(modfication);
                    }
                }
            }
            return modificationList;
        }

        private async Task<List<AddendumModel>> GetAddendums(int documentId)
        {
            var result = await _addendumRepository.GetAddendums(documentId);
            return Mapper.Map<List<AddendumModel>>(result);
        }

        private string GetEnteredBy(BaseDocumentModel model, Facility facility)
        {
            DateTime localTime = GetLocalTime(model, facility);
            var twentyFourHourTimeEnabled = facility.TwentyFourHourTime.HasValue && facility.TwentyFourHourTime.Value == 1;

            return $"{model.Properties.User?.FormalNameWithCredentials} on {_formattingService.GetFormattedDateString(localTime, twentyFourHourTimeEnabled, model.Properties.TimeZoneId)}";
        }

        private static DateTime GetLocalTime(BaseDocumentModel model, Facility facility)
        {
            var localTime = model.Properties.DateAdded;

            if (model.Properties.HoursFromPittsburgh.HasValue || facility.HourDifferenceBetweenPittsburgh.HasValue)
                localTime = localTime.AddHours((double)(model.Properties.HoursFromPittsburgh ?? facility.HourDifferenceBetweenPittsburgh));

            return localTime;
        }
    }
}
