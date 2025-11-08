using UnityEngine;
using UnityEngine.Events;

public class RandomQuestionPopUp : PopUp
{
    [HideInInspector]
    public UnityEvent<Question, EQuestionNavigationType> onRandomQuestionClicked = new UnityEvent<Question, EQuestionNavigationType>();
    
    protected override void ToggleListeners(bool toggle)
    {
        base.ToggleListeners(toggle);
        
        QuestionButton.questionButtonClickedEvent.SetListener(OnRandomQuestionButtonClicked, toggle);
    }

    private void OnRandomQuestionButtonClicked( Question question, EQuestionNavigationType navigation_type )
    {
        onRandomQuestionClicked.Invoke( question, navigation_type );
    }
}
