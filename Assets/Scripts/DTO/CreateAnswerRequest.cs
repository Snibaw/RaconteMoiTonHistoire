using System;

[Serializable]
public class CreateAnswerRequest
{
    public int questionId;
    public string allText;
    public string shortText;
}