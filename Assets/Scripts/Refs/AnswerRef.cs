using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class AnswerRef : MonoBehaviour
{
    public static readonly UnityEvent<Answer> answerButtonClickedEvent = new UnityEvent<Answer>();

    protected Answer currentAnswer;
    
    [Header("Answer Ref")]
    [ SerializeField ] private Button answerButton;
    [ SerializeField ] private TMP_Text answerText;
    [ SerializeField ] private TMP_Text questionText;
    
    private void Start()
    {
        answerButton.onClick.SetListener( OnAnswerButtonClicked, true );
    }
    
    private void OnAnswerButtonClicked()
    {
        answerButtonClickedEvent.Invoke( currentAnswer );
    }
    
    public void SetAnswer( Answer answer )
    {
        currentAnswer = answer;
        answerText.text = answer.FullText;
        questionText.text = answer.Question.ShortTitle;
    }
}