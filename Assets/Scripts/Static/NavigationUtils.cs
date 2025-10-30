using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

public static class NavigationUtils
{
    public static Category CurrentCategory { get; set; }
    public static Question CurrentQuestion { get; set; }
    public static Answer CurrentAnswer { get; set; }

    private static List<Question> navigableQuestionList = new List<Question>();
    private static List<Question> possibleNavigableQuestionList = new List<Question>();

    private static List<Question> questionHistory = new List<Question>();
    private static int currentHistoryIndex = -1;
    private static int currentCategoryIndex = 0;

    private static EQuestionNavigationType currentNavigationType;

    public static bool IsNextQuestionPossible { get; private set; }
    public static bool IsPreviousQuestionPossible { get; private set; }

    public static void SetNextQuestion()
    {
        SetNeighborQuestion(1);
    }

    public static void SetPreviousQuestion()
    {
        SetNeighborQuestion(-1);
    }

    private static void SetNeighborQuestion(int i)
    {
        IsPreviousQuestionPossible = navigableQuestionList.Count > 1;
        IsNextQuestionPossible = navigableQuestionList.Count > 1;
        if (possibleNavigableQuestionList.Count == 0)
        {
            possibleNavigableQuestionList = new List<Question>(navigableQuestionList);
        }

        switch (currentNavigationType)
        {
            case EQuestionNavigationType.CATEGORY:
            {
                currentCategoryIndex = (currentCategoryIndex + i + navigableQuestionList.Count)
                    % navigableQuestionList.Count;
                CurrentQuestion = navigableQuestionList[currentCategoryIndex];
                IsPreviousQuestionPossible = true;
                break;
            }

            case EQuestionNavigationType.ANSWERED_BY_FAMILY_RANDOM:
            case EQuestionNavigationType.ALL_RANDOM:
            case EQuestionNavigationType.CATEGORY_RANDOM:
            {
                if (questionHistory.Count > 0 && 
                    currentHistoryIndex + i >= 0 && 
                    currentHistoryIndex + i < questionHistory.Count)
                {
                    currentHistoryIndex += i;
                    CurrentQuestion = questionHistory[currentHistoryIndex];
                }
                else if (i > 0) 
                {
                    if (possibleNavigableQuestionList.Count == 0)
                        possibleNavigableQuestionList = new List<Question>(navigableQuestionList);

                    int randomIndex = Random.Range(0, possibleNavigableQuestionList.Count);
                    CurrentQuestion = possibleNavigableQuestionList[randomIndex];
                    possibleNavigableQuestionList.RemoveAt(randomIndex);

                    questionHistory.Add(CurrentQuestion);
                    currentHistoryIndex = questionHistory.Count - 1;
                }
                else
                {
                    IsPreviousQuestionPossible = false;
                }
                
                IsPreviousQuestionPossible = questionHistory.Count > 0 && currentHistoryIndex > 0;
                break;
            }
        }
    }

    public static void SetNavigationType(EQuestionNavigationType navigation_type, bool set_next_question = false)
    {
        currentNavigationType = navigation_type;
        navigableQuestionList.Clear();
        possibleNavigableQuestionList.Clear();
        questionHistory.Clear();
        currentHistoryIndex = -1;

        switch (currentNavigationType)
        {
            case EQuestionNavigationType.CATEGORY_RANDOM:
            case EQuestionNavigationType.CATEGORY:
                navigableQuestionList = QuestionUtils.CategoryQuestionMap[CurrentCategory];
                break;

            case EQuestionNavigationType.ALL_RANDOM:
                navigableQuestionList = new List<Question>(QuestionUtils.Questions.Values);
                break;
            
            case EQuestionNavigationType.ANSWERED_BY_FAMILY_RANDOM:
                navigableQuestionList = new List<Question>(QuestionUtils.Questions.Values.Where(q => q.NumberOfAnswers > 0));
                break;
                
            case EQuestionNavigationType.NONE:
                navigableQuestionList = new List<Question> { CurrentQuestion };
                break;
        }

        possibleNavigableQuestionList = new List<Question>(navigableQuestionList);
        IsPreviousQuestionPossible = false;
        IsNextQuestionPossible = navigableQuestionList.Count > 1;

        if( set_next_question )
        {
            SetNextQuestion();
            CurrentCategory = CurrentQuestion.Category;
        }
    }
}
