using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using UnityEngineInternal;

public class CategoryScreenController : BasicScreenController
{
    [Header("Header")]
    [ SerializeField ] private Button returnButton;
    [ SerializeField ] private TMP_Text categoryTitle;
    [Header("Chapter")]
    [ SerializeField ] private TMP_Text categoryNumberText;
    [ SerializeField ] private TMP_Text categoryText;
    [ SerializeField ] private TMP_Text categorySubText;
    [ SerializeField ] private Image percentageAnswersImage;
    [ SerializeField ] private TMP_Text percentageAnswersText;
    [ SerializeField ] private TMP_Text percentageAnswersSubText;
    [ Header( "Question Panel" ) ]
    [ SerializeField ] private QuestionRef questionRefPrefab;
    [ SerializeField ] private RectTransform questionsContainer;
    [Header("Footer")]
    [SerializeField] private TMP_Text pageNumberText;
    
    public static CategoryScreenController Instance { get; private set; }

    public override void Init()
    {
        base.Init();
        Instance = this;
    }

    protected override void OnShow()
    {
        base.OnShow();
        
        UpdateUI();

        InitQuestionRefs();
    }

    private void UpdateUI()
    {
        categoryTitle.text = NavigationUtils.CurrentCategory.Title;
        categoryText.text = NavigationUtils.CurrentCategory.Title;

        int categoryNumber = QuestionUtils.GetIndexOfCategory( NavigationUtils.CurrentCategory ) + 1;
        pageNumberText.text = $"—{categoryNumber}—";
        categoryNumberText.text = "CHAPITRE " + Utils.GetRomanNumber( categoryNumber );
        //TODO : Add categorySubText

        int percentage = ( int )Math.Floor( QuestionUtils.GetPercentageOfAnswersInCategory( NavigationUtils.CurrentCategory ) );
        percentageAnswersImage.fillAmount = percentage / 100f;
        percentageAnswersText.text = percentage + "%";
        percentageAnswersSubText.text = NavigationUtils.CurrentCategory.NumberOfQuestionsAnsweredByPlayer + "/" + NavigationUtils.CurrentCategory.NumberOfQuestions;
        percentageAnswersText.color = NavigationUtils.CurrentCategory.IconBackgroundColor;
        percentageAnswersImage.color = NavigationUtils.CurrentCategory.IconBackgroundColor;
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
        
        int indexOfQuestion = 0;
        foreach( Question question in QuestionUtils.CategoryQuestionMap[ NavigationUtils.CurrentCategory ] )
        {
            QuestionRef questionRef = Instantiate( questionRefPrefab, questionsContainer );
            questionRef.SetQuestion( question, indexOfQuestion );
            indexOfQuestion++;
        }
        
        LayoutRebuilder.ForceRebuildLayoutImmediate(questionsContainer);
    }

    protected override void ToggleListeners( bool toggle )
    {
        base.ToggleListeners( toggle );
        returnButton.onClick.SetListener( OnReturnButtonClicked, toggle );
        QuestionButton.questionButtonClickedEvent.SetListener( OnQuestionButtonClicked, toggle );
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