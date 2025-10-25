using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class QuestionRef : MonoBehaviour
{
    [SerializeField] private Button questionButton;
    [ SerializeField ] private TMP_Text questionText;
    [ SerializeField ] private TMP_Text numberOfAnswersText;
    [ SerializeField ] private GameObject answeredPill;
    [ SerializeField ] private GameObject unansweredPill;
    [ SerializeField ] private Image backgroundImage;
    
    public static readonly UnityEvent<Question> questionRefClickedEvent = new UnityEvent<Question>();

    private Question currentQuestion;
    
    private void Start()
    {
        questionButton.onClick.SetListener( OnQuestionRefClicked, true );
    }

    private void OnQuestionRefClicked()
    {
        questionRefClickedEvent.Invoke( currentQuestion );
    }
    
    public void SetQuestion( Question question )
    {
        currentQuestion = question;
        questionText.text = question.ShortTitle;
        numberOfAnswersText.text = question.NumberOfAnswers.ToString();
        RefreshBackgroundImageAlpha( question.AnsweredByPlayer );
        RefreshPillShowed( question.AnsweredByPlayer );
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