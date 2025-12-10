using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class SearchScreenController : BasicScreenController
{
    [SerializeField] private TMP_InputField searchInputField;
    [SerializeField] private int maxSearchResults = 10;
    [Header("Categories")]
    [ SerializeField ] private CategoryRef categoryRefPrefab;
    [ SerializeField ] private Transform categoriesContainer;
    [Header("Questions")]
    [ SerializeField ] private QuestionRef questionRefPrefab;
    [ SerializeField ] private Transform questionContainer;
    [Header("Answers")]
    [ SerializeField ] private AnswerRef answerRefPrefab;
    [ SerializeField ] private Transform answerContainer;
    
    List<CategoryRef> pooledCategoryRefs = new List<CategoryRef>();
    List<QuestionRef> pooledQuestionRefs = new List<QuestionRef>();
    List<AnswerRef> pooledAnswerRefs = new List<AnswerRef>();
    
    public static SearchScreenController Instance { get; private set; }

    public override void Init()
    {
        base.Init();
        Instance = this;
        CleanContainers();
        CreatePool();
    }

    private void CleanContainers()
    {
        foreach( Transform child in categoriesContainer )
        {
            Destroy( child.gameObject );
        }
        foreach( Transform child in questionContainer )
        {
            Destroy( child.gameObject );
        }
        foreach( Transform child in answerContainer )
        {
            Destroy( child.gameObject );
        }
    }

    private void OnEnable()
    {
        UpdateSearch(searchInputField.text);
    }

    private void UpdateSearch( string text )
    {
        if(pooledCategoryRefs.Count == 0 || pooledQuestionRefs.Count == 0 || pooledAnswerRefs.Count == 0 )
            return;
        
        List<Category> foundCategories = SearchUtils.SearchCategories( text, maxSearchResults );
        List<Question> foundQuestions = SearchUtils.SearchQuestions( text, maxSearchResults );
        List<Answer> foundAnswers = SearchUtils.SearchAnswers( text, maxSearchResults );
        
        for( int i = 0; i < maxSearchResults; i++ )
        {
            if( i < foundCategories.Count )
            {
                pooledCategoryRefs[ i ].SetCategory( foundCategories[ i ] );
                pooledCategoryRefs[ i ].gameObject.SetActive( true );
            }
            else
            {
                pooledCategoryRefs[ i ].gameObject.SetActive( false );
            }
            
            if( i < foundQuestions.Count )
            {
                pooledQuestionRefs[ i ].SetQuestion( foundQuestions[ i ], true );
                pooledQuestionRefs[ i ].gameObject.SetActive( true );
            }
            else
            {
                pooledQuestionRefs[ i ].gameObject.SetActive( false );
            }
            
            if( i < foundAnswers.Count )
            {
                pooledAnswerRefs[ i ].SetAnswer( foundAnswers[ i ] );
                pooledAnswerRefs[ i ].gameObject.SetActive( true );
            }
            else
            {
                pooledAnswerRefs[ i ].gameObject.SetActive( false );
            }
        }
    }

    private void CreatePool()
    {
        for( int i = 0; i < maxSearchResults; i++ )
        {
            CategoryRef categoryRef = Instantiate( categoryRefPrefab, categoriesContainer );
            categoryRef.gameObject.SetActive( false );
            pooledCategoryRefs.Add( categoryRef );
            
            QuestionRef questionRef = Instantiate( questionRefPrefab, questionContainer );
            questionRef.gameObject.SetActive( false );
            pooledQuestionRefs.Add( questionRef );
            
            AnswerRef answerRef = Instantiate( answerRefPrefab, answerContainer );
            answerRef.gameObject.SetActive( false );
            pooledAnswerRefs.Add( answerRef );
        }
    }

    protected override void ToggleListeners( bool toggle )
    {
        base.ToggleListeners( toggle );
        CategoryRef.categoryRefClickedEvent.SetListener( OnCategoryRefClicked, toggle );
        QuestionButton.questionButtonClickedEvent.SetListener( OnQuestionButtonClicked, toggle );
        AnswerRef.answerButtonClickedEvent.SetListener( OnAnswerButtonClicked, toggle );
        searchInputField.onValueChanged.SetListener( UpdateSearch, toggle );
    }

    private void OnAnswerButtonClicked( Answer answer )
    {
        NavigationUtils.CurrentQuestion = answer.Question;
        NavigationUtils.CurrentCategory = answer.Question.Category;
        NavigationUtils.SetNavigationType( EQuestionNavigationType.NONE );
        Show( QuestionScreenController.Instance );
    }

    private void OnQuestionButtonClicked( Question question, EQuestionNavigationType navigation_type )
    {
        NavigationUtils.CurrentQuestion = question;
        NavigationUtils.CurrentCategory = question.Category;
        NavigationUtils.SetNavigationType( EQuestionNavigationType.NONE );
        Show( QuestionScreenController.Instance );
    }

    private void OnCategoryRefClicked( Category category )
    {
        NavigationUtils.CurrentCategory = category;
        Show( CategoryScreenController.Instance );
    }
}