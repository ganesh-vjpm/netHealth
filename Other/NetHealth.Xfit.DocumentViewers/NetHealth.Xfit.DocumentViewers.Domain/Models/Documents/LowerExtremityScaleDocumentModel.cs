

using System.ComponentModel.DataAnnotations;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class LowerExtremityScaleDocumentModel : BaseDocumentModel
    {
        public int? LowerExtremityScaleId { get; set; }

        [Display(Name = "Manual Scale Score")]
        public int? LefManualScaleScore { get; set; }

        [Display(Name = "Any of your usual work, housework, or school activities")]
        public int? UsualWorkActivities { get; set; }
        
        [Display(Name = "Your usual hobbies, recreational or sporting activities")]
        public int? UsualHobbyActivities { get; set; }
        
        [Display(Name = "Getting into or out the bath")]
        public int? InOutBath { get; set; }
        
        [Display(Name = "Walking between rooms")]
        public int? WalkBetweenRoom { get; set; }
        
        [Display(Name = "Putting on your shoes or socks")]
        public int? ShoesSocksOn { get; set; }
        
        [Display(Name = "Squatting")]
        public int? Squatting { get; set; }
        
        [Display(Name = "Lifting an object like a bag of groceries from the floor")]
        public int? LiftingObject { get; set; }
        
        [Display(Name = "Performing light activities around your home")]
        public int? LightHomeActivities { get; set; }
        
        [Display(Name = "Performing heavy activities around you home")]
        public int? HeavyHomeActivities { get; set; }
        
        [Display(Name = "Getting into or out of a car")]
        public int? InOutCar { get; set; }
        
        [Display(Name = "Walking 2 blocks")]
        public int? Walk2Blocks { get; set; }
        
        [Display(Name = "Walking a mile")]
        public int? WalkMile { get; set; }
        
        [Display(Name = "Going up or down 10 stairs (about 1 flight of stairs)")]
        public int? UpDownStairs { get; set; }
        
        [Display(Name = "Standing for 1 hour")]
        public int? Standing1Hour { get; set; }
        
        [Display(Name = "Sitting for 1 hour")]
        public int? Sitting1Hour { get; set; }
        
        [Display(Name = "Running on even ground")]
        public int? RunEvenGround { get; set; }
        
        [Display(Name = "Running on uneven ground")]
        public int? RunUnevenGround { get; set; }
        
        [Display(Name = "Making sharp turns while running fast")]
        public int? SharpTurns { get; set; }
        
        [Display(Name = "Hopping")]
        public int? Hopping { get; set; }
        
        [Display(Name = "Rolling over in bed")]
        public int? RollingInBed { get; set; }

        [Display(Name = "Total Scale Score")]
        public int? LefTotalScaleScore { get; set; }

        [Display(Name = "Lower Extremity Functional Scale Comments")]
        public string LowerExtremityComment { get; set; }

        #region Computed Properties for Display Logic

        /// <summary>
        /// Determines if the worksheet (individual questions) should be displayed
        /// </summary>
        public bool HasWorksheetData => LefTotalScaleScore.HasValue;

        /// <summary>
        /// Determines if the comments section should be displayed
        /// </summary>
        public bool HasComments => !string.IsNullOrWhiteSpace(LowerExtremityComment);

        /// <summary>
        /// Determines if the manual score section should be displayed
        /// </summary>
        public bool HasManualScore => LefManualScaleScore.HasValue;

        /// <summary>
        /// Formats a score value with its description
        /// </summary>
        /// <param name="score">The numeric score (0-4)</param>
        /// <returns>Formatted string like "(2) Moderate Difficulty"</returns>
        private string FormatScoreAnswer(int? score)
        {
            if (!score.HasValue) return string.Empty;
            
            string description = score.Value switch
            {
                0 => "Extreme Difficulty or Unable to Perform Activity",
                1 => "Quite a Bit of Difficulty",
                2 => "Moderate Difficulty", 
                3 => "A Little Bit of Difficulty",
                4 => "No Difficulty",
                _ => ""
            };

            return $"({score}) {description}";
        }

        // Individual formatted score displays
        public string UsualWorkActivitiesDisplay => FormatScoreAnswer(UsualWorkActivities);
        public string UsualHobbyActivitiesDisplay => FormatScoreAnswer(UsualHobbyActivities);
        public string InOutBathDisplay => FormatScoreAnswer(InOutBath);
        public string WalkBetweenRoomDisplay => FormatScoreAnswer(WalkBetweenRoom);
        public string ShoesSocksOnDisplay => FormatScoreAnswer(ShoesSocksOn);
        public string SquattingDisplay => FormatScoreAnswer(Squatting);
        public string LiftingObjectDisplay => FormatScoreAnswer(LiftingObject);
        public string LightHomeActivitiesDisplay => FormatScoreAnswer(LightHomeActivities);
        public string HeavyHomeActivitiesDisplay => FormatScoreAnswer(HeavyHomeActivities);
        public string InOutCarDisplay => FormatScoreAnswer(InOutCar);
        public string Walk2BlocksDisplay => FormatScoreAnswer(Walk2Blocks);
        public string WalkMileDisplay => FormatScoreAnswer(WalkMile);
        public string UpDownStairsDisplay => FormatScoreAnswer(UpDownStairs);
        public string Standing1HourDisplay => FormatScoreAnswer(Standing1Hour);
        public string Sitting1HourDisplay => FormatScoreAnswer(Sitting1Hour);
        public string RunEvenGroundDisplay => FormatScoreAnswer(RunEvenGround);
        public string RunUnevenGroundDisplay => FormatScoreAnswer(RunUnevenGround);
        public string SharpTurnsDisplay => FormatScoreAnswer(SharpTurns);
        public string HoppingDisplay => FormatScoreAnswer(Hopping);
        public string RollingInBedDisplay => FormatScoreAnswer(RollingInBed);

        // Individual visibility checks
        public bool HasUsualWorkActivities => UsualWorkActivities.HasValue;
        public bool HasUsualHobbyActivities => UsualHobbyActivities.HasValue;
        public bool HasInOutBath => InOutBath.HasValue;
        public bool HasWalkBetweenRoom => WalkBetweenRoom.HasValue;
        public bool HasShoesSocksOn => ShoesSocksOn.HasValue;
        public bool HasSquatting => Squatting.HasValue;
        public bool HasLiftingObject => LiftingObject.HasValue;
        public bool HasLightHomeActivities => LightHomeActivities.HasValue;
        public bool HasHeavyHomeActivities => HeavyHomeActivities.HasValue;
        public bool HasInOutCar => InOutCar.HasValue;
        public bool HasWalk2Blocks => Walk2Blocks.HasValue;
        public bool HasWalkMile => WalkMile.HasValue;
        public bool HasUpDownStairs => UpDownStairs.HasValue;
        public bool HasStanding1Hour => Standing1Hour.HasValue;
        public bool HasSitting1Hour => Sitting1Hour.HasValue;
        public bool HasRunEvenGround => RunEvenGround.HasValue;
        public bool HasRunUnevenGround => RunUnevenGround.HasValue;
        public bool HasSharpTurns => SharpTurns.HasValue;
        public bool HasHopping => Hopping.HasValue;
        public bool HasRollingInBed => RollingInBed.HasValue;

        #endregion
    }
}
