using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FamilyScreenController : BasicScreenController
{
    [SerializeField] private Button CreateFamilyButton;
    [Header("Familles")]
    [ SerializeField ] private FamilyRef familyRefPrefab;
    [ SerializeField ] private Transform familiesContainer;
    [ SerializeField ] private TMP_Text numberOfFamilyText;
    
    
    public static FamilyScreenController Instance { get; private set; }

    public override void Init()
    {
        base.Init();
        Instance = this;
        CleanContainers();
        CreateFamilies();
        UpdateNumberOfFamilies();
    }

    private void UpdateNumberOfFamilies()
    {
        numberOfFamilyText.text = FamilyUtils.Families.Count > 1 ? numberOfFamilyText.text = $"{FamilyUtils.Families.Count} familles" : numberOfFamilyText.text = $"{FamilyUtils.Families.Count} famille";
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
        foreach( Family family in FamilyUtils.Families )
        {
            FamilyRef familyRef = Instantiate( familyRefPrefab, familiesContainer );
            familyRef.SetFamily( family );
        }
    }

    protected override void ToggleListeners( bool toggle )
    {
        base.ToggleListeners( toggle );
    }
}