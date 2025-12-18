using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;

public partial class DocumentViewers_AudiometryExamDocumentViewer : DocumentViewer<AudiometryExamDocument>
{

    #region Overrides

    public override void RenderViewer()
    {
        BindLabels();

        if (!CurrentFacility.Settings.HasSetting("PrintAllQuestions"))
        {
            HideAnswers();
        }
    }

    #endregion

    #region Private Methods

    private void BindLabels()
    {
        ///========================================
        ///General Section
        ///========================================
        lblTestDate.Text = Document.TestDate.HasValue ? Document.TestDate.Value.ToShortDateString() : string.Empty;
        lblPatientAge.Text = Document.PatientAge.HasValue ? Document.PatientAge.Value.ToString() : string.Empty;
        lblAudiometerName.Text = Document.AudiometerName;
        lblExaminer.Text = Document.ExaminerName;
        lblCaohcNumber.Text = Document.CaohcNumber.HasValue ? Document.CaohcNumber.Value.ToString() : string.Empty;
        lblTestType.Text = Document.TestType;
        lblSTSOccured.Text = Document.ShiftOccurred.GetValueOrDefault() ? "Yes" : "No";
        lblOshaRecordableShift.Text = Document.OshaRecordableShift.GetValueOrDefault() ? "Yes" : "No";
        lblOshaRecordableShiftOverride.Text = Document.OshaRecordableShiftOverride.GetValueOrDefault() ? "Yes" : "No";
        lblOshaRecordableShiftOverrideReason.Text = Document.OverrideReason;
        lblEarBaselineForLabel.Visible = false;
        lblEarBaselineFor.Visible = false;

        if (Document.TestType != "") 
        {
            if (Document.TestType.ToUpper() == "BASELINE" || Document.TestType.ToUpper() == "REVISED BASELINE")
            {
                lblEarBaselineForLabel.Visible = true;
                lblEarBaselineFor.Visible = true;

                switch (Document.EarBaselineRevisedFor) {
                    case "L":
                        lblEarBaselineFor.Text = "Left";
                        break;
                    case "R":
                        lblEarBaselineFor.Text = "Right";
                        break;
                    case "B":
                        lblEarBaselineFor.Text = "Both";
                        break;
                    default:
                        lblEarBaselineFor.Text = string.Empty;
                        break;
                }

                if (Document.TestType.ToUpper() == "BASELINE")
                {
                    lblEarBaselineForLabel.Text = "Ear baseline for: ";
                }
                else if (Document.TestType.ToUpper() == "REVISED BASELINE")
                {
                    lblEarBaselineForLabel.Text = "Ear baseline revised for: ";
                }
            }
        }

        ///========================================
        ///hearing test results section
        ///========================================
        lblLeft500.Text = Document.Left500.GetValueOrDefault(0).ToString();
        lblLeft1000.Text = Document.Left1000.GetValueOrDefault(0).ToString();
        lblLeft2000.Text = Document.Left2000.GetValueOrDefault(0).ToString();
        lblLeft3000.Text = Document.Left3000.GetValueOrDefault(0).ToString();
        lblLeft4000.Text = Document.Left4000.GetValueOrDefault(0).ToString();
        lblLeft6000.Text = Document.Left6000.GetValueOrDefault(0).ToString();
        lblLeft8000.Text = Document.Left8000.GetValueOrDefault(0).ToString();
        lblRight500.Text = Document.Right500.GetValueOrDefault(0).ToString();
        lblRight1000.Text = Document.Right1000.GetValueOrDefault(0).ToString();
        lblRight2000.Text = Document.Right2000.GetValueOrDefault(0).ToString();
        lblRight3000.Text = Document.Right3000.GetValueOrDefault(0).ToString();
        lblRight4000.Text = Document.Right4000.GetValueOrDefault(0).ToString();
        lblRight6000.Text = Document.Right6000.GetValueOrDefault(0).ToString();
        lblRight8000.Text = Document.Right8000.GetValueOrDefault(0).ToString();

        lblBaselineLeft500.Text = Document.BaselineLeft500.GetValueOrDefault(0).ToString();
        lblBaselineLeft1000.Text = Document.BaselineLeft1000.GetValueOrDefault(0).ToString();
        lblBaselineLeft2000.Text = Document.BaselineLeft2000.GetValueOrDefault(0).ToString();
        lblBaselineLeft3000.Text = Document.BaselineLeft3000.GetValueOrDefault(0).ToString();
        lblBaselineLeft4000.Text = Document.BaselineLeft4000.GetValueOrDefault(0).ToString();
        lblBaselineLeft6000.Text = Document.BaselineLeft6000.GetValueOrDefault(0).ToString();
        lblBaselineLeft8000.Text = Document.BaselineLeft8000.GetValueOrDefault(0).ToString();
        lblBaselineRight500.Text = Document.BaselineRight500.GetValueOrDefault(0).ToString();
        lblBaselineRight1000.Text = Document.BaselineRight1000.GetValueOrDefault(0).ToString();
        lblBaselineRight2000.Text = Document.BaselineRight2000.GetValueOrDefault(0).ToString();
        lblBaselineRight3000.Text = Document.BaselineRight3000.GetValueOrDefault(0).ToString();
        lblBaselineRight4000.Text = Document.BaselineRight4000.GetValueOrDefault(0).ToString();
        lblBaselineRight6000.Text = Document.BaselineRight6000.GetValueOrDefault(0).ToString();
        lblBaselineRight8000.Text = Document.BaselineRight8000.GetValueOrDefault(0).ToString();

        lblLeftActualShift.Text = Document.ShiftLeftActual.GetValueOrDefault(0).ToString("#.##");
        lblRightActualShift.Text = Document.ShiftRightActual.GetValueOrDefault(0).ToString("#.##");
        lblLeftAgeCorrectedShift.Text = Document.ShiftAgeCorrectedLeft.GetValueOrDefault(0).ToString("#.##");
        lblRightAgeCorrectedShift.Text = Document.ShiftAgeCorrectedRight.GetValueOrDefault(0).ToString("#.##");
        lblLeftBaselineAge.Text = Document.BaselineLeftAge.GetValueOrDefault().ToString();
        lblRightBaselineAge.Text = Document.BaselineRightAge.GetValueOrDefault().ToString();

        ///========================================
        ///Analysis Section
        ///========================================
        lblLeft500Current.Text = Document.Left500.GetValueOrDefault(0).ToString();
        lblLeft1000Current.Text = Document.Left1000.GetValueOrDefault(0).ToString();
        lblLeft2000Current.Text = Document.Left2000.GetValueOrDefault(0).ToString();
        lblLeft3000Current.Text = Document.Left3000.GetValueOrDefault(0).ToString();
        lblLeft4000Current.Text = Document.Left4000.GetValueOrDefault(0).ToString();
        lblLeft6000Current.Text = Document.Left6000.GetValueOrDefault(0).ToString();
        lblLeft8000Current.Text = Document.Left8000.GetValueOrDefault(0).ToString();
        lblRight500Current.Text = Document.Right500.GetValueOrDefault(0).ToString();
        lblRight1000Current.Text = Document.Right1000.GetValueOrDefault(0).ToString();
        lblRight2000Current.Text = Document.Right2000.GetValueOrDefault(0).ToString();
        lblRight3000Current.Text = Document.Right3000.GetValueOrDefault(0).ToString();
        lblRight4000Current.Text = Document.Right4000.GetValueOrDefault(0).ToString();
        lblRight6000Current.Text = Document.Right6000.GetValueOrDefault(0).ToString();
        lblRight8000Current.Text = Document.Right8000.GetValueOrDefault(0).ToString();

        lblLeft500Baseline.Text = Document.BaselineLeft500.GetValueOrDefault(0).ToString();
        lblLeft1000Baseline.Text = Document.BaselineLeft1000.GetValueOrDefault(0).ToString();
        lblLeft2000Baseline.Text = Document.BaselineLeft2000.GetValueOrDefault(0).ToString();
        lblLeft3000Baseline.Text = Document.BaselineLeft3000.GetValueOrDefault(0).ToString();
        lblLeft4000Baseline.Text = Document.BaselineLeft4000.GetValueOrDefault(0).ToString();
        lblLeft6000Baseline.Text = Document.BaselineLeft6000.GetValueOrDefault(0).ToString();
        lblLeft8000Baseline.Text = Document.BaselineLeft8000.GetValueOrDefault(0).ToString();
        lblRight500Baseline.Text = Document.BaselineRight500.GetValueOrDefault(0).ToString();
        lblRight1000Baseline.Text = Document.BaselineRight1000.GetValueOrDefault(0).ToString();
        lblRight2000Baseline.Text = Document.BaselineRight2000.GetValueOrDefault(0).ToString();
        lblRight3000Baseline.Text = Document.BaselineRight3000.GetValueOrDefault(0).ToString();
        lblRight4000Baseline.Text = Document.BaselineRight4000.GetValueOrDefault(0).ToString();
        lblRight6000Baseline.Text = Document.BaselineRight6000.GetValueOrDefault(0).ToString();
        lblRight8000Baseline.Text = Document.BaselineRight8000.GetValueOrDefault(0).ToString();

        lblLeft500Shift.Text = Document.ShiftLeft500.GetValueOrDefault(0).ToString();
        lblLeft1000Shift.Text = Document.ShiftLeft1000.GetValueOrDefault(0).ToString();
        lblLeft2000Shift.Text = Document.ShiftLeft2000.GetValueOrDefault(0).ToString();
        lblLeft3000Shift.Text = Document.ShiftLeft3000.GetValueOrDefault(0).ToString();
        lblLeft4000Shift.Text = Document.ShiftLeft4000.GetValueOrDefault(0).ToString();
        lblLeft6000Shift.Text = Document.ShiftLeft6000.GetValueOrDefault(0).ToString();
        lblLeft8000Shift.Text = Document.ShiftLeft8000.GetValueOrDefault(0).ToString();
        lblRight500Shift.Text = Document.ShiftRight500.GetValueOrDefault(0).ToString();
        lblRight1000Shift.Text = Document.ShiftRight1000.GetValueOrDefault(0).ToString();
        lblRight2000Shift.Text = Document.ShiftRight2000.GetValueOrDefault(0).ToString();
        lblRight3000Shift.Text = Document.ShiftRight3000.GetValueOrDefault(0).ToString();
        lblRight4000Shift.Text = Document.ShiftRight4000.GetValueOrDefault(0).ToString();
        lblRight6000Shift.Text = Document.ShiftRight6000.GetValueOrDefault(0).ToString();
        lblRight8000Shift.Text = Document.ShiftRight8000.GetValueOrDefault(0).ToString();

        lblLeftSpeechCurrent.Text = Document.SpeechLeft.GetValueOrDefault(0).ToString("#.##");
        lblRightSpeechCurrent.Text = Document.SpeechRight.GetValueOrDefault(0).ToString("#.##");
        lblLeft2k4kCurrent.Text = Document.TwoKfourKLeft.GetValueOrDefault(0).ToString("#.##");
        lblRight2k4kCurrent.Text = Document.TwoKfourKRight.GetValueOrDefault(0).ToString("#.##");
        lblLeftHighFreqCurrent.Text = Document.HighFreqLeft.GetValueOrDefault(0).ToString("#.##");
        lblRightHighFreqCurrent.Text = Document.HighFreqRight.GetValueOrDefault(0).ToString("#.##");

        lblLeftSpeechBaseline.Text = Document.SpeechBaselineLeft.GetValueOrDefault(0).ToString("#.##");
        lblRightSpeechBaseline.Text = Document.SpeechBaselineRight.GetValueOrDefault(0).ToString("#.##");
        lblLeft2k4kBaseline.Text = Document.TwoKfourKBaselineLeft.GetValueOrDefault(0).ToString("#.##");
        lblRight2k4kBaseline.Text = Document.TwoKfourKBaselineRight.GetValueOrDefault(0).ToString("#.##");
        lblLeftHighFreqBaseline.Text = Document.HighFreqBaselineLeft.GetValueOrDefault(0).ToString("#.##");
        lblRightHighFreqBaseline.Text = Document.HighFreqBaselineRight.GetValueOrDefault(0).ToString("#.##");

        lblLeftSpeechShift.Text = Document.SpeechShiftsLeft.GetValueOrDefault(0).ToString("#.##");
        lblRightSpeechShift.Text = Document.SpeechShiftsRight.GetValueOrDefault(0).ToString("#.##");
        lblLeft2k4kShift.Text = Document.TwoKfourKShiftsLeft.GetValueOrDefault(0).ToString("#.##");
        lblRight2k4kShift.Text = Document.TwoKfourKShiftsRight.GetValueOrDefault(0).ToString("#.##");
        lblLeftHighFreqShift.Text = Document.HighFreqShiftsLeft.GetValueOrDefault(0).ToString("#.##");
        lblRightHighFreqShift.Text = Document.HighFreqShiftsRight.GetValueOrDefault(0).ToString("#.##");

        lblSpeechClassificationLeft.Text = Document.SpeechClassificationLeft;
        lblSpeechClassificationRight.Text = Document.SpeechClassificationLeft;

        lblHighFreqClassificationLeft.Text = Document.HighFreqClassificationLeft;
        lblHighFreqClassificationRight.Text = Document.HighFreqClassificationRight;

        lblLeftSTSShift.Text = Document.ShiftLeftActual.GetValueOrDefault(0).ToString("#.##");
        lblRightSTSShift.Text = Document.ShiftRightActual.GetValueOrDefault(0).ToString("#.##");

        lblAsymmetry.Text = Document.Asymmetry;
        lblReferral.Text = Document.Referral;
        lblPBI.Text = Document.Pbi.GetValueOrDefault(0).ToString("#.##");

        

        


        ///========================================
        ///Reference Section
        ///========================================        
        lblAcousticCalibrationDate.Text = (Document.AcousticCalibrationDate.HasValue ? Document.AcousticCalibrationDate.Value.ToShortDateString() : string.Empty);
        lblExhaustCalibrationDate.Text = (Document.ExhaustCalibrationDate.HasValue ? Document.ExhaustCalibrationDate.Value.ToShortDateString() : string.Empty);
        
        lblReadingDate.Text = (Document.ReadingDate.HasValue ? Document.ReadingDate.Value.ToShortDateString() : string.Empty);
        lblSoundReading.Text = Document.SoundReading;
        lblCheckedBy.Text = Document.CheckedBy;

        //TODO LOOKUP
        
        lblResultCode.Text = Document.Result;
        lblNextDueDate.Text = (Document.NextDue.HasValue ? Document.NextDue.Value.ToShortDateString() : string.Empty);
       
    }

