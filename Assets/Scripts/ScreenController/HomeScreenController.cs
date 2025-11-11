using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class HomeScreenController : BasicScreenController
{
    [ Header( "TopInfos" ) ]
    [ SerializeField ] private Button profileButton;
    [ SerializeField ] private TMP_Text dateText;
    [ SerializeField ] private string datePattern = "{0}. {1} {2}.";
    [ SerializeField ] private TMP_Text titleText;
    [ SerializeField ] private string titlePattern = "Bonjour {0} !";
    [ SerializeField ] private TMP_Text subTitleText;
    [ SerializeField ] private string subTitlePattern = "Tu as répondu à {0} questions !";
    [ Header( "SearchBar" ) ]
    [ SerializeField ] private Button searchBarButton;
    [ SerializeField ] private Button filterButton;
    [ Header( "Questions" ) ]
    [ SerializeField ] private QuestionRef dailyQuestionRef;
    [ SerializeField ] private Button randomQuestionButton;
    [SerializeField] private RectTransform dropdownRandomQuestionIcon;
    [ Header( "Categories" ) ]
    [ SerializeField ] private CategoryRef categoryRefPrefab;
    [ SerializeField ] private Transform categoriesContainer;
    [ Header( "Other" ) ]
    [ SerializeField ] private RandomQuestionPopUp randomQuestionPopUp;

    public static HomeScreenController Instance { get; private set; }

    public override void Init()
    {
        base.Init();
        Instance = this;

        dateText.text = GetDateString();
        titleText.text = string.Format( titlePattern, PlayerUtils.PlayerName );
        subTitleText.text = string.Format( subTitlePattern, PlayerUtils.TotalAnsweredQuestions );

        dailyQuestionRef.SetQuestion( QuestionUtils.DailyQuestion );

        InitCategoryRefs();
    }

    protected override void OnShow()
    {
        base.OnShow();
        
        randomQuestionPopUp.Hide();
    }

    protected override void ToggleListeners( bool toggle )
    {
        base.ToggleListeners( toggle );
        CategoryRef.categoryRefClickedEvent.SetListener( OnCategoryRefClicked, toggle );
        QuestionButton.questionButtonClickedEvent.SetListener( OnQuestionButtonClicked, toggle );
        profileButton.onClick.SetListener( OnProfileButtonClicked, toggle );
        searchBarButton.onClick.SetListener( OnSearchBarButtonClicked, toggle );
        filterButton.onClick.SetListener( OnFilterButtonClicked, toggle );
        randomQuestionButton.onClick.SetListener( OnRandomQuestionButtonClicked, toggle );
    }

    private void OnRandomQuestionButtonClicked()
    {
        ToggleListeners(false);
        dropdownRandomQuestionIcon.Rotate( new Vector3( 0, 0, 180 ) );
        randomQuestionPopUp.Show();
        randomQuestionPopUp.onRandomQuestionClicked.SetListener(OnPopUpQuestionButtonClicked, true);
        randomQuestionPopUp.onCloseButtonClicked.SetListener(OnPopUpCloseButtonClicked, true);
    }
    
    private void OnPopUpCloseButtonClicked()
    {
        randomQuestionPopUp.onRandomQuestionClicked.SetListener(OnPopUpQuestionButtonClicked, false);
        randomQuestionPopUp.onCloseButtonClicked.SetListener(OnPopUpCloseButtonClicked, false);
        randomQuestionPopUp.Hide();
        dropdownRandomQuestionIcon.Rotate( new Vector3( 0, 0, 0 ) );
        ToggleListeners(true);
    }

    private void OnFilterButtonClicked()
    {
        Debug.Log( "Filter button clicked !" );
    }

    private void OnSearchBarButtonClicked()
    {
        Debug.Log( "Search bar button clicked !" );
    }

    private void OnProfileButtonClicked()
    {
        Debug.Log( "Profile button clicked !" );
    }

    private string GetDateString()
    {
        string dayOfWeek = System.Globalization.CultureInfo.CurrentCulture.DateTimeFormat.GetDayName( System.DateTime.Now.DayOfWeek );
        string formattedDayOfWeek = char.ToUpper( dayOfWeek[ 0 ] ) + dayOfWeek.Substring( 1, Math.Min( 2, dayOfWeek.Length - 1 ) ).ToLower();

        string month = System.Globalization.CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName( System.DateTime.Now.Month );
        string formattedMonth = char.ToUpper( month[ 0 ] ) + month.Substring( 1, Math.Min( 2, month.Length - 1 ) ).ToLower();

        string day = System.DateTime.Now.Day.ToString();

        return string.Format( datePattern, formattedDayOfWeek, day, formattedMonth );
    }

    private void OnPopUpQuestionButtonClicked( Question question, EQuestionNavigationType navigation_type )
    {
        randomQuestionPopUp.Hide();
        OnQuestionButtonClicked( question, navigation_type );
    }
    
    private void OnQuestionButtonClicked( Question question, EQuestionNavigationType navigation_type )
    {
        if( question != null ) // Only daily question
        {
            NavigationUtils.CurrentQuestion = question;
            NavigationUtils.CurrentCategory = question.Category;
        }
        
        NavigationUtils.SetNavigationType( navigation_type, question == null );
        Show( QuestionScreenController.Instance );
    }

    private void OnCategoryRefClicked( Category category )
    {
        NavigationUtils.CurrentCategory = category;
        Show( CategoryScreenController.Instance );
    }

    private void InitCategoryRefs()
    {
        foreach( Transform child in categoriesContainer )
        {
            Destroy( child.gameObject );
        }

        foreach( Category category in QuestionUtils.Categories.Values )
        {
            CategoryRef categoryRef = Instantiate( categoryRefPrefab, categoriesContainer );
            categoryRef.SetCategory( category );
        }
    }
}