
using System;
using System.Xml;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class StandardizedConnectionDocumentModel:ConnectionsDocumentModel
    {
        #region Properties
   
        public StandardizedConnectionDocumentModel  StandardizedConnectionDocumentObj { get { return this; } }
        #endregion
        public StandardizedConnectionDocumentModel()
        {
       
        }

        public virtual void SetConnectionDocumentProperties(string bodyContent)
        {
            XmlDocument requestDocument = new XmlDocument();
            requestDocument.LoadXml(bodyContent.ToString());
            FetchSupportingDocumentationFromXML(requestDocument);
        }
        public virtual XmlNodeList GetPatientSSN(XmlDocument requestDocument)
        {
            XmlNodeList ssnElement = requestDocument.GetElementsByTagName("Ssn");
            return ssnElement;
        }

        public void FetchSupportingDocumentationFromXML(XmlDocument xmlDocument)
        {
            XmlNodeList nodeList = xmlDocument.GetElementsByTagName("SupportingDocumentations");
            if (nodeList != null)
            {
                XmlDocument xmlSupportingDocument = new XmlDocument();

                //Adding a root element because without it there are multiple root elements which gives an exception of More than one root element
                xmlSupportingDocument.LoadXml("<root>" + nodeList[0].InnerXml.ToString() + "</root>");


                var supportingDocumentListItems = xmlSupportingDocument.GetElementsByTagName("SupportingDocumentation");

                foreach (var item in supportingDocumentListItems)
                {
                    SupportingDocumentationDetailsModel supportingDocumentationDetails = new SupportingDocumentationDetailsModel();
                    XmlDocument xmlDocumentItem = new XmlDocument();

                    //Adding a root element because without it there are multiple root elements which gives an exception of More than one root element
                    xmlDocumentItem.LoadXml("<root>" + ((XmlElement)item).InnerXml.ToString() + "</root>");

                    XmlNodeList elementList = xmlDocumentItem.GetElementsByTagName("DocumentType");
                    if (elementList != null)
                        supportingDocumentationDetails.DocumentType = elementList[0].InnerXml;

                    elementList = xmlDocumentItem.GetElementsByTagName("DocumentName");
                    if (elementList != null)
                        supportingDocumentationDetails.DocumentName = elementList[0].InnerXml;

                    elementList = xmlDocumentItem.GetElementsByTagName("IsSuggestedDocument");
                    if (elementList != null)
                        supportingDocumentationDetails.IsSuggestedDocument = Convert.ToBoolean(elementList[0].InnerXml);

                    elementList = xmlDocumentItem.GetElementsByTagName("DocumentId");
                    if (elementList != null)
                        supportingDocumentationDetails.DocumentId = Convert.ToInt32(elementList[0].InnerXml);

                    elementList = xmlDocumentItem.GetElementsByTagName("DocumentDate");
                    if (elementList != null)
                        supportingDocumentationDetails.DocumentDate = Convert.ToDateTime(elementList[0].InnerXml);

                    elementList = xmlDocumentItem.GetElementsByTagName("Signed");
                    if (elementList != null)
                        supportingDocumentationDetails.Signed = Convert.ToBoolean(elementList[0].InnerXml);

                    elementList = xmlDocumentItem.GetElementsByTagName("Enabled");
                    if (elementList != null)
                        supportingDocumentationDetails.Enabled = Convert.ToBoolean(elementList[0].InnerXml);

                    elementList = xmlDocumentItem.GetElementsByTagName("FacilitySetting");
                    if (elementList != null)
                        supportingDocumentationDetails.FacilitySetting = elementList[0].InnerXml;

                    elementList = xmlDocumentItem.GetElementsByTagName("Selected");
                    if (elementList != null)
                        supportingDocumentationDetails.Selected = Convert.ToBoolean(elementList[0].InnerXml);

             
                }
            }
        }


    }
}
