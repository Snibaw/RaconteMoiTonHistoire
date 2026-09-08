using System;

[Serializable]
public class LeaveFamilyResponse
{
    public bool success;
    public string message;
}

[Serializable]
public class AnswerResponse
{
    public bool success;
    public int id;
    public string appId;
    public bool updated;
    public string error;
}

[Serializable]
public class DeleteAnswerResponse
{
    public bool success;
    public string error;
}