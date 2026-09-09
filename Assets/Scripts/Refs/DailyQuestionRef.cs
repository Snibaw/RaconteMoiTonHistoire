using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DailyQuestionRef : QuestionButton
{
    [Header("Question Ref")]
    [ SerializeField ] private TMP_Text questionText;
    
    
    public void SetQuestion( Question question )
    {
        currentQuestion = question;
        questionText.text = question.FullTitle;
    }
}