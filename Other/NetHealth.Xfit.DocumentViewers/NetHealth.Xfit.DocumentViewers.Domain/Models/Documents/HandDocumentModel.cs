using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using NetHealth.Xfit.DocumentViewers.Domain.Models.Documents.Shared;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class HandDocumentModel : BaseDocumentModel, Models.Documents.IRangeOfMotionDocument
    {
        [Display(Name = "Hand ID")]
        public int? HandId { get; set; }

        #region HAND: OVERVIEW

        [Display(Name = "Associated Joints")]
        public List<AssociatedJointModel> AssociatedJoints { get; set; }
        
        [Display(Name = "Screening Comments")]
        public string ScreeningComments { get; set; }
        
        [Display(Name = "Observations")]
        public string Observations { get; set; }
        
        [Display(Name = "Palpation")]
        public string Palpation { get; set; }

        #endregion


        #region HAND: RANGE OF MOTION

        [Display(Name = "Show Initial")]
        public bool ShowInitial { get; set; }
        
        [Display(Name = "Show Current")]
        public bool ShowCurrent { get; set; }
        
        [Display(Name = "Show Goal")]
        public bool ShowGoal { get; set; }

        [Display(Name = "Show Thumb")]
        public bool ShowThumb { get; set; }
        
        [Display(Name = "Show Index")]
        public bool ShowIndex { get; set; }
        
        [Display(Name = "Show Middle")]
        public bool ShowMiddle { get; set; }
        
        [Display(Name = "Show Ring")]
        public bool ShowRing { get; set; }
        
        [Display(Name = "Show Small")]
        public bool ShowSmall { get; set; }

        [Display(Name = "Thumb Initial MPJ AROM Right")]
        public string ThumbInitialMpjAromRight { get; set; }
        [Display(Name = "Thumb Initial MPJ PROM Right")]
        public string ThumbInitialMpjPromRight { get; set; }
        [Display(Name = "Thumb Initial IPJ AROM Right")]
        public string ThumbInitialIpjAromRight { get; set; }
        [Display(Name = "Thumb Initial IPJ PROM Right")]
        public string ThumbInitialIpjPromRight { get; set; }
        [Display(Name = "Thumb Initial Radial Abduction Right")]
        public string ThumbInitialRadialAbdRight { get; set; }
        [Display(Name = "Thumb Initial Palmar Abduction Right")]
        public string ThumbInitialPalmarAbdRight { get; set; }

        [Display(Name = "Thumb Current MPJ AROM Right")]
        public string ThumbCurrentMpjAromRight { get; set; }
        [Display(Name = "Thumb Current MPJ PROM Right")]
        public string ThumbCurrentMpjPromRight { get; set; }
        [Display(Name = "Thumb Current IPJ AROM Right")]
        public string ThumbCurrentIpjAromRight { get; set; }
        [Display(Name = "Thumb Current IPJ PROM Right")]
        public string ThumbCurrentIpjPromRight { get; set; }
        [Display(Name = "Thumb Current Radial Abduction Right")]
        public string ThumbCurrentRadialAbdRight { get; set; }
        [Display(Name = "Thumb Current Palmar Abduction Right")]
        public string ThumbCurrentPalmarAbdRight { get; set; }

        [Display(Name = "Thumb Goal MPJ AROM Right")]
        public string ThumbGoalMpjAromRight { get; set; }
        [Display(Name = "Thumb Goal MPJ PROM Right")]
        public string ThumbGoalMpjPromRight { get; set; }
        [Display(Name = "Thumb Goal IPJ AROM Right")]
        public string ThumbGoalIpjAromRight { get; set; }
        [Display(Name = "Thumb Goal IPJ PROM Right")]
        public string ThumbGoalIpjPromRight { get; set; }
        [Display(Name = "Thumb Goal Radial Abduction Right")]
        public string ThumbGoalRadialAbdRight { get; set; }
        [Display(Name = "Thumb Goal Palmar Abduction Right")]
        public string ThumbGoalPalmarAbdRight { get; set; }

        [Display(Name = "Thumb Initial MPJ AROM Left")]
        public string ThumbInitialMpjAromLeft { get; set; }
        [Display(Name = "Thumb Initial MPJ PROM Left")]
        public string ThumbInitialMpjPromLeft { get; set; }
        [Display(Name = "Thumb Initial IPJ AROM Left")]
        public string ThumbInitialIpjAromLeft { get; set; }
        [Display(Name = "Thumb Initial IPJ PROM Left")]
        public string ThumbInitialIpjPromLeft { get; set; }
        [Display(Name = "Thumb Initial Radial Abduction Left")]
        public string ThumbInitialRadialAbdLeft { get; set; }
        [Display(Name = "Thumb Initial Palmar Abduction Left")]
        public string ThumbInitialPalmarAbdLeft { get; set; }

        [Display(Name = "Thumb Current MPJ AROM Left")]
        public string ThumbCurrentMpjAromLeft { get; set; }
        [Display(Name = "Thumb Current MPJ PROM Left")]
        public string ThumbCurrentMpjPromLeft { get; set; }
        [Display(Name = "Thumb Current IPJ AROM Left")]
        public string ThumbCurrentIpjAromLeft { get; set; }
        [Display(Name = "Thumb Current IPJ PROM Left")]
        public string ThumbCurrentIpjPromLeft { get; set; }
        [Display(Name = "Thumb Current Radial Abduction Left")]
        public string ThumbCurrentRadialAbdLeft { get; set; }
        [Display(Name = "Thumb Current Palmar Abduction Left")]
        public string ThumbCurrentPalmarAbdLeft { get; set; }

        [Display(Name = "Thumb Goal MPJ AROM Left")]
        public string ThumbGoalMpjAromLeft { get; set; }
        [Display(Name = "Thumb Goal MPJ PROM Left")]
        public string ThumbGoalMpjPromLeft { get; set; }
        [Display(Name = "Thumb Goal IPJ AROM Left")]
        public string ThumbGoalIpjAromLeft { get; set; }
        [Display(Name = "Thumb Goal IPJ PROM Left")]
        public string ThumbGoalIpjPromLeft { get; set; }
        [Display(Name = "Thumb Goal Radial Abduction Left")]
        public string ThumbGoalRadialAbdLeft { get; set; }
        [Display(Name = "Thumb Goal Palmar Abduction Left")]
        public string ThumbGoalPalmarAbdLeft { get; set; }

        [Display(Name = "Index Initial MCP AROM Right")]
        public string IndexInitialMcpAromRight { get; set; }
        [Display(Name = "Index Initial MCP PROM Right")]
        public string IndexInitialMcpPromRight { get; set; }
        [Display(Name = "Index Initial PIP AROM Right")]
        public string IndexInitialPipAromRight { get; set; }
        [Display(Name = "Index Initial PIP PROM Right")]
        public string IndexInitialPipPromRight { get; set; }
        [Display(Name = "Index Initial DIP AROM Right")]
        public string IndexInitialDipAromRight { get; set; }
        [Display(Name = "Index Initial DIP PROM Right")]
        public string IndexInitialDipPromRight { get; set; }
        [Display(Name = "Index Initial Total Motion AROM Right")]
        public string IndexInitialTotalMotionAromRight { get; set; }
        [Display(Name = "Index Initial Total Motion PROM Right")]
        public string IndexInitialTotalMotionPromRight { get; set; }

        public string IndexCurrentMcpAromRight { get; set; }
        public string IndexCurrentMcpPromRight { get; set; }
        public string IndexCurrentPipAromRight { get; set; }
        public string IndexCurrentPipPromRight { get; set; }
        public string IndexCurrentDipAromRight { get; set; }
        public string IndexCurrentDipPromRight { get; set; }
        public string IndexCurrentTotalMotionAromRight { get; set; }
        public string IndexCurrentTotalMotionPromRight { get; set; }

        public string IndexGoalMcpAromRight { get; set; }
        public string IndexGoalMcpPromRight { get; set; }
        public string IndexGoalPipAromRight { get; set; }
        public string IndexGoalPipPromRight { get; set; }
        public string IndexGoalDipAromRight { get; set; }
        public string IndexGoalDipPromRight { get; set; }
        public string IndexGoalTotalMotionAromRight { get; set; }
        public string IndexGoalTotalMotionPromRight { get; set; }

        public string IndexInitialMcpAromLeft { get; set; }
        public string IndexInitialMcpPromLeft { get; set; }
        public string IndexInitialPipAromLeft { get; set; }
        public string IndexInitialPipPromLeft { get; set; }
        public string IndexInitialDipAromLeft { get; set; }
        public string IndexInitialDipPromLeft { get; set; }
        public string IndexInitialTotalMotionAromLeft { get; set; }
        public string IndexInitialTotalMotionPromLeft { get; set; }

        public string IndexCurrentMcpAromLeft { get; set; }
        public string IndexCurrentMcpPromLeft { get; set; }
        public string IndexCurrentPipAromLeft { get; set; }
        public string IndexCurrentPipPromLeft { get; set; }
        public string IndexCurrentDipAromLeft { get; set; }
        public string IndexCurrentDipPromLeft { get; set; }
        public string IndexCurrentTotalMotionAromLeft { get; set; }
        public string IndexCurrentTotalMotionPromLeft { get; set; }

        public string IndexGoalMcpAromLeft { get; set; }
        public string IndexGoalMcpPromLeft { get; set; }
        public string IndexGoalPipAromLeft { get; set; }
        public string IndexGoalPipPromLeft { get; set; }
        public string IndexGoalDipAromLeft { get; set; }
        public string IndexGoalDipPromLeft { get; set; }
        public string IndexGoalTotalMotionAromLeft { get; set; }
        public string IndexGoalTotalMotionPromLeft { get; set; }

        public string MiddleInitialMcpAromRight { get; set; }
        public string MiddleInitialMcpPromRight { get; set; }
        public string MiddleInitialPipAromRight { get; set; }
        public string MiddleInitialPipPromRight { get; set; }
        public string MiddleInitialDipAromRight { get; set; }
        public string MiddleInitialDipPromRight { get; set; }
        public string MiddleInitialTotalMotionAromRight { get; set; }
        public string MiddleInitialTotalMotionPromRight { get; set; }

        public string MiddleCurrentMcpAromRight { get; set; }
        public string MiddleCurrentMcpPromRight { get; set; }
        public string MiddleCurrentPipAromRight { get; set; }
        public string MiddleCurrentPipPromRight { get; set; }
        public string MiddleCurrentDipAromRight { get; set; }
        public string MiddleCurrentDipPromRight { get; set; }
        public string MiddleCurrentTotalMotionAromRight { get; set; }
        public string MiddleCurrentTotalMotionPromRight { get; set; }

        public string MiddleGoalMcpAromRight { get; set; }
        public string MiddleGoalMcpPromRight { get; set; }
        public string MiddleGoalPipAromRight { get; set; }
        public string MiddleGoalPipPromRight { get; set; }
        public string MiddleGoalDipAromRight { get; set; }
        public string MiddleGoalDipPromRight { get; set; }
        public string MiddleGoalTotalMotionAromRight { get; set; }
        public string MiddleGoalTotalMotionPromRight { get; set; }

        public string MiddleInitialMcpAromLeft { get; set; }
        public string MiddleInitialMcpPromLeft { get; set; }
        public string MiddleInitialPipAromLeft { get; set; }
        public string MiddleInitialPipPromLeft { get; set; }
        public string MiddleInitialDipAromLeft { get; set; }
        public string MiddleInitialDipPromLeft { get; set; }
        public string MiddleInitialTotalMotionAromLeft { get; set; }
        public string MiddleInitialTotalMotionPromLeft { get; set; }

        public string MiddleCurrentMcpAromLeft { get; set; }
        public string MiddleCurrentMcpPromLeft { get; set; }
        public string MiddleCurrentPipAromLeft { get; set; }
        public string MiddleCurrentPipPromLeft { get; set; }
        public string MiddleCurrentDipAromLeft { get; set; }
        public string MiddleCurrentDipPromLeft { get; set; }
        public string MiddleCurrentTotalMotionAromLeft { get; set; }
        public string MiddleCurrentTotalMotionPromLeft { get; set; }

        public string MiddleGoalMcpAromLeft { get; set; }
        public string MiddleGoalMcpPromLeft { get; set; }
        public string MiddleGoalPipAromLeft { get; set; }
        public string MiddleGoalPipPromLeft { get; set; }
        public string MiddleGoalDipAromLeft { get; set; }
        public string MiddleGoalDipPromLeft { get; set; }
        public string MiddleGoalTotalMotionAromLeft { get; set; }
        public string MiddleGoalTotalMotionPromLeft { get; set; }

        public string RingInitialMcpAromRight { get; set; }
        public string RingInitialMcpPromRight { get; set; }
        public string RingInitialPipAromRight { get; set; }
        public string RingInitialPipPromRight { get; set; }
        public string RingInitialDipAromRight { get; set; }
        public string RingInitialDipPromRight { get; set; }
        public string RingInitialTotalMotionAromRight { get; set; }
        public string RingInitialTotalMotionPromRight { get; set; }

        public string RingCurrentMcpAromRight { get; set; }
        public string RingCurrentMcpPromRight { get; set; }
        public string RingCurrentPipAromRight { get; set; }
        public string RingCurrentPipPromRight { get; set; }
        public string RingCurrentDipAromRight { get; set; }
        public string RingCurrentDipPromRight { get; set; }
        public string RingCurrentTotalMotionAromRight { get; set; }
        public string RingCurrentTotalMotionPromRight { get; set; }

        public string RingGoalMcpAromRight { get; set; }
        public string RingGoalMcpPromRight { get; set; }
        public string RingGoalPipAromRight { get; set; }
        public string RingGoalPipPromRight { get; set; }
        public string RingGoalDipAromRight { get; set; }
        public string RingGoalDipPromRight { get; set; }
        public string RingGoalTotalMotionAromRight { get; set; }
        public string RingGoalTotalMotionPromRight { get; set; }

        public string RingInitialMcpAromLeft { get; set; }
        public string RingInitialMcpPromLeft { get; set; }
        public string RingInitialPipAromLeft { get; set; }
        public string RingInitialPipPromLeft { get; set; }
        public string RingInitialDipAromLeft { get; set; }
        public string RingInitialDipPromLeft { get; set; }
        public string RingInitialTotalMotionAromLeft { get; set; }
        public string RingInitialTotalMotionPromLeft { get; set; }

        public string RingCurrentMcpAromLeft { get; set; }
        public string RingCurrentMcpPromLeft { get; set; }
        public string RingCurrentPipAromLeft { get; set; }
        public string RingCurrentPipPromLeft { get; set; }
        public string RingCurrentDipAromLeft { get; set; }
        public string RingCurrentDipPromLeft { get; set; }
        public string RingCurrentTotalMotionAromLeft { get; set; }
        public string RingCurrentTotalMotionPromLeft { get; set; }

        public string RingGoalMcpAromLeft { get; set; }
        public string RingGoalMcpPromLeft { get; set; }
        public string RingGoalPipAromLeft { get; set; }
        public string RingGoalPipPromLeft { get; set; }
        public string RingGoalDipAromLeft { get; set; }
        public string RingGoalDipPromLeft { get; set; }
        public string RingGoalTotalMotionAromLeft { get; set; }
        public string RingGoalTotalMotionPromLeft { get; set; }

        public string SmallInitialMcpAromRight { get; set; }
        public string SmallInitialMcpPromRight { get; set; }
        public string SmallInitialPipAromRight { get; set; }
        public string SmallInitialPipPromRight { get; set; }
        public string SmallInitialDipAromRight { get; set; }
        public string SmallInitialDipPromRight { get; set; }
        public string SmallInitialTotalMotionAromRight { get; set; }
        public string SmallInitialTotalMotionPromRight { get; set; }

        public string SmallCurrentMcpAromRight { get; set; }
        public string SmallCurrentMcpPromRight { get; set; }
        public string SmallCurrentPipAromRight { get; set; }
        public string SmallCurrentPipPromRight { get; set; }
        public string SmallCurrentDipAromRight { get; set; }
        public string SmallCurrentDipPromRight { get; set; }
        public string SmallCurrentTotalMotionAromRight { get; set; }
        public string SmallCurrentTotalMotionPromRight { get; set; }

        public string SmallGoalMcpAromRight { get; set; }
        public string SmallGoalMcpPromRight { get; set; }
        public string SmallGoalPipAromRight { get; set; }
        public string SmallGoalPipPromRight { get; set; }
        public string SmallGoalDipAromRight { get; set; }
        public string SmallGoalDipPromRight { get; set; }
        public string SmallGoalTotalMotionAromRight { get; set; }
        public string SmallGoalTotalMotionPromRight { get; set; }

        public string SmallInitialMcpAromLeft { get; set; }
        public string SmallInitialMcpPromLeft { get; set; }
        public string SmallInitialPipAromLeft { get; set; }
        public string SmallInitialPipPromLeft { get; set; }
        public string SmallInitialDipAromLeft { get; set; }
        public string SmallInitialDipPromLeft { get; set; }
        public string SmallInitialTotalMotionAromLeft { get; set; }
        public string SmallInitialTotalMotionPromLeft { get; set; }

        public string SmallCurrentMcpAromLeft { get; set; }
        public string SmallCurrentMcpPromLeft { get; set; }
        public string SmallCurrentPipAromLeft { get; set; }
        public string SmallCurrentPipPromLeft { get; set; }
        public string SmallCurrentDipAromLeft { get; set; }
        public string SmallCurrentDipPromLeft { get; set; }
        public string SmallCurrentTotalMotionAromLeft { get; set; }
        public string SmallCurrentTotalMotionPromLeft { get; set; }

        public string SmallGoalMcpAromLeft { get; set; }
        public string SmallGoalMcpPromLeft { get; set; }
        public string SmallGoalPipAromLeft { get; set; }
        public string SmallGoalPipPromLeft { get; set; }
        public string SmallGoalDipAromLeft { get; set; }
        public string SmallGoalDipPromLeft { get; set; }
        public string SmallGoalTotalMotionAromLeft { get; set; }
        public string SmallGoalTotalMotionPromLeft { get; set; }

        public bool ThumbInitialMpjAromRightInherited { get; set; }
        public bool ThumbInitialMpjPromRightInherited { get; set; }
        public bool ThumbInitialIpjAromRightInherited { get; set; }
        public bool ThumbInitialIpjPromRightInherited { get; set; }
        public bool ThumbInitialRadialAbdRightInherited { get; set; }
        public bool ThumbInitialPalmarAbdRightInherited { get; set; }
        public bool ThumbInitialMpjAromLeftInherited { get; set; }
        public bool ThumbInitialMpjPromLeftInherited { get; set; }
        public bool ThumbInitialIpjAromLeftInherited { get; set; }
        public bool ThumbInitialIpjPromLeftInherited { get; set; }
        public bool ThumbInitialRadialAbdLeftInherited { get; set; }
        public bool ThumbInitialPalmarAbdLeftInherited { get; set; }
        public bool IndexInitialMcpAromRightInherited { get; set; }
        public bool IndexInitialMcpPromRightInherited { get; set; }
        public bool IndexInitialPipAromRightInherited { get; set; }
        public bool IndexInitialPipPromRightInherited { get; set; }
        public bool IndexInitialDipAromRightInherited { get; set; }
        public bool IndexInitialDipPromRightInherited { get; set; }
        public bool IndexInitialTotalMotionAromRightInherited { get; set; }
        public bool IndexInitialTotalMotionPromRightInherited { get; set; }
        public bool IndexInitialMcpAromLeftInherited { get; set; }
        public bool IndexInitialMcpPromLeftInherited { get; set; }
        public bool IndexInitialPipAromLeftInherited { get; set; }
        public bool IndexInitialPipPromLeftInherited { get; set; }
        public bool IndexInitialDipAromLeftInherited { get; set; }
        public bool IndexInitialDipPromLeftInherited { get; set; }
        public bool IndexInitialTotalMotionAromLeftInherited { get; set; }
        public bool IndexInitialTotalMotionPromLeftInherited { get; set; }
        public bool MiddleInitialMcpAromRightInherited { get; set; }
        public bool MiddleInitialMcpPromRightInherited { get; set; }
        public bool MiddleInitialPipAromRightInherited { get; set; }
        public bool MiddleInitialPipPromRightInherited { get; set; }
        public bool MiddleInitialDipAromRightInherited { get; set; }
        public bool MiddleInitialDipPromRightInherited { get; set; }
        public bool MiddleInitialTotalMotionAromRightInherited { get; set; }
        public bool MiddleInitialTotalMotionPromRightInherited { get; set; }
        public bool MiddleInitialMcpAromLeftInherited { get; set; }
        public bool MiddleInitialMcpPromLeftInherited { get; set; }
        public bool MiddleInitialPipAromLeftInherited { get; set; }
        public bool MiddleInitialPipPromLeftInherited { get; set; }
        public bool MiddleInitialDipAromLeftInherited { get; set; }
        public bool MiddleInitialDipPromLeftInherited { get; set; }
        public bool MiddleInitialTotalMotionAromLeftInherited { get; set; }
        public bool MiddleInitialTotalMotionPromLeftInherited { get; set; }
        public bool RingInitialMcpAromRightInherited { get; set; }
        public bool RingInitialMcpPromRightInherited { get; set; }
        public bool RingInitialPipAromRightInherited { get; set; }
        public bool RingInitialPipPromRightInherited { get; set; }
        public bool RingInitialDipAromRightInherited { get; set; }
        public bool RingInitialDipPromRightInherited { get; set; }
        public bool RingInitialTotalMotionAromRightInherited { get; set; }
        public bool RingInitialTotalMotionPromRightInherited { get; set; }
        public bool RingInitialMcpAromLeftInherited { get; set; }
        public bool RingInitialMcpPromLeftInherited { get; set; }
        public bool RingInitialPipAromLeftInherited { get; set; }
        public bool RingInitialPipPromLeftInherited { get; set; }
        public bool RingInitialDipAromLeftInherited { get; set; }
        public bool RingInitialDipPromLeftInherited { get; set; }
        public bool RingInitialTotalMotionAromLeftInherited { get; set; }
        public bool RingInitialTotalMotionPromLeftInherited { get; set; }
        public bool SmallInitialMcpAromRightInherited { get; set; }
        public bool SmallInitialMcpPromRightInherited { get; set; }
        public bool SmallInitialPipAromRightInherited { get; set; }
        public bool SmallInitialPipPromRightInherited { get; set; }
        public bool SmallInitialDipAromRightInherited { get; set; }
        public bool SmallInitialDipPromRightInherited { get; set; }
        public bool SmallInitialTotalMotionAromRightInherited { get; set; }
        public bool SmallInitialTotalMotionPromRightInherited { get; set; }
        public bool SmallInitialMcpAromLeftInherited { get; set; }
        public bool SmallInitialMcpPromLeftInherited { get; set; }
        public bool SmallInitialPipAromLeftInherited { get; set; }
        public bool SmallInitialPipPromLeftInherited { get; set; }
        public bool SmallInitialDipAromLeftInherited { get; set; }
        public bool SmallInitialDipPromLeftInherited { get; set; }
        public bool SmallInitialTotalMotionAromLeftInherited { get; set; }
        public bool SmallInitialTotalMotionPromLeftInherited { get; set; }

        public string DistanceUnit { get; set; }

        public string DistanceDisplayUnit
        {
            get
            {
                return DistanceUnit == "cm" ? "Centimeters" : "Inches";
            }
        }

        [Display(Name = "Flexion Index AROM Right")]
        public string FlexionIndexAromRight { get; set; }
        [Display(Name = "Flexion Index PROM Right")]
        public string FlexionIndexPromRight { get; set; }
        [Display(Name = "Flexion Middle AROM Right")]
        public string FlexionMiddleAromRight { get; set; }
        [Display(Name = "Flexion Middle PROM Right")]
        public string FlexionMiddlePromRight { get; set; }
        [Display(Name = "Flexion Ring AROM Right")]
        public string FlexionRingAromRight { get; set; }
        [Display(Name = "Flexion Ring PROM Right")]
        public string FlexionRingPromRight { get; set; }
        [Display(Name = "Flexion Small AROM Right")]
        public string FlexionSmallAromRight { get; set; }
        [Display(Name = "Flexion Small PROM Right")]
        public string FlexionSmallPromRight { get; set; }

        [Display(Name = "Flexion Index AROM Left")]
        public string FlexionIndexAromLeft { get; set; }
        [Display(Name = "Flexion Index PROM Left")]
        public string FlexionIndexPromLeft { get; set; }
        [Display(Name = "Flexion Middle AROM Left")]
        public string FlexionMiddleAromLeft { get; set; }
        [Display(Name = "Flexion Middle PROM Left")]
        public string FlexionMiddlePromLeft { get; set; }
        [Display(Name = "Flexion Ring AROM Left")]
        public string FlexionRingAromLeft { get; set; }
        [Display(Name = "Flexion Ring PROM Left")]
        public string FlexionRingPromLeft { get; set; }
        [Display(Name = "Flexion Small AROM Left")]
        public string FlexionSmallAromLeft { get; set; }
        [Display(Name = "Flexion Small PROM Left")]
        public string FlexionSmallPromLeft { get; set; }

        [Display(Name = "Opposition Index Tip Right")]
        public bool OppositionIndexTipRight { get; set; }
        [Display(Name = "Opposition Index Base Right")]
        public bool OppositionIndexBaseRight { get; set; }
        [Display(Name = "Opposition Middle Tip Right")]
        public bool OppositionMiddleTipRight { get; set; }
        [Display(Name = "Opposition Middle Base Right")]
        public bool OppositionMiddleBaseRight { get; set; }
        [Display(Name = "Opposition Ring Tip Right")]
        public bool OppositionRingTipRight { get; set; }
        [Display(Name = "Opposition Ring Base Right")]
        public bool OppositionRingBaseRight { get; set; }
        [Display(Name = "Opposition Small Tip Right")]
        public bool OppositionSmallTipRight { get; set; }
        [Display(Name = "Opposition Small Base Right")]
        public bool OppositionSmallBaseRight { get; set; }

        [Display(Name = "Opposition Index Tip Left")]
        public bool OppositionIndexTipLeft { get; set; }
        [Display(Name = "Opposition Index Base Left")]
        public bool OppositionIndexBaseLeft { get; set; }
        [Display(Name = "Opposition Middle Tip Left")]
        public bool OppositionMiddleTipLeft { get; set; }
        [Display(Name = "Opposition Middle Base Left")]
        public bool OppositionMiddleBaseLeft { get; set; }
        [Display(Name = "Opposition Ring Tip Left")]
        public bool OppositionRingTipLeft { get; set; }
        [Display(Name = "Opposition Ring Base Left")]
        public bool OppositionRingBaseLeft { get; set; }
        [Display(Name = "Opposition Small Tip Left")]
        public bool OppositionSmallTipLeft { get; set; }
        [Display(Name = "Opposition Small Base Left")]
        public bool OppositionSmallBaseLeft { get; set; }

        [Display(Name = "Range of Motion Comments")]
        public string RangeOfMotionComments { get; set; }

        /// <summary>
        /// Creates a view model for hand range of motion data with proper visibility logic
        /// </summary>
        public HandRangeOfMotionViewModel CreateHandRangeOfMotionViewModel()
        {
            return new HandRangeOfMotionViewModel
            {
                ShowInitial = ShowInitial,
                ShowCurrent = ShowCurrent,
                ShowGoal = ShowGoal,
                ShowThumb = ShowThumb,
                ShowIndex = ShowIndex,
                ShowMiddle = ShowMiddle,
                ShowRing = ShowRing,
                ShowSmall = ShowSmall,
                RangeOfMotionComments = RangeOfMotionComments,
                
                ThumbData = new HandThumbData
                {
                    InitialMpjAromRight = ThumbInitialMpjAromRight,
                    InitialMpjPromRight = ThumbInitialMpjPromRight,
                    InitialIpjAromRight = ThumbInitialIpjAromRight,
                    InitialIpjPromRight = ThumbInitialIpjPromRight,
                    InitialRadialAbdRight = ThumbInitialRadialAbdRight,
                    InitialPalmarAbdRight = ThumbInitialPalmarAbdRight,
                    
                    CurrentMpjAromRight = ThumbCurrentMpjAromRight,
                    CurrentMpjPromRight = ThumbCurrentMpjPromRight,
                    CurrentIpjAromRight = ThumbCurrentIpjAromRight,
                    CurrentIpjPromRight = ThumbCurrentIpjPromRight,
                    CurrentRadialAbdRight = ThumbCurrentRadialAbdRight,
                    CurrentPalmarAbdRight = ThumbCurrentPalmarAbdRight,
                    
                    GoalMpjAromRight = ThumbGoalMpjAromRight,
                    GoalMpjPromRight = ThumbGoalMpjPromRight,
                    GoalIpjAromRight = ThumbGoalIpjAromRight,
                    GoalIpjPromRight = ThumbGoalIpjPromRight,
                    GoalRadialAbdRight = ThumbGoalRadialAbdRight,
                    GoalPalmarAbdRight = ThumbGoalPalmarAbdRight,
                    
                    InitialMpjAromLeft = ThumbInitialMpjAromLeft,
                    InitialMpjPromLeft = ThumbInitialMpjPromLeft,
                    InitialIpjAromLeft = ThumbInitialIpjAromLeft,
                    InitialIpjPromLeft = ThumbInitialIpjPromLeft,
                    InitialRadialAbdLeft = ThumbInitialRadialAbdLeft,
                    InitialPalmarAbdLeft = ThumbInitialPalmarAbdLeft,
                    
                    CurrentMpjAromLeft = ThumbCurrentMpjAromLeft,
                    CurrentMpjPromLeft = ThumbCurrentMpjPromLeft,
                    CurrentIpjAromLeft = ThumbCurrentIpjAromLeft,
                    CurrentIpjPromLeft = ThumbCurrentIpjPromLeft,
                    CurrentRadialAbdLeft = ThumbCurrentRadialAbdLeft,
                    CurrentPalmarAbdLeft = ThumbCurrentPalmarAbdLeft,
                    
                    GoalMpjAromLeft = ThumbGoalMpjAromLeft,
                    GoalMpjPromLeft = ThumbGoalMpjPromLeft,
                    GoalIpjAromLeft = ThumbGoalIpjAromLeft,
                    GoalIpjPromLeft = ThumbGoalIpjPromLeft,
                    GoalRadialAbdLeft = ThumbGoalRadialAbdLeft,
                    GoalPalmarAbdLeft = ThumbGoalPalmarAbdLeft
                },
                
                IndexData = new HandFingerData
                {
                    InitialMcpAromRight = IndexInitialMcpAromRight,
                    InitialMcpPromRight = IndexInitialMcpPromRight,
                    InitialPipAromRight = IndexInitialPipAromRight,
                    InitialPipPromRight = IndexInitialPipPromRight,
                    InitialDipAromRight = IndexInitialDipAromRight,
                    InitialDipPromRight = IndexInitialDipPromRight,
                    InitialTotalMotionAromRight = IndexInitialTotalMotionAromRight,
                    InitialTotalMotionPromRight = IndexInitialTotalMotionPromRight,
                    
                    CurrentMcpAromRight = IndexCurrentMcpAromRight,
                    CurrentMcpPromRight = IndexCurrentMcpPromRight,
                    CurrentPipAromRight = IndexCurrentPipAromRight,
                    CurrentPipPromRight = IndexCurrentPipPromRight,
                    CurrentDipAromRight = IndexCurrentDipAromRight,
                    CurrentDipPromRight = IndexCurrentDipPromRight,
                    CurrentTotalMotionAromRight = IndexCurrentTotalMotionAromRight,
                    CurrentTotalMotionPromRight = IndexCurrentTotalMotionPromRight,
                    
                    GoalMcpAromRight = IndexGoalMcpAromRight,
                    GoalMcpPromRight = IndexGoalMcpPromRight,
                    GoalPipAromRight = IndexGoalPipAromRight,
                    GoalPipPromRight = IndexGoalPipPromRight,
                    GoalDipAromRight = IndexGoalDipAromRight,
                    GoalDipPromRight = IndexGoalDipPromRight,
                    GoalTotalMotionAromRight = IndexGoalTotalMotionAromRight,
                    GoalTotalMotionPromRight = IndexGoalTotalMotionPromRight,
                    
                    InitialMcpAromLeft = IndexInitialMcpAromLeft,
                    InitialMcpPromLeft = IndexInitialMcpPromLeft,
                    InitialPipAromLeft = IndexInitialPipAromLeft,
                    InitialPipPromLeft = IndexInitialPipPromLeft,
                    InitialDipAromLeft = IndexInitialDipAromLeft,
                    InitialDipPromLeft = IndexInitialDipPromLeft,
                    InitialTotalMotionAromLeft = IndexInitialTotalMotionAromLeft,
                    InitialTotalMotionPromLeft = IndexInitialTotalMotionPromLeft,
                    
                    CurrentMcpAromLeft = IndexCurrentMcpAromLeft,
                    CurrentMcpPromLeft = IndexCurrentMcpPromLeft,
                    CurrentPipAromLeft = IndexCurrentPipAromLeft,
                    CurrentPipPromLeft = IndexCurrentPipPromLeft,
                    CurrentDipAromLeft = IndexCurrentDipAromLeft,
                    CurrentDipPromLeft = IndexCurrentDipPromLeft,
                    CurrentTotalMotionAromLeft = IndexCurrentTotalMotionAromLeft,
                    CurrentTotalMotionPromLeft = IndexCurrentTotalMotionPromLeft,
                    
                    GoalMcpAromLeft = IndexGoalMcpAromLeft,
                    GoalMcpPromLeft = IndexGoalMcpPromLeft,
                    GoalPipAromLeft = IndexGoalPipAromLeft,
                    GoalPipPromLeft = IndexGoalPipPromLeft,
                    GoalDipAromLeft = IndexGoalDipAromLeft,
                    GoalDipPromLeft = IndexGoalDipPromLeft,
                    GoalTotalMotionAromLeft = IndexGoalTotalMotionAromLeft,
                    GoalTotalMotionPromLeft = IndexGoalTotalMotionPromLeft
                },
                
                MiddleData = new HandFingerData
                {
                    InitialMcpAromRight = MiddleInitialMcpAromRight,
                    InitialMcpPromRight = MiddleInitialMcpPromRight,
                    InitialPipAromRight = MiddleInitialPipAromRight,
                    InitialPipPromRight = MiddleInitialPipPromRight,
                    InitialDipAromRight = MiddleInitialDipAromRight,
                    InitialDipPromRight = MiddleInitialDipPromRight,
                    InitialTotalMotionAromRight = MiddleInitialTotalMotionAromRight,
                    InitialTotalMotionPromRight = MiddleInitialTotalMotionPromRight,
                    
                    CurrentMcpAromRight = MiddleCurrentMcpAromRight,
                    CurrentMcpPromRight = MiddleCurrentMcpPromRight,
                    CurrentPipAromRight = MiddleCurrentPipAromRight,
                    CurrentPipPromRight = MiddleCurrentPipPromRight,
                    CurrentDipAromRight = MiddleCurrentDipAromRight,
                    CurrentDipPromRight = MiddleCurrentDipPromRight,
                    CurrentTotalMotionAromRight = MiddleCurrentTotalMotionAromRight,
                    CurrentTotalMotionPromRight = MiddleCurrentTotalMotionPromRight,
                    
                    GoalMcpAromRight = MiddleGoalMcpAromRight,
                    GoalMcpPromRight = MiddleGoalMcpPromRight,
                    GoalPipAromRight = MiddleGoalPipAromRight,
                    GoalPipPromRight = MiddleGoalPipPromRight,
                    GoalDipAromRight = MiddleGoalDipAromRight,
                    GoalDipPromRight = MiddleGoalDipPromRight,
                    GoalTotalMotionAromRight = MiddleGoalTotalMotionAromRight,
                    GoalTotalMotionPromRight = MiddleGoalTotalMotionPromRight,
                    
                    InitialMcpAromLeft = MiddleInitialMcpAromLeft,
                    InitialMcpPromLeft = MiddleInitialMcpPromLeft,
                    InitialPipAromLeft = MiddleInitialPipAromLeft,
                    InitialPipPromLeft = MiddleInitialPipPromLeft,
                    InitialDipAromLeft = MiddleInitialDipAromLeft,
                    InitialDipPromLeft = MiddleInitialDipPromLeft,
                    InitialTotalMotionAromLeft = MiddleInitialTotalMotionAromLeft,
                    InitialTotalMotionPromLeft = MiddleInitialTotalMotionPromLeft,
                    
                    CurrentMcpAromLeft = MiddleCurrentMcpAromLeft,
                    CurrentMcpPromLeft = MiddleCurrentMcpPromLeft,
                    CurrentPipAromLeft = MiddleCurrentPipAromLeft,
                    CurrentPipPromLeft = MiddleCurrentPipPromLeft,
                    CurrentDipAromLeft = MiddleCurrentDipAromLeft,
                    CurrentDipPromLeft = MiddleCurrentDipPromLeft,
                    CurrentTotalMotionAromLeft = MiddleCurrentTotalMotionAromLeft,
                    CurrentTotalMotionPromLeft = MiddleCurrentTotalMotionPromLeft,
                    
                    GoalMcpAromLeft = MiddleGoalMcpAromLeft,
                    GoalMcpPromLeft = MiddleGoalMcpPromLeft,
                    GoalPipAromLeft = MiddleGoalPipAromLeft,
                    GoalPipPromLeft = MiddleGoalPipPromLeft,
                    GoalDipAromLeft = MiddleGoalDipAromLeft,
                    GoalDipPromLeft = MiddleGoalDipPromLeft,
                    GoalTotalMotionAromLeft = MiddleGoalTotalMotionAromLeft,
                    GoalTotalMotionPromLeft = MiddleGoalTotalMotionPromLeft
                },
                
                RingData = new HandFingerData
                {
                    InitialMcpAromRight = RingInitialMcpAromRight,
                    InitialMcpPromRight = RingInitialMcpPromRight,
                    InitialPipAromRight = RingInitialPipAromRight,
                    InitialPipPromRight = RingInitialPipPromRight,
                    InitialDipAromRight = RingInitialDipAromRight,
                    InitialDipPromRight = RingInitialDipPromRight,
                    InitialTotalMotionAromRight = RingInitialTotalMotionAromRight,
                    InitialTotalMotionPromRight = RingInitialTotalMotionPromRight,
                    
                    CurrentMcpAromRight = RingCurrentMcpAromRight,
                    CurrentMcpPromRight = RingCurrentMcpPromRight,
                    CurrentPipAromRight = RingCurrentPipAromRight,
                    CurrentPipPromRight = RingCurrentPipPromRight,
                    CurrentDipAromRight = RingCurrentDipAromRight,
                    CurrentDipPromRight = RingCurrentDipPromRight,
                    CurrentTotalMotionAromRight = RingCurrentTotalMotionAromRight,
                    CurrentTotalMotionPromRight = RingCurrentTotalMotionPromRight,
                    
                    GoalMcpAromRight = RingGoalMcpAromRight,
                    GoalMcpPromRight = RingGoalMcpPromRight,
                    GoalPipAromRight = RingGoalPipAromRight,
                    GoalPipPromRight = RingGoalPipPromRight,
                    GoalDipAromRight = RingGoalDipAromRight,
                    GoalDipPromRight = RingGoalDipPromRight,
                    GoalTotalMotionAromRight = RingGoalTotalMotionAromRight,
                    GoalTotalMotionPromRight = RingGoalTotalMotionPromRight,
                    
                    InitialMcpAromLeft = RingInitialMcpAromLeft,
                    InitialMcpPromLeft = RingInitialMcpPromLeft,
                    InitialPipAromLeft = RingInitialPipAromLeft,
                    InitialPipPromLeft = RingInitialPipPromLeft,
                    InitialDipAromLeft = RingInitialDipAromLeft,
                    InitialDipPromLeft = RingInitialDipPromLeft,
                    InitialTotalMotionAromLeft = RingInitialTotalMotionAromLeft,
                    InitialTotalMotionPromLeft = RingInitialTotalMotionPromLeft,
                    
                    CurrentMcpAromLeft = RingCurrentMcpAromLeft,
                    CurrentMcpPromLeft = RingCurrentMcpPromLeft,
                    CurrentPipAromLeft = RingCurrentPipAromLeft,
                    CurrentPipPromLeft = RingCurrentPipPromLeft,
                    CurrentDipAromLeft = RingCurrentDipAromLeft,
                    CurrentDipPromLeft = RingCurrentDipPromLeft,
                    CurrentTotalMotionAromLeft = RingCurrentTotalMotionAromLeft,
                    CurrentTotalMotionPromLeft = RingCurrentTotalMotionPromLeft,
                    
                    GoalMcpAromLeft = RingGoalMcpAromLeft,
                    GoalMcpPromLeft = RingGoalMcpPromLeft,
                    GoalPipAromLeft = RingGoalPipAromLeft,
                    GoalPipPromLeft = RingGoalPipPromLeft,
                    GoalDipAromLeft = RingGoalDipAromLeft,
                    GoalDipPromLeft = RingGoalDipPromLeft,
                    GoalTotalMotionAromLeft = RingGoalTotalMotionAromLeft,
                    GoalTotalMotionPromLeft = RingGoalTotalMotionPromLeft
                },
                
                SmallData = new HandFingerData
                {
                    InitialMcpAromRight = SmallInitialMcpAromRight,
                    InitialMcpPromRight = SmallInitialMcpPromRight,
                    InitialPipAromRight = SmallInitialPipAromRight,
                    InitialPipPromRight = SmallInitialPipPromRight,
                    InitialDipAromRight = SmallInitialDipAromRight,
                    InitialDipPromRight = SmallInitialDipPromRight,
                    InitialTotalMotionAromRight = SmallInitialTotalMotionAromRight,
                    InitialTotalMotionPromRight = SmallInitialTotalMotionPromRight,
                    
                    CurrentMcpAromRight = SmallCurrentMcpAromRight,
                    CurrentMcpPromRight = SmallCurrentMcpPromRight,
                    CurrentPipAromRight = SmallCurrentPipAromRight,
                    CurrentPipPromRight = SmallCurrentPipPromRight,
                    CurrentDipAromRight = SmallCurrentDipAromRight,
                    CurrentDipPromRight = SmallCurrentDipPromRight,
                    CurrentTotalMotionAromRight = SmallCurrentTotalMotionAromRight,
                    CurrentTotalMotionPromRight = SmallCurrentTotalMotionPromRight,
                    
                    GoalMcpAromRight = SmallGoalMcpAromRight,
                    GoalMcpPromRight = SmallGoalMcpPromRight,
                    GoalPipAromRight = SmallGoalPipAromRight,
                    GoalPipPromRight = SmallGoalPipPromRight,
                    GoalDipAromRight = SmallGoalDipAromRight,
                    GoalDipPromRight = SmallGoalDipPromRight,
                    GoalTotalMotionAromRight = SmallGoalTotalMotionAromRight,
                    GoalTotalMotionPromRight = SmallGoalTotalMotionPromRight,
                    
                    InitialMcpAromLeft = SmallInitialMcpAromLeft,
                    InitialMcpPromLeft = SmallInitialMcpPromLeft,
                    InitialPipAromLeft = SmallInitialPipAromLeft,
                    InitialPipPromLeft = SmallInitialPipPromLeft,
                    InitialDipAromLeft = SmallInitialDipAromLeft,
                    InitialDipPromLeft = SmallInitialDipPromLeft,
                    InitialTotalMotionAromLeft = SmallInitialTotalMotionAromLeft,
                    InitialTotalMotionPromLeft = SmallInitialTotalMotionPromLeft,
                    
                    CurrentMcpAromLeft = SmallCurrentMcpAromLeft,
                    CurrentMcpPromLeft = SmallCurrentMcpPromLeft,
                    CurrentPipAromLeft = SmallCurrentPipAromLeft,
                    CurrentPipPromLeft = SmallCurrentPipPromLeft,
                    CurrentDipAromLeft = SmallCurrentDipAromLeft,
                    CurrentDipPromLeft = SmallCurrentDipPromLeft,
                    CurrentTotalMotionAromLeft = SmallCurrentTotalMotionAromLeft,
                    CurrentTotalMotionPromLeft = SmallCurrentTotalMotionPromLeft,
                    
                    GoalMcpAromLeft = SmallGoalMcpAromLeft,
                    GoalMcpPromLeft = SmallGoalMcpPromLeft,
                    GoalPipAromLeft = SmallGoalPipAromLeft,
                    GoalPipPromLeft = SmallGoalPipPromLeft,
                    GoalDipAromLeft = SmallGoalDipAromLeft,
                    GoalDipPromLeft = SmallGoalDipPromLeft,
                    GoalTotalMotionAromLeft = SmallGoalTotalMotionAromLeft,
                    GoalTotalMotionPromLeft = SmallGoalTotalMotionPromLeft
                },
                
                FlexionData = new HandFlexionData
                {
                    IndexAromRight = FlexionIndexAromRight,
                    IndexPromRight = FlexionIndexPromRight,
                    MiddleAromRight = FlexionMiddleAromRight,
                    MiddlePromRight = FlexionMiddlePromRight,
                    RingAromRight = FlexionRingAromRight,
                    RingPromRight = FlexionRingPromRight,
                    SmallAromRight = FlexionSmallAromRight,
                    SmallPromRight = FlexionSmallPromRight,
                    
                    IndexAromLeft = FlexionIndexAromLeft,
                    IndexPromLeft = FlexionIndexPromLeft,
                    MiddleAromLeft = FlexionMiddleAromLeft,
                    MiddlePromLeft = FlexionMiddlePromLeft,
                    RingAromLeft = FlexionRingAromLeft,
                    RingPromLeft = FlexionRingPromLeft,
                    SmallAromLeft = FlexionSmallAromLeft,
                    SmallPromLeft = FlexionSmallPromLeft
                },
                
                OppositionData = new HandOppositionData
                {
                    IndexTipRight = OppositionIndexTipRight,
                    IndexBaseRight = OppositionIndexBaseRight,
                    MiddleTipRight = OppositionMiddleTipRight,
                    MiddleBaseRight = OppositionMiddleBaseRight,
                    RingTipRight = OppositionRingTipRight,
                    RingBaseRight = OppositionRingBaseRight,
                    SmallTipRight = OppositionSmallTipRight,
                    SmallBaseRight = OppositionSmallBaseRight,
                    
                    IndexTipLeft = OppositionIndexTipLeft,
                    IndexBaseLeft = OppositionIndexBaseLeft,
                    MiddleTipLeft = OppositionMiddleTipLeft,
                    MiddleBaseLeft = OppositionMiddleBaseLeft,
                    RingTipLeft = OppositionRingTipLeft,
                    RingBaseLeft = OppositionRingBaseLeft,
                    SmallTipLeft = OppositionSmallTipLeft,
                    SmallBaseLeft = OppositionSmallBaseLeft
                },
                
                DynamometerData = new HandDynamometerData
                {
                    Pos1Trial1Right = DynamometerRightPos1Trial1,
                    Pos1Trial2Right = DynamometerRightPos1Trial2,
                    Pos1Trial3Right = DynamometerRightPos1Trial3,
                    Pos1AverageRight = DynamometerRightPos1Average,
                    
                    Pos2Trial1Right = DynamometerRightPos2Trial1,
                    Pos2Trial2Right = DynamometerRightPos2Trial2,
                    Pos2Trial3Right = DynamometerRightPos2Trial3,
                    Pos2AverageRight = DynamometerRightPos2Average,
                    
                    Pos3Trial1Right = DynamometerRightPos3Trial1,
                    Pos3Trial2Right = DynamometerRightPos3Trial2,
                    Pos3Trial3Right = DynamometerRightPos3Trial3,
                    Pos3AverageRight = DynamometerRightPos3Average,
                    
                    Pos4Trial1Right = DynamometerRightPos4Trial1,
                    Pos4Trial2Right = DynamometerRightPos4Trial2,
                    Pos4Trial3Right = DynamometerRightPos4Trial3,
                    Pos4AverageRight = DynamometerRightPos4Average,
                    
                    Pos5Trial1Right = DynamometerRightPos5Trial1,
                    Pos5Trial2Right = DynamometerRightPos5Trial2,
                    Pos5Trial3Right = DynamometerRightPos5Trial3,
                    Pos5AverageRight = DynamometerRightPos5Average,
                    
                    TwoPointTrial1Right = DynamometerRight2PointTrial1,
                    TwoPointTrial2Right = DynamometerRight2PointTrial2,
                    TwoPointTrial3Right = DynamometerRight2PointTrial3,
                    TwoPointAverageRight = DynamometerRight2PointAverage,
                    
                    LateralTrial1Right = DynamometerRightLateralTrial1,
                    LateralTrial2Right = DynamometerRightLateralTrial2,
                    LateralTrial3Right = DynamometerRightLateralTrial3,
                    LateralAverageRight = DynamometerRightLateralAverage,
                    
                    ThreePointTrial1Right = DynamometerRight3PointTrial1,
                    ThreePointTrial2Right = DynamometerRight3PointTrial2,
                    ThreePointTrial3Right = DynamometerRight3PointTrial3,
                    ThreePointAverageRight = DynamometerRight3PointAverage,
                    
                    Pos1Trial1Left = DynamometerLeftPos1Trial1,
                    Pos1Trial2Left = DynamometerLeftPos1Trial2,
                    Pos1Trial3Left = DynamometerLeftPos1Trial3,
                    Pos1AverageLeft = DynamometerLeftPos1Average,
                    
                    Pos2Trial1Left = DynamometerLeftPos2Trial1,
                    Pos2Trial2Left = DynamometerLeftPos2Trial2,
                    Pos2Trial3Left = DynamometerLeftPos2Trial3,
                    Pos2AverageLeft = DynamometerLeftPos2Average,
                    
                    Pos3Trial1Left = DynamometerLeftPos3Trial1,
                    Pos3Trial2Left = DynamometerLeftPos3Trial2,
                    Pos3Trial3Left = DynamometerLeftPos3Trial3,
                    Pos3AverageLeft = DynamometerLeftPos3Average,
                    
                    Pos4Trial1Left = DynamometerLeftPos4Trial1,
                    Pos4Trial2Left = DynamometerLeftPos4Trial2,
                    Pos4Trial3Left = DynamometerLeftPos4Trial3,
                    Pos4AverageLeft = DynamometerLeftPos4Average,
                    
                    Pos5Trial1Left = DynamometerLeftPos5Trial1,
                    Pos5Trial2Left = DynamometerLeftPos5Trial2,
                    Pos5Trial3Left = DynamometerLeftPos5Trial3,
                    Pos5AverageLeft = DynamometerLeftPos5Average,
                    
                    TwoPointTrial1Left = DynamometerLeft2PointTrial1,
                    TwoPointTrial2Left = DynamometerLeft2PointTrial2,
                    TwoPointTrial3Left = DynamometerLeft2PointTrial3,
                    TwoPointAverageLeft = DynamometerLeft2PointAverage,
                    
                    LateralTrial1Left = DynamometerLeftLateralTrial1,
                    LateralTrial2Left = DynamometerLeftLateralTrial2,
                    LateralTrial3Left = DynamometerLeftLateralTrial3,
                    LateralAverageLeft = DynamometerLeftLateralAverage,
                    
                    ThreePointTrial1Left = DynamometerLeft3PointTrial1,
                    ThreePointTrial2Left = DynamometerLeft3PointTrial2,
                    ThreePointTrial3Left = DynamometerLeft3PointTrial3,
                    ThreePointAverageLeft = DynamometerLeft3PointAverage
                },
                
                DiscriminationData = new HandDiscriminationData
                {
                    ThumbRadialRight = DiscriminationThumbRadialRight,
                    ThumbRadialLeft = DiscriminationThumbRadialLeft,
                    ThumbUlnarRight = DiscriminationThumbUlnarRight,
                    ThumbUlnarLeft = DiscriminationThumbUlnarLeft,
                    
                    IndexRadialRight = DiscriminationIndexRadialRight,
                    IndexRadialLeft = DiscriminationIndexRadialLeft,
                    IndexUlnarRight = DiscriminationIndexUlnarRight,
                    IndexUlnarLeft = DiscriminationIndexUlnarLeft,
                    
                    MiddleRadialRight = DiscriminationMiddleRadialRight,
                    MiddleRadialLeft = DiscriminationMiddleRadialLeft,
                    MiddleUlnarRight = DiscriminationMiddleUlnarRight,
                    MiddleUlnarLeft = DiscriminationMiddleUlnarLeft,
                    
                    RingRadialRight = DiscriminationRingRadialRight,
                    RingRadialLeft = DiscriminationRingRadialLeft,
                    RingUlnarRight = DiscriminationRingUlnarRight,
                    RingUlnarLeft = DiscriminationRingUlnarLeft,
                    
                    SmallRadialRight = DiscriminationSmallRadialRight,
                    SmallRadialLeft = DiscriminationSmallRadialLeft,
                    SmallUlnarRight = DiscriminationSmallUlnarRight,
                    SmallUlnarLeft = DiscriminationSmallUlnarLeft,
                    
                    PalmarRadialRight = DiscriminationPalmarRadialRight,
                    PalmarRadialLeft = DiscriminationPalmarRadialLeft,
                    PalmarUlnarRight = DiscriminationPalmarUlnarRight,
                    PalmarUlnarLeft = DiscriminationPalmarUlnarLeft,
                    
                    DorsalRadialRight = DiscriminationDorsalRadialRight,
                    DorsalRadialLeft = DiscriminationDorsalRadialLeft,
                    DorsalUlnarRight = DiscriminationDorsalUlnarRight,
                    DorsalUlnarLeft = DiscriminationDorsalUlnarLeft
                },
                
                MonofilamentData = new HandMonofilamentData
                {
                    ThumbRadialRight = MonofilamentThumbRadialRight,
                    ThumbRadialLeft = MonofilamentThumbRadialLeft,
                    ThumbUlnarRight = MonofilamentThumbUlnarRight,
                    ThumbUlnarLeft = MonofilamentThumbUlnarLeft,
                    
                    IndexRadialRight = MonofilamentIndexRadialRight,
                    IndexRadialLeft = MonofilamentIndexRadialLeft,
                    IndexUlnarRight = MonofilamentIndexUlnarRight,
                    IndexUlnarLeft = MonofilamentIndexUlnarLeft,
                    
                    MiddleRadialRight = MonofilamentMiddleRadialRight,
                    MiddleRadialLeft = MonofilamentMiddleRadialLeft,
                    MiddleUlnarRight = MonofilamentMiddleUlnarRight,
                    MiddleUlnarLeft = MonofilamentMiddleUlnarLeft,
                    
                    RingRadialRight = MonofilamentRingRadialRight,
                    RingRadialLeft = MonofilamentRingRadialLeft,
                    RingUlnarRight = MonofilamentRingUlnarRight,
                    RingUlnarLeft = MonofilamentRingUlnarLeft,
                    
                    SmallRadialRight = MonofilamentSmallRadialRight,
                    SmallRadialLeft = MonofilamentSmallRadialLeft,
                    SmallUlnarRight = MonofilamentSmallUlnarRight,
                    SmallUlnarLeft = MonofilamentSmallUlnarLeft,
                    
                    PalmarRadialRight = MonofilamentPalmarRadialRight,
                    PalmarRadialLeft = MonofilamentPalmarRadialLeft,
                    PalmarUlnarRight = MonofilamentPalmarUlnarRight,
                    PalmarUlnarLeft = MonofilamentPalmarUlnarLeft,
                    
                    DorsalRadialRight = MonofilamentDorsalRadialRight,
                    DorsalRadialLeft = MonofilamentDorsalRadialLeft,
                    DorsalUlnarRight = MonofilamentDorsalUlnarRight,
                    DorsalUlnarLeft = MonofilamentDorsalUlnarLeft
                },
                
                NerveTestingData = new HandNerveTestingData
                {
                    RadialLightTouchRight = HandNerveRadialLightTouchRight,
                    RadialLightTouchLeft = HandNerveRadialLightTouchLeft,
                    RadialDeepPressureRight = HandNerveRadialDeepPressureRight,
                    RadialDeepPressureLeft = HandNerveRadialDeepPressureLeft,
                    RadialPinPrickRight = HandNerveRadialPinPrickRight,
                    RadialPinPrickLeft = HandNerveRadialPinPrickLeft,
                    RadialTemperatureRight = HandNerveRadialTemperatureRight,
                    RadialTemperatureLeft = HandNerveRadialTemperatureLeft,
                    
                    MedianLightTouchRight = HandNerveMedianLightTouchRight,
                    MedianLightTouchLeft = HandNerveMedianLightTouchLeft,
                    MedianDeepPressureRight = HandNerveMedianDeepPressureRight,
                    MedianDeepPressureLeft = HandNerveMedianDeepPressureLeft,
                    MedianPinPrickRight = HandNerveMedianPinPrickRight,
                    MedianPinPrickLeft = HandNerveMedianPinPrickLeft,
                    MedianTemperatureRight = HandNerveMedianTemperatureRight,
                    MedianTemperatureLeft = HandNerveMedianTemperatureLeft,
                    
                    UlnarLightTouchRight = HandNerveUlnarLightTouchRight,
                    UlnarLightTouchLeft = HandNerveUlnarLightTouchLeft,
                    UlnarDeepPressureRight = HandNerveUlnarDeepPressureRight,
                    UlnarDeepPressureLeft = HandNerveUlnarDeepPressureLeft,
                    UlnarPinPrickRight = HandNerveUlnarPinPrickRight,
                    UlnarPinPrickLeft = HandNerveUlnarPinPrickLeft,
                    UlnarTemperatureRight = HandNerveUlnarTemperatureRight,
                    UlnarTemperatureLeft = HandNerveUlnarTemperatureLeft
                },
                
                EdemaData = new HandEdemaData
                {
                    P1IndexRight = EdemaP1IndexRight,
                    P1MiddleRight = EdemaP1MiddleRight,
                    P1RingRight = EdemaP1RingRight,
                    P1SmallRight = EdemaP1SmallRight,
                    P1ThumbRight = EdemaP1ThumbRight,
                    
                    PipIndexRight = EdemaPIPIndexRight,
                    PipMiddleRight = EdemaPIPMiddleRight,
                    PipRingRight = EdemaPIPRingRight,
                    PipSmallRight = EdemaPIPSmallRight,
                    IpjThumbRight = EdemaIPJThumbRight,
                    
                    P2IndexRight = EdemaP2IndexRight,
                    P2MiddleRight = EdemaP2MiddleRight,
                    P2RingRight = EdemaP2RingRight,
                    P2SmallRight = EdemaP2SmallRight,
                    P2ThumbRight = EdemaP2ThumbRight,
                    
                    DipIndexRight = EdemaDIPIndexRight,
                    DipMiddleRight = EdemaDIPMiddleRight,
                    DipRingRight = EdemaDIPRingRight,
                    DipSmallRight = EdemaDIPSmallRight,
                    
                    P3IndexRight = EdemaP3IndexRight,
                    P3MiddleRight = EdemaP3MiddleRight,
                    P3RingRight = EdemaP3RingRight,
                    P3SmallRight = EdemaP3SmallRight,
                    
                    P1IndexLeft = EdemaP1IndexLeft,
                    P1MiddleLeft = EdemaP1MiddleLeft,
                    P1RingLeft = EdemaP1RingLeft,
                    P1SmallLeft = EdemaP1SmallLeft,
                    P1ThumbLeft = EdemaP1ThumbLeft,
                    
                    PipIndexLeft = EdemaPIPIndexLeft,
                    PipMiddleLeft = EdemaPIPMiddleLeft,
                    PipRingLeft = EdemaPIPRingLeft,
                    PipSmallLeft = EdemaPIPSmallLeft,
                    IpjThumbLeft = EdemaIPJThumbLeft,
                    
                    P2IndexLeft = EdemaP2IndexLeft,
                    P2MiddleLeft = EdemaP2MiddleLeft,
                    P2RingLeft = EdemaP2RingLeft,
                    P2SmallLeft = EdemaP2SmallLeft,
                    P2ThumbLeft = EdemaP2ThumbLeft,
                    
                    DipIndexLeft = EdemaDIPIndexLeft,
                    DipMiddleLeft = EdemaDIPMiddleLeft,
                    DipRingLeft = EdemaDIPRingLeft,
                    DipSmallLeft = EdemaDIPSmallLeft,
                    
                    P3IndexLeft = EdemaP3IndexLeft,
                    P3MiddleLeft = EdemaP3MiddleLeft,
                    P3RingLeft = EdemaP3RingLeft,
                    P3SmallLeft = EdemaP3SmallLeft
                },
                
                // Set visibility properties for new sections
                ShowSpecificHandNerveTesting = HasSpecificHandNerveTestingData(),
                ShowEdemaMeasurements = HasEdemaMeasurementsData(),
                ShowMetacarpalPhalanges = HasMetacarpalPhalangesData(),
                ShowVolumetricDisplacement = HasVolumetricDisplacementData(),
                ShowDexterityResults = HasDexterityResultsData()
            };
        }

        /// <summary>
        /// Determines if any specific hand nerve testing data exists
        /// </summary>
        private bool HasSpecificHandNerveTestingData()
        {
            return !string.IsNullOrWhiteSpace(HandNerveRadialLightTouchRight) ||
                   !string.IsNullOrWhiteSpace(HandNerveRadialLightTouchLeft) ||
                   !string.IsNullOrWhiteSpace(HandNerveRadialDeepPressureRight) ||
                   !string.IsNullOrWhiteSpace(HandNerveRadialDeepPressureLeft) ||
                   !string.IsNullOrWhiteSpace(HandNerveRadialPinPrickRight) ||
                   !string.IsNullOrWhiteSpace(HandNerveRadialPinPrickLeft) ||
                   !string.IsNullOrWhiteSpace(HandNerveRadialTemperatureRight) ||
                   !string.IsNullOrWhiteSpace(HandNerveRadialTemperatureLeft) ||
                   !string.IsNullOrWhiteSpace(HandNerveMedianLightTouchRight) ||
                   !string.IsNullOrWhiteSpace(HandNerveMedianLightTouchLeft) ||
                   !string.IsNullOrWhiteSpace(HandNerveMedianDeepPressureRight) ||
                   !string.IsNullOrWhiteSpace(HandNerveMedianDeepPressureLeft) ||
                   !string.IsNullOrWhiteSpace(HandNerveMedianPinPrickRight) ||
                   !string.IsNullOrWhiteSpace(HandNerveMedianPinPrickLeft) ||
                   !string.IsNullOrWhiteSpace(HandNerveMedianTemperatureRight) ||
                   !string.IsNullOrWhiteSpace(HandNerveMedianTemperatureLeft) ||
                   !string.IsNullOrWhiteSpace(HandNerveUlnarLightTouchRight) ||
                   !string.IsNullOrWhiteSpace(HandNerveUlnarLightTouchLeft) ||
                   !string.IsNullOrWhiteSpace(HandNerveUlnarDeepPressureRight) ||
                   !string.IsNullOrWhiteSpace(HandNerveUlnarDeepPressureLeft) ||
                   !string.IsNullOrWhiteSpace(HandNerveUlnarPinPrickRight) ||
                   !string.IsNullOrWhiteSpace(HandNerveUlnarPinPrickLeft) ||
                   !string.IsNullOrWhiteSpace(HandNerveUlnarTemperatureRight) ||
                   !string.IsNullOrWhiteSpace(HandNerveUlnarTemperatureLeft);
        }

        /// <summary>
        /// Determines if any edema measurements data exists
        /// </summary>
        private bool HasEdemaMeasurementsData()
        {
            return EdemaP1IndexRight.HasValue || EdemaP1MiddleRight.HasValue || EdemaP1RingRight.HasValue ||
                   EdemaP1SmallRight.HasValue || EdemaP1ThumbRight.HasValue || EdemaPIPIndexRight.HasValue ||
                   EdemaPIPMiddleRight.HasValue || EdemaPIPRingRight.HasValue || EdemaPIPSmallRight.HasValue ||
                   EdemaIPJThumbRight.HasValue || EdemaP2IndexRight.HasValue || EdemaP2MiddleRight.HasValue ||
                   EdemaP2RingRight.HasValue || EdemaP2SmallRight.HasValue || EdemaP2ThumbRight.HasValue ||
                   EdemaDIPIndexRight.HasValue || EdemaDIPMiddleRight.HasValue || EdemaDIPRingRight.HasValue ||
                   EdemaDIPSmallRight.HasValue || EdemaP3IndexRight.HasValue || EdemaP3MiddleRight.HasValue ||
                   EdemaP3RingRight.HasValue || EdemaP3SmallRight.HasValue ||
                   EdemaP1IndexLeft.HasValue || EdemaP1MiddleLeft.HasValue || EdemaP1RingLeft.HasValue ||
                   EdemaP1SmallLeft.HasValue || EdemaP1ThumbLeft.HasValue || EdemaPIPIndexLeft.HasValue ||
                   EdemaPIPMiddleLeft.HasValue || EdemaPIPRingLeft.HasValue || EdemaPIPSmallLeft.HasValue ||
                   EdemaIPJThumbLeft.HasValue || EdemaP2IndexLeft.HasValue || EdemaP2MiddleLeft.HasValue ||
                   EdemaP2RingLeft.HasValue || EdemaP2SmallLeft.HasValue || EdemaP2ThumbLeft.HasValue ||
                   EdemaDIPIndexLeft.HasValue || EdemaDIPMiddleLeft.HasValue || EdemaDIPRingLeft.HasValue ||
                   EdemaDIPSmallLeft.HasValue || EdemaP3IndexLeft.HasValue || EdemaP3MiddleLeft.HasValue ||
                   EdemaP3RingLeft.HasValue || EdemaP3SmallLeft.HasValue;
        }

        /// <summary>
        /// Determines if any metacarpal phalanges data exists
        /// </summary>
        private bool HasMetacarpalPhalangesData()
        {
            return MetacarpalPhalangesRight.HasValue || MetacarpalPhalangesLeft.HasValue || MetacarpalPhalangesDifference.HasValue;
        }

        /// <summary>
        /// Determines if any volumetric displacement data exists
        /// </summary>
        private bool HasVolumetricDisplacementData()
        {
            return VolumetricDisplacementRight.HasValue || VolumetricDisplacementLeft.HasValue || VolumetricDisplacementDifference.HasValue;
        }

        /// <summary>
        /// Determines if any dexterity results data exists
        /// </summary>
        private bool HasDexterityResultsData()
        {
            return !string.IsNullOrWhiteSpace(DexterityCoordinationTestResults);
        }

        /// <summary>
        /// Determines if the Strength & Sensibility section should be shown
        /// Based on legacy logic from HandDocumentViewer.ascx.cs
        /// </summary>
        public bool ShouldShowStrengthAndSensibilitySection()
        {
            var viewModel = CreateHandRangeOfMotionViewModel();
            
            // Check if any dynamometer data exists (equivalent to tblDynamometerRight.Visible && tblDynamometerLeft.Visible)
            bool hasDynamometerData = viewModel.ShouldShowDynamometerSection;
            
            // Check if strength comments section has data (equivalent to divStrengthCommentsSection.Visible)
            bool hasStrengthComments = RapidExchange || SubmaximalEffort || !string.IsNullOrWhiteSpace(StrengthTestingComments);
            
            // Check if sensibility tables have data (equivalent to tblSensibility.Visible)
            bool hasSensibilityTables = viewModel.ShouldShowDigitPadTables;
            
            // Check if hand nerve testing has data (equivalent to spnHandNerveHeader.Visible && tblHandNerveTesting.Visible)
            bool hasHandNerveTesting = viewModel.ShowSpecificHandNerveTesting;
            
            // Check if sensibility comments exist (equivalent to spnSenseComments.Visible)
            bool hasSensibilityComments = !string.IsNullOrWhiteSpace(SensitivityComments);
            
            // Show section if any of the subsections have data
            return hasDynamometerData || hasStrengthComments || 
                   hasSensibilityTables || hasHandNerveTesting || hasSensibilityComments;
        }

        #endregion


        #region HAND: STRENGTH & SENSITIVITY
        
        [Display(Name = "Strength Unit")]
        public string StrengthUnit { get; set; }

        public string StrengthUnitHeader
        {
            get
            {
                return StrengthUnit.ToLower() switch
                {
                    "pounds" => "Pounds",
                    "kilograms" => "Kilograms",
                    _ => "N/A"
                };
            }
        }

        public string StrengthDisplayUnit
        {
            get
            {
                return StrengthUnit.ToLower() switch
                {
                    "pounds" => "lb",
                    "kilograms" => "kg",
                    _ => "N/A"
                };
            }
        }
        
        [Display(Name = "Show Thumb Sensitivity")]
        public bool SensitivityShowThumb { get; set; }
        
        [Display(Name = "Show Index Sensitivity")]
        public bool SensitivityShowIndex { get; set; }
        
        [Display(Name = "Show Middle Sensitivity")]
        public bool SensitivityShowMiddle { get; set; }
        
        [Display(Name = "Show Ring Sensitivity")]
        public bool SensitivityShowRing { get; set; }
        
        [Display(Name = "Show Small Sensitivity")]
        public bool SensitivityShowSmall { get; set; }
        
        [Display(Name = "Show Palmar Sensitivity")]
        public bool SensitivityShowPalmar { get; set; }
        
        [Display(Name = "Show Dorsal Sensitivity")]
        public bool SensitivityShowDorsal { get; set; }

        //RIGHT DYNAMOMETER
        [Display(Name = "Right Position 1 Trial 1")]
        public decimal? DynamometerRightPos1Trial1 { get; set; }
        
        [Display(Name = "Right Position 1 Trial 2")]
        public decimal? DynamometerRightPos1Trial2 { get; set; }
        
        [Display(Name = "Right Position 1 Trial 3")]
        public decimal? DynamometerRightPos1Trial3 { get; set; }
        
        [Display(Name = "Right Position 1 Average")]
        public decimal? DynamometerRightPos1Average { get; set; }

        [Display(Name = "Right Position 2 Trial 1")]
        public decimal? DynamometerRightPos2Trial1 { get; set; }
        
        [Display(Name = "Right Position 2 Trial 2")]
        public decimal? DynamometerRightPos2Trial2 { get; set; }
        
        [Display(Name = "Right Position 2 Trial 3")]
        public decimal? DynamometerRightPos2Trial3 { get; set; }
        
        [Display(Name = "Right Position 2 Average")]
        public decimal? DynamometerRightPos2Average { get; set; }

        [Display(Name = "Right Position 3 Trial 1")]
        public decimal? DynamometerRightPos3Trial1 { get; set; }
        
        [Display(Name = "Right Position 3 Trial 2")]
        public decimal? DynamometerRightPos3Trial2 { get; set; }
        
        [Display(Name = "Right Position 3 Trial 3")]
        public decimal? DynamometerRightPos3Trial3 { get; set; }
        
        [Display(Name = "Right Position 3 Average")]
        public decimal? DynamometerRightPos3Average { get; set; }

        [Display(Name = "Right Position 4 Trial 1")]
        public decimal? DynamometerRightPos4Trial1 { get; set; }
        
        [Display(Name = "Right Position 4 Trial 2")]
        public decimal? DynamometerRightPos4Trial2 { get; set; }
        
        [Display(Name = "Right Position 4 Trial 3")]
        public decimal? DynamometerRightPos4Trial3 { get; set; }
        
        [Display(Name = "Right Position 4 Average")]
        public decimal? DynamometerRightPos4Average { get; set; }

        [Display(Name = "Right Position 5 Trial 1")]
        public decimal? DynamometerRightPos5Trial1 { get; set; }
        
        [Display(Name = "Right Position 5 Trial 2")]
        public decimal? DynamometerRightPos5Trial2 { get; set; }
        
        [Display(Name = "Right Position 5 Trial 3")]
        public decimal? DynamometerRightPos5Trial3 { get; set; }
        
        [Display(Name = "Right Position 5 Average")]
        public decimal? DynamometerRightPos5Average { get; set; }

        [Display(Name = "Right 2-Point Trial 1")]
        public decimal? DynamometerRight2PointTrial1 { get; set; }
        
        [Display(Name = "Right 2-Point Trial 2")]
        public decimal? DynamometerRight2PointTrial2 { get; set; }
        
        [Display(Name = "Right 2-Point Trial 3")]
        public decimal? DynamometerRight2PointTrial3 { get; set; }
        
        [Display(Name = "Right 2-Point Average")]
        public decimal? DynamometerRight2PointAverage { get; set; }

        [Display(Name = "Right Lateral Trial 1")]
        public decimal? DynamometerRightLateralTrial1 { get; set; }
        
        [Display(Name = "Right Lateral Trial 2")]
        public decimal? DynamometerRightLateralTrial2 { get; set; }
        
        [Display(Name = "Right Lateral Trial 3")]
        public decimal? DynamometerRightLateralTrial3 { get; set; }
        
        [Display(Name = "Right Lateral Average")]
        public decimal? DynamometerRightLateralAverage { get; set; }

        [Display(Name = "Right 3-Point Trial 1")]
        public decimal? DynamometerRight3PointTrial1 { get; set; }
        
        [Display(Name = "Right 3-Point Trial 2")]
        public decimal? DynamometerRight3PointTrial2 { get; set; }
        
        [Display(Name = "Right 3-Point Trial 3")]
        public decimal? DynamometerRight3PointTrial3 { get; set; }
        
        [Display(Name = "Right 3-Point Average")]
        public decimal? DynamometerRight3PointAverage { get; set; }

        //LEFT DYNAMOMETER
        [Display(Name = "Left Position 1 Trial 1")]
        public decimal? DynamometerLeftPos1Trial1 { get; set; }
        
        [Display(Name = "Left Position 1 Trial 2")]
        public decimal? DynamometerLeftPos1Trial2 { get; set; }
        
        [Display(Name = "Left Position 1 Trial 3")]
        public decimal? DynamometerLeftPos1Trial3 { get; set; }
        
        [Display(Name = "Left Position 1 Average")]
        public decimal? DynamometerLeftPos1Average { get; set; }

        [Display(Name = "Left Position 2 Trial 1")]
        public decimal? DynamometerLeftPos2Trial1 { get; set; }
        
        [Display(Name = "Left Position 2 Trial 2")]
        public decimal? DynamometerLeftPos2Trial2 { get; set; }
        
        [Display(Name = "Left Position 2 Trial 3")]
        public decimal? DynamometerLeftPos2Trial3 { get; set; }
        
        [Display(Name = "Left Position 2 Average")]
        public decimal? DynamometerLeftPos2Average { get; set; }

        [Display(Name = "Left Position 3 Trial 1")]
        public decimal? DynamometerLeftPos3Trial1 { get; set; }
        
        [Display(Name = "Left Position 3 Trial 2")]
        public decimal? DynamometerLeftPos3Trial2 { get; set; }
        
        [Display(Name = "Left Position 3 Trial 3")]
        public decimal? DynamometerLeftPos3Trial3 { get; set; }
        
        [Display(Name = "Left Position 3 Average")]
        public decimal? DynamometerLeftPos3Average { get; set; }

        [Display(Name = "Left Position 4 Trial 1")]
        public decimal? DynamometerLeftPos4Trial1 { get; set; }
        
        [Display(Name = "Left Position 4 Trial 2")]
        public decimal? DynamometerLeftPos4Trial2 { get; set; }
        
        [Display(Name = "Left Position 4 Trial 3")]
        public decimal? DynamometerLeftPos4Trial3 { get; set; }
        
        [Display(Name = "Left Position 4 Average")]
        public decimal? DynamometerLeftPos4Average { get; set; }

        [Display(Name = "Left Position 5 Trial 1")]
        public decimal? DynamometerLeftPos5Trial1 { get; set; }
        
        [Display(Name = "Left Position 5 Trial 2")]
        public decimal? DynamometerLeftPos5Trial2 { get; set; }
        
        [Display(Name = "Left Position 5 Trial 3")]
        public decimal? DynamometerLeftPos5Trial3 { get; set; }
        
        [Display(Name = "Left Position 5 Average")]
        public decimal? DynamometerLeftPos5Average { get; set; }

        [Display(Name = "Left 2-Point Trial 1")]
        public decimal? DynamometerLeft2PointTrial1 { get; set; }
        
        [Display(Name = "Left 2-Point Trial 2")]
        public decimal? DynamometerLeft2PointTrial2 { get; set; }
        
        [Display(Name = "Left 2-Point Trial 3")]
        public decimal? DynamometerLeft2PointTrial3 { get; set; }
        
        [Display(Name = "Left 2-Point Average")]
        public decimal? DynamometerLeft2PointAverage { get; set; }

        [Display(Name = "Left Lateral Trial 1")]
        public decimal? DynamometerLeftLateralTrial1 { get; set; }
        
        [Display(Name = "Left Lateral Trial 2")]
        public decimal? DynamometerLeftLateralTrial2 { get; set; }
        
        [Display(Name = "Left Lateral Trial 3")]
        public decimal? DynamometerLeftLateralTrial3 { get; set; }
        
        [Display(Name = "Left Lateral Average")]
        public decimal? DynamometerLeftLateralAverage { get; set; }

        [Display(Name = "Left 3-Point Trial 1")]
        public decimal? DynamometerLeft3PointTrial1 { get; set; }
        
        [Display(Name = "Left 3-Point Trial 2")]
        public decimal? DynamometerLeft3PointTrial2 { get; set; }
        
        [Display(Name = "Left 3-Point Trial 3")]
        public decimal? DynamometerLeft3PointTrial3 { get; set; }
        
        [Display(Name = "Left 3-Point Average")]
        public decimal? DynamometerLeft3PointAverage { get; set; }

        [Display(Name = "Rapid Exchange")]
        public bool RapidExchange { get; set; }
        
        [Display(Name = "Submaximal Effort")]
        public bool SubmaximalEffort { get; set; }
        
        [Display(Name = "Strength Comments")]
        public string StrengthTestingComments { get; set; }

        // Discrimination
        [Display(Name = "Discrimination Thumb Radial Right")]
        public string DiscriminationThumbRadialRight { get; set; }
        
        [Display(Name = "Discrimination Thumb Radial Left")]
        public string DiscriminationThumbRadialLeft { get; set; }
        
        [Display(Name = "Discrimination Thumb Ulnar Right")]
        public string DiscriminationThumbUlnarRight { get; set; }
        
        [Display(Name = "Discrimination Thumb Ulnar Left")]
        public string DiscriminationThumbUlnarLeft { get; set; }

        [Display(Name = "Discrimination Index Radial Right")]
        public string DiscriminationIndexRadialRight { get; set; }
        
        [Display(Name = "Discrimination Index Radial Left")]
        public string DiscriminationIndexRadialLeft { get; set; }
        
        [Display(Name = "Discrimination Index Ulnar Right")]
        public string DiscriminationIndexUlnarRight { get; set; }
        
        [Display(Name = "Discrimination Index Ulnar Left")]
        public string DiscriminationIndexUlnarLeft { get; set; }

        [Display(Name = "Discrimination Middle Radial Right")]
        public string DiscriminationMiddleRadialRight { get; set; }
        
        [Display(Name = "Discrimination Middle Radial Left")]
        public string DiscriminationMiddleRadialLeft { get; set; }
        
        [Display(Name = "Discrimination Middle Ulnar Right")]
        public string DiscriminationMiddleUlnarRight { get; set; }
        
        [Display(Name = "Discrimination Middle Ulnar Left")]
        public string DiscriminationMiddleUlnarLeft { get; set; }

        [Display(Name = "Discrimination Ring Radial Right")]
        public string DiscriminationRingRadialRight { get; set; }
        
        [Display(Name = "Discrimination Ring Radial Left")]
        public string DiscriminationRingRadialLeft { get; set; }
        
        [Display(Name = "Discrimination Ring Ulnar Right")]
        public string DiscriminationRingUlnarRight { get; set; }
        
        [Display(Name = "Discrimination Ring Ulnar Left")]
        public string DiscriminationRingUlnarLeft { get; set; }

        [Display(Name = "Discrimination Small Radial Right")]
        public string DiscriminationSmallRadialRight { get; set; }
        
        [Display(Name = "Discrimination Small Radial Left")]
        public string DiscriminationSmallRadialLeft { get; set; }
        
        [Display(Name = "Discrimination Small Ulnar Right")]
        public string DiscriminationSmallUlnarRight { get; set; }
        
        [Display(Name = "Discrimination Small Ulnar Left")]
        public string DiscriminationSmallUlnarLeft { get; set; }

        [Display(Name = "Discrimination Palmar Radial Right")]
        public string DiscriminationPalmarRadialRight { get; set; }
        
        [Display(Name = "Discrimination Palmar Radial Left")]
        public string DiscriminationPalmarRadialLeft { get; set; }
        
        [Display(Name = "Discrimination Palmar Ulnar Right")]
        public string DiscriminationPalmarUlnarRight { get; set; }
        
        [Display(Name = "Discrimination Palmar Ulnar Left")]
        public string DiscriminationPalmarUlnarLeft { get; set; }

        [Display(Name = "Discrimination Dorsal Radial Right")]
        public string DiscriminationDorsalRadialRight { get; set; }
        
        [Display(Name = "Discrimination Dorsal Radial Left")]
        public string DiscriminationDorsalRadialLeft { get; set; }
        
        [Display(Name = "Discrimination Dorsal Ulnar Right")]
        public string DiscriminationDorsalUlnarRight { get; set; }
        
        [Display(Name = "Discrimination Dorsal Ulnar Left")]
        public string DiscriminationDorsalUlnarLeft { get; set; }

        // Monofilament
        [Display(Name = "Monofilament Thumb Radial Right")]
        public string MonofilamentThumbRadialRight { get; set; }
        
        [Display(Name = "Monofilament Thumb Radial Left")]
        public string MonofilamentThumbRadialLeft { get; set; }
        
        [Display(Name = "Monofilament Thumb Ulnar Right")]
        public string MonofilamentThumbUlnarRight { get; set; }
        
        [Display(Name = "Monofilament Thumb Ulnar Left")]
        public string MonofilamentThumbUlnarLeft { get; set; }

        [Display(Name = "Monofilament Index Radial Right")]
        public string MonofilamentIndexRadialRight { get; set; }
        
        [Display(Name = "Monofilament Index Radial Left")]
        public string MonofilamentIndexRadialLeft { get; set; }
        
        [Display(Name = "Monofilament Index Ulnar Right")]
        public string MonofilamentIndexUlnarRight { get; set; }
        
        [Display(Name = "Monofilament Index Ulnar Left")]
        public string MonofilamentIndexUlnarLeft { get; set; }

        [Display(Name = "Monofilament Middle Radial Right")]
        public string MonofilamentMiddleRadialRight { get; set; }
        
        [Display(Name = "Monofilament Middle Radial Left")]
        public string MonofilamentMiddleRadialLeft { get; set; }
        
        [Display(Name = "Monofilament Middle Ulnar Right")]
        public string MonofilamentMiddleUlnarRight { get; set; }
        
        [Display(Name = "Monofilament Middle Ulnar Left")]
        public string MonofilamentMiddleUlnarLeft { get; set; }

        [Display(Name = "Monofilament Ring Radial Right")]
        public string MonofilamentRingRadialRight { get; set; }
        
        [Display(Name = "Monofilament Ring Radial Left")]
        public string MonofilamentRingRadialLeft { get; set; }
        
        [Display(Name = "Monofilament Ring Ulnar Right")]
        public string MonofilamentRingUlnarRight { get; set; }
        
        [Display(Name = "Monofilament Ring Ulnar Left")]
        public string MonofilamentRingUlnarLeft { get; set; }

        [Display(Name = "Monofilament Small Radial Right")]
        public string MonofilamentSmallRadialRight { get; set; }
        
        [Display(Name = "Monofilament Small Radial Left")]
        public string MonofilamentSmallRadialLeft { get; set; }
        
        [Display(Name = "Monofilament Small Ulnar Right")]
        public string MonofilamentSmallUlnarRight { get; set; }
        
        [Display(Name = "Monofilament Small Ulnar Left")]
        public string MonofilamentSmallUlnarLeft { get; set; }

        [Display(Name = "Monofilament Palmar Radial Right")]
        public string MonofilamentPalmarRadialRight { get; set; }
        
        [Display(Name = "Monofilament Palmar Radial Left")]
        public string MonofilamentPalmarRadialLeft { get; set; }
        
        [Display(Name = "Monofilament Palmar Ulnar Right")]
        public string MonofilamentPalmarUlnarRight { get; set; }
        
        [Display(Name = "Monofilament Palmar Ulnar Left")]
        public string MonofilamentPalmarUlnarLeft { get; set; }

        [Display(Name = "Monofilament Dorsal Radial Right")]
        public string MonofilamentDorsalRadialRight { get; set; }
        
        [Display(Name = "Monofilament Dorsal Radial Left")]
        public string MonofilamentDorsalRadialLeft { get; set; }
        
        [Display(Name = "Monofilament Dorsal Ulnar Right")]
        public string MonofilamentDorsalUlnarRight { get; set; }
        
        [Display(Name = "Monofilament Dorsal Ulnar Left")]
        public string MonofilamentDorsalUlnarLeft { get; set; }


        //Begin By Kamran Ahamd for CLIN-2074 on 10/27        
        [Display(Name = "Radial Light Touch Right")]
        public string HandNerveRadialLightTouchRight { get; set; }
        
        [Display(Name = "Radial Light Touch Left")]
        public string HandNerveRadialLightTouchLeft { get; set; }
        
        [Display(Name = "Radial Deep Pressure Right")]
        public string HandNerveRadialDeepPressureRight { get; set; }
        
        [Display(Name = "Radial Deep Pressure Left")]
        public string HandNerveRadialDeepPressureLeft { get; set; }
        
        [Display(Name = "Radial Pin Prick Right")]
        public string HandNerveRadialPinPrickRight { get; set; }
        
        [Display(Name = "Radial Pin Prick Left")]
        public string HandNerveRadialPinPrickLeft { get; set; }
        
        [Display(Name = "Radial Temperature Right")]
        public string HandNerveRadialTemperatureRight { get; set; }
        
        [Display(Name = "Radial Temperature Left")]
        public string HandNerveRadialTemperatureLeft { get; set; }

        [Display(Name = "Median Light Touch Right")]
        public string HandNerveMedianLightTouchRight { get; set; }
        
        [Display(Name = "Median Light Touch Left")]
        public string HandNerveMedianLightTouchLeft { get; set; }
        
        [Display(Name = "Median Deep Pressure Right")]
        public string HandNerveMedianDeepPressureRight { get; set; }
        
        [Display(Name = "Median Deep Pressure Left")]
        public string HandNerveMedianDeepPressureLeft { get; set; }
        
        [Display(Name = "Median Pin Prick Right")]
        public string HandNerveMedianPinPrickRight { get; set; }
        
        [Display(Name = "Median Pin Prick Left")]
        public string HandNerveMedianPinPrickLeft { get; set; }
        
        [Display(Name = "Median Temperature Right")]
        public string HandNerveMedianTemperatureRight { get; set; }
        
        [Display(Name = "Median Temperature Left")]
        public string HandNerveMedianTemperatureLeft { get; set; }

        [Display(Name = "Ulnar Light Touch Right")]
        public string HandNerveUlnarLightTouchRight { get; set; }
        
        [Display(Name = "Ulnar Light Touch Left")]
        public string HandNerveUlnarLightTouchLeft { get; set; }
        
        [Display(Name = "Ulnar Deep Pressure Right")]
        public string HandNerveUlnarDeepPressureRight { get; set; }
        
        [Display(Name = "Ulnar Deep Pressure Left")]
        public string HandNerveUlnarDeepPressureLeft { get; set; }
        
        [Display(Name = "Ulnar Pin Prick Right")]
        public string HandNerveUlnarPinPrickRight { get; set; }
        
        [Display(Name = "Ulnar Pin Prick Left")]
        public string HandNerveUlnarPinPrickLeft { get; set; }
        
        [Display(Name = "Ulnar Temperature Right")]
        public string HandNerveUlnarTemperatureRight { get; set; }
        
        [Display(Name = "Ulnar Temperature Left")]
        public string HandNerveUlnarTemperatureLeft { get; set; }
        //End By Kamran Ahamd for CLIN-2074 on 10/27

        [Display(Name = "Sensibility Comments")]
        public string SensitivityComments { get; set; }

        #region Computed Nerve Text Properties

        /// <summary>
        /// Computed properties for displaying nerve values using DisplayValueOnlySpan
        /// These replace the need for DisplayNerveValue HTML helper
        /// </summary>

        // Radial Nerve Text Properties
        public string HandNerveRadialLightTouchRightText => GetNerveValueText(HandNerveRadialLightTouchRight);
        public string HandNerveRadialLightTouchLeftText => GetNerveValueText(HandNerveRadialLightTouchLeft);
        public string HandNerveRadialDeepPressureRightText => GetNerveValueText(HandNerveRadialDeepPressureRight);
        public string HandNerveRadialDeepPressureLeftText => GetNerveValueText(HandNerveRadialDeepPressureLeft);
        public string HandNerveRadialPinPrickRightText => GetNerveValueText(HandNerveRadialPinPrickRight);
        public string HandNerveRadialPinPrickLeftText => GetNerveValueText(HandNerveRadialPinPrickLeft);
        public string HandNerveRadialTemperatureRightText => GetNerveValueText(HandNerveRadialTemperatureRight);
        public string HandNerveRadialTemperatureLeftText => GetNerveValueText(HandNerveRadialTemperatureLeft);

        // Median Nerve Text Properties
        public string HandNerveMedianLightTouchRightText => GetNerveValueText(HandNerveMedianLightTouchRight);
        public string HandNerveMedianLightTouchLeftText => GetNerveValueText(HandNerveMedianLightTouchLeft);
        public string HandNerveMedianDeepPressureRightText => GetNerveValueText(HandNerveMedianDeepPressureRight);
        public string HandNerveMedianDeepPressureLeftText => GetNerveValueText(HandNerveMedianDeepPressureLeft);
        public string HandNerveMedianPinPrickRightText => GetNerveValueText(HandNerveMedianPinPrickRight);
        public string HandNerveMedianPinPrickLeftText => GetNerveValueText(HandNerveMedianPinPrickLeft);
        public string HandNerveMedianTemperatureRightText => GetNerveValueText(HandNerveMedianTemperatureRight);
        public string HandNerveMedianTemperatureLeftText => GetNerveValueText(HandNerveMedianTemperatureLeft);

        // Ulnar Nerve Text Properties
        public string HandNerveUlnarLightTouchRightText => GetNerveValueText(HandNerveUlnarLightTouchRight);
        public string HandNerveUlnarLightTouchLeftText => GetNerveValueText(HandNerveUlnarLightTouchLeft);
        public string HandNerveUlnarDeepPressureRightText => GetNerveValueText(HandNerveUlnarDeepPressureRight);
        public string HandNerveUlnarDeepPressureLeftText => GetNerveValueText(HandNerveUlnarDeepPressureLeft);
        public string HandNerveUlnarPinPrickRightText => GetNerveValueText(HandNerveUlnarPinPrickRight);
        public string HandNerveUlnarPinPrickLeftText => GetNerveValueText(HandNerveUlnarPinPrickLeft);
        public string HandNerveUlnarTemperatureRightText => GetNerveValueText(HandNerveUlnarTemperatureRight);
        public string HandNerveUlnarTemperatureLeftText => GetNerveValueText(HandNerveUlnarTemperatureLeft);

        /// <summary>
        /// Helper method for nerve value text conversion
        /// Mimics the DisplayNerveValue helper: i=Intact, d=Diminished, a=Absent
        /// </summary>
        private static string GetNerveValueText(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return string.Empty;

            return value.ToLower() switch
            {
                "i" => "Intact",
                "d" => "Diminished",
                "a" => "Absent",
                _ => value
            };
        }

        #endregion

        #endregion


        #region HAND: EDEMA & SPECIAL TESTS

        [Display(Name = "Edema Unit")]
        public string EdemaUnit { get; set; }
        public string EdemaDisplayUnit 
        {
            get
            {
                return EdemaUnit.ToLower() switch
                {
                    "cm" => "(cm)",
                    "in" => "(in)",
                    _ => "N/A"
                };
            }
        }
        public string EdemaHeaderDisplayUnit
        {
            get
            {
                return EdemaUnit.ToLower() switch
                {
                    "cm" => "Centimeters",
                    "in" => "Inches",
                    _ => "N/A"
                };
            }
        }
        
        [Display(Name = "Metacarpal Phalanges Right")]
        public float? MetacarpalPhalangesRight { get; set; }
        
        [Display(Name = "Metacarpal Phalanges Left")]
        public float? MetacarpalPhalangesLeft { get; set; }
        
        [Display(Name = "Metacarpal Phalanges Difference")]
        public float? MetacarpalPhalangesDifference { get; set; }
        
        // Right Hand Edema Measurements
        [Display(Name = "P1 Index Right")]
        public float? EdemaP1IndexRight { get; set; }
        
        [Display(Name = "P1 Middle Right")]
        public float? EdemaP1MiddleRight { get; set; }
        
        [Display(Name = "P1 Ring Right")]
        public float? EdemaP1RingRight { get; set; }
        
        [Display(Name = "P1 Small Right")]
        public float? EdemaP1SmallRight { get; set; }
        
        [Display(Name = "P1 Thumb Right")]
        public float? EdemaP1ThumbRight { get; set; }
        
        [Display(Name = "PIP Index Right")]
        public float? EdemaPIPIndexRight { get; set; }
        
        [Display(Name = "PIP Middle Right")]
        public float? EdemaPIPMiddleRight { get; set; }
        
        [Display(Name = "PIP Ring Right")]
        public float? EdemaPIPRingRight { get; set; }
        
        [Display(Name = "PIP Small Right")]
        public float? EdemaPIPSmallRight { get; set; }
        
        [Display(Name = "IPJ Thumb Right")]
        public float? EdemaIPJThumbRight { get; set; }
        
        [Display(Name = "P2 Index Right")]
        public float? EdemaP2IndexRight { get; set; }
        
        [Display(Name = "P2 Middle Right")]
        public float? EdemaP2MiddleRight { get; set; }
        
        [Display(Name = "P2 Ring Right")]
        public float? EdemaP2RingRight { get; set; }
        
        [Display(Name = "P2 Small Right")]
        public float? EdemaP2SmallRight { get; set; }
        
        [Display(Name = "P2 Thumb Right")]
        public float? EdemaP2ThumbRight { get; set; }
        
        [Display(Name = "DIP Index Right")]
        public float? EdemaDIPIndexRight { get; set; }
        
        [Display(Name = "DIP Middle Right")]
        public float? EdemaDIPMiddleRight { get; set; }
        
        [Display(Name = "DIP Ring Right")]
        public float? EdemaDIPRingRight { get; set; }
        
        [Display(Name = "DIP Small Right")]
        public float? EdemaDIPSmallRight { get; set; }
        
        [Display(Name = "P3 Index Right")]
        public float? EdemaP3IndexRight { get; set; }
        
        [Display(Name = "P3 Middle Right")]
        public float? EdemaP3MiddleRight { get; set; }
        
        [Display(Name = "P3 Ring Right")]
        public float? EdemaP3RingRight { get; set; }
        
        [Display(Name = "P3 Small Right")]
        public float? EdemaP3SmallRight { get; set; }
        
        // Left Hand Edema Measurements
        [Display(Name = "P1 Index Left")]
        public float? EdemaP1IndexLeft { get; set; }
        
        [Display(Name = "P1 Middle Left")]
        public float? EdemaP1MiddleLeft { get; set; }
        
        [Display(Name = "P1 Ring Left")]
        public float? EdemaP1RingLeft { get; set; }
        
        [Display(Name = "P1 Small Left")]
        public float? EdemaP1SmallLeft { get; set; }
        
        [Display(Name = "P1 Thumb Left")]
        public float? EdemaP1ThumbLeft { get; set; }
        
        [Display(Name = "PIP Index Left")]
        public float? EdemaPIPIndexLeft { get; set; }
        
        [Display(Name = "PIP Middle Left")]
        public float? EdemaPIPMiddleLeft { get; set; }
        
        [Display(Name = "PIP Ring Left")]
        public float? EdemaPIPRingLeft { get; set; }
        
        [Display(Name = "PIP Small Left")]
        public float? EdemaPIPSmallLeft { get; set; }
        
        [Display(Name = "IPJ Thumb Left")]
        public float? EdemaIPJThumbLeft { get; set; }
        
        [Display(Name = "P2 Index Left")]
        public float? EdemaP2IndexLeft { get; set; }
        
        [Display(Name = "P2 Middle Left")]
        public float? EdemaP2MiddleLeft { get; set; }
        
        [Display(Name = "P2 Ring Left")]
        public float? EdemaP2RingLeft { get; set; }
        
        [Display(Name = "P2 Small Left")]
        public float? EdemaP2SmallLeft { get; set; }
        
        [Display(Name = "P2 Thumb Left")]
        public float? EdemaP2ThumbLeft { get; set; }
        
        [Display(Name = "DIP Index Left")]
        public float? EdemaDIPIndexLeft { get; set; }
        
        [Display(Name = "DIP Middle Left")]
        public float? EdemaDIPMiddleLeft { get; set; }
        
        [Display(Name = "DIP Ring Left")]
        public float? EdemaDIPRingLeft { get; set; }
        
        [Display(Name = "DIP Small Left")]
        public float? EdemaDIPSmallLeft { get; set; }
        
        [Display(Name = "P3 Index Left")]
        public float? EdemaP3IndexLeft { get; set; }
        
        [Display(Name = "P3 Middle Left")]
        public float? EdemaP3MiddleLeft { get; set; }
        
        [Display(Name = "P3 Ring Left")]
        public float? EdemaP3RingLeft { get; set; }
        
        [Display(Name = "P3 Small Left")]
        public float? EdemaP3SmallLeft { get; set; }

        [Display(Name = "Volumetric Displacement Right")]
        public float? VolumetricDisplacementRight { get; set; }
        
        [Display(Name = "Volumetric Displacement Left")]
        public float? VolumetricDisplacementLeft { get; set; }
        
        [Display(Name = "Volumetric Displacement Difference")]
        public float? VolumetricDisplacementDifference { get; set; }
        
        [Display(Name = "Dexterity/Coordination Test Results")]
        public string DexterityCoordinationTestResults { get; set; }

        [Display(Name = "Special Tests")]
        public List<SpecialTestModel> SpecialTests { get; set; }

        #endregion

        /// <summary>
        /// Gets the range of motion view model for hand-specific range of motion data
        /// Note: Hand documents use a specialized range of motion structure different from the shared RangeOfMotionViewModel
        /// This implementation returns null as Hand documents handle their range of motion display differently
        /// </summary>
        public RangeOfMotionViewModel RangeOfMotion => null;

        /// <summary>
        /// Gets the associated joints view model for displaying joint screening information
        /// </summary>
        public AssociatedJointsViewModel AssociatedJointsViewModel
        {
            get
            {
                return new AssociatedJointsViewModel
                {
                    AssociatedJoints = AssociatedJoints ?? new List<AssociatedJointModel>(),
                    ScreeningComments = ScreeningComments,
                    Observations = Observations,
                    Palpation = Palpation,
                    JointDisplayName = "hand"
                };
            }
        }

        public HandDocumentModel()
        {
            #region HAND: OVERVIEW
            AssociatedJoints = new List<AssociatedJointModel>();
            ScreeningComments = string.Empty;
            Observations = string.Empty;
            Palpation = string.Empty;
            #endregion


            #region HAND: RANGE OF MOTION

            #endregion

            #region HAND: STRENGTH & SENSITIVITY

            DiscriminationThumbRadialRight = string.Empty;
            DiscriminationThumbRadialLeft = string.Empty;
            DiscriminationThumbUlnarRight = string.Empty;
            DiscriminationThumbUlnarLeft = string.Empty;

            DiscriminationIndexRadialRight = string.Empty;
            DiscriminationIndexRadialLeft = string.Empty;
            DiscriminationIndexUlnarRight = string.Empty;
            DiscriminationIndexUlnarLeft = string.Empty;

            DiscriminationMiddleRadialRight = string.Empty;
            DiscriminationMiddleRadialLeft = string.Empty;
            DiscriminationMiddleUlnarRight = string.Empty;
            DiscriminationMiddleUlnarLeft = string.Empty;

            DiscriminationRingRadialRight = string.Empty;
            DiscriminationRingRadialLeft = string.Empty;
            DiscriminationRingUlnarRight = string.Empty;
            DiscriminationRingUlnarLeft = string.Empty;

            DiscriminationSmallRadialRight = string.Empty;
            DiscriminationSmallRadialLeft = string.Empty;
            DiscriminationSmallUlnarRight = string.Empty;
            DiscriminationSmallUlnarLeft = string.Empty;

            DiscriminationPalmarRadialRight = string.Empty;
            DiscriminationPalmarRadialLeft = string.Empty;
            DiscriminationPalmarUlnarRight = string.Empty;
            DiscriminationPalmarUlnarLeft = string.Empty;

            DiscriminationDorsalRadialRight = string.Empty;
            DiscriminationDorsalRadialLeft = string.Empty;
            DiscriminationDorsalUlnarRight = string.Empty;
            DiscriminationDorsalUlnarLeft = string.Empty;

            // Monofilament
            MonofilamentThumbRadialRight = string.Empty;
            MonofilamentThumbRadialLeft = string.Empty;
            MonofilamentThumbUlnarRight = string.Empty;
            MonofilamentThumbUlnarLeft = string.Empty;

            MonofilamentIndexRadialRight = string.Empty;
            MonofilamentIndexRadialLeft = string.Empty;
            MonofilamentIndexUlnarRight = string.Empty;
            MonofilamentIndexUlnarLeft = string.Empty;

            MonofilamentMiddleRadialRight = string.Empty;
            MonofilamentMiddleRadialLeft = string.Empty;
            MonofilamentMiddleUlnarRight = string.Empty;
            MonofilamentMiddleUlnarLeft = string.Empty;

            MonofilamentRingRadialRight = string.Empty;
            MonofilamentRingRadialLeft = string.Empty;
            MonofilamentRingUlnarRight = string.Empty;
            MonofilamentRingUlnarLeft = string.Empty;

            MonofilamentSmallRadialRight = string.Empty;
            MonofilamentSmallRadialLeft = string.Empty;
            MonofilamentSmallUlnarRight = string.Empty;
            MonofilamentSmallUlnarLeft = string.Empty;

            MonofilamentPalmarRadialRight = string.Empty;
            MonofilamentPalmarRadialLeft = string.Empty;
            MonofilamentPalmarUlnarRight = string.Empty;
            MonofilamentPalmarUlnarLeft = string.Empty;

            MonofilamentDorsalRadialRight = string.Empty;
            MonofilamentDorsalRadialLeft = string.Empty;
            MonofilamentDorsalUlnarRight = string.Empty;
            MonofilamentDorsalUlnarLeft = string.Empty;

            //Begin By Kamran Ahamd for CLIN-2074 on 10/27        
            HandNerveRadialLightTouchRight = string.Empty;
            HandNerveRadialLightTouchLeft = string.Empty;
            HandNerveRadialDeepPressureRight = string.Empty;
            HandNerveRadialDeepPressureLeft = string.Empty;
            HandNerveRadialPinPrickRight = string.Empty;
            HandNerveRadialPinPrickLeft = string.Empty;
            HandNerveRadialTemperatureRight = string.Empty;
            HandNerveRadialTemperatureLeft = string.Empty;

            HandNerveMedianLightTouchRight = string.Empty;
            HandNerveMedianLightTouchLeft = string.Empty;
            HandNerveMedianDeepPressureRight = string.Empty;
            HandNerveMedianDeepPressureLeft = string.Empty;
            HandNerveMedianPinPrickRight = string.Empty;
            HandNerveMedianPinPrickLeft = string.Empty;
            HandNerveMedianTemperatureRight = string.Empty;
            HandNerveMedianTemperatureLeft = string.Empty;

            HandNerveUlnarLightTouchRight = string.Empty;
            HandNerveUlnarLightTouchLeft = string.Empty;
            HandNerveUlnarDeepPressureRight = string.Empty;
            HandNerveUlnarDeepPressureLeft = string.Empty;
            HandNerveUlnarPinPrickRight = string.Empty;
            HandNerveUlnarPinPrickLeft = string.Empty;
            HandNerveUlnarTemperatureRight = string.Empty;
            HandNerveUlnarTemperatureLeft = string.Empty;
            //End By Kamran Ahamd for CLIN-2074 on 10/27

            SensitivityComments = string.Empty;
            StrengthTestingComments = string.Empty;

            #endregion


            #region HAND: EDEMA & SPECIAL TESTS

            EdemaUnit = string.Empty;
            DexterityCoordinationTestResults = string.Empty;
            SpecialTests = new List<SpecialTestModel>();
            #endregion

        }
    }

    public class AssociatedJointModel
    {
        public int? AssociatedJointId { get; set; }
        public int? ParentInstanceId { get; set; }
        public int? AssociatedJointCode { get; set; }
        public string AssociatedJointText { get; set; }
        public int? ScreeningResult { get; set; }
        public string ScreeningResultText { get; set; }
    }

    public class SpecialTestModel
    {
        public int? SpecialTestId { get; set; }
        public int? ParentInstanceId { get; set; }
        public int? SpecialTestCode { get; set; }
        public string SpecialTestText { get; set; }
        public int? PositiveTest { get; set; }
        public int? NegativeTest { get; set; }

    }
}