    // Logic for hiding fields and empty sections
    private void HideAnswers()
    {
        // General Section
        tdTestDate.Visible = Document.TestDate.HasValue;
        tdPatientAge.Visible = Document.PatientAge.HasValue;
        tdAudiometerName.Visible = Document.AudiometerName.HasValue();
        tdExaminer.Visible = (Document.Examiner.HasValue && Document.Examiner.Value != 0);
        tdCaohcNumber.Visible = Document.CaohcNumber.HasValue;
        divGeneral.Visible = (tdTestDate.Visible || tdPatientAge.Visible || tdAudiometerName.Visible || tdExaminer.Visible || tdCaohcNumber.Visible || lblTestType.Visible || lblEarBaselineForLabel.Visible || lblSTSOccured.Visible || lblOshaRecordableShiftOverride.Text == "Yes" || lblEarBaselineForLabel.Visible);
        tdOverrideReasonLabel.Visible = Document.OshaRecordableShiftOverride.HasValue;    // base the label on truth of override or nullity of reason?

        // Hearing Test Results Section
        // Analysis Section
        //      unsure what to do in these sections

        // Reference Section
        trAcousticCalibrationDate.Visible = Document.AcousticCalibrationDate.HasValue;
        trExhaustCalibrationDate.Visible = Document.ExhaustCalibrationDate.HasValue;
        trReadingDate.Visible = Document.ReadingDate.HasValue;
        trSoundReading.Visible = Document.SoundReading.HasValue();
        trCheckedBy.Visible = Document.CheckedBy.HasValue();
        trResultCode.Visible = Document.Result.HasValue();
        trNextDueDate.Visible = Document.NextDue.HasValue;
        divReference.Visible = (trAcousticCalibrationDate.Visible || trExhaustCalibrationDate.Visible || trReadingDate.Visible || trSoundReading.Visible || trCheckedBy.Visible || trResultCode.Visible || trNextDueDate.Visible);



    }

    #endregion

}
