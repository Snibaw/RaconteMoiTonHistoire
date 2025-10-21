using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CategoryScreen : MonoBehaviour
{
    [ SerializeField ] private Image categoryBackground;
    [ SerializeField ] private TextMeshProUGUI categoryNameText;
    [ SerializeField ] private TextMeshProUGUI totalQuestionText;
    [ SerializeField ] private TextMeshProUGUI percentageText;
    private CategorySo categorySo;

    public void SetCategory( CategorySo category_so, float percentage, int total_questions )
    {
        if( category_so == null )
        {
            Debug.LogError( "Category is null. Cannot set category reference." );
            return;
        }

        categorySo = category_so;
        categoryBackground.color = category_so.Color;
        categoryNameText.text = category_so.Title;
        totalQuestionText.text = $"Total Questions: {total_questions}";
        percentageText.text = $"{percentage}%";
    }
}
    
    
