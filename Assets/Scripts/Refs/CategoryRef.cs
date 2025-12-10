using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class CategoryRef : MonoBehaviour
{
    [ SerializeField ] private Button categoryButton;
    [ SerializeField ] private TMP_Text categoryText;
    [ SerializeField ] private TMP_Text percentageText;
    [ SerializeField ] private Image icon;
    [ SerializeField ] private Image iconBackgroundImage;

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

    public void SetCategory( Category category )
    {
        currentCategory = category;
        categoryText.text = category.Title;
        UpdateUI( );
        icon.sprite = category.Icon;
        iconBackgroundImage.color = category.IconBackgroundColor;
    }

    private void UpdateUI( )
    {
        percentageText.text = $"{QuestionUtils.GetPercentageOfAnswers( currentCategory )}%";
    }
}