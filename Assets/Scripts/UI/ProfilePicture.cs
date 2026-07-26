using UnityEngine;
using UnityEngine.UI;

public class ProfilePicture : MonoBehaviour
{
    [SerializeField] private Image profileImage;
    
    public void SetProfilePicture(Sprite sprite)
    {
        profileImage.sprite = sprite;
    }
}
