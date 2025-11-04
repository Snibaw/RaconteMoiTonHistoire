using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public static class QuestionUtils
{
    private static Question dailyQuestion;
    private static Dictionary<int, Category> categories = new Dictionary<int, Category>();
    private static Dictionary<int, Question> questions = new Dictionary<int, Question>();
    private static Dictionary<int, Answer> answers = new Dictionary<int, Answer>();
    private static Dictionary<Category, List<Question>> categoryQuestionMap = new Dictionary<Category, List<Question>>();
    private static Dictionary<Question, List<Answer>> questionAnswerMap = new Dictionary<Question, List<Answer>>();

    public static Dictionary<int, Category> Categories => categories;
    public static Dictionary<int, Question> Questions => questions;
    public static Dictionary<int, Answer> Answers => answers;
    public static Dictionary<Category, List<Question>> CategoryQuestionMap => categoryQuestionMap;
    public static Dictionary<Question, List<Answer>> QuestionAnswerMap => questionAnswerMap;

    public static Question DailyQuestion
    {
        get
        {
            if( dailyQuestion == null ) // TODO : add OR date is yesterday or before
            {
                dailyQuestion = GetDailyQuestion();
            }

            return dailyQuestion;
        }
    }

    public async static Task FetchAll()
    {
        ClearAllQuestionData();
        EDataFetchType fetchType = await CacheUtils.GetFetchType();
        await FetchCategories( fetchType );
        await FetchQuestions( fetchType );
        await FetchAnswers( fetchType );
        RefreshCategoriesQuestionsLink();
        RefreshQuestionsAnswersLink();
    }

    private static void ClearAllQuestionData()
    {
        PlayerUtils.TotalAnsweredQuestions = 0;
        categories.Clear();
        questions.Clear();
        answers.Clear();
        categoryQuestionMap.Clear();
        questionAnswerMap.Clear();
    }

    private async static Task FetchCategories( EDataFetchType fetch_type )
    {
        List<Category> categoryList = new List<Category>();

        switch( fetch_type )
        {
            case EDataFetchType.API:
                try
                {
                    List<CategoryDto> categoriesDto = await ApiUtils.GetAllCategories();
                    categoryList = categoriesDto.ConvertAll( dto => new Category( dto ) );

                    CacheUtils.LocalSaveData.categories = categoriesDto.ConvertAll( dto => new CategorySave
                    {
                        data = dto, isSynced = true
                    } );

                    CacheUtils.Save();
                }
                catch( Exception ex )
                {
                    Debug.LogWarning( $"FetchCategories failed: {ex}" );
                    await FetchCategories( CacheUtils.Exists() ? EDataFetchType.CACHE : EDataFetchType.EXCEL );
                    return;
                }

                break;
            case EDataFetchType.CACHE:
                categoryList = CacheUtils.LocalSaveData.categories.ConvertAll( save => new Category( save ) );
                break;
            case EDataFetchType.EXCEL:
                categoryList = CSVUtils.GetAllCategories();
                break;
        }

        foreach( Category category in categoryList )
        {
            categories[ category.Id ] = category;
        }
    }

    private async static Task FetchQuestions( EDataFetchType fetch_type )
    {
        List<Question> questionList = new List<Question>();

        switch( fetch_type )
        {
            case EDataFetchType.API:
                try
                {
                    List<QuestionDto> questionsDto = await ApiUtils.GetAllQuestions();
                    questionList = questionsDto.ConvertAll( dto => new Question( dto ) );

                    CacheUtils.LocalSaveData.questions = questionsDto.ConvertAll( dto => new QuestionSave
                    {
                        data = dto, isSynced = true
                    } );

                    CacheUtils.Save();
                }
                catch( Exception ex )
                {
                    Debug.LogWarning( $"FetchQuestions failed: {ex}" );
                    await FetchQuestions( CacheUtils.Exists() ? EDataFetchType.CACHE : EDataFetchType.EXCEL );
                    return;
                }

                break;
            case EDataFetchType.CACHE:
                questionList = CacheUtils.LocalSaveData.questions.ConvertAll( save => new Question( save ) );
                break;
            case EDataFetchType.EXCEL:
                questionList = CSVUtils.GetAllQuestions();
                break;
        }

        foreach( Question question in questionList )
        {
            //Init
            if( !categories.ContainsKey( question.Category.Id ) ) continue;
            question.Category = categories[ question.Category.Id ];

            questions[ question.Id ] = question;
        }
    }

    private async static Task FetchAnswers( EDataFetchType fetch_type )
    {
        List<Answer> answerList = new List<Answer>();

        switch( fetch_type )
        {
            case EDataFetchType.API:
                try
                {
                    List<AnswerDto> answersDto = await ApiUtils.GetAllAnswers();
                    answerList = answersDto.ConvertAll( dto => new Answer( dto ) );

                    CacheUtils.LocalSaveData.answers = answersDto.ConvertAll( dto => new AnswerSave
                    {
                        data = dto, isSynced = true
                    } );

                    CacheUtils.Save();
                }
                catch( Exception ex )
                {
                    Debug.LogWarning( $"FetchAnswers failed: {ex}" );
                    await FetchAnswers( CacheUtils.Exists() ? EDataFetchType.CACHE : EDataFetchType.EXCEL );
                    return;
                }

                break;
            case EDataFetchType.CACHE:
                answerList = CacheUtils.LocalSaveData.answers.ConvertAll( save => new Answer( save ) );
                break;
            case EDataFetchType.EXCEL:
                answerList = CSVUtils.GetAllAnswers();
                break;
        }

        foreach( Answer answer in answerList )
        {
            //Init
            if( !questions.ContainsKey( answer.Question.Id ) ) continue;
            answer.Question = questions[ answer.Question.Id ];

            answers[ answer.Id ] = answer;
        }
    }

    private static void RefreshCategoriesQuestionsLink()
    {
        foreach( Question question in Questions.Values )
        {
            if( !categoryQuestionMap.ContainsKey( question.Category ) )
            {
                categoryQuestionMap[ question.Category ] = new List<Question>();
            }

            categoryQuestionMap[ question.Category ].Add( question );

            //Add to number of questions in category
            question.Category.NumberOfQuestions++;
        }
    }

    private static void RefreshQuestionsAnswersLink()
    {
        foreach( Answer answer in Answers.Values )
        {
            if( !questionAnswerMap.ContainsKey( answer.Question ) )
            {
                questionAnswerMap[ answer.Question ] = new List<Answer>();
            }

            questionAnswerMap[ answer.Question ].Add( answer );

            answer.Question.NumberOfAnswers++;

            if( !answer.Question.AnsweredByPlayer )
            {
                //TODO : Change when multiplayer
                //It's the player's answer
                answer.Question.AnsweredByPlayer = true;
                answer.Question.Category.NumberOfQuestionsAnsweredByPlayer++;

                PlayerUtils.TotalAnsweredQuestions++;
            }
        }
    }

    private static Question GetDailyQuestion()
    {
        //TODO : implement real daily question
        return Questions[ 1 ];
    }

    public static float GetPercentageOfAnswers( Category category )
    {
        if( category.NumberOfQuestions == 0 ) return 0;

        return Mathf.Round( ( float )category.NumberOfQuestionsAnsweredByPlayer / category.NumberOfQuestions * 100f );
    }

    public static int GetCurrentQuestionIndexInCurrentCategory()
    {
        if( NavigationUtils.CurrentCategory == null || NavigationUtils.CurrentQuestion == null )
        {
            Debug.LogWarning( "Current category or current question is null." );
            return -1;
        }

        return categoryQuestionMap[ NavigationUtils.CurrentCategory ].IndexOf( NavigationUtils.CurrentQuestion );
    }
}