using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class QuestionRef : QuestionButton
{
    [Header("Question Ref")]
    [ SerializeField ] private TMP_Text questionText;
    [ SerializeField ] private TMP_Text question2Text;
    [ SerializeField ] private TMP_Text numberOfAnswersText;
    [ SerializeField ] private GameObject answeredPill;
    [ SerializeField ] private GameObject unansweredPill;
    [ SerializeField ] private Image backgroundImage;

    private void OnEnable()
    {
        if( currentQuestion != null )
        {
            RefreshQuestionUI();
        }
    }

    public void SetQuestion( Question question, bool show_both_title = false )
    {
        currentQuestion = question;
        questionText.text = question.ShortTitle;
        if(show_both_title) question2Text.text = question.FullTitle;
        RefreshQuestionUI();
    }
    
    private void RefreshQuestionUI()
    {
        numberOfAnswersText.text = QuestionUtils.GetNumberOfAnswersInFamily(currentQuestion).ToString();
        RefreshBackgroundImageAlpha( currentQuestion.AnsweredByPlayer );
        RefreshPillShowed( currentQuestion.AnsweredByPlayer );
    }

    private void RefreshBackgroundImageAlpha( bool is_answered )
    {
        Color color = backgroundImage.color;
        color.a = is_answered ? ReferenceManager.Instance.ReferenceSo.ParamsSo.AnsweredAlpha : ReferenceManager.Instance.ReferenceSo.ParamsSo.UnansweredAlpha;
        backgroundImage.color = color;
    }

    private void RefreshPillShowed(bool is_answered)
    {
        answeredPill.SetActive(is_answered);
        unansweredPill.SetActive(!is_answered);
    }
}