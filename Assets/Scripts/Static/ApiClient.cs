using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

public static class ApiClient
{
    private const string BASE_URL = "https://rmth.alexpedia.fr/api/";

    public async static Task<List<CategoryDto>> GetAllCategories()
    {
        const string url = BASE_URL + "categories";

        using UnityWebRequest request = UnityWebRequest.Get(url);

        request.SetRequestHeader("Accept", "application/json");

        UnityWebRequestAsyncOperation operation = request.SendWebRequest();
        while (!operation.isDone)
            await Task.Yield();

        if (request.result == UnityWebRequest.Result.Success)
        {
            try
            {
                string json = request.downloadHandler.text;
                CategoryDto[] categories = JsonHelper.FromJson<CategoryDto>(json);
                return new List<CategoryDto>(categories);
            }
            catch (Exception e)
            {
                Debug.LogError("Erreur parsing JSON : " + e.Message);
                return null;
            }
        }
        Debug.LogError("Erreur API : " + request.error);
        return null;
    }
}