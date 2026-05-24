using System;
using System.Collections.Generic;
using System.Linq;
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
    
    private static List<Category> categoryList = new List<Category>();
    private static List<Question> questionList = new List<Question>();
    private static List<Answer> answerList = new List<Answer>();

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
        CacheUtils.CurrentFetchType =  await CacheUtils.GetFetchType();

        if( !CacheUtils.IsFetchTypeValid( CacheUtils.CurrentFetchType ) )
        {
            Debug.LogWarning( $"Current fetch type {CacheUtils.CurrentFetchType} is less reliable than last fetch type {CacheUtils.LastFetchType}. Aborting fetch to prevent data loss." );
            return;
        }
        
        bool success = true;
        success &= await FetchCategories();
        if(success) success &= await FetchQuestions();
        if(success) success &= await FetchAnswers();
        
        if(!success)
        {
            Debug.LogWarning( "FetchAll encountered errors during data fetching." );
            return;
        }
        
        ClearAllQuestionData();
        ApplyTempData();
        RefreshCategoriesQuestionsLink();
        RefreshQuestionsAnswersLink();
        
        CacheUtils.LastFetchType = CacheUtils.CurrentFetchType;
        Debug.Log( $"RefreshAll done | DataFetchType: -{CacheUtils.CurrentFetchType}- | Category count: {Categories.Count} | Question count: {Questions.Count} | Answer count: {Answers.Count}" );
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

    private async static Task<bool> FetchCategories( )
    {
        List<Category> categoryListTemp;

        if( CacheUtils.CurrentFetchType == EDataFetchType.CACHE )
        {
            categoryListTemp = CacheUtils.LocalSaveData.categories.ConvertAll( save => new Category( save ) );
        }
        else
        {
            List<CategoryDto> categoriesDto;
            if( CacheUtils.CurrentFetchType == EDataFetchType.EXCEL )
            {
                categoriesDto = CSVUtils.GetAllCategoriesDto();
            }
            else
            {
                try
                {
                    categoriesDto = await ApiUtils.GetAllCategories();
                }
                catch( Exception ex )
                {
                    Debug.LogWarning( $"FetchCategories failed: {ex}" );
                    return false;
                }
            }
            
            CacheUtils.LocalSaveData.categories = categoriesDto.ConvertAll( dto => new CategorySave
            {
                data = dto, needSync = false
            } );

            CacheUtils.Save();
            
            categoryListTemp = categoriesDto.ConvertAll( dto => new Category( dto ) );
        }

        categoryList = categoryListTemp;
        return true;
    }

    private async static Task<bool> FetchQuestions( )
    {
        List<Question> questionListTemp;

        if( CacheUtils.CurrentFetchType == EDataFetchType.CACHE )
        {
            questionListTemp = CacheUtils.LocalSaveData.questions.ConvertAll( save => new Question( save ) );
        }
        else
        {
            List<QuestionDto> questionsDto;
            if( CacheUtils.CurrentFetchType == EDataFetchType.EXCEL )
            {
                questionsDto = CSVUtils.GetAllQuestionsDto();
            }
            else
            {
                try
                {
                    questionsDto = await ApiUtils.GetAllQuestions();
                }
                catch( Exception ex )
                {
                    Debug.LogWarning( $"FetchQuestions failed: {ex}" );
                    return false;
                }
            }
            
            CacheUtils.LocalSaveData.questions = questionsDto.ConvertAll( dto => new QuestionSave
            {
                data = dto, needSync = false
            } );

            CacheUtils.Save();
            
            questionListTemp = questionsDto.ConvertAll( dto => new Question( dto ) );
        }
        
        questionList = questionListTemp;
        return true;
    }

    private async static Task<bool> FetchAnswers( )
    {
        List<Answer> answerListTemp;
        
        if( CacheUtils.CurrentFetchType == EDataFetchType.CACHE )
        {
            answerListTemp = CacheUtils.LocalSaveData.answers.ConvertAll( save => new Answer( save ) );
        }
        else
        {
            List<AnswerDto> answersDto;
            if( CacheUtils.CurrentFetchType == EDataFetchType.EXCEL )
            {
                answersDto = CSVUtils.GetAllAnswersDto();
            }
            else
            {
                try
                {
                    await SyncCachedAnswersWithApi();
                    answersDto = await ApiUtils.GetAllAnswers();
                }
                catch( Exception ex )
                {
                    Debug.LogWarning( $"FetchAnswers failed: {ex}" );
                    return false;
                }
            }
            
            CacheUtils.LocalSaveData.answers = answersDto.ConvertAll( dto => new AnswerSave
            {
                data = dto, needSync = false
            } );

            CacheUtils.Save();
            
            answerListTemp = answersDto.ConvertAll( dto => new Answer( dto ) );
        }
        answerList = answerListTemp;
        return true;
    }
    
    private static void ApplyTempData()
    {
        foreach( Category category in categoryList )
        {
            categories[ category.Id ] = category;
        }
        
        foreach( Question question in questionList )
        {
            if( !categories.TryGetValue( question.CategoryId, out Category category ) )
            {
                Debug.LogWarning( $"Question {question.Id} has no valid category (CategoryId: {question.Category?.Id}). Skipping." );
                continue;
            }
            
            question.Category = category;
            questions[ question.Id ] = question;
        }
        
        foreach( Answer answer in answerList )
        {
            if( !questions.TryGetValue( answer.QuestionId, out Question question ) )
            {
                Debug.LogWarning( $"Answer {answer.Id} has no valid question (QuestionId: {answer.QuestionId}). Skipping." );
                continue;
            }
            answer.Question = question;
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
        
        // For now get the last question in the list
        if( questions.Count == 0 ) return null;
        Question lastQuestion = null;
        foreach( Question question in questions.Values )
        {
            lastQuestion = question;
        }
        return lastQuestion;
    }

    public static float GetPercentageOfAnswers( Category category )
    {
        if( category.NumberOfQuestions == 0 ) return 0;

        return Mathf.Round( ( float )category.NumberOfQuestionsAnsweredByPlayer / category.NumberOfQuestions * 100f );
    }

    public static int GetNumberOfAnswersInFamily( Question question )
    {
        if( question == null ) return 0;
        return question.NumberOfAnswers - ( question.AnsweredByPlayer ? 1 : 0 );
    }
    
    public static Answer GetPlayerAnswer( Question question )
    {
        if( question == null ) return null;
        if( !QuestionAnswerMap.ContainsKey( question )) return null;
        
        return QuestionAnswerMap[ question ].FirstOrDefault( answer => answer.UserId == PlayerUtils.Player.Id );
    }

    public async static Task SyncCachedAnswersWithApi()
    {
        foreach( Answer answer in CacheUtils.LocalSaveData.answers.ConvertAll( save => new Answer( save ) ) )
        {
            if( !answer.NeedSync )
                continue;

            if( string.IsNullOrEmpty( answer.FullText ) )
            {
                bool deleteSuccess = await ApiUtils.DeleteAnswer( answer.Id );
                if(!deleteSuccess)
                {
                    Debug.LogWarning( $"Failed to delete cached answer {answer.Id} from API." );
                }
            }
            else
            {
                AnswerResponse response = await ApiUtils.PostAnswer( answer );
                if(response == null || !response.success)
                {
                    Debug.LogWarning( $"Failed to sync cached answer {answer.Id} with API." );
                }
            }
        }
    }
}