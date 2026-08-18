using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AnswerSearchRef : QuestionButton
{
    [Header("Question Ref")]
    [ SerializeField ] private TMP_Text questionText;
    [ SerializeField ] private TMP_Text answerText;
    [ SerializeField ] private TMP_Text pageNumberText;
    [ SerializeField ] private Image backgroundBorderImage;
    [ SerializeField ] private Image answeredImage;
    [ SerializeField ] private Image unansweredImage;
    [ SerializeField ] private Image avatarImage;
    [ SerializeField ] private TMP_Text avatarText;
    [ SerializeField ] private TMP_Text nameText;
    [ SerializeField ] private TMP_Text dateText;

    private Answer currentAnswer;
    
    private void OnEnable()
    {
        UpdateUI();
    }

    private void UpdateUI()
    {
        if( currentAnswer == null ) return;
        
        answerText.text = currentAnswer.FullText;
        
        dateText.text = Utils.FormatDateToReadableString(currentAnswer.LastUpdated);
    }

    public void SetAnswer( Answer answer )
    {
        currentAnswer = answer;
        currentQuestion = answer.Question;
        questionText.text = answer.Question.FullTitle;
        pageNumberText.text = $"ch.{QuestionUtils.GetIndexOfCategory(answer.Question.Category) + 1} - p.{QuestionUtils.GetIndexOfQuestion(answer.Question) + 1}";
        backgroundBorderImage.color = answer.Question.Category.IconBackgroundColor;
        answeredImage.color = answer.Question.Category.IconBackgroundColor;

        bool answeredByPlayer = answer.UserId == UserUtils.Player.Id;
        answeredImage.gameObject.SetActive(answeredByPlayer);
        unansweredImage.gameObject.SetActive(!answeredByPlayer);

        if (answeredByPlayer)
        {
            SetDefaultUserDetails();
        }
        else
        {
            SetRandomUserDetails();
        }
        
        UpdateUI();
    }

    private void SetRandomUserDetails()
    {
        User randomUser = UserUtils.GetRandomUserInfo();
        avatarText.text = randomUser.FirstName.Length > 0 ? randomUser.FirstName[0].ToString().ToUpper() : "X";
        avatarImage.sprite = randomUser.Avatar;
        nameText.text = randomUser.GetPlayerFullName();
    }

    private void SetDefaultUserDetails()
    {
        avatarText.text = "U";
        nameText.text = "Utilisateur (Vous)";
    }
}