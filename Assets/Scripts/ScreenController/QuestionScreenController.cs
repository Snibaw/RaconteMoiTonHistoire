using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using UnityEngineInternal;

public class QuestionScreenController : BasicScreenController
{
    [ Header( "Question Panel" ) ]
    [ SerializeField ] private TMP_Text questionText;
    [ SerializeField ] private TMP_Text categoryText;
    [ SerializeField ] private Image questionBackground;
    [ Header( "Buttons" ) ]
    [ SerializeField ] private Button returnButton;
    [ SerializeField ] private Button submitAnswerButton;
    [ SerializeField ] private Button microphoneButton;
    [ SerializeField ] private TMP_InputField answerInputField;

    private Category currentCategory;
    private Question currentQuestion;

    public static QuestionScreenController Instance { get; private set; }

    public override void Init()
    {
        base.Init();
        Instance = this;
    }

    protected override void OnShow()
    {
        base.OnShow();

        currentCategory = Navigationutils.CurrentCategory;
        currentQuestion = Navigationutils.CurrentQuestion;
        
        questionText.text = currentQuestion.FullTitle;
        categoryText.text = currentCategory.Title;
        questionBackground.color = currentCategory.PageBackgroundColor;
    }

    protected override void ToggleListeners( bool toggle )
    {
        base.ToggleListeners( toggle );
        returnButton.onClick.SetListener( OnReturnButtonClicked, toggle );
        submitAnswerButton.onClick.SetListener( OnSubmitAnswerButtonClicked, toggle );
        microphoneButton.onClick.SetListener( OnMicrophoneButtonClicked, toggle );
    }

    private void OnMicrophoneButtonClicked()
    { 
        Debug.Log( "Microphone button clicked - voice input not implemented yet." );
    }

    private void OnSubmitAnswerButtonClicked()
    {
        currentQuestion.AnsweredByPlayer = answerInputField.text.Length > 0;
    }

    private void OnReturnButtonClicked()
    {
        Show( CategoryScreenController.Instance);
    }
}