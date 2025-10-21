using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CategoryScreen : MonoBehaviour
{
    [ SerializeField ] private Image categoryBackground;
    [ SerializeField ] private TextMeshProUGUI categoryNameText;
    [ SerializeField ] private TextMeshProUGUI totalQuestionText;
    [ SerializeField ] private TextMeshProUGUI percentageText;
    private Category _category;

    public void SetCategory( Category category, float percentage, int total_questions )
    {
        if( category == null )
        {
            Debug.LogError( "Category is null. Cannot set category reference." );
            return;
        }

        _category = category;
        categoryBackground.color = category.CategoryColor;
        categoryNameText.text = category.CategoryName;
        totalQuestionText.text = $"Total Questions: {total_questions}";
        percentageText.text = $"{percentage}%";
    }
}
    
    
