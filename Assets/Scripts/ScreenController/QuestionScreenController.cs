using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using UnityEngineInternal;
using Random = System.Random;

public class QuestionScreenController : BasicScreenController
{
    [ SerializeField ] private Button returnButton;
    [ SerializeField ] private TMP_Text categoryText;
    [ SerializeField ] private TMP_Text categoryNumberText;
    [ SerializeField ] private TMP_Text questionText;
    [ SerializeField ] private TMP_Text questionPageNumberText;
    [ SerializeField ] private Image avatarImage;
    [ SerializeField ] private TMP_Text avatarText;
    [ SerializeField ] private TMP_Text nameText;
    [ SerializeField ] private TMP_Text dateText;
    [ SerializeField ] private TMP_InputField answerInputField;
    [ SerializeField ] private GameObject separatorAnswer;
    [ SerializeField ] private TMP_Text footPageNumberText;
    [SerializeField] private RectTransform answersContainer;
    [ SerializeField ] private AnswerRef answerRef;

    public static QuestionScreenController Instance { get; private set; }
    private Answer playerAnswer;
    private ObjectPool<AnswerRef> answerRefPool;

    public override void Init()
    {
        base.Init();
        Instance = this;
        answerRefPool = new ObjectPool<AnswerRef>(answerRef, answersContainer);
        
        foreach( Transform answer in answersContainer )
        {
            Destroy( answer.gameObject );
        }
    }

    protected override void UpdateStaticInfo()
    {
        categoryText.text = NavigationUtils.CurrentCategory.Title;
        int questionNumber = QuestionUtils.GetIndexOfQuestion( NavigationUtils.CurrentQuestion ) + 1;
        questionPageNumberText.text = $"p.{questionNumber}";
        footPageNumberText.text = $"—{questionNumber}—";
        
        int categoryNumber = QuestionUtils.GetIndexOfCategory( NavigationUtils.CurrentCategory ) + 1;
        categoryNumberText.text = "CHAPITRE " + Utils.GetRomanNumber( categoryNumber );
        
        questionText.text = NavigationUtils.CurrentQuestion.FullTitle;
    }

    protected override void UpdateApiInfo()
    {
        UserUtils.SetPlayerText( nameText, avatarText );
        avatarImage.sprite = UserUtils.Player.Avatar;
        
        playerAnswer = QuestionUtils.GetPlayerAnswer( NavigationUtils.CurrentQuestion );
        if(playerAnswer == null)
        {
            answerInputField.text = "";
            dateText.text = Utils.FormatDateToReadableString(DateTime.Now.ToString( "yyyy-MM-dd'T'HH:mm:sszzz" ));
        }
        else
        {
            answerInputField.text = QuestionUtils.GetPlayerAnswer( NavigationUtils.CurrentQuestion )?.FullText ?? "";
            dateText.text = Utils.FormatDateToReadableString( playerAnswer.LastUpdated );
        }

        UpdateAnswersUI();
    }

    protected async override Task DoApiCalls()
    {
        await QuestionUtils.RefreshAllAnswers();
    }
    
    private void UpdateAnswersUI()
    {
        bool isAnsweredByFamily = false;

        if (!QuestionUtils.QuestionAnswerMap.ContainsKey(NavigationUtils.CurrentQuestion) || QuestionUtils.QuestionAnswerMap[NavigationUtils.CurrentQuestion].Count == 0)
        {
            answerRefPool.Get(0);
            separatorAnswer.gameObject.SetActive(false);
            return;
        }

        List<Answer> answers = QuestionUtils.QuestionAnswerMap[NavigationUtils.CurrentQuestion];
        List<AnswerRef> answerRefs = answerRefPool.Get(answers.Count);

        for (int i = 0; i < answers.Count; i++)
        {
            if (playerAnswer != null && answers[i].UserId == playerAnswer.UserId) continue;
            answerRefs[i].SetAnswer(answers[i]);
            isAnsweredByFamily = true;
        }

        separatorAnswer.gameObject.SetActive(isAnsweredByFamily);

        Utils.RebuildLayout(answersContainer);
    }

    protected override void ToggleListeners( bool toggle )
    {
        base.ToggleListeners( toggle );
        returnButton.onClick.SetListener( OnReturnButtonClicked, toggle );
        answerInputField.onEndEdit.SetListener( OnEndEdit, toggle );
    }

    private void OnEndEdit( string answer_text )
    {
        SubmitAnswer( answer_text );
    }

    private async void SubmitAnswer( string text )
    {
        if( playerAnswer != null && playerAnswer.FullText == text ) return;
        
        if( text.Length == 0 )
        {
            DeleteAnswer();
            return;
        }

        bool wasAnswerCreated = false;
        Answer currentAnswer = QuestionUtils.GetPlayerAnswer( NavigationUtils.CurrentQuestion );

        if( currentAnswer == null )
        {
            currentAnswer = new Answer()
            {
                Id = -int.Parse( DateTime.Now.ToString( "HHmmssfff" ) ),
                UserId = UserUtils.Player.Id,
                UserName = UserUtils.Player.GetFullName(),
                Question = NavigationUtils.CurrentQuestion,
                QuestionId = NavigationUtils.CurrentQuestion.Id,
            };

            if( !QuestionUtils.QuestionAnswerMap.ContainsKey( NavigationUtils.CurrentQuestion ) )
            {
                QuestionUtils.QuestionAnswerMap[ NavigationUtils.CurrentQuestion ] = new List<Answer>();
            }

            QuestionUtils.QuestionAnswerMap[ NavigationUtils.CurrentQuestion ].Add( currentAnswer );
            wasAnswerCreated = true;
        }

        currentAnswer.FullText = text;
        currentAnswer.LastUpdated = DateTime.Now.ToString( "yyyy-MM-dd'T'HH:mm:sszzz" );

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
    }

    private async void DeleteAnswer()
    {
        Answer currentAnswer = QuestionUtils.GetPlayerAnswer( NavigationUtils.CurrentQuestion );

        if( currentAnswer == null )
            return;

        QuestionUtils.QuestionAnswerMap[ NavigationUtils.CurrentQuestion ].Remove( currentAnswer );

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
            QuestionUtils.Answers[ currentAnswer.Id ].FullText = "";
        }
    }

    private void OnReturnButtonClicked()
    {
        ShowLastScreen();
    }
}