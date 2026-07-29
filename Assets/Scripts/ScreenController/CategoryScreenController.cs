using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using UnityEngineInternal;

public class CategoryScreenController : BasicScreenController
{
    [ SerializeField ] private Button returnButton;
    [ SerializeField ] private Image returnButtonIcon;
    [ SerializeField ] private Image categoryBackground;
    [ SerializeField ] private TMP_Text categoryTitle;
    [ SerializeField ] private Image randomQuestionBg;
    [Header("Stats")]
    [ SerializeField ] private TMP_Text categoryAnsweredStats;
    [ SerializeField ] private TMP_Text categoryQuestionsStats;
    [SerializeField] private TMP_Text categoryPercentageStats;
    [SerializeField] private Image categoryProgressBar;
    [ Header( "Question Panel" ) ]
    [ SerializeField ] private QuestionRef questionRefPrefab;
    [ SerializeField ] private Transform questionsContainer;
    // [Header("NavBar")]
    // [SerializeField] private CategoryNavBar categoryNavBar;
    public static CategoryScreenController Instance { get; private set; }

    public override void Init()
    {
        base.Init();
        Instance = this;
    }

    protected override void OnShow()
    {
        base.OnShow();
        
        returnButtonIcon.color = NavigationUtils.CurrentCategory.IconBackgroundColor;
        categoryBackground.color = NavigationUtils.CurrentCategory.PageBackgroundColor;
        categoryTitle.text = NavigationUtils.CurrentCategory.Title;
        
        categoryAnsweredStats.text = NavigationUtils.CurrentCategory.NumberOfQuestionsAnsweredByPlayer.ToString();
        categoryQuestionsStats.text = $"/ {NavigationUtils.CurrentCategory.NumberOfQuestions} questions";
        float percentageOfAnswers = QuestionUtils.GetPercentageOfAnswersInCategory( NavigationUtils.CurrentCategory );
        categoryPercentageStats.text = percentageOfAnswers + "%";
        categoryPercentageStats.color = NavigationUtils.CurrentCategory.IconBackgroundColor;
        categoryProgressBar.fillAmount = percentageOfAnswers/100;
        categoryProgressBar.color = NavigationUtils.CurrentCategory.IconBackgroundColor;
        randomQuestionBg.color = NavigationUtils.CurrentCategory.IconBackgroundColor;
        
        //categoryNavBar.Init( NavigationUtils.GetPreviousCategory(), NavigationUtils.GetNextCategory() );
        
        InitQuestionRefs();
    }

    private void InitQuestionRefs()
    {
        foreach( Transform child in questionsContainer )
        {
            Destroy( child.gameObject );
        }

        if( !QuestionUtils.CategoryQuestionMap.ContainsKey( NavigationUtils.CurrentCategory ) || QuestionUtils.CategoryQuestionMap[ NavigationUtils.CurrentCategory ].Count == 0 )
        {
            Debug.LogWarning( $"No questions found for category {NavigationUtils.CurrentCategory.Title}" );
            return;
        }
        
        foreach( Question question in QuestionUtils.CategoryQuestionMap[ NavigationUtils.CurrentCategory ] )
        {
            QuestionRef questionRef = Instantiate( questionRefPrefab, questionsContainer );
            questionRef.SetQuestion( question );
        }
    }

    protected override void ToggleListeners( bool toggle )
    {
        base.ToggleListeners( toggle );
        returnButton.onClick.SetListener( OnReturnButtonClicked, toggle );
        QuestionButton.questionButtonClickedEvent.SetListener( OnQuestionButtonClicked, toggle );
        //categoryNavBar.goToCategory.SetListener( OnCategoryNavBarButtonClicked, toggle );
    }

    private void OnCategoryNavBarButtonClicked( Category category )
    {
        NavigationUtils.CurrentCategory = category;
        Show( this );
    }

    private void OnQuestionButtonClicked( Question question, EQuestionNavigationType navigation_type )
    {
        if( question != null ) // Only daily question
        {
            NavigationUtils.CurrentQuestion = question;
        }
        
        NavigationUtils.SetNavigationType(navigation_type, question == null);
        
        Show(QuestionScreenController.Instance);
    }

    private void OnReturnButtonClicked()
    {
        ShowLastScreen();
    }
}