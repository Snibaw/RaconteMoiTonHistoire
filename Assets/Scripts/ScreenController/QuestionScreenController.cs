using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using UnityEngineInternal;
using Random = System.Random;

public class QuestionScreenController : BasicScreenController
{
    [ SerializeField ] private Button returnButton;
    [ SerializeField ] private Image questionBackground;
    [ SerializeField ] private TMP_Text categoryText;
    [ SerializeField ] private TMP_Text questionNumberText;
    [ SerializeField ] private Button randomQuestionButton;
    [Header("Question")]
    [ SerializeField ] private TMP_Text questionText;
    [ SerializeField ] private TMP_InputField answerInputField;
    [ SerializeField ] private TMP_Text numberOfAnswersText;
    [ SerializeField ] private GameObject answeredPill;
    [ SerializeField ] private GameObject unansweredPill;
    [ Header("Navigation")]
    [ SerializeField ] private Button previousQuestionButton;
    [ SerializeField ] private Button nextQuestionButton;

    private Category currentCategory;
    private Question currentQuestion;
    private Answer currentAnswer;
    private bool wasAnswerCreated = false;

    public static QuestionScreenController Instance { get; private set; }

    public override void Init()
    {
        base.Init();
        Instance = this;
    }

    protected override void OnShow()
    {
        base.OnShow();

        currentCategory = NavigationUtils.CurrentCategory;
        currentQuestion = NavigationUtils.CurrentQuestion;

        randomQuestionButton.gameObject.SetActive(NavigationUtils.CurrentNavigationType == EQuestionNavigationType.CATEGORY);
        
        questionText.text = currentQuestion.FullTitle;
        categoryText.text = currentCategory.Title;
        questionBackground.color = currentCategory.PageBackgroundColor;
        questionNumberText.text = $"Question {NavigationUtils.GetCurrentQuestionIndexInCurrentNavigation()} / {NavigationUtils.GetTotalQuestionsInCurrentNavigation()}";
        numberOfAnswersText.text = QuestionUtils.GetNumberOfAnswersInFamily( currentQuestion ).ToString();
        UpdateAnswerPills();

        previousQuestionButton.gameObject.SetActive( NavigationUtils.IsPreviousQuestionPossible );
        nextQuestionButton.gameObject.SetActive( NavigationUtils.IsNextQuestionPossible );

        if( !QuestionUtils.QuestionAnswerMap.ContainsKey( currentQuestion ) ||
            QuestionUtils.QuestionAnswerMap[ currentQuestion ].Count == 0 )
        {
            //TODO : Change when multiplayer
            currentAnswer = new Answer()
            {
                Id = -1, Question = currentQuestion
            };

            answerInputField.text = "";
            wasAnswerCreated = true;
        }
        else
        {
            //TODO : Change when multiplayer
            currentAnswer = QuestionUtils.QuestionAnswerMap[ currentQuestion ][ 0 ];
            answerInputField.text = currentAnswer.FullText;
            wasAnswerCreated = false;
        }
    }

    private void UpdateAnswerPills()
    {
        answeredPill.SetActive( currentQuestion.AnsweredByPlayer );
        unansweredPill.SetActive( !currentQuestion.AnsweredByPlayer );
    }

    protected override void ToggleListeners( bool toggle )
    {
        base.ToggleListeners( toggle );
        returnButton.onClick.SetListener( OnReturnButtonClicked, toggle );
        previousQuestionButton.onClick.SetListener( OnPreviousQuestionButtonClicked, toggle );
        nextQuestionButton.onClick.SetListener( OnNextQuestionButtonClicked, toggle );
        QuestionButton.questionButtonClickedEvent.SetListener( OnRandomQuestionButtonClicked, toggle );
    }

    private void OnRandomQuestionButtonClicked( Question question, EQuestionNavigationType navigation_type )
    {
        NavigationUtils.SetNavigationType( navigation_type);
        Show( this );
    }

    private void OnPreviousQuestionButtonClicked()
    {
        NavigationUtils.SetPreviousQuestion();
        Show( this );
    }

    private void OnNextQuestionButtonClicked()
    {
        NavigationUtils.SetNextQuestion();
        Show( this );
    }

    private void OnSubmitAnswerButtonClicked()
    {
        currentQuestion.AnsweredByPlayer = answerInputField.text.Length > 0;

        currentAnswer.FullText = answerInputField.text;
        currentAnswer.LastUpdated = DateTime.Now;

        if( wasAnswerCreated )
        {
            QuestionUtils.QuestionAnswerMap[ currentQuestion ] = new List<Answer>()
            {
                currentAnswer
            };

            if( !QuestionUtils.Answers.TryAdd( currentAnswer.Id, currentAnswer ) )
            {
                Debug.LogWarning( $"Answer with ID {currentAnswer.Id} already exists in the answers dictionary." );
            }
        }
    }

    private void OnReturnButtonClicked()
    {
        ShowLastScreen();
    }
}