using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class QuestionRef : QuestionButton
{
    [Header("Question Ref")]
    [ SerializeField ] private TMP_Text titleText;
    [ SerializeField ] private TMP_Text questionText;
    [ SerializeField ] private FamilyMemberDisplay familyMemberDisplay;
    [ SerializeField ] private GameObject answeredImage;
    [ SerializeField ] private Image backgroundBorderImage;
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
        titleText.text = question.ShortTitle; 
        questionText.text = question.FullTitle;
        unansweredImage.color = question.Category.IconBackgroundColor;
        backgroundBorderImage.color = question.Category.IconBackgroundColor;
        UpdateUI();
    }
    
    private void UpdateUI()
    {
        //TODO : Ajouter le bon nombre d'answers QuestionUtils.GetNumberOfAnswersInFamily(currentQuestion).ToString();
        familyMemberDisplay.Init( UnityEngine.Random.Range( 0, 5 ));
        RefreshPillShowed( currentQuestion.AnsweredByPlayer );
    }
    

    private void RefreshPillShowed(bool is_answered)
    {
        answeredImage.SetActive(is_answered);
    }
}