using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class GameManager : MonoBehaviour
{

    private void Awake()
    {
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 30;
        Application.runInBackground = false;
    }

    async void Start()
    {
        await UserUtils.FetchPlayer();
        await FamilyUtils.FetchPlayerFamilies();
        await FamilyUtils.FetchIncomingPlayerInvitations();
        await QuestionUtils.FetchAll();
        ScreensManager.Instance.Init();
    }
}
