using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class CategoryNavBar : MonoBehaviour
{
    public UnityEvent<Category> goToCategory = new UnityEvent<Category>();
    [SerializeField] private Button previousCategoryButton;
    [SerializeField] private Button nextCategoryButton;
    [SerializeField] private CategoryNavBarElementRef previousCategoryNavBarElementRef;
    [SerializeField] private CategoryNavBarElementRef currentCategoryNavBarElementRef;
    [SerializeField] private CategoryNavBarElementRef nextCategoryNavBarElementRef;
    
    private Category previousCategory;
    private Category nextCategory;
 
    private void Start()
    {
        CategoryNavBarElementRef.onButtonClicked.SetListener(OnCategoryButtonClicked, true);
        previousCategoryButton.onClick.AddListener( () => OnCategoryButtonChanged(-1) );
        nextCategoryButton.onClick.AddListener( () => OnCategoryButtonChanged(1) );
    }

    private void OnDestroy()
    {
        CategoryNavBarElementRef.onButtonClicked.SetListener(OnCategoryButtonClicked, false);
    }

    public void Init(Category previous_category, Category next_category)
    {
        previousCategory = previous_category;
        nextCategory = next_category;
        previousCategoryNavBarElementRef.Init(previous_category);
        currentCategoryNavBarElementRef.Init(NavigationUtils.CurrentCategory);
        nextCategoryNavBarElementRef.Init(next_category);
    }

    private void OnCategoryButtonChanged( int delta)
    {
        OnCategoryButtonClicked( delta == 1 ? nextCategory : previousCategory );
    }
    
    private void OnCategoryButtonClicked( Category category )
    {
        if(category == NavigationUtils.CurrentCategory) return;
        goToCategory.Invoke( category );
    }
    
    
}
