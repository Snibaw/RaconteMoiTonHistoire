using System;
using System.Collections.Generic;
using UnityEngine;

[ CreateAssetMenu( fileName = "DebugSo", menuName = "Scriptable Objects/DebugSo" ) ]
public class DebugSo : ScriptableObject
{
    [ SerializeField ] private EDataFetchType dataFetchType = EDataFetchType.API;
    [ SerializeField ] private bool forceNewFetchType = true;
    [ SerializeField ] private bool forceOffline = true;
    [Header("Debug Actions")]
    [SerializeField] private int userIdToDelete = 0;
    [SerializeField] private int answerIdToDelete = 0;
    [SerializeField] private int playerId = 0;

    public EDataFetchType DataFetchType => dataFetchType;
    public bool ForceNewFetchType => forceNewFetchType;
    public bool ForceOffline => forceOffline;
    public int PlayerId => playerId;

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

    [ ContextMenu( "Delete answers by answerId" ) ]
    private async void DeleteAnswer()
    {
        bool success = await ApiUtils.DeleteAnswer(answerIdToDelete);
        if (success)
        {
            Debug.Log($"Deleted answer with ID: {answerIdToDelete}.");
        }
        else
        {
            Debug.LogError($"Failed to delete answer with ID: {answerIdToDelete}.");
        }
    }
    
    [ContextMenu("Delete answers by userId")]
    private async void DeleteAnswersByUserId()
    {
    
        List<AnswerDto> listDto = await ApiUtils.GetAllAnswers();
        
        foreach (AnswerDto answer in listDto)
        {
            if (answer.userId == userIdToDelete)
            {
                bool success = await ApiUtils.DeleteAnswer(answer.id);
                if (success)
                {
                    Debug.Log($"Deleted answer with ID: {answer.id} from userId: {userIdToDelete}");
                }
                else
                {
                    Debug.LogError($"Failed to delete answer with ID: {answer.id} from userId: {userIdToDelete}");
                }
            }
        }
    }
    
    [ ContextMenu( "DO NOT CLICK : DELETE EVERY ANSWER" ) ]
    private async void DeleteEveryAnswer()
    {
        List<AnswerDto> listDto = await ApiUtils.GetAllAnswers();
        
        foreach (AnswerDto answer in listDto)
        {
            bool success = await ApiUtils.DeleteAnswer(answer.id);
            if (success)
            {
                Debug.Log($"Deleted answer with ID: {answer.id}.");
            }
            else
            {
                Debug.LogError($"Failed to delete answer with ID: {answer.id}.");
            }
        }
    }
}