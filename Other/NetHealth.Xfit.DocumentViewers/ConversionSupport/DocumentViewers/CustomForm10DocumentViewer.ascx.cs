using System;
using System.Text;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;
using NetHealth.WoundExpert.Business;
using NetHealth.WoundExpert.Common;
using NetHealth.WoundExpert.Documents;
using NetHealth.WoundExpert.DocumentUtilities.Web;
using NetHealth.WoundExpert.ExtensionMethods;
using NetHealth.WoundExpert.Collections;
using NetHealth.WoundExpert.TransferObjects;
using NetHealth.WoundExpert.DocumentUtilities;

public partial class DocumentViewers_CustomForm10DocumentViewer : DocumentViewer<CustomForm10Document>
{
    private string lastItemTitle = String.Empty;


    #region Overrides

    public override void RenderViewer()
    {
        cgMain.Title = this.DocumentFacilityOptions.DocumentName + " Items";

        if (CurrentFacility.Settings.HasSetting("PrintAllQuestions"))
        {
            dlAssessmentItem.DataSource = getVisibleAssessmentItems();
        }
        else
            dlAssessmentItem.DataSource = Document.AssessmentItems.Where(aI => aI.Answer.HasValue() || (aI.LayoutType != null && aI.LayoutType == (int)CustomFormLayoutType.TextOnly) || (aI.FillInTheBlankAnswer.HasValue()) || aI.Comment.HasValue());

        dlAssessmentItem.DataBind();
    }

    #endregion


    #region Private

    protected List<CustomFormItem> getVisibleAssessmentItems()
    {
        List<CustomFormItem> facilityItems = Document.AssessmentItems;
        List<CustomFormItem> facilityItemsToRemove = new List<CustomFormItem>();

        List<FacilityCustomFormItemTO> adminItems = CustomForm.GetFacilityCustomFormItems(this.CurrentFacility.FacilityID, (int)CustomFormType.CustomForm10);

        List<FacilityCustomFormDependentTO> hideDependents;

        List<FacilityCustomFormDependentTO> dependents = CustomForm.GetFacilityCustomFormDependents(this.CurrentFacility.FacilityID);
        hideDependents = (dependents.Where(item => item.Hide == true && facilityItems.Any(fItem => fItem.ItemID == item.CustomFormItemID)).ToList<FacilityCustomFormDependentTO>());

        foreach (var item in hideDependents)
        {
            var targetItem = facilityItems.Find(x => x.ItemID == item.CustomFormItemID);
            //If target item has an answer it will be shown on the viewer
            if (targetItem != null && !targetItem.Answer.HasValue())
            {
                //The item that dependent visibility is based on
                var sourceItem = facilityItems.Find(x => x.ItemID == item.DependentCustomFormItemID);
                if (sourceItem != null)
                {
                    var aItem = adminItems.Find(x => x.ItemID == sourceItem.ItemID);
                    if (aItem != null && aItem.ItemType.HasValue)
                    {
                        if (aItem.ItemType.Value == (int)CustomFormQuestionType.Dropdown)
                        {
                            if ((!sourceItem.AnswerCode.HasValue) || (item.Enable && item.DependentDisableText != sourceItem.Answer) || (!item.Enable && item.DependentDisableText == sourceItem.Answer))
                            {
                                facilityItemsToRemove.Add(targetItem);
                            }
                        }
                        else if (aItem.ItemType.Value == (int)CustomFormQuestionType.YesNoRadioButton || aItem.ItemType.Value == (int)CustomFormQuestionType.YesNoRadioButtonWithTextBox)
                        {
                            //To handle the different saving method of dropdown and yes/no radio button
                            //DependentDisableText is the value that causes the target item to show so remove it if the DependentDisableText does not match the answer code
                            if ((!sourceItem.AnswerCode.HasValue) || (item.Enable && sourceItem.AnswerCode.HasValue && item.DependentDisableText != sourceItem.AnswerCode.ToString())
                                || (!item.Enable && sourceItem.AnswerCode.HasValue && item.DependentDisableText == sourceItem.AnswerCode.ToString()))
                            {
                                facilityItemsToRemove.Add(targetItem);
                            }
                        }
                    }
                }
            }
        }

        //Removing from facility items before returning the list
        facilityItems.RemoveAll(item => facilityItemsToRemove.Any(fItem => fItem.ItemID == item.ItemID));
        return facilityItems;
    }

    protected void DataListBinding(object sender, DataListItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
        {
            var assessmentItem = e.Item.DataItem as CustomFormItem;
            if (assessmentItem != null)
            {
                // Toggle line Item titles on/off and set up group checkbox functionality.
                e.Item.FindControl("trAssessmentGroup").Visible = (lastItemTitle != assessmentItem.GroupName);

                if (((HiddenField)e.Item.FindControl("hdnLayoutType")).Value == "2")
                {
                    ((Label)e.Item.FindControl("lblAssessmentText")).Visible = false;
                    ((Label)e.Item.FindControl("lblFillInTheBlank1")).Text = assessmentItem.FillInTheBlank1 + " ";
                    ((Label)e.Item.FindControl("lblFillInTheBlank2")).Text = assessmentItem.FillInTheBlankAnswer + " ";
                    ((Label)e.Item.FindControl("lblFillInTheBlank3")).Text = assessmentItem.FillInTheBlank2;


                }
                if (assessmentItem.Comment.HasValue())
                {
                    Label lblItemComment = (Label)e.Item.FindControl("lblItemComment");
                    lblItemComment.Text = " - " + assessmentItem.Comment;
                }
                if (assessmentItem.Answer.HasValue())
                {
                    Label lblAssessmentSelection = (Label)e.Item.FindControl("lblAssessmentSelection");
                    lblAssessmentSelection.Text = Formatting.ReplaceLineBreaksForHTML(assessmentItem.Answer).Sanitize();
                }
            }

            lastItemTitle = assessmentItem.GroupName;
        }
    }

    #endregion

}
