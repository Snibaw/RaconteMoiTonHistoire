using System;
using System.Collections.Generic;
using System.Linq;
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
    // [ Header("Navigation")]
    // [ SerializeField ] private Button previousQuestionButton;
    // [ SerializeField ] private Button nextQuestionButton;
    //[ SerializeField ] private GameObject slideNavigationText;

    public static QuestionScreenController Instance { get; private set; }

    public override void Init()
    {
        base.Init();
        Instance = this;
    }

    protected override void OnShow()
    {
        base.OnShow();

        randomQuestionButton.gameObject.SetActive(NavigationUtils.CurrentNavigationType == EQuestionNavigationType.CATEGORY);
        
        questionText.text = NavigationUtils.CurrentQuestion.FullTitle;
        categoryText.text = NavigationUtils.CurrentCategory.Title;
        questionBackground.color = NavigationUtils.CurrentCategory.PageBackgroundColor;
        questionNumberText.text = $"Question {NavigationUtils.GetCurrentQuestionIndexInCurrentNavigation()} / {NavigationUtils.GetTotalQuestionsInCurrentNavigation()}";
        numberOfAnswersText.text = QuestionUtils.GetNumberOfAnswersInFamily( NavigationUtils.CurrentQuestion ).ToString();
        UpdateAnswerPills();

        //previousQuestionButton.gameObject.SetActive( NavigationUtils.IsPreviousQuestionPossible );
        //nextQuestionButton.gameObject.SetActive( NavigationUtils.IsNextQuestionPossible );
        //slideNavigationText.gameObject.SetActive( NavigationUtils.IsPreviousQuestionPossible || NavigationUtils.IsNextQuestionPossible );

        if( !QuestionUtils.QuestionAnswerMap.ContainsKey( NavigationUtils.CurrentQuestion ) ||
            QuestionUtils.QuestionAnswerMap[ NavigationUtils.CurrentQuestion ].Count == 0 )
        {
            answerInputField.text = "";
        }
        else
        {
            answerInputField.text = QuestionUtils.GetPlayerAnswer(NavigationUtils.CurrentQuestion)?.FullText ?? "";
        }
    }

    private void UpdateAnswerPills()
    {
        answeredPill.SetActive( NavigationUtils.CurrentQuestion.AnsweredByPlayer );
        unansweredPill.SetActive( !NavigationUtils.CurrentQuestion.AnsweredByPlayer );
    }

    protected override void ToggleListeners( bool toggle )
    {
        base.ToggleListeners( toggle );
        returnButton.onClick.SetListener( OnReturnButtonClicked, toggle );
        //previousQuestionButton.onClick.SetListener( OnPreviousQuestionButtonClicked, toggle );
        //nextQuestionButton.onClick.SetListener( OnNextQuestionButtonClicked, toggle );
        QuestionButton.questionButtonClickedEvent.SetListener( OnRandomQuestionButtonClicked, toggle );
        answerInputField.onEndEdit.SetListener( OnEndEdit, toggle );
    }

    private void OnEndEdit( string answer_text )
    {
        SubmitAnswer(answer_text);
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

    private async void SubmitAnswer(string text)
    {
        if( text.Length == 0 )
        {
            DeleteAnswer( );
            return;
        }
        
        bool wasAnswerCreated = false;
        Answer currentAnswer = QuestionUtils.GetPlayerAnswer( NavigationUtils.CurrentQuestion );
        if(currentAnswer == null)
        {
            currentAnswer = new Answer()
            {
                Id = -int.Parse(DateTime.Now.ToString("HHmmssfff")),
                UserId = PlayerUtils.Player.Id,
                UserName = PlayerUtils.Player.FirstName + " " + PlayerUtils.Player.LastName,
                Question = NavigationUtils.CurrentQuestion,
                QuestionId = NavigationUtils.CurrentQuestion.Id,
            };
            
            if(!QuestionUtils.QuestionAnswerMap.ContainsKey( NavigationUtils.CurrentQuestion ))
            {
                QuestionUtils.QuestionAnswerMap[ NavigationUtils.CurrentQuestion ] = new List<Answer>();
            }
            QuestionUtils.QuestionAnswerMap[ NavigationUtils.CurrentQuestion ].Add( currentAnswer );
            NavigationUtils.CurrentQuestion.NumberOfAnswers++;
            NavigationUtils.CurrentCategory.NumberOfQuestionsAnsweredByPlayer++;
            wasAnswerCreated = true;
        }
        
        currentAnswer.FullText = text;
        currentAnswer.LastUpdated = DateTime.Now.ToString("yyyy-MM-dd'T'HH:mm:sszzz");
        
        NavigationUtils.CurrentQuestion.AnsweredByPlayer = text.Length > 0;
        UpdateAnswerPills();

        bool isOnline = await ApiUtils.IsOnline();
        if( isOnline )
        {
            try
            {
                AnswerResponse response = await ApiUtils.PostAnswer( currentAnswer );

                if( response != null )
                {
                    Debug.Log( $"Answer {currentAnswer.Id} synced with server, assigned ID {response.id}, success: {response.success}, app-idd : {response.appId}, updated: {response.updated}" ); 
                    currentAnswer.Id = response.id;
                }
            }
            catch( Exception e )
            {
                currentAnswer.NeedSync = true;
                Console.WriteLine( e );
            } 
        }
        else
        {
            currentAnswer.NeedSync = true;
        }

        if( wasAnswerCreated )
        {
            QuestionUtils.Answers.TryAdd( currentAnswer.Id, currentAnswer );
        }
        
        CacheUtils.LocalSaveData.answers = QuestionUtils.Answers.Values.ToList().ConvertAll( answer => new AnswerSave()
        {
            data = answer.ToDto(), needSync = answer.NeedSync
        });
        CacheUtils.Save();
    }

    private async void DeleteAnswer()
    {
        Answer currentAnswer = QuestionUtils.GetPlayerAnswer( NavigationUtils.CurrentQuestion );
        if( currentAnswer == null )
            return;

        QuestionUtils.QuestionAnswerMap[ NavigationUtils.CurrentQuestion ].Remove( currentAnswer );
        NavigationUtils.CurrentQuestion.NumberOfAnswers--;
        NavigationUtils.CurrentCategory.NumberOfQuestionsAnsweredByPlayer--;
        NavigationUtils.CurrentQuestion.AnsweredByPlayer = false;
        UpdateAnswerPills();

        bool isOnline = await ApiUtils.IsOnline();
        bool deleted = false;
        if( isOnline )
        {
            try
            {
                await ApiUtils.DeleteAnswer( currentAnswer.Id );
                QuestionUtils.Answers.Remove( currentAnswer.Id );
                deleted = true;
            }
            catch( Exception e )
            {
                Console.WriteLine( e );
            } 
        }

        if( !deleted )
        {
            currentAnswer.NeedSync = true;
            QuestionUtils.Answers[currentAnswer.Id].FullText = "";
        }

        CacheUtils.LocalSaveData.answers = QuestionUtils.Answers.Values.ToList().ConvertAll( answer => new AnswerSave()
        {
            data = answer.ToDto(), needSync = answer.NeedSync
        });
        
        CacheUtils.Save();
    }

    private void OnReturnButtonClicked()
    {
        ShowLastScreen();
    }
}