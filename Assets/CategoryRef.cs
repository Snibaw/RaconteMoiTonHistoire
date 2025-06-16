using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CategoryRef : MonoBehaviour
{
    [ SerializeField ] private Image categoryBackground;
    [ SerializeField ] private Image categoryIcon;
    [ SerializeField ] private TextMeshProUGUI categoryNameText;
    [ SerializeField ] private TextMeshProUGUI percentageText;
    private Category _category;

    public void SetCategory(Category category, float percentage)
    {
        if (category == null)
        {
            Debug.LogError("Category is null. Cannot set category reference.");
            return;
        }

        _category = category;
        categoryBackground.color = category.CategoryColor;
        categoryIcon.sprite = category.CategoryIcon;
        categoryNameText.text = category.CategoryName;
        percentageText.text = $"{percentage}%";
    }
}