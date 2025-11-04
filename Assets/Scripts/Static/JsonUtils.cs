using System;
using System.IO;
using UnityEngine;

public static class JsonUtils
{
    private static string SavePath => Path.Combine(Application.persistentDataPath, "data.json");
    
    [Serializable]
    private class Wrapper<T>
    {
        public T[] Items;
    }
    
    public static T[] FromJson<T>(string json)
    {
        string wrapped = "{\"Items\":" + json + "}";
        Wrapper<T> wrapper = JsonUtility.FromJson<Wrapper<T>>(wrapped);
        return wrapper.Items;
    }
}