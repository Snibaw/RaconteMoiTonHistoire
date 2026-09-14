using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SearchScreenController : BasicScreenController
{
    [SerializeField] private TMP_InputField searchInputField;
    [SerializeField] private int maxSearchResults = 20;
    [ SerializeField ] private AnswerSearchRef searchRefPrefab;
    [ SerializeField ] private RectTransform searchElementContainer;
    
    private ObjectPool<AnswerSearchRef> searchRefPool;

    public static SearchScreenController Instance { get; private set; }

    public override void Init()
    {
        base.Init();
        Instance = this;
        searchRefPool = new ObjectPool<AnswerSearchRef>(searchRefPrefab, searchElementContainer);
    }

    protected override void UpdateStaticInfo()
    {
    }

    protected override void UpdateApiInfo()
    {
        UpdateSearch(searchInputField.text);
    }

    protected override Task DoApiCalls()
    {
        return Task.CompletedTask;
    }

    private void UpdateSearch(string text)
    {
        List<Answer> foundAnswers;

        if (string.IsNullOrEmpty(text))
        {
            foundAnswers = QuestionUtils.GetLatestAnswers(maxSearchResults);
        }
        else
        {
            foundAnswers = QuestionUtils.SearchAnswers(text, maxSearchResults);
        }

        List<AnswerSearchRef> searchRefs = searchRefPool.Get(foundAnswers.Count);

        for (int i = 0; i < foundAnswers.Count; i++)
        {
            searchRefs[i].SetAnswer(foundAnswers[i]);
        }

        Utils.RebuildLayout(searchElementContainer);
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