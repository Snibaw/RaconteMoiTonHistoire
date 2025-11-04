using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    async void Start()
    {
        await QuestionUtils.RefreshAll();
        ScreensManager.Instance.Init();
    }
}
