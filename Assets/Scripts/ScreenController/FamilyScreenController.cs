using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FamilyScreenController : BasicScreenController
{
    [SerializeField] private Button CreateFamilyButton;
    [Header("Familles")]
    [ SerializeField ] private CategoryRef familyRefPrefab;
    [ SerializeField ] private Transform familiesContainer;
    
    
    
    public static FamilyScreenController Instance { get; private set; }

    public override void Init()
    {
        base.Init();
        Instance = this;
        CleanContainers();
        //CreatePool();
    }

    private void CleanContainers()
    {
        foreach( Transform child in familiesContainer )
        {
            Destroy( child.gameObject );
        }
    }

    private void OnEnable()
    {
    }
    
    private void CreateFamilies()
    {
        // for( int i = 0; i < maxSearchResults; i++ )
        // {
        //     CategoryRef categoryRef = Instantiate( categoryRefPrefab, categoriesContainer );
        //     categoryRef.gameObject.SetActive( false );
        //     pooledCategoryRefs.Add( categoryRef );
        //     
        //     QuestionRef questionRef = Instantiate( questionRefPrefab, questionContainer );
        //     questionRef.gameObject.SetActive( false );
        //     pooledQuestionRefs.Add( questionRef );
        //     
        //     AnswerRef answerRef = Instantiate( answerRefPrefab, answerContainer );
        //     answerRef.gameObject.SetActive( false );
        //     pooledAnswerRefs.Add( answerRef );
        // }
    }

    protected override void ToggleListeners( bool toggle )
    {
        base.ToggleListeners( toggle );
    }
}