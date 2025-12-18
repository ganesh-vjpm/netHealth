using NetHealth.WoundExpert.Collections;

namespace NetHealth.Xfit.DocumentViewers.Domain
{

    public class DepartmentModel : FacilitySpecificObject
    {
        public int? ID { get; set; }
        public string Name { get; set; }
    }

    public class JobClassModel : FacilitySpecificObject
    {
        public int? ID { get; set; }
        public string Name { get; set; }
    }

    public class DivisionModel : FacilitySpecificObject
    {
        public int? ID { get; set; }
        public string Name { get; set; }
    }

    public class LocationModel : FacilitySpecificObject
    {
        public int? ID { get; set; }
        public string Name { get; set; }
    }

}
