using NetHealth.WoundExpert.Collections;
using NetHealth.WoundExpert.ExtensionMethods;
using NetHealth.Xfit.DocumentViewers.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    /// <summary>
    /// Class for stoma assessment appearance items
    /// </summary>
    public class StomaAssessmentAppearanceItemModel
    {
        public int? Code { get; set; }
        public string Value { get; set; }
        public float? Height { get; set; }
        public string HeightDisplay => Formatting.NullableFloatToString(Height);

        public StomaAssessmentAppearanceItemModel()
        {
            Value = string.Empty;
        }

        public StomaAssessmentAppearanceItemModel(int? ItemCode, string ItemValue)
        {
            Code = ItemCode;
            Value = ItemValue;
        }
    }

    /// <summary>
    /// Class for stoma specific items that are stored in lists
    /// </summary>
    public class StomaListItemModel
    {
        public string Description { get; set; }
        public string Code { get; set; }

        public StomaListItemModel()
        {
            Description = string.Empty;
            Code = string.Empty;
        }
    }

   
    public class StomaAssessmentDocumentModel : BaseDocumentModel, IPhotoDocument
    {
        [Display(Name = "Stoma Assessment ID")]
        public int? StomaAssessmentID { get; set; }
        
        [Display(Name = "Stoma Number")]
        public string StomaNumber { get; set; }
        
        [Display(Name = "Stoma Type")]
        public string StomaType { get; set; }
        
        [Display(Name = "Stoma Construction")]
        public string StomaConstruction { get; set; }
        
        [Display(Name = "Stoma Construction Type")]
        public string StomaConstructionType { get; set; }
        
        [Display(Name = "Stoma Location")]
        public string StomaLocationDescription { get; set; }
        
        [Display(Name = "Surgery Date")]
        public DateTime? StomaSurgeryDate { get; set; }
        [Display(Name = "Surgery Date")]
        public string StomaSurgeryDateDisplay => StomaSurgeryDate.HasValue ? StomaSurgeryDate.Value.ToShortDateString() : string.Empty;

        [Display(Name = "Stoma Status")]
        public string StomaStatus { get; set; }
        
        [Display(Name = "Stoma Details")]
        public string StomaNotes { get; set; }
        
        [Display(Name = "Shape Code")]
        public int? ShapeCode { get; set; }
        
        [Display(Name = "Stoma Shape")]
        public string Shape { get; set; }
        
        [Display(Name = "Stoma Size")]
        public float? Size { get; set; }
        [Display(Name = "Stoma Size")]
        public string SizeDisplay => string.Format("{0} {1}", Formatting.NullableFloatToString(Size), UseCentimetersForStomas ? "cm" : "mm");

        [Display(Name = "Stoma Appearance")]
        public List<StomaAssessmentAppearanceItemModel> AppearanceItems { get; set; }
        [Display(Name = "Stoma Appearance")]
        public string AppearanceDisplay
        {
            get
            {
                return string.Join(",",
                    AppearanceItems
                        .Where(appearance => appearance.Value.HasValue())
                        .Select(appearance =>
                        {
                            var display = appearance.Value;
                            if (appearance.Height.HasValue)
                            {
                                display += string.Format(" ({0} {1})", Formatting.NullableFloatToString(appearance.Height), UseCentimetersForStomas ? "cm" : "mm");
                            }
                            return display;
                        }));
            }
        }

        [Display(Name = "Notes")]
        public string AppearanceNotes { get; set; }
        
        [Display(Name = "Peristomal Skin Condition")]
        public List<StomaListItemModel> PeristomalSkinConditionItems { get; set; }
        [Display(Name = "Peristomal Skin Condition")]
        public string PeristomalSkinConditionDisplay
        {
            get
            {
                return string.Join(",",
                    PeristomalSkinConditionItems
                        .Where(condition => condition.Description.HasValue())
                        .Select(condition =>
                        {
                            return condition.Description;
                        }));
            }
        }

        [Display(Name = "Notes")]
        public string PeristomalSkinConditionNotes { get; set; }
        
        [Display(Name = "Abdominal Contours Code")]
        public int? AbdominalContoursCode { get; set; }
        
        [Display(Name = "Abdominal Contours")]
        public string AbdominalContours { get; set; }
        
        [Display(Name = "Notes")]
        public string AbdominalContoursNotes { get; set; }
        
        [Display(Name = "Stoma Functioning")]
        public int? StomaFunctioning { get; set; }
        [Display(Name = "Stoma Functioning")]
        public string StomaFunctioningDisplay => Formatting.ReturnYesNoValue(StomaFunctioning);

        [Display(Name = "Notes")]
        public string StomaFunctioningNotes { get; set; }
        
        [Display(Name = "Flatus Present")]
        public int? FlatusPresent { get; set; }
        [Display(Name = "Flatus Present")]
        public string FlatusPresentDisplay => Formatting.ReturnYesNoValue(FlatusPresent);

        [Display(Name = "Notes")]
        public string FlatusPresentNotes { get; set; }
        
        [Display(Name = "Stool Present")]
        public int? StoolPresent { get; set; }
        [Display(Name = "Stool Present")]
        public string StoolPresentDisplay => Formatting.ReturnYesNoValue(StoolPresent);

        [Display(Name = "Stool Present Description")]
        public List<StomaListItemModel> StoolPresentItems { get; set; }
        [Display(Name = "Stool Present Description")]
        public string StoolPresentDescriptionDisplay
        {
            get
            {
                return string.Join(",",
                    StoolPresentItems
                        .Where(s => s.Description.HasValue())
                        .Select(s =>
                        {
                            return s.Description;
                        }));
            }
        }

        [Display(Name = "Notes")]
        public string StoolPresentNotes { get; set; }
        
        [Display(Name = "Urine Present")]
        public int? UrinePresent { get; set; }
        [Display(Name = "Urine Present")]
        public string UrinePresentDisplay => Formatting.ReturnYesNoValue(UrinePresent);

        [Display(Name = "Urine Present Description")]
        public List<StomaListItemModel> UrinePresentItems { get; set; }

        [Display(Name = "Urine Present Description")]
        public string UrinePresentDescriptionDisplay
        {
            get
            {
                return string.Join(",",
                    UrinePresentItems
                        .Where(s => s.Description.HasValue())
                        .Select(s =>
                        {
                            return s.Description;
                        }));
            }
        }

        [Display(Name = "Notes")]
        public string UrinePresentNotes { get; set; }
        
        [Display(Name = "Image File Count")]
        public int? ImageFileCount { get; set; }
        
        [Display(Name = "Use Centimeters for Stomas")]
        public bool UseCentimetersForStomas { get; set; }  //Store the value of CurrentFacility.Settings.UseCentimeters for Stomas at time of serialization

        #region Contructors

        public StomaAssessmentDocumentModel()
        {
            StomaType = string.Empty;
            StomaConstruction = string.Empty;
            StomaConstructionType = string.Empty;
            StomaLocationDescription = string.Empty;
            StomaStatus = string.Empty;
            StomaNotes = string.Empty;
            Shape = string.Empty;
            AppearanceItems = new List<StomaAssessmentAppearanceItemModel>();
            AppearanceNotes = string.Empty;
            PeristomalSkinConditionItems = new List<StomaListItemModel>();
            PeristomalSkinConditionNotes = string.Empty;
            AbdominalContours = string.Empty;
            AbdominalContoursNotes = string.Empty;
            StomaFunctioningNotes = string.Empty;
            FlatusPresentNotes = string.Empty;
            StoolPresentItems = new List<StomaListItemModel>();
            StoolPresentNotes = string.Empty;
            UrinePresentItems = new List<StomaListItemModel>();
            UrinePresentNotes = string.Empty;
            StomaNumber = string.Empty;
            PhotoUser = new PersonModel();
        }

        #endregion

    

        #region IPhotoDocument Members
        // Methods implemented to use photos on Stoma Assessments

        [Display(Name = "Photo Measurement Data")]
        public List<PhotoMeasurementDataModel> PhotoMeasurementData { get; set; }

        [Display(Name = "Photo User")]
        public PersonModel PhotoUser { get; set; }
        
        [Display(Name = "Photo Date")]
        public DateTime PhotoDate { get; set; }

        public string PhotoKey
        {
            get { return StomaAssessmentID.ToString(); }
        }

        public WoundExpertFileType PhotoType
        {
            get { return WoundExpertFileType.StomaAssessment; }
        }

        public int? PhotoCount
        {
            get { return ImageFileCount; }
            set { ImageFileCount = value; }
        }

        public List<string> Photos
        {
            get
            {
                var photos = new List<string>();

                if (ImageFileCount > 0)
                    for (int i = 1; i <= this.ImageFileCount; i++)
                        if (i == 1)
                            photos.Add(PhotoKey);
                        else
                            photos.Add(string.Format("{0}_{1}", PhotoKey, i.ToString()));

                return photos;
            }
        }

        #endregion


    }
}