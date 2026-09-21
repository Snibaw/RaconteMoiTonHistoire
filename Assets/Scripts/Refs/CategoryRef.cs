using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class CategoryRef : MonoBehaviour
{
    [ SerializeField ] private Button categoryButton;
    [ SerializeField ] private TMP_Text categoryNumberText;
    [ SerializeField ] private TMP_Text categoryText;
    [ SerializeField ] private TMP_Text categorySubText;
    [ SerializeField ] private Image percentageAnswersImage;
    [ SerializeField ] private TMP_Text percentageAnswersText;
    [ SerializeField ] private TMP_Text percentageAnswersSubText;
    [ SerializeField ] private Image categoryBackgroundBorder;

    public static readonly UnityEvent<Category> categoryRefClickedEvent = new UnityEvent<Category>();

    private Category currentCategory;

    private void Start()
    {
        categoryButton.onClick.SetListener( OnCategoryRefClicked, true );
    }

    private void OnEnable()
    {
        if( currentCategory != null )
        {
            UpdateUI( );
        }
    }

    private void OnCategoryRefClicked()
    {
        categoryRefClickedEvent.Invoke( currentCategory );
    }

    public void SetCategory( Category category)
    {
        categoryNumberText.text = "CHAPITRE " + Utils.GetRomanNumber(QuestionUtils.GetIndexOfCategory(category.Id) + 1);
        currentCategory = category;
        categoryText.text = category.Title;
        categoryBackgroundBorder.color = category.IconBackgroundColor;
        percentageAnswersText.color = category.IconBackgroundColor;
        percentageAnswersImage.color = category.IconBackgroundColor;
        //TODO : Add categorySubText
        UpdateUI( );
    }

    private void UpdateUI( )
    {
        int percentage = ( int )Math.Floor(QuestionUtils.GetPercentageOfAnswersInCategory( currentCategory ));
        percentageAnswersImage.fillAmount = percentage / 100f;
        percentageAnswersText.text = percentage + "%";
        percentageAnswersSubText.text = currentCategory.GetNumberOfQuestionsAnsweredByPlayer() + "/" + currentCategory.NumberOfQuestions;
    }
}