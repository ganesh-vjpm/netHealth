using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using NetHealth.Xfit.DocumentViewers.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace NetHealth.Xfit.DocumentViewers.Tests.ModelTests
{
    [TestClass]
    public class PatientModelTests
    {
        [TestInitialize]
        public void Initialize()
        {
            
        }

        [TestMethod]
        public void Calculate_Age_With_Null_Date()
        {
            var model = new PatientModel();
            model.PatientDOB = String.Empty;
            var result = model.AgeAtDate(DateTime.Now);
            Assert.IsNull(result);
        }

        [TestMethod]
        public void Calculate_Age_With_20_Year_Old_Date()
        {
            var model = new PatientModel();
            model.PatientDOB = "2002-08-13";
            var result = model.AgeAtDate(DateTime.Parse("2023-01-01"));
            Assert.AreEqual(20, result);
        }

        [TestMethod]
        public void Calculate_Age_With_Invalid_DOB()
        {
            var model = new PatientModel();
            model.PatientDOB = "Not born yet";
            var result = model.AgeAtDate(DateTime.Now);
            Assert.IsNull(result);
        }
    }
}
