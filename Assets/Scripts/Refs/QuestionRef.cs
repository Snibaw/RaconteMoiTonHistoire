using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class QuestionRef : MonoBehaviour
{
    [ SerializeField ] private TMP_Text questionText;
    [ SerializeField ] private TMP_Text numberOfAnswersText;
    [ SerializeField ] private GameObject answeredPill;
    [ SerializeField ] private GameObject unansweredPill;
    [ SerializeField ] private Image backgroundImage;
    
    public void SetQuestion( Question question )
    {
        questionText.text = question.ShortTitle;
        numberOfAnswersText.text = question.NumberOfAnswers.ToString();
        RefreshBackgroundImageAlpha( question.PlayerAnswered );
        RefreshPillShowed( question.PlayerAnswered );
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