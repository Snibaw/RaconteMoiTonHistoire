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
        int questionNumber = QuestionUtils.GetIndexOfQuestion( NavigationUtils.CurrentQuestion.Id ) + 1;
        questionPageNumberText.text = $"p.{questionNumber}";
        footPageNumberText.text = $"—{questionNumber}—";
        
        int categoryNumber = QuestionUtils.GetIndexOfCategory( NavigationUtils.CurrentCategory.Id ) + 1;
        categoryNumberText.text = "CHAPITRE " + Utils.GetRomanNumber( categoryNumber );
        
        questionText.text = NavigationUtils.CurrentQuestion.FullTitle;
    }

    protected override void UpdateApiInfo()
    {
        UserUtils.SetPlayerText( nameText, avatarText );
        avatarImage.sprite = UserUtils.Player.Avatar;
        
        playerAnswer = QuestionUtils.GetPlayerAnswer( NavigationUtils.CurrentQuestion.Id );
        if(playerAnswer == null)
        {
            answerInputField.text = "";
            dateText.text = Utils.FormatDateToReadableString(DateTime.Now.ToString( "yyyy-MM-dd'T'HH:mm:sszzz" ));
        }
        else
        {
            answerInputField.text = QuestionUtils.GetPlayerAnswer( NavigationUtils.CurrentQuestion.Id )?.FullText ?? "";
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

        if (!QuestionUtils.QuestionAnswerMap.ContainsKey(NavigationUtils.CurrentQuestion.Id) || QuestionUtils.QuestionAnswerMap[NavigationUtils.CurrentQuestion.Id].Count == 0)
        {
            answerRefPool.Get(0);
            separatorAnswer.gameObject.SetActive(false);
            return;
        }

        List<Answer> answers = new List<Answer>(QuestionUtils.QuestionAnswerMap[NavigationUtils.CurrentQuestion.Id]);
        if(playerAnswer != null) answers.RemoveAll(answer => answer.UserId == playerAnswer.UserId);
        List<AnswerRef> answerRefs = answerRefPool.Get(answers.Count);

        for (int i = 0; i < answers.Count; i++)
        {
            answerRefs[i].SetAnswer(answers[i]);
            isAnsweredByFamily = true;
        }

        separatorAnswer.gameObject.SetActive(isAnsweredByFamily);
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

        if( playerAnswer == null )
        {
            playerAnswer = new Answer()
            {
                Id = -int.Parse( DateTime.Now.ToString( "HHmmssfff" ) ),
                UserId = UserUtils.Player.Id,
                UserName = UserUtils.Player.GetFullName(),
                Question = NavigationUtils.CurrentQuestion,
                QuestionId = NavigationUtils.CurrentQuestion.Id,
            };

            if( !QuestionUtils.QuestionAnswerMap.ContainsKey( NavigationUtils.CurrentQuestion.Id ) )
            {
                QuestionUtils.QuestionAnswerMap[ NavigationUtils.CurrentQuestion.Id ] = new List<Answer>();
            }

            QuestionUtils.QuestionAnswerMap[ NavigationUtils.CurrentQuestion.Id ].Add( playerAnswer );
            wasAnswerCreated = true;
        }

        playerAnswer.FullText = text;
        playerAnswer.LastUpdated = DateTime.Now.ToString( "yyyy-MM-dd'T'HH:mm:sszzz" );
        
        
        try
        {
            IdResponse response = await ApiUtils.PostAnswer( playerAnswer.QuestionId, playerAnswer.FullText );

            if( response is not { success: true } )
            {
                Debug.LogError( $"Error Post answer {playerAnswer.Id}, success: {response.success}, questionId: {playerAnswer.QuestionId}" );
                return;
            }
                

            Debug.Log( $"Answer post {playerAnswer.Id} success: {response.success}, id: {response.id}" );
            playerAnswer.Id = response.id;
                
            if( wasAnswerCreated )
            {
                QuestionUtils.Answers.TryAdd( playerAnswer.Id, playerAnswer );
            }
        }
        catch( Exception e )
        {
            Console.WriteLine( e );
        }
    }

    private async void DeleteAnswer()
    {
        Answer currentAnswer = QuestionUtils.GetPlayerAnswer( NavigationUtils.CurrentQuestion.Id );

        if( currentAnswer == null )
            return;

        QuestionUtils.QuestionAnswerMap[ NavigationUtils.CurrentQuestion.Id ].Remove( currentAnswer );
        
        try
        {
            await ApiUtils.DeleteAnswer( currentAnswer.Id );
            QuestionUtils.Answers.Remove( currentAnswer.Id );
        }
        catch( Exception e )
        {
            Console.WriteLine( e );
        }
    }

    private void OnReturnButtonClicked()
    {
        ShowLastScreen();
    }
}