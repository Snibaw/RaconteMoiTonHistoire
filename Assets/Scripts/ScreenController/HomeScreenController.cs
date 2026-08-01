using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class HomeScreenController : BasicScreenController
{
    [ Header( "TopInfos" ) ]
    [ SerializeField ] private TMP_Text welcomeText;
    [SerializeField] private TMP_Text totalFamilyAnswersText;
    [ SerializeField ] private TMP_Text totalPlayerAnswersText;
    [SerializeField] private TMP_Text totalPlayerAnswersPercentageText;
    [SerializeField] private Image totalPlayerAnswersSlider;
    [ SerializeField ] private string welcomeTextPattern = "BIENVENUE, {0}";
    [ SerializeField ] private string subTitlePattern = "Vous avez écrit {0} des {1} pages.";
    [ Header( "Questions" ) ]
    [ SerializeField ] private DailyQuestionRef dailyQuestionRef;
    [ SerializeField ] private DailyQuestionRef answeredDailyQuestionRef;
    [ Header( "Categories" ) ]
    [ SerializeField ] private CategoryRef categoryRefPrefab;
    [ SerializeField ] private RectTransform categoriesContainer;

    public static HomeScreenController Instance { get; private set; }

    public override void Init()
    {
        base.Init();
        Instance = this;
        
        welcomeText.text = string.Format( welcomeTextPattern, UserUtils.Player.GetPlayerFullName() );
        totalFamilyAnswersText.text = QuestionUtils.Answers.Count.ToString();

        dailyQuestionRef.SetQuestion( QuestionUtils.DailyQuestion );
        answeredDailyQuestionRef.SetQuestion( QuestionUtils.DailyQuestion );
        
        InitCategoryRefs();
    }

    protected override void OnShow()
    {
        base.OnShow();
        
        totalFamilyAnswersText.text = QuestionUtils.GetTotalFamilyAnswers().ToString();
        
        int totalPlayerAnswersCount = QuestionUtils.GetTotalPlayerAnswers();
        totalPlayerAnswersText.text = string.Format( subTitlePattern, totalPlayerAnswersCount, QuestionUtils.GetTotalQuestionsCount() );
        
        int percentage = ( int )Math.Floor(QuestionUtils.GetTotalPlayerAnswersPercentage());
        totalPlayerAnswersPercentageText.text = percentage + "%";
        totalPlayerAnswersSlider.fillAmount = percentage / 100f;
        
        //Hide parent gameobject
        bool isDailyAnswered = QuestionUtils.DailyQuestion.IsAnsweredByPlayer();
        answeredDailyQuestionRef.transform.parent.gameObject.SetActive( isDailyAnswered );
        dailyQuestionRef.transform.parent.gameObject.SetActive( !isDailyAnswered );
    }

    protected override void ToggleListeners( bool toggle )
    {
        base.ToggleListeners( toggle );
        CategoryRef.categoryRefClickedEvent.SetListener( OnCategoryRefClicked, toggle );
        QuestionButton.questionButtonClickedEvent.SetListener( OnQuestionButtonClicked, toggle );
    }
    
    private void OnQuestionButtonClicked( Question question, EQuestionNavigationType navigation_type )
    {
        if( question != null ) // Only daily question
        {
            NavigationUtils.CurrentQuestion = question;
            NavigationUtils.CurrentCategory = question.Category;
        }
        
        NavigationUtils.SetNavigationType( navigation_type );
        Show( QuestionScreenController.Instance );
    }

    private void OnCategoryRefClicked( Category category )
    {
        NavigationUtils.CurrentCategory = category;
        Show( CategoryScreenController.Instance );
    }

    private void InitCategoryRefs()
    {
        foreach( Transform child in categoriesContainer )
        {
            Destroy( child.gameObject );
        }
        
        foreach( Category category in QuestionUtils.Categories.Values )
        {
            CategoryRef categoryRef = Instantiate( categoryRefPrefab, categoriesContainer );
            categoryRef.SetCategory( category );
        }
        
        LayoutRebuilder.ForceRebuildLayoutImmediate(categoriesContainer);
    }
}