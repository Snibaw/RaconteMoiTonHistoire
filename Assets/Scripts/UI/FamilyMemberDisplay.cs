using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FamilyMemberDisplay : MonoBehaviour
{
    [ SerializeField ] private GameObject profilePictureContainer;
    [ SerializeField ] private ProfilePicture profilePicturePrefab;
    [SerializeField] private GameObject profilePicturePrefabWithNumber;
    [SerializeField] private int numberMaxOfProfilePictures = 4;
    [ Header( "Debug" ) ]
    [ SerializeField ] private List<Sprite> possibleSprites;

    public void Init( int numberOfAnswers ) // TODO : Add dynamic sprites
    {
        CleanContainer();
        
        for( int i = 0; i < Math.Min( numberOfAnswers, numberMaxOfProfilePictures ); i++ )
        {
            ProfilePicture profilePicture = Instantiate( profilePicturePrefab, profilePictureContainer.transform );
            Sprite randomSprite = possibleSprites[ UnityEngine.Random.Range( 0, possibleSprites.Count ) ];
            profilePicture.SetProfilePicture( randomSprite );
        }

        if( numberOfAnswers > numberMaxOfProfilePictures )
        {
            GameObject profilePictureWithNumber = Instantiate( profilePicturePrefabWithNumber, profilePictureContainer.transform );
            profilePictureWithNumber.GetComponentInChildren<TMP_Text>().text = $"+{numberOfAnswers - numberMaxOfProfilePictures}";
        }
    }

    private void CleanContainer()
    {
        foreach( Transform child in profilePictureContainer.transform )
        {
            Destroy( child.gameObject );
        }
    }
}
