using System.Collections.Generic;
using UnityEngine;

public static class QuestionUtils
{
    private static Question dailyQuestion;
    private static Dictionary<int, Category> categories = new Dictionary<int, Category>();
    private static Dictionary<int, Question> questions = new Dictionary<int, Question>();
    private static Dictionary<int, Answer> answers = new Dictionary<int, Answer>();
    private static Dictionary<Category, List<Question>> categoryQuestionMap = new Dictionary<Category, List<Question>>();
    private static Dictionary<Question, Category> questionCategoryMap = new Dictionary<Question, Category>();
    private static Dictionary<Question, List<Answer>> questionAnswerMap = new Dictionary<Question, List<Answer>>();
    private static Dictionary<Answer, Question> answerQuestionMap = new Dictionary<Answer, Question>();

    public static Dictionary<int, Category> Categories => categories;
    public static Dictionary<int, Question> Questions => questions;
    public static Dictionary<int, Answer> Answers => answers;
    public static Dictionary<Category, List<Question>> CategoryQuestionMap => categoryQuestionMap;
    public static Dictionary<Question, Category> QuestionCategoryMap => questionCategoryMap;
    public static Dictionary<Question, List<Answer>> QuestionAnswerMap => questionAnswerMap;
    public static Dictionary<Answer, Question> AnswerQuestionMap => answerQuestionMap;

    public static Question DailyQuestion
    {
        get
        {
            if( dailyQuestion == null ) // TODO : add OR date is yeterday or before
            {
                dailyQuestion = GetDailyQuestion();
            }

            return dailyQuestion;
        }
    }

    public static void Init()
    {
        InitCategories();
        InitQuestions();
        InitAnswers();
    }

    private static void InitCategories()
    {
        categories.Clear();
        foreach( CategorySo categorySo in ReferenceManager.Instance.ReferenceSo.CategoryListSo.Categories )
        {
            if( categories.TryAdd( categorySo.ID, new Category( categorySo ) ) == false )
            {
                Debug.LogWarning( $"Category with ID {categorySo.ID} : {categorySo.Title} already exists in the categories dictionary : {categories[categorySo.ID].Title}" );
            }
        }
    }
    
    private static void InitQuestions()
    {
        questions.Clear();
        foreach( QuestionSo questionSo in ReferenceManager.Instance.ReferenceSo.QuestionListSo.Questions )
        {
            Question question = new Question( questionSo );

            if( questions.TryAdd( questionSo.ID, question ) == false )
            {
                Debug.LogWarning( $"Question with ID {questionSo.ID} : {questionSo.FullText} already exists in the questions dictionary : {questions[questionSo.ID].FullTitle}" );
            }
            
            int categoryId = questionSo.CategorySo.ID;
            Category category = categories[categoryId];
            questionCategoryMap.Add( question, category );
            
            if( !categoryQuestionMap.ContainsKey(category) || categoryQuestionMap[category] == null )
            {
                categoryQuestionMap[category] = new List<Question>();
            }
            categoryQuestionMap[category].Add( questions[questionSo.ID] );
        }

        foreach( KeyValuePair<Category, List<Question>> entry in categoryQuestionMap )
        {
            entry.Key.NumberOfQuestions = entry.Value.Count;
        }
    }
    
    private static void InitAnswers()
    {
        answers.Clear();
        foreach( AnswerSo answerSo in ReferenceManager.Instance.ReferenceSo.AnswerListSo.Answers )
        {
            Answer answer = new Answer( answerSo );

            if( answers.TryAdd( answerSo.ID, answer ) == false )
            {
                Debug.LogWarning( $"Answer with ID {answerSo.ID} : {answerSo.FullText} already exists in the answers dictionary : {answers[answerSo.ID].FullText}" );
            }

            // Ajout dans la map Answer -> Question
            Question question = questions[answerSo.QuestionSo.ID];
            answerQuestionMap.Add( answer, question );

            // Ajout dans la map Question -> List<Answer>
            if( !questionAnswerMap.ContainsKey(question) || questionAnswerMap[question] == null )
            {
                questionAnswerMap[question] = new List<Answer>();
            }
            questionAnswerMap[question].Add( answers[answerSo.ID] );
            
            // Ajout dans le nombre de réponses de la catégorie
            question.NumberOfAnswers++;
            // C'est forcément la réponse du joueur actuel
            question.AnsweredByPlayer = true;
            question.Category.NumberOfQuestionsAnsweredByPlayer++;
            // Ajout dans le nombre de réponses totales
            PlayerUtils.TotalAnsweredQuestions++;
        }

        foreach( KeyValuePair<Question, List<Answer>> entry in questionAnswerMap )
        {
            entry.Key.NumberOfAnswers = entry.Value.Count;
        }
    }

    private static Question GetDailyQuestion()
    {
        return new Question(ReferenceManager.Instance.ReferenceSo.QuestionListSo.DailyQuestion);
    }
    
    public static float GetPercentageOfAnswers(Category category)
    {
        if(category.NumberOfQuestions == 0) return 0;
        
        return Mathf.Round((float)category.NumberOfQuestionsAnsweredByPlayer / category.NumberOfQuestions * 100f);
    }
    
    public static int GetCurrentQuestionIndexInCurrentCategory()
    {
        if(NavigationUtils.CurrentCategory == null || NavigationUtils.CurrentQuestion == null)
        {
            Debug.LogWarning("Current category or current question is null.");
            return -1;
        }
        return categoryQuestionMap[NavigationUtils.CurrentCategory].IndexOf(NavigationUtils.CurrentQuestion);
    }
}

