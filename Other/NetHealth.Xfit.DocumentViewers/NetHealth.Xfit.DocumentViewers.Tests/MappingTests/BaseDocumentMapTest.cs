using AutoMapper;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using NetHealth.Xfit.DocumentViewers.Domain;
using NetHealth.DocumentEntities;
using System;

namespace NetHealth.Xfit.DocumentViewers.Tests
{
    [TestClass]
    public class BaseDocumentMapTest
    {
        IMapper Mapper { get; set; }
 
        [TestInitialize]
        public void setup()
        {
            Mapper = AutoMapperSetup.GetMapper();
            var logger = new Mock<ILogService>().Object;

        }

        [TestMethod]
        public void basedocument_should_map()
        { 
            var doc = new BaseDocument() {
                    Properties = new DocumentProperties() { DocumentID=1 }
            
            };
            try
            {
                var result = Mapper.Map<BaseDocumentModel>(doc);

                Assert.IsNotNull(result);
                Assert.AreEqual(1, result.Properties.DocumentID);
            }
            catch (Exception x)
            {
                Assert.Fail(x.Message);
            }
        }


      

    }
}
