using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DailyQuestionRef : QuestionButton
{
    [Header("Question Ref")]
    [ SerializeField ] private TMP_Text questionText;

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

        UpdateUI();
    }
    
    private void UpdateUI()
    {
        //TODO : Ajouter la vérification si on a répondu ou pas
    }
}