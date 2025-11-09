using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

public static class ApiUtils
{
    private const string BASE_URL = "https://rmth.alexpedia.fr/api/";
    
    public async static Task<bool> IsOnline()
    {
#if UNITY_EDITOR
        if( ReferenceManager.Instance.ReferenceSo.DebugSo.ForceOffline )
        {
            return false;
        }
#endif
        
        try
        {
            using HttpClient client = new HttpClient();
            HttpResponseMessage response = await client.GetAsync("https://www.google.com/generate_204");
            return response.StatusCode == System.Net.HttpStatusCode.NoContent;
        }
        catch
        {
            return false;
        }
    }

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
                CategoryDto[] categories = JsonUtils.FromJson<CategoryDto>(json);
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
    
    public async static Task<List<QuestionDto>> GetAllQuestions()
    {
        const string url = BASE_URL + "questions";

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
                QuestionDto[] questions = JsonUtils.FromJson<QuestionDto>(json);
                return new List<QuestionDto>(questions);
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

    public async static Task<List<AnswerDto>> GetAllAnswers()
    {
        const string url = BASE_URL + "answers";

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
                AnswerDto[] answers = JsonUtils.FromJson<AnswerDto>(json);
                return new List<AnswerDto>(answers);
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

    public async static Task<int?> PostAnswer( Answer answer )
    {
        return await PostAnswer( answer.Question.Id, answer.FullText, answer.FullText );
    }
    
    public async static Task<int?> PostAnswer(int question_id, string all_text, string short_text = null)
    {
        const string url = BASE_URL + "answers";

        CreateAnswerRequest body = new CreateAnswerRequest
        {
            questionId = question_id,
            allText = all_text,
            shortText = short_text
        };
        
        Debug.Log("Posting answer: " + JsonUtility.ToJson(body));

        string json = JsonUtility.ToJson(body);

        using UnityWebRequest request = new UnityWebRequest(url, "POST");
        byte[] raw = System.Text.Encoding.UTF8.GetBytes(json);
        request.uploadHandler = new UploadHandlerRaw(raw);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Accept", "application/json");
        request.SetRequestHeader("Content-Type", "application/json");

        UnityWebRequestAsyncOperation operation = request.SendWebRequest();
        while (!operation.isDone)
            await Task.Yield();

        if (request.result == UnityWebRequest.Result.Success)
        {
            try
            {
                string responseJson = request.downloadHandler.text;
                CreateAnswerResponse data = JsonUtility.FromJson<CreateAnswerResponse>(responseJson);

                if (data != null && data.success)
                    return data.id;

                Debug.LogError("Erreur API réponse: " + data.error);
                return null;
            }
            catch
            {
                Debug.LogError("Erreur parsing JSON: " + request.downloadHandler.text);
                return null;
            }
        }

        Debug.LogError("Erreur API POST: " + request.error);
        return null;
    }
}