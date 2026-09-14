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

        UserIdRequestBody body = new UserIdRequestBody()
        {
            userId = UserUtils.Player.Id
        };

        string json = JsonUtility.ToJson(body);

        using UnityWebRequest request = UnityWebRequest.Get(url);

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
                AnswerDto[] answers = JsonUtils.FromJson<AnswerDto>(responseJson);
                
                Debug.Log($"Fetch {answers.Length} answers from families"  );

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

    public async static Task<AnswerResponse> PostAnswer(Answer answer)
    {
        return await PostAnswer(answer.QuestionId, answer.FullText);
    }

    public async static Task<AnswerResponse> PostAnswer(int question_id, string all_text)
    {
        const string url = BASE_URL + "answers";

        AnswerRequestBody body = new AnswerRequestBody
        {
            questionId = question_id,
            allText = all_text,
            userId = UserUtils.Player.Id
        };

        string json = JsonUtility.ToJson(body);
        Debug.Log("Posting answer: " + json);

        using UnityWebRequest request = new UnityWebRequest(url, "POST");
        byte[] raw = System.Text.Encoding.UTF8.GetBytes(json);

        request.uploadHandler = new UploadHandlerRaw(raw);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Accept", "application/json");
        request.SetRequestHeader("Content-Type", "application/json");

        UnityWebRequestAsyncOperation operation = request.SendWebRequest();
        while (!operation.isDone)
            await Task.Yield();

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("Erreur API POST: " + request.error);
            return null;
        }

        try
        {
            string responseJson = request.downloadHandler.text;
            Debug.Log("Response: " + responseJson);

            AnswerResponse data = JsonUtility.FromJson<AnswerResponse>(responseJson);

            if (data != null && data.success)
                return data;

            Debug.LogError("Erreur API réponse: " + data?.error);
            return null;
        }
        catch (Exception e)
        {
            Debug.LogError("Erreur parsing JSON: " + e.Message);
            return null;
        }
    }
    
    public async static Task<bool> DeleteAnswer(int answer_id)
    {
        string url = BASE_URL + "answers/" + answer_id;

        using UnityWebRequest request = UnityWebRequest.Delete(url);
        request.SetRequestHeader("Accept", "application/json");

        UnityWebRequestAsyncOperation operation = request.SendWebRequest();
        while (!operation.isDone)
            await Task.Yield();

        if (request.result == UnityWebRequest.Result.Success)
        {
            Debug.Log($"Answer id : {answer_id} deleted successfully.");
            return true;
        }
    
        Debug.LogError("Erreur API DELETE: " + request.error);
        return false;
    }
    
    public async static Task<List<FamilyDto>> GetPlayerFamilies()
    {
        string url = BASE_URL + "circles/list";

        UserIdRequestBody body = new UserIdRequestBody()
        {
            userId = UserUtils.Player.Id
        };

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

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"GetPlayerFamilies error : {request.responseCode} - {request.error}");
            Debug.LogError(request.downloadHandler.text);
            return null;
        }

        try
        {
            string responseJson = request.downloadHandler.text;

            Debug.Log($"GetPlayerFamilies response: {responseJson}");

            FamilyDto[] families = JsonUtils.FromJson<FamilyDto>(responseJson);

            return new List<FamilyDto>(families);
        }
        catch (Exception e)
        {
            Debug.LogError($"GetPlayerFamilies parse error : {e}");
            return null;
        }
    }

    public async static Task<FamilyDto> GetFamilyDetail(int id)
    {
        string url = BASE_URL + $"circles/{id}";

        UserIdRequestBody body = new UserIdRequestBody()
        {
            userId = UserUtils.Player.Id
        };

        string jsonBody = JsonUtility.ToJson(body);

        using UnityWebRequest request = new UnityWebRequest(url, "POST");

        byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(jsonBody);
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();

        request.SetRequestHeader("Content-Type", "application/json");
        request.SetRequestHeader("Accept", "application/json");

        UnityWebRequestAsyncOperation operation = request.SendWebRequest();
        while (!operation.isDone)
            await Task.Yield();

        if (request.result == UnityWebRequest.Result.Success)
        {
            try
            {
                string json = request.downloadHandler.text;
                FamilyDto family = JsonUtility.FromJson<FamilyDto>(json);

                family.members ??= new List<Member>();

                return family;
            }
            catch (Exception e)
            {
                Debug.LogError("Erreur parsing JSON (GetFamilyDetail) : " + e.Message);
                return null;
            }
        }

        Debug.LogError($"Erreur API GetFamilyDetail ({id}) : {request.error}");
        return null;
    }
    
    public async static Task<FamilyDto> CreateFamily(string name)
    {
        const string url = BASE_URL + "circles";

        UserIdAndNameRequestBody body = new UserIdAndNameRequestBody()
        {
            name = name,
            userId = UserUtils.Player.Id
        };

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

                Debug.Log("CreateFamily response: " + responseJson);

                FamilyDto family = JsonUtility.FromJson<FamilyDto>(responseJson);

                return family;
            }
            catch (Exception e)
            {
                Debug.LogError("Erreur parsing JSON CreateFamily : " + e.Message);
                return null;
            }
        }

        Debug.LogError("Erreur API CreateFamily : " + request.error);
        return null;
    }

    public async static Task<bool> InviteInFamily(int memberId, int userId)
    {
        string url = $"{BASE_URL}circles/{memberId}/members";

        UserIdAndTargetUserIdRequestBody body = new UserIdAndTargetUserIdRequestBody()
        {
            userId = UserUtils.Player.Id,
            targetUserId = userId,
        };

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
            Debug.Log($"Invitation sent successfully to member {userId} for circle {memberId}.");
            return true;
        }

        Debug.LogError($"Failed to invite member {userId} to circle {memberId}: {request.error}");
        return false;
    }
    
    public async static Task<bool> LeaveFamily(int circleId)
    {
        string url = $"{BASE_URL}circles/{circleId}/leave";

        UserIdRequestBody body = new UserIdRequestBody()
        {
            userId = UserUtils.Player.Id
        };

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
                Debug.Log($"LeaveFamily response: {responseJson}");

                LeaveFamilyResponse response = JsonUtility.FromJson<LeaveFamilyResponse>(responseJson);

                if( !response.success ) Debug.LogError( response.message );
                return response.success;
            }
            catch (Exception e)
            {
                Debug.LogError($"Erreur parsing JSON LeaveFamily : {e.Message}");
                return false;
            }
        }

        Debug.LogError($"Erreur API LeaveFamily : {request.error}");
        return false;
    }
    
    public async static Task<bool> RemoveMember(int circleId, int userId)
    {
        string url = $"{BASE_URL}circles/{circleId}/members/{userId}";

        using UnityWebRequest request = UnityWebRequest.Delete(url);
        request.SetRequestHeader("Accept", "application/json");

        UnityWebRequestAsyncOperation operation = request.SendWebRequest();

        while (!operation.isDone)
            await Task.Yield();

        if (request.result == UnityWebRequest.Result.Success)
        {
            Debug.Log($"Member with ID {userId} removed successfully from circle {circleId}.");
            return true;
        }

        Debug.LogError($"Failed to remove member with ID {userId} from circle {circleId}: {request.error}");
        return false;
    }
    
    public async static Task<User> CreateTestUser()
    {
        const string url = BASE_URL + "user/new";

        using UnityWebRequest request = new UnityWebRequest(url, "POST");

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
                string json = request.downloadHandler.text;

                Debug.Log("CreateTestUser response: " + json);

                UserDto userDto = JsonUtility.FromJson<UserDto>(json);
                User newUser = new User(userDto);
                newUser.Avatar = UserUtils.GetUserAvatar(newUser.Id);
                return newUser;
            }
            catch (Exception e)
            {
                Debug.LogError("Erreur parsing JSON CreateTestUser : " + e.Message);
                return null;
            }
        }

        Debug.LogError("Erreur API CreateTestUser : " + request.error);
        return null;
    }
    
    public async static Task<User> GetUserInfo(int userId)
    {
        const string url = BASE_URL + "user/info";

        UserIdRequestBody body = new UserIdRequestBody()
        {
            userId = userId
        };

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

                Debug.Log("GetUserInfo response: " + responseJson);

                UserDto userDto = JsonUtility.FromJson<UserDto>(responseJson);
                User user = new User(userDto);
                user.Avatar = UserUtils.GetUserAvatar(user.Id);
                return user;
            }
            catch (Exception e)
            {
                Debug.LogError("Erreur parsing JSON GetUserInfo : " + e.Message);
                return null;
            }
        }

        Debug.LogError("Erreur API GetUserInfo : " + request.error);
        return null;
    }
    
    public async static Task<UserDto> RenamePlayer(string firstname, string lastname)
    {
        const string url = BASE_URL + "user/update";

        UserIdAndFullNameRequestBody body = new UserIdAndFullNameRequestBody
        {
            userId = UserUtils.Player.Id,
            firstname = firstname,
            lastname = lastname
        };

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
                UserDto updatedUser = JsonUtility.FromJson<UserDto>(responseJson);

                Debug.Log($"Nom mis à jour avec succès : {updatedUser.firstname} {updatedUser.lastname}");
                return updatedUser;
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
    
    public async static Task<List<InvitationDto>> GetIncomingPlayerInvitations()
    {
        string url = $"{BASE_URL}circles/invitations";

        UserIdRequestBody body = new UserIdRequestBody()
        {
            userId = UserUtils.Player.Id
        };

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
                InvitationsResponse invitations = JsonUtility.FromJson<InvitationsResponse>(responseJson);
                return invitations.incoming;
            }
            catch (Exception e)
            {
                Debug.LogError($"Erreur parsing JSON GetInvitations : {e.Message}");
                return null;
            }
        }

        Debug.LogError($"Erreur API GetInvitations : {request.error}");
        return null;
    }
    
    public async static Task<bool> AcceptInvitation(int invitationId)
    {
        string url = $"{BASE_URL}circles/invitations/{invitationId}/accept";

        UserIdRequestBody body = new UserIdRequestBody()
        {
            userId = UserUtils.Player.Id
        };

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
            Debug.Log($"Invitation {invitationId} successfully accepted.");
            return true;
        }

        Debug.LogError($"Erreur API AcceptInvitation : {request.error}");
        return false;
    }
    
    public async static Task<bool> DeclineInvitation(int invitationId)
    {
        string url = $"{BASE_URL}circles/invitations/{invitationId}/decline";

        UserIdRequestBody body = new UserIdRequestBody()
        {
            userId = UserUtils.Player.Id
        };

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
            Debug.Log($"Invitation {invitationId} successfully declined.");
            return true;
        }

        Debug.LogError($"Erreur API DeclineInvitation : {request.error}");
        return false;
    }
}