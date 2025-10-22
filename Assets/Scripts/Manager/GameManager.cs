using UnityEngine;

public class GameManager : MonoBehaviour
{
    void Start()
    {
        QuestionUtils.Init();
        ScreensManager.Instance.Init();
    }
}
