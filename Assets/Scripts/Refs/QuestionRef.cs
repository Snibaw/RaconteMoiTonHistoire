using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class QuestionRef : QuestionButton
{
    [Header("Question Ref")]
    [ SerializeField ] private TMP_Text questionText;
    [ SerializeField ] private TMP_Text answerText;
    [ SerializeField ] private GameObject unAnsweredText;
    [ SerializeField ] private TMP_Text pageNumberText;
    [ SerializeField ] private Image backgroundBorderImage;
    [ SerializeField ] private Image answeredImage;
    [ SerializeField ] private Image unansweredImage;

    private void OnEnable()
    {
        if( currentQuestion != null )
        {
            UpdateUI();
        }
    }

    public void SetQuestion( Question question )
    {
        currentQuestion = question;
        questionText.text = question.FullTitle;
        
        pageNumberText.text = $"p.{QuestionUtils.GetIndexOfQuestion(question.Id) + 1}";

        if( NavigationUtils.CurrentCategory != null ) // Not independent question
        {
            backgroundBorderImage.color = NavigationUtils.CurrentCategory.IconBackgroundColor;
            answeredImage.color = NavigationUtils.CurrentCategory.IconBackgroundColor;
        }
        
        UpdateUI();
    }
    
    private void UpdateUI()
    {
        //TODO : Ajouter le bon nombre d'answers QuestionUtils.GetNumberOfAnswersInFamily(currentQuestion).ToString() + un asnwer Display;
        Answer answer = QuestionUtils.GetPlayerAnswer( currentQuestion.Id );
        bool isAnswered = answer != null && !string.IsNullOrEmpty( answer.FullText );
        answerText.gameObject.SetActive( isAnswered );
        answerText.text = isAnswered ? answer.FullText : string.Empty;
        unAnsweredText.SetActive( !isAnswered );
        
        answeredImage.gameObject.SetActive( isAnswered );
        unansweredImage.gameObject.SetActive( !isAnswered );
    }
}