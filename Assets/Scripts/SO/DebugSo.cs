using System;
using UnityEngine;

[ CreateAssetMenu( fileName = "DebugSo", menuName = "Scriptable Objects/DebugSo" ) ]
public class DebugSo : ScriptableObject
{
    [ SerializeField ] private EDataFetchType dataFetchType = EDataFetchType.API;
    [ SerializeField ] private bool forceNewFetchType = true;
    [ SerializeField ] private bool forceOffline = true;

    public EDataFetchType DataFetchType => dataFetchType;
    public bool ForceNewFetchType => forceNewFetchType;
    public bool ForceOffline => forceOffline;

    [ ContextMenu( "RefreshAll" ) ]
    private async void RefreshAll()
    {
        await QuestionUtils.FetchAll();
        ScreensManager.Instance.Init( show_first_screen: false );
    }
    
    [ContextMenu("Delete Save File")]
    private void DeleteSaveFile()
    {
        CacheUtils.DeleteFile();
        Debug.Log("Save file deleted.");
    }
}