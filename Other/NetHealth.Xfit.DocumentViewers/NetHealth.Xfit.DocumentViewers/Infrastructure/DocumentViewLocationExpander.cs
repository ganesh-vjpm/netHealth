using Microsoft.AspNetCore.Mvc.Razor;
using System.Collections.Generic;
using System.Linq;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure
{
    public class DocumentViewLocationExpander : IViewLocationExpander
    {
        public void PopulateValues(ViewLocationExpanderContext context)
        {
            // We don't need to populate any values for this expander
        }

        public IEnumerable<string> ExpandViewLocations(ViewLocationExpanderContext context, IEnumerable<string> viewLocations)
        {
            var originalLocations = viewLocations.ToList();
            
            // Add the Document\Shared directory to the search locations for partial views
            var additionalLocations = new List<string>
            {
                "/Views/Document/Shared/{0}.cshtml"
            };
            
            // Return the additional locations first, then the original locations
            return additionalLocations.Concat(originalLocations);
        }
    }
}