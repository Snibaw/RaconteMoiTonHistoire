using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CategoryRef : MonoBehaviour
{
    [ SerializeField ] private TMP_Text categoryText;
    [ SerializeField ] private TMP_Text percentageText;
    [ SerializeField ] private Image icon;
    [ SerializeField ] private Image iconBackgroundImage;
    
    public void SetCategory( Category category )
    {
        categoryText.text = category.Title;
        percentageText.text = $"{category.NumberOfQuestionsAnsweredByPlayer.ToString()}/{category.NumberOfQuestions.ToString()}";
        icon.sprite = category.Icon;
        iconBackgroundImage.color = category.IconBackgroundColor;
    }
}