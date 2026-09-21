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
    private static Dictionary<int, List<Question>> categoryQuestionMap = new Dictionary<int, List<Question>>();
    private static Dictionary<int, List<Answer>> questionAnswerMap = new Dictionary<int, List<Answer>>();
    
    private static List<Category> categoryList = new List<Category>();
    private static List<Question> questionList = new List<Question>();
    private static List<Answer> answerList = new List<Answer>();

    public static List<Category> CategoryList => categoryList;
    public static List<Question> QuestionList => questionList;
    public static List<Answer> AnswerList => answerList;

    public static Dictionary<int, Category> Categories => categories;
    public static Dictionary<int, Question> Questions => questions;
    public static Dictionary<int, Answer> Answers => answers;
    public static Dictionary<int, List<Question>> CategoryQuestionMap => categoryQuestionMap;
    public static Dictionary<int, List<Answer>> QuestionAnswerMap => questionAnswerMap;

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
        
        Debug.Log( $"RefreshAll done | Category count: {Categories.Count} | Question count: {Questions.Count} | Answer count: {Answers.Count}" );
    }

    public async static Task RefreshAllAnswers()
    {
        try
        {
            if(!await FetchAnswers())
            {
                Debug.LogWarning( "FetchAllAnswers encountered errors during data fetching." );
                return;
            }
        
            answers.Clear();
            questionAnswerMap.Clear();
        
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

            RefreshQuestionsAnswersLink();
        }
        catch( Exception e )
        {
            Debug.LogError( "Error while refreshing answers: " + e.Message );
        }
    }

    private static void ClearAllQuestionData()
    {
        categories.Clear();
        questions.Clear();
        answers.Clear();
        categoryQuestionMap.Clear();
        questionAnswerMap.Clear();
    }

    private async static Task<bool> FetchCategories( )
    {
        try
        {
            List<CategoryDto> categoriesDto = await ApiUtils.GetAllCategories();
            categoryList = categoriesDto.ConvertAll( dto => new Category( dto ) );
            return true;
        }
        catch( Exception ex )
        {
            Debug.LogWarning( $"FetchCategories failed: {ex}" );
            return false;
        }
    }

    private async static Task<bool> FetchQuestions( )
    {
        try
        {
            List<QuestionDto> questionsDto = await ApiUtils.GetAllQuestions();
            questionList = questionsDto.ConvertAll( dto => new Question( dto ) );
            return true;
        }
        catch( Exception ex )
        {
            Debug.LogWarning( $"FetchQuestions failed: {ex}" );
            return false;
        }
    }

    private async static Task<bool> FetchAnswers( )
    {
        try
        {
            List<AnswerDto> answersDto = await ApiUtils.GetAllAnswers();
            answerList = answersDto.ConvertAll( dto => new Answer( dto ) );
            return true;
        }
        catch( Exception ex )
        {
            Debug.LogWarning( $"FetchAnswers failed: {ex}" );
            return false;
        }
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
            if( !categoryQuestionMap.ContainsKey( question.Category.Id ) )
            {
                categoryQuestionMap[ question.Category.Id ] = new List<Question>();
            }

            categoryQuestionMap[ question.Category.Id ].Add( question );

            //Add to number of questions in category
            question.Category.NumberOfQuestions++;
        }
    }

    private static void RefreshQuestionsAnswersLink()
    {
        foreach( Answer answer in Answers.Values )
        {
            if( !questionAnswerMap.ContainsKey( answer.Question.Id ) )
            {
                questionAnswerMap[ answer.Question.Id ] = new List<Answer>();
            }

            questionAnswerMap[ answer.Question.Id ].Add( answer );
        }
    }

    private static Question GetDailyQuestion()
    {
        //TODO : implement real daily question
        
        // For now get the last question in the list
        if( questions.Count == 0 ) return null;
        Question dailyQuestion = null;
        //Find a question not answered by player
        foreach( Question question in questions.Values )
        {
            if( !question.IsAnsweredByPlayer() )
            {
                dailyQuestion = question;
                break;
            }
        }
        return dailyQuestion;
    }

    public static float GetPercentageOfAnswersInCategory( Category category )
    {
        if( category.NumberOfQuestions == 0 ) return 0;

        return Mathf.Round( ( float )category.GetNumberOfQuestionsAnsweredByPlayer() / category.NumberOfQuestions * 100f );
    }

    public static int GetTotalFamilyAnswers()
    {
        return Answers.Count;
    }

    public static int GetTotalPlayerAnswers() => GetTotalUserAnswers( UserUtils.Player.Id );
    
    public static int GetTotalUserAnswers(int id)
    {
        return Answers.Values.Count( answer => answer.UserId == id);
    }
    
    public static int GetPlayerAnswers()
    {
        return Answers.Values.Count( answer => answer.UserId == UserUtils.Player.Id );
    }
    
    public static Answer GetPlayerAnswer( int questionId )
    {
        if( !QuestionAnswerMap.ContainsKey( questionId )) return null;
        
        return QuestionAnswerMap[ questionId ].FirstOrDefault( answer => answer.UserId == UserUtils.Player.Id );
    }

    public static decimal GetTotalPlayerAnswersPercentage()
    {
        int totalQuestions = Questions.Count;
        if( totalQuestions == 0 ) return 0;

        int totalPlayerAnswers = GetTotalPlayerAnswers();
        return ( decimal )totalPlayerAnswers / totalQuestions * 100m;
    }

    public static int GetTotalQuestionsCount()
    {
        return Questions.Count;
    }

    public static int GetIndexOfCategory( int categoryId )
    {
        if( !Categories.ContainsKey( categoryId )) return -1;
        return CategoryList.IndexOf( Categories[ categoryId ] );
    }
    
    public static int GetIndexOfQuestion( int questionId )
    {
        if( !Questions.ContainsKey( questionId )) return -1;
        return QuestionList.IndexOf( Questions[ questionId ] );
    }
    
    public static int GetIndexOfAnswer( int answerId )
    {
        if( !Answers.ContainsKey( answerId )) return -1;
        return AnswerList.IndexOf( Answers[ answerId ] );
    }

    public static Answer GetFirstAnswerInFamily( int questionId )
    {
        if( !QuestionAnswerMap.ContainsKey( questionId )) return null;

        return QuestionAnswerMap[ questionId ].FirstOrDefault();
    }

    public static List<Answer> GetLatestAnswers( int maxSearchResults )
    {
        List<Answer> latestAnswers = Answers.Values.OrderByDescending( answer => answer.LastUpdated ).Take( maxSearchResults ).ToList();
        return latestAnswers;
    }
    
    public static List<Answer> GetLatestAnswersWithUserId( int userId, int maxSearchResults )
    {
        List<Answer> latestAnswers = Answers.Values.Where( answer => answer.UserId == userId )
            .OrderByDescending( answer => answer.LastUpdated )
            .Take( maxSearchResults )
            .ToList();
        return latestAnswers;
    }
    
    public static List<Answer> GetLatestAnswersInFamily( int familyId, int maxSearchResults )
    {
        Family family = FamilyUtils.Families.FirstOrDefault( f => f.Id == familyId );
        if( family?.Members == null || family.Members.Count == 0 ) return new List<Answer>();
        
        List<int> memberIds = family.Members.Select(member => member.id).ToList();
        List<Answer> latestAnswers = Answers.Values.Where( answer => memberIds.Contains( answer.UserId ) )
            .OrderByDescending( answer => answer.LastUpdated )
            .Take( maxSearchResults )
            .ToList();
        return latestAnswers;
    }
    
    public static List<Answer> SearchAnswers(string query, int max_results)
    {
        List<Answer> results = new List<Answer>();
        foreach (Answer answer in QuestionUtils.Answers.Values)
        {
            if (answer.FullText.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                answer.Question.FullTitle.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0)
            {
                results.Add(answer);
                if (results.Count >= max_results)
                    break;
            }
        }
        return results;
    }
    
    public static int GetTotalNumberOfAnswersInFamily( int familyId )
    {
        Family family = FamilyUtils.Families.FirstOrDefault( f => f.Id == familyId );
        if( family?.Members == null || family.Members.Count == 0 ) return 0;
        
        List<int> memberIds = family.Members.Select(member => member.id).ToList();
        return Answers.Values.Count( answer => memberIds.Contains( answer.UserId ) );
    }
}