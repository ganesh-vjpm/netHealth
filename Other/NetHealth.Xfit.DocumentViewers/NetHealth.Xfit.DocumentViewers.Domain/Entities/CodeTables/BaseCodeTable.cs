using System.ComponentModel.DataAnnotations;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class BaseCodeTable
    {   [Key]
        public int IdNumber { get; private set; }
        public int? Code { get; set; }
        public string CodeValue { get; set; }
        public int? CustomSortOrder { get; set; }
    }
}
