using Microsoft.VisualStudio.TestTools.UnitTesting;
using NetHealth.DocumentEntities;
using NetHealth.Xfit.DocumentViewers.Domain;
using NetHealth.Xfit.DocumentViewers.Infrastructure;
using System.Linq;

namespace NetHealth.Xfit.DocumentViewers.Tests.Services
{
    [TestClass]
    public class TherapyReportsTests
    {
        private ITherapyReportService therapyService;
        [TestInitialize]
        public void setup()
        {
            therapyService = new TherapyReportService();
        }
        [TestMethod]
        public void GetTherapyDocumentTypes_should_return_evaluation_slp_docs()
        {
            var result = therapyService.GetTherapyDocumentTypes("slp", true, "TherapyReportEvaluation.ascx");

            Assert.IsTrue(result.Any());
            Assert.AreEqual(nameof(PlanDocument), result[0]);
            Assert.IsTrue(result.Contains(nameof(ClinicalSwallowEvalDocument)));
            Assert.IsTrue(result.Contains(nameof(InstrumentSwallowEvalDocument)));
        }

        [TestMethod]
        public void GetTherapyDocumentTypes_should_return_evaluation_ot_docs()
        {
            var result = therapyService.GetTherapyDocumentTypes("ot", false, "TherapyReportEvaluation.ascx");

            Assert.IsTrue(result.Any());
            Assert.AreNotEqual(nameof(PlanDocument), result[0]);
            Assert.IsTrue(result.Contains(nameof( OTNeuroEvaluationDocument)));
            Assert.IsTrue(result.Contains(nameof(OTOrthoEvaluationDocument)));
        }

        [TestMethod]
        public void GetTherapyDocumentTypes_should_return_plan_pt_docs()
        {
            var result = therapyService.GetTherapyDocumentTypes("ot", false, "TherapyReportPlanOfCare.ascx");

            Assert.IsTrue(result.Any());
            Assert.AreEqual(nameof(AssessmentDocument), result[0]);
            Assert.AreEqual(nameof(BarriersToGoalsDocument), result[1]);
            Assert.AreEqual(nameof(PlanDocument), result[2]);
          
        }
    }
}
