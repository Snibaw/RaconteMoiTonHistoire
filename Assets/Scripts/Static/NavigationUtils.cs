using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

public static class NavigationUtils
{
    public static EScreenType CurrentScreenType { get; set; }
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
    public static EQuestionNavigationType CurrentNavigationType => currentNavigationType;

    public static Category GetNextCategory()
    {
        return GetNeighborCategory( 1 );
    }

    public static Category GetPreviousCategory()
    {
        return GetNeighborCategory( -1 );
    }

    private static Category GetNeighborCategory( int i )
    {
        List<Category> categories = QuestionUtils.Categories.Values.ToList();
        int currentIndex = categories.IndexOf( CurrentCategory );
        int neighborIndex = ( currentIndex + i + categories.Count ) % categories.Count;
        return categories[ neighborIndex ];
    }

    public static void SetNextQuestion()
    {
        SetNeighborQuestion( 1 );
    }

    public static void SetPreviousQuestion()
    {
        SetNeighborQuestion( -1 );
    }

    private static void SetNeighborQuestion( int i )
    {
        IsPreviousQuestionPossible = navigableQuestionList.Count > 1;
        IsNextQuestionPossible = navigableQuestionList.Count > 1;

        if( possibleNavigableQuestionList.Count == 0 )
        {
            possibleNavigableQuestionList = new List<Question>( navigableQuestionList );
        }

        switch( currentNavigationType )
        {
            case EQuestionNavigationType.CATEGORY:
            {
                currentCategoryIndex = ( navigableQuestionList.IndexOf(CurrentQuestion) + i + navigableQuestionList.Count )
                    % navigableQuestionList.Count;

                CurrentQuestion = navigableQuestionList[ currentCategoryIndex ];
                IsPreviousQuestionPossible = true;
                break;
            }

            case EQuestionNavigationType.UNANSWERED_RANDOM:
            case EQuestionNavigationType.ANSWERED_BY_FAMILY_RANDOM:
            case EQuestionNavigationType.ANSWERED_RANDOM:
            case EQuestionNavigationType.ALL_RANDOM:
            case EQuestionNavigationType.CATEGORY_RANDOM:
            {
                if( questionHistory.Count > 0 &&
                    currentHistoryIndex + i >= 0 &&
                    currentHistoryIndex + i < questionHistory.Count )
                {
                    currentHistoryIndex += i;
                    CurrentQuestion = questionHistory[ currentHistoryIndex ];
                }
                else if( i > 0 )
                {
                    if( possibleNavigableQuestionList.Count == 0 )
                        possibleNavigableQuestionList = new List<Question>( navigableQuestionList );

                    int randomIndex = Random.Range( 0, possibleNavigableQuestionList.Count );
                    CurrentQuestion = possibleNavigableQuestionList[ randomIndex ];
                    possibleNavigableQuestionList.RemoveAt( randomIndex );

                    questionHistory.Add( CurrentQuestion );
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

    public static void SetNavigationType( EQuestionNavigationType navigation_type, bool set_next_question = false )
    {
        currentNavigationType = navigation_type;
        navigableQuestionList.Clear();
        possibleNavigableQuestionList.Clear();
        questionHistory.Clear();
        currentHistoryIndex = -1;

        navigableQuestionList = new List<Question>( GetNavigableQuestionList( navigation_type ) );
        
        possibleNavigableQuestionList = new List<Question>( navigableQuestionList );
        IsPreviousQuestionPossible = navigation_type == EQuestionNavigationType.CATEGORY;
        IsNextQuestionPossible = navigableQuestionList.Count > 1;

        if( set_next_question )
        {
            SetNextQuestion();
            CurrentCategory = CurrentQuestion.Category;
        }
        else
        {
            questionHistory.Add( CurrentQuestion );
            currentHistoryIndex = questionHistory.Count - 1;
        }
    }

    public static List<Question> GetNavigableQuestionList( EQuestionNavigationType navigation_type )
    {
        switch( navigation_type )
        {
            case EQuestionNavigationType.CATEGORY_RANDOM:
            case EQuestionNavigationType.CATEGORY:
                return QuestionUtils.CategoryQuestionMap[ CurrentCategory ];

            case EQuestionNavigationType.ALL_RANDOM:
                return new List<Question>( QuestionUtils.Questions.Values );

            case EQuestionNavigationType.ANSWERED_RANDOM:
                return new List<Question>( QuestionUtils.Questions.Values.Where( q => q.AnsweredByPlayer ) );

            case EQuestionNavigationType.ANSWERED_BY_FAMILY_RANDOM:
                return new List<Question>( QuestionUtils.Questions.Values.Where( q => q.NumberOfAnswers > 0 && q.AnsweredByPlayer == false ) );

            case EQuestionNavigationType.UNANSWERED_RANDOM:
                return new List<Question>( QuestionUtils.Questions.Values.Where( q => q.NumberOfAnswers == 0 ) );

            case EQuestionNavigationType.NONE:
                return new List<Question>
                {
                    CurrentQuestion
                };
        }

        return new List<Question>();
    }

    public static int GetCurrentQuestionIndexInCurrentNavigation()
    {
        return GetQuestionIndexInCurrentNavigation( CurrentQuestion );
    }

    public static int GetQuestionIndexInCurrentNavigation( Question question )
    {
        return navigableQuestionList.IndexOf( question ) + 1;
    }

    public static int GetTotalQuestionsInCurrentNavigation()
    {
        return navigableQuestionList.Count;
    }
}