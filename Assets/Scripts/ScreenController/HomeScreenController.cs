using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HomeScreenController : BasicScreenController
{
    [Header("Greeting Message")]
    [SerializeField] private TMP_Text greetingText;
    [SerializeField] private string greetingPattern = "Bonjour {0} !";
    [Header("Questions")]
    [SerializeField] private QuestionRef dailyQuestionRef;
    [Header("Categories")]
    [SerializeField] private CategoryRef categoryRefPrefab;
    [SerializeField] private Transform categoriesContainer;
    
    private RefreshLayout categoriesContainerRefreshLayout;
    
    public static HomeScreenController Instance { get; private set; }

    public override void Init()
    {
        base.Init();
        Instance = this;

        greetingText.text = string.Format( greetingPattern, PlayerUtils.PlayerName );
        dailyQuestionRef.SetQuestion(QuestionUtils.DailyQuestion);
        
        categoriesContainerRefreshLayout = categoriesContainer.GetComponent<RefreshLayout>();
        InitCategoryRefs();
    }

    protected override void ToggleListeners( bool toggle )
    {
        base.ToggleListeners( toggle );
        CategoryRef.categoryRefClickedEvent.SetListener( OnCategoryRefClicked, toggle );
        QuestionButton.questionButtonClickedEvent.SetListener( OnQuestionButtonClicked, toggle );
    }

    private void OnQuestionButtonClicked( Question question, EQuestionNavigationType navigation_type )
    {
        NavigationUtils.SetNavigationType(navigation_type, question == null);
        
        if( question != null ) // Only daily question
        {
            NavigationUtils.CurrentQuestion = question;
            NavigationUtils.CurrentCategory = question.Category;
        }
        
        Show(QuestionScreenController.Instance);
    }

    private void OnCategoryRefClicked( Category category )
    {
        NavigationUtils.CurrentCategory = category;
        Show( CategoryScreenController.Instance );
    }

    private void InitCategoryRefs()
    {
        foreach ( Transform child in categoriesContainer )
        {
            Destroy( child.gameObject );
        }    
            
        foreach ( Category category in QuestionUtils.Categories.Values )
        {
            CategoryRef categoryRef = Instantiate( categoryRefPrefab, categoriesContainer );
            categoryRef.SetCategory( category );
        }
        
        categoriesContainerRefreshLayout.RefreshLayoutNow();
    }
}