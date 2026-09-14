using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using UnityEngineInternal;

public class CategoryScreenController : BasicScreenController
{
    [Header("Header")]
    [ SerializeField ] private Button returnButton;
    [ SerializeField ] private TMP_Text categoryTitle;
    [Header("Chapter")]
    [ SerializeField ] private TMP_Text categoryNumberText;
    [ SerializeField ] private TMP_Text categoryText;
    [ SerializeField ] private TMP_Text categorySubText;
    [ SerializeField ] private Image percentageAnswersImage;
    [ SerializeField ] private TMP_Text percentageAnswersText;
    [ SerializeField ] private TMP_Text percentageAnswersSubText;
    [ Header( "Question Panel" ) ]
    [ SerializeField ] private QuestionRef questionRefPrefab;
    [ SerializeField ] private RectTransform questionsContainer;
    [Header("Footer")]
    [SerializeField] private TMP_Text pageNumberText;
    
    private ObjectPool<QuestionRef> questionRefPool;
    
    public static CategoryScreenController Instance { get; private set; }

    public override void Init()
    {
        base.Init();
        Instance = this;
        questionRefPool = new ObjectPool<QuestionRef>(questionRefPrefab, questionsContainer);
        
        foreach( Transform question in questionsContainer )
        {
            Destroy( question.gameObject );
        }
    }

    protected override void UpdateStaticInfo()
    {
        categoryTitle.text = NavigationUtils.CurrentCategory.Title;
        categoryText.text = NavigationUtils.CurrentCategory.Title;

        int categoryNumber = QuestionUtils.GetIndexOfCategory( NavigationUtils.CurrentCategory ) + 1;
        pageNumberText.text = $"—{categoryNumber}—";
        categoryNumberText.text = "CHAPITRE " + Utils.GetRomanNumber( categoryNumber );
        //TODO : Add categorySubText
        
        percentageAnswersText.color = NavigationUtils.CurrentCategory.IconBackgroundColor;
        percentageAnswersImage.color = NavigationUtils.CurrentCategory.IconBackgroundColor;
    }

    protected override void UpdateApiInfo()
    {
        int percentage = ( int )Math.Floor( QuestionUtils.GetPercentageOfAnswersInCategory( NavigationUtils.CurrentCategory ) );
        percentageAnswersImage.fillAmount = percentage / 100f;
        percentageAnswersText.text = percentage + "%";
        percentageAnswersSubText.text = NavigationUtils.CurrentCategory.GetNumberOfQuestionsAnsweredByPlayer() + "/" + NavigationUtils.CurrentCategory.NumberOfQuestions;

        InitQuestionRefs();
    }

    protected async override Task DoApiCalls()
    {
        await QuestionUtils.RefreshAllAnswers();
    }

    private void InitQuestionRefs()
    {
        List<Question> questions = QuestionUtils.CategoryQuestionMap[NavigationUtils.CurrentCategory];
        List<QuestionRef> questionRefs = questionRefPool.Get(questions.Count);

        for (int i = 0; i < questions.Count; i++)
        {
            questionRefs[i].SetQuestion(questions[i]);
        }

        Utils.RebuildLayout(questionsContainer);
    }

    protected override void ToggleListeners( bool toggle )
    {
        base.ToggleListeners( toggle );
        returnButton.onClick.SetListener( OnReturnButtonClicked, toggle );
        QuestionButton.questionButtonClickedEvent.SetListener( OnQuestionButtonClicked, toggle );
    }

    private void OnQuestionButtonClicked( Question question, EQuestionNavigationType navigation_type )
    {
        NavigationUtils.CurrentQuestion = question;
        
        NavigationUtils.SetNavigationType(navigation_type, question == null);
        
        Show(QuestionScreenController.Instance);
    }

    private void OnReturnButtonClicked()
    {
        ShowLastScreen();
    }
}