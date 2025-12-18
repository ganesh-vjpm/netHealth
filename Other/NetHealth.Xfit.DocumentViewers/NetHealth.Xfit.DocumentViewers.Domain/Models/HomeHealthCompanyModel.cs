using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NetHealth.Xfit.DocumentViewers.Domain.Models
{
    public class HomeHealthCompanyModel
    {
        public int HomeHealthCompanyID { get; set; }
        public string Name { get; set; }
        public AddressModel Address { get; set; }
        public PhoneNumberModel Phone { get; set; }
        public PhoneNumberModel Fax { get; set; }
    }
}
