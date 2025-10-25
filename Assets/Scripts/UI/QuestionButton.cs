using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class QuestionButton : MonoBehaviour
{
    [Header("Button")]
    [SerializeField] private Button questionButton;
    [Header("Navigation Modifier")]
    [SerializeField] private EQuestionNavigationType navigationType = EQuestionNavigationType.NONE;
    
    public static readonly UnityEvent<Question, EQuestionNavigationType> questionButtonClickedEvent = new UnityEvent<Question, EQuestionNavigationType>();

    protected Question currentQuestion;
    
    private void Start()
    {
        questionButton.onClick.SetListener( OnQuestionButtonClicked, true );
    }
    
    private void OnQuestionButtonClicked()
    {
        questionButtonClickedEvent.Invoke( currentQuestion, navigationType );
    }
}
