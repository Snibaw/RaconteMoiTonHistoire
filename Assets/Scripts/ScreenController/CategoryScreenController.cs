using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngineInternal;

public class CategoryScreenController : BasicScreenController
{
    [ Header( "Category Title" ) ]
    [ SerializeField ] private TMP_Text categoryTitle;
    [ SerializeField ] private TMP_Text categoryStats;

    [ Header( "Buttons" ) ]
    [ SerializeField ] private Button returnButton;

    private Category currentCategory;

    public static CategoryScreenController Instance { get; private set; }

    public override void Init()
    {
        base.Init();
        Instance = this;
        
        returnButton.onClick.AddListener( () => Show( TitleScreenController.Instance ) );
    }

    protected override void OnShow()
    {
        currentCategory = Navigationutils.CurrentCategory;
        categoryTitle.text = currentCategory.Title;
        categoryStats.text = $"{currentCategory.NumberOfQuestions} questions - {QuestionUtils.GetPercentageOfAnswers(currentCategory)}%";
    }

}