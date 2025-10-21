using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CategoryRef : MonoBehaviour
{
    [ SerializeField ] private Image categoryBackground;
    [ SerializeField ] private Image categoryIcon;
    [ SerializeField ] private TextMeshProUGUI categoryNameText;
    [ SerializeField ] private TextMeshProUGUI percentageText;
    private CategorySo categorySo;

    public void SetCategory(CategorySo category_so, float percentage)
    {
        if (category_so == null)
        {
            Debug.LogError("Category is null. Cannot set category reference.");
            return;
        }

        categorySo = category_so;
        categoryBackground.color = category_so.Color;
        categoryIcon.sprite = category_so.Icon;
        categoryNameText.text = category_so.Title;
        percentageText.text = $"{percentage}%";
    }
}