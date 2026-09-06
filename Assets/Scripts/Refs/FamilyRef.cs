using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class FamilyRef : MonoBehaviour
{
    [ SerializeField ] private Button familyButton;
    [ SerializeField ] private TMP_Text familyNameText;
    [ SerializeField ] private TMP_Text familyMembersListText;
    [ SerializeField ] private TMP_Text familyNumberOfPagesText;
    [ SerializeField ] private Image backgroundBorderImage;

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
        familyNameText.text = family.Name;
        
        int familyIndex = FamilyUtils.GetFamilyIndex( family );
        backgroundBorderImage.color = QuestionUtils.CategoryList[ familyIndex % QuestionUtils.CategoryList.Count ].IconBackgroundColor;
        //TODO : Add familyFaceImage + members + pages écrites
        
        if(family.Members == null || family.Members.Count == 0)
        {
            familyMembersListText.text = "Aucun membre";
        }
        else
        {
            familyMembersListText.text =  string.Join(", ", family.Members.ConvertAll(member => member.firstname));
            familyNumberOfPagesText.text = $"{family.NumberOfAnswersInFamily()} pages écrites";
        }
    }
}