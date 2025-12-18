using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplication.DocumentViewers
{
    public partial class SpeechLanguageEvaluationDocumentViewer : DocumentViewer<SpeechLanguageEvaluationDocument>
    {

        public override void RenderViewer()
        {
            FillAttributes();
        }

        public void FillAttributes()
        {
            List<DocumentViewerField> FieldPropertiesList = new List<DocumentViewerField>()
            {   //loading old Mech exam fields
                new BooleanDocumentViewerField
                {
                    TableRow = divOEUnremarkable,
                    Label = lblOEUnremarkable,
                    Data = Document.IsOralExamUnremarkable
                },
                new OptionListDocumentViewerField
                {
                    TableRow = divLabialROMStrCoord,
                    Label = lblLabialROMStrCoord,
                    Data = Document.LabialRomStrengthCoordination
                },

                new OptionListDocumentViewerField
                {
                    TableRow = divLingualROMStrCoord,
                    Label = lblLingualROMStrCoord,
                    Data = Document.LingualRomStrengthCoordination
                },

                new OptionListDocumentViewerField
                {
                    TableRow = divVelarROMStrCoord,
                    Label = lblVelarROMStrCoord,
                    Data = Document.VelarRomStrengthCoordination
                },
               
               new StringDocumentViewerField
                {
                    TableRow = divOralMechComments,
                    Label = lblOralMechComments,
                    Data = Document.OralExamComments.HasValue()?Document.OralExamComments:Document.OralMechComments
                },
           
             //New Oral Mech
            new BooleanDocumentViewerField
                {
                    TableRow = DtOralMechExamIsUnremarkable,
                    Label = lblOralMechExamIsUnremarkable,
                    Data = Document.OralExamUnRemarkable
                },
              new OptionListDocumentViewerField
                {
                    TableRow = trFacialSymmetry,
                    Label = lblFacialSymmetry,
                    Data = Document.FacialSymmetry
                },
                 new BooleanDocumentViewerField
                {
                    TableRow = trLabialIntact,
                    Label = lblLabialIntact,
                    Data = Document.LabialIntact
                },

                  new OptionListDocumentViewerField
                {
                    TableRow = trLabialRom,
                    Label = lblLabialRom,
                    Data = Document.LabialRom
                }, new OptionListDocumentViewerField
                {
                    TableRow = trLabialStrength,
                    Label = lblLabialStrength,
                    Data = Document.LabialStrength
                }, new OptionListDocumentViewerField
                {
                    TableRow = trLabialCoordination,
                    Label = lblLabialCoordination,
                    Data = Document.LabialCoordination
                },
                   new BooleanDocumentViewerField
                {
                    TableRow = trNaturalDentitionIntact,
                    Label = lblNaturalDentitionIntact,
                    Data = Document.NaturalDentitionIntact
                },

                   new OptionListDocumentViewerField
                {
                    TableRow = trNaturalDentition,
                    Label = lblNaturalDentiton,
                    Data = Document.NaturalDentition
                },
                   //Lingual
                new BooleanDocumentViewerField
                {
                    TableRow = trLingualIntact,
                    Label = lblLingualIntact,
                    Data = Document.LingualIntact
                },

                  new OptionListDocumentViewerField
                {
                    TableRow = trLingualRom,
                    Label = lblLingualRom,
                    Data = Document.LingualRom
                }, new OptionListDocumentViewerField
                {
                    TableRow = trLingualStrength,
                    Label = lblLingualStrength,
                    Data = Document.LingualStrength
                }, new OptionListDocumentViewerField
                {
                    TableRow = trLingualCoordination,
                    Label = lblLingualCoordination,
                    Data = Document.LingualCoordination
                },
                     //Velar
                new BooleanDocumentViewerField
                {
                    TableRow = trVelarFunctionIntact,
                    Label = lblVelarFunctionIntact,
                    Data = Document.VelarIntact
                },
                new OptionListDocumentViewerField
                {
                    TableRow = trVelarElevation,
                    Label = lblVelarElevation,
                    Data = Document.VelarElevation
                },
                     //VocalQuality
                new BooleanDocumentViewerField
                {
                    TableRow = trVocalQualityWFL,
                    Label = lblVocalQualityWFL,
                    Data = Document.VocalWFL
                },
                new OptionListDocumentViewerField
                {
                    TableRow = trVocalQuality,
                    Label = lblVocalQuality,
                    Data = Document.VocalQuality
                },


            //Motor Speech////
            new BooleanDocumentViewerField
            {
                TableRow = divIntelligibilityNormal,
                Label = lblIntelligibilityNormal,
                Data = Document.IsMotorSpeechExamInNormalLimits
            },

            new StringDocumentViewerField
            {
                TableRow = divRespirationWFL,
                Label = lblRespirationComments,
                Data = Document.RespirationWflComments
            },

            new BooleanDocumentViewerField
            {
                TableRow = divRespirationWFL,
                Label = lblRespirationWFL,
                Data = Document.RespirationWfl
            },

            new StringDocumentViewerField
            {
                TableRow = divPhonationWFL,
                Label = lblPhonationComments,
                Data = Document.PhonationWflComments
            },

            new BooleanDocumentViewerField
            {
                TableRow = divPhonationWFL,
                Label = lblPhonationWFL,
                Data = Document.PhonationWfl
            },

            new StringDocumentViewerField
            {
                TableRow = divResonanceWFL,
                Label = lblResonanceComments,
                Data = Document.ResonanceWflComments
            },

            new BooleanDocumentViewerField
            {
                TableRow = divResonanceWFL,
                Label = lblResonanceWFL,
                Data = Document.ResonanceWfl
            },

            new StringDocumentViewerField
            {
                TableRow = divArticulationWFL,
                Label = lblArticulationComments,
                Data = Document.ArticulationWflComments
            },

            new BooleanDocumentViewerField
            {
                TableRow = divArticulationWFL,
                Label = lblArticulationWFL,
                Data = Document.ArticulationWfl
            },

            new StringDocumentViewerField
            {
                TableRow = divProsodyWFL,
                Label = lblProsodyComments,
                Data = Document.ProsodyWflComments
            },

            new BooleanDocumentViewerField
            {
                TableRow = divProsodyWFL,
                Label = lblProsodyWFL,
                Data = Document.ProsodyWfl
            },

            new StringDocumentViewerField
            {
                TableRow = divSpeechIntelligibilityWFL,
                Label = lblSpeechIntelligibilityComments,
                Data = Document.SpeechIntelligibilityWflComments
            },

            new BooleanDocumentViewerField
            {
                TableRow = divSpeechIntelligibilityWFL,
                Label = lblSpeechIntelligibilityWFL,
                Data = Document.SpeechIntelligibilityWfl
            },
            
            new OptionListDocumentViewerField
            {
                TableRow = divDysarthriaType,
                Label = lblDysarthriaType,
                Data = Document.DysarthriaType
            },

            new StringDocumentViewerField
            {
                TableRow = divApraxiaCharacterizedBy,
                Label = lblApraxiaCharacterizedBy,
                Data = Document.ApraxiaComments
            },

            new BooleanDocumentViewerField
            {
                TableRow = divOralAgility,
                Label = lblOralAgility,
                Data = Document.OralAgilityDiadochokineticRates
            },
            new StringDocumentViewerField
            {
                TableRow = DtOralAgilityComments,
                Label = lblOralAgilityComments,
                Data = Document.OralAgilityComments
            },

            new StringDocumentViewerField
            {
                TableRow = divMotorSpeechExamComments,
                Label = lblMotorSpeechExamComments,
                Data = Document.MotorExamComments
            },


            new StringDocumentViewerField
            {
                TableRow = divVerbalExpressionWFL,
                Label = lblVerbalExpressionWFLComments,
                Data = Document.IsVerbalExpressionWflComments
            },

            new BooleanDocumentViewerField
            {
                TableRow = divVerbalExpressionWFL,
                Label = lblVerbalExpressionWFL,
                Data = Document.IsVerbalExpressionWfl
            },
            //Verbal
            new StringDocumentViewerField
            {
                TableRow = divExpressiveLanguageImpaimentRating,
                Label = lblExpressiveLanguageImpairmentRating,
                Data = Document.ExpressiveLanguageImpairmentRating
            },

            new OptionListDocumentViewerField
            {
                TableRow = divVerbalExpressionStrengths,
                Label = lblVerbalExpressionStrengths,
                Data = Document.VerbalExpressionStrengths
            },

            new OptionListDocumentViewerField
            {
                TableRow = divVerbalExpressionWeaknesses,
                Label = lblVerbalExpressionWeaknesses,
                Data = Document.VerbalExpressionWeaknesses
            },

            new StringDocumentViewerField
            {
                TableRow = divExpressivePointOfBreakdown,
                Label = lblExpressivePointOfBreakdown,
                Data = Document.ExpressiveLanguagePointOfBreakdown
            },

            new OptionListDocumentViewerField
            {
                TableRow = divParaphasicErrors,
                Label = lblParaphasicErrors,
                Data = Document.ParaphasicErrors
            },

            new StringDocumentViewerField
            {
                TableRow = divExpressiveResponseToCues,
                Label = lblExpressiveResponseToCuesComments,
                Data = Document.ExpressiveLanguageResponsiveToCuesComments
            },

            new BooleanDocumentViewerField
            {
                TableRow = divExpressiveResponseToCues,
                Label = lblExpressiveResponseToCues,
                Data = Document.ExpressiveLanguageResponsiveToCues
            },
               

            new StringDocumentViewerField
            {
                TableRow = divCommunicativeEffectiveness,
                Label = lblCommunicativeEffectiveness,
                Data = Document.CommunicativeEffectiveness
            },
            //Written

            new StringDocumentViewerField
            {
                TableRow = divWrittenExpressionWFL,
                Label = lblWrittenExpressionWFLComments,
                Data = Document.WrittenExpressionComments
            },

            new StringDocumentViewerField
            {
                TableRow = divWrittenExpressionWFL,
                Label = lblWrittenExpressionWFL,
                Data = Document.WrittenExpression
            },

             new StringDocumentViewerField
            {
                TableRow = DtWrittenImpairmentRating,
                Label = lblWrittenImpairmentRating,
                Data = Document.WrittenExpressiveLanguageImpairmentRating
            },
               new OptionListDocumentViewerField
            {
                TableRow = DtWrittenExpressionStrength,
                Label = lblWrittenExpressionStrength,
                Data = Document.WrittenExpressionStrengths
            },

            new OptionListDocumentViewerField
            {
                TableRow = DtWrittenExpressionWeakness,
                Label = lblWrittenExpressionWeakness,
                Data = Document.WrittenExpressionWeaknesses
            },
            new OptionListDocumentViewerField
            {
                TableRow = DtWrittenParaphasicErrors,
                Label = lblWrittenParaphasicErrors,
                Data = Document.WrittenParaphasicErrors
            },

            new StringDocumentViewerField
            {
                TableRow = DtWrittenResponsiveToCues,
                Label = lblWrittenResponsiveToCuesComments,
                Data = Document.WrittenResponsiveToCuesComments
            },

            new BooleanDocumentViewerField
            {
                TableRow = DtWrittenResponsiveToCues,
                Label = lblWrittenResponsiveToCues,
                Data = Document.WrittenResponsiveToCues
            },

            new StringDocumentViewerField
            {
                TableRow = divCommunicativeEffectiveness,
                Label = lblCommunicativeEffectiveness,
                Data = Document.CommunicativeEffectiveness
            },
            new StringDocumentViewerField
            {
                TableRow = DtWrittenCommunicationEffectiveness,
                Label = lblWrittenCommunicationEffectiveness,
                Data = Document.WrittenExpressionComments
            },
            new OptionListDocumentViewerField
            {
                TableRow = DtPrimaryMeansExpressiveCommunication,
                Label = lblPrimaryMeansExpressiveCommunication,
                Data = Document.PrimaryMeansExpressiveCommunication
            },
             new StringDocumentViewerField
            {
                TableRow = divExpressiveLanguageComments,
                Label = lblExpressiveLanguageComments,
                Data = Document.ExpressiveLanguageComments
            },
            
            //Auditory
            new BooleanDocumentViewerField
            {
                TableRow = divAuditoryComprehensionWFL,
                Label = lblAuditoryComprehensionWFL,
                Data = Document.IsAuditoryComprehensionWfl
            },

            new StringDocumentViewerField
            {
                TableRow = divReceptiveLanguageImpairmentRating,
                Label = lblReceptiveLanguageImpairmentRating,
                Data = Document.ReceptiveLanguageImpairmentRating
            },

            new OptionListDocumentViewerField
            {
                TableRow = divAuditoryCompStrengths,
                Label = lblAuditoryCompStrengths,
                Data = Document.AuditoryComprehensionStrengths
            },

            new OptionListDocumentViewerField
            {
                TableRow = divAuditoryCompWeaknesses,
                Label = lblAuditoryCompWeaknesses,
                Data = Document.AuditoryComprehensionWeaknesses
            },

            new StringDocumentViewerField
            {
                TableRow = divReceptivePointOfBreakdown,
                Label = lblReceptivePointOfBreakdown,
                Data = Document.ReceptiveLanguagePointOfBreakdown
            },

            new StringDocumentViewerField
            {
                TableRow = divReceptiveResponsiveToCues,
                Label = lblReceptiveResponseToCuesComments,
                Data = Document.ReceptiveLanguageResponsiveToCuesComments
            },

            new BooleanDocumentViewerField
            {
                TableRow = divReceptiveResponsiveToCues,
                Label = lblReceptiveResponsiveToCues,
                Data = Document.ReceptiveLanguageResponsiveToCues
            },

             new StringDocumentViewerField
            {
                TableRow = divReadingComprehension,
                Label = lblReadingComprehensionComments,
                Data = Document.ReadingComprehensionWflComments
            },

            new StringDocumentViewerField
            {
                TableRow = divReadingComprehension,
                Label = lblReadingComprehension,
                Data = Document.ReadingComprehensionWfl
            },
             new StringDocumentViewerField
            {
                TableRow = DtReadingImpairmentRating,
                Label = lblReadingImpairmentRating,
                Data = Document.ReadingReceptiveLanguageImpairmentRating
            },

            new OptionListDocumentViewerField
            {
                TableRow = DtReadingStrength,
                Label = lblReadingStrength,
                Data = Document.ReadingComprehensionStrengths
            },

            new OptionListDocumentViewerField
            {
                TableRow = DtReadingWeakness,
                Label = lblReadingWeakness,
                Data = Document.ReadingComprehensionWeaknesses
            },

            new StringDocumentViewerField
            {
                TableRow = DtReadingResponsiveToCues,
                Label = lblReadingResponsiveToCuesComments,
                Data = Document.ReadingReceptiveLanguageResponsiveToCuesComments
            },

            new BooleanDocumentViewerField
            {
                TableRow = DtReadingResponsiveToCues,
                Label = lblReadingResponsiveToCues,
                Data = Document.ReadingReceptiveLanguageResponsiveToCues
            },

            new StringDocumentViewerField
            {
                TableRow = divReceptiveLanguageComments,
                Label = lblReceptiveLanguageComments,
                Data = Document.ReceptiveLanguageComments
            }
            };

            
            foreach(DocumentViewerField f in FieldPropertiesList)
            {
                f.BindLabelAndSetVisibility();
            }
            HideHeaders();

        }

        private void HideHeaders()
        {

            //setting the headers of sections to invisible if none of their fields have values
            divOralMechExam.Visible = lblOEUnremarkable.Text.HasValue() || lblFacialSymmetry.Text.HasValue() || lblLabialROMStrCoord.Text.HasValue() || lblLingualROMStrCoord.Text.HasValue() ||
                lblVelarROMStrCoord.Text.HasValue()
                || lblOralMechExamIsUnremarkable.Text.HasValue() || lblFacialSymmetry.Text.HasValue() ||
                lblLabialIntact.Text.HasValue() || lblLabialRom.Text.HasValue() || lblLabialStrength.Text.HasValue() || lblLabialCoordination.Text.HasValue()
                || lblNaturalDentitionIntact.Text.HasValue() || lblNaturalDentiton.Text.HasValue() 
                || lblLingualIntact.Text.HasValue()|| lblLingualRom.Text.HasValue()|| lblLingualStrength.Text.HasValue() || lblLingualCoordination.Text.HasValue()
                || lblVelarFunctionIntact.Text.HasValue()|| lblVelarElevation.Text.HasValue()
                || lblVocalQualityWFL.Text.HasValue() || lblVocalQuality.Text.HasValue()
               
                || lblOralMechComments.Text.HasValue();

            divMotorSpeechExam.Visible = lblIntelligibilityNormal.Text.HasValue() || lblRespirationWFL.Text.HasValue() || lblPhonationWFL.Text.HasValue() || lblResonanceWFL.Text.HasValue() ||
                lblArticulationWFL.Text.HasValue() || lblProsodyWFL.Text.HasValue() || lblSpeechIntelligibilityWFL.Text.HasValue() || lblDysarthriaType.Text.HasValue() ||
                lblApraxiaCharacterizedBy.Text.HasValue() || lblOralAgility.Text.HasValue() || lblOralAgilityComments.Text.HasValue()
                || lblMotorSpeechExamComments.Text.HasValue();

            divExpressiveLanguage.Visible = lblVerbalExpressionWFL.Text.HasValue() || lblVerbalExpressionWFLComments.Text.HasValue() 
                || lblExpressiveLanguageImpairmentRating.Text.HasValue() || lblVerbalExpressionStrengths.Text.HasValue() ||
                lblVerbalExpressionWeaknesses.Text.HasValue() || lblExpressivePointOfBreakdown.Text.HasValue() || lblParaphasicErrors.Text.HasValue() || lblExpressiveResponseToCues.Text.HasValue() || lblExpressiveResponseToCuesComments.Text.HasValue() ||
                lblCommunicativeEffectiveness.Text.HasValue() || lblExpressiveLanguageComments.Text.HasValue()
                || lblWrittenExpressionWFL.Text.HasValue() || lblWrittenExpressionWFLComments.Text.HasValue()
                || lblWrittenImpairmentRating.Text.HasValue() || lblWrittenExpressionStrength.Text.HasValue() || lblWrittenExpressionWeakness.Text.HasValue() 
                || lblWrittenParaphasicErrors.Text.HasValue() || lblWrittenResponsiveToCues.Text.HasValue() || lblWrittenResponsiveToCuesComments.Text.HasValue() || lblWrittenCommunicationEffectiveness.Text.HasValue() ||
                lblPrimaryMeansExpressiveCommunication.Text.HasValue();

            divReceptiveLanguage.Visible = lblAuditoryComprehensionWFL.Text.HasValue() ||
                lblReceptiveLanguageImpairmentRating.Text.HasValue() || lblAuditoryCompStrengths.Text.HasValue() ||
                lblAuditoryCompWeaknesses.Text.HasValue() || lblReceptivePointOfBreakdown.Text.HasValue() || lblReceptiveResponsiveToCues.Text.HasValue() || lblReceptiveResponseToCuesComments.Text.HasValue() ||
                lblReadingComprehension.Text.HasValue() || lblReadingComprehensionComments.Text.HasValue() ||
                lblReadingImpairmentRating.Text.HasValue() || lblReadingStrength.Text.HasValue() ||
                lblReadingWeakness.Text.HasValue() || lblReadingResponsiveToCues.Text.HasValue() || lblReadingResponsiveToCuesComments.Text.HasValue()
                || lblReceptiveLanguageComments.Text.HasValue();

            divNotes.Visible = lblNotes.Text.HasValue();
        }
    }
}