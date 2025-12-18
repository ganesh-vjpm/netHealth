using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace NetHealth.Xfit.DocumentViewers.Domain.Attributes
{
    public class DisplayIf : DisplayNameAttribute
    {
        public string PropertyName { get; set; }

      //  public override string DisplayName => {base.DisplayName };
    }
}
