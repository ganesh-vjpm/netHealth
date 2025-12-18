using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Routing;
using NetHealth.Xfit.DocumentViewers.Domain;
using NetHealth.Xfit.DocumentViewers.Domain.Interfaces.Contracts;
using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace NetHealth.Xfit.DocumentViewers.Controllers
{
    public class DocumentController : BaseController
    {
        private readonly IDocumentService _docService;
        private IRazorViewEngine engine;
        private readonly IDocumentationFacilityViewService _documentationFacilityViewService;
        private readonly IDocumentationViewService _documentViewService;
        private readonly IAuditLoggingService _auditLoggingService;

        public DocumentController(
            IRazorViewEngine razorViewEngine,
            ILogService logger,
            IMapper map,
            IDocumentService documentUtility,
            IDocumentationFacilityViewService documentationFacilityViewService,
            IDocumentationViewService docViewService,
            IAuditLoggingService auditLoggingService) : base(logger, map)
        {
            _docService = documentUtility;
            engine = razorViewEngine;
            _documentationFacilityViewService = documentationFacilityViewService;
            _documentViewService = docViewService;
            _auditLoggingService = auditLoggingService;
        }

        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        [Route("Document/ViewDocument")]
        public async Task<IActionResult> ViewDocument(int docId, int facilityId, string documentType = null, bool showAddendums = false, bool fullLayout = true, bool IsClinicalReport=false, bool isSimpleHtml=false, int userId = -777, bool isPdf=true)
        {
            try
            {
                var doc = await _docService.GetDocument(documentType, docId, facilityId, showAddendums, IsClinicalReport);

                if (doc == null)
                    return RedirectToAction("Index", "Error");

				doc.IsPdf = isPdf;
				//Audit logging for document access
				await _auditLoggingService.Log(
                    LoggingType.PatientAccessed,
                    doc.DocumentName,
                    userId,
                    facilityId,
                    doc?.Properties?.Patient?.ID,
                    doc?.Properties?.VisitID,
                    doc?.Properties?.DocumentID,
                    doc?.Properties?.DocumentDateTime
                );

                doc.PartialLayout = !fullLayout;
                var viewPath = doc.DocumentType.Contains("CustomForm")
                    ? _docService.GetViewPath("CustomFormDocument", isSimpleHtml)
                    : _docService.GetViewPath(doc.DocumentType, isSimpleHtml);

                if (fullLayout)
                    return View(viewPath, doc);

                var header = _docService.GetBaseDocumentHeader(doc.HeaderModel.Title);
                var body = View(viewPath, doc);
                var s = await RenderRazorViewToString(body);
                return new JsonResult(new { Header = header, Body = s });
            }
            catch (Exception ex)
            {
                LogError(ex, "Error occurred while viewing document", nameof(ViewDocument));
                return RedirectToAction("Index", "Error");
            }
        }

        [HttpGet]
        [Route("Document/GetDocumentFacilityView")]
        public async Task<IActionResult> GetDocumentFacilityView(int documentFacilityViewId, int visitId, int facilityId, bool showAddendums = false, bool isSimpleHtml = false, int userId = -777)
        {
            try
            {
                var model = new DocumentationViewModel();

                var view = await _documentationFacilityViewService.GetDocumentationFacilityView(documentFacilityViewId);
                var sbViews = new StringBuilder("");

                if (view.IsClinicalReport.HasValue && view.IsClinicalReport.Value)
                {
                    model = await _documentViewService.GetClinicalReport(view, visitId, facilityId, showAddendums);
                    model.IsSimpleHtml = isSimpleHtml;
                    return View("~/Views/Document/DocumentationView/ClinicalReportLayout.cshtml", model);
                }

                model = await _documentViewService.GetDocumentationView(view, visitId, facilityId, showAddendums);
                model.IsSimpleHtml = isSimpleHtml;

                //audit log
                if (model.Documents.Any())
                {
                    var singleDoc = model.Documents.FirstOrDefault();

                    await _auditLoggingService.Log(
                        LoggingType.DocumentationViewAccessed,
                        view.Name,
                        userId,
                        facilityId,
                        singleDoc.Properties?.Patient?.ID,
                        visitId,
                        null,
                        singleDoc.Properties?.DocumentDateTime
                    );
                }

                return View("~/Views/Document/DocumentationView/index.cshtml", sbViews.ToString());
            }
            catch (Exception ex)
            {
                LogError(ex, "Error occurred while getting document facility view", nameof(GetDocumentFacilityView));
                return RedirectToAction("Index", "Error");
            }
        }

        private async Task<string> RenderRazorViewToString(ViewResult result)
        {
            var r = engine.GetView(result.ViewName, result.ViewName, true);

            using (var sw = new StringWriter())
            {
                var viewContext = new ViewContext(ControllerContext, r.View,
                                             result.ViewData, TempData, sw, new HtmlHelperOptions());
                await r.View.RenderAsync(viewContext);
                return sw.GetStringBuilder().ToString();
            }
        }

    }
}
