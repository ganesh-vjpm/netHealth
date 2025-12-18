using System;
namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class BarCodeModel
    {
        public string Number { get; set; }
        public Int16? Orientation { get; set; }
        public Int16? Height { get; set; }
        public string Type { get; set; }
    }
}
