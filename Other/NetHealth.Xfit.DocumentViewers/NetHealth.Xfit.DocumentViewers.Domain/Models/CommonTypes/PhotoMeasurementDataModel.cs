namespace NetHealth.Xfit.DocumentViewers.Domain
{
   public class PhotoMeasurementDataModel
    {        
        public string ReferenceNumber { get; set; }
        
        public string RulerNumber { get; set; }
        
        public float WoundDepth { get; set; }
        
        public float WoundLength { get; set; }
        
        public float WoundWidth { get; set; }
        
        public bool MeasurementPhoto { get; set; }
        
        public bool CalibrationOnlyPhoto { get; set; }
        
        public int ProcessingStatus { get; set; }

        
        public float MeasurementFactor1 { get; set; }
        
        public float MeasurementFactor2 { get; set; }
        
        public float SkewFactor1 { get; set; }
        
        public float SkewFactor2 { get; set; }
        
        public int OriginalImageHeight { get; set; }
        
        public int OriginalImageWidth { get; set; }

        #region Anchor positions

        
        public int AnchorBottomX { get; set; }
        
        public int AnchorBottomY { get; set; }
        
        public int AnchorLeftX { get; set; }
        
        public int AnchorLeftY { get; set; }
        
        public int AnchorRightX { get; set; }
        
        public int AnchorRightY { get; set; }
        
        public int AnchorTopX { get; set; }
        
        public int AnchorTopY { get; set; }
        
        public int DepthDotX { get; set; }
        
        public int DepthDotY { get; set; }
        
        public int DepthIndicatorValue { get; set; }
        #endregion
    }
}
