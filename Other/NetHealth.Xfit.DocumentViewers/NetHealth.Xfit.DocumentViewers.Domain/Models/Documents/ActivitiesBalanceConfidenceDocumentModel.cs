
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class ActivitiesBalanceConfidenceDocumentModel : BaseDocumentModel
    {
        public int? ABCid { get; set; }

        [Display(Name = "ABC Scale Score")]
        public float? ManualABCScore { get; set; }

        [Display(Name = "1. Walk around the house")]
        public int? WalkAroundHouse { get; set; }

        [Display(Name = "2. Walk up or down stairs")]
        public int? WalkUpDownStairs { get; set; }

        [Display(Name = "3. Bend over and pick up a slipper from the front of a closet floor")]
        public int? BendOverAndPickUp { get; set; }

        [Display(Name = "4. reach for a small can off a shelf at eye level")]
        public int? ReachForaThingAtEyeLevel { get; set; }

        [Display(Name = "5. stand on your tip toes and reach for something above your head")]
        public int? StandOnTipToes { get; set; }

        [Display(Name = "6. stand on a chair and reach for something")]
        public int? StandOnChair { get; set; }

        [Display(Name = "7. sweep the floor")]
        public int? SweepTheFloor { get; set; }

        [Display(Name = "8. walk outside the house to a car parked in the driveway")]
        public int? WalkOutsideTheHouse { get; set; }

        [Display(Name = "9. get into or out of a car")]
        public int? GetInorOutOfCar { get; set; }

        [Display(Name = "10. walk across a parking lot to the mall")]
        public int? WalkToAMall { get; set; }

        [Display(Name = "11. walk up or down a ramp")]
        public int? WalkUpDownRamp { get; set; }

        [Display(Name = "12. walk in a crowded mall where people rapidly walk past you")]
        public int? WalkInCrowdedMall { get; set; }

        [Display(Name = "13. are bumped into by people as you walk through the mall")]
        public int? WhenBumbedIntoByPeople { get; set; }

        [Display(Name = "14. step onto or off of an escalator while you are holding onto a railing")]
        public int? StepOntoEscalatorWithRailing { get; set; }

        [Display(Name = "15. step onto or off an escalator while holding onto parcels such that you cannot hold onto the railing")]
        public int? StepOntoEscalatorWithoutRailing { get; set; }

        [Display(Name = "16. walk outside on icy sidewalks")]
        public int? WalkOnIcySidewalks { get; set; }

        [Display(Name = "Total Score")]
        public float? CalculatedABCScore { get; set; }

        [Display(Name = "ABC Scale Comments")]
        public string AbcComments { get; set; }

       
        public ActivitiesBalanceConfidenceDocumentModel()
        {
            AbcComments = string.Empty;
        }
    
    }
}
