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

    public async static Task RefreshAll()
    {
        ClearAllQuestionData();
        bool isOnline = await ApiClient.IsOnline();
        await RefreshCategoriesDto(isOnline);
        await RefreshQuestionsDto(isOnline);
        await RefreshAnswersDto(isOnline);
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

    private async static Task RefreshCategoriesDto( bool is_online )
    {
        List<CategoryDto> categoriesDto;
        if(is_online) categoriesDto = await ApiClient.GetAllCategories();
        else categoriesDto = CSVReader.GetAllCategories();

        foreach( CategoryDto categoryDto in categoriesDto )
        {
            //Init
            Category category = new Category( categoryDto );
            categories[category.Id] = category;
        }
    }

    private async static Task RefreshQuestionsDto( bool is_online )
    {
        List<QuestionDto> questionsDto;
        if(is_online) questionsDto = await ApiClient.GetAllQuestions();
        else questionsDto = CSVReader.GetAllQuestions();

        foreach( QuestionDto questionDto in questionsDto )
        {
            //Init
            Question question = new Question( questionDto );

            //If no category linked to this question, skip
            if( !categories.ContainsKey( questionDto.categoryId ) ) continue;
            question.Category = categories[ questionDto.categoryId ];

            questions[ questionDto.id ] = question;
        }
    }

    private async static Task RefreshAnswersDto( bool is_online )
    {
        List<AnswerDto> answersDto;
        if(is_online) answersDto = await ApiClient.GetAllAnswers();
        else answersDto = CSVReader.GetAllAnswers();

        foreach( AnswerDto answerDto in answersDto )
        {
            //Init
            Answer newAnswer = new Answer( answerDto );

            //If no question linked to this answer, skip
            if( !questions.ContainsKey( answerDto.questionId ) ) continue;
            newAnswer.Question = questions[ answerDto.questionId ];

            answers[ answerDto.id ] = newAnswer;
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