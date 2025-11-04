using System;
using Enums;
using UnityEngine;

[CreateAssetMenu(fileName = "DebugSo", menuName = "Scriptable Objects/DebugSo")]
public class DebugSo : ScriptableObject
{
    [ SerializeField ] private EDataFetchType dataFetchType = EDataFetchType.API;

    public EDataFetchType DataFetchType => dataFetchType;
    
    [ContextMenu("RefreshAll")]
    private async void RefreshAll()
    {
        await QuestionUtils.RefreshAll();
        ScreensManager.Instance.Init(show_first_screen: false);
        Debug.Log( $"RefreshAll done | DataFetchType: -{dataFetchType}- | Category count: {QuestionUtils.Categories.Count} | Question count: {QuestionUtils.Questions.Count} | Answer count: {QuestionUtils.Answers.Count}" );
    }
}
