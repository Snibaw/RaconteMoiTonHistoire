using System;
using System.Collections.Generic;

[ Serializable ]
public class BasicResponse
{
    public bool success;
    public string user_message;
    public string message;
}

[Serializable]
public class CategoriesResponse : BasicResponse
{
    public List<CategoryDto> data;
}

[Serializable]
public class QuestionsResponse : BasicResponse
{
    public List<QuestionDto> data;
}

[Serializable]
public class AnswersResponse : BasicResponse
{
    public List<AnswerDto> data;
}

[Serializable]
public class FamiliesResponse : BasicResponse
{
    public List<FamilyDto> data;
}

[Serializable]
public class InvitationsResponse : BasicResponse
{
    public List<InvitationDto> incoming;
    public List<InvitationDto> outgoing;
}

[Serializable]
public class UserResponse : BasicResponse
{
    public int id;
    public string email;
    public string firstname;
    public string lastname;
    public string createdAt;
    public int circlesCount;
    public string password;
}

[Serializable]
public class IdResponse : BasicResponse
{
    public int id;
}

