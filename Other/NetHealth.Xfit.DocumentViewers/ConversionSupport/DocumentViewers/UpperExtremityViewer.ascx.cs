using NetHealth.WoundExpert.DocumentUtilities;
using NetHealth.WoundExpert.ExtensionMethods;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplication.DocumentViewers
{
    public partial class UpperExtremityViewer : System.Web.UI.UserControl
    {
        public void BindFields<T>(T model)
        {
            model.BindFields(this, ExtremityFunctionType.Upper);         
        }       
    }
}