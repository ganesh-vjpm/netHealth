using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.ExtensionMethods;
using NetHealth.EHR.Domain.Constants;

public partial class DocumentViewers_BergBalanceTestDocumentViewer : DocumentViewer<BergBalanceTestDocument>
{

    string radio_checked = "~/images/radio_checked.gif";

    #region overrides

    public override void RenderViewer()
    {
        BindLabels();
        HideAnswers();
    }

    #endregion

    #region Private Methods

    private void BindLabels()
    {
        lblOverallScore.Text = Document.BergBalanceTestManualScore.ToString();
        lblTotalScore.Text = Document.BergBalanceTestScore.ToString();


        // Question 1 - Sitting to Standing
        if (Document.SittingToStanding == 4)
        {
            lblSittingToStanding.Text = Document.SittingToStandingText == null ?
           FormatAnswer(Document.SittingToStanding, "Able to stand without using hands and stabilize independently") :
           FormatAnswer(Document.SittingToStanding, BergBalanceTestConstants.QUESTION1_ANSWER4);
        }
        else if (Document.SittingToStanding == 3)
        {
            lblSittingToStanding.Text = Document.SittingToStandingText == null ?
            FormatAnswer(Document.SittingToStanding, "Able to stand independently using hands") :
            FormatAnswer(Document.SittingToStanding, BergBalanceTestConstants.QUESTION1_ANSWER3);
        }
        else if (Document.SittingToStanding == 2)
        {
            lblSittingToStanding.Text = Document.SittingToStandingText == null ?
            FormatAnswer(Document.SittingToStanding, "Able to stand after using hands after several tries") :
            FormatAnswer(Document.SittingToStanding, BergBalanceTestConstants.QUESTION1_ANSWER2);
        }
        else if (Document.SittingToStanding == 1)
        {
            lblSittingToStanding.Text = Document.SittingToStandingText == null ?
            FormatAnswer(Document.SittingToStanding, "Needs minimal aid to stand 30 seconds unsupported") :
            FormatAnswer(Document.SittingToStanding, BergBalanceTestConstants.QUESTION1_ANSWER1);
        }
        else if (Document.SittingToStanding == 0)
        {
            lblSittingToStanding.Text = Document.SittingToStandingText == null ?
            FormatAnswer(Document.SittingToStanding, "Needs moderate or maximum assist to stand") :
            FormatAnswer(Document.SittingToStanding, BergBalanceTestConstants.QUESTION1_ANSWER0);
        }

        // Question 2 - Standing Unsupported
        if (Document.StandingUnsupported == 4)
        {
            lblStandingUnsupported.Text = Document.StandingUnsupportedText == null ?
            FormatAnswer(Document.StandingUnsupported, "Able to stand safely 2 minutes") :
            FormatAnswer(Document.StandingUnsupported, BergBalanceTestConstants.QUESTION2_ANSWER4);
        }
        else if (Document.StandingUnsupported == 3)
        {
            lblStandingUnsupported.Text = Document.StandingUnsupportedText == null ?
            FormatAnswer(Document.StandingUnsupported, "Able to stand 2 minutes with supervision") :
            FormatAnswer(Document.StandingUnsupported, BergBalanceTestConstants.QUESTION2_ANSWER3);
        }
        else if (Document.StandingUnsupported == 2)
        {
            lblStandingUnsupported.Text = Document.StandingUnsupportedText == null ?
            FormatAnswer(Document.StandingUnsupported, "Able to stand 30 seconds unsupported") :
            FormatAnswer(Document.StandingUnsupported, BergBalanceTestConstants.QUESTION2_ANSWER2);
        }
        else if (Document.StandingUnsupported == 1)
        {
            lblStandingUnsupported.Text = Document.StandingUnsupportedText == null ?
            FormatAnswer(Document.StandingUnsupported, "Needs several tries to stand 30 seconds unsupported") :
            FormatAnswer(Document.StandingUnsupported, BergBalanceTestConstants.QUESTION2_ANSWER1);
        }
        else if (Document.StandingUnsupported == 0)
        {
            lblStandingUnsupported.Text = Document.StandingUnsupportedText == null ?
            FormatAnswer(Document.StandingUnsupported, "Unable to stand 30 seconds unsupported") :
            FormatAnswer(Document.StandingUnsupported, BergBalanceTestConstants.QUESTION2_ANSWER0);
        }

        // Question 3 - Sitting with Back Unsupported but Feet Supported on the Floor or on a Stool
        if (Document.SittingBackUnsupportedFeetSupported == 4)
        {
            lblSittingBackUnsupportedFeetSupported.Text = Document.SittingBackUnsupportedFeetSupportedText == null ?
            FormatAnswer(Document.SittingBackUnsupportedFeetSupported, "Able to sit safely and securely for 2 minutes") :
            FormatAnswer(Document.SittingBackUnsupportedFeetSupported, BergBalanceTestConstants.QUESTION3_ANSWER4);

        }
        else if (Document.SittingBackUnsupportedFeetSupported == 3)
        {
            lblSittingBackUnsupportedFeetSupported.Text = Document.SittingBackUnsupportedFeetSupportedText == null ?
            FormatAnswer(Document.SittingBackUnsupportedFeetSupported, "Able to sit 2 minutes under supervision") :
            FormatAnswer(Document.SittingBackUnsupportedFeetSupported, BergBalanceTestConstants.QUESTION3_ANSWER3);
        }
        else if (Document.SittingBackUnsupportedFeetSupported == 2)
        {
            lblSittingBackUnsupportedFeetSupported.Text = Document.SittingBackUnsupportedFeetSupportedText == null ?
            FormatAnswer(Document.SittingBackUnsupportedFeetSupported, "Able to sit 30 seconds") :
            FormatAnswer(Document.SittingBackUnsupportedFeetSupported, BergBalanceTestConstants.QUESTION3_ANSWER2);
        }
        else if (Document.SittingBackUnsupportedFeetSupported == 1)
        {
            lblSittingBackUnsupportedFeetSupported.Text = Document.SittingBackUnsupportedFeetSupportedText == null ?
            FormatAnswer(Document.SittingBackUnsupportedFeetSupported, "Able to sit 10 seconds") :
            FormatAnswer(Document.SittingBackUnsupportedFeetSupported, BergBalanceTestConstants.QUESTION3_ANSWER1);
        }
        else if (Document.SittingBackUnsupportedFeetSupported == 0)
        {
            lblSittingBackUnsupportedFeetSupported.Text = Document.SittingBackUnsupportedFeetSupportedText == null ?
            FormatAnswer(Document.SittingBackUnsupportedFeetSupported, "Unable to sit without support 10 seconds") :
            FormatAnswer(Document.SittingBackUnsupportedFeetSupported, BergBalanceTestConstants.QUESTION3_ANSWER0);
        }

        // Question 4 - Standing to Sitting
        if (Document.StandingToSitting == 4)
        {
            lblStandingToSitting.Text = Document.StandingToSittingText == null ?
            FormatAnswer(Document.StandingToSitting, "Sits safely with minimal use of hands") :
            FormatAnswer(Document.StandingToSitting, BergBalanceTestConstants.QUESTION4_ANSWER4);
        }
        else if (Document.StandingToSitting == 3)
        {
            lblStandingToSitting.Text = Document.StandingToSittingText == null ?
            FormatAnswer(Document.StandingToSitting, "Controls descent by using hands") :
            FormatAnswer(Document.StandingToSitting, BergBalanceTestConstants.QUESTION4_ANSWER3);
        }
        else if (Document.StandingToSitting == 2)
        {
            lblStandingToSitting.Text = Document.StandingToSittingText == null ?
            FormatAnswer(Document.StandingToSitting, "Uses back of legs against chair to control descent") :
            FormatAnswer(Document.StandingToSitting, BergBalanceTestConstants.QUESTION4_ANSWER2);
        }
        else if (Document.StandingToSitting == 1)
        {
            lblStandingToSitting.Text = Document.StandingToSittingText == null ?
            FormatAnswer(Document.StandingToSitting, "Sits independently but has uncontrolled descent") :
            FormatAnswer(Document.StandingToSitting, BergBalanceTestConstants.QUESTION4_ANSWER1);
        }
        else if (Document.StandingToSitting == 0)
        {
            lblStandingToSitting.Text = Document.StandingToSittingText == null ?
            FormatAnswer(Document.StandingToSitting, "Needs assistance to sit") :
            FormatAnswer(Document.StandingToSitting, BergBalanceTestConstants.QUESTION4_ANSWER0);
        }


        // Question 5 - Transfers
        if (Document.Transfers == 4)
        {
            lblTransfers.Text = Document.TransfersText == null ?
            FormatAnswer(Document.Transfers, "Able to transfer with minor use of hands") :
            FormatAnswer(Document.Transfers, BergBalanceTestConstants.QUESTION5_ANSWER4);
        }
        else if (Document.Transfers == 3)
        {
            lblTransfers.Text = Document.TransfersText == null ?
            FormatAnswer(Document.Transfers, "Able to transfer safely definite need of hands") :
            FormatAnswer(Document.Transfers, BergBalanceTestConstants.QUESTION5_ANSWER3);
        }
        else if (Document.Transfers == 2)
        {
            lblTransfers.Text = Document.TransfersText == null ?
            FormatAnswer(Document.Transfers, "Able to transfer with verbal cueing and/or supervision") :
            FormatAnswer(Document.Transfers, BergBalanceTestConstants.QUESTION5_ANSWER2);
        }
        else if (Document.Transfers == 1)
        {
            lblTransfers.Text = Document.TransfersText == null ?
            FormatAnswer(Document.Transfers, "Needs one person to assist") :
            FormatAnswer(Document.Transfers, BergBalanceTestConstants.QUESTION5_ANSWER1);
        }
        else if (Document.Transfers == 0)
        {
            lblTransfers.Text = Document.TransfersText == null ?
            FormatAnswer(Document.Transfers, "Needs 2 people to assist or supervise to be safe") :
            FormatAnswer(Document.Transfers, BergBalanceTestConstants.QUESTION5_ANSWER0);
        }

        // Question 6 - Standing Unsupported with Eyes Closed
        if (Document.StandingUnsupportedEyesClosed == 4)
        {
            lblStandingUnsupportedEyesClosed.Text = Document.StandingUnsupportedEyesClosedText == null ?
            FormatAnswer(Document.StandingUnsupportedEyesClosed, "Able to stand 10 seconds safely") :
            FormatAnswer(Document.StandingUnsupportedEyesClosed, BergBalanceTestConstants.QUESTION6_ANSWER4);
        }
        else if (Document.StandingUnsupportedEyesClosed == 3)
        {
            lblStandingUnsupportedEyesClosed.Text = Document.StandingUnsupportedEyesClosedText == null ?
            FormatAnswer(Document.StandingUnsupportedEyesClosed, "Able to stand 10 seconds with supervision") :
            FormatAnswer(Document.StandingUnsupportedEyesClosed, BergBalanceTestConstants.QUESTION6_ANSWER3);
        }
        else if (Document.StandingUnsupportedEyesClosed == 2)
        {
            lblStandingUnsupportedEyesClosed.Text = Document.StandingUnsupportedEyesClosedText == null ?
            FormatAnswer(Document.StandingUnsupportedEyesClosed, "Able to stand 3 seconds") :
            FormatAnswer(Document.StandingUnsupportedEyesClosed, BergBalanceTestConstants.QUESTION6_ANSWER2);
        }
        else if (Document.StandingUnsupportedEyesClosed == 1)
        {
            lblStandingUnsupportedEyesClosed.Text = Document.StandingUnsupportedEyesClosedText == null ?
            FormatAnswer(Document.StandingUnsupportedEyesClosed, "Unable to keep eyes closed 3 seconds but stays steady") :
            FormatAnswer(Document.StandingUnsupportedEyesClosed, BergBalanceTestConstants.QUESTION6_ANSWER1);
        }
        else if (Document.StandingUnsupportedEyesClosed == 0)
        {
            lblStandingUnsupportedEyesClosed.Text = Document.StandingUnsupportedEyesClosedText == null ?
            FormatAnswer(Document.StandingUnsupportedEyesClosed, "Needs help to keep from falling") :
            FormatAnswer(Document.StandingUnsupportedEyesClosed, BergBalanceTestConstants.QUESTION6_ANSWER0);
        }


        // Question 7 - Standing Unsupported with Feet Together
        if (Document.StandingUnsupportedFeetTogether == 4)
        {
            lblStandingUnsupportedFeetTogether.Text = Document.StandingUnsupportedFeetTogetherText == null ?
            FormatAnswer(Document.StandingUnsupportedFeetTogether, "Able to place feet together independently and stand 1 minute safely") :
            FormatAnswer(Document.StandingUnsupportedFeetTogether, BergBalanceTestConstants.QUESTION7_ANSWER4);

        }
        else if (Document.StandingUnsupportedFeetTogether == 3)
        {
            lblStandingUnsupportedFeetTogether.Text = Document.StandingUnsupportedFeetTogetherText == null ?
            FormatAnswer(Document.StandingUnsupportedFeetTogether, "Able to place feet together independently and stand 1 minute with supervision") :
            FormatAnswer(Document.StandingUnsupportedFeetTogether, BergBalanceTestConstants.QUESTION7_ANSWER3);
        }
        else if (Document.StandingUnsupportedFeetTogether == 2)
        {
            lblStandingUnsupportedFeetTogether.Text = Document.StandingUnsupportedFeetTogetherText == null ?
            FormatAnswer(Document.StandingUnsupportedFeetTogether, "Able to place feet together independently and hold for 30 seconds") :
            FormatAnswer(Document.StandingUnsupportedFeetTogether, BergBalanceTestConstants.QUESTION7_ANSWER2);
        }
        else if (Document.StandingUnsupportedFeetTogether == 1)
        {
            lblStandingUnsupportedFeetTogether.Text = Document.StandingUnsupportedFeetTogetherText == null ?
            FormatAnswer(Document.StandingUnsupportedFeetTogether, "Needs help to attain position but able to stand 15 seconds feet together") :
            FormatAnswer(Document.StandingUnsupportedFeetTogether, BergBalanceTestConstants.QUESTION7_ANSWER1);
        }
        else if (Document.StandingUnsupportedFeetTogether == 0)
        {
            lblStandingUnsupportedFeetTogether.Text = Document.StandingUnsupportedFeetTogetherText == null ?
            FormatAnswer(Document.StandingUnsupportedFeetTogether, "Needs help to attain position and unable to hold for 15 seconds") :
            FormatAnswer(Document.StandingUnsupportedFeetTogether, BergBalanceTestConstants.QUESTION7_ANSWER0);
        }

        // Question 8 - Reaching Forward with Outstretched Arm while Standing
        if (Document.ReachingForwardOutstretchedArmStanding == 4)
        {
            lblReachingForwardOutstretchedArmStanding.Text = Document.ReachingForwardOutstretchedArmStandingText == null ?
            FormatAnswer(Document.ReachingForwardOutstretchedArmStanding, "Can reach forward confidently > 25 cm (10 in)") :
            FormatAnswer(Document.ReachingForwardOutstretchedArmStanding, BergBalanceTestConstants.QUESTION8_ANSWER4);
        }
        else if (Document.ReachingForwardOutstretchedArmStanding == 3)
        {
            lblReachingForwardOutstretchedArmStanding.Text = Document.ReachingForwardOutstretchedArmStandingText == null ?
            FormatAnswer(Document.ReachingForwardOutstretchedArmStanding, "Can reach forward 12.5 cm safely (5 in)") :
            FormatAnswer(Document.ReachingForwardOutstretchedArmStanding, BergBalanceTestConstants.QUESTION8_ANSWER3);
        }
        else if (Document.ReachingForwardOutstretchedArmStanding == 2)
        {
            lblReachingForwardOutstretchedArmStanding.Text = Document.ReachingForwardOutstretchedArmStandingText == null ?
            FormatAnswer(Document.ReachingForwardOutstretchedArmStanding, "Can reach forward >5 cm safely (2 in)") :
            FormatAnswer(Document.ReachingForwardOutstretchedArmStanding, BergBalanceTestConstants.QUESTION8_ANSWER2);
        }
        else if (Document.ReachingForwardOutstretchedArmStanding == 1)
        {
            lblReachingForwardOutstretchedArmStanding.Text = Document.ReachingForwardOutstretchedArmStandingText == null ?
            FormatAnswer(Document.ReachingForwardOutstretchedArmStanding, "Reaches forward but needs supervision") :
            FormatAnswer(Document.ReachingForwardOutstretchedArmStanding, BergBalanceTestConstants.QUESTION8_ANSWER1);
        }
        else if (Document.ReachingForwardOutstretchedArmStanding == 0)
        {
            lblReachingForwardOutstretchedArmStanding.Text = Document.ReachingForwardOutstretchedArmStandingText == null ?
            FormatAnswer(Document.ReachingForwardOutstretchedArmStanding, "Loses balance while trying/requires external support") :
            FormatAnswer(Document.ReachingForwardOutstretchedArmStanding, BergBalanceTestConstants.QUESTION8_ANSWER0);
        }

        // Question 9 - Pick up Object from the Floor from a Standing Position
        if (Document.PickUpObjectFromFloorStanding == 4)
        {
            lblPickUpObjectFromFloorStanding.Text = Document.PickUpObjectFromFloorStandingText == null ?
            FormatAnswer(Document.PickUpObjectFromFloorStanding, "Able to pick up slipper safely and easily") :
            FormatAnswer(Document.PickUpObjectFromFloorStanding, BergBalanceTestConstants.QUESTION9_ANSWER4);
        }
        else if (Document.PickUpObjectFromFloorStanding == 3)
        {
            lblPickUpObjectFromFloorStanding.Text = Document.PickUpObjectFromFloorStandingText == null ?
            FormatAnswer(Document.PickUpObjectFromFloorStanding, "Able to pick up slipper but needs supervision") :
            FormatAnswer(Document.PickUpObjectFromFloorStanding, BergBalanceTestConstants.QUESTION9_ANSWER3);
        }
        else if (Document.PickUpObjectFromFloorStanding == 2)
        {
            lblPickUpObjectFromFloorStanding.Text = Document.PickUpObjectFromFloorStandingText == null ?
            FormatAnswer(Document.PickUpObjectFromFloorStanding, "Unable to pick up but reaches 2-5 cm (1-2 inches) from slipper and keeps balance independently") :
            FormatAnswer(Document.PickUpObjectFromFloorStanding, BergBalanceTestConstants.QUESTION9_ANSWER2);
        }
        else if (Document.PickUpObjectFromFloorStanding == 1)
        {
            lblPickUpObjectFromFloorStanding.Text = Document.PickUpObjectFromFloorStandingText == null ?
            FormatAnswer(Document.PickUpObjectFromFloorStanding, "Unable to pick up and needs supervision while trying") :
            FormatAnswer(Document.PickUpObjectFromFloorStanding, BergBalanceTestConstants.QUESTION9_ANSWER1);
        }
        else if (Document.PickUpObjectFromFloorStanding == 0)
        {
            lblPickUpObjectFromFloorStanding.Text = Document.PickUpObjectFromFloorStandingText == null ?
            FormatAnswer(Document.PickUpObjectFromFloorStanding, "Unable to try/needs assist to keep from losing balance or falling") :
            FormatAnswer(Document.PickUpObjectFromFloorStanding, BergBalanceTestConstants.QUESTION9_ANSWER0);
        }

        // Quesiton 10 - Turning to Look Behind over Left Shoulder and Right Shoulder while Standing
        if (Document.TurningLookBehindLeftShoulder == 4)
        {
            lblTurningLookBehindLeftShoulder.Text = Document.TurningLookBehindLeftShoulderText == null ?
            FormatAnswer(Document.TurningLookBehindLeftShoulder, "Looks behind from both sides and weight shifts well") :
            FormatAnswer(Document.TurningLookBehindLeftShoulder, BergBalanceTestConstants.QUESTION10_ANSWER4);
        }
        else if (Document.TurningLookBehindLeftShoulder == 3)
        {
            lblTurningLookBehindLeftShoulder.Text = Document.TurningLookBehindLeftShoulderText == null ?
            FormatAnswer(Document.TurningLookBehindLeftShoulder, "Looks behind one side only, other side shows less weight shift") :
            FormatAnswer(Document.TurningLookBehindLeftShoulder, BergBalanceTestConstants.QUESTION10_ANSWER3);
        }
        else if (Document.TurningLookBehindLeftShoulder == 2)
        {
            lblTurningLookBehindLeftShoulder.Text = Document.TurningLookBehindLeftShoulderText == null ?
            FormatAnswer(Document.TurningLookBehindLeftShoulder, "Turns sideways only but maintains balance") :
            FormatAnswer(Document.TurningLookBehindLeftShoulder, BergBalanceTestConstants.QUESTION10_ANSWER2);
        }
        else if (Document.TurningLookBehindLeftShoulder == 1)
        {
            lblTurningLookBehindLeftShoulder.Text = Document.TurningLookBehindLeftShoulderText == null ?
            FormatAnswer(Document.TurningLookBehindLeftShoulder, "Needs supervision when turning") :
            FormatAnswer(Document.TurningLookBehindLeftShoulder, BergBalanceTestConstants.QUESTION10_ANSWER1);
        }
        else if (Document.TurningLookBehindLeftShoulder == 0)
        {
            lblTurningLookBehindLeftShoulder.Text = Document.TurningLookBehindLeftShoulderText == null ?
            FormatAnswer(Document.TurningLookBehindLeftShoulder, "Needs assist to keep from losing balance or falling") :
            FormatAnswer(Document.TurningLookBehindLeftShoulder, BergBalanceTestConstants.QUESTION10_ANSWER0);
        }


        // Question 11 - Turn 360 Degrees
        if (Document.Turn360Degrees == 4)
        {
            lblTurn360Degrees.Text = Document.Turn360DegreesText == null ?
            FormatAnswer(Document.Turn360Degrees, "Able to turn 360 degrees safely in 4 seconds or less") :
            FormatAnswer(Document.Turn360Degrees, BergBalanceTestConstants.QUESTION11_ANSWER4);
        }
        else if (Document.Turn360Degrees == 3)
        {
            lblTurn360Degrees.Text = Document.Turn360DegreesText == null ?
            FormatAnswer(Document.Turn360Degrees, "Able to turn 360 degrees safely one side only in 4 seconds or less") :
            FormatAnswer(Document.Turn360Degrees, BergBalanceTestConstants.QUESTION11_ANSWER3);
        }
        else if (Document.Turn360Degrees == 2)
        {
            lblTurn360Degrees.Text = Document.Turn360DegreesText == null ?
            FormatAnswer(Document.Turn360Degrees, "Able to turn 360 degrees safely but slowly") :
            FormatAnswer(Document.Turn360Degrees, BergBalanceTestConstants.QUESTION11_ANSWER2);
        }
        else if (Document.Turn360Degrees == 1)
        {
            lblTurn360Degrees.Text = Document.Turn360DegreesText == null ?
            FormatAnswer(Document.Turn360Degrees, "Needs close supervision or verbal cueing") :
            FormatAnswer(Document.Turn360Degrees, BergBalanceTestConstants.QUESTION11_ANSWER1);
        }
        else if (Document.Turn360Degrees == 0)
        {
            lblTurn360Degrees.Text = Document.Turn360DegreesText == null ?
            FormatAnswer(Document.Turn360Degrees, "Needs assistance while turning") :
            FormatAnswer(Document.Turn360Degrees, BergBalanceTestConstants.QUESTION11_ANSWER0);
        }

        // Question 12 - Placing Alternate Foot on Step or Stool while Standing Unsupported
        if (Document.PlacingAlternateFootStandingUnsupported == 4)
        {
            lblPlacingAlternateFootStandingUnsupported.Text = Document.PlacingAlternateFootStandingUnsupportedText == null ?
            FormatAnswer(Document.PlacingAlternateFootStandingUnsupported, "Able to stand independently and safely and complete 8 steps in 20 seconds") :
            FormatAnswer(Document.PlacingAlternateFootStandingUnsupported, BergBalanceTestConstants.QUESTION12_ANSWER4);
        }
        else if (Document.PlacingAlternateFootStandingUnsupported == 3)
        {
            lblPlacingAlternateFootStandingUnsupported.Text = Document.PlacingAlternateFootStandingUnsupportedText == null ?
            FormatAnswer(Document.PlacingAlternateFootStandingUnsupported, "Able to stand independently and complete 8 steps > 20 seconds") :
            FormatAnswer(Document.PlacingAlternateFootStandingUnsupported, BergBalanceTestConstants.QUESTION12_ANSWER3);
        }
        else if (Document.PlacingAlternateFootStandingUnsupported == 2)
        {
            lblPlacingAlternateFootStandingUnsupported.Text = Document.PlacingAlternateFootStandingUnsupportedText == null ?
            FormatAnswer(Document.PlacingAlternateFootStandingUnsupported, "Able to complete 4 steps without aid, with supervision") :
            FormatAnswer(Document.PlacingAlternateFootStandingUnsupported, BergBalanceTestConstants.QUESTION12_ANSWER2);
        }
        else if (Document.PlacingAlternateFootStandingUnsupported == 1)
        {
            lblPlacingAlternateFootStandingUnsupported.Text = Document.PlacingAlternateFootStandingUnsupportedText == null ?
            FormatAnswer(Document.PlacingAlternateFootStandingUnsupported, "Able to complete > 2 steps, needs minimal assist") :
            FormatAnswer(Document.PlacingAlternateFootStandingUnsupported, BergBalanceTestConstants.QUESTION12_ANSWER1);
        }
        else if (Document.PlacingAlternateFootStandingUnsupported == 0)
        {
            lblPlacingAlternateFootStandingUnsupported.Text = Document.PlacingAlternateFootStandingUnsupportedText == null ?
            FormatAnswer(Document.PlacingAlternateFootStandingUnsupported, "Needs assistance from falling/unstable to try") :
            FormatAnswer(Document.PlacingAlternateFootStandingUnsupported, BergBalanceTestConstants.QUESTION12_ANSWER0);
        }

        // Question 13 - Standing Unsupported One Foot in Front
        if (Document.StandingUnsupportedOneFoot == 4)
        {
            lblStandingUnsupportedOneFoot.Text = Document.StandingUnsupportedOneFootText == null ?
            FormatAnswer(Document.StandingUnsupportedOneFoot, "Able to place foot tandem independently and hold 30 seconds") :
            FormatAnswer(Document.StandingUnsupportedOneFoot, BergBalanceTestConstants.QUESTION13_ANSWER4);
        }
        else if (Document.StandingUnsupportedOneFoot == 3)
        {
            lblStandingUnsupportedOneFoot.Text = Document.StandingUnsupportedOneFootText == null ?
            FormatAnswer(Document.StandingUnsupportedOneFoot, "Able to place foot ahead of other independently and hold 30 seconds") :
            FormatAnswer(Document.StandingUnsupportedOneFoot, BergBalanceTestConstants.QUESTION13_ANSWER3);
        }
        else if (Document.StandingUnsupportedOneFoot == 2)
        {
            lblStandingUnsupportedOneFoot.Text = Document.StandingUnsupportedOneFootText == null ?
            FormatAnswer(Document.StandingUnsupportedOneFoot, "Able to take a small step independently and hold 30 seconds") :
            FormatAnswer(Document.StandingUnsupportedOneFoot, BergBalanceTestConstants.QUESTION13_ANSWER2);
        }
        else if (Document.StandingUnsupportedOneFoot == 1)
        {
            lblStandingUnsupportedOneFoot.Text = Document.StandingUnsupportedOneFootText == null ?
            FormatAnswer(Document.StandingUnsupportedOneFoot, "Needs help to step but can hold for 15 seconds") :
            FormatAnswer(Document.StandingUnsupportedOneFoot, BergBalanceTestConstants.QUESTION13_ANSWER1);
        }
        else if (Document.StandingUnsupportedOneFoot == 0)
        {
            lblStandingUnsupportedOneFoot.Text = Document.StandingUnsupportedOneFootText == null ?
            FormatAnswer(Document.StandingUnsupportedOneFoot, "Loses balance while stepping or standing") :
            FormatAnswer(Document.StandingUnsupportedOneFoot, BergBalanceTestConstants.QUESTION13_ANSWER0);
        }

        // Question 14 - Standing on one leg

        // NOTE!! - The string literals values for question 14 were intentionally left the same to protect historical documentation.  
        // This is a result of the work for CLIN-4077 
        if (Document.StandingOnOneLeg == 4)
        {
            lblStandingOnOneLeg.Text = Document.StandingOnOneLegText == null ?
            FormatAnswer(Document.StandingOnOneLeg, "Able to lift leg independently and hold > 10 seconds") :
            FormatAnswer(Document.StandingOnOneLeg, BergBalanceTestConstants.QUESTION14_ANSWER4);

        }
        else if (Document.StandingOnOneLeg == 3)
        {
            lblStandingOnOneLeg.Text = Document.StandingOnOneLegText == null ?
            FormatAnswer(Document.StandingOnOneLeg, "Able to lift leg independently and hold > 10 seconds") :
            FormatAnswer(Document.StandingOnOneLeg, BergBalanceTestConstants.QUESTION14_ANSWER3);
        }
        else if (Document.StandingOnOneLeg == 2)
        {
            lblStandingOnOneLeg.Text = Document.StandingOnOneLegText == null ?
            FormatAnswer(Document.StandingOnOneLeg, "Able to lift leg independently and hold > 10 seconds") :
            FormatAnswer(Document.StandingOnOneLeg, BergBalanceTestConstants.QUESTION14_ANSWER2);
        }
        else if (Document.StandingOnOneLeg == 1)
        {
            lblStandingOnOneLeg.Text = Document.StandingOnOneLegText == null ?
            FormatAnswer(Document.StandingOnOneLeg, "Able to lift leg independently and hold > 10 seconds") :
            FormatAnswer(Document.StandingOnOneLeg, BergBalanceTestConstants.QUESTION14_ANSWER1);
        }
        else if (Document.StandingOnOneLeg == 0)
        {
            lblStandingOnOneLeg.Text = Document.StandingOnOneLegText == null ?
            FormatAnswer(Document.StandingOnOneLeg, "Able to lift leg independently and hold > 10 seconds") :
            FormatAnswer(Document.StandingOnOneLeg, BergBalanceTestConstants.QUESTION14_ANSWER0);
        }

        lblBergBalanceScaleComments.Text = Formatting.ReplaceLineBreaksForHTML(Document.BergBalanceTestComments).Sanitize();
    }

    private void HideAnswers()
    {
        divWorksheet.Visible = Document.BergBalanceTestScore.HasValue;
        tblComments.Visible = Document.BergBalanceTestComments.HasValue();
    }

    private string FormatAnswer(int? value, string text)
    {
        return string.Format("({0}) {1}", value, text);
    }

    #endregion
}