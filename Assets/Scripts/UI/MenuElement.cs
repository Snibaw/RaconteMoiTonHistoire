using UnityEngine;
using UnityEngine.UI;

public class MenuElement : MonoBehaviour
{
    [SerializeField] private Button menuButton;
    public Button MenuButton => menuButton;
    public EScreenType screenType;
}
