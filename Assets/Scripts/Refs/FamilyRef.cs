using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class FamilyRef : MonoBehaviour
{
    [ SerializeField ] private Button familyButton;
    [ SerializeField ] private TMP_Text familyText;
    [ SerializeField ] private TMP_Text familyNumberText;
    [ SerializeField ] private TMP_Text familyMemberText;
    [ SerializeField ] private Image familyIcons;

    public static readonly UnityEvent<Family> familyRefClickedEvent = new UnityEvent<Family>();

    private Family currentFamily;

    private void Start()
    {
        familyButton.onClick.SetListener( OnFamilyRefClicked, true );
    }

    private void OnFamilyRefClicked()
    {
        familyRefClickedEvent.Invoke( currentFamily );
    }

    public void SetFamily( Family family )
    {
        currentFamily = family;
        familyText.text = family.Name;
        familyNumberText.text = family.NumberOfMembers > 1 ? $"{family.NumberOfMembers} membres" : $"{family.NumberOfMembers} membre";
        familyMemberText.text = family.NameOfMembers;
        //TODO : Add familyFaceImage
    }
}