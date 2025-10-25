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
    [ Header( "Question Panel" ) ]
    [ SerializeField ] private TMP_Text questionText;
    [ SerializeField ] private TMP_Text categoryText;
    [ SerializeField ] private Image questionBackground;
    [ Header( "Buttons" ) ]
    [ SerializeField ] private Button previousQuestionButton;
    [ SerializeField ] private Button nextQuestionButton;
    [ SerializeField ] private Button returnButton;
    [ SerializeField ] private Button submitAnswerButton;
    [ SerializeField ] private Button microphoneButton;
    [ SerializeField ] private TMP_InputField answerInputField;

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

        questionText.text = currentQuestion.FullTitle;
        categoryText.text = currentCategory.Title;
        questionBackground.color = currentCategory.PageBackgroundColor;
        
        previousQuestionButton.enabled = NavigationUtils.IsPreviousQuestionPossible;
        nextQuestionButton.enabled = NavigationUtils.IsNextQuestionPossible;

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

    protected override void ToggleListeners( bool toggle )
    {
        base.ToggleListeners( toggle );
        previousQuestionButton.onClick.SetListener( OnPreviousQuestionButtonClicked, toggle );
        nextQuestionButton.onClick.SetListener( OnNextQuestionButtonClicked, toggle );
        returnButton.onClick.SetListener( OnReturnButtonClicked, toggle );
        submitAnswerButton.onClick.SetListener( OnSubmitAnswerButtonClicked, toggle );
        microphoneButton.onClick.SetListener( OnMicrophoneButtonClicked, toggle );
    }

    private void OnPreviousQuestionButtonClicked()
    {
        NavigationUtils.SetPreviousQuestion();
        Show(this);
    }

    private void OnNextQuestionButtonClicked()
    {
        NavigationUtils.SetNextQuestion();
        Show(this);
    }
    
    private void OnMicrophoneButtonClicked()
    {
        Debug.Log( "Microphone button clicked - voice input not implemented yet." );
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
        Show( CategoryScreenController.Instance );
    }
}