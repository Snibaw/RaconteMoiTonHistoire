
using System.IO;
using System.Threading.Tasks;
using UnityEngine;

public static class CacheUtils
{
    static string FilePath => Path.Combine(Application.persistentDataPath, "local_cache.json");
    
    private static LocalSaveData localSaveData;
    
    public static LocalSaveData LocalSaveData
    {
        get
        {
            if( localSaveData == null )
            {
                Load();
            }

            return localSaveData;
        }
    }
    
    public async static Task<EDataFetchType> GetFetchType()
    {
#if UNITY_EDITOR
        if( ReferenceManager.Instance.ReferenceSo.DebugSo.DataFetchType != EDataFetchType.AUTO )
        {
            return ReferenceManager.Instance.ReferenceSo.DebugSo.DataFetchType;
        }
#endif
        
        bool isOnline = await ApiUtils.IsOnline();

        if( isOnline )
        {
            return EDataFetchType.API;
        }
        return Exists() ? EDataFetchType.CACHE : EDataFetchType.EXCEL;
    }


    public static void Save()
    {
        string json = JsonUtility.ToJson(localSaveData, true);
        File.WriteAllText(FilePath, json);
        Debug.Log($"[LocalCache] Saved → {FilePath}");
    }

    public static void Load()
    {
        if (!File.Exists(FilePath))
        {
            Debug.Log("[LocalCache] No cache found");
            return;
        }

        string json = File.ReadAllText(FilePath);
        localSaveData = JsonUtility.FromJson<LocalSaveData>(json);
    }

    public static bool Exists() => File.Exists(FilePath);
}