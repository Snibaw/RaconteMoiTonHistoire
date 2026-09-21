using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ProfileScreenController : BasicScreenController
{
    [ SerializeField ] private Image avatarImage;
    [ SerializeField ] private TMP_Text avatarText;
    [ SerializeField ] private RectTransform nameParent;
    [ SerializeField ] private TMP_Text nameText;
    [ SerializeField ] private TMP_Text idText;
    [ SerializeField ] private Button returnButton;
    [ Header( "Stats" ) ]
    [ SerializeField ] private TMP_Text numberOfPagesWritten;
    [ SerializeField ] private TMP_Text numberOfFamilies;
    [ SerializeField ] private TMP_Text numberOfDaysSinceCreation;
    [ Header( "Souvenirs" ) ]
    [ SerializeField ] private AnswerSearchRef answerRefPrefab;
    [ SerializeField ] private RectTransform souvenirsContainer;
    [ Header( "Rename PopUp" ) ]
    [ SerializeField ] private Button renameButton;
    [ SerializeField ] private TextInputPopUp renamePopUp;

    public static ProfileScreenController Instance { get; private set; }
    private ObjectPool<AnswerSearchRef> answerSearchRefPool;
    private User currentUser;
    
    public override void Init()
    {
        base.Init();
        Instance = this;
        
        answerSearchRefPool = new ObjectPool<AnswerSearchRef>(answerRefPrefab, souvenirsContainer);
        
        foreach( Transform answer in souvenirsContainer )
        {
            Destroy( answer.gameObject );
        }
        
        renamePopUp.Hide();
    }

    protected override void UpdateStaticInfo()
    {
        renameButton.gameObject.SetActive( UserUtils.Player.Id == currentUser.Id );
    }

    protected override void UpdateApiInfo()
    {
        UserUtils.SetUserText( currentUser.GetFullName(), nameText, avatarText );
        avatarImage.sprite = currentUser.Avatar;
        
        idText.text = $"Id : {currentUser.Id}";
        
        numberOfPagesWritten.text = QuestionUtils.GetTotalUserAnswers(currentUser.Id).ToString();
        numberOfFamilies.text = UserUtils.Player.Id == currentUser.Id ? FamilyUtils.Families.Count.ToString() : "???"; // TODO : Calculate number of families for other users
        numberOfDaysSinceCreation.text = "???"; //TODO : Calculate days since creation
        
        CreateSouvenirsContainers();
        
        Utils.RebuildLayout(nameParent);
    }

    protected override Task DoApiCalls()
    {
        return Task.CompletedTask; // TODO : Add API calls to fetch user data if needed
    }

    public void SetUser( int id )
    {
        currentUser = UserUtils.GetUserLocalInfo( id );
    }
    
    protected override void OnShow()
    {
        currentUser ??= UserUtils.Player;
        returnButton.gameObject.SetActive( UserUtils.Player.Id != currentUser.Id );
        
        base.OnShow();
    
        renamePopUp.Hide();
    }
    
    protected override void ToggleListeners( bool toggle )
    {
        base.ToggleListeners( toggle );
        QuestionButton.questionButtonClickedEvent.SetListener( OnQuestionButtonClicked, toggle );
        renameButton.onClick.SetListener( OnRenameButtonClicked, toggle );
        returnButton.onClick.SetListener( OnReturnButtonClicked, toggle );
    }

    private void OnQuestionButtonClicked( Question question, EQuestionNavigationType navigation_type )
    {
        NavigationUtils.CurrentQuestion = question;
        NavigationUtils.CurrentCategory = question.Category;
        NavigationUtils.SetNavigationType( navigation_type );
        Show( QuestionScreenController.Instance );
    }

    private void CreateSouvenirsContainers()
    {
        List<Answer> answers = QuestionUtils.GetLatestAnswersWithUserId(currentUser.Id, 20);
        List<AnswerSearchRef> answerRefs = answerSearchRefPool.Get(answers.Count);

        for (int i = 0; i < answers.Count; i++)
        {
            answerRefs[i].SetAnswer(answers[i]);
        }
    }
    
    private void OnRenameButtonClicked()
    {
        ToggleListeners( false );
        renamePopUp.Show();
        renamePopUp.onConfirmButtonClicked.SetListener( OnPopUpConfirmButtonClicked, true );
        renamePopUp.onCloseButtonClicked.SetListener( OnPopUpCloseButtonClicked, true );
    }
    
    private void OnReturnButtonClicked()
    {
        ShowLastScreen();
    }
    
    private void OnPopUpCloseButtonClicked()
    {
        renamePopUp.onConfirmButtonClicked.SetListener( OnPopUpConfirmButtonClicked, false );
        renamePopUp.onCloseButtonClicked.SetListener( OnPopUpCloseButtonClicked, false );
        renamePopUp.Hide();
        ToggleListeners( true );
    }
    
    private async void OnPopUpConfirmButtonClicked( List<string> newName )
    {
        renamePopUp.ToggleListeners( false );
        renamePopUp.ToggleConfirmButton(false);
        
        try
        {
            UserDto newPlayer = await ApiUtils.RenamePlayer( newName[0], newName[1] );
            await UserUtils.FetchPlayer();
            UpdateApiInfo();
            OnPopUpCloseButtonClicked();
            Debug.Log( $"Player renamed to {newPlayer.firstname} {newPlayer.lastname}" );
        }
        catch( Exception ex )
        {
            Debug.LogError( $"Failed to rename player: {ex.Message}" );
            renamePopUp.ToggleListeners( true );
            renamePopUp.ToggleConfirmButton( true );
        }
    }
}