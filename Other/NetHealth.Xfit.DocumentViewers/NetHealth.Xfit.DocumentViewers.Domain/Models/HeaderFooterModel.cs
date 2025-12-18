
namespace NetHealth.Xfit.DocumentViewers.Domain
{
    public class HeaderFooterModel
    {
        public LayoutModel LeftColumn { get; set; }
        public LayoutModel RightColumn { get; set; }
        public LayoutModel CenterColumn { get; set; }

        public bool ShowRow =>
            (LeftColumn != null && !LeftColumn.IsBlank) ||
            (RightColumn != null && !RightColumn.IsBlank) ||
            (CenterColumn != null && !CenterColumn.IsBlank);

    }
}
