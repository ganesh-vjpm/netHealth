using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class PharmacyModel
    {
        public string PharmacyId { get; set; }
        public string NcpdpId { get; set; }
        public string Name { get; set; }
        public string ContactEmail { get; set; }
        public AddressModel Address { get; set; }
        public PhoneNumberModel Phone { get; set; }
        public PhoneNumberModel Fax { get; set; }
    }
}
