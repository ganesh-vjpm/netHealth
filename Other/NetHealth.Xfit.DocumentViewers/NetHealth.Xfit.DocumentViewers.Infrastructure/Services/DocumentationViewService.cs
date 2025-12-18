using AutoMapper;
using NetHealth.DocumentEntities;
using NetHealth.Xfit.DocumentViewers.Domain;
using NetHealth.Xfit.DocumentViewers.Domain.Interfaces;
using System.Linq;
using System.Threading.Tasks;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure
{
    public class DocumentationViewService: ServiceBase, IDocumentationViewService
    {
        private readonly IDocumentService _docService;
        private readonly IDocumentLibraryService _documentLibraryService;
        private readonly ITherapyReportService _therapyReportService;
        private readonly IVisitService _visitService;
        private readonly IComponentOfCareInfoRepository _cocRepo;
    

        public DocumentationViewService(ILogService log, IMapper map, IDocumentService documentUtility, IDocumentLibraryService documentLibraryService, ITherapyReportService therapyService, IVisitService visitSvc, IComponentOfCareInfoRepository ccRepo) :base(map,log)
        {
            _docService = documentUtility;
            _documentLibraryService = documentLibraryService;
            _therapyReportService = therapyService;
            _visitService = visitSvc;
            _cocRepo = ccRepo;

        }

        public async Task<DocumentationViewModel> GetClinicalReport(DocumentationFacilityView view, int visitId, int facilityId, bool showAddendums)
        {
            var model = new DocumentationViewModel();
            var visit = await _visitService.GetVisit(visitId);
         
          
            var isInpatientVisit = false;
            if (visit.ComponentOfCareId.HasValue)
            {
                var coc = await _cocRepo.GetComponentOfCare(visit.ComponentOfCareId.Value, facilityId);
                isInpatientVisit = coc != null && coc.IsInpatientLocation.HasValue ? coc.IsInpatientLocation.Value : false;

            }          

            model.HeaderInfo.Title = _therapyReportService.getClinicalReportTitle(view.ReportType, visit.TreatmentCycle?.Discipline, visit.VisitType);

            var control = view.DocumentationFacilityViewControls.FirstOrDefault();
            var docTypess = _therapyReportService.GetTherapyDocumentTypes(visit.TreatmentCycle?.Discipline, isInpatientVisit, control.DocumentationViewControl.ViewControl);


            foreach (var doctype in docTypess)
            {
                var documentLibraryData = await _documentLibraryService.GetDocument(visitId, doctype);
                if (documentLibraryData == null) continue;

                var doc = await _docService.GetDocument(doctype, documentLibraryData.DocumentID, facilityId, showAddendums, view.IsClinicalReport ?? false);
                if (doc != null)
                {
                    model.Documents.Add(doc);
                }
            }

            //Todo: Map patient corrctly - old code calls spPatientDetailsGet
            if (model.Documents.Any())
            {
                model.HeaderInfo.PatientHeader.Patient = model.Documents[0].Properties.Patient;
                model.HeaderInfo.PatientHeader.AccountNumber = model.Documents[0].Properties.AccountNumber;
                model.HeaderInfo.PatientHeader.Clinician = model.Documents[0].Properties.Clinician;
                model.HeaderInfo.PatientHeader.SecondClinician = model.Documents[0].Properties.SecondClinician;
                model.HeaderInfo.PatientHeader.Company = model.Documents[0].Properties.Company;
                model.HeaderInfo.PatientHeader.ComponentOfCare = model.Documents[0].Properties.ComponentOfCare;
                model.HeaderInfo.PatientHeader.Department = model.Documents[0].Properties.Department;
                model.HeaderInfo.PatientHeader.Division = model.Documents[0].Properties.Division;
                model.HeaderInfo.PatientHeader.DocumentDate = model.Documents[0].Properties.DocumentDate;
                model.HeaderInfo.PatientHeader.Location = model.Documents[0].Properties.Location;
            }
            return model;

        }

        public async Task<DocumentationViewModel> GetDocumentationView(DocumentationFacilityView view, int visitId, int facilityId, bool showAddendums)
        {
            var model = new DocumentationViewModel();
            foreach (var control in view.DocumentationFacilityViewControls)
            {
                if (!string.IsNullOrEmpty(control.DocumentationViewControl.DocumentType))
                {
                    var documentLibraryData = await _documentLibraryService.GetDocument(visitId, control.DocumentationViewControl.DocumentType);
                    var doc = await _docService.GetDocument(control.DocumentationViewControl.DocumentType, documentLibraryData.DocumentID, facilityId, showAddendums, view.IsClinicalReport ?? false);
                    if (doc == null)
                    {
                        continue;
                    }
                    //    return RedirectToAction("Index", "Error");
                    doc.PartialLayout = true;
                    // var viewPath = _docService.GetViewPath(doc.DocumentType);
                    model.Documents.Add(doc);

                   // sbViews.Append(await RenderRazorViewToString(View(viewPath, doc)));
                }
                // GetDocumentID for DocType and Visit
                // get DocMOdel for that  document
                // set doc.IncludeLayout = false;
                // Get ViewResult like DocumentController.Get<app>Document
                // Add viewresult to list
               
            }
            return model;
        }
    }
}
