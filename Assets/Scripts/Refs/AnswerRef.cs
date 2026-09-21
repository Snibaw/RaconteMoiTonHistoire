using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class AnswerRef : MonoBehaviour
{
    public static readonly UnityEvent<Answer> answerButtonClickedEvent = new UnityEvent<Answer>();

    protected Answer currentAnswer;

    [ Header( "Answer Ref" ) ]
    [ SerializeField ] private Image avatarImage;
    [ SerializeField ] private TMP_Text avatarText;
    [ SerializeField ] private TMP_Text nameText;
    [ SerializeField ] private TMP_Text dateText;
    [ SerializeField ] private TMP_Text answerText;
    [ SerializeField ] private TMP_Text pageNumberText;
    [ SerializeField ] private Button answerButton;
    [ SerializeField ] private Button profileButton;

    private void Start()
    {
        answerButton.onClick.SetListener( OnAnswerButtonClicked, true );
        profileButton.onClick.SetListener( OnProfileButtonClicked, true );
    }

    private void OnEnable()
    {
        if( currentAnswer != null )
        {
            UpdateUI();
        }
    }

    private void OnAnswerButtonClicked()
    {
        answerButtonClickedEvent.Invoke( currentAnswer );
    }
    
    private void OnProfileButtonClicked()
    {
        ProfileScreenController.Instance.SetUser( currentAnswer.UserId );
        BasicScreenController.ShowScreenOfType( EScreenType.PROFILE );
    }

    public void SetAnswer( Answer answer )
    {
        currentAnswer = answer;
        UpdateUI();
    }

    private void UpdateUI()
    {
        User user = UserUtils.GetUserLocalInfo( currentAnswer.UserId );
        UserUtils.SetUserText(user.GetFullName(), nameText, avatarText);
        avatarImage.sprite = user.Avatar;
        dateText.text = Utils.FormatDateToReadableString(currentAnswer.LastUpdated);
        answerText.text = currentAnswer.FullText;
        pageNumberText.text = $"§.{QuestionUtils.GetIndexOfAnswer(currentAnswer.Id) + 1}";
    }
}