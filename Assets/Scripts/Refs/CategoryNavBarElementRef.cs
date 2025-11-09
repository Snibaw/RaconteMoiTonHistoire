using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class CategoryNavBarElementRef : MonoBehaviour
{
    [ SerializeField ] private Button button;
    [ SerializeField ] private Image iconImage;
    [ SerializeField ] private TMP_Text categoryNameText;

    [ HideInInspector ]
    public static readonly UnityEvent<Category> onButtonClicked = new UnityEvent<Category>();
    private Category category;

    private void Start()
    {
        button.onClick.SetListener( OnButtonClicked, true );
    }

    private void OnDestroy()
    {
        button.onClick.SetListener( OnButtonClicked, false );
    }

    public void Init( Category new_category )
    {
        category = new_category;
        iconImage.sprite = new_category.Icon;
        categoryNameText.text = new_category.Title;
    }

    private void OnButtonClicked()
    {
        onButtonClicked.Invoke( category );
    }
}