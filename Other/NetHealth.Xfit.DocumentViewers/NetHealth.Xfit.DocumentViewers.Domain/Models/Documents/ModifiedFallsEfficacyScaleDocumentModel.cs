
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class ModifiedFallsEfficacyScaleDocumentModel : BaseDocumentModel
    {
        [Display(Name = "Modified Falls Efficacy Scale Score")]
        public float? ModifiedFallsEfficacyScaleManualScore { get; set; }
        
        [Display(Name = "Get dressed and undressed")]
        public int? GetDressedAndUndressed { get; set; }
        
        [Display(Name = "Prepare a simple meal")]
        public int? PrepareSimpleMeal { get; set; }
        
        [Display(Name = "Take a bath or a shower")]
        public int? TakeBathOrShower { get; set; }
        
        [Display(Name = "Get in/out of a chair")]
        public int? GetInOrOutOfChair { get; set; }
        
        [Display(Name = "Get in/out of bed")]
        public int? GetInOrOutOfBed { get; set; }
        
        [Display(Name = "Answer the door or telephone")]
        public int? AnswerDoorOrTelephone { get; set; }
        
        [Display(Name = "Walk around the inside of your house")]
        public int? WalkAroundHouse { get; set; }
        
        [Display(Name = "Reach into cabinets or closet")]
        public int? ReachIntoCabinetsOrCloset { get; set; }
        
        [Display(Name = "Light housekeeping")]
        public int? LightHousekeeping { get; set; }
        
        [Display(Name = "Simple shopping")]
        public int? SimpleShopping { get; set; }
        
        [Display(Name = "Using public transport")]
        public int? UsingPublicTransport { get; set; }
        
        [Display(Name = "Crossing roads")]
        public int? CrossingRoads { get; set; }
        
        [Display(Name = "Light gardening or hanging out the washing")]
        public int? LightGardening { get; set; }
        
        [Display(Name = "Using front or rear steps at home")]
        public int? UsingFrontOrRearStepsAtHome { get; set; }
        
        [Display(Name = "Total Score")]
        public float? ModifiedFallsEfficacyScaleTotalScore { get; set; }
        
        [Display(Name = "Modified Falls Efficacy Comments")]
        public string ModifiedFallsEfficacyScaleComments { get; set; }

        public ModifiedFallsEfficacyScaleDocumentModel()
        {
            ModifiedFallsEfficacyScaleComments = string.Empty;
        }

        // Document visibility property
        public bool HasAnyData => GetDressedAndUndressed.HasValue || PrepareSimpleMeal.HasValue || TakeBathOrShower.HasValue ||
                                 GetInOrOutOfChair.HasValue || GetInOrOutOfBed.HasValue || AnswerDoorOrTelephone.HasValue ||
                                 WalkAroundHouse.HasValue || ReachIntoCabinetsOrCloset.HasValue || LightHousekeeping.HasValue ||
                                 SimpleShopping.HasValue || UsingPublicTransport.HasValue || CrossingRoads.HasValue ||
                                 LightGardening.HasValue || UsingFrontOrRearStepsAtHome.HasValue ||
                                 ModifiedFallsEfficacyScaleManualScore.HasValue || ModifiedFallsEfficacyScaleTotalScore.HasValue;

        public bool HasComments => !string.IsNullOrWhiteSpace(ModifiedFallsEfficacyScaleComments);
    }
}
