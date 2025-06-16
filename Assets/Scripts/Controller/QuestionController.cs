using System.Collections.Generic;
using UnityEngine;

public class QuestionController : MonoBehaviour
{
    public class CategoryStat
    {
        public int NumberOfQuestions { get; private set; }
        public int NumberOfAnswers { get; private set; }
        public int Percentage { get; private set; }
        
        public void AddQuestion(bool is_answered)
        {
            NumberOfQuestions++;
            if (is_answered) NumberOfAnswers++;
            UpdatePercentage();
        }

        private void UpdatePercentage()
        {
            if( NumberOfQuestions > 0 ) Percentage = (int)((float)NumberOfAnswers / NumberOfQuestions * 100);
            else Percentage = 0;
        }
    }
    
    [SerializeField] private QuestionHandler questionHandler;
    
    public QuestionHandler QuestionHandler => questionHandler;

    public static Dictionary<Category, Question> QuestionsByCategory { get; private set; } = new Dictionary<Category, Question>();
    public static Dictionary<Category, CategoryStat> CategoryStats { get; private set; } = new Dictionary<Category, CategoryStat>();
    public static QuestionController Instance { get; private set; }
    
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            CheckQuestionsValidity();
            InitializeDictionaries();
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void CheckQuestionsValidity()
    {
        Dictionary<int, int> idCount = new Dictionary<int, int>();
        foreach( Question question in QuestionHandler.Questions )
        {
            if( question.Category == null )
            {
                Debug.LogError($"Question {question.name} has no category assigned.");
                continue;
            }
            
            if(idCount.ContainsKey(question.QuestionId))
            {
                Debug.LogError($"Duplicate question ID found: {question.QuestionId} in question {question.name}.");
            }
            else
            {
                idCount[question.QuestionId] = 1;
            }
        }
        
        idCount.Clear();
        
        foreach( Category category in QuestionHandler.Categories )
        {
            if(idCount.ContainsKey(category.CategoryId))
            {
                Debug.LogError($"Duplicate category ID found: {category.CategoryId} in category {category.name}.");
            }
            else
            {
                idCount[category.CategoryId] = 1;
            }
        }
    }

    private void InitializeDictionaries()
    {
        foreach( Category category in QuestionHandler.Categories )
        {
            CategoryStats.TryAdd(category, new CategoryStat());
        }
        
        foreach( Question question in questionHandler.Questions )
        {
            QuestionsByCategory.TryAdd(question.Category, question);
            CategoryStats[question.Category].AddQuestion(false);
        }
    }
}
