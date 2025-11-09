using System.Globalization;
using TMPro;
using UnityEngine;

public class RandomQuestionsRef : QuestionButton
{
    [ SerializeField ] private TMP_Text numberOfQuestionsText;
    private float numberOfQuestions;
    
    private void OnEnable()
    {
        numberOfQuestions = NavigationUtils.GetNavigableQuestionList( navigationType ).Count;
        numberOfQuestionsText.text = numberOfQuestions.ToString( CultureInfo.CurrentCulture );
        
        questionButton.interactable = numberOfQuestions > 0;
    }
}
