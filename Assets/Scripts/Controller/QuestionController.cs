using System.Collections.Generic;
using UnityEngine;

public class QuestionController : MonoBehaviour
{
    [SerializeField] private QuestionHandler questionHandler;
    
    public QuestionHandler QuestionHandler => questionHandler;

    public static Dictionary<Category, Question> QuestionsByCategory { get; private set; } = new Dictionary<Category, Question>();
    public static QuestionController Instance { get; private set; }
    
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            CheckQuestionsValidity();
            InitializeQuestionsByCategory();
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

    private void InitializeQuestionsByCategory()
    {
        foreach( Question question in questionHandler.Questions )
        {
            QuestionsByCategory.TryAdd(question.Category, question);
        }
    }
}
