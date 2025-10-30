using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using UnityEngineInternal;

public class CategoryScreenController : BasicScreenController
{
    [ Header( "Category Title" ) ]
    [ SerializeField ] private TMP_Text categoryTitle;
    [ SerializeField ] private TMP_Text categoryStats;
    [ SerializeField ] private Image categoryBackground;
    [ Header( "Question Panel" ) ]
    [ SerializeField ] private QuestionRef questionRefPrefab;
    [SerializeField ] private QuestionButton categoryRandomPrefab;
    [ SerializeField ] private Transform questionsContainer;

    [ Header( "Buttons" ) ]
    [ SerializeField ] private Button returnButton;

    private Category currentCategory;

    public static CategoryScreenController Instance { get; private set; }

    public override void Init()
    {
        base.Init();
        Instance = this;
    }

    protected override void OnShow()
    {
        base.OnShow();

        currentCategory = NavigationUtils.CurrentCategory;
        categoryTitle.text = currentCategory.Title;
        categoryStats.text = $"{currentCategory.NumberOfQuestions} questions - {QuestionUtils.GetPercentageOfAnswers( currentCategory )}%";
        categoryBackground.color = currentCategory.PageBackgroundColor;
        InitQuestionRefs();
    }

    private void InitQuestionRefs()
    {
        foreach( Transform child in questionsContainer )
        {
            Destroy( child.gameObject );
        }

        if( !QuestionUtils.CategoryQuestionMap.ContainsKey( currentCategory ) || QuestionUtils.CategoryQuestionMap[ currentCategory ].Count == 0 )
        {
            Debug.LogWarning( $"No questions found for category {currentCategory.Title}" );
            return;
        }
        
        QuestionButton randomQuestionButton = Instantiate( categoryRandomPrefab, questionsContainer );
        randomQuestionButton.navigationType = EQuestionNavigationType.CATEGORY_RANDOM;
        foreach( Question question in QuestionUtils.CategoryQuestionMap[ currentCategory ] )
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
    }

    private void OnQuestionButtonClicked( Question question, EQuestionNavigationType navigation_type )
    {
        NavigationUtils.SetNavigationType(navigation_type, question == null);
        
        if( question != null ) // Only daily question
        {
            NavigationUtils.CurrentQuestion = question;
        }
        
        Show(QuestionScreenController.Instance);
    }

    private void OnReturnButtonClicked()
    {
        Show( HomeScreenController.Instance );
    }
}