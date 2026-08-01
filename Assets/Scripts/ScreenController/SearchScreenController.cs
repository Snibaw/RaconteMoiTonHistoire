using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SearchScreenController : BasicScreenController
{
    [SerializeField] private TMP_InputField searchInputField;
    [SerializeField] private int maxSearchResults = 20;
    [ SerializeField ] private AnswerSearchRef searchRefPrefab;
    [ SerializeField ] private RectTransform searchElementContainer;
    
    List<AnswerSearchRef> pooledSearchRefs = new List<AnswerSearchRef>();

    public static SearchScreenController Instance { get; private set; }

    public override void Init()
    {
        base.Init();
        Instance = this;
        CreatePool();
    }
    private void OnEnable()
    {
        UpdateSearch(searchInputField.text);
        LayoutRebuilder.ForceRebuildLayoutImmediate(searchElementContainer);
    }

    private void UpdateSearch( string text )
    {
        List<Answer> foundAnswers;

        if( string.IsNullOrEmpty( text ) )
        {
            foundAnswers = QuestionUtils.GetLatestAnswers( maxSearchResults );
        }
        else
        {
            foundAnswers = QuestionUtils.SearchAnswers( text, maxSearchResults );
        }
        
        for( int i = 0; i < maxSearchResults; i++ )
        {
            if( i < foundAnswers.Count )
            {
                pooledSearchRefs[ i ].SetAnswer( foundAnswers[ i ] );
                pooledSearchRefs[ i ].gameObject.SetActive( true );
            }
            else
            {
                pooledSearchRefs[ i ].gameObject.SetActive( false );
            }
        }
        
        LayoutRebuilder.ForceRebuildLayoutImmediate(searchElementContainer);
    }

    private void CreatePool()
    {
        foreach( Transform child in searchElementContainer )
        {
            Destroy( child.gameObject );
        }
        
        for( int i = 0; i < maxSearchResults; i++ )
        {
            AnswerSearchRef searchRef = Instantiate( searchRefPrefab, searchElementContainer );
            searchRef.gameObject.SetActive( false );
            pooledSearchRefs.Add( searchRef );
        }
    }

    protected override void ToggleListeners( bool toggle )
    {
        base.ToggleListeners( toggle );
        QuestionButton.questionButtonClickedEvent.SetListener( OnQuestionButtonClicked, toggle );
        searchInputField.onValueChanged.SetListener( UpdateSearch, toggle );
    }

    private void OnQuestionButtonClicked( Question question, EQuestionNavigationType navigation_type )
    {
        NavigationUtils.CurrentQuestion = question;
        NavigationUtils.CurrentCategory = question.Category;
        NavigationUtils.SetNavigationType( navigation_type );
        Show( QuestionScreenController.Instance );
    }
}