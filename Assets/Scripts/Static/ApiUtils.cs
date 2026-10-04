using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

public static class ApiUtils
{
    private const string BASE_URL = "https://rmth.alexpedia.fr/api/";

    public async static Task<T> SendRequest<T>(string url, string internalMethodName, bool showNotification = false, string method = "GET", object body = null) where T : BasicResponse
    {
        using UnityWebRequest request = new UnityWebRequest(BASE_URL + url, method);

        if (body != null)
        {
            string json = JsonUtility.ToJson(body);
            byte[] raw = System.Text.Encoding.UTF8.GetBytes(json);
            request.uploadHandler = new UploadHandlerRaw(raw);
            request.SetRequestHeader("Content-Type", "application/json");
        }

        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Accept", "application/json");

        UnityWebRequestAsyncOperation operation = request.SendWebRequest();
        while (!operation.isDone)
            await Task.Yield();

        try
        {
            Debug.Log( $"Response ({method} {url}): {request.downloadHandler.text}" );
            T response = JsonUtility.FromJson<T>(request.downloadHandler.text);
            
            if(response == null)
            {
                Debug.LogError($"Erreur ² ({internalMethodName} {method} {url}): response is null");
                NotificationPopUp.Instance.EnqueueNotification("Erreur lors de la connexion au serveur", false); 
                return null;
            }
            
            if(response.success == false)
            {
                Debug.LogError($"Erreur SendRequest ({internalMethodName} {method} {url}): success = false, success message: {response.message}, success user message: {response.user_message}");
                return response;
            }
            Debug.Log($"SendRequest ({internalMethodName} {method} {url}) success: {response.success}, message: {response.message}, user message: {response.user_message}");
            if(showNotification) NotificationPopUp.Instance.EnqueueNotification(response.user_message, response.success); 
            return response;
        }
        catch (Exception e)
        {
            Debug.LogError($"Erreur SendRequest ({internalMethodName} {method} {url}): {e.Message}");
            NotificationPopUp.Instance.EnqueueNotification("Erreur lors de la connexion au serveur", false); 
            return null;
        }
    }

    public async static Task<CategoriesResponse> GetAllCategories()
    {
        return await SendRequest<CategoriesResponse>("categories", "GetAllCategories");
    }

    public async static Task<QuestionsResponse> GetAllQuestions()
    {
        return await SendRequest<QuestionsResponse>( "questions", "GetAllQuestions" );
    }

    public async static Task<AnswersResponse> GetAllAnswers()
    {
        UserIdRequestBody body = new UserIdRequestBody { userId = UserUtils.Player.Id };
        return await SendRequest<AnswersResponse>( "answers", "GetAllAnswers", false,"GET", body);
    }

    public async static Task<IdResponse> PostAnswer(int question_id, string all_text)
    {
        AnswerRequestBody body = new AnswerRequestBody
        {
            questionId = question_id,
            allText = all_text,
            userId = UserUtils.Player.Id
        };
        return await SendRequest<IdResponse>("answers", "PostAnswer", true,"POST", body);
    }

    public async static Task<BasicResponse> DeleteAnswer(int answer_id)
    {
        UserIdRequestBody body = new UserIdRequestBody { userId = UserUtils.Player.Id };
        return await SendRequest<BasicResponse>($"answers/{answer_id}", "DeleteAnswer", true,"DELETE", body);
    }

    public async static Task<FamiliesResponse> GetPlayerFamilies()
    {
        UserIdRequestBody body = new UserIdRequestBody { userId = UserUtils.Player.Id };
        return await SendRequest<FamiliesResponse>("circles/list", "GetPlayerFamilies", false, "POST", body);
    }

    public async static Task<BasicResponse> CreateFamily(string name)
    {
        UserIdAndNameRequestBody body = new UserIdAndNameRequestBody
        {
            name = name,
            userId = UserUtils.Player.Id
        };

        return await SendRequest<BasicResponse>( "circles", "CreateFamily", true, "POST", body);
    }

    public async static Task<BasicResponse> InviteInFamily(int memberId, int userId)
    {
        UserIdAndTargetUserIdRequestBody body = new UserIdAndTargetUserIdRequestBody
        {
            userId = UserUtils.Player.Id,
            targetUserId = userId
        };
        return await SendRequest<BasicResponse>($"circles/{memberId}/members", "InviteInFamily",  true, "POST", body);
    }

    public async static Task<BasicResponse> LeaveFamily(int circleId)
    {
        UserIdRequestBody body = new UserIdRequestBody { userId = UserUtils.Player.Id };
        return await SendRequest<BasicResponse>( $"circles/{circleId}/leave", "LeaveFamily", true, "POST", body);
    }

    public async static Task<BasicResponse> RemoveMember(int circleId, int userId)
    {
        UserIdRequestBody body = new UserIdRequestBody { userId = UserUtils.Player.Id };
        return await SendRequest<BasicResponse>( $"circles/{circleId}/members/{userId}", "RemoveMember", true, "DELETE", body );
    }

    public async static Task<UserResponse> CreateTestUser()
    {
        return await SendRequest<UserResponse>("user/new", "CreateTestUser", false, "POST");
    }

    public async static Task<UserResponse> GetUserInfo(int userId)
    {
        UserIdRequestBody body = new UserIdRequestBody { userId = userId };
        return await SendRequest<UserResponse>("user/info", "GetUserInfo", false, "POST", body);
    }

    public async static Task<UserResponse> RenamePlayer(string firstname, string lastname)
    {
        UserIdAndFullNameRequestBody body = new UserIdAndFullNameRequestBody
        {
            userId = UserUtils.Player.Id,
            firstname = firstname,
            lastname = lastname
        };
        return await SendRequest<UserResponse>("user/update", "RenamePlayer", true, "POST", body);
    }

    public async static Task<InvitationsResponse> GetIncomingPlayerInvitations()
    {
        UserIdRequestBody body = new UserIdRequestBody { userId = UserUtils.Player.Id };
        return await SendRequest<InvitationsResponse>("circles/invitations", "GetIncomingPlayerInvitations", false, "POST", body);
    }

    public async static Task<BasicResponse> AcceptInvitation(int invitationId)
    {
        UserIdRequestBody body = new UserIdRequestBody { userId = UserUtils.Player.Id };
        return await SendRequest<BasicResponse>( $"circles/invitations/{invitationId}/accept", "AcceptInvitation", true, "POST", body);
    }

    public async static Task<BasicResponse> DeclineInvitation(int invitationId)
    {
        UserIdRequestBody body = new UserIdRequestBody { userId = UserUtils.Player.Id };
        return await SendRequest<BasicResponse>( $"circles/invitations/{invitationId}/decline", "DeclineInvitation", true, "POST", body);
    }
}