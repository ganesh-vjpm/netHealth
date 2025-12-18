using System.Reflection;
using System.Text;
using System.Linq;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public static class GenerateView
    {
        public static void Main()
        {
            var assembly = Assembly.Load("NetHealth.Xfit.DocumentViewers.Domain");
            var exportTypes = assembly.GetExportedTypes();


            Type baseDocMod = assembly.GetTypes().First(t => t.Name == "BaseDocumentModel");

            string[] excludedDocuments = 
                
                {
                    "BaseDocumentModel",
                    "VitalSignsDocumentModel",
                    "ArrivalInfoDocumentModel" 
                };

            // Add the model name for documents that should not be overwritten/generated

            PropertyInfo[] baseDocModProps = baseDocMod.GetProperties();

            List<string> baseProperties = (from prop in baseDocModProps
                                           select prop.Name).ToList();
            foreach (var type in exportTypes)
            {
                string file = type.ToString();

              
                bool isConnection = false;
               
              
                if (file.EndsWith("DocumentModel"))   
                {
                    string folderViews = "../../../../NetHealth.Xfit.DocumentViewers/Views/Document/";
                    string folderConnections = "../../../../NetHealth.Xfit.DocumentViewers/Views/Document/Connections/";
                    string modelConnections = "../../../../NetHealth.Xfit.DocumentViewers.Domain/Models/Documents/Connections/";

                    if (File.Exists(Path.GetFullPath(modelConnections + type.Name + ".cs")))
                    {
                        isConnection = true;
                    }

                    ReadOnlySpan<char> files = (type.Name).AsSpan(0, type.Name.Length - 5);
                    string fileName = files.ToString();    
                    fileName = string.Concat(fileName, ".cshtml");
                    string fullPath; 
                    if (!isConnection)
                    {
                        fullPath = folderViews + fileName;
                    }
                    else
                    {
                        fullPath = folderConnections + fileName;
                    }

                    List<PropertyInfo> propertyInfo = new List<PropertyInfo>(type.GetProperties());
                    List<PropertyInfo> toRemove = (from prop in propertyInfo
                                                   where baseProperties.Contains(prop.Name)
                                                   select prop).ToList();
                    if (!excludedDocuments.Contains(type.Name))
                    {
                        using (StreamWriter w = File.CreateText(fullPath))
                        {
                            w.Write(ToHTML(propertyInfo.Except(toRemove).ToArray(), type.Name));
                        }
                    }
                }
              

            }
            
        }

        static StringBuilder ToHTML(PropertyInfo[] propertyInfo, string fileName)
        {
            StringBuilder strBuild = new StringBuilder(); 

            strBuild.Append("@using NetHealth.Xfit.DocumentViewers.Domain\n"); 
            strBuild.Append("@model " + fileName +"\n\n");

            strBuild.Append("@{ \n  if (Model.PartialLayout)\r\n    {\r\n        Layout = \"~/Views/Shared/_PartialLayout.cshtml\";\r\n    } \n } \n\n");

            strBuild.Append("<div class=\"row\"> \n  <div class=\"col\"> \n"); 

            foreach (PropertyInfo pInfo in propertyInfo)  
            {
                strBuild.Append("     " + "@Html.DisplayFor(m => m." + pInfo.Name + ")" + "\n");
              
            }
            strBuild.Append("  </div>\n </div> ");
            return strBuild;
        }
      
    }

   
}
