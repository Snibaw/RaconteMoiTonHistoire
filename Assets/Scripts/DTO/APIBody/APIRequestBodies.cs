using System;

[Serializable]
public class UserIdRequestBody
{
    public int userId;
}

[Serializable]
public class AnswerRequestBody
{
    public int questionId;
    public string allText;
    public int userId;
}

[Serializable]
public class UserIdAndFullNameRequestBody
{
    public int userId;
    public string firstname;
    public string lastname;
}

[Serializable]
public class UserIdAndNameRequestBody
{
    public string name;
    public int userId;
}

[Serializable]
public class UserIdAndTargetUserIdRequestBody
{
    public int userId;
    public int targetUserId;
}