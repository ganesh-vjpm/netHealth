using System;
using System.ComponentModel.DataAnnotations;



namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class CircumferentialMeasurementDocumentModel : BaseDocumentModel
    {
        #region Properties
        [Display(Name = "Circumferential Measurement ID")]
        public int? CircumferentialMeasurementID { get; set; }

        [Display(Name = "Circumferential Measurement Date")]
        public DateTime? CircumferentialMeasurementDate { get; set; }

        [Display(Name = "(L) Metatarsal Heads (Before)")]
        public float? PreMetatarsalHeads { get; set; }

        [Display(Name = "(L) Metatarsal Heads (After)")]
        public float? PostMetatarsalHeads { get; set; }

        [Display(Name = "(L) Arch (Before)")]
        public float? PreArch { get; set; }

        [Display(Name = "(L) Arch (After)")]
        public float? PostArch { get; set; }

        [Display(Name = "(L) Ankle (Before)")]
        public float? PreAnkle { get; set; }

        [Display(Name = "(L) Ankle (After)")]
        public float? PostAnkle { get; set; }

        [Display(Name = "(L) 10 cm above Medial Malleolus (Before)")]
        public float? Pre10MedialMalleolus { get; set; }

        [Display(Name = "(L) 10 cm above Medial Malleolus (After)")]
        public float? Post10MedialMalleolus { get; set; }

        [Display(Name = "(L) 20 cm above Medial Malleolus (Before)")]
        public float? Pre20MedialMalleolus { get; set; }

        [Display(Name = "(L) 20 cm above Medial Malleolus (After)")]
        public float? Post20MedialMalleolus { get; set; }

        [Display(Name = "(L) Knee, 30 cm above Medial Malleolus (Before)")]
        public float? PreKnee { get; set; }

        [Display(Name = "(L) Knee, 30 cm above Medial Malleolus (After)")]
        public float? PostKnee { get; set; }

        [Display(Name = "(L) Thigh (Before)")]
        public float? PreThigh { get; set; }

        [Display(Name = "(L) Thigh (After)")]
        public float? PostThigh { get; set; }

        [Display(Name = "(L) Groin (Before)")]
        public float? PreGroin { get; set; }

        [Display(Name = "(L) Groin (After)")]
        public float? PostGroin { get; set; }

        [Display(Name = "(L) Metacarpal Heads (Before)")]
        public float? PreMetacarpalHeads { get; set; }

        [Display(Name = "(L) Metacarpal Heads (After)")]
        public float? PostMetacarpalHeads { get; set; }

        [Display(Name = "(L) Palm (Before)")]
        public float? PrePalm { get; set; }

        [Display(Name = "(L) Palm (After)")]
        public float? PostPalm { get; set; }

        [Display(Name = "(L) Wrist (Before)")]
        public float? PreWrist { get; set; }

        [Display(Name = "(L) Wrist (After)")]
        public float? PostWrist { get; set; }

        [Display(Name = "(L) 10 cm above Ulnar Styloid (Before)")]
        public float? Pre10Ulnar { get; set; }

        [Display(Name = "(L) 10 cm above Ulnar Styloid (After)")]
        public float? Post10Ulnar { get; set; }

        [Display(Name = "(L) 20 cm above Ulnar Styloid (Before)")]
        public float? Pre20Ulnar { get; set; }

        [Display(Name = "(L) 20 cm above Ulnar Styloid (After)")]
        public float? Post20Ulnar { get; set; }

        [Display(Name = "(L) Elbow (Before)")]
        public float? PreElbow { get; set; }

        [Display(Name = "(L) Elbow (After)")]
        public float? PostElbow { get; set; }

        [Display(Name = "(R) Metatarsal Heads (Before)")]
        public float? PreRightMetatarsalHeads { get; set; }

        [Display(Name = "(R) Metatarsal Heads (After)")]
        public float? PostRightMetatarsalHeads { get; set; }

        [Display(Name = "(R) Arch (Before)")]
        public float? PreRightArch { get; set; }

        [Display(Name = "(R) Arch (After)")]
        public float? PostRightArch { get; set; }

        [Display(Name = "(R) Ankle (Before)")]
        public float? PreRightAnkle { get; set; }

        [Display(Name = "(R) Ankle (After)")]
        public float? PostRightAnkle { get; set; }

        [Display(Name = "(R) 10 cm above Medial Malleolus (Before)")]
        public float? PreRight10MedialMalleolus { get; set; }

        [Display(Name = "(R) 10 cm above Medial Malleolus (After)")]
        public float? PostRight10MedialMalleolus { get; set; }

        [Display(Name = "(R) 20 cm above Medial Malleolus (Before)")]
        public float? PreRight20MedialMalleolus { get; set; }

        [Display(Name = "(R) 20 cm above Medial Malleolus (After)")]
        public float? PostRight20MedialMalleolus { get; set; }

        [Display(Name = "(R) Metacarpal Heads (Before)")]
        public float? PreRightMetacarpalHeads { get; set; }

        [Display(Name = "(R) Metacarpal Heads (After)")]
        public float? PostRightMetacarpalHeads { get; set; }

        [Display(Name = "(R) Palm (Before)")]
        public float? PreRightPalm { get; set; }

        [Display(Name = "(R) Palm (After)")]
        public float? PostRightPalm { get; set; }

        [Display(Name = "(R) Wrist (Before)")]
        public float? PreRightWrist { get; set; }

        [Display(Name = "(R) Wrist (After)")]
        public float? PostRightWrist { get; set; }

        [Display(Name = "(R) 10 cm above Ulnar Styloid (Before)")]
        public float? PreRight10Ulnar { get; set; }

        [Display(Name = "(R) 10 cm above Ulnar Styloid (After)")]
        public float? PostRight10Ulnar { get; set; }

        [Display(Name = "(R) 20 cm above Ulnar Styloid (Before)")]
        public float? PreRight20Ulnar { get; set; }

        [Display(Name = "(R) 20 cm above Ulnar Styloid (After)")]
        public float? PostRight20Ulnar { get; set; }

        [Display(Name = "(R) Elbow (Before)")]
        public float? PreRightElbow { get; set; }

        [Display(Name = "(R) Elbow (After)")]
        public float? PostRightElbow { get; set; }

        [Display(Name = "(R) Knee, 30 cm above Medial Malleolus (Before)")]
        public float? PreRightKnee { get; set; }

        [Display(Name = "(R) Knee, 30 cm above Medial Malleolus (After)")]
        public float? PostRightKnee { get; set; }

        [Display(Name = "(R) Thigh (Before)")]
        public float? PreRightThigh { get; set; }

        [Display(Name = "(R) Thigh (After)")]
        public float? PostRightThigh { get; set; }

        [Display(Name = "(R) Groin (Before)")]
        public float? PreRightGroin { get; set; }

        [Display(Name = "(R) Groin (After)")]
        public float? PostRightGroin { get; set; }

        // Check if Lower Extremity section has any values
        public bool HasLowerExtremityMeasurements
        {
            get
            {
                return PreMetatarsalHeads.HasValue || PostMetatarsalHeads.HasValue ||
                       PreArch.HasValue || PostArch.HasValue ||
                       PreAnkle.HasValue || PostAnkle.HasValue ||
                       Pre10MedialMalleolus.HasValue || Post10MedialMalleolus.HasValue ||
                       Pre20MedialMalleolus.HasValue || Post20MedialMalleolus.HasValue ||
                       PreKnee.HasValue || PostKnee.HasValue ||
                       PreThigh.HasValue || PostThigh.HasValue ||
                       PreGroin.HasValue || PostGroin.HasValue ||
                       PreRightMetatarsalHeads.HasValue || PostRightMetatarsalHeads.HasValue ||
                       PreRightArch.HasValue || PostRightArch.HasValue ||
                       PreRightAnkle.HasValue || PostRightAnkle.HasValue ||
                       PreRight10MedialMalleolus.HasValue || PostRight10MedialMalleolus.HasValue ||
                       PreRight20MedialMalleolus.HasValue || PostRight20MedialMalleolus.HasValue ||
                       PreRightKnee.HasValue || PostRightKnee.HasValue ||
                       PreRightThigh.HasValue || PostRightThigh.HasValue ||
                       PreRightGroin.HasValue || PostRightGroin.HasValue;
            }
        }

        // Check if Upper Extremity section has any values
        public bool HasUpperExtremityMeasurements
        {
            get
            {
                return PreMetacarpalHeads.HasValue || PostMetacarpalHeads.HasValue ||
                       PrePalm.HasValue || PostPalm.HasValue ||
                       PreWrist.HasValue || PostWrist.HasValue ||
                       Pre10Ulnar.HasValue || Post10Ulnar.HasValue ||
                       Pre20Ulnar.HasValue || Post20Ulnar.HasValue ||
                       PreElbow.HasValue || PostElbow.HasValue ||
                       PreRightMetacarpalHeads.HasValue || PostRightMetacarpalHeads.HasValue ||
                       PreRightPalm.HasValue || PostRightPalm.HasValue ||
                       PreRightWrist.HasValue || PostRightWrist.HasValue ||
                       PreRight10Ulnar.HasValue || PostRight10Ulnar.HasValue ||
                       PreRight20Ulnar.HasValue || PostRight20Ulnar.HasValue ||
                       PreRightElbow.HasValue || PostRightElbow.HasValue;
            }
        }

        #endregion

        #region Constructor

        public CircumferentialMeasurementDocumentModel()
        {
            //Nothing to set up
        }

        #endregion

     
    }
}