using System.Threading.Tasks;
namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public interface IBarcodeGeneratorService
    {
        public string Pdf417 { get; }
        Task<string> GetBarcode(BarCodeModel model);
    }
}
