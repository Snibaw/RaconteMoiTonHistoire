
using System.IO;
using System.Threading.Tasks;
using UnityEngine;

public static class CacheUtils
{
    static string FilePath => Path.Combine(Application.persistentDataPath, "local_cache.json");
    
    private static LocalSaveData localSaveData;

    public static EDataFetchType LastFetchType { get; set; } = EDataFetchType.AUTO;
    public static EDataFetchType CurrentFetchType { get; set; } = EDataFetchType.AUTO;
    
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
        localSaveData ??= new LocalSaveData();
        
        string json = JsonUtility.ToJson(localSaveData, true);
        File.WriteAllText(FilePath, json);
    }

    public static void Load()
    {
        if (!File.Exists(FilePath))
        {
            localSaveData = new LocalSaveData();
            Debug.Log("[LocalCache] No cache found");
            return;
        }

        string json = File.ReadAllText(FilePath);
        localSaveData = JsonUtility.FromJson<LocalSaveData>(json);
    }
    
    public static void DeleteFile()
    {
        if (File.Exists(FilePath))
        {
            File.Delete(FilePath);
        }
    }

    public static bool IsFetchTypeValid( EDataFetchType fetch_type )
    {
        #if UNITY_EDITOR
        if( ReferenceManager.Instance.ReferenceSo.DebugSo.ForceNewFetchType )
        {
            return true;
        }
        #endif
        return (int)fetch_type >= (int)LastFetchType;
    }

    public static bool Exists() => File.Exists(FilePath);
}